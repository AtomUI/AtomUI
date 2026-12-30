using AtomUI.Desktop.Controls.Primitives;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// The suggestion states shared by the three auto-complete editors.
/// </summary>
public enum AutoCompletePopupItemState
{
    /// <summary>
    /// An enabled suggestion with no selection, pointer or keyboard highlight.
    /// </summary>
    Rest,
    /// <summary>
    /// The enabled suggestion selected in the popup.
    /// </summary>
    Selected
}

internal static class AutoCompletePopupSelectors
{
    internal static Selector Filter(Selector? selector, AutoCompletePopupItemState state)
    {
        var item = selector.Not(static s => s.Class(StdPseudoClass.Disabled));
        return state switch
        {
            AutoCompletePopupItemState.Rest => item.PropertyEquals(CandidateListItem.IsSelectedProperty, false)
                .PropertyEquals(CandidateListItem.IsActiveCandidateProperty, false)
                .Not(static s => s.Class(StdPseudoClass.PointerOver)),
            AutoCompletePopupItemState.Selected => item.PropertyEquals(CandidateListItem.IsSelectedProperty, true),
            _ => throw new ArgumentOutOfRangeException(nameof(state))
        };
    }
}

/// <summary>
/// Filters the suggestions of AutoComplete by their current selection state.
/// </summary>
public sealed partial class AutoCompletePopupListItemStyle : Style
{
    /// <summary>
    /// Restricts the style to matching suggestions. Omit it to style every suggestion.
    /// </summary>
    public AutoCompletePopupItemState State
    {
        init => Selector = AutoCompletePopupSelectors.Filter(Selector, value);
    }
}

/// <summary>
/// Filters the suggestions of AutoCompleteSearchEdit by their current selection state.
/// </summary>
public sealed partial class AutoCompleteSearchEditPopupListItemStyle : Style
{
    /// <summary>
    /// Restricts the style to matching suggestions. Omit it to style every suggestion.
    /// </summary>
    public AutoCompletePopupItemState State
    {
        init => Selector = AutoCompletePopupSelectors.Filter(Selector, value);
    }
}

/// <summary>
/// Filters the suggestions of AutoCompleteTextArea by their current selection state.
/// </summary>
public sealed partial class AutoCompleteTextAreaPopupListItemStyle : Style
{
    /// <summary>
    /// Restricts the style to matching suggestions. Omit it to style every suggestion.
    /// </summary>
    public AutoCompletePopupItemState State
    {
        init => Selector = AutoCompletePopupSelectors.Filter(Selector, value);
    }
}
