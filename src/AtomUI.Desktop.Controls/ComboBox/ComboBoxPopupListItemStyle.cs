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
    /// <summary>
    /// An enabled, unselected item outside the pointer with no pending highlight.
    /// </summary>
    Rest,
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
            var item = Selector.PropertyEquals(ComboBoxItem.IsSelectedProperty, false)
                .Not(static s => s.Class(StdPseudoClass.Disabled));
            Selector = value switch
            {
                ComboBoxPopupItemState.Candidate => item.PropertyEquals(ComboBoxItem.IsCandidateSelectedProperty, true),
                ComboBoxPopupItemState.Rest => item.PropertyEquals(ComboBoxItem.IsCandidateSelectedProperty, false)
                    .Not(static s => s.Class(StdPseudoClass.PointerOver)),
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }
    }
}
