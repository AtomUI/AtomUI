using AtomUI.Controls.Commons;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Desktop option button: one option of an <see cref="OptionButtonGroup" />. It adds nothing to
/// <see cref="AbstractOptionButton" /> and is the type that the desktop theme targets.
/// </summary>
public class OptionButton : AbstractOptionButton
{
    public OptionButton()
    {
    }

    // The theme publishes the fill and the text of the current state here and projects the fill onto Background (and
    // the Outline checked fill onto OutlineCheckedFill): the text keeps the theme pair, and only a fill the application
    // supplies gets a fitted label.
    internal static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> ThemeBackgroundProperty =
        Avalonia.AvaloniaProperty.Register<OptionButton, Avalonia.Media.IBrush?>(nameof(ThemeBackground));

    internal Avalonia.Media.IBrush? ThemeBackground
    {
        get => GetValue(ThemeBackgroundProperty);
        set => SetValue(ThemeBackgroundProperty, value);
    }

    internal static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> ThemeOutlineCheckedFillProperty =
        Avalonia.AvaloniaProperty.Register<OptionButton, Avalonia.Media.IBrush?>(nameof(ThemeOutlineCheckedFill));

    internal static readonly Avalonia.StyledProperty<Avalonia.Media.IBrush?> ThemeLabelProperty =
        Avalonia.AvaloniaProperty.Register<OptionButton, Avalonia.Media.IBrush?>(nameof(ThemeLabel));

    internal Avalonia.Media.IBrush? ThemeOutlineCheckedFill
    {
        get => GetValue(ThemeOutlineCheckedFillProperty);
        set => SetValue(ThemeOutlineCheckedFillProperty, value);
    }

    internal Avalonia.Media.IBrush? ThemeLabel
    {
        get => GetValue(ThemeLabelProperty);
        set => SetValue(ThemeLabelProperty, value);
    }
}