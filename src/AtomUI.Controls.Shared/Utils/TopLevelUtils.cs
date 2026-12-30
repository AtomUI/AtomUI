using Avalonia.Controls;

namespace AtomUI.Controls.Utils;

internal static class TopLevelUtils
{
    public static double GetDesktopScaling(Control control)
    {
        var window = control.GetOwningTopLevel() as WindowBase;
        return window?.DesktopScaling ?? 1.0;
    }
}