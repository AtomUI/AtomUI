using AtomUI.Desktop.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// Cascader column options, excluding search results.
/// </summary>
public enum CascaderPopupItemState
{
    /// <summary>
    /// The current candidate in a column, before expansion.
    /// </summary>
    Candidate,
    /// <summary>
    /// An expanded option on the open path.
    /// </summary>
    Expanded,
}

/// <summary>
/// Applies setters to matching Cascader column options, excluding search results.
/// </summary>
public sealed partial class CascaderPopupListItemStyle : Style
{
    /// <summary>
    /// Restricts this style to the specified state. Omit it to keep the complete semantic route.
    /// </summary>
    public CascaderPopupItemState State
    {
        init
        {
            var option = Selector.Is<CascaderViewItem>();
            Selector = value switch
            {
                CascaderPopupItemState.Candidate => option.PropertyEquals(CascaderViewItem.IsExpandedProperty, false)
                    .PropertyEquals(CascaderViewItem.IsCandidateSelectedProperty, true),
                CascaderPopupItemState.Expanded => option.PropertyEquals(CascaderViewItem.IsExpandedProperty, true),
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }
    }
}
