using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Controls.Input;

internal static class DesktopMouse
{
    internal static bool IsPress(InputElement target, PointerPressedEventArgs args) =>
        !args.Handled &&
        ReferenceEquals(args.Source, target) &&
        args.Pointer is Pointer { Type: PointerType.Mouse, IsPrimary: true, IsGestureRecognitionSkipped: false } &&
        IsPrimaryPress(args);

    internal static bool IsPrimaryPress(PointerPressedEventArgs args) =>
        args.Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed;

    internal static bool IsRelease(PointerReleasedEventArgs args) =>
        args.Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonReleased;

    internal static bool TryGetPosition(PointerEventArgs args, Visual root, Visual surface, out Point position)
    {
        position = args.GetPosition(root);
        if (!double.IsFinite(position.X) || !double.IsFinite(position.Y))
        {
            return false;
        }

        // Avalonia uses the origin as its fallback when a source can no longer convert coordinates.
        // A second position can confirm a genuine root origin if the surface has a different origin.
        if (position != default)
        {
            return true;
        }

        var local = args.GetPosition(surface);
        return local != default && double.IsFinite(local.X) && double.IsFinite(local.Y);
    }

    internal static double? GetTimestampUncertainty(TopLevel? topLevel)
    {
        // Avalonia's native macOS mouse backend converts NSEvent timestamps to whole milliseconds.
        // Headless and other windowing backends must establish their own device-clock contract.
        if (OperatingSystem.IsMacOS() &&
            topLevel?.TryGetPlatformHandle()?.HandleDescriptor is "NSWindow" or "NSView")
        {
            return 1;
        }

        return null;
    }
}
