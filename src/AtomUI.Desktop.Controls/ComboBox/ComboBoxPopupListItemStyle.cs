using AtomUI.Desktop.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// ComboBox options in the open popup.
/// </summary>
public enum ComboBoxPopupItemState
{
    /// <summary>
    /// An enabled, unselected item highlighted before the pending selection is committed.
    /// </summary>
    Candidate,
}

/// <summary>
/// Applies setters to matching ComboBox options in the open popup.
/// </summary>
public sealed partial class ComboBoxPopupListItemStyle : Style
{
    /// <summary>
    /// Restricts this style to the specified state. Omit it to keep the complete semantic route.
    /// </summary>
    public ComboBoxPopupItemState State
    {
        init
        {
            if (value != ComboBoxPopupItemState.Candidate)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            Selector = Selector.PropertyEquals(ComboBoxItem.IsSelectedProperty, false)
                .PropertyEquals(ComboBoxItem.IsCandidateSelectedProperty, true)
                .Not(static s => s.Class(StdPseudoClass.Disabled));
        }
    }
}
