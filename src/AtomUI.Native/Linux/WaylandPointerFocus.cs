using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Logging;
using Avalonia.Platform;
using Avalonia.Reactive;
using NWayland;
using NWayland.Interop;
using NWayland.Protocols.Wayland;

namespace AtomUI.Native;

/// <summary>
/// Ends the seat's pressed-button state when the compositor withdraws pointer focus.
/// </summary>
internal sealed class WaylandPointerFocus : IDisposable
{
    private const string Backend = "Avalonia.Wayland";
    private const string Globals = Backend + ".Server.Transient.WaylandGlobals";
    private const string Dispatcher = Backend + ".Server.Transient.WaylandInputDispatcher";
    private const string Cookie = Backend + ".Server.Persistent.WaylandInputEventCookie";
    private const BindingFlags Instance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private readonly MethodInfo _postOob;
    private readonly PropertyInfo _dispatcher;
    private readonly FieldInfo _seats;
    private readonly FieldInfo _handler;
    private readonly FieldInfo _pointer;
    private readonly FieldInfo _listener;
    private readonly FieldInfo _modifiers;
    private readonly FieldInfo _cookieSeat;
    private readonly PropertyInfo _seatProxy;
    private readonly ConditionalWeakTable<WlSeat, WeakReference<PointerListener>> _installed = new();
    private readonly IDisposable _subscription;
    private bool _disposed;

    [DynamicDependency("PostOob", Cookie, Backend)]
    [DynamicDependency("_seat", Cookie, Backend)]
    [DynamicDependency("get_WlSeat", Dispatcher + ".Seat", Backend)]
    [DynamicDependency("get_InputDispatcher", Globals, Backend)]
    [DynamicDependency("_seats", Dispatcher, Backend)]
    [DynamicDependency("_pointerHandler", Dispatcher + ".Seat", Backend)]
    [DynamicDependency("_pointer", Dispatcher + ".PointerHandler", Backend)]
    [DynamicDependency("_modifiers", Dispatcher + ".PointerHandler", Backend)]
    [DynamicDependency("_listener", typeof(WlProxy))]
    private WaylandPointerFocus(IInputManager input)
    {
        var cookie = Type.GetType(Cookie + ", " + Backend, true)!;
        var globals = Type.GetType(Globals + ", " + Backend, true)!;
        var dispatcher = Type.GetType(Dispatcher + ", " + Backend, true)!;
        var seat = Type.GetType(Dispatcher + "+Seat, " + Backend, true)!;
        var handler = Type.GetType(Dispatcher + "+PointerHandler, " + Backend, true)!;
        _postOob = cookie.GetMethod("PostOob", Instance) ?? throw new MissingMethodException(Cookie, "PostOob");
        var parameters = _postOob.GetParameters();
        if (parameters is not [{ ParameterType: var callback }] || !callback.IsGenericType ||
            callback.GetGenericTypeDefinition() != typeof(Action<>) || callback.GenericTypeArguments[0] != globals)
        {
            throw new NotSupportedException($"{Cookie}.PostOob requires an Action<WaylandGlobals>.");
        }
        WaylandMemberContract.InstanceMethod(_postOob, cookie, "PostOob", typeof(void), callback);
        _dispatcher = WaylandMemberContract.ReadProperty(globals.GetProperty("InputDispatcher", Instance), globals, "InputDispatcher", dispatcher);
        _seats = dispatcher.GetField("_seats", Instance) ?? throw new MissingFieldException(Dispatcher, "_seats");
        if (_seats.IsStatic || !_seats.FieldType.IsGenericType || _seats.FieldType.GetGenericTypeDefinition() != typeof(Dictionary<,>) ||
            _seats.FieldType.GenericTypeArguments is not [var key, var value] || key != typeof(uint) || value != seat)
        {
            throw new NotSupportedException($"{Dispatcher}._seats requires a Dictionary<uint, Seat>.");
        }
        _handler = WaylandMemberContract.ReadField(seat.GetField("_pointerHandler", Instance), seat, "_pointerHandler", handler);
        _pointer = WaylandMemberContract.ReadField(handler.GetField("_pointer", Instance), handler, "_pointer", typeof(WlPointer));
        _modifiers = WaylandMemberContract.WriteField(handler.GetField("_modifiers", Instance), handler, "_modifiers", typeof(RawInputModifiers));
        _listener = WaylandMemberContract.WriteField(typeof(WlProxy).GetField("_listener", Instance), typeof(WlProxy), "_listener", typeof(IWlEventsListener));
        _cookieSeat = WaylandMemberContract.ReadField(cookie.GetField("_seat", Instance), cookie, "_seat", typeof(WlSeat));
        _seatProxy = WaylandMemberContract.ReadProperty(seat.GetProperty("WlSeat", Instance), seat, "WlSeat", typeof(WlSeat));
        _subscription = input.PreProcess.Subscribe(new AnonymousObserver<RawInputEventArgs>(OnRawInput));
    }

    internal static IDisposable? Subscribe(IInputManager input, IWindowingPlatform? platform)
    {
        if (platform?.GetType().Assembly.GetName().Name != Backend)
        {
            return null;
        }
        try
        {
            return new WaylandPointerFocus(input);
        }
        catch (Exception error) when (error is TypeLoadException or MissingMemberException or NotSupportedException or AmbiguousMatchException or MemberAccessException)
        {
            Logger.TryGet(LogEventLevel.Warning, LogArea.Platform)?.Log(typeof(WaylandPointerFocus),
                "Wayland pointer focus compatibility is unavailable for {Backend}: {Reason}", platform.GetType().Assembly.FullName, error.Message);
            return null;
        }
    }

    private void OnRawInput(RawInputEventArgs input)
    {
        if (input is not RawPointerEventArgs { Device: IMouseDevice, PlatformInputEventCookie: { } cookie } ||
            cookie.GetType() != _postOob.DeclaringType || _cookieSeat.GetValue(cookie) is not WlSeat seat ||
            (_installed.TryGetValue(seat, out var cached) && cached.TryGetTarget(out var installed) && !installed.Pointer.IsDisposed))
        {
            return;
        }

        // The first press from a new pointer precedes any move/resize request made while routing that press.
        Post(cookie, globals => Attach(globals, seat, cookie));
    }

    private void Post(object cookie, Action<object> action) => _postOob.Invoke(cookie, [action]);

    private void Attach(object globals, WlSeat source, object cookie)
    {
        lock (_installed)
        {
            if (_disposed)
            {
                return;
            }

            var seats = (IDictionary)_seats.GetValue(_dispatcher.GetValue(globals))!;
            foreach (var seat in seats.Values)
            {
                if (ReferenceEquals(_seatProxy.GetValue(seat), source) &&
                    _handler.GetValue(seat) is { } handler && _pointer.GetValue(handler) is WlPointer pointer &&
                    _listener.GetValue(pointer) is WlPointer.Listener original)
                {
                    var relay = new PointerListener(pointer, original, handler, _modifiers, cookie);
                    _listener.SetValue(pointer, relay);
                    _installed.AddOrUpdate(source, new WeakReference<PointerListener>(relay));
                    return;
                }
            }
        }
    }

    public void Dispose()
    {
        _subscription.Dispose();
        lock (_installed)
        {
            _disposed = true;
            foreach (var (_, cached) in _installed)
            {
                if (!cached.TryGetTarget(out var relay) || relay.Pointer.IsDisposed)
                {
                    continue;
                }
                Post(relay.Cookie, _ =>
                {
                    if (ReferenceEquals(_listener.GetValue(relay.Pointer), relay))
                    {
                        _listener.SetValue(relay.Pointer, relay.Original);
                    }
                });
            }
            _installed.Clear();
        }
    }

    private sealed class PointerListener(
        WlPointer pointer, IWlEventsListener original, object handler, FieldInfo modifiers, object cookie) : IWlEventsListener
    {
        internal WlPointer Pointer { get; } = pointer;
        internal IWlEventsListener Original { get; } = original;
        internal object Cookie { get; } = cookie;

        public void DispatchEvent(WlEventArgs args)
        {
            // wl_pointer.leave (opcode 1) ends this client's button sequence. A grab can consume the release.
            if (args.Opcode == 1)
            {
                modifiers.SetValue(handler, RawInputModifiers.None);
            }
            Original.DispatchEvent(args);
        }
    }
}
