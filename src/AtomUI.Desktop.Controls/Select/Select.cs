using System.Collections;
using System.Collections.Specialized;
using System.Reactive.Disposables;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Reflection;
using AtomUI.Utils;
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
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using ItemCollection = AtomUI.Collections.ItemCollection;

/// <summary>
/// The kind of selection that a <see cref="Select" /> keeps, chosen with <see cref="Select.Mode" />.
/// </summary>
public enum SelectMode
{
    /// <summary>
    /// One option is selected at a time. The selection is <see cref="Select.SelectedOption" />.
    /// </summary>
    Single,
    /// <summary>
    /// Several options can be selected at a time. The selection is <see cref="Select.SelectedOptions" />.
    /// </summary>
    Multiple,
    /// <summary>
    /// Several options can be selected, and the filter text can be turned into a new tag. The selection is
    /// <see cref="Select.SelectedOptions" />.
    /// </summary>
    Tags
}

/// <summary>
/// A drop-down list that selects one option, several options or tags from a set of
/// <see cref="ISelectOption" /> items, as chosen by <see cref="Mode" />. The options are declared in
/// <see cref="Options" /> or supplied by <see cref="OptionsSource" />, and can be loaded asynchronously
/// through <see cref="OptionsLoader" />.
/// </summary>
[PseudoClasses(SelectPseudoClass.DropdownOpen)]
public partial class Select : AbstractSelect
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IsSearchEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSearchEnabledProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(IsSearchEnabled));

    /// <summary>
    /// Identifies the <see cref="IsSearchClearedOnSelect" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSearchClearedOnSelectProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(IsSearchClearedOnSelect), true);

    /// <summary>
    /// Identifies the <see cref="OptionsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<ISelectOption>?> OptionsSourceProperty =
        AvaloniaProperty.Register<Select, IEnumerable<ISelectOption>?>(nameof(OptionsSource));

    /// <summary>
    /// Identifies the <see cref="OptionTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OptionTemplateProperty =
        AvaloniaProperty.Register<Select, IDataTemplate?>(nameof(OptionTemplate));

    /// <summary>
    /// Identifies the <see cref="IsDefaultActiveFirstOption" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDefaultActiveFirstOptionProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(IsDefaultActiveFirstOption));

    /// <summary>
    /// Identifies the <see cref="IsGroupEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsGroupEnabledProperty =
        ListView.IsGroupEnabledProperty.AddOwner<Select>();

    /// <summary>
    /// Identifies the <see cref="GroupPropertySelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> GroupPropertySelectorProperty =
        ListView.GroupPropertySelectorProperty.AddOwner<Select>();

    /// <summary>
    /// Identifies the <see cref="IsHideSelectedOptions" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHideSelectedOptionsProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(IsHideSelectedOptions));

    /// <summary>
    /// Identifies the <see cref="Mode" /> property.
    /// </summary>
    public static readonly StyledProperty<SelectMode> ModeProperty =
        AvaloniaProperty.Register<Select, SelectMode>(nameof(Mode));

    /// <summary>
    /// Identifies the <see cref="SelectedOptions" /> property.
    /// </summary>
    public static readonly DirectProperty<Select, IList<ISelectOption>?> SelectedOptionsProperty =
        AvaloniaProperty.RegisterDirect<Select, IList<ISelectOption>?>(
            nameof(SelectedOptions),
            o => o.SelectedOptions,
            (o, v) => o.SelectedOptions = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="SelectedOption" /> property.
    /// </summary>
    public static readonly DirectProperty<Select, ISelectOption?> SelectedOptionProperty =
        AvaloniaProperty.RegisterDirect<Select, ISelectOption?>(
            nameof(SelectedOption),
            o => o.SelectedOption,
            (o, v) => o.SelectedOption = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="OptionFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> OptionFontSizeProperty =
        AvaloniaProperty.Register<Select, double>(nameof(OptionFontSize),
            defaultValue: Avalonia.Controls.Documents.TextElement.FontSizeProperty.GetDefaultValue(typeof(Select)),
            validate: static value => double.IsFinite(value) && value > 0);

    /// <summary>
    /// Identifies the <see cref="IsAutoScrollToSelectedOptions" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoScrollToSelectedOptionsProperty =
        AvaloniaProperty.Register<Select, bool>(
            nameof(IsAutoScrollToSelectedOptions),
            defaultValue: false);

    /// <summary>
    /// Identifies the <see cref="OptionsAsyncLoadContext" /> property.
    /// </summary>
    public static readonly DirectProperty<Select, object?> OptionsAsyncLoadContextProperty =
        AvaloniaProperty.RegisterDirect<Select, object?>(
            nameof(OptionsAsyncLoadContext),
            o => o.OptionsAsyncLoadContext,
            (o, v) => o.OptionsAsyncLoadContext = v);

    /// <summary>
    /// Identifies the <see cref="OptionsLoader" /> property.
    /// </summary>
    public static readonly StyledProperty<ISelectOptionsAsyncLoader?> OptionsLoaderProperty =
        AvaloniaProperty.Register<Select, ISelectOptionsAsyncLoader?>(nameof(OptionsLoader));

    /// <summary>
    /// Identifies the <see cref="QueryTimeout" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> QueryTimeoutProperty =
        AvaloniaProperty.Register<Select, TimeSpan>(
            nameof(QueryTimeout),
            TimeSpan.FromSeconds(10));

    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<Select, IValueFilter?>(nameof(Filter), ValueFilterFactory.BuildFilter(ValueFilterMode.Contains));

    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<Select, DefaultFilterValueSelector?>(
            nameof(FilterValueSelector));

    /// <summary>
    /// Enables the search input in the open dropdown. The default is false. Tags mode always accepts text.
    /// </summary>
    public bool IsSearchEnabled
    {
        get => GetValue(IsSearchEnabledProperty);
        set => SetValue(IsSearchEnabledProperty, value);
    }

    /// <summary>
    /// Whether choosing an option in a multiple or tags <see cref="Select" /> clears its search text.
    /// Defaults to true. Changing a bound selection does not clear the search.
    /// </summary>
    public bool IsSearchClearedOnSelect
    {
        get => GetValue(IsSearchClearedOnSelectProperty);
        set => SetValue(IsSearchClearedOnSelectProperty, value);
    }

    /// <summary>
    /// The options offered in the dropdown, or <see langword="null" /> to use only the options declared in
    /// <see cref="Options" />. Assigning a source clears those options and makes <see cref="Options" /> a
    /// read-only view of it. The selection is then kept only for the options that the new source also contains,
    /// matched by <c>ItemKey</c> or content; the rest is cleared and <see cref="DefaultValues" /> fills the
    /// empty selection.
    /// </summary>
    public IEnumerable<ISelectOption>? OptionsSource
    {
        get => GetValue(OptionsSourceProperty);
        set => SetValue(OptionsSourceProperty, value);
    }

    /// <summary>
    /// The template that renders each option in the dropdown. It is passed to the list view of the dropdown as
    /// its item template. When it is not set, the theme of the select supplies a default.
    /// </summary>
    [InheritDataTypeFromItems(nameof(OptionsSource))]
    public IDataTemplate? OptionTemplate
    {
        get => GetValue(OptionTemplateProperty);
        set => SetValue(OptionTemplateProperty, value);
    }

    /// <summary>
    /// Whether opening the dropdown or changing the filter highlights the first available option.
    /// The default is false. Highlighting an option does not select it.
    /// </summary>
    public bool IsDefaultActiveFirstOption
    {
        get => GetValue(IsDefaultActiveFirstOptionProperty);
        set => SetValue(IsDefaultActiveFirstOptionProperty, value);
    }

    /// <summary>
    /// Whether the dropdown groups its options under a header row. The group key comes from
    /// <see cref="GroupPropertySelector" />. The value is passed to the list view of the dropdown and defaults
    /// to <see langword="false" />.
    /// </summary>
    public bool IsGroupEnabled
    {
        get => GetValue(IsGroupEnabledProperty);
        set => SetValue(IsGroupEnabledProperty, value);
    }

    /// <summary>
    /// The function that returns the group key of an option while <see cref="IsGroupEnabled" /> is
    /// <see langword="true" />; options with the same key form one group. The value is passed to the list view of
    /// the dropdown. When it is <see langword="null" />, that list groups by the <c>Group</c> of an
    /// <c>IGroupHeader</c> item.
    /// </summary>
    public DefaultFilterValueSelector? GroupPropertySelector
    {
        get => GetValue(GroupPropertySelectorProperty);
        set => SetValue(GroupPropertySelectorProperty, value);
    }

    /// <summary>
    /// Whether the dropdown hides the options that are already selected. The value is passed to the list view of
    /// the dropdown and to its option items. A selected option then disappears from the list, and the empty
    /// indicator also shows when the list has options but all of them are hidden. The default is
    /// <see langword="false" />.
    /// </summary>
    public bool IsHideSelectedOptions
    {
        get => GetValue(IsHideSelectedOptionsProperty);
        set => SetValue(IsHideSelectedOptionsProperty, value);
    }

    /// <summary>
    /// The kind of selection: one option, several options or tags. It decides whether the selection is kept in
    /// <see cref="SelectedOption" /> or in <see cref="SelectedOptions" />, and is the mode that
    /// <see cref="SelectionChanged" /> reports. The default is <see cref="SelectMode.Single" />. Leaving
    /// <see cref="SelectMode.Tags" /> mode discards the tags that were created from the filter text.
    /// </summary>
    public SelectMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// The options offered in the dropdown. It is the XAML content property, so options can be declared inline;
    /// only items that are <see cref="ISelectOption" /> are used. After <see cref="OptionsSource" /> is
    /// assigned, the declared items are cleared and this collection is a read-only view of the source until the
    /// source is set to <see langword="null" /> again. Tags created from the filter text in
    /// <see cref="SelectMode.Tags" /> mode are kept apart from it.
    /// </summary>
    [Content]
    public ItemCollection Options { get; } = new();

    private IList<ISelectOption>? _selectedOptions;

    /// <summary>
    /// The selected options in <see cref="SelectMode.Multiple" /> and <see cref="SelectMode.Tags" /> mode, or
    /// <see langword="null" /> when nothing is selected. Replacing the list, or adding an option to it or
    /// removing one from it, raises <see cref="SelectionChanged" />. Bindings are two-way by default and report
    /// their validation errors on the select.
    /// </summary>
    public IList<ISelectOption>? SelectedOptions
    {
        get => _selectedOptions;
        set
        {
            VerifyAccess();
            if (!ReferenceEquals(_selectedOptions, value))
            {
                var previous = _selectedOptions;
                _selectedOptions = value;
                RaisePropertyChanged(SelectedOptionsProperty, previous, value);
            }
        }
    }

    private ISelectOption? _selectedOption;

    /// <summary>
    /// The selected option in <see cref="SelectMode.Single" /> mode, or <see langword="null" /> when nothing is
    /// selected. Replacing it raises <see cref="SelectionChanged" />. Bindings are two-way by default and report
    /// their validation errors on the select.
    /// </summary>
    public ISelectOption? SelectedOption
    {
        get => _selectedOption;
        set
        {
            VerifyAccess();
            if (!ReferenceEquals(_selectedOption, value))
            {
                var previous = _selectedOption;
                _selectedOption = value;
                RaisePropertyChanged(SelectedOptionProperty, previous, value);
            }
        }
    }

    /// <summary>
    /// Font size of option rows and selected tags. The current theme supplies the default from
    /// the <c>OptionFontSize</c> token. Changing it can resize the rows and tags.
    /// </summary>
    public double OptionFontSize
    {
        get => GetValue(OptionFontSizeProperty);
        set => SetValue(OptionFontSizeProperty, value);
    }

    /// <summary>
    /// Whether the dropdown list scrolls the selected option into view when its template is applied. The value
    /// is passed to <see cref="ListView.IsInitialScrollEnabled" /> of that list. The default is
    /// <see langword="false" />, which switches the scroll off.
    /// </summary>
    public bool IsAutoScrollToSelectedOptions
    {
        get => GetValue(IsAutoScrollToSelectedOptionsProperty);
        set => SetValue(IsAutoScrollToSelectedOptionsProperty, value);
    }

    private object? _optionsAsyncLoadContext;

    /// <summary>
    /// The context passed to the loader and reported by <see cref="OptionsLoaded" />. Changing the context
    /// invalidates the current request and its cached result. The default is <see langword="null" />.
    /// </summary>
    public object? OptionsAsyncLoadContext
    {
        get => _optionsAsyncLoadContext;
        set => SetAndRaise(OptionsAsyncLoadContextProperty, ref _optionsAsyncLoadContext, value);
    }

    /// <summary>
    /// The loader invoked on the first request to open the dropdown by pointer, keyboard or
    /// <see cref="AbstractSelect.IsDropDownOpen" />. The dropdown stays closed until the current request
    /// succeeds. An empty collection can still open for searches. Successful loads are cached until
    /// the source, context or loader changes.
    /// </summary>
    public ISelectOptionsAsyncLoader? OptionsLoader
    {
        get => GetValue(OptionsLoaderProperty);
        set => SetValue(OptionsLoaderProperty, value);
    }

    /// <summary>
    /// The maximum wait for an options load. Expiry cancels the request token and is reported through
    /// <see cref="OptionsLoaded" />. A nonpositive interval disables the timeout. The default is 10 seconds.
    /// </summary>
    public TimeSpan QueryTimeout
    {
        get => GetValue(QueryTimeoutProperty);
        set => SetValue(QueryTimeoutProperty, value);
    }

    /// <summary>
    /// The filter that decides which options the dropdown shows for the filter text. It receives the value that
    /// <see cref="FilterValueSelector" /> returns for an option. The value is passed to the list view of the
    /// dropdown. The default is a case-insensitive substring match. Set <see langword="null" /> to disable local filtering.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    /// <summary>
    /// The function that returns the value of an option that <see cref="Filter" /> receives. The value is passed
    /// to the list view of the dropdown. When it is <see langword="null" /> when the select is initialized,
    /// <see cref="HeaderFilterPropertySelector" /> is set as the current value.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }
    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised once before invoking the loader. Canceling skips the loader and the completion event.
    /// The next open request may try again.
    /// </summary>
    public event EventHandler<SelectOptionsLoadingEventArgs>? OptionsLoading;
    /// <summary>
    /// Reports the current asynchronous load or search. An initial collection load updates
    /// <see cref="OptionsSource" />. Search results affect only the current candidate list.
    /// Superseded requests complete silently.
    /// </summary>
    public event EventHandler<SelectOptionsLoadedEventArgs>? OptionsLoaded;
    /// <summary>
    /// Raised after the active mode commits a change to <see cref="SelectedOption" /> in single mode
    /// or <see cref="SelectedOptions" /> in multiple and tags modes. While attached, the control also
    /// reports in-place changes to an observable selection list.
    /// </summary>
    public event EventHandler<SelectSelectionChangedEventArgs>? SelectionChanged;

    #endregion

    /// <summary>
    /// A ready-made <see cref="FilterValueSelector" /> that returns the header of an <see cref="ISelectOption" />
    /// and <see langword="null" /> for any other item. The select sets it as the current
    /// <see cref="FilterValueSelector" /> when none is set at initialization.
    /// </summary>
    public static readonly DefaultFilterValueSelector HeaderFilterPropertySelector = data =>
    {
        if (data is ISelectOption option)
        {
            return option.Header;
        }
        return null;
    };

    /// <summary>
    /// A ready-made <see cref="FilterValueSelector" /> that returns the content of an <see cref="ISelectOption" />
    /// and <see langword="null" /> for any other item. The select does not use it by default.
    /// </summary>
    public static readonly DefaultFilterValueSelector ValueFilterPropertySelector = data =>
    {
        if (data is ISelectOption option)
        {
            return option.Content;
        }
        return null;
    };

    /// <summary>
    /// The comparison that decides whether an entry of <see cref="DefaultValues" /> and an option are the same.
    /// It receives the entry and the option. When it is <see langword="null" />, the text of the entry is compared
    /// with the text of the option's content.
    /// </summary>
    public Func<object, ISelectOption, bool>? DefaultValueCompareFn { get; set; }

    /// <summary>
    /// The values that are selected while the selection is empty, or <see langword="null" /> to select nothing.
    /// They are applied when the select is loaded and again when <see cref="OptionsSource" /> changes, and only
    /// while nothing is selected. In <see cref="SelectMode.Single" /> mode only the first entry is used and
    /// selects the first option that matches; in the other modes every entry selects every option that matches.
    /// </summary>
    public IList<object>? DefaultValues { get; set; }

    #region 内部属性定义

    internal static readonly DirectProperty<Select, bool> IsEffectiveFilterEnabledProperty =
        AvaloniaProperty.RegisterDirect<Select, bool>(nameof(IsEffectiveFilterEnabled),
            o => o.IsEffectiveFilterEnabled,
            (o, v) => o.IsEffectiveFilterEnabled = v);

    private bool _isEffectiveFilterEnabled;

    internal bool IsEffectiveFilterEnabled
    {
        get => _isEffectiveFilterEnabled;
        set => SetAndRaise(IsEffectiveFilterEnabledProperty, ref _isEffectiveFilterEnabled, value);
    }

    #endregion

    private readonly List<ISelectOption> _runtimeDynamicOptions = [];
    private readonly AvaloniaList<ISelectOption> _effectiveOptions = new()
    {
        ResetBehavior = ResetBehavior.Remove
    };
    private SelectCandidateList? _candidateList;
    private CompositeDisposable? _candidateBindings;
    private SelectFilterTextBox? _singleFilterInput;
    private SelectResultOptionsBox? _selectedOptionsBox;
    private IDisposable? _selectedOptionsBoxSearchInputSubscription;
    private INotifyCollectionChanged? _selectedOptionsCollectionChangedSource;
    private List<ISelectOption>? _selectedOptionsSnapshot;
    private int _candidateUpdateDepth;
    private int _sourceReplacementDepth;
    private int _selectionRevision;
    private bool _candidateListActivated;
    private bool _syncingSingleFilterInputText;
    private ISelectOption? _addNewOption;

    static Select()
    {
        FocusableProperty.OverrideDefaultValue<Select>(true);
        FilterValueProperty.OverrideMetadata<Select>(
            new StyledPropertyMetadata<object?>(defaultBindingMode: BindingMode.TwoWay));
        IsDropDownOpenProperty.OverrideMetadata<Select>(new StyledPropertyMetadata<bool>(
            coerce: static (owner, requested) => ((Select)owner).CoerceOpenRequest(requested),
            enableDataValidation: true));
        SelectHandle.ClearRequestedEvent.AddClassHandler<Select>((select, args) => select.ClearValue());
        OptionsSourceProperty.Changed.AddClassHandler<Select>((select, e) => select.HandleOptionsSourcePropertyChanged(e));
        SelectFilterTextBox.PastingFromClipboardEvent.AddClassHandler<Select>((select, e) => select.HandleTokenPaste(e));
        SelectFilterTextBox.TextChangedEvent.AddClassHandler<Select>((select, e) => select.HandleSearchInputTextChanged(e));
        SelectTag.ClosedEvent.AddClassHandler<Select>((select, args) => select.HandleTagCloseRequest(args));
        SelectResultOptionsBox.KeyDownEvent.AddClassHandler<Select>(
            (x, e) => x.HandleFilterInputKeyDown(e),
            RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
    }

    public Select()
    {
        Options.CollectionChanged += HandleOptionsCollectionChanged;
    }

    /// <summary>
    /// Clears the selection by setting <see cref="SelectedOptions" /> and <see cref="SelectedOption" /> to
    /// <see langword="null" />. The select calls it when its handle requests a clear.
    /// </summary>
    public void ClearValue()
    {
        SelectedOptions = null;
        SelectedOption  = null;
    }

    /// <summary>
    /// After the base method ran, sets <see cref="HeaderFilterPropertySelector" /> as the current
    /// <see cref="FilterValueSelector" /> when none is set.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (FilterValueSelector == null)
        {
            SetCurrentValue(FilterValueSelectorProperty, HeaderFilterPropertySelector);
        }
    }

    /// <summary>
    /// After the base method ran, applies <see cref="DefaultValues" />.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ConfigureDefaultValues();
    }

    /// <summary>
    /// After the base method ran, starts listening for changes of the <see cref="SelectedOptions" /> list and
    /// refreshes the state that the select derives from the selection.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (OptionsLoader is not null)
        {
            CoerceValue(IsDropDownOpenProperty);
        }
        ConfigureSelectedOptionsCollectionChangedSource(SelectedOptions);
        ConfigureSelectionValueState();
        _selectedOptionsBox?.RefreshSelectedOptions();
    }

    /// <summary>
    /// Cancels a pending options load, removes the candidate list from the popup and stops listening for changes
    /// of the <see cref="SelectedOptions" /> list, then calls the base method.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelQuery();
        CancelPendingOptionsLoad();
        ClearPopupContent();
        ReleaseSelectedOptionsCollectionChangedSource();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Discards a previously created candidate list, calls the base method, and then resolves
    /// <c>PART_SingleFilterInput</c>, subscribes to the search input of the selected options box and lets
    /// pointer input pass through the popup overlay to the add-on decorated box of the template. It refreshes
    /// the placeholder, the single result and the filter text box, and creates the dropdown content when the
    /// dropdown is already open.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ClearPopupContent();
        base.OnApplyTemplate(e);

        _singleFilterInput = e.NameScope.Find<SelectFilterTextBox>("PART_SingleFilterInput");
        SetupSelectedOptionsBoxSearchInputSubscription(e);
        if (Popup != null)
        {
            Popup.OverlayInputPassThroughElement =
                e.NameScope.Find<AddOnDecoratedBox>(AddOnDecoratedBox.AddOnDecoratedBoxPart);
        }

        ConfigurePlaceholderVisible();
        ConfigureSelectionIsEmpty();
        UpdatePseudoClasses();
        ConfigureEffectiveSearchEnabled();
        ConfigureSingleFilterTextBox();
        if (IsDropDownOpen)
        {
            EnsurePopupContent();
        }
    }

    /// <summary>
    /// Creates the candidate list of the dropdown once, passes the option, filter, group and selection settings
    /// of the select to it, and puts it into the border that the template set as the child of the popup. It
    /// returns without doing anything when the template provides no popup. The base method is not called.
    /// </summary>
    protected override void EnsurePopupContent()
    {
        if (Popup == null)
        {
            return;
        }

        if (_candidateList == null)
        {
            var list = new SelectCandidateList
            {
                Name            = "PART_CandidateList",
                BorderThickness = new Thickness(0),
                ItemsSource     = _effectiveOptions
            };
            list.Classes.Add(SelectSemanticParts.PopupListClass);
            list.SetTemplatedParent(this);
            // This list is created on first open, outside the ControlTemplate. Its host bindings end with
            // this generation of the popup even when the Select itself remains attached.
            var bindings = new CompositeDisposable();
            try
            {
                bindings.Add(list.Bind(SelectTag.OptionFontSizeProperty, this[!OptionFontSizeProperty]));
                bindings.Add(list.Bind(ListView.IsShowEmptyIndicatorProperty, this[!IsShowEmptyIndicatorProperty]));
                bindings.Add(list.Bind(ListView.EmptyIndicatorProperty, this[!EmptyIndicatorProperty]));
                bindings.Add(list.Bind(ListView.EmptyIndicatorTemplateProperty, this[!EmptyIndicatorTemplateProperty]));
                bindings.Add(list.Bind(ListView.GroupPropertySelectorProperty, this[!GroupPropertySelectorProperty]));
                bindings.Add(list.Bind(ListView.IsMotionEnabledProperty, this[!IsMotionEnabledProperty]));
                bindings.Add(list.Bind(SelectCandidateList.IsHideSelectedOptionsProperty, this[!IsHideSelectedOptionsProperty]));
                bindings.Add(list.Bind(SelectCandidateList.MaxCountProperty, this[!MaxCountProperty]));
                bindings.Add(list.Bind(ListView.IsInitialScrollEnabledProperty, this[!IsAutoScrollToSelectedOptionsProperty]));
                bindings.Add(list.Bind(ItemsControl.ItemTemplateProperty, this[!OptionTemplateProperty]));
            }
            catch
            {
                bindings.Dispose();
                list.SetTemplatedParent(null);
                throw;
            }
            _candidateBindings = bindings;
            _candidateList = list;
            ConfigureLocalFilter();
            ConfigureEmptyIndicatorPadding();
            ((ICandidateList)list).SelectionChanged += HandleCandidateListSelectionChanged;
            list.Committed += HandleCandidateListCommitted;
            list.Canceled += HandleCandidateListCanceled;
            SyncSelectionToCandidateList();
        }

        // The popup frame is the Border declared statically in the Select ControlTheme (Popup.Child).
        // It is read from Popup.Child every time, so that no cached field can point to the previous
        // instance after the template is applied again.
        if (Popup.Child is Border popupFrame && !ReferenceEquals(popupFrame.Child, _candidateList))
        {
            popupFrame.Child = _candidateList;
        }
    }

    /// <summary>
    /// After the base method ran, brings the template parts and pseudo classes in line with the changed property.
    /// The single result and the filter text box follow the dropdown state, the mode, the filter text and the
    /// placeholder; the popup width follows <see cref="AbstractSelect.IsPopupMatchSelectWidth" />; the pseudo
    /// classes follow the style variant and the status. Leaving <see cref="SelectMode.Tags" /> mode discards the
    /// tags that were created from the filter text.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TemplateProperty && change.OldValue is not null)
        {
            CancelQuery();
            CancelPendingOptionsLoad();
            ClearPopupContent();
            _selectedOptionsBoxSearchInputSubscription?.Dispose();
            _selectedOptionsBoxSearchInputSubscription = null;
            _selectedOptionsBox = null;
            _singleFilterInput = null;
            ReleasePopupTemplateParts();
        }
        if (change.Property == OptionsLoaderProperty || change.Property == OptionsAsyncLoadContextProperty ||
            change.Property == OptionsProviderProperty ||
            (change.Property == OptionsSourceProperty && !IsCommittingOptions(change.NewValue)))
        {
            _asyncOptionsLoaded = false;
            CancelPendingOptionsLoad();
            if (change.Property != OptionsSourceProperty)
            {
                RefreshQuery();
            }
        }
        if (change.Property == ModeProperty || change.Property == IsDropDownOpenProperty ||
            change.Property == TokenParserProperty || change.Property == TokenSeparatorsProperty)
        {
            ++_pasteVersion;
        }
        if (change.Property == IsDropDownOpenProperty)
        {
            ConfigureSingleFilterTextBox();
        }
        else if (change.Property == IsPopupMatchSelectWidthProperty)
        {
            ConfigurePopupMinWith(Bounds.Width);
        }
        else if (change.Property == EmptyIndicatorPaddingProperty)
        {
            ConfigureEmptyIndicatorPadding();
        }
        else if (change.Property == IsDefaultActiveFirstOptionProperty && IsDefaultActiveFirstOption && IsDropDownOpen)
        {
            _candidateList?.ActivateFirstOption();
        }
        if (change.Property == SelectedOptionsProperty ||
            change.Property == SelectedOptionProperty)
        {
            var multiple = change.Property == SelectedOptionsProperty;
            if (multiple)
            {
                ConfigureSelectedOptionsCollectionChangedSource(SelectedOptions);
            }
            if (multiple == (Mode != SelectMode.Single))
            {
                CommitSelectionChange(change.OldValue, change.NewValue);
            }
        }
        else if (change.Property == ModeProperty)
        {
            _candidateList?.ClearActiveCandidate();
            ConfigureEffectiveSearchEnabled();
            ConfigureSelectedOptionsCollectionChangedSource(SelectedOptions);
            if (change.GetOldValue<SelectMode>() == SelectMode.Tags)
            {
                ClearRuntimeDynamicOptions();
                if (SelectedOptions is { Count: > 0 } selected && selected.Any(option => option.IsDynamicAdded))
                {
                    SelectedOptions = selected.Where(option => !option.IsDynamicAdded).ToList();
                }
            }
            ConfigureSelectionValueState();
            SyncSelectionToCandidateList();
        }
        else if (change.Property == FilterValueProperty)
        {
            ConfigurePlaceholderVisible();
            if (IsDropDownOpen && IsEffectiveFilterEnabled)
            {
                SyncSearchInput();
            }
            RefreshQuery();
        }
        else if (change.Property == FilterProperty || change.Property == FilterValueSelectorProperty ||
                 change.Property == IsGroupEnabledProperty)
        {
            if (_query is null && _queryOptions is null)
            {
                ConfigureLocalFilter();
            }
        }
        else if (change.Property == PlaceholderTextProperty)
        {
            ConfigureSingleFilterTextBox();
        }

        if (change.Property == IsSearchEnabledProperty)
        {
            ConfigureEffectiveSearchEnabled();
            ConfigureSingleFilterTextBox();
        }
    }

    /// <summary>
    /// Handles F4 without Alt and Alt+Up or Alt+Down before forwarding navigation to the open list.
    /// Down, Up, Enter and Space open a closed dropdown. Escape closes it or cancels a pending load.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
        {
            return;
        }

        if ((e.Key == Key.F4 && e.KeyModifiers.HasAllFlags(KeyModifiers.Alt) == false) ||
            ((e.Key == Key.Down || e.Key == Key.Up) && e.KeyModifiers.HasAllFlags(KeyModifiers.Alt)))
        {
            SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            e.Handled = true;
        }
        else if (IsDropDownOpen && _candidateList is not null)
        {
            _candidateList.ProcessKeyDown(e);
            if (e.Handled && e.Key == Key.Escape && !IsDropDownOpen && !IsKeyboardFocusWithin)
            {
                Focus(NavigationMethod.Tab);
            }
        }
        else if (!IsDropDownOpen && (e.Key == Key.Down || e.Key == Key.Up))
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            e.Handled = true;
        }
        else if ((IsDropDownOpen || _optionsRequest is not null) && e.Key == Key.Escape)
        {
            RestoreDropDownState(false);
            e.Handled = true;
        }
        else if (!IsDropDownOpen && (e.Key == Key.Enter || e.Key == Key.Space))
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            e.Handled = true;
        }
    }

    /// <summary>
    /// After the base method ran, marks a press inside the popup as handled. While the dropdown is open, a press
    /// on the select closes it and is marked handled, except a press on the filter text box or on the close
    /// button of a tag, which leaves the dropdown open. A press elsewhere while the dropdown is closed only sets
    /// the <c>pressed</c> pseudo-class.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.Handled && e.Source is Visual source)
        {
            if (Popup?.IsInsidePopup(source) == true)
            {
                e.Handled = true;
                return;
            }
        }

        if (IsDropDownOpen)
        {
            // When a drop-down is open with OverlayDismissEventPassThrough enabled and the control
            // is pressed, close the drop-down
            if (e.Source is Control sourceControl)
            {
                var filterTextBox = sourceControl.FindAncestorOfType<SelectFilterTextBox>(includeSelf: true);
                if (filterTextBox != null)
                {
                    return;
                }

                if (SelectTag.IsCloseButtonSource(sourceControl))
                {
                    e.Handled = true;
                    return;
                }
            }

            SetCurrentValue(IsDropDownOpenProperty, false);
            e.Handled = true;
        }
        else
        {
            PseudoClasses.Set(StdPseudoClass.Pressed, true);
        }
    }

    /// <summary>
    /// Marks a release inside the popup as handled. A release that ends a press on the select, which
    /// <see cref="OnPointerPressed" /> recorded with the <c>pressed</c> pseudo-class, opens a closed dropdown
    /// (through the open request, which loads the options first when needed) or closes an open one, unless the
    /// release is on the close button of a tag; it is marked handled. The <c>pressed</c> pseudo-class is cleared
    /// and the base method is called last.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (!e.Handled && e.Source is Visual source)
        {
            if (Popup?.IsInsidePopup(source) == true)
            {
                e.Handled = true;
            }
            else if (PseudoClasses.Contains(StdPseudoClass.Pressed))
            {
                var clickInTagCloseButton = false;
                if (e.Source is Control sourceControl)
                {
                    clickInTagCloseButton = SelectTag.IsCloseButtonSource(sourceControl);
                }

                if (!clickInTagCloseButton)
                {
                    SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
                }

                e.Handled = true;
            }
        }

        PseudoClasses.Set(StdPseudoClass.Pressed, false);
        base.OnPointerReleased(e);
    }

    /// <summary>
    /// Clears the search and active candidate before reporting that the dropdown has closed.
    /// </summary>
    protected override void PopupClosed(object? sender, EventArgs e)
    {
        _candidateListActivated = false;
        CancelQuery();
        _candidateList?.ClearActiveCandidate();
        SetCurrentValue(FilterValueProperty, null);
        SetCandidateOptions(null, _queryRevision);
        base.PopupClosed(sender, e);
    }

    /// <summary>
    /// Called after the popup opened. It marks the dropdown list as active and copies the selection into it: the
    /// selected option, or a copy of <see cref="SelectedOptions" />. It then activates the first available
    /// candidate if requested and focuses the active search input.
    /// </summary>
    protected override void PopupOpened(object? sender, EventArgs e)
    {
        _candidateListActivated = true;
        SyncSearchInput();
        RefreshQuery();
        if (Mode == SelectMode.Single && IsEffectiveFilterEnabled)
        {
            _singleFilterInput?.Focus();
        }
        else
        {
            _selectedOptionsBox?.FocusSearchInput();
        }
        base.PopupOpened(sender, e);
    }

    /// <summary>
    /// Sets <see cref="AbstractSelect.IsLoading" /> and raises <see cref="OptionsLoading" /> before
    /// invoking the loader. Handlers can cancel the request.
    /// </summary>
    protected virtual void NotifyOptionsLoading(SelectOptionsLoadingEventArgs e)
    {
        IsLoading = true;
        OptionsLoading?.Invoke(this, e);
    }

    /// <summary>
    /// Ends the loading indication and raises <see cref="OptionsLoaded" /> with the current request's
    /// outcome before the dropdown opens. Overrides should call the base method to raise the event.
    /// </summary>
    protected virtual void NotifyOptionsLoaded(SelectOptionsLoadedEventArgs e)
    {
        IsLoading = false;
        OptionsLoaded?.Invoke(this, e);
    }

    #region 实现 FormItem 接口

    /// <summary>
    /// Applies the value that the owning form item sets. In <see cref="SelectMode.Single" /> mode it must be an
    /// <see cref="ISelectOption" /> and becomes <see cref="SelectedOption" />; in the other modes it must be an
    /// <c>IList&lt;ISelectOption&gt;</c> and becomes <see cref="SelectedOptions" />. A value of any other type
    /// clears the selection.
    /// </summary>
    protected override void NotifySetFormValue(object? value)
    {
        if (Mode == SelectMode.Single)
        {
            SelectedOption = value as ISelectOption;
        }
        else
        {
            SelectedOptions = value as IList<ISelectOption>;
        }
    }

    /// <summary>
    /// Returns the value that the owning form item reads: <see cref="SelectedOption" /> in
    /// <see cref="SelectMode.Single" /> mode, otherwise <see cref="SelectedOptions" />.
    /// </summary>
    protected override object? NotifyGetFormValue()
    {
        if (Mode == SelectMode.Single)
        {
            return SelectedOption;
        }
        return SelectedOptions;
    }

    /// <summary>
    /// Clears the selection for the owning form item: sets <see cref="SelectedOption" /> in
    /// <see cref="SelectMode.Single" /> mode, otherwise <see cref="SelectedOptions" />, to
    /// <see langword="null" />.
    /// </summary>
    protected override void NotifyClearFormValue()
    {
        if (Mode == SelectMode.Single)
        {
            SelectedOption = null;
        }
        else
        {
            SelectedOptions = null;
        }
    }
    #endregion

    private void SetupSelectedOptionsBoxSearchInputSubscription(TemplateAppliedEventArgs e)
    {
        _selectedOptionsBoxSearchInputSubscription?.Dispose();
        _selectedOptionsBoxSearchInputSubscription = null;

        _selectedOptionsBox = e.NameScope.Find<SelectResultOptionsBox>("SelectedOptionsBox");
        if (_selectedOptionsBox is not null)
        {
            _selectedOptionsBoxSearchInputSubscription =
                _selectedOptionsBox.GetObservable(SelectResultOptionsBox.IsSearchInputEmptyProperty)
                                   .Subscribe(_ => ConfigurePlaceholderVisible());
        }
    }

    private void ConfigureSelectedOptionsCollectionChangedSource(IList<ISelectOption>? selectedOptions)
    {
        var publisher = Mode != SelectMode.Single && this.IsAttachedToVisualTree() ? selectedOptions as INotifyCollectionChanged : null;
        if (ReferenceEquals(_selectedOptionsCollectionChangedSource, publisher))
        {
            return;
        }
        ReleaseSelectedOptionsCollectionChangedSource();
        if (publisher is not null)
        {
            _selectedOptionsCollectionChangedSource = publisher;
            _selectedOptionsSnapshot = selectedOptions!.ToList();
            publisher.CollectionChanged += HandleSelectedOptionsCollectionChanged;
        }
    }

    private void ReleaseSelectedOptionsCollectionChangedSource()
    {
        if (_selectedOptionsCollectionChangedSource is { } publisher)
        {
            publisher.CollectionChanged -= HandleSelectedOptionsCollectionChanged;
            _selectedOptionsCollectionChangedSource = null;
            _selectedOptionsSnapshot = null;
        }
    }

    private void HandleSelectedOptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!ReferenceEquals(sender, _selectedOptionsCollectionChangedSource))
        {
            return;
        }

        var oldSnapshot = _selectedOptionsSnapshot;
        var newSnapshot = SelectedOptions?.ToList();
        _selectedOptionsSnapshot = newSnapshot;
        _selectedOptionsBox?.RefreshSelectedOptions();
        CommitSelectionChange(oldSnapshot, newSnapshot);
    }

    private void CommitSelectionChange(object? oldValue, object? newValue)
    {
        var revision = ++_selectionRevision;
        var mode = Mode;
        ConfigureSelectionValueState();
        SyncSelectionToCandidateList();
        if (revision != _selectionRevision || mode != Mode)
        {
            return;
        }
        NotifyFormValueChanged(NotifyGetFormValue());
        if (revision == _selectionRevision && mode == Mode)
        {
            SelectionChanged?.Invoke(this, new SelectSelectionChangedEventArgs(mode, oldValue, newValue));
        }
    }

    private bool OptionEqualByValue(object value, ISelectOption selectOption)
    {
        if (DefaultValueCompareFn != null)
        {
            return DefaultValueCompareFn(value, selectOption);
        }
        var strValue = value.ToString();
        var optValue = selectOption.Content?.ToString();
        return strValue == optValue;
    }

    private bool TryHandleDeleteKey(KeyEventArgs e)
    {
        if (Mode == SelectMode.Single || SelectedOptions == null || SelectedOptions.Count == 0)
        {
            return false;
        }

        if (e.Key != Key.Back && e.Key != Key.Delete)
        {
            return false;
        }

        if (e.Source is AbstractTextInput textInput && string.IsNullOrWhiteSpace(textInput.Text) == false)
        {
            return false;
        }

        var lastIndex   = SelectedOptions.Count - 1;
        var newSelection = new List<ISelectOption>(lastIndex);
        for (var i = 0; i < lastIndex; i++)
        {
            newSelection.Add(SelectedOptions[i]);
        }

        SelectedOptions = newSelection;

        e.Handled = true;
        return true;
    }

    private void HandleFilterInputKeyDown(KeyEventArgs e)
    {
        TryHandleDeleteKey(e);
    }

    private void ClearPopupContent()
    {
        if (_candidateList is not { } list)
        {
            return;
        }
        var frame = Popup?.Child as Border;
        var bindings = _candidateBindings;
        _candidateList = null;
        _candidateBindings = null;
        _candidateListActivated = false;
        ((ICandidateList)list).SelectionChanged -= HandleCandidateListSelectionChanged;
        list.Committed -= HandleCandidateListCommitted;
        list.Canceled -= HandleCandidateListCanceled;
        list.ClearActiveCandidate();
        bindings?.Dispose();
        _queryOptions = null;
        _optionsByKey = null;
        list.ItemsSource = null;
        list.SetTemplatedParent(null);
        if (frame is not null && ReferenceEquals(frame.Child, list))
        {
            frame.Child = null;
        }
    }

    private void HandleCandidateListCommitted(object? sender, CandidateEventArgs e)
    {
        if (sender is not SelectCandidateList list || !ReferenceEquals(list, _candidateList))
        {
            return;
        }
        if (Mode == SelectMode.Single)
        {
            SelectedOption = e.Item as ISelectOption;
        }
        else
        {
            SetSelectedOptionsIfChanged(list.SelectedItems.OfType<ISelectOption>().ToList());
        }
        SetCurrentValue(IsDropDownOpenProperty, false);
    }

    private void HandleCandidateListCanceled(object? sender, CandidateEventArgs e)
    {
        if (ReferenceEquals(sender, _candidateList))
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
        }
    }

    private void HandleCandidateListSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_candidateListActivated || _candidateUpdateDepth != 0 || Mode == SelectMode.Single ||
            !ReferenceEquals(sender, _candidateList))
        {
            return;
        }

        var removed = new HashSet<ISelectOption>(
            e.RemovedItems.OfType<ISelectOption>().Select(ResolveSelectedOption), ReferenceEqualityComparer.Instance);
        var next = SelectedOptions?.Where(option => !removed.Contains(option)).ToList() ?? [];
        var present = new HashSet<ISelectOption>(next, ReferenceEqualityComparer.Instance);
        foreach (var option in e.AddedItems.OfType<ISelectOption>().Select(ResolveSelectedOption))
        {
            if (present.Add(option))
            {
                next.Add(option);
            }
        }
        SetSelectedOptionsIfChanged(next);
        if (IsSearchClearedOnSelect && e.AddedItems.Count > 0 && ReferenceEquals(sender, _candidateList))
        {
            SetCurrentValue(FilterValueProperty, null);
            _selectedOptionsBox?.ClearSearchInput();
        }
    }

    private void SetSelectedOptionsIfChanged(List<ISelectOption> next)
    {
        if (SelectedOptions is { } current ? !current.SequenceEqual(next, ReferenceEqualityComparer.Instance) : next.Count > 0)
        {
            SelectedOptions = next;
        }
    }

    private void SyncSelectionToCandidateList()
    {
        if (_candidateList is not ICandidateList list || _candidateUpdateDepth != 0)
        {
            return;
        }

        ++_candidateUpdateDepth;
        try
        {
            ConfigureOptionsBoxSelectionMode();
            int revision;
            do
            {
                revision = _selectionRevision;
                if (Mode == SelectMode.Single)
                {
                    list.SelectedItem = SelectedOption is null ? null : ResolveQueryOption(SelectedOption);
                }
                else
                {
                    list.SelectedItems = _queryOptions is null
                        ? SelectedOptions as IList ?? SelectedOptions?.ToList()
                        : SelectedOptions?.Select(ResolveQueryOption).ToList();
                    _candidateList?.UpdateSelectionLimit();
                }
            }
            while (revision != _selectionRevision && ReferenceEquals(list, _candidateList));
        }
        finally
        {
            --_candidateUpdateDepth;
        }
    }

    private void ConfigureEmptyIndicatorPadding()
    {
        if (_candidateList is not { } list)
        {
            return;
        }
        // The lazy list owns its size-dependent default. Only an explicit host value should replace it.
        if (IsSet(EmptyIndicatorPaddingProperty))
        {
            list.SetValue(ListView.EmptyIndicatorPaddingProperty, EmptyIndicatorPadding);
        }
        else
        {
            list.ClearValue(ListView.EmptyIndicatorPaddingProperty);
        }
    }

    private void ConfigureOptionsBoxSelectionMode()
    {
        if (_candidateList == null)
        {
            return;
        }

        _candidateList.SetCurrentValue(ListView.SelectionModeProperty,
            Mode == SelectMode.Single ? SelectionMode.Single : SelectionMode.Multiple);
    }

    private void ConfigurePlaceholderVisible()
    {
        if (Mode == SelectMode.Single)
        {
            SetCurrentValue(IsPlaceholderTextVisibleProperty, false);
        }
        else
        {
            var isSearchInputEmpty = _selectedOptionsBox?.IsSearchInputEmpty ?? true;
            var hasFilterValue     = !string.IsNullOrEmpty(FilterValue?.ToString());
            SetCurrentValue(IsPlaceholderTextVisibleProperty,
                (SelectedOptions == null || SelectedOptions.Count == 0) &&
                isSearchInputEmpty &&
                !hasFilterValue);
        }
    }

    private void ConfigureSelectionValueState()
    {
        ConfigureSelectionIsEmpty();
        ConfigurePlaceholderVisible();
        SetCurrentValue(SelectedCountProperty, Mode == SelectMode.Single ? (SelectedOption is null ? 0 : 1) : SelectedOptions?.Count ?? 0);
        CleanRuntimeDynamicOptions();
        ConfigureSingleFilterTextBox();
    }

    private void ConfigureSelectionIsEmpty()
    {
        if (Mode == SelectMode.Single)
        {
            SetCurrentValue(IsSelectionEmptyProperty, SelectedOption == null);
        }
        else
        {
            SetCurrentValue(IsSelectionEmptyProperty, SelectedOptions == null || SelectedOptions?.Count == 0);
        }
    }

    private void ConfigureSingleFilterTextBox()
    {
        if (_singleFilterInput == null)
        {
            return;
        }

        _singleFilterInput.Width = double.NaN;

        if (Mode != SelectMode.Single)
        {
            _singleFilterInput.Focusable            = false;
            _singleFilterInput.IsCaretLockedToStart = true;
            _singleFilterInput.IsReadOnly           = true;
            _singleFilterInput.PlaceholderText      = null;
            SetSingleFilterInputText(null);
            ResetSingleFilterInputCaret();
            return;
        }

        var selectedText = SelectedOption?.Header?.ToString();
        var isEditableSearch = IsDropDownOpen && IsEffectiveFilterEnabled;
        _singleFilterInput.Focusable            = IsEffectiveFilterEnabled;
        _singleFilterInput.IsCaretLockedToStart = !isEditableSearch;
        if (isEditableSearch)
        {
            _singleFilterInput.IsReadOnly           = false;
            _singleFilterInput.PlaceholderText      = selectedText ?? PlaceholderText;
            if (!string.Equals(_singleFilterInput.Text?.Trim(), FilterValue?.ToString(), StringComparison.Ordinal))
            {
                SetSingleFilterInputText(FilterValue?.ToString() ?? string.Empty);
            }
        }
        else
        {
            _singleFilterInput.IsReadOnly           = true;
            _singleFilterInput.PlaceholderText      = PlaceholderText;
            SetSingleFilterInputText(selectedText ?? string.Empty);
            ResetSingleFilterInputCaret();
        }
    }

    private void SetSingleFilterInputText(string? text)
    {
        if (_singleFilterInput == null || _singleFilterInput.Text == text)
        {
            return;
        }

        _syncingSingleFilterInputText = true;
        try
        {
            _singleFilterInput.Text = text;
        }
        finally
        {
            _syncingSingleFilterInputText = false;
        }
    }

    private void ResetSingleFilterInputCaret()
    {
        if (_singleFilterInput == null)
        {
            return;
        }

        _singleFilterInput.ResetCaretToStart();
    }

    private void SyncSearchInput()
    {
        if (Mode == SelectMode.Single)
        {
            ConfigureSingleFilterTextBox();
        }
        else if (IsEffectiveFilterEnabled)
        {
            _selectedOptionsBox?.SetSearchInputText(FilterValue?.ToString());
        }
    }

    private void HandleSearchInputTextChanged(TextChangedEventArgs e)
    {
        if (_candidateList is null || !IsDropDownOpen || !IsEffectiveFilterEnabled ||
            e.Source is not SelectFilterTextBox { IsComposing: false } textInput || _syncingSingleFilterInputText ||
            (Mode == SelectMode.Single
                ? !ReferenceEquals(textInput, _singleFilterInput)
                : _selectedOptionsBox?.IsSearchInput(textInput) != true))
        {
            return;
        }

        ++_pasteVersion;
        if (Mode != SelectMode.Single && textInput.Text is { Length: > 0 } text &&
            !string.Equals(text, FilterValue?.ToString(), StringComparison.Ordinal) && TryCommitTokens(text))
        {
            e.Handled = true;
            return;
        }

        var searchText = textInput.Text?.Trim();
        if (!string.Equals(searchText, FilterValue?.ToString() ?? string.Empty, StringComparison.Ordinal))
        {
            SetCurrentValue(FilterValueProperty, string.IsNullOrEmpty(searchText) ? null : searchText);
        }
        e.Handled = true;
    }

    private void HandleTagCloseRequest(RoutedEventArgs e)
    {
        if (Mode == SelectMode.Single)
        {
            return;
        }
        if (e.Source is SelectTag tag && tag.Item is ISelectOption tagOption)
        {
            if (SelectedOptions != null)
            {
                var selectedOptions = new List<ISelectOption>(SelectedOptions.Count > 0 ? SelectedOptions.Count - 1 : 0);
                var removed         = false;
                foreach (var selectedItem in SelectedOptions)
                {
                    if (!removed && ReferenceEquals(selectedItem, tagOption))
                    {
                        removed = true;
                        continue;
                    }
                    selectedOptions.Add(selectedItem);
                }
                if (removed)
                {
                    SelectedOptions = selectedOptions;
                }
            }

        }
        e.Handled = true;
    }

    private void ConfigureEffectiveSearchEnabled()
    {
        IsEffectiveFilterEnabled = Mode == SelectMode.Tags || IsSearchEnabled;
    }

}
