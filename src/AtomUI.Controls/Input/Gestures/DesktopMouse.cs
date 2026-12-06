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

    internal static DeviceClock? GetDeviceClock(TopLevel? topLevel)
    {
        if (topLevel is null)
        {
            return null;
        }

        var descriptor = topLevel.TryGetPlatformHandle()?.HandleDescriptor;

        // Avalonia's native macOS mouse backend converts NSEvent timestamps to whole milliseconds.
        if (OperatingSystem.IsMacOS() && descriptor is "NSWindow" or "NSView")
        {
            return new DeviceClock(1, false);
        }

        // Win32 stamps mouse and WM_POINTER input with the posting tick count. That 32-bit millisecond count
        // advances with the system timer, so each stamp can trail the real event by up to one 15.625 ms tick.
        if (OperatingSystem.IsWindows() && descriptor == "HWND")
        {
            return new DeviceClock(16, true);
        }

        if (OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD())
        {
            // X11 reports 32-bit X server milliseconds. Wayland toplevels expose no handle and report 32-bit
            // compositor milliseconds; the framebuffer backend has no handle either and truncates libinput
            // microseconds to milliseconds, which the 32-bit wrap rule never misreads within its range.
            if (descriptor is "XID" or null)
            {
                return new DeviceClock(1, true);
            }
        }

        // The browser backend queues the DOM event's timeStamp and truncates it to whole milliseconds. Browsers
        // take that time from the platform input event, so a blocked main thread delays dispatch but not the
        // stamp. Privacy settings can coarsen it further, which this bound does not cover.
        if (OperatingSystem.IsBrowser())
        {
            return new DeviceClock(1, false);
        }

        // The Headless backend stamps injected input with whole milliseconds of one stopwatch.
        if (descriptor == "STUB")
        {
            return new DeviceClock(1, false);
        }

        return null;
    }
}
