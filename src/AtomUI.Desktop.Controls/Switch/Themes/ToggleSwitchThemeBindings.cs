using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes;

internal static class ToggleSwitchThemeBindings
{
    /// <summary>
    /// Converts the handle shadow into the default effect. An explicit indicator style can replace that effect.
    /// </summary>
    public static IValueConverter KnobShadow { get; } =
        new FuncValueConverter<BoxShadow?, IEffect?>(static value =>
            value is { } shadow && !shadow.Equals(default(BoxShadow))
                ? new DropShadowEffect
                {
                    OffsetX = shadow.OffsetX,
                    OffsetY = shadow.OffsetY,
                    Color = shadow.Color,
                    BlurRadius = shadow.Blur
                }
                : null);

    /// <summary>
    /// Preserves the theme palette and explicit label colors. A custom groove can use contrasting ink.
    /// </summary>
    public static BindingBase ContentForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ToggleSwitch.ThemeContentColorProperty,
            AbstractToggleSwitch.GrooveBackgroundProperty, ToggleSwitch.ThemeGrooveBackgroundProperty, SurfaceUsage.SolidLabel,
            static owner => ((ToggleSwitch)owner).IsChecked != true
                ? ToggleSwitchTokenKind.UncheckedContentColor
                : SharedTokenKind.ColorTextLightSolid);
}
