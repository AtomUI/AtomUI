using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Data;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Input;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaTextBox = Avalonia.Controls.TextBox;
using ItemCollection = AtomUI.Collections.ItemCollection;

/// <summary>
/// Side of the input on which the candidate drop-down is placed.
/// </summary>
public enum AutoCompletePlacementMode
{
    /// <summary>
    /// Places the candidate drop-down above the input, aligned with its left edge.
    /// </summary>
    Top,
    /// <summary>
    /// Places the candidate drop-down below the input, aligned with its left edge. This is the default placement.
    /// </summary>
    Bottom
}

/// <summary>
/// Base class for input controls that match the typed text against a list of options and show the matches
/// in a candidate drop-down. The template supplies the text box, the popup and the candidate list.
/// </summary>
[PseudoClasses(AutoCompletePseudoClass.CandidatePopupOpen)]
public abstract partial class AbstractAutoComplete : TemplatedControl,
                                                     IInputAffixes,
                                                     ICustomizableSizeTypeAware,
                                                     IMotionAwareControl,
                                                     IFormItemAware,
                                                     IInputControlStatusAware,
                                                     IInputControlStyleVariantAware,
                                                     IFormItemFeedbackAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="ClearIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ClearIconProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, PathIcon?>(nameof(ClearIcon));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="CaretIndex" /> property.
    /// </summary>
    public static readonly StyledProperty<int> CaretIndexProperty =
        AvaloniaTextBox.CaretIndexProperty.AddOwner<AbstractAutoComplete>(new(
            defaultValue: 0,
            defaultBindingMode: BindingMode.TwoWay));

    /// <summary>
    /// Identifies the <see cref="MinQueryLength" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MinQueryLengthProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, int>(
            nameof(MinQueryLength), 1,
            validate: static value => value >= 0);

    /// <summary>
    /// Identifies the <see cref="IsQueryEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsQueryEnabledProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsQueryEnabled), true);

    /// <summary>
    /// Identifies the <see cref="QueryDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> QueryDelayProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, TimeSpan>(
            nameof(QueryDelay),
            TimeSpan.Zero,
            validate: IsValidDelay);

    /// <summary>
    /// Identifies the <see cref="QueryTimeout" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> QueryTimeoutProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, TimeSpan>(
            nameof(QueryTimeout),
            TimeSpan.FromSeconds(10),
            validate: static value => value == Timeout.InfiniteTimeSpan || IsValidDelay(value));

    /// <summary>
    /// Identifies the <see cref="MaxLength" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxLengthProperty =
        AvaloniaTextBox.MaxLengthProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, string?>(nameof(Value),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsClearButtonEnabled));

    /// <summary>
    /// Identifies the <see cref="IsAutoFocus" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoFocusProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, bool>(nameof(IsAutoFocus));

    /// <summary>
    /// Identifies the <see cref="MaxVisibleOptions" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxVisibleOptionsProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, int>(nameof(MaxVisibleOptions), 10,
            validate: static count => count > 0);

    /// <summary>
    /// Identifies the <see cref="InnerLeftContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AddOnDecoratedBox.InnerRightContentProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="PlaceholderText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        TextBox.PlaceholderTextProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="PlaceholderForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> PlaceholderForegroundProperty =
        TextBox.PlaceholderForegroundProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="OptionsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<IAutoCompleteOption>?> OptionsSourceProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, IEnumerable<IAutoCompleteOption>?>(nameof(OptionsSource));

    /// <summary>
    /// Identifies the <see cref="OptionTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OptionTemplateProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, IDataTemplate?>(nameof(OptionTemplate));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="IsLoading" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAutoComplete, bool> IsLoadingProperty =
        AvaloniaProperty.RegisterDirect<AbstractAutoComplete, bool>(
            nameof(IsLoading),
            o => o.IsLoading);

    /// <summary>
    /// Identifies the <see cref="IsReadOnly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaTextBox.IsReadOnlyProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="MaxDropDownHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MaxDropDownHeightProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, double>(
            nameof(MaxDropDownHeight),
            double.PositiveInfinity,
            validate: static value => value >= 0);

    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, IValueFilter?>(nameof(Filter),
            ValueFilterFactory.BuildFilter(ValueFilterMode.StartsWith));

    /// <summary>
    /// Identifies the <see cref="FilterValue" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAutoComplete, string?> FilterValueProperty =
        AvaloniaProperty.RegisterDirect<AbstractAutoComplete, string?>(
            nameof(FilterValue),
            o => o.FilterValue,
            unsetValue: string.Empty);

    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, DefaultFilterValueSelector?>(
            nameof(FilterValueSelector));

    /// <summary>
    /// Identifies the <see cref="OptionsAsyncLoader" /> property.
    /// </summary>
    public static readonly StyledProperty<ICompleteOptionsAsyncLoader?> OptionsAsyncLoaderProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, ICompleteOptionsAsyncLoader?>(nameof(OptionsAsyncLoader));

    /// <summary>
    /// Identifies the <see cref="IsDropDownOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, bool>(
            nameof(IsDropDownOpen));

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<AutoCompletePlacementMode> PlacementProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, AutoCompletePlacementMode>(nameof(Placement), AutoCompletePlacementMode.Bottom);

    /// <summary>
    /// Identifies the <see cref="IsCompletionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCompletionEnabledProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, bool>(
            nameof(IsCompletionEnabled));

    /// <summary>
    /// Identifies the <see cref="SelectedOption" /> property.
    /// </summary>
    public static readonly StyledProperty<IAutoCompleteOption?> SelectedOptionProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, IAutoCompleteOption?>(
            nameof(SelectedOption),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="ClearSelectionOnLostFocus" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> ClearSelectionOnLostFocusProperty =
        AvaloniaTextBox.ClearSelectionOnLostFocusProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Identifies the <see cref="PopupWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<AutoCompletePopupWidth> PopupWidthProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, AutoCompletePopupWidth>(nameof(PopupWidth));

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay);

    /// <summary>
    /// Motion that plays when the candidate popup opens. It is handed to the popup of the control and is used
    /// only while <see cref="IsMotionEnabled" /> is <see langword="true" />. The theme sets it to
    /// <c>PopupMotionDefaults.SelectOpen</c>.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// Motion that plays when the candidate popup closes. It is handed to the popup of the control and is used
    /// only while <see cref="IsMotionEnabled" /> is <see langword="true" />. The theme sets it to
    /// <c>PopupMotionDefaults.SelectClose</c>.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// Icon shown on the clear button in the suffix area of the input. The button is rendered only while
    /// <see cref="IsClearButtonEnabled" /> is <see langword="true" />.
    /// </summary>
    public PathIcon? ClearIcon
    {
        get => GetValue(ClearIconProperty);
        set => SetValue(ClearIconProperty, value);
    }

    /// <summary>
    /// Size preset of the input area: small, medium or large. The value is handed to the input area of the
    /// template.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Index of the caret in the text box, in characters. It is bound to the text box of the template in both
    /// directions, so it follows the caret and moves the caret when it is set.
    /// </summary>
    public int CaretIndex
    {
        get => GetValue(CaretIndexProperty);
        set => SetValue(CaretIndexProperty, value);
    }

    /// <summary>
    /// Minimum text length for local and remote queries. The default is 1. Zero allows an empty query.
    /// </summary>
    public int MinQueryLength
    {
        get => GetValue(MinQueryLengthProperty);
        set => SetValue(MinQueryLengthProperty, value);
    }

    /// <summary>
    /// Enables suggestions, by default. Disabling queries stops pending work and closes the popup
    /// while keeping the input editable and its <see cref="Value" /> binding active.
    /// </summary>
    public bool IsQueryEnabled
    {
        get => GetValue(IsQueryEnabledProperty);
        set => SetValue(IsQueryEnabledProperty, value);
    }

    /// <summary>
    /// Delay between the last change of the text and the population of the options. The default,
    /// <see cref="TimeSpan.Zero" />, populates immediately. The delay is applied whether or not an
    /// <see cref="OptionsAsyncLoader" /> is set.
    /// </summary>
    public TimeSpan QueryDelay
    {
        get => GetValue(QueryDelayProperty);
        set => SetValue(QueryDelayProperty, value);
    }

    /// <summary>
    /// Time limit for the loader after debounce. The default is 10 seconds. Zero or
    /// <see cref="Timeout.InfiniteTimeSpan" /> disables the timeout.
    /// </summary>
    public TimeSpan QueryTimeout
    {
        get => GetValue(QueryTimeoutProperty);
        set => SetValue(QueryTimeoutProperty, value);
    }

    /// <summary>
    /// Maximum input length, in UTF-16 units by default. Zero leaves the input unrestricted.
    /// The nested editor enforces the limit for typing, pasting and text assigned by the control.
    /// </summary>
    public int MaxLength
    {
        get => GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    /// <summary>
    /// Editable text, bound two ways by default. A committed option supplies its content, header or key.
    /// A programmatic change updates the candidates without requesting an open popup.
    /// </summary>
    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Shows a clear button in the suffix area of the input. The value is handed to the input area of the template.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    /// <summary>
    /// Focuses the editor when loaded if it is visible, enabled and editable. The default is false.
    /// </summary>
    public bool IsAutoFocus
    {
        get => GetValue(IsAutoFocusProperty);
        set => SetValue(IsAutoFocusProperty, value);
    }

    /// <summary>
    /// Positive number of candidate rows used to calculate the height limit including popup padding.
    /// The default is 10. The smaller of this limit and <see cref="MaxDropDownHeight" /> applies.
    /// </summary>
    public int MaxVisibleOptions
    {
        get => GetValue(MaxVisibleOptionsProperty);
        set => SetValue(MaxVisibleOptionsProperty, value);
    }

    /// <summary>
    /// Content shown in the prefix area, to the left of the text.
    /// </summary>
    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }

    /// <summary>
    /// Template used to render <see cref="InnerLeftContent" />.
    /// </summary>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }

    /// <summary>
    /// Content shown in the suffix area, to the right of the text.
    /// </summary>
    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }

    /// <summary>
    /// Template used to render <see cref="InnerRightContent" />.
    /// </summary>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }

    /// <summary>
    /// Selects the outlined, filled, borderless or underlined appearance of the nested editor.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// Status of the input, such as error or warning, that selects the status coloring of the input area. The
    /// value is handed to the input area of the template.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// Hint text shown in the text box while it is empty.
    /// </summary>
    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>
    /// Foreground of the placeholder text. The theme binds it to the <c>ColorTextPlaceholder</c> token.
    /// </summary>
    public IBrush? PlaceholderForeground
    {
        get => GetValue(PlaceholderForegroundProperty);
        set => SetValue(PlaceholderForegroundProperty, value);
    }

    /// <summary>
    /// Local options to filter. Supplying a source makes <see cref="Options" /> read-only.
    /// Remote queries never replace this source or its binding.
    /// </summary>
    public IEnumerable<IAutoCompleteOption>? OptionsSource
    {
        get => GetValue(OptionsSourceProperty);
        set => SetValue(OptionsSourceProperty, value);
    }

    /// <summary>
    /// Template that renders one candidate in the drop-down. Its data type is taken from the items of
    /// <see cref="OptionsSource" />. The theme sets a default template.
    /// </summary>
    [InheritDataTypeFromItems(nameof(OptionsSource))]
    public IDataTemplate? OptionTemplate
    {
        get => GetValue(OptionTemplateProperty);
        set => SetValue(OptionTemplateProperty, value);
    }

    /// <summary>
    /// Enables the open and close motions of the candidate popup. The theme binds it to the <c>EnableMotion</c>
    /// token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private bool _isLoading;

    /// <summary>
    /// True while waiting for the debounce delay, local population or an asynchronous result.
    /// Completion, cancellation, timeout and detach all end the current operation.
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        internal set => SetAndRaise(IsLoadingProperty, ref _isLoading, value);
    }

    /// <summary>
    /// Makes the text of the input uneditable. While it is <see langword="true" />, the text box of the template
    /// is not focusable.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>
    /// Maximum popup height in device-independent pixels, including padding. The default is
    /// positive infinity. The row count limit still applies.
    /// </summary>
    public double MaxDropDownHeight
    {
        get => GetValue(MaxDropDownHeightProperty);
        set => SetValue(MaxDropDownHeightProperty, value);
    }

    /// <summary>
    /// Local match predicate. The default compares the beginning of the option text with the
    /// query. Set it to null to show all options. Remote results bypass this filter.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    private string? _filterValue;

    /// <summary>
    /// The input used for the current lookup, before inline completion adds its selected suffix.
    /// </summary>
    public string? FilterValue
    {
        get => _filterValue;
        private set => SetAndRaise(FilterValueProperty, ref _filterValue, value);
    }

    /// <summary>
    /// Selects the text that <see cref="Filter" /> compares for an option. When it is <see langword="null" />,
    /// the header, the content or the key of the option is used, in that order.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }

    /// <summary>
    /// Supplies matching options instead of local filtering. Only the current successful request
    /// can publish candidates. Clearing the loader restores the local source.
    /// </summary>
    public ICompleteOptionsAsyncLoader? OptionsAsyncLoader
    {
        get => GetValue(OptionsAsyncLoaderProperty);
        set => SetValue(OptionsAsyncLoaderProperty, value);
    }

    /// <summary>
    /// Requests the candidate popup. The input must meet <see cref="MinQueryLength" />
    /// and have matches. Opening and closing can be cancelled before the popup changes state.
    /// </summary>
    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>
    /// Keeps the popup open for previews and disables light dismiss. A disabled, read-only,
    /// hidden or detached owner closes the popup even when pinned.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// Side of the input on which the candidate drop-down opens. The default is
    /// <see cref="AutoCompletePlacementMode.Bottom" />.
    /// </summary>
    public AutoCompletePlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Completes the typed text inline while the user types at the end of the text: the first candidate that
    /// starts with the typed text is written into the text box, the added suffix is selected and
    /// <see cref="SelectedOption" /> follows that candidate. The default is <see langword="false" />.
    /// </summary>
    public bool IsCompletionEnabled
    {
        get => GetValue(IsCompletionEnabledProperty);
        set => SetValue(IsCompletionEnabledProperty, value);
    }

    /// <summary>
    /// The option that the text of the control stands for. Setting it writes the content, header or key of the
    /// option into <see cref="Value" />. Inline completion and committing a candidate update it.
    /// </summary>
    public IAutoCompleteOption? SelectedOption
    {
        get => GetValue(SelectedOptionProperty);
        set => SetValue(SelectedOptionProperty, value);
    }

    /// <summary>
    /// Removes the selection of the text box when the control loses the keyboard focus. The selection is kept
    /// while the context menu of the control or of the text box is open.
    /// </summary>
    public bool ClearSelectionOnLostFocus
    {
        get => GetValue(ClearSelectionOnLostFocusProperty);
        set => SetValue(ClearSelectionOnLostFocusProperty, value);
    }

    /// <summary>
    /// Width of the suggestion popup. The default follows the input. Use
    /// <see cref="AutoCompletePopupWidth.Auto" /> to measure the content or supply a fixed width.
    /// </summary>
    public AutoCompletePopupWidth PopupWidth
    {
        get => GetValue(PopupWidthProperty);
        set => SetValue(PopupWidthProperty, value);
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
    /// A read-only view of the items in <see cref="Options" /> before they are matched against the typed text.
    /// </summary>
    public ItemsSourceView OptionsView => ItemsSourceView.GetOrCreate(Options);

    /// <summary>
    /// Local items supplied as XAML content or through <see cref="OptionsSource" />.
    /// The source is read on first access or when a local query needs it.
    /// </summary>
    [Content]
    public ItemCollection Options
    {
        get
        {
            if (_options == null)
            {
                _options = new ItemCollection();
                if (OptionsSource != null)
                {
                    _options.SetItemsSource(OptionsSource);
                }
                _options.CollectionChanged += HandleOptionsChanged;
            }
            return _options;
        }
    }

    /// <summary>
    /// The active editor of the template, available after template application.
    /// </summary>
    protected AvaloniaTextBox? InputBox { get; private set; }

    /// <summary>
    /// The template list that owns the highlighted candidate until commit.
    /// </summary>
    protected ICandidateList? CandidateList => _candidateList;

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="ValueChanged" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<CompleteValueChangedEventArgs> ValueChangedEvent =
        RoutedEvent.Register<AbstractAutoComplete, CompleteValueChangedEventArgs>(
            nameof(ValueChanged),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="SelectionChanged" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<SelectionChangedEventArgs> SelectionChangedEvent =
        RoutedEvent.Register<SelectionChangedEventArgs>(
            nameof(SelectionChanged),
            RoutingStrategies.Bubble,
            typeof(AbstractAutoComplete));

    /// <summary>
    /// Raised once per effective text change, including programmatic and form updates.
    /// </summary>
    public event EventHandler<CompleteValueChangedEventArgs>? ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    /// <summary>
    /// Raised when the selected option changes. Clearing the selection leaves free text intact.
    /// The event carries the removed and added options and bubbles up the tree.
    /// </summary>
    public event EventHandler<SelectionChangedEventArgs> SelectionChanged
    {
        add => AddHandler(SelectionChangedEvent, value);
        remove => RemoveHandler(SelectionChangedEvent, value);
    }

    /// <summary>
    /// Reports the current remote result, including a failure or timeout, before publishing its rows.
    /// A superseded query cannot raise this event or replace the next query's results.
    /// </summary>
    public event EventHandler<CompleteOptionsLoadedEventArgs>? OptionsLoaded;

    /// <summary>
    /// Raised before local filtering. Call <c>SetOptions</c> with candidates or a task to replace the
    /// local results for this query. An <see cref="OptionsAsyncLoader" /> bypasses this event.
    /// </summary>
    public event EventHandler<CompletePopulatingEventArgs>? Populating;

    /// <summary>
    /// Raised after a successful query publishes its candidates and clears <see cref="IsLoading" />,
    /// before the popup and inline selection are updated.
    /// </summary>
    public event EventHandler<CompletePopulatedEventArgs>? Populated;

    /// <summary>
    /// Raised before the candidate popup opens, after <see cref="IsDropDownOpen" /> was set to
    /// <see langword="true" /> and the candidates were refreshed. Cancelling the event restores the previous
    /// value of <see cref="IsDropDownOpen" /> and keeps the popup closed.
    /// </summary>
    public event EventHandler<CancelEventArgs>? DropDownOpening;

    /// <summary>
    /// Raised after the candidate popup opened.
    /// </summary>
    public event EventHandler? DropDownOpened;

    /// <summary>
    /// Raised before the candidate popup closes, after <see cref="IsDropDownOpen" /> was set to
    /// <see langword="false" />. Cancelling the event sets <see cref="IsDropDownOpen" /> back to
    /// <see langword="true" /> and keeps the popup open.
    /// </summary>
    public event EventHandler<CancelEventArgs>? DropDownClosing;

    /// <summary>
    /// Raised after the candidate popup closed, whichever side requested the close.
    /// </summary>
    public event EventHandler? DropDownClosed;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<CandidatePopupLayoutTokenResourceKeys?> PopupLayoutTokenResourceKeysProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, CandidatePopupLayoutTokenResourceKeys?>(nameof(PopupLayoutTokenResourceKeys));

    internal static readonly DirectProperty<AbstractAutoComplete, double> MaxPopupHeightProperty =
        AvaloniaProperty.RegisterDirect<AbstractAutoComplete, double>(
            nameof(MaxPopupHeight),
            o => o.MaxPopupHeight,
            (o, v) => o.MaxPopupHeight = v);

    internal static readonly DirectProperty<AbstractAutoComplete, double> EffectivePopupWidthProperty =
        AvaloniaProperty.RegisterDirect<AbstractAutoComplete, double>(
            nameof(EffectivePopupWidth),
            o => o.EffectivePopupWidth,
            (o, v) => o.EffectivePopupWidth = v);

    internal static readonly DirectProperty<AbstractAutoComplete, Thickness> PopupContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<AbstractAutoComplete, Thickness>(nameof(PopupContentPadding),
            o => o.PopupContentPadding,
            (o, v) => o.PopupContentPadding = v);

    internal static readonly DirectProperty<AbstractAutoComplete, PlacementMode> PopupPlacementProperty =
        AvaloniaProperty.RegisterDirect<AbstractAutoComplete, PlacementMode>(nameof(PopupPlacement),
            o => o.PopupPlacement,
            (o, v) => o.PopupPlacement = v);

    internal static readonly StyledProperty<FormValidateFeedback?> FormFeedbackProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, FormValidateFeedback?>(nameof(FormFeedback));

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<AbstractAutoComplete>();

    /// <summary>
    /// Background of the candidate popup frame, resolved on this control so it follows the control's Token scope
    /// (the frame lives inside the owner-transparent Popup, which also hands this control's owner to its content).
    /// </summary>
    internal static readonly StyledProperty<IBrush?> PopupBackgroundProperty =
        AvaloniaProperty.Register<AbstractAutoComplete, IBrush?>(nameof(PopupBackground));

    internal CandidatePopupLayoutTokenResourceKeys? PopupLayoutTokenResourceKeys
    {
        get => GetValue(PopupLayoutTokenResourceKeysProperty);
        set => SetValue(PopupLayoutTokenResourceKeysProperty, value);
    }

    private double _maxPopupHeight;

    internal double MaxPopupHeight
    {
        get => _maxPopupHeight;
        set => SetAndRaise(MaxPopupHeightProperty, ref _maxPopupHeight, value);
    }

    private double _effectivePopupWidth;

    internal double EffectivePopupWidth
    {
        get => _effectivePopupWidth;
        set => SetAndRaise(EffectivePopupWidthProperty, ref _effectivePopupWidth, value);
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

    internal IBrush? PopupBackground
    {
        get => GetValue(PopupBackgroundProperty);
        set => SetValue(PopupBackgroundProperty, value);
    }

    #endregion

    #region 运行时字段

    private ItemCollection? _options;
    private ICandidateList? _candidateList;
    private protected Popup? _popup;
    private OwnerTokenSet? _popupLayoutTokens;
    private double _itemHeight;
    private IDisposable? _deactivationSubscription;
    private CompositeDisposable? _subscriptionsOnOpen;
    private EventHandler? _formValueChanged;

    #endregion

    #region 构造函数

    static AbstractAutoComplete()
    {
        IsTabStopProperty.OverrideDefaultValue<AbstractAutoComplete>(false);
        FocusableProperty.OverrideDefaultValue<AbstractAutoComplete>(true);
        LogicalFocusWithin.IsScopeHostProperty.OverrideDefaultValue<AbstractAutoComplete>(true);
    }

    /// <summary>
    /// Initializes the shared input and candidate popup behavior.
    /// </summary>
    protected AbstractAutoComplete()
    {
        UpdatePlacement();
    }

    #endregion

    #region 控件 API

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ReleaseTemplate();
        InputBox = e.NameScope.Find<AvaloniaTextBox>(AutoCompleteThemeConstants.TextBoxPart);
        _popup = e.NameScope.Find<Popup>(AutoCompleteThemeConstants.PopupPart);
        _candidateList = e.NameScope.Find<ICandidateList>(AutoCompleteThemeConstants.CandidateListPart);
        if (_popup != null)
        {
            _popup.Opened += HandlePopupOpened;
            _popup.Closed += HandlePopupClosed;
            UpdateInputPassThrough();
        }
        if (_candidateList != null)
        {
            _candidateList.Committed += HandleCandidateListCommitted;
            _candidateList.Canceled += HandleCandidateListCanceled;
        }
        if (InputBox != null)
        {
            InputBox.PropertyChanged += HandleEditorPropertyChanged;
        }
        if (this.IsAttachedToVisualTree())
        {
            ConnectEditor();
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _deactivationSubscription = TopLevelDeactivation.Subscribe(TopLevel.GetTopLevel(this), HandleWindowDeactivated);
        if (InputBox != null)
        {
            ConnectEditor();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        DisconnectEditor();
        _deactivationSubscription?.Dispose();
        _deactivationSubscription = null;
        CloseForLifecycle();
    }

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (IsAutoFocus && CanEdit())
        {
            InputBox?.Focus();
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == ValueProperty)
        {
            HandleValueChanged(change.GetOldValue<string?>());
        }
        else if (property == SelectedOptionProperty)
        {
            HandleSelectionChanged(change.GetOldValue<IAutoCompleteOption?>());
        }
        else if (property == OptionsSourceProperty)
        {
            ReplaceSource();
        }
        else if (property == FilterProperty || property == FilterValueSelectorProperty)
        {
            RefreshLocalQuery();
        }
        else if (property == IsQueryEnabledProperty || property == MinQueryLengthProperty)
        {
            if (!IsQueryEnabled)
            {
                CloseForLifecycle();
            }
            else if (this.IsAttachedToVisualTree())
            {
                var origin = IsKeyboardFocusWithin || IsDropDownOpen ? QueryOrigin.Edit : QueryOrigin.Value;
                StartQuery(origin, Value);
            }
        }
        else if (property == OptionsAsyncLoaderProperty || property == QueryDelayProperty ||
                 property == QueryTimeoutProperty)
        {
            if (_queryOrigin != QueryOrigin.None)
            {
                StartQuery(_queryOrigin, FilterValue);
            }
        }
        else if (property == IsDropDownOpenProperty)
        {
            HandleDropDownRequest();
        }
        else if (property == IsReadOnlyProperty || property == IsEffectivelyEnabledProperty ||
                 property == IsVisibleProperty)
        {
            if (!CanOpen())
            {
                CloseForLifecycle();
            }
            else if (IsPopupPinnedOpen)
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
            }
        }
        else if (property == IsPopupPinnedOpenProperty)
        {
            UpdateInputPassThrough();
            if (IsPopupPinnedOpen)
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
            }
        }
        else if (property == PlacementProperty)
        {
            UpdatePlacement();
        }
        else if (property == PopupLayoutTokenResourceKeysProperty && (_popupLayoutTokens != null || IsDropDownOpen) &&
                 this.IsAttachedToVisualTree())
        {
            UpdatePopupLayoutTokenSubscription();
        }
        else if (property == MaxVisibleOptionsProperty || property == MaxDropDownHeightProperty ||
                 property == PopupContentPaddingProperty)
        {
            ConfigureMaxPopupHeight();
        }
        else if (property == PopupWidthProperty)
        {
            ConfigurePopupWidth(Bounds.Width);
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        ConfigurePopupWidth(e.NewSize.Width);
    }

    /// <summary>
    /// Limits the popup to the configured row count and explicit height cap.
    /// </summary>
    protected virtual void ConfigureMaxPopupHeight()
    {
        var height = _itemHeight * MaxVisibleOptions + PopupContentPadding.Top + PopupContentPadding.Bottom;
        MaxPopupHeight = Math.Min(MaxDropDownHeight, height);
    }

    /// <summary>
    /// Resolves the popup width for the current arranged input. Return <see cref="double.NaN" />
    /// to measure the content within the theme limits.
    /// </summary>
    /// <param name="inputWidth">
    /// The arranged width of the input in device-independent pixels.
    /// </param>
    /// <returns>
    /// The resolved width or <see cref="double.NaN" />.
    /// </returns>
    protected virtual double GetPopupWidth(double inputWidth) => PopupWidth.Resolve(inputWidth);

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this) && InputBox is { } input && CanEdit())
        {
            input.Focus();
            if (input.SelectionStart == input.SelectionEnd)
            {
                input.SelectAll();
            }
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        var focused = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() as Visual;
        if (focused != null && (focused == this || this.IsVisualAncestorOf(focused) || _popup?.IsInsidePopup(focused) == true))
        {
            return;
        }
        if (ContextFlyout?.IsOpen == true || ContextMenu?.IsOpen == true ||
            InputBox?.ContextFlyout?.IsOpen == true || InputBox?.ContextMenu?.IsOpen == true)
        {
            return;
        }
        Dismiss();
        if (ClearSelectionOnLostFocus)
        {
            ClearTextSelection();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || !CanOpen() || InputBox is AbstractTextInput { IsComposing: true })
        {
            return;
        }
        if (e.Key == Key.F4)
        {
            SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && (IsLoading || IsDropDownOpen))
        {
            CancelCandidateNavigation();
            e.Handled = true;
        }
        else if (IsDropDownOpen && _popup?.IsOpen == true && !IsLoading)
        {
            _candidateList?.ProcessKeyDown(e);
        }
        else if (e.Key == Key.Down && !this.IsAllowedXYNavigationMode(e.KeyDeviceType))
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.Handled && CanOpen() && e.Source is Visual source && _popup?.IsInsidePopup(source) != true)
        {
            PseudoClasses.Set(StdPseudoClass.Pressed, !IsDropDownOpen);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        var pressed = PseudoClasses.Contains(StdPseudoClass.Pressed);
        PseudoClasses.Set(StdPseudoClass.Pressed, false);
        base.OnPointerReleased(e);
        if (pressed && !e.Handled && !IsDropDownOpen && CanOpen() &&
            new Rect(Bounds.Size).Contains(e.GetPosition(this)) && e.Source is Visual source &&
            _popup?.IsInsidePopup(source) != true)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            e.Handled = true;
        }
    }

    /// <summary>
    /// Raises the cancellable local query event.
    /// </summary>
    protected virtual void NotifyPopulating(CompletePopulatingEventArgs e) => Populating?.Invoke(this, e);

    /// <summary>
    /// Reports the published candidates of a successful query.
    /// </summary>
    protected virtual void NotifyPopulated(CompletePopulatedEventArgs e) => Populated?.Invoke(this, e);

    /// <summary>
    /// Raises the <see cref="DropDownOpening" /> event. It is called after <see cref="IsDropDownOpen" /> was set
    /// to <see langword="true" /> and the candidates were refreshed, before the popup opens. When the handler
    /// cancels the event, the caller restores the previous value of <see cref="IsDropDownOpen" /> and leaves
    /// the popup closed.
    /// </summary>
    protected virtual void NotifyDropDownOpening(CancelEventArgs eventArgs)
    {
        DropDownOpening?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="DropDownOpened" /> event. It is called after the popup was opened.
    /// </summary>
    protected virtual void NotifyDropDownOpened(EventArgs eventArgs)
    {
        DropDownOpened?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="DropDownClosing" /> event. It is called after <see cref="IsDropDownOpen" /> was set
    /// to <see langword="false" />, before the popup closes. When the handler cancels the event, the caller
    /// restores <see cref="IsDropDownOpen" /> and leaves the popup open.
    /// </summary>
    protected virtual void NotifyDropDownClosing(CancelEventArgs eventArgs)
    {
        DropDownClosing?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="DropDownClosed" /> event. It is called after the popup was closed.
    /// </summary>
    protected virtual void NotifyDropDownClosed(EventArgs eventArgs)
    {
        DropDownClosed?.Invoke(this, eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="ValueChanged" /> event as a bubbling routed event. It is called after
    /// <see cref="Value" /> or the text of the text box was updated.
    /// </summary>
    protected virtual void NotifyValueChanged(CompleteValueChangedEventArgs eventArgs)
    {
        RaiseEvent(eventArgs);
    }

    /// <summary>
    /// Raises the <see cref="SelectionChanged" /> event as a bubbling routed event. It is called after
    /// <see cref="SelectedOption" /> changed and the text was updated from the new option.
    /// </summary>
    protected virtual void NotifySelectionChanged(SelectionChangedEventArgs e)
    {
        RaiseEvent(e);
    }

    #endregion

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
    /// Writes the value that the owning form item passes in into <see cref="Value" />.
    /// </summary>
    /// <param name="value">
    /// The value as text, or <see langword="null" /> to clear it.
    /// </param>
    protected virtual void NotifySetFormValue(string? value)
    {
        SetCurrentValue(ValueProperty, value);
    }

    /// <summary>
    /// Returns <see cref="Value" /> to the owning form item.
    /// </summary>
    protected virtual string? NotifyGetFormValue()
    {
        return Value;
    }

    /// <summary>
    /// Clears <see cref="Value" /> when the owning form item is reset.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(ValueProperty, null);
    }

    /// <summary>
    /// Stores the validation status that the owning form item reports. A status equal to the current one is
    /// not written.
    /// </summary>
    /// <param name="status">
    /// The validation status reported by the form item.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
        if (FormStatus != status)
        {
            SetCurrentValue(FormStatusProperty, status);
        }
    }

    /// <summary>
    /// Stores the feedback control that the owning form item passes in; <see langword="null" /> clears it.
    /// </summary>
    /// <param name="value">
    /// The feedback control of the form item.
    /// </param>
    protected virtual void NotifySetFeedBackControl(FormValidateFeedback? value)
    {
        FormFeedback = value;
    }

    #endregion

    private void ConfigurePopupWidth(double inputWidth)
    {
        var width = GetPopupWidth(inputWidth);
        PseudoClasses.Set(":auto-popup-width", double.IsNaN(width));
        EffectivePopupWidth = width;
    }
}
