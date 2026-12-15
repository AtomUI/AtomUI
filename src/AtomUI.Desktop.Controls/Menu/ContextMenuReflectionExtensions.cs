using System.ComponentModel;
using System.Reflection;
using AtomUI.Reflection;
using AvaloniaPopup = Avalonia.Controls.Primitives.Popup;
using AvaloniaContextMenu = Avalonia.Controls.ContextMenu;

namespace AtomUI.Desktop.Controls;

// Open(Control) has no factory hook. Keep the framework's focus, host and cancellable
// closing protocol, with one AtomUI popup installed before the first open.
internal static class ContextMenuReflectionExtensions
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static readonly Lazy<FieldInfo> PopupField = new(static () =>
        FixedMemberReflection.RequireField(typeof(AvaloniaContextMenu).GetField("_popup", Instance),
            typeof(AvaloniaContextMenu), "_popup", typeof(AvaloniaPopup)));

    private static readonly Lazy<Action<AvaloniaContextMenu, object?, EventArgs>> Opened = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaContextMenu).GetMethod("PopupOpened", Instance, null, [typeof(object), typeof(EventArgs)], null),
            typeof(AvaloniaContextMenu), "PopupOpened(Object, EventArgs)")
            .CreateDelegate<Action<AvaloniaContextMenu, object?, EventArgs>>());

    private static readonly Lazy<Action<AvaloniaContextMenu, object?, CancelEventArgs>> Closing = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaContextMenu).GetMethod("PopupClosing", Instance, null, [typeof(object), typeof(CancelEventArgs)], null),
            typeof(AvaloniaContextMenu), "PopupClosing(Object, CancelEventArgs)")
            .CreateDelegate<Action<AvaloniaContextMenu, object?, CancelEventArgs>>());

    private static readonly Lazy<Action<AvaloniaContextMenu, object?, EventArgs>> Closed = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaContextMenu).GetMethod("PopupClosed", Instance, null, [typeof(object), typeof(EventArgs)], null),
            typeof(AvaloniaContextMenu), "PopupClosed(Object, EventArgs)")
            .CreateDelegate<Action<AvaloniaContextMenu, object?, EventArgs>>());

    internal static void SetPopup(this AvaloniaContextMenu menu, Popup popup) => PopupField.Value.SetValue(menu, popup);

    internal static void OnPopupOpened(this AvaloniaContextMenu menu, object? sender, EventArgs args) =>
        Opened.Value(menu, sender, args);

    internal static void OnPopupClosing(this AvaloniaContextMenu menu, object? sender, CancelEventArgs args) =>
        Closing.Value(menu, sender, args);

    internal static void OnPopupClosed(this AvaloniaContextMenu menu, object? sender, EventArgs args) =>
        Closed.Value(menu, sender, args);
}
