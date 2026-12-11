using Avalonia.Controls.Primitives;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using AtomUI.Theme;

namespace AtomUI.Desktop.Controls;

using AvaloniaListBoxItem = Avalonia.Controls.ListBoxItem;

/// <summary>
/// Container of one entry row in a <see cref="ListBox" />, generated from the item source or supplied by the
/// application.
/// </summary>
// Token-owner transparent item container: the item theme reads the hosting list's Tokens (ListBox, or the host of a derived
// list such as the Cascader filter list), so Controls[ListBox] also reaches the items and their transitions.
[TokenOwnerTransparent]
public class ListBoxItem : AvaloniaListBoxItem, ITransitionInitializationOwner
{
    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="Clicked" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClickedEvent =
        RoutedEvent.Register<ListBoxItem, RoutedEventArgs>(
            nameof(Clicked),
            RoutingStrategies.Bubble);
    
    /// <summary>
    /// Raised on a left mouse press or on release of a touch or pen-tip tap inside the row. Dragging
    /// past the platform tap tolerance or losing capture cancels the tap. The event bubbles.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Clicked
    {
        add => AddHandler(ClickedEvent, value);
        remove => RemoveHandler(ClickedEvent, value);
    }

    #endregion
    
    #region 内部属性定义

    internal static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<ListBoxItem>();
    
    internal static readonly StyledProperty<IBrush?> ItemHoverBgProperty =
        ListBox.ItemHoverBgProperty.AddOwner<ListBoxItem>();

    internal static readonly StyledProperty<IBrush?> ThemeItemHoverBgProperty =
        ListBox.ThemeItemHoverBgProperty.AddOwner<ListBoxItem>();
    
    internal static readonly StyledProperty<IBrush?> ItemSelectedBgProperty =
        ListBox.ItemSelectedBgProperty.AddOwner<ListBoxItem>();

    internal static readonly StyledProperty<IBrush?> ThemeItemSelectedBgProperty =
        ListBox.ThemeItemSelectedBgProperty.AddOwner<ListBoxItem>();

    internal static readonly StyledProperty<IBrush?> ItemSelectedIndicatorColorProperty =
        ListBox.ItemSelectedIndicatorColorProperty.AddOwner<ListBoxItem>();

    internal IBrush? ThemeItemHoverBg
    {
        get => GetValue(ThemeItemHoverBgProperty);
        set => SetValue(ThemeItemHoverBgProperty, value);
    }

    internal IBrush? ThemeItemSelectedBg
    {
        get => GetValue(ThemeItemSelectedBgProperty);
        set => SetValue(ThemeItemSelectedBgProperty, value);
    }

    internal IBrush? ItemSelectedIndicatorColor
    {
        get => GetValue(ItemSelectedIndicatorColorProperty);
        set => SetValue(ItemSelectedIndicatorColorProperty, value);
    }
    
    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ListBoxItem>();
    
    internal static readonly StyledProperty<bool> IsShowSelectedIndicatorProperty =
        ListBox.IsShowSelectedIndicatorProperty.AddOwner<ListBoxItem>();
    
    internal static readonly DirectProperty<ListBoxItem, bool> IsSelectedIndicatorVisibleProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, bool>(nameof(IsSelectedIndicatorVisible),
            o => o.IsSelectedIndicatorVisible,
            (o, v) => o.IsSelectedIndicatorVisible = v);
    
    internal static readonly StyledProperty<IconTemplate?> SelectedIndicatorProperty =
        ListBox.SelectedIndicatorProperty.AddOwner<ListBoxItem>();
    
    internal static readonly DirectProperty<ListBoxItem, bool> IsFilteringProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, bool>(nameof(IsFiltering),
            o => o.IsFiltering,
            (o, v) => o.IsFiltering = v);
    
    internal static readonly DirectProperty<ListBoxItem, object?> FilterValueProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, object?>(nameof(FilterValue),
            o => o.FilterValue,
            (o, v) => o.FilterValue = v);
    
    internal static readonly StyledProperty<TextBlockHighlightStrategy> FilterHighlightStrategyProperty =
        ListBox.FilterHighlightStrategyProperty.AddOwner<ListBoxItem>();
    
    internal static readonly DirectProperty<ListBoxItem, string?> FilterHighlightWordsProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, string?>(
            nameof(FilterHighlightWords), t => t.FilterHighlightWords, 
            (t, v) => t.FilterHighlightWords = v);
    
    internal static readonly DirectProperty<ListBoxItem, string?> ContentTextProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, string?>(
            nameof(ContentText), t => t.ContentText, 
            (t, v) => t.ContentText = v);
    
    internal static readonly StyledProperty<IBrush?> FilterHighlightForegroundProperty =
        ListBox.FilterHighlightForegroundProperty.AddOwner<ListBoxItem>();
    
    internal static readonly DirectProperty<ListBoxItem, Thickness> EffectiveBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, Thickness>(nameof(EffectiveBorderThickness),
            o => o.EffectiveBorderThickness,
            (o, v) => o.EffectiveBorderThickness = v);

    internal static readonly DirectProperty<ListBoxItem, bool> IsSplitLineVisibleProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, bool>(nameof(IsSplitLineVisible),
            o => o.IsSplitLineVisible,
            (o, v) => o.IsSplitLineVisible = v);

    // The default split line under the item is SplitLineWidth thick (the theme reads the host's LineWidth); a BorderThickness
    // set by the application or a semantic style replaces it as a whole.
    internal static readonly StyledProperty<double> SplitLineWidthProperty =
        AvaloniaProperty.Register<ListBoxItem, double>(nameof(SplitLineWidth));

    internal double SplitLineWidth
    {
        get => GetValue(SplitLineWidthProperty);
        set => SetValue(SplitLineWidthProperty, value);
    }

    internal static readonly DirectProperty<ListBoxItem, bool> IsSplitLineEffectiveVisibleProperty =
        AvaloniaProperty.RegisterDirect<ListBoxItem, bool>(nameof(IsSplitLineEffectiveVisible),
            o => o.IsSplitLineEffectiveVisible,
            (o, v) => o.IsSplitLineEffectiveVisible = v);

    /// <summary>
    /// Size step of the item. The item shares the <c>SizeType</c> styled property of the other size-type aware
    /// controls and does not change the value itself. The theme takes the minimum height and the padding of the item
    /// from the tokens of the step; <see cref="CustomizableSizeType.Custom" /> uses the values of the middle step.
    /// </summary>
    internal CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    internal IBrush? ItemHoverBg
    {
        get => GetValue(ItemHoverBgProperty);
        set => SetValue(ItemHoverBgProperty, value);
    }
    
    internal IBrush? ItemSelectedBg
    {
        get => GetValue(ItemSelectedBgProperty);
        set => SetValue(ItemSelectedBgProperty, value);
    }
    
    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    internal bool IsShowSelectedIndicator
    {
        get => GetValue(IsShowSelectedIndicatorProperty);
        set => SetValue(IsShowSelectedIndicatorProperty, value);
    }
    
    private bool _isSelectedIndicatorVisible;

    internal bool IsSelectedIndicatorVisible
    {
        get => _isSelectedIndicatorVisible;
        set => SetAndRaise(IsSelectedIndicatorVisibleProperty, ref _isSelectedIndicatorVisible, value);
    }
    
    internal IconTemplate? SelectedIndicator
    {
        get => GetValue(SelectedIndicatorProperty);
        set => SetValue(SelectedIndicatorProperty, value);
    }
    
    private bool _isFiltering;

    internal bool IsFiltering
    {
        get => _isFiltering;
        set => SetAndRaise(IsFilteringProperty, ref _isFiltering, value);
    }
    
    private object? _filterValue;

    internal object? FilterValue
    {
        get => _filterValue;
        set => SetAndRaise(FilterValueProperty, ref _filterValue, value);
    }
    
    /// <summary>
    /// How the filter words are rendered in the text of the item while the list filters, as a combination of the
    /// <see cref="TextBlockHighlightStrategy" /> values. <see cref="TextBlockHighlightStrategy.HighlightedMatch" />
    /// colors the matches with <see cref="FilterHighlightForeground" /> and makes them bold when
    /// <see cref="TextBlockHighlightStrategy.BoldedMatch" /> is also set;
    /// <see cref="TextBlockHighlightStrategy.HighlightedWhole" /> colors the whole text instead when
    /// <see cref="TextBlockHighlightStrategy.HighlightedMatch" /> is not set, and
    /// <see cref="TextBlockHighlightStrategy.HideUnMatched" /> does not change the item text. The default is
    /// <see cref="TextBlockHighlightStrategy.All" />. <see cref="ListBox" /> binds this property on its items to its
    /// own <see cref="ListBox.FilterHighlightStrategy" />, so set the value on the list.
    /// </summary>
    public TextBlockHighlightStrategy FilterHighlightStrategy
    {
        get => GetValue(FilterHighlightStrategyProperty);
        set => SetValue(FilterHighlightStrategyProperty, value);
    }
    
    private string? _filterHighlightWords;
    internal string? FilterHighlightWords
    {
        get => _filterHighlightWords;
        set => SetAndRaise(FilterHighlightWordsProperty, ref _filterHighlightWords, value);
    }
    
    private string? _contentText;
    internal string? ContentText
    {
        get => _contentText;
        set => SetAndRaise(ContentTextProperty, ref _contentText, value);
    }
    
    /// <summary>
    /// Foreground of the filter matches that <see cref="FilterHighlightStrategy" /> highlights in the text of the item
    /// while the list filters. The default is <see langword="null" />, which leaves them in the foreground of the item,
    /// so they then stand out only through the bold weight. <see cref="ListBox" /> binds this property on its items to
    /// its own <see cref="ListBox.FilterHighlightForeground" />, whose theme value is
    /// <see cref="ListBoxToken.FilterHighlightColor" />; set the value on the list or through that Token.
    /// </summary>
    public IBrush? FilterHighlightForeground
    {
        get => GetValue(FilterHighlightForegroundProperty);
        set => SetValue(FilterHighlightForegroundProperty, value);
    }

    private Thickness _effectiveBorderThickness;

    internal Thickness EffectiveBorderThickness
    {
        get => _effectiveBorderThickness;
        private set => SetAndRaise(EffectiveBorderThicknessProperty, ref _effectiveBorderThickness, value);
    }

    private bool _isSplitLineVisible;

    internal bool IsSplitLineVisible
    {
        get => _isSplitLineVisible;
        set => SetAndRaise(IsSplitLineVisibleProperty, ref _isSplitLineVisible, value);
    }

    private bool _isSplitLineEffectiveVisible;

    internal bool IsSplitLineEffectiveVisible
    {
        get => _isSplitLineEffectiveVisible;
        private set => SetAndRaise(IsSplitLineEffectiveVisibleProperty, ref _isSplitLineEffectiveVisible, value);
    }
    #endregion
    
    internal bool IsSuppliedContainer { get; set; }
    internal bool? SelectionAtRetirement { get; set; }
    private bool _hiddenByFilter;
    private IPointer? _tapPointer;
    private Rect _tapBounds;

    static ListBoxItem()
    {
        IsVisibleProperty.OverrideMetadata<ListBoxItem>(new StyledPropertyMetadata<bool>(
            coerce: static (row, visible) => visible && !((ListBoxItem)row)._hiddenByFilter));
    }

    internal void SetFilterState(bool active, object? query, bool hidden)
    {
        if (_hiddenByFilter != hidden)
        {
            _hiddenByFilter = hidden;
            CoerceValue(IsVisibleProperty);
        }
        IsFiltering = active;
        FilterValue = query;
    }

    internal virtual void ResetRowState()
    {
        _tapPointer = null;
        _transitionInitialization.Reset();
        SetFilterState(false, null, false);
        IsSplitLineVisible = false;
    }

    private readonly TransitionInitializationSession _transitionInitialization;

    public ListBoxItem()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    /// <summary>
    /// Completes the transition initialization session once the base method has applied the template. An override that
    /// does not call the base method must still complete the initialization.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _transitionInitialization.CompleteInitialization();
    }

    /// <summary>
    /// Resets the transition initialization session, then lets the base method run. An override that does not call
    /// the base method must still reset the session, so that it is completed again for the new template by
    /// <see cref="OnApplyTemplate" /> or <see cref="OnLoaded" />.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Resets the transition initialization session, then calls the base method. An override that does not call
    /// the base method must still reset the session, so that it is completed again by <see cref="OnLoaded" />,
    /// when the item is attached once more.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _tapPointer = null;
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Completes the transition initialization session when the item is loaded. An override that does not call the base
    /// method must still complete the initialization.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _transitionInitialization.CompleteInitialization();
    }

    /// <summary>
    /// Keeps the derived item states in step with their sources: the visibility of the selection indicator follows
    /// <c>IsSelected</c> and <see cref="IsShowSelectedIndicator" />, <see cref="ContentText" /> follows
    /// <c>Content</c> when it is a string or an <see cref="IListItemData" />, <see cref="FilterHighlightWords" />
    /// follows <see cref="FilterValue" />, and <see cref="EffectiveBorderThickness" /> with
    /// <see cref="IsSplitLineEffectiveVisible" /> follow <c>BorderThickness</c>, <see cref="SplitLineWidth" /> and
    /// <see cref="IsSplitLineVisible" />. An override that does not call the base method must still update them.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ParentProperty && change.OldValue is ListBox)
        {
            // Application-supplied rows can leave without a generated-container clear callback.
            ResetRowState();
        }
        if (change.Property == IsSelectedProperty ||
            change.Property == IsShowSelectedIndicatorProperty)
        {
            ConfigureSelectedIndicator();
        }
        else if (change.Property == ContentProperty)
        {
            ContentText = Content is IListItemData data ? data.Content?.ToString() : Content?.ToString();
        }
        else if (change.Property == FilterValueProperty)
        {
            FilterHighlightWords = FilterValue?.ToString();
        }
        else if (change.Property == BorderThicknessProperty ||
                 change.Property == SplitLineWidthProperty ||
                 change.Property == IsSplitLineVisibleProperty)
        {
            ConfigureEffectiveBorderThickness();
        }
    }

    /// <summary>
    /// Applies the initial visibility of the selection indicator and the initial effective border thickness from the
    /// current property values. An override that does not call the base method must still apply them.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        ConfigureSelectedIndicator();
        ConfigureEffectiveBorderThickness();

    }


    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        _tapPointer = null;
        if (e.Handled || ItemsControl.ItemsControlFromItemContainer(this) is not ListBox owner)
        {
            return;
        }

        var point = e.GetCurrentPoint(this);
        if (point.Properties.PointerUpdateKind is not (PointerUpdateKind.LeftButtonPressed or PointerUpdateKind.RightButtonPressed))
        {
            return;
        }
        if (e.Pointer.Type == PointerType.Mouse || point.Properties.IsRightButtonPressed)
        {
            e.Handled = owner.UpdateSelectionFromPointerEvent(this, e);
            if (point.Properties.IsLeftButtonPressed)
            {
                RaiseEvent(new RoutedEventArgs(ClickedEvent, this));
            }
        }
        else
        {
            _tapPointer = e.Pointer;
            var tolerance = this.GetPlatformSettings()?.GetTapSize(e.Pointer.Type) ?? new Size(4, 4);
            _tapBounds = new Rect(e.GetPosition(null), new Size()).Inflate(new Thickness(tolerance.Width, tolerance.Height));
        }
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (e.Pointer == _tapPointer && !_tapBounds.ContainsExclusive(e.GetPosition(null)))
        {
            _tapPointer = null;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (e.Pointer == _tapPointer)
        {
            _tapPointer = null;
        }
        base.OnPointerCaptureLost(e);
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (e.Source == this && !e.Handled && e.InitialPressMouseButton == MouseButton.Right)
        {
            var args = new ContextRequestedEventArgs(e);
            RaiseEvent(args);
            e.Handled = args.Handled;
        }
        if (e.Pointer != _tapPointer)
        {
            return;
        }
        _tapPointer = null;
        if (!e.Handled && e.InitialPressMouseButton == MouseButton.Left && IsEffectivelyEnabled && IsEffectivelyVisible &&
            _tapBounds.ContainsExclusive(e.GetPosition(null)) && new Rect(Bounds.Size).ContainsExclusive(e.GetPosition(this)) &&
            ItemsControl.ItemsControlFromItemContainer(this) is ListBox owner)
        {
            var selected = owner.UpdateSelectionFromPointerEvent(this, e);
            RaiseEvent(new RoutedEventArgs(ClickedEvent, this));
            if (selected)
            {
                e.Handled = true;
            }
        }
    }

    #region 实现 ITransitionInitializationOwner 接口

    TransitionInitializationSession ITransitionInitializationOwner.TransitionInitialization => _transitionInitialization;

    #endregion

    private void ConfigureSelectedIndicator()
    {
        SetCurrentValue(IsSelectedIndicatorVisibleProperty, IsShowSelectedIndicator && IsSelected);
    }

    private void ConfigureEffectiveBorderThickness()
    {
        var thickness     = IsSet(BorderThicknessProperty) ? BorderThickness : new Thickness(0, 0, 0, SplitLineWidth);
        var showSplitLine = IsSplitLineVisible && thickness.Bottom > 0;
        IsSplitLineEffectiveVisible = showSplitLine;
        EffectiveBorderThickness = showSplitLine ? thickness : new Thickness(0);
    }


}