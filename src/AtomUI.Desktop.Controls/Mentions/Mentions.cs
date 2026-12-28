using System.Collections.Specialized;
using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.AsyncLoad;
using AtomUI.Controls.Utils;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DataLoad;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Icons.AntDesign;
using AtomUI.Input;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Metadata;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Multi-line text input that opens a list of candidates when one of the <see cref="TriggerPrefix" />
/// prefixes is typed. Picking a candidate inserts its text into the input. The candidates come from
/// <see cref="OptionsSource" />, filtered by the text typed after the trigger, or from
/// <see cref="OptionsAsyncLoader" />. <see cref="Value" /> holds the resulting plain text.
/// </summary>
[PseudoClasses(MentionPseudoClass.CandidatePopupOpen)]
public partial class Mentions : TemplatedControl,
                        IInputAffixes,
                        IMotionAwareControl,
                        IFormItemAware,
                        IInputControlStatusAware,
                        IInputControlStyleVariantAware,
                        ICustomizableSizeTypeAware,
                        IFormItemFeedbackAware
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="ClearIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ClearIconProperty =
        AvaloniaProperty.Register<Mentions, PathIcon?>(nameof(ClearIcon));
    
    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<Mentions, string?>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);
    
    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AvaloniaProperty.Register<Mentions, bool>(nameof(IsClearButtonEnabled));
    
    /// <summary>
    /// Identifies the <see cref="IsAutoFocus" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoFocusProperty =
        AvaloniaProperty.Register<Mentions, bool>(nameof(IsAutoFocus));
    
    /// <summary>
    /// Identifies the <see cref="IsAutoSize" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoSizeProperty =
        AvaloniaProperty.Register<Mentions, bool>(nameof(IsAutoSize));

    /// <summary>
    /// Identifies the <see cref="DefaultValue" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> DefaultValueProperty =
        AvaloniaProperty.Register<Mentions, string?>(nameof(DefaultValue));

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<MentionsPlacementMode> PlacementProperty =
        AvaloniaProperty.Register<Mentions, MentionsPlacementMode>(nameof(Placement), MentionsPlacementMode.Bottom);
    
    /// <summary>
    /// Identifies the <see cref="EmptyIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> EmptyIndicatorProperty =
        AvaloniaProperty.Register<Mentions, object?>(nameof(EmptyIndicator));
    
    /// <summary>
    /// Identifies the <see cref="EmptyIndicatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> EmptyIndicatorTemplateProperty =
        AvaloniaProperty.Register<Mentions, IDataTemplate?>(nameof(EmptyIndicatorTemplate));
    
    /// <summary>
    /// Identifies the <see cref="IsShowEmptyIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowEmptyIndicatorProperty =
        AvaloniaProperty.Register<Mentions, bool>(nameof(IsShowEmptyIndicator), true);
    
    /// <summary>
    /// Identifies the <see cref="EmptyIndicatorPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> EmptyIndicatorPaddingProperty =
        AvaloniaProperty.Register<Mentions, Thickness>(nameof(EmptyIndicatorPadding));
    
    /// <summary>
    /// Identifies the <see cref="TriggerPrefix" /> property.
    /// </summary>
    public static readonly StyledProperty<IList<string>?> TriggerPrefixProperty =
        AvaloniaProperty.Register<Mentions, IList<string>?>(nameof(TriggerPrefix));
    
    /// <summary>
    /// Identifies the <see cref="Split" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SplitProperty =
        AvaloniaProperty.Register<Mentions, string?>(nameof(Split));

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        AvaloniaProperty.Register<Mentions, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay);
    
    /// <summary>
    /// Identifies the <see cref="InnerLeftContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<Mentions>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AddOnDecoratedBox.InnerRightContentProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<Mentions>();

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="PlaceholderText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<Mentions, string?>(nameof(PlaceholderText));
    
    /// <summary>
    /// Identifies the <see cref="OptionsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<IMentionOption>?> OptionsSourceProperty =
        AvaloniaProperty.Register<Mentions, IEnumerable<IMentionOption>?>(nameof(OptionsSource));
    
    /// <summary>
    /// Identifies the <see cref="OptionTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OptionTemplateProperty =
        AvaloniaProperty.Register<Mentions, IDataTemplate?>(nameof(OptionTemplate));
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty = 
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="PreferredLines" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PreferredLinesProperty =
        TextArea.PreferredLinesProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="MinLines" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MinLinesProperty =
        TextArea.MinLinesProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="MaxLines" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxLinesProperty =
        TextArea.MaxLinesProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="OptionsAsyncLoader" /> property.
    /// </summary>
    public static readonly StyledProperty<IMentionOptionsAsyncLoader?> OptionsAsyncLoaderProperty =
        AvaloniaProperty.Register<Mentions, IMentionOptionsAsyncLoader?>(nameof(OptionsAsyncLoader));
    
    /// <summary>
    /// Identifies the <see cref="IsLoading" /> property.
    /// </summary>
    public static readonly DirectProperty<Mentions, bool> IsLoadingProperty =
        AvaloniaProperty.RegisterDirect<Mentions, bool>(
            nameof(IsLoading),
            o => o.IsLoading);
    
    /// <summary>
    /// Identifies the <see cref="MaxVisibleOptions" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxVisibleOptionsProperty =
        AvaloniaProperty.Register<Mentions, int>(nameof(MaxVisibleOptions), 10, validate: static count => count > 0);
    
    /// <summary>
    /// Identifies the <see cref="IsReadOnly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        TextArea.IsReadOnlyProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<Mentions, IValueFilter?>(nameof(Filter));
    
    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<Mentions, DefaultFilterValueSelector?>(
            nameof(FilterValueSelector));
    
    /// <summary>
    /// Identifies the <see cref="QueryDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> QueryDelayProperty =
        AvaloniaProperty.Register<Mentions, TimeSpan>(
            nameof(QueryDelay),
            TimeSpan.Zero,
            validate: IsValidQueryDelay);

    /// <summary>
    /// Identifies the <see cref="QueryTimeout" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> QueryTimeoutProperty =
        AvaloniaProperty.Register<Mentions, TimeSpan>(
            nameof(QueryTimeout),
            TimeSpan.FromSeconds(10),
            validate: static value => value == Timeout.InfiniteTimeSpan || IsValidQueryDelay(value));
    
    /// <summary>
    /// Identifies the <see cref="IsDropDownOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<Mentions, bool>(
            nameof(IsDropDownOpen));
    
    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<Mentions>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Mentions>();
    
    /// <summary>
    /// Icon for the button enabled by <see cref="IsClearButtonEnabled" />. When the control initializes with
    /// a <see langword="null" /> icon, it uses <c>CloseCircleFilled</c>.
    /// </summary>
    public PathIcon? ClearIcon
    {
        get => GetValue(ClearIconProperty);
        set => SetValue(ClearIconProperty, value);
    }
    
    /// <summary>
    /// The text of the input, with inserted candidates as plain text. The property binds two-way by default and
    /// receives data validation errors from its binding. While it is <see langword="null" /> when the control
    /// initializes, <see cref="DefaultValue" /> is assigned to it.
    /// </summary>
    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    /// <summary>
    /// Shows a clear button in the suffix of the input frame while <see langword="true" />. The value is passed
    /// to the inner text area.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }
    
    /// <summary>
    /// Moves focus to the input area when the control is loaded. The focus call is posted to the dispatcher.
    /// </summary>
    public bool IsAutoFocus
    {
        get => GetValue(IsAutoFocusProperty);
        set => SetValue(IsAutoFocusProperty, value);
    }
    
    /// <summary>
    /// Lets the height of the input area follow its text while <see langword="true" />, within the bounds of
    /// <see cref="MinLines" /> and <see cref="MaxLines" />. The value is passed to the inner text area.
    /// </summary>
    public bool IsAutoSize
    {
        get => GetValue(IsAutoSizeProperty);
        set => SetValue(IsAutoSizeProperty, value);
    }
    
    /// <summary>
    /// Text that becomes <see cref="Value" /> while <see cref="Value" /> is <see langword="null" /> when the
    /// control initializes. A change afterwards has no effect.
    /// </summary>
    public string? DefaultValue
    {
        get => GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    /// <summary>
    /// Side of the trigger character's line at which the candidate list opens:
    /// <see cref="MentionsPlacementMode.Bottom" /> places it below the line and
    /// <see cref="MentionsPlacementMode.Top" /> above it. In both cases the left edge of the list aligns with
    /// the trigger character. The default is <see cref="MentionsPlacementMode.Bottom" />.
    /// </summary>
    public MentionsPlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }
    
    /// <summary>
    /// Content shown for an empty list. The default indicator appears when both this value and
    /// <see cref="EmptyIndicatorTemplate" /> are null.
    /// </summary>
    [DependsOn(nameof(EmptyIndicatorTemplate))]
    public object? EmptyIndicator
    {
        get => GetValue(EmptyIndicatorProperty);
        set => SetValue(EmptyIndicatorProperty, value);
    }

    /// <summary>
    /// Template for the custom empty content.
    /// </summary>
    public IDataTemplate? EmptyIndicatorTemplate
    {
        get => GetValue(EmptyIndicatorTemplateProperty);
        set => SetValue(EmptyIndicatorTemplateProperty, value);
    }
    
    /// <summary>
    /// Shows the empty indicator when no candidate matches. The default is true.
    /// </summary>
    public bool IsShowEmptyIndicator
    {
        get => GetValue(IsShowEmptyIndicatorProperty);
        set => SetValue(IsShowEmptyIndicatorProperty, value);
    }
    
    /// <summary>
    /// Padding around the empty indicator. Defaults to the theme padding.
    /// </summary>
    public Thickness EmptyIndicatorPadding
    {
        get => GetValue(EmptyIndicatorPaddingProperty);
        set => SetValue(EmptyIndicatorPaddingProperty, value);
    }

    /// <summary>
    /// Nonempty prefixes that start a mention. The closest match ending at or before the caret wins.
    /// Ties use the longest prefix. The initial default is a list containing only <c>@</c>.
    /// </summary>
    public IList<string>? TriggerPrefix
    {
        get => GetValue(TriggerPrefixProperty);
        set => SetValue(TriggerPrefixProperty, value);
    }

    /// <summary>
    /// Separator between a mention and adjacent text. An empty or null value uses a space.
    /// Insertion reuses a separator already present and respects line boundaries.
    /// </summary>
    public string? Split
    {
        get => GetValue(SplitProperty);
        set => SetValue(SplitProperty, value);
    }

    /// <summary>
    /// The preferred host for the candidate list. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }
    
    /// <summary>
    /// Content shown in the add-on area at the left end of the input frame. The value is passed to the inner
    /// text area.
    /// </summary>
    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }
    
    /// <summary>
    /// Template that presents <see cref="InnerLeftContent" />. When it is <see langword="null" />, the content
    /// is shown without a template.
    /// </summary>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }

    /// <summary>
    /// Content shown in the add-on area at the right end of the input frame. The value is passed to the inner
    /// text area.
    /// </summary>
    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }
    
    /// <summary>
    /// Template that presents <see cref="InnerRightContent" />. When it is <see langword="null" />, the content
    /// is shown without a template.
    /// </summary>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }
    
    /// <summary>
    /// Appearance of the input frame: <c>Outlined</c>, <c>Filled</c> or <c>Borderless</c>. The value is passed
    /// to the inner text area.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// Status of the input frame, such as <c>Error</c> or <c>Warning</c>, which the inner text area shows in the
    /// color of its border. The value is passed to the inner text area.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
    
    /// <summary>
    /// Text that the input area shows while it contains no text. The value is passed to the inner text area.
    /// </summary>
    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }
    
    /// <summary>
    /// Local candidates. Observable collection changes update an open list. Reassign other collections
    /// after editing them. Loading remote candidates leaves this source and its binding intact.
    /// </summary>
    public IEnumerable<IMentionOption>? OptionsSource
    {
        get => GetValue(OptionsSourceProperty);
        set => SetValue(OptionsSourceProperty, value);
    }
    
    /// <summary>
    /// Template that presents one candidate in the list; its data type is <see cref="IMentionOption" />. The
    /// default theme supplies a template that shows the Header of the candidate as text.
    /// </summary>
    [InheritDataTypeFromItems(nameof(OptionsSource))]
    public IDataTemplate? OptionTemplate
    {
        get => GetValue(OptionTemplateProperty);
        set => SetValue(OptionTemplateProperty, value);
    }
    
    /// <summary>
    /// Enables the motion of the inner text area and of the candidate list while <see langword="true" />. The
    /// theme initializes the value from the Mentions <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Positive number of text rows that sets the height of the input area while <see cref="IsAutoSize" /> is
    /// <see langword="false" />. The value is passed to the inner text area. The default is 1.
    /// </summary>
    public int PreferredLines
    {
        get => GetValue(PreferredLinesProperty);
        set => SetValue(PreferredLinesProperty, value);
    }
    
    /// <summary>
    /// Lower limit for the height of the input area in text rows; a smaller height counts as this many rows.
    /// The value is passed to the inner text area.
    /// </summary>
    public int MinLines
    {
        get => GetValue(MinLinesProperty);
        set => SetValue(MinLinesProperty, value);
    }
    
    /// <summary>
    /// Upper limit for the height of the input area in text rows; a value that is not positive leaves the
    /// height unlimited. The value is passed to the inner text area.
    /// </summary>
    public int MaxLines
    {
        get => GetValue(MaxLinesProperty);
        set => SetValue(MaxLinesProperty, value);
    }
    
    /// <summary>
    /// Supplies candidates for each query in place of the local source and <see cref="Populating" />.
    /// Changing the query or loader, closing the list and detaching cancel the current request.
    /// </summary>
    public IMentionOptionsAsyncLoader? OptionsAsyncLoader
    {
        get => GetValue(OptionsAsyncLoaderProperty);
        set => SetValue(OptionsAsyncLoaderProperty, value);
    }
    
    private bool _isLoading;

    /// <summary>
    /// True while a query is waiting for debounce, the loader or manual completion. The popup shows
    /// a loading indicator in place of the candidate list during this time.
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        internal set => SetAndRaise(IsLoadingProperty, ref _isLoading, value);
    }
    
    /// <summary>
    /// Number of candidates the list shows before it scrolls. The popup is at most as high as this many candidate
    /// rows plus the popup padding. The default is 10. Only positive counts are valid.
    /// </summary>
    public int MaxVisibleOptions
    {
        get => GetValue(MaxVisibleOptionsProperty);
        set => SetValue(MaxVisibleOptionsProperty, value);
    }
    
    /// <summary>
    /// Makes the input read-only while <see langword="true" />. The inner text area then cannot take focus, so
    /// tab navigation skips the input.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }
    
    /// <summary>
    /// Decides whether a candidate matches the text typed after the trigger. It receives the candidate's filter
    /// text, see <see cref="FilterValueSelector" />, and the typed text, which is never blank. When it is
    /// <see langword="null" />, the control keeps a candidate when its filter text contains the typed text.
    /// The filter also runs over candidates that <see cref="OptionsAsyncLoader" /> loaded.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }
    
    /// <summary>
    /// Function that returns the text of a candidate that <see cref="Filter" /> matches against the typed text.
    /// When it is <see langword="null" />, the control uses the first non-<see langword="null" /> of the option's
    /// Header, Value and Key.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }
    
    /// <summary>
    /// Delay before each query. A new request restarts the delay. Zero, the default, starts immediately.
    /// Valid delays range from zero to 4,294,967,294 milliseconds.
    /// </summary>
    public TimeSpan QueryDelay
    {
        get => GetValue(QueryDelayProperty);
        set => SetValue(QueryDelayProperty, value);
    }

    /// <summary>
    /// Time limit for each asynchronous load, in the same range as <see cref="QueryDelay" />.
    /// Zero and <see cref="Timeout.InfiniteTimeSpan" /> disable the limit. The default is 10 seconds.
    /// On timeout, <see cref="OptionsLoaded" /> reports the timeout and the list stays empty.
    /// </summary>
    public TimeSpan QueryTimeout
    {
        get => GetValue(QueryTimeoutProperty);
        set => SetValue(QueryTimeoutProperty, value);
    }
    
    /// <summary>
    /// Opens the candidate list for the current query. A pinned popup rejects normal close requests.
    /// A disabled, read-only or hidden control cannot keep the list open.
    /// </summary>
    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }
    
    /// <summary>
    /// Keeps the candidate list open while <see langword="true" />: closing is refused, so setting
    /// <see cref="IsDropDownOpen" /> to <see langword="false" /> restores the previous value, and the popup
    /// does not pass pointer input on its surface through to the text area. Changing the value to
    /// <see langword="true" /> opens the list when it is closed. The value is relayed to the popup.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// Size preset of the input area, for example <c>Small</c>, <c>Middle</c> or <c>Large</c>. The value is passed
    /// to the inner text area.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="OptionClicked" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<MentionOptionClickedEventArgs> OptionClickedEvent =
        RoutedEvent.Register<Mentions, MentionOptionClickedEventArgs>(nameof(OptionClicked), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when a pointer chooses an enabled candidate, before <see cref="MentionInserting" />.
    /// Keyboard confirmation skips this event.
    /// </summary>
    public event EventHandler<MentionOptionClickedEventArgs> OptionClicked
    {
        add => AddHandler(OptionClickedEvent, value);
        remove => RemoveHandler(OptionClickedEvent, value);
    }

    /// <summary>
    /// Raised when a candidate is confirmed by pointer or keyboard. A handler may cancel the insertion
    /// or replace its text without changing the candidate.
    /// </summary>
    public event EventHandler<MentionInsertingEventArgs>? MentionInserting;

    /// <summary>
    /// Raised after the editor accepts the complete insertion.
    /// </summary>
    public event EventHandler<MentionInsertedEventArgs>? MentionInserted;

    /// <summary>
    /// Reports the current asynchronous result, including errors and timeouts, before it is displayed.
    /// Superseded requests raise no event.
    /// </summary>
    public event EventHandler<MentionOptionsLoadedEventArgs>? OptionsLoaded;
    /// <summary>
    /// Raised before local filtering. Call <c>SetOptions</c> on the event arguments with candidates or a task
    /// to supply the final results for this query.
    /// </summary>
    public event EventHandler<MentionsPopulatingEventArgs>? Populating;
    /// <summary>
    /// Reports the final candidates after a successful query, once loading has ended.
    /// </summary>
    public event EventHandler<MentionsPopulatedEventArgs>? Populated;
    /// <summary>
    /// Raised after <see cref="IsDropDownOpen" /> changed to <see langword="true" /> and before the candidate
    /// list opens. Cancelling the arguments keeps the list closed and restores <see cref="IsDropDownOpen" />.
    /// </summary>
    public event EventHandler<CancelEventArgs>? DropDownOpening;
    /// <summary>
    /// Raised after the candidate list opened. Focus returns to the text area right after the event.
    /// </summary>
    public event EventHandler? DropDownOpened;
    /// <summary>
    /// Raised after <see cref="IsDropDownOpen" /> changed to <see langword="false" /> and before the candidate
    /// list closes. Cancelling the arguments keeps the list open and restores <see cref="IsDropDownOpen" />.
    /// </summary>
    public event EventHandler<CancelEventArgs>? DropDownClosing;
    /// <summary>
    /// Raised after the candidate list closed and a pending populate was canceled.
    /// </summary>
    public event EventHandler? DropDownClosed;
    /// <summary>
    /// Raised when a different mention prefix or position becomes active, before loading its candidates.
    /// </summary>
    public event EventHandler<MentionCandidateTriggeredEventArgs>? CandidateTriggered;
    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsPopupLayoutTokenEnabledProperty =
        AvaloniaProperty.Register<Mentions, bool>(nameof(IsPopupLayoutTokenEnabled));
    
    internal static readonly DirectProperty<Mentions, double> MaxPopupHeightProperty =
        AvaloniaProperty.RegisterDirect<Mentions, double>(
            nameof(MaxPopupHeight),
            o => o.MaxPopupHeight,
            (o, v) => o.MaxPopupHeight = v);
    
    internal static readonly DirectProperty<Mentions, Thickness> PopupContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<Mentions, Thickness>(nameof(PopupContentPadding),
            o => o.PopupContentPadding,
            (o, v) => o.PopupContentPadding = v);
    
    internal static readonly DirectProperty<Mentions, PlacementMode> PopupPlacementProperty =
        AvaloniaProperty.RegisterDirect<Mentions, PlacementMode>(nameof(PopupPlacement),
            o => o.PopupPlacement,
            (o, v) => o.PopupPlacement = v);
    
    internal static readonly StyledProperty<FormValidateFeedback?> FormFeedbackProperty = 
        AvaloniaProperty.Register<Mentions, FormValidateFeedback?>(nameof(FormFeedback));

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<Mentions>();
    
    internal bool IsPopupLayoutTokenEnabled
    {
        get => GetValue(IsPopupLayoutTokenEnabledProperty);
        set => SetValue(IsPopupLayoutTokenEnabledProperty, value);
    }

    private double _maxPopupHeight;

    internal double MaxPopupHeight
    {
        get => _maxPopupHeight;
        set => SetAndRaise(MaxPopupHeightProperty, ref _maxPopupHeight, value);
    }
    
    private Thickness _popupContentPadding;

    internal Thickness PopupContentPadding
    {
        get => _popupContentPadding;
        set => SetAndRaise(PopupContentPaddingProperty, ref _popupContentPadding, value);
    }
    
    private PlacementMode _placementMode;

    internal PlacementMode PopupPlacement
    {
        get => _placementMode;
        set => SetAndRaise(PopupPlacementProperty, ref _placementMode, value);
    }
    
    /// <summary>
    /// The candidate list part of the template, found as <c>PART_CandidateList</c>. Assigning a list detaches
    /// the previous one and connects the new one to the control: its Commit and Cancel events and its items.
    /// Passing <see langword="null" /> only detaches the current list.
    /// </summary>
    protected ICandidateList? CandidateList
    {
        get => _candidateList;
        set
        {
            if (_candidateList != null)
            {
                _candidateList.Committed      -= HandleCandidateListCommitted;
                _candidateList.Canceled      -= HandleCandidateListCanceled;
                _candidateList.ItemsSource =  null;
                if (_candidateList is Primitives.CandidateList oldCandidateList)
                {
                    oldCandidateList.ItemEnabledResolver = null;
                }
            }

            _candidateList = value;

            if (_candidateList != null)
            {
                _candidateList.Committed      += HandleCandidateListCommitted;
                _candidateList.Canceled      += HandleCandidateListCanceled;
                if (_candidateList is Primitives.CandidateList newCandidateList)
                {
                    newCandidateList.ItemEnabledResolver = IsOptionEnabled;
                }
                ApplyView(null);
            }
        }
    }
    
    internal FormValidateFeedback? FormFeedback
    {
        get => GetValue(FormFeedbackProperty);
        set => SetValue(FormFeedbackProperty, value);
    }

    internal FormValidateStatus FormStatus
    {
        get => GetValue(FormStatusProperty);
        private set => SetCurrentValue(FormStatusProperty, value);
    }
    #endregion
    
    #region 内部协作 API

    internal void NotifyTriggerChanged(MentionTrigger? previous)
    {
        if (_textArea?.Trigger is not { } current)
        {
            if (IsDropDownOpen)
            {
                SetCurrentValue(IsDropDownOpenProperty, false);
            }
            return;
        }
        if (!CanOpen())
        {
            return;
        }

        if (!IsDropDownOpen || previous?.Index != current.Index || previous?.Prefix != current.Prefix)
        {
            CandidateTriggered?.Invoke(this, new MentionCandidateTriggeredEventArgs(current.Prefix));
            if (_textArea?.Trigger != current)
            {
                return;
            }
        }

        if (IsDropDownOpen)
        {
            UpdatePopupAnchor();
            SchedulePopulateDropDown();
        }
        else
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
    }

    internal void NotifyTextAreaPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if(!e.Handled && e.Source is Visual source)
        {
            if (_popup?.IsInsidePopup(source) == true)
            {
                e.Handled = true;
                return;
            }
        }

        if (IsDropDownOpen)
        {
            if (e.Source is Control sourceControl)
            {
                var textArea = sourceControl.FindAncestorOfType<MentionTextArea>();
                if (textArea != null)
                {
                    return;
                }
            }
            else
            {
                IsDropDownOpen = false;
                e.Handled      = true;
            }
        }
        else
        {
            PseudoClasses.Set(StdPseudoClass.Pressed, true);
        }
    }

    internal void NotifyTextAreaPointerReleased(PointerReleasedEventArgs e)
    {
        if (!e.Handled && e.Source is Visual source)
        {
            if (_popup?.IsInsidePopup(source) == true || PseudoClasses.Contains(StdPseudoClass.Pressed))
            {
                e.Handled = true;
            }
        }

        PseudoClasses.Set(StdPseudoClass.Pressed, false);
        base.OnPointerReleased(e);
    }

    #endregion

    private static readonly IValueFilter DefaultFilter = ValueFilterFactory.BuildFilter(ValueFilterMode.Contains)!;
    private static readonly CandidatePopupLayoutTokenResourceKeys PopupLayoutTokenResourceKeys =
        new(MentionsTokenKey.OptionHeight, MentionsTokenKey.PopupContentPadding);
    private OwnerTokenSet? _popupLayoutTokens;
    private double _itemHeight;

    private EventHandler? _formValueChanged;

    // Shared by the candidate list (availability and container IsEnabled) and the open-time pre-selection.
    private static readonly Func<object?, bool> IsOptionEnabled = item => item is not IMentionOption { IsEnabled: false };

    private MentionTextArea? _textArea;
    private Popup? _popup;
    private CompositeDisposable? _subscriptionsOnOpen;
    private ICandidateList? _candidateList;
    private DispatcherTimer? _delayTimer;
    private IReadOnlyList<IMentionOption>? _items;
    private IReadOnlyList<IMentionOption>? _queryResults;
    private IReadOnlyList<IMentionOption>? _view;
    private DropDownOpenChangeReason _dropDownOpenChangeReason;
    private long _populateRequestId;
    private IDisposable? _collectionChangeSubscription;
    private AsyncSearchLoadCoordinator<string?, MentionOptionsLoadResult>? _asyncLoadCoordinator;
    private IDisposable? _deactivationSubscription;

    private enum DropDownOpenChangeReason
    {
        None,
        InternalSync
    }
    
    static Mentions()
    {
        FocusableProperty.OverrideDefaultValue<Mentions>(true);
        LogicalFocusWithin.IsScopeHostProperty.OverrideDefaultValue<Mentions>(true);
        // The inner text area is the keyboard stop; the host would only add a stop with no visual.
        IsTabStopProperty.OverrideDefaultValue<Mentions>(false);
        PreferredLinesProperty.OverrideDefaultValue<Mentions>(1);
        
        IsDropDownOpenProperty.Changed.AddClassHandler<Mentions>((mentions,e) => mentions.HandleIsDropDownOpenChanged(e));
        PlacementProperty.Changed.AddClassHandler<Mentions>((mentions, _) => mentions.ConfigurePopupPlacement());
        OptionsSourceProperty.Changed.AddClassHandler<Mentions>((mentions, _) => mentions.HandleItemsSourceChanged());
        ValueProperty.Changed.AddClassHandler<Mentions>((mentions, args) => mentions.HandleValueChanged());
    }
    

    #region 生命周期

    /// <summary>
    /// Assigns <see cref="DefaultValue" /> to <see cref="Value" /> while <see cref="Value" /> is
    /// <see langword="null" />, a list containing only <c>@</c> to a <see langword="null" />
    /// <see cref="TriggerPrefix" /> and a <c>CloseCircleFilled</c> icon to a <see langword="null" />
    /// <see cref="ClearIcon" />, and then aligns the popup placement with <see cref="Placement" />.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Value == null)
        {
            SetCurrentValue(ValueProperty, DefaultValue);
        }

        if (TriggerPrefix == null)
        {
            SetCurrentValue(TriggerPrefixProperty, ["@"]);
        }

        if (ClearIcon == null)
        {
            SetCurrentValue(ClearIconProperty, new CloseCircleFilled());
        }
        ConfigurePopupPlacement();
    }

    /// <summary>
    /// Connects the template parts to the control: the text area (<c>PART_TextArea</c>) reports trigger
    /// requests to it, the candidate list (<c>PART_CandidateList</c>) shows the filtered candidates, and the
    /// popup (<c>PART_Popup</c>) follows <see cref="IsPopupPinnedOpen" />. Parts of a previous template are
    /// released first. When <see cref="IsDropDownOpen" /> is <see langword="true" />, the popup is opened
    /// again.
    /// </summary>
    /// <param name="e">
    /// The arguments of the event.
    /// </param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_textArea != null)
        {
            _textArea.Owner = null;
        }
        if (_popup != null)
        {
            ReleaseOpenSubscriptions();
            CancelPendingPopulate();
            _popup.Opened -= HandlePopupOpened;
            _popup.Closed -= HandlePopupClosed;
            _popup.OverlayInputPassThroughElement = null;
            _popup.CloseForLifecycle();
            ClearView();
        }

        _textArea     = e.NameScope.Find<MentionTextArea>("PART_TextArea");
        _popup        = e.NameScope.Find<Popup>("PART_Popup");
        CandidateList = e.NameScope.Find<ICandidateList>("PART_CandidateList");

        if (_textArea != null)
        {
            _textArea.Owner = this;
            _textArea.UpdateTrigger();
        }
        if (_popup != null)
        {
            _popup.Opened += HandlePopupOpened;
            _popup.Closed += HandlePopupClosed;
            UpdateInputPassThrough();
        }

        ConfigurePopupPlacement();
        if (IsDropDownOpen && this.IsAttachedToVisualTree())
        {
            OpenDropDown();
        }
    }

    /// <summary>
    /// Starts observing <see cref="OptionsSource" /> when it notifies of collection changes
    /// and subscribes to the deactivation of the window. It opens the candidate list while
    /// <see cref="IsPopupPinnedOpen" /> is <see langword="true" /> and the list is closed.
    /// </summary>
    /// <param name="e">
    /// The arguments of the event.
    /// </param>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_collectionChangeSubscription == null && OptionsSource is INotifyCollectionChanged notifyCollectionChanged)
        {
            _collectionChangeSubscription = notifyCollectionChanged.WeakSubscribe(ItemsCollectionChanged);
        }
        _deactivationSubscription =
            TopLevelDeactivation.Subscribe(TopLevel.GetTopLevel(this), HandleWindowDeactivated);
        if (IsDropDownOpen && _popup is { IsOpen: false })
        {
            OpenDropDown();
        }
        else if (IsPopupPinnedOpen && !IsDropDownOpen)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
    }

    /// <summary>
    /// Ends a pending populate, which is a running debounce delay or an asynchronous load, disposes the
    /// subscriptions taken on attach and while the popup was open, closes the popup and resets
    /// <see cref="IsDropDownOpen" /> without raising <see cref="DropDownClosing" />.
    /// </summary>
    /// <param name="e">
    /// The arguments of the event.
    /// </param>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        CancelPendingPopulate();
        ReleaseOpenSubscriptions();
        _collectionChangeSubscription?.Dispose();
        _collectionChangeSubscription = null;
        _deactivationSubscription?.Dispose();
        _deactivationSubscription = null;
        _popupLayoutTokens?.Dispose();
        _popupLayoutTokens = null;
        _popup?.CloseForLifecycle();
        _items = null;
        ClearView();
        if (IsDropDownOpen)
        {
            SetDropDownOpenFromInternalSync(false);
        }
    }

    /// <summary>
    /// Moves focus that reaches the control itself to the inner text area, which is the input and shows the
    /// focus frame. The host takes focus only programmatically, because it is not a tab stop.
    /// </summary>
    /// <param name="e">
    /// The arguments of the focus change.
    /// </param>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this) && _textArea is { } textArea)
        {
            textArea.Focus(e.NavigationMethod, e.KeyModifiers);
        }
    }

    /// <summary>
    /// Posts focus to the text area when the control is loaded while <see cref="IsAutoFocus" /> is
    /// <see langword="true" />, and synchronizes the candidate popup pseudo-class with
    /// <see cref="IsDropDownOpen" />.
    /// </summary>
    /// <param name="e">
    /// The arguments of the event.
    /// </param>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (IsAutoFocus)
        {
            Dispatcher.Post(() =>
            {
                if (IsLoaded && !IsReadOnly)
                {
                    _textArea?.Focus();
                }
            });
        }

        UpdatePseudoClasses();
    }

    /// <summary>
    /// Updates the popup layout and pin state, closes an unavailable input's popup and reapplies
    /// filtering or starts a new query when its settings change.
    /// </summary>
    /// <param name="change">
    /// The arguments of the property change.
    /// </param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPopupLayoutTokenEnabledProperty)
        {
            UpdatePopupLayoutTokenSubscription();
        }
        else if (change.Property == MaxVisibleOptionsProperty ||
                 change.Property == PopupContentPaddingProperty)
        {
            ConfigureMaxPopupHeight();
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            UpdateInputPassThrough();
            if (change.GetNewValue<bool>() && !IsDropDownOpen)
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
            }
        }
        else if (change.Property == IsReadOnlyProperty || change.Property == IsEffectivelyEnabledProperty ||
                 change.Property == IsVisibleProperty)
        {
            if (IsDropDownOpen && !CanOpen())
            {
                CloseForLifecycle();
            }
        }
        else if (change.Property == TriggerPrefixProperty || change.Property == SplitProperty)
        {
            _textArea?.UpdateTrigger();
        }
        else if (change.Property == OptionsAsyncLoaderProperty || change.Property == QueryDelayProperty ||
                 change.Property == QueryTimeoutProperty)
        {
            if (_popup?.IsOpen == true)
            {
                SchedulePopulateDropDown();
            }
        }
        else if (change.Property == FilterProperty || change.Property == FilterValueSelectorProperty)
        {
            if (IsDropDownOpen && !IsLoading)
            {
                RefreshView();
            }
        }
    }

    #endregion

    /// <summary>
    /// Calculates the maximum popup height from <see cref="MaxVisibleOptions" />, the minimum row height
    /// and the popup padding. The default theme resolves the layout tokens on first open and tracks changes
    /// until detach.
    /// Call the base method to keep the height bound to these values.
    /// </summary>
    protected virtual void ConfigureMaxPopupHeight()
    {
        MaxPopupHeight = _itemHeight * MaxVisibleOptions + PopupContentPadding.Top + PopupContentPadding.Bottom;
    }

    /// <summary>
    /// Raises the <see cref="DropDownOpening" /> event. The control calls it after <see cref="IsDropDownOpen" />
    /// changed to <see langword="true" /> and before the candidate list opens. Cancelling the arguments keeps
    /// the list closed and restores <see cref="IsDropDownOpen" />. Call the base method to raise the event.
    /// </summary>
    /// <param name="eventArgs">
    /// The arguments that a handler can cancel.
    /// </param>
    protected virtual void NotifyDropDownOpening(CancelEventArgs eventArgs)
    {
        DropDownOpening?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="DropDownOpened" /> event. The control calls it after the candidate list opened and
    /// before focus returns to the text area. Call the base method to raise the event.
    /// </summary>
    /// <param name="eventArgs">
    /// The arguments passed to the handlers.
    /// </param>
    protected virtual void NotifyDropDownOpened(EventArgs eventArgs)
    {
        DropDownOpened?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="DropDownClosing" /> event. The control calls it after <see cref="IsDropDownOpen" />
    /// changed to <see langword="false" /> and before the candidate list closes. Cancelling the arguments keeps
    /// the list open and restores <see cref="IsDropDownOpen" />. Call the base method to raise the event.
    /// </summary>
    /// <param name="eventArgs">
    /// The arguments that a handler can cancel.
    /// </param>
    protected virtual void NotifyDropDownClosing(CancelEventArgs eventArgs)
    {
        DropDownClosing?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="DropDownClosed" /> event. The control calls it after the candidate list closed and
    /// a pending populate was canceled. Call the base method to raise the event.
    /// </summary>
    /// <param name="eventArgs">
    /// The arguments passed to the handlers.
    /// </param>
    protected virtual void NotifyDropDownClosed(EventArgs eventArgs)
    {
        DropDownClosed?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Escape requests closure and F4 toggles the list. While the list is open and ready, it handles
    /// navigation and commits the active candidate on Enter. When closed, an unhandled Down key
    /// opens the list unless directional focus navigation needs it.
    /// </summary>
    /// <param name="e">
    /// The arguments of the key event.
    /// </param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || !CanOpen())
        {
            return;
        }

        if (IsDropDownOpen && e.Key == Key.Escape)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
            e.Handled = true;
        }
        else if (e.Key == Key.F4 || (!IsDropDownOpen && e.Key == Key.Down &&
                 !this.IsAllowedXYNavigationMode(e.KeyDeviceType)))
        {
            SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            e.Handled = true;
        }
        else if (IsDropDownOpen && !IsLoading)
        {
            CandidateList?.ProcessKeyDown(e);
        }
    }

    /// <summary>
    /// Called before local filtering, while the query can still be taken over by a handler.
    /// Call the base method to raise <see cref="Populating" />.
    /// </summary>
    /// <param name="e">
    /// The arguments that a handler can cancel.
    /// </param>
    protected virtual void NotifyPopulating(MentionsPopulatingEventArgs e)
    {
        Populating?.Invoke(this, e);
    }

    /// <summary>
    /// Called after publishing the filtered list. Call the base method to raise <see cref="Populated" />.
    /// </summary>
    /// <param name="e">
    /// The arguments that carry the filtered candidates.
    /// </param>
    protected virtual void NotifyPopulated(MentionsPopulatedEventArgs e)
    {
        Populated?.Invoke(this, e);
    }

    #region 实现 FormItem 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value?.ToString());

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);
    void IFormItemFeedbackAware.SetFeedbackControl(FormValidateFeedback? value) => NotifySetFeedBackControl(value);

    /// <summary>
    /// Writes the value that a FormItem hands over into the input by setting <see cref="Value" /> with
    /// <c>SetCurrentValue</c>, which keeps a binding on <see cref="Value" /> in place. Call the base method
    /// to apply the value.
    /// </summary>
    /// <param name="value">
    /// The text to show, or <see langword="null" /> to clear the input.
    /// </param>
    protected virtual void NotifySetFormValue(string? value)
    {
        SetCurrentValue(ValueProperty, value);
    }

    /// <summary>
    /// Reads the value that a FormItem validates and submits.
    /// </summary>
    /// <returns>
    /// The current <see cref="Value" />.
    /// </returns>
    protected virtual string? NotifyGetFormValue()
    {
        return Value;
    }

    /// <summary>
    /// Clears the input when a FormItem asks for it: <see cref="Value" /> is set to <see langword="null" />
    /// with <c>SetCurrentValue</c>, which keeps a binding on <see cref="Value" /> in place. Call the base
    /// method to clear the input.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(ValueProperty, null);
    }

    /// <summary>
    /// Stores the validation result that a FormItem reports in <c>FormStatus</c>; an unchanged status is not
    /// set again. Call the base method to apply the status.
    /// </summary>
    /// <param name="status">
    /// The validation status of the FormItem.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
        if (FormStatus != status)
        {
            SetCurrentValue(FormStatusProperty, status);
        }
    }

    /// <summary>
    /// Stores the feedback control that a FormItem hands over, which the theme passes to the inner text area.
    /// Call the base method to apply the value.
    /// </summary>
    /// <param name="value">
    /// The feedback control, or <see langword="null" /> to remove the current one.
    /// </param>
    protected virtual void NotifySetFeedBackControl(FormValidateFeedback? value)
    {
        FormFeedback = value;
    }

    #endregion

    #region 属性变更处理

    private static bool IsValidQueryDelay(TimeSpan value) => value >= TimeSpan.Zero && value.TotalMilliseconds <= uint.MaxValue - 1;

    private void HandleValueChanged()
    {
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    private void HandleIsDropDownOpenChanged(AvaloniaPropertyChangedEventArgs e)
    {
        bool oldValue = (bool)e.OldValue!;
        bool newValue = (bool)e.NewValue!;

        if (_dropDownOpenChangeReason == DropDownOpenChangeReason.InternalSync)
        {
            UpdatePseudoClasses();
            return;
        }

        if ((newValue && !CanOpen()) || (!newValue && IsPopupPinnedOpen))
        {
            SetDropDownOpenFromInternalSync(oldValue);
            return;
        }

        var args = new CancelEventArgs();
        if (newValue)
        {
            NotifyDropDownOpening(args);
        }
        else
        {
            NotifyDropDownClosing(args);
        }

        if (IsDropDownOpen != newValue)
        {
            return;
        }
        if (args.Cancel)
        {
            SetDropDownOpenFromInternalSync(oldValue);
        }
        else if (newValue)
        {
            OpenDropDown();
        }
        else
        {
            CancelPendingPopulate();
            if (_popup?.IsOpen == true)
            {
                _popup.IsOpen = false;
            }
        }
        UpdatePseudoClasses();
    }

    private void HandleItemsSourceChanged()
    {
        _collectionChangeSubscription?.Dispose();
        _collectionChangeSubscription = null;
        if (this.IsAttachedToVisualTree() && OptionsSource is INotifyCollectionChanged source)
        {
            _collectionChangeSubscription = source.WeakSubscribe(ItemsCollectionChanged);
        }

        _items = null;
        if (IsDropDownOpen && OptionsAsyncLoader == null && !IsLoading && _queryResults == null)
        {
            RefreshView();
        }
    }

    #endregion

    #region 布局和状态同步

    private void ConfigurePopupPlacement()
    {
        if (Placement == MentionsPlacementMode.Bottom)
        {
            PopupPlacement = PlacementMode.BottomEdgeAlignedLeft;
        }
        else
        {
            PopupPlacement = PlacementMode.TopEdgeAlignedLeft;
        }
        UpdatePopupAnchor();
    }

    private void UpdatePopupLayoutTokenSubscription()
    {
        if (IsPopupLayoutTokenEnabled)
        {
            // The first open reads the current theme before measurement. Keep the same
            // observation across subsequent opens until the control leaves the tree.
            if (_popupLayoutTokens != null || !IsDropDownOpen)
            {
                return;
            }
            _popupLayoutTokens = PopupLayoutTokenResourceKeys.Observe(this, RefreshPopupLayout);
        }
        else
        {
            _popupLayoutTokens?.Dispose();
            _popupLayoutTokens = null;
        }
        RefreshPopupLayout();
    }

    private void RefreshPopupLayout()
    {
        var previousRowHeight = _itemHeight;
        _itemHeight = CandidatePopupLayoutTokenResourceKeys.ReadLength(_popupLayoutTokens?.GetValue(0), _itemHeight) ?? 0;
        var padding = CandidatePopupLayoutTokenResourceKeys.ReadPadding(_popupLayoutTokens?.GetValue(1), PopupContentPadding);
        if (padding != PopupContentPadding)
        {
            PopupContentPadding = padding;
        }
        else if (!previousRowHeight.Equals(_itemHeight))
        {
            ConfigureMaxPopupHeight();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(MentionPseudoClass.CandidatePopupOpen, IsDropDownOpen);
    }

    #endregion

    #region 下拉状态管理

    private void SetDropDownOpenFromInternalSync(bool value)
    {
        if (IsDropDownOpen == value)
        {
            UpdatePseudoClasses();
            return;
        }

        _dropDownOpenChangeReason = DropDownOpenChangeReason.InternalSync;
        try
        {
            SetCurrentValue(IsDropDownOpenProperty, value);
        }
        finally
        {
            _dropDownOpenChangeReason = DropDownOpenChangeReason.None;
        }
        UpdatePseudoClasses();
    }

    private bool CanOpen() => IsEffectivelyEnabled && IsVisible && IsEffectivelyVisible && !IsReadOnly;

    private void OpenDropDown()
    {
        if (_popup is not { } popup || !this.IsAttachedToVisualTree())
        {
            return;
        }
        if (!CanOpen())
        {
            CloseForLifecycle();
            return;
        }

        UpdatePopupLayoutTokenSubscription();
        UpdatePopupAnchor();
        popup.CancelCloseAnimation();
        popup.IsOpen = true;
    }

    private void CloseForLifecycle()
    {
        CancelPendingPopulate();
        _popup?.CloseForLifecycle();
        if (IsDropDownOpen)
        {
            SetDropDownOpenFromInternalSync(false);
        }
    }

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        ReleaseOpenSubscriptions();
        var subscriptions = new CompositeDisposable();
        _subscriptionsOnOpen = subscriptions;
        LayoutUpdated += HandleOpenLayoutUpdated;
        this.SubscribeAncestorIsVisible(HandleAncestorVisibility, subscriptions);
        if (!ReferenceEquals(subscriptions, _subscriptionsOnOpen))
        {
            return;
        }

        var request = _populateRequestId;
        NotifyDropDownOpened(EventArgs.Empty);
        if (IsDropDownOpen && request == _populateRequestId)
        {
            _textArea?.Focus();
            SchedulePopulateDropDown();
        }
    }

    private void ReleaseOpenSubscriptions()
    {
        LayoutUpdated -= HandleOpenLayoutUpdated;
        _subscriptionsOnOpen?.Dispose();
        _subscriptionsOnOpen = null;
    }

    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        ReleaseOpenSubscriptions();
        CancelPendingPopulate();
        ClearView();
        if (IsDropDownOpen)
        {
            SetDropDownOpenFromInternalSync(false);
        }
        NotifyDropDownClosed(EventArgs.Empty);
    }

    private void HandleAncestorVisibility(bool visible)
    {
        if (!visible && IsDropDownOpen)
        {
            CloseForLifecycle();
        }
    }

    private void HandleWindowDeactivated(object? sender, EventArgs e)
    {
        SetCurrentValue(IsDropDownOpenProperty, false);
    }

    private void UpdateInputPassThrough()
    {
        if (_popup != null)
        {
            _popup.OverlayInputPassThroughElement = IsPopupPinnedOpen ? null : _textArea;
        }
    }

    private void HandleOpenLayoutUpdated(object? sender, EventArgs e) => UpdatePopupAnchor();

    private void UpdatePopupAnchor()
    {
        if (_popup is not { } popup || !IsDropDownOpen)
        {
            return;
        }

        var bounds = _textArea?.GetTriggerBounds(this);
        var x = bounds?.X ?? 0;
        // The popup may flip to either side of the trigger line. A vertical offset
        // based on the full editor height only describes the requested side.
        Rect? line = bounds is { } anchor
            ? new Rect(0, anchor.Y, Bounds.Width, anchor.Height)
            : null;
        if (!popup.HorizontalOffset.Equals(x))
        {
            popup.HorizontalOffset = x;
        }
        if (popup.PlacementRect != line)
        {
            popup.PlacementRect = line;
        }
    }

    #endregion

    #region 候选交互

    private void HandleCandidateListCommitted(object? sender, CandidateEventArgs e)
    {
        if (!IsDropDownOpen || IsLoading || !CanOpen() ||
            !ReferenceEquals(sender, CandidateList) || e.Item is not IMentionOption { IsEnabled: true } option)
        {
            return;
        }

        if (_textArea is not { Trigger: { } trigger } editor)
        {
            return;
        }

        var request = _populateRequestId;
        var text = editor.Text;
        bool IsCurrent() => request == _populateRequestId && ReferenceEquals(_textArea, editor) &&
                            editor.Trigger == trigger && editor.Text == text && option.IsEnabled &&
                            IsDropDownOpen && CanOpen();

        if (e.IsPointerCommit)
        {
            RaiseEvent(new MentionOptionClickedEventArgs(option, trigger.Prefix));
            if (!IsCurrent())
            {
                return;
            }
        }

        var value = option.Value?.ToString() ?? option.Header?.ToString() ?? string.Empty;
        var inserting = new MentionInsertingEventArgs(option, trigger.Prefix, value);
        MentionInserting?.Invoke(this, inserting);
        if (inserting.Cancel || !IsCurrent() || !editor.TryInsertMentionOption(inserting.Text))
        {
            return;
        }

        SetCurrentValue(IsDropDownOpenProperty, false);
        editor.Focus();
        MentionInserted?.Invoke(this, new MentionInsertedEventArgs(option, trigger.Prefix, inserting.Text));
    }

    private void HandleCandidateListCanceled(object? sender, CandidateEventArgs e)
    {
        SetCurrentValue(IsDropDownOpenProperty, false);
        _textArea?.Focus();
    }

    #endregion

    #region 候选填充

    private void CancelPendingPopulate()
    {
        InvalidateQuery();
        IsLoading = false;
        if (_delayTimer != null)
        {
            _delayTimer.Stop();
            _delayTimer.Tick -= PopulateDropDown;
            _delayTimer = null;
        }
    }

    private void InvalidateQuery()
    {
        _populateRequestId++;
        _delayTimer?.Stop();
        _asyncLoadCoordinator?.Cancel();
    }

    private void SchedulePopulateDropDown()
    {
        if (!IsDropDownOpen || _popup?.IsOpen != true)
        {
            return;
        }

        InvalidateQuery();
        var request = _populateRequestId;
        _queryResults = null;
        var delay = QueryDelay;
        if (OptionsAsyncLoader != null || delay > TimeSpan.Zero)
        {
            ClearView();
            IsLoading = true;
        }
        if (request != _populateRequestId)
        {
            return;
        }
        if (delay > TimeSpan.Zero)
        {
            if (_delayTimer == null)
            {
                _delayTimer = new DispatcherTimer();
                _delayTimer.Tick += PopulateDropDown;
            }
            _delayTimer.Interval = delay;
            _delayTimer.Start();
        }
        else
        {
            PopulateDropDown(this, EventArgs.Empty);
        }
    }

    private void PopulateDropDown(object? sender, EventArgs e)
    {
        _delayTimer?.Stop();
        var request = _populateRequestId;
        var predicate = _textArea?.Trigger?.Predicate;
        if (OptionsAsyncLoader is { } loader)
        {
            _ = PopulateAsync(predicate, request,
                (text, token) => loader.LoadAsync(text, token).WaitAsync(token));
            return;
        }

        if (Populating != null || GetType() != typeof(Mentions))
        {
            var args = new MentionsPopulatingEventArgs(predicate);
            IsLoading = true;
            if (request != _populateRequestId)
            {
                return;
            }
            try
            {
                NotifyPopulating(args);
            }
            catch
            {
                if (request == _populateRequestId)
                {
                    IsLoading = false;
                }
                throw;
            }
            if (request != _populateRequestId)
            {
                return;
            }
            if (args.PendingOptions is { } task)
            {
                ClearView();
                if (request == _populateRequestId)
                {
                    _ = PopulateAsync(predicate, request, async (_, token) =>
                        new MentionOptionsLoadResult { Data = await task.WaitAsync(token) });
                }
                return;
            }
            if (args.Options is { } options)
            {
                _queryResults = options;
            }
            else if (args.Cancel)
            {
                ClearView();
                if (request == _populateRequestId)
                {
                    IsLoading = false;
                }
                return;
            }
        }
        PublishResults(request);
    }

    private async Task PopulateAsync(string? predicate, long request,
                                    Func<string?, CancellationToken, Task<MentionOptionsLoadResult>> load)
    {
        _asyncLoadCoordinator ??= new();
        _asyncLoadCoordinator.Timeout = QueryTimeout;
        var outcome = await _asyncLoadCoordinator.LoadAsync(predicate, load);
        if (outcome.IsSkipped || request != _populateRequestId)
        {
            return;
        }

        var result = outcome.Result ?? new MentionOptionsLoadResult
        {
            UserFriendlyMessage = outcome.Error?.Message,
            StatusCode = outcome.Status switch
            {
                AsyncLoadStatus.TimedOut  => RpcStatusCode.Timeout,
                AsyncLoadStatus.Cancelled => RpcStatusCode.Cancelled,
                _                         => RpcStatusCode.Unknown
            }
        };

        IsLoading = false;
        if (request == _populateRequestId)
        {
            OptionsLoaded?.Invoke(this, new MentionOptionsLoadedEventArgs(predicate, result));
        }
        if (request == _populateRequestId && result.IsSuccess)
        {
            _queryResults = result.Data?.ToArray() ?? Array.Empty<IMentionOption>();
            PublishResults(request);
        }
    }

    private void PublishResults(long request)
    {
        RefreshView();
        if (request != _populateRequestId)
        {
            return;
        }
        IsLoading = false;
        if (request == _populateRequestId)
        {
            var options = _view is IMentionOption[] array ? Array.AsReadOnly(array) : _view;
            NotifyPopulated(new MentionsPopulatedEventArgs(options ?? Array.Empty<IMentionOption>()));
        }
    }

    #endregion

    #region 数据视图

    private void ItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _items = null;
        if (IsDropDownOpen && OptionsAsyncLoader == null && _queryResults == null && !IsLoading)
        {
            RefreshView();
        }
    }

    private void ClearView()
    {
        _queryResults = null;
        _view = null;
        if (_candidateList != null)
        {
            _candidateList.ItemsSource = null;
            _candidateList.ActiveItem = null;
            _candidateList.SelectedItem = null;
        }
    }

    private void RefreshView()
    {
        var source = _queryResults;
        if (source == null && OptionsAsyncLoader == null)
        {
            source = _items ??= OptionsSource?.ToArray();
        }
        if (source == null)
        {
            ClearView();
            return;
        }

        var predicate = _textArea?.Trigger?.Predicate;
        if (_queryResults is not null || string.IsNullOrEmpty(predicate))
        {
            _view = source;
        }
        else
        {
            var filter = Filter ?? DefaultFilter;
            var selector = FilterValueSelector;
            var request = _populateRequestId;
            List<IMentionOption>? matches = null;
            for (var i = 0; i < source.Count; i++)
            {
                var item = source[i];
                var key = selector == null
                    ? item.Header?.ToString() ?? item.Value?.ToString() ?? item.Key
                    : selector(item)?.ToString();
                if (filter.Filter(key, predicate))
                {
                    matches?.Add(item);
                }
                else if (matches == null)
                {
                    // If every item matches, reuse the snapshot and the realized rows.
                    matches = new List<IMentionOption>(i);
                    for (var before = 0; before < i; before++)
                    {
                        matches.Add(source[before]);
                    }
                }
            }
            if (request != _populateRequestId || !ReferenceEquals(source, _queryResults ?? _items))
            {
                return;
            }
            _view = matches == null ? source : matches.AsReadOnly();
        }

        ApplyView(_candidateList?.ActiveItem);
    }

    private void ApplyView(object? previous)
    {
        if (_candidateList is not { } list || _view == null)
        {
            return;
        }

        if (ReferenceEquals(list.ItemsSource, _view) && previous is IMentionOption { IsEnabled: true })
        {
            return;
        }

        IMentionOption? active = null;
        for (var i = 0; i < _view.Count; i++)
        {
            var item = _view[i];
            if (item.IsEnabled)
            {
                active ??= item;
                if (previous == null || ReferenceEquals(previous, item))
                {
                    active = item;
                    break;
                }
            }
        }
        list.ItemsSource = _view;
        list.ActiveItem = active;
    }

    #endregion
}
