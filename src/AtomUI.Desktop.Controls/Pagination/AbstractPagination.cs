using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Holds the page and page size shared by the numbered and simple pagers.
/// </summary>
public abstract class AbstractPagination : TemplatedControl, ICustomizableSizeTypeAware, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsHideOnSinglePage" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHideOnSinglePageProperty =
        AvaloniaProperty.Register<AbstractPagination, bool>(nameof(IsHideOnSinglePage));
    
    /// <summary>
    /// Identifies the <see cref="Align" /> property.
    /// </summary>
    public static readonly StyledProperty<PaginationAlign> AlignProperty =
        AvaloniaProperty.Register<AbstractPagination, PaginationAlign>(nameof(Align));
    
    /// <summary>
    /// Identifies the <see cref="BorderDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> BorderDashArrayProperty =
        AvaloniaProperty.Register<AbstractPagination, IReadOnlyList<double>?>(nameof(BorderDashArray));

    /// <summary>
    /// Identifies the <see cref="BorderDashOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<double> BorderDashOffsetProperty =
        AvaloniaProperty.Register<AbstractPagination, double>(nameof(BorderDashOffset));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractPagination>();
    
    /// <summary>
    /// Identifies the <see cref="CurrentPage" /> property.
    /// </summary>
    public static readonly StyledProperty<int> CurrentPageProperty =
        AvaloniaProperty.Register<AbstractPagination, int>(
            nameof(CurrentPage),
            DefaultCurrentPage,
            defaultBindingMode: BindingMode.TwoWay,
            validate: v => v > 0);
    
    /// <summary>
    /// Identifies the <see cref="PageSize" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PageSizeProperty =
        AvaloniaProperty.Register<AbstractPagination, int>(
            nameof(PageSize),
            DefaultPageSize,
            defaultBindingMode: BindingMode.TwoWay,
            validate: v => v >= 0);
    
    /// <summary>
    /// Identifies the <see cref="IsPagePositionPreserved" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPagePositionPreservedProperty =
        AvaloniaProperty.Register<AbstractPagination, bool>(nameof(IsPagePositionPreserved));

    /// <summary>
    /// Identifies the <see cref="Total" /> property.
    /// </summary>
    public static readonly StyledProperty<int> TotalProperty =
        AvaloniaProperty.Register<AbstractPagination, int>(nameof(Total), validate: v => v >= 0);
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractPagination>();
    
    /// <summary>
    /// Identifies the <see cref="PageCount" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractPagination, int> PageCountProperty =
        AvaloniaProperty.RegisterDirect<AbstractPagination, int>(nameof(PageCount),
            o => o.PageCount);
    
    /// <summary>
    /// Set to <see langword="true" /> to hide the pager content while <see cref="PageCount" /> is not greater
    /// than 1. With <see langword="false" />, a single page remains visible. Empty and disabled pagers
    /// always hide their content.
    /// </summary>
    public bool IsHideOnSinglePage
    {
        get => GetValue(IsHideOnSinglePageProperty);
        set => SetValue(IsHideOnSinglePageProperty, value);
    }
    
    /// <summary>
    /// Horizontal placement of the pager within the width its parent provides; the theme maps the value to
    /// the <c>HorizontalAlignment</c> of the control. A cleared value falls back to
    /// <see cref="PaginationAlign.Start" />.
    /// </summary>
    public PaginationAlign Align
    {
        get => GetValue(AlignProperty);
        set => SetValue(AlignProperty, value);
    }
    
    /// <summary>
    /// Dash pattern of the stroke around the pager, as alternating dash and gap lengths. The theme applies
    /// it to the root border only; the page items are not affected.
    /// </summary>
    public IReadOnlyList<double>? BorderDashArray
    {
        get => GetValue(BorderDashArrayProperty);
        set => SetValue(BorderDashArrayProperty, value);
    }

    /// <summary>
    /// Offset into the dash pattern of <see cref="BorderDashArray" /> at which the stroke around the pager
    /// starts.
    /// </summary>
    public double BorderDashOffset
    {
        get => GetValue(BorderDashOffsetProperty);
        set => SetValue(BorderDashOffsetProperty, value);
    }

    /// <summary>
    /// The size of the page items and editors. The default is <c>Middle</c>. <c>Small</c> also reduces
    /// spacing. <c>Large</c> aligns the items and editors to the large control height. <c>Custom</c>
    /// leaves the base dimensions available for application styles to override.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    
    /// <summary>
    /// The one-based page number. Zero and negative values are rejected. During initialization the requested
    /// value is preserved until the page size and total are known. The page is then limited to the last page,
    /// or 1 for an empty result.
    /// </summary>
    public int CurrentPage
    {
        get => GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }
    
    /// <summary>
    /// Number of items on a page, which together with <see cref="Total" /> determines <see cref="PageCount" />.
    /// The default is 10. Zero disables paging and hides the pager. Negative values are rejected.
    /// </summary>
    public int PageSize
    {
        get => GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }
    
    /// <summary>
    /// Whether changing the page size keeps the first item of the previous page in view. Defaults to false.
    /// </summary>
    public bool IsPagePositionPreserved
    {
        get => GetValue(IsPagePositionPreservedProperty);
        set => SetValue(IsPagePositionPreservedProperty, value);
    }

    /// <summary>
    /// Number of items the pager splits into pages. The pager content stays hidden while this is 0;
    /// negative values are rejected.
    /// </summary>
    public int Total
    {
        get => GetValue(TotalProperty);
        set => SetValue(TotalProperty, value);
    }
    
    /// <summary>
    /// Set to <see langword="true" /> to animate the state changes of the page items. The theme passes the
    /// value down to the items and takes its default from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    private int _pageCount;
    
    /// <summary>
    /// Number of pages that <see cref="Total" /> is split into on the basis of <see cref="PageSize" />;
    /// 0 when paging is disabled or there are no items. It is updated before <see cref="CurrentPageChanged" /> is raised, and
    /// callers can only read it.
    /// </summary>
    public int PageCount => _pageCount;
    
    #endregion
    
    #region 公共事件定义

    /// <summary>
    /// Raised once after initialization when the effective page or page size changes. A page size change
    /// that also moves the current page reports both final values in one event. Updating the total alone
    /// only raises the event if the page moves.
    /// </summary>
    public event EventHandler<PageChangedEventArgs>? CurrentPageChanged;

    #endregion
    
    #region 内部属性定义
    
    internal static readonly DirectProperty<AbstractPagination, bool> IsEffectiveVisibleProperty =
        AvaloniaProperty.RegisterDirect<AbstractPagination, bool>(
            nameof(IsEffectiveVisible),
            o => o.IsEffectiveVisible,
            (o, v) => o.IsEffectiveVisible = v);
    
    // Presentation inputs set from the terminal's own Tokens by its ControlTheme. They are read by the root
    // template and passed to the nav items and the quick jumper explicitly, so they do not inherit through
    // the whole pager tree.
    internal static readonly StyledProperty<double> ItemSizeProperty =
        AvaloniaProperty.Register<AbstractPagination, double>(nameof(ItemSize));

    internal static readonly StyledProperty<IBrush?> ItemActiveColorDisabledProperty =
        AvaloniaProperty.Register<AbstractPagination, IBrush?>(nameof(ItemActiveColorDisabled));

    internal static readonly StyledProperty<double> LayoutSpacingProperty =
        AvaloniaProperty.Register<AbstractPagination, double>(nameof(LayoutSpacing));

    internal static readonly StyledProperty<double> QuickJumperSpacingProperty =
        AvaloniaProperty.Register<AbstractPagination, double>(nameof(QuickJumperSpacing));

    internal static readonly StyledProperty<double> QuickJumperInputWidthProperty =
        AvaloniaProperty.Register<AbstractPagination, double>(nameof(QuickJumperInputWidth));

    internal static readonly StyledProperty<Thickness> ItemPaddingInlineProperty =
        AvaloniaProperty.Register<AbstractPagination, Thickness>(nameof(ItemPaddingInline));

    internal static readonly StyledProperty<IBrush?> ItemColorProperty =
        AvaloniaProperty.Register<AbstractPagination, IBrush?>(nameof(ItemColor));

    internal static readonly StyledProperty<IBrush?> ItemHoverColorProperty =
        AvaloniaProperty.Register<AbstractPagination, IBrush?>(nameof(ItemHoverColor));

    internal static readonly StyledProperty<IBrush?> ItemHoverBgProperty =
        AvaloniaProperty.Register<AbstractPagination, IBrush?>(nameof(ItemHoverBg));

    internal static readonly StyledProperty<CornerRadius> ItemBorderRadiusProperty =
        AvaloniaProperty.Register<AbstractPagination, CornerRadius>(nameof(ItemBorderRadius));

    private bool _isEffectiveVisible;
    internal bool IsEffectiveVisible
    {
        get => _isEffectiveVisible;
        private set => SetAndRaise(IsEffectiveVisibleProperty, ref _isEffectiveVisible, value);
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

    internal double LayoutSpacing
    {
        get => GetValue(LayoutSpacingProperty);
        set => SetValue(LayoutSpacingProperty, value);
    }

    internal double QuickJumperSpacing
    {
        get => GetValue(QuickJumperSpacingProperty);
        set => SetValue(QuickJumperSpacingProperty, value);
    }

    internal double QuickJumperInputWidth
    {
        get => GetValue(QuickJumperInputWidthProperty);
        set => SetValue(QuickJumperInputWidthProperty, value);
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

    internal void NavigateTo(int page)
    {
        if (PageCount > 0 && IsEffectivelyEnabled)
        {
            SetCurrentValue(CurrentPageProperty, Math.Clamp(page, 1, PageCount));
        }
    }

    #endregion

    /// <summary>
    /// Default number of items per page.
    /// </summary>
    public const int DefaultPageSize = 10;
    /// <summary>
    /// Number of the first page; page numbers start at 1.
    /// </summary>
    public const int DefaultCurrentPage = 1;

    private (int Page, int Size) _lastNavigation;

    static AbstractPagination()
    {
        AffectsMeasure<AbstractPagination>(SizeTypeProperty);
    }

    /// <summary>
    /// Resolves the initial page after all three inputs have been supplied, in any order.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        _lastNavigation = (Math.Clamp(CurrentPage, 1, Math.Max(1, PageCount)), PageSize);
        UpdatePageState();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TotalProperty || change.Property == PageSizeProperty ||
            change.Property == CurrentPageProperty)
        {
            UpdatePageState(change.Property == PageSizeProperty);
        }
        else if (change.Property == IsHideOnSinglePageProperty)
        {
            UpdateVisibility();
        }
    }

    /// <summary>
    /// Called after the page has been clamped and the page count updated, before the change event.
    /// Override this method to update the presentation. The default implementation does nothing.
    /// </summary>
    protected virtual void OnPageStateChanged()
    {
    }

    private int? GetRecommendedPage(int size, int count)
    {
        if (count == 0 || size == _lastNavigation.Size || _lastNavigation.Size == 0)
        {
            return null;
        }

        var firstIndex = (long)(_lastNavigation.Page - 1) * _lastNavigation.Size;
        return (int)Math.Min(count, firstIndex / size + 1);
    }

    private void UpdatePageState(bool sizeChanged = false)
    {
        var size = PageSize;
        var count = size == 0 || Total == 0 ? 0 : 1 + (Total - 1) / size;
        var page = Math.Min(CurrentPage, Math.Max(1, count));
        if (sizeChanged && IsInitialized && IsPagePositionPreserved)
        {
            page = GetRecommendedPage(size, count) ?? page;
        }

        if (page != CurrentPage && IsInitialized)
        {
            // The current-page write re-enters with the final values and preserves a two-way binding.
            SetCurrentValue(CurrentPageProperty, page);
            return;
        }

        SetAndRaise(PageCountProperty, ref _pageCount, count);
        UpdateVisibility();
        if (!IsInitialized)
        {
            return;
        }

        OnPageStateChanged();

        // PageCount or a presentation binding may have changed the page synchronously.
        // Publish only the final pair, including when the nested update already notified its listeners.
        var navigation = (Page: CurrentPage, Size: PageSize);
        if (_lastNavigation != navigation)
        {
            var recommendedPage = GetRecommendedPage(navigation.Size, PageCount);
            _lastNavigation = navigation;
            CurrentPageChanged?.Invoke(this, new PageChangedEventArgs(navigation.Page, PageCount, navigation.Size)
            {
                RecommendedPage = recommendedPage
            });
        }
    }

    private void UpdateVisibility()
    {
        IsEffectiveVisible = PageCount > (IsHideOnSinglePage ? 1 : 0);
    }
}
