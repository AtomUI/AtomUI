using AtomUI.Desktop.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// States of the standard numbered indicator while the step is in progress.
/// </summary>
public enum StepsItemIconState
{
    /// <summary>
    /// The step is in progress without an item hover highlight.
    /// </summary>
    Process,
    /// <summary>
    /// The step is in progress and the item theme has activated its hover highlight.
    /// </summary>
    ProcessHover
}

/// <summary>
/// Filters standard step indicators by status and item hover feedback.
/// </summary>
public sealed partial class StepsItemIconStyle : Style
{
    /// <summary>
    /// Restricts the style to a numbered process indicator. Custom icons, dots and panels are excluded.
    /// </summary>
    public StepsItemIconState State
    {
        init
        {
            var hover = value switch
            {
                StepsItemIconState.Process => false,
                StepsItemIconState.ProcessHover => true,
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
            Selector = Selector.PropertyEquals(StepsItemIndicator.StatusProperty, StepsStatus.Process)
                .PropertyEquals(StepsItemIndicator.IsCustomProperty, false)
                .PropertyEquals(StepsItemIndicator.IsItemHoverProperty, hover)
                .Not(static s => s.PropertyEquals(StepsItemIndicator.TypeProperty, StepsType.Dot))
                .Not(static s => s.PropertyEquals(StepsItemIndicator.TypeProperty, StepsType.OutlineDot))
                .Not(static s => s.PropertyEquals(StepsItemIndicator.TypeProperty, StepsType.Inline))
                .Not(static s => s.PropertyEquals(StepsItemIndicator.TypeProperty, StepsType.Panel));
        }
    }
}
