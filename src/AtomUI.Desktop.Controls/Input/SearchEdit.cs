using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The look of the search button at the end of a <see cref="SearchEdit" />.
/// </summary>
public enum SearchButtonType
{
    /// <summary>
    /// The search button has the look of a default button.
    /// </summary>
    Default,
    /// <summary>
    /// The search button has the look of a primary button.
    /// </summary>
    Primary
}

/// <summary>
/// A <see cref="LineEdit" /> with a search button attached to the end of the input. Clicking the button raises
/// <see cref="SearchRequested" />; pressing Enter raises it as well while <see cref="IsSearchOnEnterEnabled" />
/// is <see langword="true" />.
/// </summary>
public partial class SearchEdit : LineEdit
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SearchButtonStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<SearchButtonType> SearchButtonStyleProperty =
        AvaloniaProperty.Register<SearchEdit, SearchButtonType>(nameof(SearchButtonStyle));

    /// <summary>
    /// Identifies the <see cref="SearchButtonContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SearchButtonContentProperty =
        AvaloniaProperty.Register<SearchEdit, object?>(nameof(SearchButtonContent));

    /// <summary>
    /// Identifies the <see cref="SearchButtonContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SearchButtonContentTemplateProperty =
        AvaloniaProperty.Register<SearchEdit, IDataTemplate?>(nameof(SearchButtonContentTemplate));

    /// <summary>
    /// Identifies the <see cref="IsOperating" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOperatingProperty =
        AvaloniaProperty.Register<SearchEdit, bool>(nameof(IsOperating));

    /// <summary>
    /// Identifies the <see cref="SearchButtonTheme" /> property.
    /// </summary>
    public static readonly StyledProperty<ControlTheme?> SearchButtonThemeProperty =
        AvaloniaProperty.Register<SearchEdit, ControlTheme?>(nameof(SearchButtonTheme));
    
    /// <summary>
    /// Identifies the <see cref="IsSearchOnEnterEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSearchOnEnterEnabledProperty =
        AvaloniaProperty.Register<SearchEdit, bool>(nameof(IsSearchOnEnterEnabled), true);

    /// <summary>
    /// The look of the search button at the end of the input: <see cref="SearchButtonType.Default" /> or
    /// <see cref="SearchButtonType.Primary" />. The value is passed to the inner search box. The default is
    /// <see cref="SearchButtonType.Default" />.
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
    /// The theme of the search button at the end of the input. The value is passed to the inner search box. When the
    /// property is not set, the control theme supplies its own search button theme.
    /// </summary>
    public ControlTheme? SearchButtonTheme
    {
        get => GetValue(SearchButtonThemeProperty);
        set => SetValue(SearchButtonThemeProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> raises <see cref="SearchRequested" /> when the user presses Enter in the input and the
    /// key press is not handled earlier; <see langword="false" /> leaves the search button as the only trigger.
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
    /// Identifies the <see cref="SearchRequested" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<SearchRequestedEventArgs> SearchRequestedEvent =
        RoutedEvent.Register<SearchEdit, SearchRequestedEventArgs>(
            nameof(SearchRequested),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when the user clicks the search button, or presses Enter in the input while
    /// <see cref="IsSearchOnEnterEnabled" /> is <see langword="true" /> and the key press is neither handled nor
    /// suppressed. The event bubbles up the element tree. It is not raised while <see cref="IsOperating" /> is
    /// <see langword="true" />.
    /// </summary>
    /// <remarks>
    /// <see cref="SearchRequestedEventArgs.Query" /> carries the current text, an empty string when the input is empty,
    /// and <see cref="SearchRequestedEventArgs.Trigger" /> tells what started the search.
    /// </remarks>
    public event EventHandler<SearchRequestedEventArgs>? SearchRequested
    {
        add => AddHandler(SearchRequestedEvent, value);
        remove => RemoveHandler(SearchRequestedEvent, value);
    }

    #endregion
    
    #region 内部协作 API

    internal void RaiseSearchRequested(SearchTriggerSource trigger)
    {
        if (IsOperating)
        {
            return;
        }

        RaiseEvent(new SearchRequestedEventArgs(
            SearchRequestedEvent,
            this,
            Text ?? string.Empty,
            trigger));
    }

    #endregion

    private bool _enterPending;

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _enterPending = false;
        }
        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnEnterPressedUnhandled(KeyEventArgs args)
    {
        _enterPending = IsFocused && IsSearchOnEnterEnabled && !IsOperating;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_enterPending && (change.Property == IsFocusedProperty || change.Property == IsComposingProperty ||
            change.Property == IsOperatingProperty || change.Property == IsSearchOnEnterEnabledProperty ||
            change.Property == TemplateProperty))
        {
            _enterPending = false;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e.Key != Key.Enter || !_enterPending)
        {
            return;
        }
        _enterPending = false;
        if (!e.Handled && ReferenceEquals(e.Source, this) && IsFocused && !IsComposing && IsSearchOnEnterEnabled)
        {
            e.Handled = true;
            RaiseSearchRequested(SearchTriggerSource.EnterKey);
        }
    }
}
