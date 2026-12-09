using AtomUI.Controls.Data;
using AtomUI.Media;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class PaletteColorItemThemeBindings
{
    /// <summary>
    /// The check mark of a palette swatch: the theme's preferred mark where it reaches the graphic target on the swatch,
    /// otherwise fitted by the language's IndicatorOnFill rule.
    /// </summary>
    public static BindingBase CheckedMark { get; } =
        ContrastAwareForegroundBinding.OnApplicationFill(PaletteColorItem.PreferredCheckedMarkProperty,
            TemplatedControl.BackgroundProperty, SurfaceUsage.IndicatorOnFill);
}
