using AtomUI.Animations;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Controls.Utils;
using AtomUI.Utils;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Selection;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaListBox = Avalonia.Controls.ListBox;

/// <summary>
/// A list that presents its items as <see cref="ListBoxItem" /> rows with AtomUI sizing, split lines, an empty
/// indicator and text filtering. The row settings of the list are forwarded to every row container.
/// </summary>
public partial class ListBox : AvaloniaListBox,
                       ICustomizableSizeTypeAware,
                       IMotionAwareControl
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IsSelectable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSelectableProperty =
        AvaloniaProperty.Register<ListBox, bool>(nameof(IsSelectable), true);
    
    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<ListBox>();
    
    /// <summary>
    /// Identifies the <see cref="IsBorderless" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBorderlessProperty =
        AvaloniaProperty.Register<ListBox, bool>(nameof(IsBorderless), false);
        
    /// <summary>
    /// Identifies the <see cref="ItemHoverBg" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ItemHoverBgProperty =
        AvaloniaProperty.Register<ListBox, IBrush?>(nameof(ItemHoverBg));
    
    /// <summary>
    /// Identifies the <see cref="ItemSelectedBg" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ItemSelectedBgProperty =
        AvaloniaProperty.Register<ListBox, IBrush?>(nameof(ItemSelectedBg));

    /// <summary>
    /// The selected item fill the theme gives the list. The theme projects this same brush onto
    /// <see cref="ItemSelectedBg" />, so the selected text and mark are fitted only to a fill the application supplies.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ThemeItemSelectedBgProperty =
        AvaloniaProperty.Register<ListBox, IBrush?>(nameof(ThemeItemSelectedBg));

    internal IBrush? ThemeItemSelectedBg
    {
        get => GetValue(ThemeItemSelectedBgProperty);
        set => SetValue(ThemeItemSelectedBgProperty, value);
    }

    /// <summary>
    /// The hovered item fill the theme gives the list. The theme projects this same brush onto
    /// <see cref="ItemHoverBg" />, so the hovered text is fitted only to a fill the application supplies.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ThemeItemHoverBgProperty =
        AvaloniaProperty.Register<ListBox, IBrush?>(nameof(ThemeItemHoverBg));

    internal IBrush? ThemeItemHoverBg
    {
        get => GetValue(ThemeItemHoverBgProperty);
        set => SetValue(ThemeItemHoverBgProperty, value);
    }
    
    /// <summary>
    /// Identifies the <see cref="IsShowSelectedIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowSelectedIndicatorProperty =
        AvaloniaProperty.Register<ListBox, bool>(nameof(IsShowSelectedIndicator), false);
    
    /// <summary>
    /// Identifies the <see cref="SelectedIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<IconTemplate?> SelectedIndicatorProperty =
        AvaloniaProperty.Register<ListBox, IconTemplate?>(nameof(SelectedIndicator));
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ListBox>();
    
    /// <summary>
    /// Identifies the <see cref="EmptyIndicatorPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> EmptyIndicatorPaddingProperty =
        AvaloniaProperty.Register<ListBox, Thickness>(nameof(EmptyIndicatorPadding));
    
    /// <summary>
    /// Identifies the <see cref="EmptyIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> EmptyIndicatorProperty =
        AvaloniaProperty.Register<ListBox, object?>(nameof(EmptyIndicator));
    
    /// <summary>
    /// Identifies the <see cref="EmptyIndicatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> EmptyIndicatorTemplateProperty =
        AvaloniaProperty.Register<ListBox, IDataTemplate?>(nameof(EmptyIndicatorTemplate));
    
    /// <summary>
    /// Identifies the <see cref="IsShowEmptyIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowEmptyIndicatorProperty =
        AvaloniaProperty.Register<ListBox, bool>(nameof(IsShowEmptyIndicator), true);
    
    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<ListBox, IValueFilter?>(nameof(Filter), ValueFilterFactory.BuildFilter(ValueFilterMode.Contains));

    /// <summary>
    /// Identifies the <see cref="FilterValue" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> FilterValueProperty =
        AvaloniaProperty.Register<ListBox, object?>(nameof(FilterValue));

    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<ListBox, DefaultFilterValueSelector?>(nameof(FilterValueSelector));

    /// <summary>
    /// Identifies the <see cref="FilterHighlightMode" /> property.
    /// </summary>
    public static readonly StyledProperty<TextHighlightMode> FilterHighlightModeProperty =
        AvaloniaProperty.Register<ListBox, TextHighlightMode>(nameof(FilterHighlightMode), TextHighlightMode.Match);

    /// <summary>
    /// Identifies the <see cref="IsFilterHighlightBoldEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsFilterHighlightBoldEnabledProperty =
        AvaloniaProperty.Register<ListBox, bool>(nameof(IsFilterHighlightBoldEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsUnmatchedItemHidden" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsUnmatchedItemHiddenProperty =
        AvaloniaProperty.Register<ListBox, bool>(nameof(IsUnmatchedItemHidden), true);
    
    /// <summary>
    /// Identifies the <see cref="FilterResultCount" /> property.
    /// </summary>
    public static readonly DirectProperty<ListBox, int> FilterResultCountProperty =
        AvaloniaProperty.RegisterDirect<ListBox, int>(nameof(FilterResultCount),
            o => o.FilterResultCount);
    
    /// <summary>
    /// Identifies the <see cref="IsFiltering" /> property.
    /// </summary>
    public static readonly DirectProperty<ListBox, bool> IsFilteringProperty =
        AvaloniaProperty.RegisterDirect<ListBox, bool>(nameof(IsFiltering),
            o => o.IsFiltering);
    
    /// <summary>
    /// Identifies the <see cref="FilterHighlightForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> FilterHighlightForegroundProperty =
        AvaloniaProperty.Register<ListBox, IBrush?>(nameof(FilterHighlightForeground));
    
    /// <summary>
    /// Gets or sets whether the user can select rows with the pointer or the keyboard. The default is
    /// <see langword="true" />. Setting the value to <see langword="false" /> clears the current selection.
    /// </summary>
    public bool IsSelectable
    {
        get => GetValue(IsSelectableProperty);
        set => SetValue(IsSelectableProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the size step of the list. It is forwarded to every row, whose theme takes the minimum height
    /// and padding of the row from it, and selects the corner radius of the list and the padding of the empty
    /// indicator. Clearing the value restores the default of
    /// <see cref="CustomizableSizeTypeControlProperty.SizeTypeProperty" />.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the background of an enabled row while the pointer is over it. A selected row keeps its
    /// <see cref="ItemSelectedBg" /> instead. The value is forwarded to every row; the theme sets it from the
    /// ListBox token <c>ItemHoverBgColor</c>, and <see langword="null" /> paints no hover background.
    /// </summary>
    public IBrush? ItemHoverBg
    {
        get => GetValue(ItemHoverBgProperty);
        set => SetValue(ItemHoverBgProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the background of a selected row that is enabled, whether or not the pointer is over it.
    /// The value is forwarded to every row; the theme sets it from the ListBox token
    /// <c>ItemSelectedBgColor</c>, and <see langword="null" /> paints none.
    /// </summary>
    public IBrush? ItemSelectedBg
    {
        get => GetValue(ItemSelectedBgProperty);
        set => SetValue(ItemSelectedBgProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the list has no frame border. When <see langword="true" />, the frame is drawn
    /// without a border whatever its border thickness, and every row including the last one shows its split
    /// line. The default is <see langword="false" />, which leaves the last row without a split line.
    /// </summary>
    public bool IsBorderless
    {
        get => GetValue(IsBorderlessProperty);
        set => SetValue(IsBorderlessProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether changes of the background and foreground of a row animate. The value is forwarded
    /// to every row; the theme sets it from the EnableMotion token. The list switches it off on a row while
    /// the row is prepared or recycled, so that restoring the state of the row does not animate.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether a selected row shows the <see cref="SelectedIndicator" /> on its right. The
    /// value is forwarded to every row and has an effect only on rows that are selected. The default is
    /// <see langword="false" />.
    /// </summary>
    public bool IsShowSelectedIndicator
    {
        get => GetValue(IsShowSelectedIndicatorProperty);
        set => SetValue(IsShowSelectedIndicatorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the icon that a selected row shows on its right when
    /// <see cref="IsShowSelectedIndicator" /> is <see langword="true" />. The value is forwarded to every
    /// row; the theme supplies a check mark, and <see langword="null" /> shows no icon.
    /// </summary>
    public IconTemplate? SelectedIndicator
    {
        get => GetValue(SelectedIndicatorProperty);
        set => SetValue(SelectedIndicatorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the space around the empty indicator: the padding of a custom indicator and the margin
    /// of the default one. The theme derives it from <see cref="SizeType" />.
    /// </summary>
    public Thickness EmptyIndicatorPadding
    {
        get => GetValue(EmptyIndicatorPaddingProperty);
        set => SetValue(EmptyIndicatorPaddingProperty, value);
    }
        
    /// <summary>
    /// Gets or sets the content shown in place of the list when no row is visible, i.e. the list is empty
    /// or the filter matches nothing. While it or <see cref="EmptyIndicatorTemplate" /> is set, the default
    /// empty indicator is hidden.
    /// </summary>
    [DependsOn(nameof(EmptyIndicatorTemplate))]
    public object? EmptyIndicator
    {
        get => GetValue(EmptyIndicatorProperty);
        set => SetValue(EmptyIndicatorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the template that presents <see cref="EmptyIndicator" />. Setting it hides the default
    /// empty indicator, also when <see cref="EmptyIndicator" /> is <see langword="null" />.
    /// </summary>
    public IDataTemplate? EmptyIndicatorTemplate
    {
        get => GetValue(EmptyIndicatorTemplateProperty);
        set => SetValue(EmptyIndicatorTemplateProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether an indicator replaces an empty list or a list whose filter hides every row. When <see langword="false" />, no indicator is shown. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsShowEmptyIndicator
    {
        get => GetValue(IsShowEmptyIndicatorProperty);
        set => SetValue(IsShowEmptyIndicatorProperty, value);
    }

    /// <summary>
    /// Gets or sets the rule that decides whether an item matches <see cref="FilterValue" />. It receives
    /// the value picked by <see cref="FilterValueSelector" /> and the filter value, and returns whether
    /// the item matches. The default is a <see cref="ValueFilterMode.Contains" /> filter. Setting
    /// the property to null ends filtering.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    /// <summary>
    /// Gets or sets the value that items are matched against by <see cref="Filter" />. Filtering is active
    /// only while both properties are set; <see langword="null" /> shows every row.
    /// </summary>
    public object? FilterValue
    {
        get => GetValue(FilterValueProperty);
        set => SetValue(FilterValueProperty, value);
    }

    /// <summary>
    /// Gets or sets a function that picks, from an item, the value passed to <see cref="Filter" />. When
    /// it is <see langword="null" />, the text of an <see cref="IListItemData" /> is used, or a
    /// <see langword="string" /> item itself, or otherwise the item.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }

    /// <summary>
    /// How matched text is styled in the filtered result. Defaults to individual matches.
    /// </summary>
    public TextHighlightMode FilterHighlightMode
    {
        get => GetValue(FilterHighlightModeProperty);
        set => SetValue(FilterHighlightModeProperty, value);
    }

    /// <summary>
    /// Whether to emphasize filtered matches in bold. Defaults to true.
    /// </summary>
    public bool IsFilterHighlightBoldEnabled
    {
        get => GetValue(IsFilterHighlightBoldEnabledProperty);
        set => SetValue(IsFilterHighlightBoldEnabledProperty, value);
    }

    /// <summary>
    /// Whether a filter hides unmatched rows. Defaults to true. Turning this off preserves business visibility.
    /// </summary>
    public bool IsUnmatchedItemHidden
    {
        get => GetValue(IsUnmatchedItemHiddenProperty);
        set => SetValue(IsUnmatchedItemHiddenProperty, value);
    }

    private int _filterResultCount;
    
    /// <summary>
    /// Gets the number of items that match the current filter, or <c>0</c> when filtering is not active.
    /// </summary>
    public int FilterResultCount => _filterResultCount;
    
    private bool _isFiltering;
    
    /// <summary>
    /// Gets whether the items are currently filtered, which is the case while both <see cref="Filter" />
    /// and <see cref="FilterValue" /> are set and the filter has been applied. While <see langword="true" />, each row shows the emphasized
    /// text of its item instead of its content.
    /// </summary>
    public bool IsFiltering => _isFiltering;

    /// <summary>
    /// Gets or sets the foreground of the matched text of an item while filtering is active. The value is
    /// forwarded to every row; the theme sets it from the ListBox token <c>FilterHighlightColor</c>.
    /// </summary>
    public IBrush? FilterHighlightForeground
    {
        get => GetValue(FilterHighlightForegroundProperty);
        set => SetValue(FilterHighlightForegroundProperty, value);
    }
    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when a row container of this list is clicked, after <see cref="NotifyListBoxItemClicked" />
    /// was called for it. The argument carries the clicked row container. The event cannot be canceled.
    /// </summary>
    public event EventHandler<ListBoxItemClickedEventArgs>? ItemClicked;
    /// <summary>
    /// Raised after the number of items of the list changed. The argument carries the new number of items.
    /// </summary>
    public event EventHandler<ItemCountChangedEventArgs>? ItemCountChanged;

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<ListBox, Thickness> EffectiveBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<ListBox, Thickness>(nameof(EffectiveBorderThickness),
            o => o.EffectiveBorderThickness,
            (o, v) => o.EffectiveBorderThickness = v);
    
    internal static readonly DirectProperty<ListBox, bool> IsEffectiveEmptyVisibleProperty =
        AvaloniaProperty.RegisterDirect<ListBox, bool>(
            nameof(IsEffectiveEmptyVisible),
            o => o.IsEffectiveEmptyVisible,
            (o, v) => o.IsEffectiveEmptyVisible = v);

    internal static readonly DirectProperty<ListBox, bool> IsDefaultEmptyIndicatorVisibleProperty =
        AvaloniaProperty.RegisterDirect<ListBox, bool>(
            nameof(IsDefaultEmptyIndicatorVisible),
            o => o.IsDefaultEmptyIndicatorVisible,
            (o, v) => o.IsDefaultEmptyIndicatorVisible = v);

    // The check mark color of a selected item, from the theme (ListBox: its Own Token; candidate lists: the host's
    // primary color).
    internal static readonly StyledProperty<IBrush?> ItemSelectedIndicatorColorProperty =
        AvaloniaProperty.Register<ListBox, IBrush?>(nameof(ItemSelectedIndicatorColor));
    
    private Thickness _effectiveBorderThickness;

    internal Thickness EffectiveBorderThickness
    {
        get => _effectiveBorderThickness;
        set => SetAndRaise(EffectiveBorderThicknessProperty, ref _effectiveBorderThickness, value);
    }
    
    private bool _isEffectiveEmptyVisible = false;
    internal bool IsEffectiveEmptyVisible
    {
        get => _isEffectiveEmptyVisible;
        set => SetAndRaise(IsEffectiveEmptyVisibleProperty, ref _isEffectiveEmptyVisible, value);
    }

    private bool _isDefaultEmptyIndicatorVisible;
    internal bool IsDefaultEmptyIndicatorVisible
    {
        get => _isDefaultEmptyIndicatorVisible;
        set => SetAndRaise(IsDefaultEmptyIndicatorVisibleProperty, ref _isDefaultEmptyIndicatorVisible, value);
    }

    internal IBrush? ItemSelectedIndicatorColor
    {
        get => GetValue(ItemSelectedIndicatorColorProperty);
        set => SetValue(ItemSelectedIndicatorColorProperty, value);
    }

    #endregion
    
    static ListBox()
    {
        ListBoxItem.ClickedEvent.AddClassHandler<ListBox>((list, args) => list.HandleListBoxItemClicked(args));
        IsSelectableProperty.Changed.AddClassHandler<ListBox>((list, args) => list.HandleIsSelectableChanged(args));
        ItemCountProperty.Changed.AddClassHandler<ListBox>((list, args) => list.HandleItemCountChanged());
    }
    
    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is not null)
        {
            ObserveRetiringPart(Presenter);
            if (!ReferenceEquals(Presenter, Scroll))
            {
                ObserveRetiringPart(Scroll as Control);
            }
        }
        base.OnTemplateChanged(change);
    }

    private void ObserveRetiringPart(Control? part)
    {
        if (part is not null && ReferenceEquals(part.TemplatedParent, this))
        {
            part.PropertyChanged -= RetiringPartChanged;
            part.PropertyChanged += RetiringPartChanged;
        }
    }

    private void RetiringPartChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == TemplatedParentProperty && ReferenceEquals(change.OldValue, this) && sender is Control part)
        {
            part.PropertyChanged -= RetiringPartChanged;
            // A replacement template may omit either part. Avalonia registers new parts but exposes
            // no public way to retire the reference after its template parent is removed.
            if (ReferenceEquals(Presenter, part))
            {
                SetRegisteredPresenter(this, null);
            }
            if (ReferenceEquals(Scroll, part))
            {
                SetRegisteredScroll(this, null);
            }
        }
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Presenter")]
    private static extern void SetRegisteredPresenter(ItemsControl list, ItemsPresenter? presenter);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Scroll")]
    private static extern void SetRegisteredScroll(AvaloniaListBox list, IScrollable? scroll);

    public ListBox()
    {
        Items.CollectionChanged += HandleItemCollectionChanged;
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateFilter();
    }

    private void HandleItemCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateFilter(e);
        RefreshContainerSplitLines();
    }

    /// <summary>
    /// Calls the base method and keeps the list in step with the change. Changes of the item source, the
    /// filter state and result, and the empty indicator settings update the empty indicator flags;
    /// changes of <c>BorderThickness</c> and <see cref="IsBorderless" /> update the effective border
    /// thickness and the split lines. Changes of <see cref="Filter" />, <see cref="FilterValue" /> or
    /// <see cref="FilterValueSelector" /> recompute matches. A change of <see cref="IsUnmatchedItemHidden" />
    /// updates their presentation. An override calls the base method to keep these updates.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty ||
            change.Property == IsShowEmptyIndicatorProperty ||
            change.Property == EmptyIndicatorProperty ||
            change.Property == EmptyIndicatorTemplateProperty)
        {
            ConfigureEmptyIndicator();
        }
        else if (change.Property == BorderThicknessProperty ||
                 change.Property == IsBorderlessProperty)
        {
            ConfigureEffectiveBorderThickness();
            RefreshContainerSplitLines();
        }
        else if (change.Property == FilterValueProperty ||
                 change.Property == FilterProperty ||
                 change.Property == FilterValueSelectorProperty)
        {
            UpdateFilter();
        }
        else if (change.Property == IsUnmatchedItemHiddenProperty)
        {
            RefreshFilterPresentation();
        }
    }

    private void HandleIsSelectableChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.NewValue is false)
        {
            Selection.Clear();
        }
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return item as ListBoxItem ?? new ListBoxItem();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        // Request prepare/clear for supplied rows too. A null recycle key keeps their identity and
        // makes the virtualizer detach them instead of assigning their application-owned IsVisible.
        NeedsContainer<ListBoxItem>(item, out recycleKey);
        return true;
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is ListBoxItem row)
        {
            if (GetType() == typeof(ListBox))
            {
                row.Classes.Set(ListBoxSemanticParts.ItemClass, true);
            }
            row.IsSplitLineVisible = ShouldShowSplitLine(index == ItemCount - 1);
            row.IsSuppliedContainer = ReferenceEquals(row, item);
            if (row.IsSuppliedContainer && row.SelectionAtRetirement == row.IsSelected)
            {
                // A model change while this row was offscreen takes precedence over the retired projection.
                // A row explicitly changed in the meantime still supplies its own selection to Avalonia.
                row.SetCurrentValue(IsSelectedProperty, Selection.IsSelected(index));
            }
            row.SelectionAtRetirement = null;
            if (!row.IsSuppliedContainer && item is IListItemData data)
            {
                row.SetCurrentValue(IsEnabledProperty, data.IsEnabled);
            }
            PrepareListBoxItem(row, item, index);
            ApplyCurrentFilterState(row, index);
        }
    }

    /// <summary>
    /// Called from <see cref="PrepareContainerForItemOverride" /> after the row settings of the list are
    /// applied to the row and before the current filter result is applied. The base method does nothing.
    /// </summary>
    protected virtual void PrepareListBoxItem(ListBoxItem listBoxItem, object? item, int index)
    {
    }
    
    /// <summary>
    /// Updates <see cref="IsEffectiveEmptyVisible" /> and <see cref="IsDefaultEmptyIndicatorVisible" />
    /// from the current number of items, the filter result and the empty indicator settings. The list
    /// calls it whenever one of them changes; a derived list calls it when its own inputs change. An
    /// override calls the base method first and then adjusts the two flags.
    /// </summary>
    protected virtual void ConfigureEmptyIndicator()
    {
        IsEffectiveEmptyVisible        = IsShowEmptyIndicator && (ItemCount == 0 || (IsFiltering && IsUnmatchedItemHidden && FilterResultCount == 0));
        IsDefaultEmptyIndicatorVisible = IsEffectiveEmptyVisible && EmptyIndicator is null && EmptyIndicatorTemplate is null;
    }
    
    private void ConfigureEffectiveBorderThickness()
    {
        if (IsBorderless)
        {
            EffectiveBorderThickness = new Thickness(0);
        }
        else
        {
            EffectiveBorderThickness = BorderThickness;
        }
    }

    private bool ShouldShowSplitLine(bool isLastItem)
    {
        return IsBorderless || !isLastItem;
    }

    private void RefreshContainerSplitLines()
    {
        foreach (var child in GetRealizedContainers())
        {
            if (child is ListBoxItem row)
            {
                row.IsSplitLineVisible = ShouldShowSplitLine(IndexFromContainer(row) == ItemCount - 1);
            }
        }
    }

    /// <summary>
    /// Updates the selection from an input event on a row and returns whether the event is to be treated
    /// as handled. The selection is left as it is and <see langword="false" /> is returned when the list
    /// is not selectable or the event is a key event, because Space and Enter are committed through
    /// <see cref="OnKeyDown" /> with the policy of the list. For any other event the base method is
    /// called and its result is returned.
    /// </summary>
    public override bool UpdateSelectionFromEvent(Control container, RoutedEventArgs eventArgs)
    {
        // Avalonia's ListBoxItem commits Space / Enter itself (always replacing a multiple selection); keyboard
        // commits go through OnKeyDown instead, which applies the list's commit policy.
        if (!IsSelectable || eventArgs is KeyEventArgs)
        {
            return false;
        }
        if (!eventArgs.Handled && SelectionMode.HasAllFlags(SelectionMode.Multiple) &&
            eventArgs is PointerEventArgs pointer && !pointer.GetCurrentPoint(container).Properties.IsRightButtonPressed &&
            ItemSelectionEventTriggers.HasRangeSelectionModifier(container, pointer) && ShouldTriggerSelection(container, pointer) &&
            IndexFromContainer(container) is >= 0 and var index && IsUserSelectableIndex(index))
        {
            SelectUserRange(index, ItemSelectionEventTriggers.HasToggleSelectionModifier(container, pointer));
            container.PerformFeedback(FeedbackAction.Click);
            eventArgs.Handled = true;
            return true;
        }
        return base.UpdateSelectionFromEvent(container, eventArgs);
    }

    /// <summary>
    /// Called by a row container for a pointer event that may select it. The base method forwards to
    /// <see cref="UpdateSelectionFromEvent" />. A derived list overrides it to decide pointer selection
    /// itself; calling the base method keeps the behavior of <see cref="UpdateSelectionFromEvent" />.
    /// </summary>
    protected internal virtual bool UpdateSelectionFromPointerEvent(Control source, PointerEventArgs e)
    {
        return UpdateSelectionFromEvent(source, e);
    }

    private void HandleListBoxItemClicked(RoutedEventArgs args)
    {
        if (args.Source is ListBoxItem item)
        {
            NotifyListBoxItemClicked(item);
            ItemClicked?.Invoke(this, new ListBoxItemClickedEventArgs(item));
        }
    }
    
    /// <summary>
    /// Called for the row container that was clicked, before <see cref="ItemClicked" /> is raised. The
    /// base method does nothing.
    /// </summary>
    protected virtual void NotifyListBoxItemClicked(ListBoxItem item)
    {
    }
    
    // Keyboard model: the item containers are the focus targets and the list is one Tab stop (Avalonia's own
    // model). Directional keys move focus to the next navigable item (enabled, visible, focusable); whether the
    // selection follows depends on the selection mode, the same commit policy as TreeView. Candidate lists in
    // popups (CandidateList, Select, Cascader) keep focus in their host input and use their own forwarded keys.
    /// <summary>
    /// Handles the keyboard interaction of the list: directional keys move the focus to the next
    /// navigable row and select according to the selection mode, the select-all hotkey selects all rows
    /// only when the list is selectable, and Space or Enter on a row commits its selection. An override
    /// calls the base method for every key it does not handle.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key.ToNavigationDirection() is { } direction && direction.IsDirectional())
        {
            // Avalonia's ListBox.OnKeyDown moves the selection for directional keys without checking Handled, and
            // ItemsControl.OnKeyDown moves focus again; both are replaced here, so the base must not run for them.
            e.Handled = HandleNavigationKey(e, direction);
            return;
        }

        var hotkeys = this.GetPlatformSettings()?.HotkeyConfiguration;
        if (hotkeys is not null && SelectionMode.HasAllFlags(SelectionMode.Multiple) && MatchesAnyGesture(hotkeys.SelectAll, e))
        {
            // Avalonia would select all even when the list is not selectable.
            if (IsSelectable)
            {
                using var batch = Selection.BatchUpdate();
                SelectEligibleItems(0, ItemCount - 1);
                e.Handled = true;
            }
            return;
        }

        if (HandleCommitKey(e, hotkeys))
        {
            e.Handled = true;
            return;
        }

        base.OnKeyDown(e);
    }

    private bool HandleNavigationKey(KeyEventArgs e, NavigationDirection direction)
    {
        if (e.KeyModifiers.HasAllFlags(KeyModifiers.Alt) || ItemsPanelRoot is not INavigableContainer panel)
        {
            return false;
        }

        var focused = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
        var from    = GetContainerFromEventSource(focused) ?? ContainerFromIndex(Selection.AnchorIndex);
        // ContainerFromIndex also returns items that are their own container while they are not realized.
        if (from is not null && IndexFromContainer(from) < 0)
        {
            from = null;
        }

        if (from is null)
        {
            direction = direction switch
            {
                NavigationDirection.Down or NavigationDirection.Right => NavigationDirection.First,
                NavigationDirection.Up or NavigationDirection.Left => NavigationDirection.Last,
                _ => direction
            };
        }

        // The virtualizing panel realizes (scrolls into view) the target; non-navigable items are skipped.
        // PageUp / PageDown find no target: Avalonia's VirtualizingStackPanel has no page navigation, they bubble
        // to the ScrollViewer, which scrolls the viewport and leaves the focus where it is.
        if (GetNextControl(panel, direction, from, WrapSelection) is not Control next ||
            IndexFromContainer(next) is not (>= 0 and var index))
        {
            return false;
        }

        var hotkeys = this.GetPlatformSettings()?.HotkeyConfiguration;
        var command = hotkeys is not null && e.KeyModifiers.HasAllFlags(hotkeys.CommandModifiers);
        if (IsSelectable && !command)
        {
            if (!SelectionMode.HasAllFlags(SelectionMode.Multiple))
            {
                // Single selection follows the focused item.
                UpdateSelection(index);
            }
            else if (e.KeyModifiers.HasAllFlags(KeyModifiers.Shift))
            {
                // Multiple selection: plain arrows only browse; Shift selects the range from the anchor.
                SelectUserRange(index, additive: false);
            }
        }

        next.Focus(NavigationMethod.Directional, e.KeyModifiers);
        return true;
    }

    private bool HandleCommitKey(KeyEventArgs e, PlatformHotkeyConfiguration? hotkeys)
    {
        if (!IsSelectable ||
            e.Key is not (Key.Space or Key.Enter) ||
            e.KeyModifiers.HasAllFlags(KeyModifiers.Alt) ||
            // Only on the item itself: focusable content inside an item keeps its own Space / Enter.
            e.Source is not Control source ||
            IndexFromContainer(source) is not (>= 0 and var index))
        {
            return false;
        }

        var multiple = SelectionMode.HasAllFlags(SelectionMode.Multiple);
        var command  = hotkeys is not null && e.KeyModifiers.HasAllFlags(hotkeys.CommandModifiers);
        if (!multiple && !command && Selection.IsSelected(index))
        {
            // Nothing to commit: the key keeps bubbling for application handlers.
            return false;
        }

        // Multiple: toggle the focused item (Shift: select the range from the anchor). Single: select it,
        // Ctrl / Cmd toggles it off.
        if (!IsUserSelectableIndex(index))
        {
            return false;
        }
        if (multiple && e.KeyModifiers.HasAllFlags(KeyModifiers.Shift))
        {
            SelectUserRange(index, additive: command);
        }
        else
        {
            UpdateSelection(index, toggleModifier: multiple || command);
        }
        return true;
    }

    /// <summary>
    /// Reports whether user selection may include the source slot, including an unrealized slot.
    /// Derived lists can impose additional data or selection-limit restrictions.
    /// </summary>
    private protected virtual bool IsUserSelectableIndex(int index)
    {
        if ((uint)index >= (uint)ItemCount || IsItemHiddenByFilter(index) ||
            Items[index] is IListItemData { IsEnabled: false })
        {
            return false;
        }
        var row = Items[index] as Control ?? ContainerFromIndex(index);
        return row is null || (row.IsEffectivelyEnabled && row.IsVisible);
    }

    private void SelectUserRange(int index, bool additive)
    {
        var anchor = Selection.AnchorIndex >= 0 ? Selection.AnchorIndex : index;
        var start = Math.Min(anchor, index);
        var end = Math.Max(anchor, index);
        using var batch = Selection.BatchUpdate();
        if (!additive)
        {
            foreach (var selected in Selection.SelectedIndexes.ToArray())
            {
                if ((selected < start || selected > end) && IsUserSelectableIndex(selected))
                {
                    Selection.Deselect(selected);
                }
            }
        }
        SelectEligibleItems(start, end);
        Selection.AnchorIndex = anchor;
    }

    private void SelectEligibleItems(int start, int end)
    {
        for (var i = start; i <= end; i++)
        {
            if (IsUserSelectableIndex(i))
            {
                Selection.Select(i);
            }
        }
    }

    private static bool MatchesAnyGesture(IEnumerable<KeyGesture> gestures, KeyEventArgs e)
    {
        foreach (var gesture in gestures)
        {
            if (gesture.Matches(e))
            {
                return true;
            }
        }
        return false;
    }

    private void HandleItemCountChanged()
    {
        ItemCountChanged?.Invoke(this, new ItemCountChangedEventArgs(ItemCount));
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control element)
    {
        if (element is ListBoxItem row)
        {
            row.ResetRowState();
            if (row.IsSuppliedContainer)
            {
                row.SelectionAtRetirement = row.IsSelected;
                return;
            }
            row.ClearValue(IsEnabledProperty);
        }
        base.ClearContainerForItemOverride(element);
    }
}
