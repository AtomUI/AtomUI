using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class ToolTipThemeBindings
{
    /// <summary>
    /// The tooltip text: <c>ColorForeground</c> on <c>ColorBackground</c>; on a <c>Background</c> the application
    /// supplies, that foreground where it reads, otherwise the language's light or dark ink.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ToolTip.ColorForegroundProperty,
            TemplatedControl.BackgroundProperty, ToolTip.ColorBackgroundProperty, SurfaceUsage.SolidLabel,
            static _ => ToolTipTokenKind.ToolTipColor);
}
