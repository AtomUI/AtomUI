using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// The two layers of the count indicator in its resting appearance.
/// </summary>
public enum CountBadgeIndicatorState
{
    /// <summary>
    /// The fill behind the count.
    /// </summary>
    Surface,
    /// <summary>
    /// The presenter that displays the count.
    /// </summary>
    Label
}

/// <summary>
/// Styles the count indicator or one of its two visible layers.
/// </summary>
public sealed partial class CountBadgeIndicatorStyle : Style
{
    /// <summary>
    /// Identifies the existing background property of the indicator surface.
    /// </summary>
    public static readonly StyledProperty<IBrush?> BackgroundProperty = Border.BackgroundProperty;

    /// <summary>
    /// Identifies the existing foreground property of the count label.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty = ContentPresenter.ForegroundProperty;

    /// <summary>
    /// Selects the direct surface or label child. Omit it to keep the indicator panel as the target.
    /// </summary>
    public CountBadgeIndicatorState State
    {
        init
        {
            Selector = value switch
            {
                CountBadgeIndicatorState.Surface => Selector!.Child().OfType<Border>(),
                CountBadgeIndicatorState.Label => Selector!.Child().OfType<ContentPresenter>(),
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }
    }
}
