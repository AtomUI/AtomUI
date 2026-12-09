using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class ToggleSwitchThemeBindings
{
    /// <summary>
    /// The on and off content: the theme's content color on the theme's groove; on a <c>GrooveBackground</c> the
    /// application supplies, that color where it reads, otherwise the language's light or dark ink. The content token of
    /// the state set explicitly is kept.
    /// </summary>
    public static BindingBase ContentForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ToggleSwitch.ThemeContentColorProperty,
            AbstractToggleSwitch.GrooveBackgroundProperty, ToggleSwitch.ThemeGrooveBackgroundProperty, SurfaceUsage.SolidLabel,
            // As ToggleSwitchTheme: only IsChecked=False takes the unchecked content color.
            static owner => ((ToggleSwitch)owner).IsChecked == false
                ? ToggleSwitchTokenKind.UncheckedContentColor
                : SharedTokenKind.ColorTextLightSolid);
}
