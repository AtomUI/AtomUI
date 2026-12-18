using AtomUI.Controls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The toggle switch for desktop apps: a track that holds the on and the off content and a handle that slides to
/// the other end when the switch is checked. It derives from <see cref="AbstractToggleSwitch" /> and reads its
/// sizes and colors from <see cref="ToggleSwitchToken" /> through its theme.
/// </summary>
public partial class ToggleSwitch : AbstractToggleSwitch
{
    #region 内部属性定义

    // Keep the theme palette available when the application overrides the actual groove brush.
    internal static readonly StyledProperty<IBrush?> ThemeGrooveBackgroundProperty =
        AvaloniaProperty.Register<ToggleSwitch, IBrush?>(nameof(ThemeGrooveBackground));

    internal static readonly StyledProperty<IBrush?> ThemeContentColorProperty =
        AvaloniaProperty.Register<ToggleSwitch, IBrush?>(nameof(ThemeContentColor));

    internal IBrush? ThemeGrooveBackground
    {
        get => GetValue(ThemeGrooveBackgroundProperty);
        set => SetValue(ThemeGrooveBackgroundProperty, value);
    }

    internal IBrush? ThemeContentColor
    {
        get => GetValue(ThemeContentColorProperty);
        set => SetValue(ThemeContentColorProperty, value);
    }

    #endregion

    /// <summary>
    /// Shows the loading indicator and suspends interaction without replacing the current bindings.
    /// </summary>
    public void StartLoading() => SetCurrentValue(IsLoadingProperty, true);

    /// <summary>
    /// Stops loading. The existing enabled state and its binding still determine whether input is available.
    /// </summary>
    public void StopLoading() => SetCurrentValue(IsLoadingProperty, false);
}
