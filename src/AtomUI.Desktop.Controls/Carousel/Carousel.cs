using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Selection;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaWindow = Avalonia.Controls.Window;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A desktop carousel that shows one item per page and changes the page through autoplay, the previous/next
/// buttons, the pagination indicator or a pointer swipe.
/// <see cref="AbstractCarousel" /> owns the paging and autoplay rules. This class decides which of these input
/// methods are available and where the buttons and the indicator are placed.
/// </summary>
public partial class Carousel : AbstractCarousel
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsShowNavButtons" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowNavButtonsProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(IsShowNavButtons), false);

    /// <summary>
    /// Identifies the <see cref="PaginationPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<CarouselPaginationPosition> PaginationPositionProperty =
        AvaloniaProperty.Register<Carousel, CarouselPaginationPosition>(nameof(PaginationPosition), CarouselPaginationPosition.Bottom);

    /// <summary>
    /// Identifies the <see cref="IsShowPagination" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowPaginationProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(IsShowPagination), true);

    /// <summary>
    /// Identifies the <see cref="IsShowTransitionProgress" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowTransitionProgressProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(IsShowTransitionProgress), false);

    /// <summary>
    /// Identifies the <see cref="PageTransitionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> PageTransitionDurationProperty =
        AvaloniaProperty.Register<Carousel, TimeSpan>(nameof(PageTransitionDuration));

    /// <summary>
    /// Identifies the <see cref="PageInEasing" /> property.
    /// </summary>
    public static readonly StyledProperty<Easing> PageInEasingProperty =
        AvaloniaProperty.Register<Carousel, Easing>(nameof(PageInEasing));

    /// <summary>
    /// Identifies the <see cref="PageOutEasing" /> property.
    /// </summary>
    public static readonly StyledProperty<Easing> PageOutEasingProperty =
        AvaloniaProperty.Register<Carousel, Easing>(nameof(PageOutEasing));

    /// <summary>
    /// Identifies the <see cref="TransitionEffect" /> property.
    /// </summary>
    public static readonly StyledProperty<CarouselTransitionEffect> TransitionEffectProperty =
        AvaloniaProperty.Register<Carousel, CarouselTransitionEffect>(nameof(TransitionEffect));

    /// <summary>
    /// Identifies the <see cref="PageTransitionOverride" /> property.
    /// </summary>
    public static readonly StyledProperty<IPageTransition?> PageTransitionOverrideProperty =
        AvaloniaProperty.Register<Carousel, IPageTransition?>(nameof(PageTransitionOverride));

    /// <summary>
    /// Gets or sets whether the previous/next buttons are shown; one click moves one page. The default is
    /// <see langword="false" />.
    /// While <see cref="IsInfinite" /> is <see langword="false" />, the previous button is hidden on the first page
    /// and the next button on the last page; while it is <see langword="true" />, both are shown when at least two pages exist.
    /// </summary>
    public bool IsShowNavButtons
    {
        get => GetValue(IsShowNavButtonsProperty);
        set => SetValue(IsShowNavButtonsProperty, value);
    }

    /// <summary>
    /// Gets or sets the edge of the carousel on which the pagination indicator is placed. The default is
    /// <see cref="CarouselPaginationPosition.Bottom" />.
    /// The previous/next buttons sit at the ends of the same axis: left and right for Top and Bottom, top and
    /// bottom for Left and Right. The value also selects the axis of the swipe gesture and of the
    /// <see cref="CarouselTransitionEffect.Scroll" /> transition.
    /// </summary>
    public CarouselPaginationPosition PaginationPosition
    {
        get => GetValue(PaginationPositionProperty);
        set => SetValue(PaginationPositionProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pagination indicator is shown. The default is <see langword="true" />.
    /// </summary>
    public bool IsShowPagination
    {
        get => GetValue(IsShowPaginationProperty);
        set => SetValue(IsShowPaginationProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the pagination indicator shows the autoplay progress on the current page. The default
    /// is <see langword="false" />.
    /// The progress shows only while the autoplay timer runs, so it also needs <see cref="IsAutoPlay" /> to be
    /// <see langword="true" />. One progress run takes <see cref="AutoPlaySpeed" />.
    /// </summary>
    public bool IsShowTransitionProgress
    {
        get => GetValue(IsShowTransitionProgressProperty);
        set => SetValue(IsShowTransitionProgressProperty, value);
    }

    /// <summary>
    /// Gets or sets how long the built-in page transition takes. The theme sets the value from the <c>MotionDurationSlow</c>
    /// token of the carousel tokens; clearing a local value returns to the token.
    /// </summary>
    public TimeSpan PageTransitionDuration
    {
        get => GetValue(PageTransitionDurationProperty);
        set => SetValue(PageTransitionDurationProperty, value);
    }

    /// <summary>
    /// Gets or sets the easing of the incoming page in the page transition. The theme sets the value to
    /// <c>CubicEaseOut</c>; clearing a local value returns to it.
    /// </summary>
    public Easing PageInEasing
    {
        get => GetValue(PageInEasingProperty);
        set => SetValue(PageInEasingProperty, value);
    }

    /// <summary>
    /// Gets or sets the easing of the outgoing page in the page transition. The theme sets the value to
    /// <c>CubicEaseOut</c>; clearing a local value returns to it.
    /// </summary>
    public Easing PageOutEasing
    {
        get => GetValue(PageOutEasingProperty);
        set => SetValue(PageOutEasingProperty, value);
    }

    /// <summary>
    /// Gets or sets which page transition the carousel builds when <see cref="PageTransitionOverride" /> is
    /// <see langword="null" />. The default is <see cref="CarouselTransitionEffect.Scroll" />.
    /// </summary>
    public CarouselTransitionEffect TransitionEffect
    {
        get => GetValue(TransitionEffectProperty);
        set => SetValue(TransitionEffectProperty, value);
    }

    /// <summary>
    /// Custom page transition. The default is <see langword="null" />, which selects the built-in effect.
    /// A custom transition owns its timing and must honor cancellation. Disabling motion bypasses both kinds.
    /// </summary>
    public IPageTransition? PageTransitionOverride
    {
        get => GetValue(PageTransitionOverrideProperty);
        set => SetValue(PageTransitionOverrideProperty, value);
    }

    /// <summary>
    /// Identifies the read-only <see cref="IsPreviousButtonVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<Carousel, bool> IsPreviousButtonVisibleProperty =
        AvaloniaProperty.RegisterDirect<Carousel, bool>(nameof(IsPreviousButtonVisible), o => o.IsPreviousButtonVisible);

    /// <summary>
    /// Identifies the read-only <see cref="IsNextButtonVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<Carousel, bool> IsNextButtonVisibleProperty =
        AvaloniaProperty.RegisterDirect<Carousel, bool>(nameof(IsNextButtonVisible), o => o.IsNextButtonVisible);

    private bool _isPreviousButtonVisible;

    /// <summary>
    /// Gets whether the previous button is shown, taking the navigation setting and page boundaries into account.
    /// </summary>
    public bool IsPreviousButtonVisible => _isPreviousButtonVisible;

    private bool _isNextButtonVisible;

    /// <summary>
    /// Gets whether the next button is shown, taking the navigation setting and page boundaries into account.
    /// </summary>
    public bool IsNextButtonVisible => _isNextButtonVisible;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> PaginationOffsetProperty =
        AvaloniaProperty.Register<Carousel, double>(nameof(PaginationOffset));

    internal static readonly StyledProperty<double> ArrowOffsetProperty =
        AvaloniaProperty.Register<Carousel, double>(nameof(ArrowOffset));

    internal static readonly DirectProperty<Carousel, Thickness> PaginationMarginProperty =
        AvaloniaProperty.RegisterDirect<Carousel, Thickness>(nameof(PaginationMargin), o => o.PaginationMargin);

    internal static readonly DirectProperty<Carousel, Thickness> PreviousButtonMarginProperty =
        AvaloniaProperty.RegisterDirect<Carousel, Thickness>(nameof(PreviousButtonMargin), o => o.PreviousButtonMargin);

    internal static readonly DirectProperty<Carousel, Thickness> NextButtonMarginProperty =
        AvaloniaProperty.RegisterDirect<Carousel, Thickness>(nameof(NextButtonMargin), o => o.NextButtonMargin);

    internal double PaginationOffset
    {
        get => GetValue(PaginationOffsetProperty);
        set => SetValue(PaginationOffsetProperty, value);
    }

    internal double ArrowOffset
    {
        get => GetValue(ArrowOffsetProperty);
        set => SetValue(ArrowOffsetProperty, value);
    }

    private Thickness _paginationMargin;
    internal Thickness PaginationMargin => _paginationMargin;

    private Thickness _previousButtonMargin;
    internal Thickness PreviousButtonMargin => _previousButtonMargin;

    private Thickness _nextButtonMargin;
    internal Thickness NextButtonMargin => _nextButtonMargin;

    #endregion

    #region 内部协作 API

    internal override bool IsAutoPlayAdvanceAvailable => CanLoop || SelectedIndex < ItemCount - 1;

    internal bool IsTransitionEnabled => IsMotionEnabled &&
        (PageTransitionOverride switch
        {
            PageSlide slide => slide.Duration > TimeSpan.Zero,
            CrossFade fade => fade.Duration > TimeSpan.Zero,
            null => PageTransitionDuration > TimeSpan.Zero,
            _ => true
        });

    internal IPageTransition? GetPageTransition()
    {
        if (!IsTransitionEnabled)
        {
            return null;
        }
        if (PageTransitionOverride is { } custom)
        {
            return custom;
        }

        return _builtInTransition ??= TransitionEffect == CarouselTransitionEffect.Fade
            ? new CrossFade(PageTransitionDuration)
            {
                FadeInEasing = PageInEasing,
                FadeOutEasing = PageOutEasing,
                FillMode = FillMode.None
            }
            : new PageSlide(PageTransitionDuration, IsVertical ? PageSlide.SlideAxis.Vertical : PageSlide.SlideAxis.Horizontal)
            {
                SlideInEasing = PageInEasing,
                SlideOutEasing = PageOutEasing,
                FillMode = FillMode.None
            };
    }

    // VirtualizingPanel drops its ItemsControl before notifying the old panel. At that point only the
    // original owner can release the logical children that AddInternalChild registered with it.
    internal void RemoveRetiredContainer(Control container) => LogicalChildren.Remove(container);

    internal void SelectPageFromPagination(int index) => RequestPageChange(index, CarouselChangeSource.User);

    #endregion

    private const double SwipeGestureThreshold = 30;
    private LayoutTransformControl? _paginationLayout;
    private CarouselPagination? _pagination;
    private bool _ownsPagination;
    private AvaloniaWindow? _window;
    private IconButton? _previousButton;
    private IconButton? _nextButton;
    private IPointer? _swipePointer;
    private Point _pointerPressPoint;
    private IPageTransition? _builtInTransition;

    static Carousel()
    {
        ItemsPanelProperty.OverrideDefaultValue<Carousel>(new FuncTemplate<Panel?>(() => new VirtualizingCarouselPanel()));
        IconButton.ClickEvent.AddClassHandler<Carousel>(static (owner, e) => owner.HandleButtonClick(e));
    }

    /// <summary>
    /// Creates a carousel that keeps its current page selected when that item moves.
    /// </summary>
    public Carousel()
    {
        Selection = new PageSelectionModel();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
        _paginationLayout = e.NameScope.Find<LayoutTransformControl>("PART_PaginationHost");
        _pagination = _paginationLayout?.Child as CarouselPagination;
        if (_paginationLayout is { Child: null } host && !host.IsSet(Decorator.ChildProperty))
        {
            // The optional host belongs to an external template, which cannot construct our internal panel.
            _pagination = new CarouselPagination();
            host.Child = _pagination;
            _ownsPagination = true;
        }
        _previousButton = e.NameScope.Find<IconButton>("PART_PreviousButton");
        _nextButton = e.NameScope.Find<IconButton>("PART_NextButton");
        UpdateNavigation();
        UpdateMargins();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _window = TopLevel.GetTopLevel(this) as AvaloniaWindow;
        if (_window is not null)
        {
            _window.PropertyChanged += HandleHostWindowPropertyChanged;
        }
        UpdateHostWindowAvailability();
        base.OnAttachedToVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_window is not null)
        {
            _window.PropertyChanged -= HandleHostWindowPropertyChanged;
            _window = null;
        }
        base.OnDetachedFromVisualTree(e);
        CancelSwipe();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        var property = change.Property;
        if (property == SelectedIndexProperty && ItemsPanelRoot is VirtualizingCarouselPanel panel)
        {
            panel.NotifySelectionChanged(IsPendingMoveForward);
        }
        base.OnPropertyChanged(change);
        if (property == SelectedIndexProperty)
        {
            ItemsPanelRoot?.InvalidateMeasure();
        }
        if (property == SelectedIndexProperty || property == ItemCountProperty || property == IsInfiniteProperty ||
            property == IsShowNavButtonsProperty || property == IsShowPaginationProperty)
        {
            UpdateNavigation();
        }
        else if (property == AutoPlaySpeedProperty || property == IsShowTransitionProgressProperty)
        {
            _pagination?.UpdateProgress();
        }

        if (property == PaginationPositionProperty || property == PaginationOffsetProperty || property == ArrowOffsetProperty)
        {
            UpdateMargins();
        }
        if (property == TransitionEffectProperty || property == PageTransitionDurationProperty ||
            property == PageInEasingProperty || property == PageOutEasingProperty || property == PaginationPositionProperty ||
            property == IsMotionEnabledProperty || property == PageTransitionOverrideProperty)
        {
            _builtInTransition = null;
            if (PageTransitionOverride is null || property == IsMotionEnabledProperty || property == PageTransitionOverrideProperty)
            {
                (ItemsPanelRoot as VirtualizingCarouselPanel)?.EndTransition();
            }
        }
        if (_swipePointer is not null && (!IsSwipeEnabled || !IsEffectivelyEnabled || ItemCount < 2 ||
                                          property == PaginationPositionProperty))
        {
            CancelSwipe();
        }
    }

    /// <inheritdoc />
    protected override void OnAutoPlayRunningChanged(bool isRunning) => _pagination?.UpdateProgress();

    /// <summary>
    /// Each item has a separate presentation surface. A transition can change visibility, opacity and transforms
    /// on that surface without replacing bindings on a page supplied by the application.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = DefaultRecycleKey;
        return true;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && e.Source is Visual source && (source == this || IsNavigationSource(source)) && ItemCount > 1)
        {
            var previous = IsVertical ? Key.Up : FlowDirection == FlowDirection.RightToLeft ? Key.Right : Key.Left;
            var next = IsVertical ? Key.Down : FlowDirection == FlowDirection.RightToLeft ? Key.Left : Key.Right;
            if (e.Key == previous || e.Key == next || e.Key is Key.Home or Key.End)
            {
                if (e.Key is Key.Home or Key.End)
                {
                    RequestPageChange(e.Key == Key.Home ? 0 : ItemCount - 1, CarouselChangeSource.User);
                }
                else
                {
                    MoveBy(e.Key == next ? 1 : -1, CarouselChangeSource.User);
                }
                if (source is CarouselPageIndicator)
                {
                    _pagination?.FocusCurrent();
                }
                e.Handled = true;
                return;
            }
        }
        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsSwipeEnabled || ItemCount < 2 || e.Handled || _swipePointer is not null ||
            e.Source is Visual source && IsNavigationSource(source))
        {
            return;
        }

        var point = e.GetCurrentPoint(this);
        if (e.Pointer.Type == PointerType.Mouse && !point.Properties.IsLeftButtonPressed)
        {
            return;
        }
        _pointerPressPoint = point.Position;
        e.Pointer.Capture(this);
        if (e.Pointer.Captured == this)
        {
            _swipePointer = e.Pointer;
            SetAutoPlayInteractionPaused(true);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_swipePointer != e.Pointer)
        {
            return;
        }
        var delta = e.GetPosition(this) - _pointerPressPoint;
        var distance = IsVertical ? delta.Y : delta.X;
        var cross = IsVertical ? delta.X : delta.Y;
        try
        {
            if (Math.Abs(distance) >= SwipeGestureThreshold && Math.Abs(distance) > Math.Abs(cross))
            {
                MoveBy(distance < 0 ? 1 : -1, CarouselChangeSource.User);
                e.Handled = true;
            }
        }
        finally
        {
            CancelSwipe();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (_swipePointer == e.Pointer)
        {
            CancelSwipe();
        }
    }

    private bool IsVertical => PaginationPosition is CarouselPaginationPosition.Left or CarouselPaginationPosition.Right;

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // A temporary detach may unset Template without removing the tree. Retire only the removed root.
        if (e.Action != NotifyCollectionChangedAction.Remove)
        {
            return;
        }

        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        CancelSwipe();
        _pagination?.Disconnect();
        if (_ownsPagination && _paginationLayout is { } host && ReferenceEquals(host.Child, _pagination))
        {
            host.ClearValue(Decorator.ChildProperty);
        }
        _ownsPagination = false;
        _pagination = null;

        // Logical detach leaves the position selectors subscribed to the owner. Release those frames
        // before dropping the parts. The framework has no public API for retiring its last presenter.
        _paginationLayout?.ReleaseTemplatedParentTheme();
        _previousButton?.ReleaseTemplatedParentTheme();
        _nextButton?.ReleaseTemplatedParentTheme();
        _paginationLayout = null;
        _previousButton = _nextButton = null;
        if (Presenter is { TemplatedParent: null })
        {
            this.ClearRegisteredPresenter();
        }
    }

    private void HandleButtonClick(RoutedEventArgs e)
    {
        if (e.Source == _previousButton)
        {
            MoveBy(-1, CarouselChangeSource.User);
        }
        else if (e.Source == _nextButton)
        {
            MoveBy(1, CarouselChangeSource.User);
        }
    }

    private void UpdateNavigation()
    {
        var enabled = IsShowNavButtons && ItemCount > 1 && SelectedIndex >= 0;
        SetAndRaise(IsPreviousButtonVisibleProperty, ref _isPreviousButtonVisible, enabled && (CanLoop || SelectedIndex > 0));
        SetAndRaise(IsNextButtonVisibleProperty, ref _isNextButtonVisible, enabled && IsAutoPlayAdvanceAvailable);
        _pagination?.Synchronize(this);
    }

    private void UpdateMargins()
    {
        var offset = PaginationOffset;
        var pagination = PaginationPosition switch
        {
            CarouselPaginationPosition.Top => new Thickness(0, offset, 0, 0),
            CarouselPaginationPosition.Left => new Thickness(offset, 0, 0, 0),
            CarouselPaginationPosition.Right => new Thickness(0, 0, offset, 0),
            _ => new Thickness(0, 0, 0, offset)
        };
        var arrow = ArrowOffset;
        SetAndRaise(PaginationMarginProperty, ref _paginationMargin, pagination);
        SetAndRaise(PreviousButtonMarginProperty, ref _previousButtonMargin,
            IsVertical ? new Thickness(0, arrow, 0, 0) : new Thickness(arrow, 0, 0, 0));
        SetAndRaise(NextButtonMarginProperty, ref _nextButtonMargin,
            IsVertical ? new Thickness(0, 0, 0, arrow) : new Thickness(0, 0, arrow, 0));
    }

    private bool IsNavigationSource(Visual source) =>
        _previousButton == source || _previousButton?.IsVisualAncestorOf(source) == true ||
        _nextButton == source || _nextButton?.IsVisualAncestorOf(source) == true ||
        _pagination == source || _pagination?.IsVisualAncestorOf(source) == true;

    private void CancelSwipe()
    {
        var pointer = _swipePointer;
        _swipePointer = null;
        if (pointer?.Captured == this)
        {
            pointer.Capture(null);
        }
        SetAutoPlayInteractionPaused(false);
    }

    private void HandleHostWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == AvaloniaWindow.WindowStateProperty)
        {
            UpdateHostWindowAvailability();
        }
    }

    private void UpdateHostWindowAvailability() => SetAutoPlayHostAvailable(_window?.WindowState != WindowState.Minimized);

    // A move of the selected item is a change of position. The default remove/add path loses the selection
    // between the two operations and AlwaysSelected then chooses a different page.
    private sealed class PageSelectionModel : SelectionModel<object?>
    {
        protected override void OnSourceCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Move && e.OldStartingIndex >= 0 &&
                e.NewStartingIndex >= 0 && SelectedIndex >= e.OldStartingIndex &&
                SelectedIndex < e.OldStartingIndex + e.OldItems!.Count)
            {
                SelectedIndex = e.NewStartingIndex + SelectedIndex - e.OldStartingIndex;
                return;
            }
            base.OnSourceCollectionChanged(e);
        }
    }
}
