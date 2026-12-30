using AtomUI.Desktop.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Select option rows, excluding group headers.
/// </summary>
public enum SelectPopupItemState
{
    /// <summary>
    /// The enabled, unselected candidate highlighted before a selection is committed.
    /// </summary>
    ActiveCandidate,
    /// <summary>
    /// A selected option.
    /// </summary>
    Selected,
}

/// <summary>
/// Applies setters to matching Select option rows, excluding group headers.
/// </summary>
public sealed partial class SelectPopupListItemStyle : Style
{
    /// <summary>
    /// Restricts this style to the specified state. Omit it to keep the complete semantic route.
    /// </summary>
    public SelectPopupItemState State
    {
        init
        {
            var option = Selector.Is<SelectCandidateListItem>().PropertyEquals(ListViewItem.IsGroupItemProperty, false);
            Selector = value switch
            {
                SelectPopupItemState.ActiveCandidate => option.PropertyEquals(ListViewItem.IsSelectedProperty, false)
                    .PropertyEquals(SelectCandidateListItem.IsActiveCandidateProperty, true)
                    .Not(static s => s.Class(StdPseudoClass.Disabled)),
                SelectPopupItemState.Selected => option.PropertyEquals(ListViewItem.IsSelectedProperty, true),
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }
    }
}
