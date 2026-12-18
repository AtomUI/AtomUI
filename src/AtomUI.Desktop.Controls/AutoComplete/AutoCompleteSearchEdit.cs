using Avalonia;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The <see cref="AbstractAutoComplete" /> whose text box is a <see cref="SearchEdit" /> with a search button.
/// The user can pick a suggestion or ask for a search with the entered text.
/// </summary>
public partial class AutoCompleteSearchEdit : CompactSpaceAwareAutoComplete
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SearchButtonStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<SearchButtonType> SearchButtonStyleProperty =
        SearchEdit.SearchButtonStyleProperty.AddOwner<AutoCompleteSearchEdit>();

    /// <summary>
    /// Identifies the <see cref="SearchButtonContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SearchButtonContentProperty =
        SearchEdit.SearchButtonContentProperty.AddOwner<AutoCompleteSearchEdit>();

    /// <summary>
    /// Identifies the <see cref="SearchButtonContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SearchButtonContentTemplateProperty =
        SearchEdit.SearchButtonContentTemplateProperty.AddOwner<AutoCompleteSearchEdit>();

    /// <summary>
    /// Identifies the <see cref="IsOperating" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOperatingProperty =
        SearchEdit.IsOperatingProperty.AddOwner<AutoCompleteSearchEdit>();

    /// <summary>
    /// Identifies the <see cref="IsSearchOnEnterEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSearchOnEnterEnabledProperty =
        SearchEdit.IsSearchOnEnterEnabledProperty.AddOwner<AutoCompleteSearchEdit>();
    
    /// <summary>
    /// The look of the search button at the end of the input: <see cref="SearchButtonType.Default" /> or
    /// <see cref="SearchButtonType.Primary" />. The value is passed to the inner search box.
    /// </summary>
    public SearchButtonType SearchButtonStyle
    {
        get => GetValue(SearchButtonStyleProperty);
        set => SetValue(SearchButtonStyleProperty, value);
    }

    /// <summary>
    /// Content shown next to the search icon. A null, empty or whitespace string shows just the icon.
    /// Share a data object with a template when several buttons need their own visual.
    /// </summary>
    public object? SearchButtonContent
    {
        get => GetValue(SearchButtonContentProperty);
        set => SetValue(SearchButtonContentProperty, value);
    }

    /// <summary>
    /// Template for the content next to the search icon. If null, the button can use its own content template.
    /// </summary>
    public IDataTemplate? SearchButtonContentTemplate
    {
        get => GetValue(SearchButtonContentTemplateProperty);
        set => SetValue(SearchButtonContentTemplateProperty, value);
    }

    /// <summary>
    /// Set to <see langword="true" /> while a search runs: the search button then shows its loading state and
    /// <see cref="SearchRequested" /> is not raised. The default is <see langword="false" />.
    /// </summary>
    public bool IsOperating
    {
        get => GetValue(IsOperatingProperty);
        set => SetValue(IsOperatingProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> raises <see cref="SearchRequested" /> when the user presses Enter in the input and
    /// the key press is not handled earlier; <see langword="false" /> leaves the search button as the only trigger.
    /// The default is <see langword="true" />.
    /// </summary>
    public bool IsSearchOnEnterEnabled
    {
        get => GetValue(IsSearchOnEnterEnabledProperty);
        set => SetValue(IsSearchOnEnterEnabledProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the user clicks the search button, or presses Enter in the input while
    /// <see cref="IsSearchOnEnterEnabled" /> is true and the key press is not handled earlier. It is not raised
    /// while <see cref="IsOperating" /> is true. The event bubbles up from the inner search box and carries the
    /// entered text.
    /// </summary>
    public event EventHandler<SearchRequestedEventArgs>? SearchRequested
    {
        add => AddHandler(SearchEdit.SearchRequestedEvent, value);
        remove => RemoveHandler(SearchEdit.SearchRequestedEvent, value);
    }

    #endregion
}
