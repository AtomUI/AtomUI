using System.Reflection;
using System.Runtime.CompilerServices;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaPopup = Avalonia.Controls.Primitives.Popup;

namespace AtomUI.Desktop.Controls;

// The framework exposes no public handle to the per-popup registration. Resolve its fixed
// cleanup shape here so callers can distinguish a closed popup from an open, unregistered one.
internal static class PopupLightDismissReflectionExtensions
{
    private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private const string PopupOpenStateTypeName = "Avalonia.Controls.Primitives.Popup+PopupOpenState, Avalonia.Controls";
    private const string LightDismissLayerTypeName = "Avalonia.Controls.Primitives.LightDismissOverlayLayer, Avalonia.Controls";
    private const string LightDismissRegistrationTypeName =
        "Avalonia.Controls.Primitives.LightDismissOverlayLayer+Registration, Avalonia.Controls";

    // Popup.Open captures (popupHost, handlerCleanup) in AnonymousDisposable<TState>.
    // Keep the closed type name constant so the trimmer can resolve the exact _state field.
    private const string PopupHostTypeName = "Avalonia.Controls.Primitives.IPopupHost, Avalonia.Controls";
    private const string CompositeDisposableTypeName = "Avalonia.Reactive.CompositeDisposable, Avalonia.Base";
    private const string PopupCleanupStateTypeName =
        $"System.ValueTuple`2[[{PopupHostTypeName}],[{CompositeDisposableTypeName}]], System.Private.CoreLib";
    private const string PopupCleanupTypeName =
        $"Avalonia.Reactive.Disposable+AnonymousDisposable`1[[{PopupCleanupStateTypeName}]], Avalonia.Base";

    private static readonly Lazy<FieldInfo> OpenStateField = new(static () =>
        FixedMemberReflection.RequireField(typeof(AvaloniaPopup).GetField("_openState", Instance),
            typeof(AvaloniaPopup), "_openState", Type.GetType(PopupOpenStateTypeName, throwOnError: true)!));

    private static readonly Lazy<FieldInfo> CleanupField = new(static () =>
    {
        var type = Type.GetType(PopupOpenStateTypeName, throwOnError: true)!;
        return FixedMemberReflection.RequireField(type.GetField("_cleanup", Instance), type, "_cleanup", typeof(IDisposable));
    });

    private static readonly Lazy<FieldInfo> CleanupStateField = new(static () =>
    {
        var type = Type.GetType(PopupCleanupTypeName, throwOnError: true)!;
        return FixedMemberReflection.RequireField(type.GetField("_state", Instance), type, "_state");
    });

    private static readonly Lazy<Type> RegistrationType = new(static () =>
        Type.GetType(LightDismissRegistrationTypeName, throwOnError: true)!);

    private static readonly Lazy<MethodInfo> GetLayerMethod = new(static () =>
    {
        var type = Type.GetType(LightDismissLayerTypeName, throwOnError: true)!;
        return FixedMemberReflection.RequireMethod(
            type.GetMethod("GetLightDismissOverlayLayer", BindingFlags.Public | BindingFlags.Static, null, [typeof(Visual)], null),
            type, "GetLightDismissOverlayLayer(Visual)");
    });

    private static readonly Lazy<MethodInfo> RegisterMethod = new(static () =>
    {
        var type = Type.GetType(LightDismissLayerTypeName, throwOnError: true)!;
        return FixedMemberReflection.RequireMethod(
            type.GetMethod("Register", BindingFlags.Public | BindingFlags.Instance, null, [typeof(IInputElement)], null),
            type, "Register(IInputElement)");
    });

    private static readonly Lazy<MethodInfo> PointerPressedMethod = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaPopup).GetMethod("PointerPressedDismissOverlay", Instance, null,
                [typeof(object), typeof(PointerPressedEventArgs)], null),
            typeof(AvaloniaPopup), "PointerPressedDismissOverlay(Object, PointerPressedEventArgs)"));

    internal static EventHandler<PointerPressedEventArgs> CreateDismissHandler(this AvaloniaPopup popup) =>
        PointerPressedMethod.Value.CreateDelegate<EventHandler<PointerPressedEventArgs>>(popup);

    internal static Control? FindLayer(Visual target) => GetLayerMethod.Value.Invoke(null, [target]) as Control;

    internal static IDisposable Register(Control layer, IInputElement? passThrough) =>
        RegisterMethod.Value.Invoke(layer, [passThrough]) as IDisposable ??
        throw new InvalidOperationException("LightDismissOverlayLayer.Register did not return a registration.");

    internal static bool TryGetDismissRegistration(this AvaloniaPopup popup, out IDisposable? registration)
    {
        registration = null;
        if (OpenStateField.Value.GetValue(popup) is not { } state)
        {
            return false;
        }

        var cleanup = CleanupField.Value.GetValue(state);
        var field = CleanupStateField.Value;
        if (field.DeclaringType?.IsInstanceOfType(cleanup) != true ||
            field.GetValue(cleanup) is not ITuple { Length: 2 } tuple ||
            tuple[1] is not IEnumerable<IDisposable> subscriptions)
        {
            throw new InvalidOperationException("Unexpected Avalonia PopupOpenState cleanup registration layout.");
        }

        registration = subscriptions.SingleOrDefault(RegistrationType.Value.IsInstanceOfType);
        return true;
    }
}
