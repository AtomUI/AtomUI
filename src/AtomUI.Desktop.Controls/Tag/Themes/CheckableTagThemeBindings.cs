using AtomUI.Controls.Data;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class CheckableTagThemeBindings
{
    /// <summary>
    /// The tag text: the theme's text of the current state on the theme's fill; on a <c>Background</c> the application
    /// supplies, that text where it reads, otherwise the language's light or dark ink. The text token of the state set
    /// explicitly is kept.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(CheckableTag.ThemeLabelProperty, TemplatedControl.BackgroundProperty,
            CheckableTag.ThemeBackgroundProperty, SurfaceUsage.SolidLabel, static owner => LabelToken((CheckableTag)owner));

    // The text token CheckableTagTheme gives each state.
    private static object LabelToken(CheckableTag tag) =>
        tag.IsChecked == true || tag.IsPressed
            ? SharedTokenKind.ColorTextLightSolid
            : tag.IsPointerOver
                ? SharedTokenKind.ColorPrimaryText
                : SharedTokenKind.ColorText;
}
