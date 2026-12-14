using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Presents an option and the theme's foreground and fill for its current state.
/// </summary>
public class OptionButton : AbstractOptionButton
{
    #region 内部属性定义

    // Keep the theme pair separate so contrast fitting applies only to an application-supplied fill.
    internal static readonly StyledProperty<IBrush?> ThemeBackgroundProperty =
        AvaloniaProperty.Register<OptionButton, IBrush?>(nameof(ThemeBackground));

    internal static readonly StyledProperty<IBrush?> ThemeOutlineCheckedFillProperty =
        AvaloniaProperty.Register<OptionButton, IBrush?>(nameof(ThemeOutlineCheckedFill));

    internal static readonly StyledProperty<IBrush?> ThemeLabelProperty =
        AvaloniaProperty.Register<OptionButton, IBrush?>(nameof(ThemeLabel));

    internal IBrush? ThemeBackground
    {
        get => GetValue(ThemeBackgroundProperty);
        set => SetValue(ThemeBackgroundProperty, value);
    }

    internal IBrush? ThemeOutlineCheckedFill
    {
        get => GetValue(ThemeOutlineCheckedFillProperty);
        set => SetValue(ThemeOutlineCheckedFillProperty, value);
    }

    internal IBrush? ThemeLabel
    {
        get => GetValue(ThemeLabelProperty);
        set => SetValue(ThemeLabelProperty, value);
    }

    #endregion
}
