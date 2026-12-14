using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal enum PaginationItemType
{
    Previous,
    PageIndicator,
    Next,
    JumpPrevious,
    JumpNext
}

internal partial class PaginationNavItem : ContentControl, ISelectable
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsSelectedProperty =
        SelectingItemsControl.IsSelectedProperty.AddOwner<PaginationNavItem>();
    
    public static readonly StyledProperty<PaginationItemType> PaginationItemTypeProperty =
        AvaloniaProperty.Register<PaginationNavItem, PaginationItemType>(nameof(PaginationItemType));
    
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<PaginationNavItem>();

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<PaginationNavItem>();
    
    public static readonly DirectProperty<PaginationNavItem, bool> IsPressedProperty =
        AvaloniaProperty.RegisterDirect<PaginationNavItem, bool>(nameof(IsPressed), b => b.IsPressed);
    
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<PaginationNavItem, PathIcon?>(nameof(Icon));

    public static readonly StyledProperty<PathIcon?> JumpIconProperty =
        AvaloniaProperty.Register<PaginationNavItem, PathIcon?>(nameof(JumpIcon));

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }
    
    public PaginationItemType PaginationItemType
    {
        get => GetValue(PaginationItemTypeProperty);
        set => SetValue(PaginationItemTypeProperty, value);
    }
    
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    private bool _isPressed = false;

    public bool IsPressed
    {
        get => _isPressed;
        private set => SetAndRaise(IsPressedProperty, ref _isPressed, value);
    }

    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public PathIcon? JumpIcon
    {
        get => GetValue(JumpIconProperty);
        set => SetValue(JumpIconProperty, value);
    }

    #endregion

    #region 内部属性定义

    // The icon size and the jump / ellipsis icon brushes: read from the host's effective Tokens by this item's theme (the
    // icon presenters are registered parts that would resolve owner reads to themselves) and bound by the presenters.
    internal static readonly StyledProperty<double> ItemIconSizeProperty =
        AvaloniaProperty.Register<PaginationNavItem, double>(nameof(ItemIconSize));

    internal static readonly StyledProperty<IBrush?> JumpIconBrushProperty =
        AvaloniaProperty.Register<PaginationNavItem, IBrush?>(nameof(JumpIconBrush));

    internal static readonly StyledProperty<IBrush?> EllipsisIconBrushProperty =
        AvaloniaProperty.Register<PaginationNavItem, IBrush?>(nameof(EllipsisIconBrush));

    // The pager's item inputs: forwarded by the nav, or template-bound by the simple pager.
    internal static readonly StyledProperty<double> ItemSizeProperty =
        AbstractPagination.ItemSizeProperty.AddOwner<PaginationNavItem>();

    internal static readonly StyledProperty<IBrush?> ItemActiveColorDisabledProperty =
        AbstractPagination.ItemActiveColorDisabledProperty.AddOwner<PaginationNavItem>();

    internal static readonly StyledProperty<Thickness> ItemPaddingInlineProperty =
        AbstractPagination.ItemPaddingInlineProperty.AddOwner<PaginationNavItem>();

    internal static readonly StyledProperty<IBrush?> ItemColorProperty =
        AbstractPagination.ItemColorProperty.AddOwner<PaginationNavItem>();

    internal static readonly StyledProperty<IBrush?> ItemHoverColorProperty =
        AbstractPagination.ItemHoverColorProperty.AddOwner<PaginationNavItem>();

    internal static readonly StyledProperty<IBrush?> ItemHoverBgProperty =
        AbstractPagination.ItemHoverBgProperty.AddOwner<PaginationNavItem>();

    internal static readonly StyledProperty<CornerRadius> ItemBorderRadiusProperty =
        AbstractPagination.ItemBorderRadiusProperty.AddOwner<PaginationNavItem>();

    internal double ItemIconSize
    {
        get => GetValue(ItemIconSizeProperty);
        set => SetValue(ItemIconSizeProperty, value);
    }

    internal IBrush? JumpIconBrush
    {
        get => GetValue(JumpIconBrushProperty);
        set => SetValue(JumpIconBrushProperty, value);
    }

    internal IBrush? EllipsisIconBrush
    {
        get => GetValue(EllipsisIconBrushProperty);
        set => SetValue(EllipsisIconBrushProperty, value);
    }

    internal double ItemSize
    {
        get => GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    internal IBrush? ItemActiveColorDisabled
    {
        get => GetValue(ItemActiveColorDisabledProperty);
        set => SetValue(ItemActiveColorDisabledProperty, value);
    }

    internal Thickness ItemPaddingInline
    {
        get => GetValue(ItemPaddingInlineProperty);
        set => SetValue(ItemPaddingInlineProperty, value);
    }

    internal IBrush? ItemColor
    {
        get => GetValue(ItemColorProperty);
        set => SetValue(ItemColorProperty, value);
    }

    internal IBrush? ItemHoverColor
    {
        get => GetValue(ItemHoverColorProperty);
        set => SetValue(ItemHoverColorProperty, value);
    }

    internal IBrush? ItemHoverBg
    {
        get => GetValue(ItemHoverBgProperty);
        set => SetValue(ItemHoverBgProperty, value);
    }

    internal CornerRadius ItemBorderRadius
    {
        get => GetValue(ItemBorderRadiusProperty);
        set => SetValue(ItemBorderRadiusProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal int PageNumber { get; set; }

    internal void SetNavigationTarget(int currentPage, int pageCount)
    {
        var previous = PaginationItemType == PaginationItemType.Previous;
        IsEnabled = previous ? currentPage > 1 : currentPage < pageCount;
        PageNumber = IsEnabled ? currentPage + (previous ? -1 : 1) : currentPage;
    }

    #endregion
    
    private readonly TransitionInitializationSession _transitionInitialization;

    static PaginationNavItem()
    {
        SelectableMixin.Attach<PaginationNavItem>(IsSelectedProperty);
        FocusableProperty.OverrideDefaultValue<PaginationNavItem>(true);
        AffectsMeasure<PaginationNavItem>(BorderThicknessProperty);
        AffectsRender<PaginationNavItem>(BackgroundProperty, BorderBrushProperty);
    }

    public PaginationNavItem()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _transitionInitialization.CompleteInitialization();
    }

    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        IsPressed = false;
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _transitionInitialization.CompleteInitialization();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();

        SyncSemanticItemMarker();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        
        if (change.Property == PaginationItemTypeProperty)
        {
            SyncSemanticItemMarker();
        }

        if (change.Property == IsPressedProperty)
        {
            UpdatePseudoClasses();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // A semantic style can change the height independently of the size token. The template cannot
        // derive an automatic width from the constrained height and the measured label width.
        var size = LayoutHelper.ApplyLayoutConstraints(this, base.MeasureOverride(availableSize));
        return double.IsNaN(Width) ? size.WithWidth(Math.Max(size.Width, size.Height)) : size;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (IsEffectivelyEnabled && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            IsPressed = true;
            e.Handled = true;
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (IsPressed && e.InitialPressMouseButton == MouseButton.Left)
        {
            IsPressed = false;
            e.Handled = true;
            if (this.ContainsSelfOrDescendantAt(e.GetPosition(this)))
            {
                Navigate();
            }
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (IsEffectivelyEnabled && e.Key is Key.Enter or Key.Space)
        {
            Navigate();
            e.Handled = true;
        }
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);

        IsPressed = false;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);

        IsPressed = false;
    }

    private void Navigate()
    {
        if (IsEffectivelyEnabled && IsEffectivelyVisible && PageNumber > 0)
        {
            this.FindAncestorOfType<AbstractPagination>()?.NavigateTo(PageNumber);
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(StdPseudoClass.Pressed, IsPressed);
    }

    private void SyncSemanticItemMarker()
    {
        if (PaginationItemType is PaginationItemType.JumpPrevious or PaginationItemType.JumpNext)
        {
            Classes.Remove(PaginationSemanticParts.ItemClass);
        }
        else
        {
            Classes.Add(PaginationSemanticParts.ItemClass);
        }
    }
}
