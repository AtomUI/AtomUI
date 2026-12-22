using System.Runtime.Versioning;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Rendering;
using Avalonia.Threading;

namespace AtomUI.Utils;

/// <summary>
/// Routes the shared compositor's wakeups through AppKit while it owns a live window resize.
/// </summary>
[SupportedOSPlatform("macos")]
internal sealed class MacOSLiveResizeTimer(ThreadProxyRenderTimer timer) : IRenderTimer
{
    private Action<TimeSpan>? _tick;
    private ResizeSession? _session;

    public bool RunsInBackground => timer.RunsInBackground;

    public Action<TimeSpan>? Tick
    {
        get => Volatile.Read(ref _tick);
        set
        {
            Volatile.Write(ref _tick, value);
            timer.Tick = value is null ? null : HandleTick;
        }
    }

    internal static IDisposable? Begin(Action requestDisplay)
    {
        if (AvaloniaLocator.Current.GetService<IRenderLoop>() is not { } loop ||
            !RenderLoopReflection.TryGetTimer(loop, out var current))
        {
            return null;
        }

        if (current is not MacOSLiveResizeTimer clock)
        {
            if (current is not ThreadProxyRenderTimer proxy)
            {
                return null;
            }

            // Keep the existing render thread and clock, including a switch back to the system clock.
            clock = new MacOSLiveResizeTimer(proxy);
            if (!RenderLoopReflection.TryReplaceTimer(loop, clock))
            {
                return null;
            }
        }

        var session = new ResizeSession(clock, requestDisplay);
        Volatile.Write(ref clock._session, session);
        return session;
    }

    private void HandleTick(TimeSpan time)
    {
        if (Volatile.Read(ref _session) is { } session)
        {
            // AvnView.updateLayer synchronously commits the same compositor after layout.
            // A concurrent background commit can publish the previous window size first.
            session.RequestDisplay();
            return;
        }

        Tick?.Invoke(time);
    }

    private sealed class ResizeSession(MacOSLiveResizeTimer owner, Action requestDisplay) : IDisposable
    {
        private int _queued;

        internal void RequestDisplay()
        {
            if (Interlocked.Exchange(ref _queued, 1) == 0)
            {
                Dispatcher.UIThread.Post(HandleDisplay, DispatcherPriority.Render);
            }
        }

        private void HandleDisplay()
        {
            Volatile.Write(ref _queued, 0);
            if (ReferenceEquals(Volatile.Read(ref owner._session), this))
            {
                requestDisplay();
            }
        }

        public void Dispose()
        {
            Interlocked.CompareExchange(ref owner._session, null, this);
        }
    }
}
