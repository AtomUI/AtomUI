using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class WindowTitleBarThemeBindings
{
    /// <summary>
    /// The title of an active window: the theme's title color on the theme's fill; on the window's
    /// <c>TitleBarFrameBackground</c>, that color where it reads, otherwise the language's light or dark ink. An
    /// explicitly set title token is kept. An inactive window's title is exempt and set by the theme directly.
    /// </summary>
    public static BindingBase TitleForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(WindowTitleBar.ThemeLabelProperty,
            WindowTitleBar.PaintedBackgroundProperty, WindowTitleBar.ThemeBackgroundProperty, SurfaceUsage.SolidLabel,
            static _ => WindowTitleBarTokenKind.ActiveColor);
}
