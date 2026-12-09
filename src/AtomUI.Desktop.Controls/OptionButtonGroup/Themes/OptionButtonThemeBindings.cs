using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal static class OptionButtonThemeBindings
{
    /// <summary>
    /// The option text: the theme's text of the current state on the theme's fill; on a <c>Background</c> the
    /// application supplies, that text where it reads, otherwise the language's light or dark ink. The text token of the
    /// state set explicitly is kept.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(OptionButton.ThemeLabelProperty,
            Avalonia.Controls.Primitives.TemplatedControl.BackgroundProperty, OptionButton.ThemeBackgroundProperty,
            SurfaceUsage.SolidLabel, static owner => LabelToken((OptionButton)owner));

    // The text token OptionButtonTheme gives each state of each style.
    private static object LabelToken(OptionButton button) => button switch
    {
        { ButtonStyle: AtomUI.Controls.OptionButtonStyle.Solid, IsChecked: true } => OptionButtonTokenKind.ButtonSolidCheckedColor,
        { IsPressed: true } => AtomUI.Theme.Resources.SharedTokenKind.ColorPrimaryActive,
        { IsPointerOver: true } => AtomUI.Theme.Resources.SharedTokenKind.ColorPrimaryHover,
        { ButtonStyle: AtomUI.Controls.OptionButtonStyle.Solid } => AtomUI.Theme.Resources.SharedTokenKind.ColorText,
        _ => OptionButtonTokenKind.ButtonColor
    };

    /// <summary>
    /// The checked text of the Outline style: the theme's checked text on the theme's checked fill; on an
    /// <c>OutlineCheckedFill</c> the application supplies, that text where it reads, otherwise fitted by the language's
    /// LabelOnFill rule. The checked text token of the state set explicitly is kept.
    /// </summary>
    public static BindingBase OutlineCheckedForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(OptionButton.ThemeLabelProperty,
            AtomUI.Controls.Commons.AbstractOptionButton.OutlineCheckedFillProperty, OptionButton.ThemeOutlineCheckedFillProperty,
            SurfaceUsage.LabelOnFill, static owner => ((OptionButton)owner) switch
            {
                { IsPressed: true } => OptionButtonTokenKind.ButtonOutlineCheckedActiveColor,
                { IsPointerOver: true } => OptionButtonTokenKind.ButtonOutlineCheckedHoverColor,
                _ => OptionButtonTokenKind.ButtonOutlineCheckedColor
            });
}
