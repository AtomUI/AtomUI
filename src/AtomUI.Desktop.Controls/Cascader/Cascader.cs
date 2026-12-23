using System.Collections;
using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls.DataLoad;
using AtomUI.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using ItemCollection = AtomUI.Collections.ItemCollection;

/// <summary>
/// Cascade selection control: a drop-down select that presents a tree of <see cref="ICascaderOption" /> level by
/// level and selects one option or, with <see cref="IsMultiple" />, a set of options.
/// </summary>
public partial class Cascader : AbstractSelect
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IsFilterEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsFilterEnabledProperty =
        AvaloniaProperty.Register<Cascader, bool>(nameof(IsFilterEnabled));

    /// <summary>
    /// Identifies the <see cref="ShowCheckedStrategy" /> property.
    /// </summary>
    public static readonly StyledProperty<TreeSelectCheckedStrategy> ShowCheckedStrategyProperty =
        AvaloniaProperty.Register<Cascader, TreeSelectCheckedStrategy>(
            nameof(ShowCheckedStrategy), TreeSelectCheckedStrategy.All);
    
    /// <summary>
    /// Identifies the <see cref="IsMultiple" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMultipleProperty =
        AvaloniaProperty.Register<Cascader, bool>(
            nameof(IsMultiple));
    
    /// <summary>
    /// Identifies the <see cref="OptionsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<ICascaderOption>?> OptionsSourceProperty =
        CascaderView.OptionsSourceProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="OptionTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OptionTemplateProperty =
        CascaderView.OptionTemplateProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="SelectedOption" /> property.
    /// </summary>
    public static readonly DirectProperty<Cascader, ICascaderOption?> SelectedOptionProperty =
        AvaloniaProperty.RegisterDirect<Cascader, ICascaderOption?>(
            nameof(SelectedOption),
            o => o.SelectedOption,
            (o, v) => o.SelectedOption = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);
    
    /// <summary>
    /// Identifies the <see cref="SelectedOptions" /> property.
    /// </summary>
    public static readonly DirectProperty<Cascader, IList<ICascaderOption>?> SelectedOptionsProperty =
        AvaloniaProperty.RegisterDirect<Cascader, IList<ICascaderOption>?>(
            nameof(SelectedOptions),
            o => o.SelectedOptions,
            (o, v) => o.SelectedOptions = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);
    
    /// <summary>
    /// Identifies the <see cref="ExpandIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<IconTemplate?> ExpandIconProperty =
        CascaderView.ExpandIconProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="LoadingIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<IconTemplate?> LoadingIconProperty =
        CascaderView.LoadingIconProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="ExpandTrigger" /> property.
    /// </summary>
    public static readonly StyledProperty<CascaderViewExpandTrigger> ExpandTriggerProperty =
        CascaderView.ExpandTriggerProperty.AddOwner<Cascader>();

    /// <summary>
    /// Identifies the <see cref="DataLoader" /> property.
    /// </summary>
    public static readonly StyledProperty<ICascaderItemDataLoader?> DataLoaderProperty =
        CascaderView.DataLoaderProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        CascaderView.FilterProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="HighlightMode" /> property.
    /// </summary>
    public static readonly StyledProperty<TextHighlightMode> HighlightModeProperty =
        CascaderView.HighlightModeProperty.AddOwner<Cascader>();

    /// <summary>
    /// Identifies the <see cref="HighlightFontWeight" /> property.
    /// </summary>
    public static readonly StyledProperty<FontWeight?> HighlightFontWeightProperty =
        CascaderView.HighlightFontWeightProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="HighlightForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> HighlightForegroundProperty =
        CascaderView.HighlightForegroundProperty.AddOwner<Cascader>();

    /// <summary>
    /// Identifies the <see cref="HighlightBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> HighlightBackgroundProperty =
        CascaderView.HighlightBackgroundProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Identifies the <see cref="DefaultSelectOptionPath" /> property.
    /// </summary>
    public static readonly StyledProperty<TreeNodePath?> DefaultSelectOptionPathProperty =
        AvaloniaProperty.Register<Cascader, TreeNodePath?>(nameof(DefaultSelectOptionPath));
    
    /// <summary>
    /// Identifies the <see cref="IsCheckStrictly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCheckStrictlyProperty =
        CascaderView.IsCheckStrictlyProperty.AddOwner<Cascader>();

    /// <summary>
    /// Identifies the <see cref="IsAllowSelectParent" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAllowSelectParentProperty =
        CascaderView.IsAllowSelectParentProperty.AddOwner<Cascader>();
    
    /// <summary>
    /// Enables the search input in the open dropdown. The default is false.
    /// </summary>
    public bool IsFilterEnabled
    {
        get => GetValue(IsFilterEnabledProperty);
        set => SetValue(IsFilterEnabledProperty, value);
    }

    /// <summary>
    /// Chooses which selected options are shown as tags in the selection box. It applies only when
    /// <see cref="IsMultiple" /> is <see langword="true" />. With
    /// <see cref="TreeSelectCheckedStrategy.ShowParent" />, a selected option is shown in place of the options
    /// selected below it once all of its children are selected. With
    /// <see cref="TreeSelectCheckedStrategy.ShowChild" />, only selected options that have no children are shown.
    /// <see cref="TreeSelectCheckedStrategy.All" /> (the default) shows every selected option.
    /// </summary>
    public TreeSelectCheckedStrategy ShowCheckedStrategy
    {
        get => GetValue(ShowCheckedStrategyProperty);
        set => SetValue(ShowCheckedStrategyProperty, value);
    }
    
    /// <summary>
    /// Enables multiple selection: options are checked in the drop-down, the selection is held by
    /// <see cref="SelectedOptions" /> and shown as tags. When <see langword="false" /> (the default), a single
    /// option is selected and <see cref="SelectedOption" /> is shown as a path.
    /// </summary>
    public bool IsMultiple
    {
        get => GetValue(IsMultipleProperty);
        set => SetValue(IsMultipleProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the source of the options offered in the drop-down: an enumerable of
    /// <see cref="ICascaderOption" /> items, where the children of an option form the next level. A new source
    /// replaces the items of <see cref="Options" />. The control keeps selected nodes still in the tree,
    /// resolves the others by their full paths and drops any selections it cannot resolve.
    /// </summary>
    public IEnumerable<ICascaderOption>? OptionsSource
    {
        get => GetValue(OptionsSourceProperty);
        set => SetValue(OptionsSourceProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the template that renders an option in the drop-down. Its data item is an
    /// <see cref="ICascaderOption" />. The registered default is <see langword="null" />; the theme then supplies a
    /// template that shows the <c>Header</c> of the option.
    /// </summary>
    [InheritDataTypeFromItems("OptionsSource")]
    public IDataTemplate? OptionTemplate
    {
        get => GetValue(OptionTemplateProperty);
        set => SetValue(OptionTemplateProperty, value);
    }
    
    private ICascaderOption? _selectedOption;
    
    /// <summary>
    /// Gets or sets the option selected in single-selection mode. Assign an option of the current
    /// <see cref="Options" />: the path shown in the selection box is built from its <c>ParentNode</c> chain.
    /// Setting it reports the new value to the owning FormItem and forwards the option to the drop-down view.
    /// <see langword="null" /> clears the selection, so the placeholder can show.
    /// </summary>
    public ICascaderOption? SelectedOption
    {
        get => _selectedOption;
        set => SetAndRaise(SelectedOptionProperty, ref _selectedOption, value);
    }
        
    private IList<ICascaderOption>? _checkedOptions;
    
    /// <summary>
    /// Gets or sets the options selected in multiple-selection mode; its items are shown as tags, chosen by
    /// <see cref="ShowCheckedStrategy" />. The default is <see langword="null" />, which means that nothing is
    /// selected. Assign a list that implements <c>INotifyCollectionChanged</c> to have later changes of the list
    /// tracked. When options are checked in the drop-down, the control replaces this value with a new list.
    /// </summary>
    public IList<ICascaderOption>? SelectedOptions
    {
        get => _checkedOptions;
        set => SetAndRaise(SelectedOptionsProperty, ref _checkedOptions, value);
    }
    
    /// <summary>
    /// Gets or sets the template of the icon that marks an option which has a next level. Set it on the
    /// Cascader; the theme forwards it to the option items. The registered default is
    /// <see langword="null" />; the theme then supplies a right arrow.
    /// </summary>
    public IconTemplate? ExpandIcon
    {
        get => GetValue(ExpandIconProperty);
        set => SetValue(ExpandIconProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the template of the icon shown on an option item while its children are being loaded by the
    /// <see cref="DataLoader" />. Set it on the Cascader; the theme forwards it to the option items. The
    /// registered default is <see langword="null" />; the theme then supplies a spinning loading icon.
    /// </summary>
    public IconTemplate? LoadingIcon
    {
        get => GetValue(LoadingIconProperty);
        set => SetValue(LoadingIconProperty, value);
    }
    
    /// <summary>
    /// Gets or sets what expands an option that has children into the next level: clicking it
    /// (<see cref="CascaderViewExpandTrigger.Click" />, the default) or resting the pointer on it
    /// (<see cref="CascaderViewExpandTrigger.Hover" />). Set it on the Cascader; the theme forwards it to the
    /// drop-down view.
    /// </summary>
    public CascaderViewExpandTrigger ExpandTrigger
    {
        get => GetValue(ExpandTriggerProperty);
        set => SetValue(ExpandTriggerProperty, value);
    }

    /// <summary>
    /// Gets or sets the loader that supplies the children of an option on demand when the option is expanded.
    /// Set it on the Cascader; the theme forwards it to the drop-down view. The default is
    /// <see langword="null" />, which turns loading on demand off; only the children already present in the
    /// option tree are shown.
    /// </summary>
    public ICascaderItemDataLoader? DataLoader
    {
        get => GetValue(DataLoaderProperty);
        set => SetValue(DataLoaderProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the filter that decides which options stay visible while text is typed in the search box.
    /// Set it on the Cascader; the theme forwards it to the drop-down view. If the value is still
    /// <see langword="null" /> when the control is initialized, a
    /// <see cref="ValueFilterMode.Contains" /> filter is set as the current value, which leaves a binding in
    /// place. A <see langword="null" /> set afterwards disables filtering.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }
    
    /// <summary>
    /// How matched text is styled in the filtered result. Defaults to individual matches.
    /// </summary>
    public TextHighlightMode HighlightMode
    {
        get => GetValue(HighlightModeProperty);
        set => SetValue(HighlightModeProperty, value);
    }

    /// <summary>
    /// The weight of highlighted text. Defaults to bold. Null preserves the original weight.
    /// </summary>
    public FontWeight? HighlightFontWeight
    {
        get => GetValue(HighlightFontWeightProperty);
        set => SetValue(HighlightFontWeightProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the brush of the highlighted match in the option paths of the filtered list. Set it on the
    /// Cascader; the theme forwards it to the drop-down view. The registered default is
    /// <see langword="null" />; the theme then supplies the <c>FilterHighlightColor</c> token of the Cascader.
    /// </summary>
    public IBrush? HighlightForeground
    {
        get => GetValue(HighlightForegroundProperty);
        set => SetValue(HighlightForegroundProperty, value);
    }

    /// <summary>
    /// The background of highlighted text. The default leaves the background unchanged.
    /// </summary>
    public IBrush? HighlightBackground
    {
        get => GetValue(HighlightBackgroundProperty);
        set => SetValue(HighlightBackgroundProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the option path that the drop-down expands along by default and that is shown as selected
    /// while nothing is selected in single-selection mode. Each segment names the option of one level by its
    /// <c>ItemKey</c>, falling back to <c>Value</c> only when the key is null. Displaying the path leaves
    /// <see cref="SelectedOption" /> null until an option is picked or assigned.
    /// </summary>
    public TreeNodePath? DefaultSelectOptionPath
    {
        get => GetValue(DefaultSelectOptionPathProperty);
        set => SetValue(DefaultSelectOptionPathProperty, value);
    }
    
    /// <summary>
    /// Whether checks in multiple selection affect only the chosen option. Defaults to false.
    /// </summary>
    public bool IsCheckStrictly
    {
        get => GetValue(IsCheckStrictlyProperty);
        set => SetValue(IsCheckStrictlyProperty, value);
    }

    /// <summary>
    /// Gets or sets whether an option that has children can be selected as a single value. When
    /// <see langword="true" />, clicking such an option selects it and double-clicking it closes the drop-down.
    /// When <see langword="false" /> (the default), only options without children can be selected. Set it on the
    /// Cascader; the theme forwards it to the drop-down view.
    /// </summary>
    public bool IsAllowSelectParent
    {
        get => GetValue(IsAllowSelectParentProperty);
        set => SetValue(IsAllowSelectParentProperty, value);
    }
    
    /// <summary>
    /// Gets an <see cref="ItemsSourceView" /> over the <see cref="Options" /> collection, created on demand.
    /// </summary>
    public ItemsSourceView OptionsView => ItemsSourceView.GetOrCreate(_options);
    
    /// <summary>
    /// Gets the options offered in the drop-down. Declare them as XAML content of the Cascader or add them here;
    /// each item must implement <see cref="ICascaderOption" />, and the children of an option form the next level.
    /// Setting <see cref="OptionsSource" /> replaces the items of this collection.
    /// </summary>
    [Content]
    public ItemCollection Options => _options;
    
    #endregion

    #region 内部属性定义
    
    internal static readonly DirectProperty<Cascader, bool> IsMaxSelectReachedProperty =
        AvaloniaProperty.RegisterDirect<Cascader, bool>(nameof(IsMaxSelectReached),
            o => o.IsMaxSelectReached,
            (o, v) => o.IsMaxSelectReached = v);
    
    internal static readonly DirectProperty<Cascader, IList<ICascaderOption>?> EffectiveSelectedOptionsProperty =
        AvaloniaProperty.RegisterDirect<Cascader, IList<ICascaderOption>?>(
            nameof(EffectiveSelectedOptions),
            o => o.EffectiveSelectedOptions,
            (o, v) => o.EffectiveSelectedOptions = v);
    
    internal static readonly DirectProperty<Cascader, string?> SelectedOptionPathProperty =
        AvaloniaProperty.RegisterDirect<Cascader, string?>(
            nameof(SelectedOptionPath),
            o => o.SelectedOptionPath,
            (o, v) => o.SelectedOptionPath = v);
    
    internal static readonly DirectProperty<Cascader, bool> IsEffectiveEmptyVisibleProperty =
        AvaloniaProperty.RegisterDirect<Cascader, bool>(
            nameof(IsEffectiveEmptyVisible),
            o => o.IsEffectiveEmptyVisible,
            (o, v) => o.IsEffectiveEmptyVisible = v);
    
    private bool _isMaxSelectReached;

    internal bool IsMaxSelectReached
    {
        get => _isMaxSelectReached;
        set => SetAndRaise(IsMaxSelectReachedProperty, ref _isMaxSelectReached, value);
    }
    
    private IList<ICascaderOption>? _effectiveSelectedOptions;

    internal IList<ICascaderOption>? EffectiveSelectedOptions
    {
        get => _effectiveSelectedOptions;
        set => SetAndRaise(EffectiveSelectedOptionsProperty, ref _effectiveSelectedOptions, value);
    }
    
    private string? _selectOptionPath;

    internal string? SelectedOptionPath
    {
        get => _selectOptionPath;
        set => SetAndRaise(SelectedOptionPathProperty, ref _selectOptionPath, value);
    }

    private bool _isEffectiveEmptyVisible = false;
    internal bool IsEffectiveEmptyVisible
    {
        get => _isEffectiveEmptyVisible;
        set => SetAndRaise(IsEffectiveEmptyVisibleProperty, ref _isEffectiveEmptyVisible, value);
    }
    #endregion
    
    private readonly ItemCollection _options = new();
    private SelectFilterTextBox? _singleFilterInput;
    private CascaderView? _cascaderView;
    private INotifyCollectionChanged? _selectedOptionsCollectionChangedSource;
    private HashSet<INotifyCollectionChanged>? _selectionBranches;
    private HashSet<BindableCascaderOption>? _selectionParents;
    private bool _isDefaultSelectOptionPathApplied;
    private bool _isEnterKeyPressed;

    static Cascader()
    {
        FocusableProperty.OverrideDefaultValue<Cascader>(true);
        KeyDownEvent.AddClassHandler<Cascader>((control, e) => control.HandlePreviewKeyDown(e), RoutingStrategies.Tunnel);
        SelectHandle.ClearRequestedEvent.AddClassHandler<Cascader>((target, args) => target.HandleClearRequest());
        SelectFilterTextBox.TextChangedEvent.AddClassHandler<Cascader>((x, e) => x.HandleSearchInputTextChanged(e));
        SelectTag.ClosedEvent.AddClassHandler<Cascader>((x, e) => x.HandleTagCloseRequest(e));
    }

    public Cascader()
    {
        Options.CollectionChanged += HandleCascaderOptionsChanged;
    }
    
    private void ReplaceOptionsSource(IEnumerable<ICascaderOption>? source)
    {
        // ItemCollection reports the old and new roots separately during a swap.
        // Resolve the selection once, against the final roots.
        _options.CollectionChanged -= HandleCascaderOptionsChanged;
        try
        {
            _options.SetItemsSource(source);
        }
        finally
        {
            _options.CollectionChanged += HandleCascaderOptionsChanged;
        }
        if (!ReferenceEquals(OptionsSource, source))
        {
            return;
        }
        ProjectOptions();
        if (!ReferenceEquals(OptionsSource, source))
        {
            return;
        }
        if (SelectedOption is { } selected)
        {
            SelectedOption = ResolveReplacement(selected);
        }
        if (SelectedOptions is { Count: > 0 } previous)
        {
            var remapped = new List<ICascaderOption>(previous.Count);
            foreach (var option in previous)
            {
                if (ResolveReplacement(option) is { } replacement)
                {
                    remapped.Add(replacement);
                }
            }
            if (!previous.SequenceEqual(remapped, ReferenceEqualityComparer.Instance))
            {
                SelectedOptions = remapped.Count == 0 ? null : remapped;
            }
        }
        ApplyDefaultSelectOptionPath();
        ProjectSelection();
    }

    private ICascaderOption? ResolveReplacement(ICascaderOption option)
    {
        if (CascaderView.ContainsOption(_options, option))
        {
            return option;
        }
        var path = BuildOptionIdentityPath(option);
        return path == null ? null : CascaderView.FindOption(_options, path);
    }

    private void ProjectOptions()
    {
        if (_cascaderView != null)
        {
            _cascaderView.OptionsSource = Options.Cast<ICascaderOption>().ToArray();
        }
    }

    private void HandleCascaderOptionsChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        ProjectOptions();
        ReconcileSelection(args);
        ApplyDefaultSelectOptionPath();
    }

    private void ReconcileSelection(NotifyCollectionChangedEventArgs args)
    {
        if (args.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace
            or NotifyCollectionChangedAction.Reset)
        {
            if (SelectedOption != null && !CascaderView.ContainsOption(_options, SelectedOption))
            {
                SelectedOption = null;
            }
            if (SelectedOptions is { Count: > 0 } selected)
            {
                var kept = selected.Where(option => CascaderView.ContainsOption(_options, option)).ToList();
                if (kept.Count != selected.Count)
                {
                    SelectedOptions = kept.Count == 0 ? null : kept;
                }
            }
        }
        ProjectSelection();
    }

    private void ObserveSelectionBranches()
    {
        ReleaseSelectionBranches();
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }
        if (IsMultiple && SelectedOptions != null)
        {
            foreach (var option in SelectedOptions)
            {
                ObserveAncestors(option);
            }
        }
        else if (!IsMultiple && SelectedOption != null)
        {
            ObserveAncestors(SelectedOption);
        }
    }

    private void ObserveAncestors(ICascaderOption option)
    {
        for (var parent = option.ParentNode as ICascaderOption; parent != null;
             parent = parent.ParentNode as ICascaderOption)
        {
            if (parent is BindableCascaderOption bindable &&
                (_selectionParents ??= []).Add(bindable))
            {
                bindable.PropertyChanged += HandleParentChanged;
            }
            if (parent.Children is INotifyCollectionChanged branch)
            {
                if (!(_selectionBranches ??= new(ReferenceEqualityComparer.Instance)).Add(branch))
                {
                    break;
                }
                branch.CollectionChanged += HandleBranchChanged;
            }
        }
    }

    private void HandleParentChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == BindableCascaderOption.ChildrenProperty)
        {
            ObserveSelectionBranches();
            ReconcileSelection(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
    }

    private void HandleBranchChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        ReconcileSelection(args);
    }

    private void ReleaseSelectionBranches()
    {
        if (_selectionBranches != null)
        {
            foreach (var branch in _selectionBranches)
            {
                branch.CollectionChanged -= HandleBranchChanged;
            }
            _selectionBranches.Clear();
        }
        if (_selectionParents != null)
        {
            foreach (var parent in _selectionParents)
            {
                parent.PropertyChanged -= HandleParentChanged;
            }
            _selectionParents.Clear();
        }
    }

    /// <summary>
    /// Calls the base member first, then supplies a <see cref="ValueFilterMode.Contains" /> filter when
    /// <see cref="Filter" /> is null, preserving any binding.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Filter == null)
        {
            SetCurrentValue(FilterProperty, ValueFilterFactory.BuildFilter(ValueFilterMode.Contains));
        }
    }

    /// <summary>
    /// Starts tracking changes of the <see cref="SelectedOptions" /> collection and refreshes the state derived
    /// from the selection. The base member is called first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConfigureSelectedOptionsCollectionChangedSource(SelectedOptions);
        ConfigureSelectedOptionsValueState();
    }

    /// <summary>
    /// Stops tracking the <see cref="SelectedOptions" /> collection and clears the flag that suppresses
    /// auto-repeated Enter presses. The base member is called last.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseSelectionBranches();
        ReleaseSelectedOptionsCollectionChangedSource();
        _isEnterKeyPressed = false;
        base.OnDetachedFromVisualTree(e);
    }
    
    private void HandleClearRequest()
    {
        Clear();
    }
    
    /// <summary>
    /// Clears the selection in either mode: sets <see cref="SelectedOption" />, <see cref="SelectedOptions" /> and
    /// the path shown in the selection box to <see langword="null" />. It does not restore a
    /// <see cref="DefaultSelectOptionPath" />.
    /// </summary>
    public void Clear()
    {
        _isDefaultSelectOptionPathApplied = false;
        SelectedOption     = null;
        SelectedOptionPath = null;
        SelectedOptions    = null;
    }
    
    private void ConfigurePlaceholderVisible()
    {
        if (IsMultiple)
        {
            SetCurrentValue(IsPlaceholderTextVisibleProperty, (SelectedOptions == null || SelectedOptions?.Count == 0) && 
                                                              string.IsNullOrWhiteSpace(FilterValue?.ToString()) &&
                                                              string.IsNullOrWhiteSpace(SelectedOptionPath));
        }
        else
        {
            SetCurrentValue(IsPlaceholderTextVisibleProperty, SelectedOption == null && 
                                                              string.IsNullOrWhiteSpace(FilterValue?.ToString()) &&
                                                              string.IsNullOrWhiteSpace(SelectedOptionPath));
        }
       
    }
    
    /// <summary>
    /// Handles the keys that act on the drop-down: Down, Enter and Space open it, Escape closes it and F4 toggles
    /// it. While it is open, keys are passed to the drop-down view first. The base member is called first.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        HandleKeyDownCore(e);
    }

    /// <summary>
    /// Clears the flag that suppresses auto-repeated Enter presses, here and in the drop-down view, when keyboard
    /// focus leaves the control as a whole. The base member is called first.
    /// </summary>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        if (!IsKeyboardFocusWithin)
        {
            _isEnterKeyPressed = false;
            _cascaderView?.HandleKeyUp(new KeyEventArgs { Key = Key.Enter });
        }
    }

    /// <summary>
    /// Clears the flag that suppresses auto-repeated Enter presses when Enter is released, and passes every key
    /// release to the drop-down view, which clears its own flag. The base member is called last.
    /// </summary>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _isEnterKeyPressed = false;
        }
        _cascaderView?.HandleKeyUp(e);
        base.OnKeyUp(e);
    }

    private void HandlePreviewKeyDown(KeyEventArgs e)
    {
        if (IsDropDownOpen && e.Source is Avalonia.Controls.TextBox &&
            (e.Key is Key.Up or Key.Down or Key.Enter or Key.Escape ||
             (e.Key == Key.Back && e.Source is Avalonia.Controls.TextBox { Text: null or "" } &&
              _cascaderView?.IsFiltering == false)))
        {
            HandleKeyDownCore(e);
        }
    }

    private void HandleKeyDownCore(KeyEventArgs e)
    {
        if (e.Handled || !IsEnabled || CascaderView.IsComposingKeyInput(e.Source) ||
            (e.KeyModifiers != KeyModifiers.None && e.Key != Key.F4))
        {
            return;
        }
        if (e.Key == Key.Enter)
        {
            if (_isEnterKeyPressed)
            {
                e.Handled = true;
                return;
            }
            _isEnterKeyPressed = true;
        }
        if (IsDropDownOpen)
        {
            _cascaderView?.HandleKeyDown(e);
            if (e.Handled)
            {
                return;
            }
            if (e.Key == Key.Escape)
            {
                SetCurrentValue(IsDropDownOpenProperty, false);
                e.Handled = true;
            }
        }
        else if ((e.Key == Key.Down && !this.IsAllowedXYNavigationMode(e.KeyDeviceType)) ||
                 e.Key is Key.Enter or Key.Space)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            e.Handled = true;
        }
        if (e.Key == Key.F4)
        {
            SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            e.Handled = true;
        }
    }

    private void HandleCascaderViewCloseRequested(object? sender, EventArgs e)
    {
        SetCurrentValue(IsDropDownOpenProperty, false);
    }
    
    /// <summary>
    /// Keeps the control in step with property changes: refreshes the search box and the popup width, the state
    /// derived from the selection and from <see cref="IsMultiple" /> (placeholder, shown path, tags, selected
    /// count), and shows a changed <see cref="DefaultSelectOptionPath" /> while nothing is selected. The base
    /// member is called first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OptionsSourceProperty)
        {
            ReplaceOptionsSource(OptionsSource);
        }
        else if (change.Property == IsDropDownOpenProperty)
        {
            ConfigureSingleFilterTextBox();
        }
        else if (change.Property == IsPopupMatchSelectWidthProperty)
        {
            ConfigurePopupMinWith(DesiredSize.Width);
        }
        else if (change.Property == SelectedOptionProperty || change.Property == SelectedOptionsProperty)
        {
            if (change.Property == SelectedOptionsProperty)
            {
                ConfigureSelectedOptionsCollectionChangedSource(SelectedOptions);
            }
            if (IsMultiple == (change.Property == SelectedOptionsProperty))
            {
                _isDefaultSelectOptionPathApplied = false;
                ConfigureSelectedOptionsValueState();
                if (ReferenceEquals(change.NewValue, NotifyGetFormValue()))
                {
                    NotifyFormValueChanged(change.NewValue);
                }
            }
        }
        else if (change.Property == IsMultipleProperty)
        {
            ConfigureSelectedOptionsValueState();
            ApplyDefaultSelectOptionPath();
            NotifyFormValueChanged(NotifyGetFormValue());
        }
        else if (change.Property == MaxCountProperty)
        {
            ConfigureMaxSelectReached();
        }
        else if (change.Property == ShowCheckedStrategyProperty || change.Property == IsCheckStrictlyProperty)
        {
            BuildEffectiveSelectedOptions();
        }
        else if (change.Property == DefaultSelectOptionPathProperty)
        {
            ApplyDefaultSelectOptionPath();
        }
        else if (change.Property == FilterValueProperty || change.Property == SelectedOptionPathProperty)
        {
            ConfigurePlaceholderVisible();
        }
    }

    /// <summary>
    /// Calls the base member first, then resolves <c>PART_SingleFilterInput</c> and <c>PART_CascaderView</c>.
    /// When the view changes, detaches the previous view and gives the new one the current options and selection.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _singleFilterInput = e.NameScope.Find<SelectFilterTextBox>("PART_SingleFilterInput");
        var view = e.NameScope.Find<CascaderView>("PART_CascaderView");
        if (!ReferenceEquals(_cascaderView, view))
        {
            if (_cascaderView is { } previous)
            {
                previous.CheckSelectionCommitted -= HandleCascaderViewItemsCheckedChanged;
                previous.ItemDoubleClicked -= HandleCascaderViewItemDoubleClicked;
                previous.OptionSelected -= HandleCascaderViewItemSelected;
                previous.CloseRequested -= HandleCascaderViewCloseRequested;
                previous.OptionsSource = null;
            }
            _cascaderView = view;
            if (view != null)
            {
                view.CheckSelectionCommitted += HandleCascaderViewItemsCheckedChanged;
                view.ItemDoubleClicked += HandleCascaderViewItemDoubleClicked;
                view.OptionSelected += HandleCascaderViewItemSelected;
                view.CloseRequested += HandleCascaderViewCloseRequested;
                ProjectOptions();
                ProjectSelection();
            }
        }

        ConfigurePlaceholderVisible();
        ConfigureSelectionIsEmpty();
        UpdatePseudoClasses();
        ConfigureSingleFilterTextBox();
    }
    
    /// <summary>
    /// Runs after the drop-down has closed. In single-selection mode it clears the search box and the filter
    /// value, lets the search box size itself again and resets the interaction state of the drop-down view. The
    /// base member is called last.
    /// </summary>
    protected override void PopupClosed(object? sender, EventArgs e)
    {
        if (!IsMultiple && _singleFilterInput != null)
        {
            _singleFilterInput.Clear();
            _singleFilterInput.Width = double.NaN;
            SetCurrentValue(FilterValueProperty, null);
            _cascaderView?.ResetInteractionState();
        }
        base.PopupClosed(sender, e);
    }

    /// <summary>
    /// Runs after the drop-down has opened. In single-selection mode it restores the selected option in the
    /// drop-down view and moves keyboard focus to the search box. The base member is called first.
    /// </summary>
    protected override void PopupOpened(object? sender, EventArgs e)
    {
        base.PopupOpened(sender, e);
        if (!IsMultiple)
        {
            _cascaderView?.RestoreSelectedOptionPath();
            _singleFilterInput?.Focus();
        }
    }

    private void HandleCascaderViewItemsCheckedChanged(object? sender, EventArgs e)
    {
        if (IsMultiple && _cascaderView != null)
        {
            SelectedOptions = _cascaderView.SelectedOptions?.ToList();
        }
    }

    private void ConfigureSelectedOptionsCollectionChangedSource(IList<ICascaderOption>? selectedOptions)
    {
        if (!this.IsAttachedToVisualTree())
        {
            ReleaseSelectedOptionsCollectionChangedSource();
            return;
        }

        if (ReferenceEquals(_selectedOptionsCollectionChangedSource, selectedOptions))
        {
            return;
        }

        ReleaseSelectedOptionsCollectionChangedSource();

        _selectedOptionsCollectionChangedSource = selectedOptions as INotifyCollectionChanged;
        if (_selectedOptionsCollectionChangedSource != null)
        {
            _selectedOptionsCollectionChangedSource.CollectionChanged += HandleSelectedOptionsCollectionChanged;
        }
    }

    private void ReleaseSelectedOptionsCollectionChangedSource()
    {
        if (_selectedOptionsCollectionChangedSource != null)
        {
            _selectedOptionsCollectionChangedSource.CollectionChanged -= HandleSelectedOptionsCollectionChanged;
            _selectedOptionsCollectionChangedSource = null;
        }
    }

    private void HandleSelectedOptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!ReferenceEquals(sender, _selectedOptionsCollectionChangedSource))
        {
            return;
        }

        if (IsMultiple)
        {
            ConfigureSelectedOptionsValueState();
            if (ReferenceEquals(sender, SelectedOptions))
            {
                NotifyFormValueChanged(SelectedOptions);
            }
        }
    }

    private void ConfigureSelectedOptionsValueState()
    {
        if (!_isDefaultSelectOptionPathApplied || IsMultiple || SelectedOption != null)
        {
            SelectedOptionPath = !IsMultiple && SelectedOption != null ? FormatPath(SelectedOption) : null;
        }
        ConfigurePlaceholderVisible();
        ConfigureSelectionIsEmpty();
        SetCurrentValue(SelectedCountProperty, IsMultiple ? SelectedOptions?.Count ?? 0 : SelectedOption == null ? 0 : 1);
        ObserveSelectionBranches();
        ProjectSelection();
        BuildEffectiveSelectedOptions();
        ConfigureMaxSelectReached();
    }

    private void ConfigureSelectionIsEmpty()
    {
        if (IsMultiple)
        {
            SetCurrentValue(IsSelectionEmptyProperty, SelectedOptions == null || SelectedOptions?.Count == 0);
        }
        else
        {
            SetCurrentValue(IsSelectionEmptyProperty, SelectedOption == null);
        }
    }
    
    private void ConfigureSingleFilterTextBox()
    {
        if (_singleFilterInput != null)
        {
            if (IsDropDownOpen)
            {
                _singleFilterInput.Width = _singleFilterInput.Bounds.Width;
            }
        }
    }
    
    /// <summary>
    /// Marks a press inside the open drop-down popup as handled. When the drop-down is closed, it sets the
    /// <c>:pressed</c> pseudo-class; <see cref="OnPointerReleased" /> toggles the drop-down only when that
    /// pseudo-class is set. The base member is called first.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        
        if(!e.Handled && e.Source is Visual source)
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
                var filterTextBox = sourceControl.FindAncestorOfType<SelectFilterTextBox>();
                if (filterTextBox != null)
                {
                    return;
                }
        
                var parent = sourceControl.FindAncestorOfType<IconButton>();
                var tag    = parent?.FindAncestorOfType<SelectTag>();
                if (tag != null)
                {
                    return;
                }
            }
            else
            {
                SetCurrentValue(IsDropDownOpenProperty, false); 
                e.Handled = true;
            }
        }
        else
        {
            PseudoClasses.Set(StdPseudoClass.Pressed, true);
        }
    }
    
    /// <summary>
    /// Toggles the drop-down when the release ends a press that started on the closed control and lands outside
    /// the drop-down popup, unless it lands on the close button of a selected tag. In every case it clears the
    /// <c>:pressed</c> pseudo-class. A release inside the open drop-down popup is marked handled. The base member
    /// is called last.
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
                    var parent = sourceControl.FindAncestorOfType<IconButton>();
                    var tag    = parent?.FindAncestorOfType<SelectTag>();
                    if (tag != null)
                    {
                        clickInTagCloseButton = true;
                    }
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
    
    private void HandleCascaderViewItemDoubleClicked(object? sender, CascaderItemDoubleClickedEventArgs eventArgs)
    {
        if (!IsMultiple && IsAllowSelectParent)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
        }
    }

    private void HandleCascaderViewItemSelected(object? sender, CascaderOptionSelectedEventArgs eventArgs)
    {
        if (!IsMultiple)
        {
            var option = eventArgs.Option;
            SetCurrentValue(SelectedOptionProperty, option);
            if (option.IsEffectiveLeaf())
            {
                SetCurrentValue(IsDropDownOpenProperty, false);
            }
        }
    }
    
    private void HandleSearchInputTextChanged(TextChangedEventArgs e)
    {
        if (Filter != null)
        {
            if (e.Source is AbstractTextInput textInput)
            {
                var query = textInput.Text?.Trim();
                SetCurrentValue(FilterValueProperty, string.IsNullOrEmpty(query) ? null : query);
            }
            ConfigurePlaceholderVisible();
        }

        e.Handled = true;
    }

    private void ConfigureMaxSelectReached()
    {
        IsMaxSelectReached = IsMultiple && (SelectedOptions?.Count ?? 0) >= MaxCount;
    }

    private void HandleTagCloseRequest(RoutedEventArgs e)
    {
        if (!IsMultiple)
        {
            return;
        }
        if (e.Source is SelectTag { Item: ICascaderOption option })
        {
            _cascaderView?.UnCheckedSubTree(option);
        }
        e.Handled = true;
    }

    private void ProjectSelection()
    {
        if (_cascaderView is not { } view)
        {
            return;
        }
        view.SelectedOption = IsMultiple ? null : SelectedOption;
        var selected = IsMultiple ? SelectedOptions : null;
        if (selected == null)
        {
            view.SelectedOptions = null;
        }
        else if (view.SelectedOptions == null ||
                 !selected.SequenceEqual(view.SelectedOptions, ReferenceEqualityComparer.Instance))
        {
            // Keep a snapshot so edits to a bound collection still have a previous check state.
            view.SelectedOptions = selected.ToList();
        }
    }

    private void BuildEffectiveSelectedOptions()
    {
        if (IsMultiple && SelectedOptions != null)
        {
            if (IsCheckStrictly || SelectedOptions.Count == 0 || ShowCheckedStrategy == TreeSelectCheckedStrategy.All)
            {
                EffectiveSelectedOptions = SelectedOptions.ToList();
            }
            else
            {
                var effectiveSelectedOptions = new List<ICascaderOption>(SelectedOptions.Count);
                var showCheckedStrategy = ShowCheckedStrategy;
                if ((showCheckedStrategy & TreeSelectCheckedStrategy.ShowParent) == TreeSelectCheckedStrategy.ShowParent)
                {
                    var selectedSet          = new HashSet<ICascaderOption>(SelectedOptions, ReferenceEqualityComparer.Instance);
                    var fullySelectedParents = new HashSet<ICascaderOption>(SelectedOptions.Count, ReferenceEqualityComparer.Instance);
                    foreach (var node in SelectedOptions)
                    {
                        if (AreAllChildrenSelected(node.Children, selectedSet))
                        {
                            fullySelectedParents.Add(node);
                        }
                    }
                    foreach (var option in SelectedOptions)
                    {
                        if (!HasSelectedAncestor(option, fullySelectedParents))
                        {
                            effectiveSelectedOptions.Add(option);
                        }
                    }
                }
                if ((showCheckedStrategy & TreeSelectCheckedStrategy.ShowChild) == TreeSelectCheckedStrategy.ShowChild)
                {
                    foreach (var option in SelectedOptions)
                    {
                        if (!option.HasChildren())
                        {
                            effectiveSelectedOptions.Add(option);
                        }
                    }
                }
                EffectiveSelectedOptions = effectiveSelectedOptions;
            }
        }
        else
        {
            EffectiveSelectedOptions = null;
        }
    }

    private static TreeNodePath? BuildOptionIdentityPath(ICascaderOption? option)
    {
        if (option == null)
        {
            return null;
        }

        var depth    = CascaderView.CountPathDepth(option);
        var segments = new string[depth];
        var current  = option;
        for (var i = segments.Length - 1; current != null; i--)
        {
            var segment = current.ItemKey?.ToString() ?? current.Value?.ToString();
            if (string.IsNullOrEmpty(segment) || segment.Contains('/'))
            {
                return null;
            }

            segments[i] = segment;
            current     = current.ParentNode as ICascaderOption;
        }

        return new TreeNodePath(segments);
    }

    private static bool AreAllChildrenSelected(
        IEnumerable<ICascaderOption> children,
        ISet<ICascaderOption> selected)
    {
        foreach (var child in children)
        {
            if (child.IsEnabled && child.IsCheckBoxEnabled && !selected.Contains(child))
            {
                return false;
            }
        }
        return true;
    }

    private static bool HasSelectedAncestor(ICascaderOption option, ISet<ICascaderOption> selectedAncestors)
    {
        var current = option.ParentNode as ICascaderOption;
        while (current != null)
        {
            if (selectedAncestors.Contains(current))
            {
                return true;
            }
            current = current.ParentNode as ICascaderOption;
        }
        return false;
    }

    private static string FormatPath(ICascaderOption option)
    {
        var parts = new string[CascaderView.CountPathDepth(option)];
        var current = option;
        for (var i = parts.Length - 1; current != null; i--)
        {
            parts[i] = current.Header?.ToString() ?? string.Empty;
            current = current.ParentNode as ICascaderOption;
        }
        return string.Join('/', parts);
    }

    private void ApplyDefaultSelectOptionPath()
    {
        if (IsMultiple || SelectedOption != null)
        {
            return;
        }
        var option = DefaultSelectOptionPath == null ? null : CascaderView.FindOption(_options, DefaultSelectOptionPath);
        _isDefaultSelectOptionPathApplied = option != null;
        SelectedOptionPath = option == null ? null : FormatPath(option);
    }

    /// <summary>
    /// Calls the base member first, then displays <see cref="DefaultSelectOptionPath" /> in single-selection
    /// mode when <see cref="SelectedOption" /> is null.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ApplyDefaultSelectOptionPath();
    }
    
    #region 实现 FormItem 接口
    
    /// <summary>
    /// Assigns a value received from a FormItem: an <see cref="ICascaderOption" /> becomes
    /// <see cref="SelectedOption" /> in single-selection mode, and an <c>IList&lt;ICascaderOption&gt;</c> becomes
    /// <see cref="SelectedOptions" /> in multiple-selection mode. Any other value clears the selection of the
    /// current mode.
    /// </summary>
    protected override void NotifySetFormValue(object? value)
    {
        if (!IsMultiple)
        {
            SelectedOption = value as ICascaderOption;
        }
        else
        {
            SelectedOptions = value as IList<ICascaderOption>;
        }
    }
    
    /// <summary>
    /// Returns the value that a FormItem reads: <see cref="SelectedOption" /> in single-selection mode and
    /// <see cref="SelectedOptions" /> in multiple-selection mode.
    /// </summary>
    protected override object? NotifyGetFormValue()
    {
        if (!IsMultiple)
        {
            return SelectedOption;
        }
        return SelectedOptions;
    }
    
    /// <summary>
    /// Clears the value that a FormItem resets: sets <see cref="SelectedOption" /> in single-selection mode and
    /// <see cref="SelectedOptions" /> in multiple-selection mode to <see langword="null" />.
    /// </summary>
    protected override void NotifyClearFormValue()
    {
        if (!IsMultiple)
        {
            SelectedOption = null;
        }
        else
        {
            SelectedOptions = null;
        }
    }
    #endregion
}
