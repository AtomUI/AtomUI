using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Stable feedback items host that owns whole-stack hover state while delegating hot-path geometry to
/// <see cref="FeedbackStackPanel" />.
/// </summary>
internal sealed class FeedbackStackPresenter : ItemsControl
{
    #region 公共属性定义

    public static readonly StyledProperty<FeedbackStackMode> StackModeProperty =
        AvaloniaProperty.Register<FeedbackStackPresenter, FeedbackStackMode>(nameof(StackMode));

    public static readonly StyledProperty<NotificationPosition> PositionProperty =
        AvaloniaProperty.Register<FeedbackStackPresenter, NotificationPosition>(
            nameof(Position), NotificationPosition.TopCenter);

    public static readonly StyledProperty<bool> IsStackEnabledProperty =
        AvaloniaProperty.Register<FeedbackStackPresenter, bool>(nameof(IsStackEnabled));

    public static readonly StyledProperty<int> StackThresholdProperty =
        AvaloniaProperty.Register<FeedbackStackPresenter, int>(nameof(StackThreshold), 3);

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        AvaloniaProperty.Register<FeedbackStackPresenter, bool>(nameof(IsMotionEnabled), true);

    public static readonly DirectProperty<FeedbackStackPresenter, double> FirstBackplateWidthProperty =
        AvaloniaProperty.RegisterDirect<FeedbackStackPresenter, double>(
            nameof(FirstBackplateWidth), owner => owner.FirstBackplateWidth);

    public static readonly DirectProperty<FeedbackStackPresenter, double> SecondBackplateWidthProperty =
        AvaloniaProperty.RegisterDirect<FeedbackStackPresenter, double>(
            nameof(SecondBackplateWidth), owner => owner.SecondBackplateWidth);

    public static readonly DirectProperty<FeedbackStackPresenter, Thickness> FirstBackplateMarginProperty =
        AvaloniaProperty.RegisterDirect<FeedbackStackPresenter, Thickness>(
            nameof(FirstBackplateMargin), owner => owner.FirstBackplateMargin);

    public static readonly DirectProperty<FeedbackStackPresenter, Thickness> SecondBackplateMarginProperty =
        AvaloniaProperty.RegisterDirect<FeedbackStackPresenter, Thickness>(
            nameof(SecondBackplateMargin), owner => owner.SecondBackplateMargin);

    // These read-only properties let AXAML bind the two static message backplates.
    public static readonly DirectProperty<FeedbackStackPresenter, bool> IsFirstBackplateVisibleProperty =
        AvaloniaProperty.RegisterDirect<FeedbackStackPresenter, bool>(
            nameof(IsFirstBackplateVisible), owner => owner.IsFirstBackplateVisible);

    public static readonly DirectProperty<FeedbackStackPresenter, bool> IsSecondBackplateVisibleProperty =
        AvaloniaProperty.RegisterDirect<FeedbackStackPresenter, bool>(
            nameof(IsSecondBackplateVisible), owner => owner.IsSecondBackplateVisible);

    public FeedbackStackMode StackMode
    {
        get => GetValue(StackModeProperty);
        set => SetValue(StackModeProperty, value);
    }

    public NotificationPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    public bool IsStackEnabled
    {
        get => GetValue(IsStackEnabledProperty);
        set => SetValue(IsStackEnabledProperty, value);
    }

    public int StackThreshold
    {
        get => GetValue(StackThresholdProperty);
        set => SetValue(StackThresholdProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private double _firstBackplateWidth;
    public double FirstBackplateWidth => _firstBackplateWidth;

    private double _secondBackplateWidth;
    public double SecondBackplateWidth => _secondBackplateWidth;

    private Thickness _firstBackplateMargin;
    public Thickness FirstBackplateMargin => _firstBackplateMargin;

    private Thickness _secondBackplateMargin;
    public Thickness SecondBackplateMargin => _secondBackplateMargin;

    private bool _isFirstBackplateVisible;
    public bool IsFirstBackplateVisible => _isFirstBackplateVisible;

    private bool _isSecondBackplateVisible;
    public bool IsSecondBackplateVisible => _isSecondBackplateVisible;

    #endregion

    #region 内部协作 API

    internal bool IsListHovered => _pointerPosition.HasValue;

    internal bool IsStackInteraction => IsStackEnabled && IsListHovered;

    internal IFeedbackStackItem? GetHoveredCard()
    {
        if (_pointerPosition is not { } position || TopLevel.GetTopLevel(this) is not { } root)
        {
            return null;
        }
        // A stationary pointer can change cards after reflow without raising a move event.
        var hit = root.InputHitTest(root.PointToClient(position)) as Visual;
        IFeedbackStackItem? card = null;
        while (hit is not null && hit != this)
        {
            if (hit is IFeedbackStackItem item)
            {
                card = item;
            }
            hit = hit.GetVisualParent();
        }
        return hit == this ? card : null;
    }

    internal event EventHandler? StackHoverChanged;

    internal event Action? ProgressVisibilityChanged;

    internal void NotifyProgressVisibilityChanged() => ProgressVisibilityChanged?.Invoke();

    internal void UpdateBackplates(bool isCollapsed, Size collapsedCardSize, int activeItemCount)
    {
        SetAndRaise(
            IsFirstBackplateVisibleProperty,
            ref _isFirstBackplateVisible,
            isCollapsed && activeItemCount >= 2);
        SetAndRaise(
            IsSecondBackplateVisibleProperty,
            ref _isSecondBackplateVisible,
            isCollapsed && activeItemCount >= 3);

        var firstWidth = Math.Max(0, collapsedCardSize.Width - 16);
        var secondWidth = Math.Max(0, collapsedCardSize.Width - 32);
        SetAndRaise(FirstBackplateWidthProperty, ref _firstBackplateWidth, firstWidth);
        SetAndRaise(SecondBackplateWidthProperty, ref _secondBackplateWidth, secondWidth);

        var isBottom = Position is NotificationPosition.BottomLeft or
            NotificationPosition.BottomCenter or
            NotificationPosition.BottomRight;
        // The non-measuring backplate layer is anchored at the same outer edge as the cards.
        var firstOffset = isBottom ? -collapsedCardSize.Height - 8 : Math.Max(0, collapsedCardSize.Height - 8);
        var secondOffset = isBottom ? -collapsedCardSize.Height - 16 : collapsedCardSize.Height;
        var firstMargin = new Thickness(0, firstOffset, 0, 0);
        var secondMargin = new Thickness(0, secondOffset, 0, 0);
        SetAndRaise(FirstBackplateMarginProperty, ref _firstBackplateMargin, firstMargin);
        SetAndRaise(SecondBackplateMarginProperty, ref _secondBackplateMargin, secondMargin);
    }

    #endregion

    private PixelPoint? _pointerPosition;

    static FeedbackStackPresenter()
    {
        ItemsPanelProperty.OverrideDefaultValue<FeedbackStackPresenter>(
            new FuncTemplate<Panel?>(() => new FeedbackStackPanel()));
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsStackEnabledProperty)
        {
            ItemsPanelRoot?.InvalidateMeasure();
            StackHoverChanged?.Invoke(this, EventArgs.Empty);
        }
        else if (change.Property == StackThresholdProperty ||
                 change.Property == StackModeProperty ||
                 change.Property == PositionProperty)
        {
            ItemsPanelRoot?.InvalidateMeasure();
        }
        else if (change.Property == IsMotionEnabledProperty)
        {
            ItemsPanelRoot?.InvalidateArrange();
        }
        else if (change.Property == BoundsProperty && _pointerPosition.HasValue)
        {
            RevalidatePointerPosition();
        }
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        TrackPointer(e);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        TrackPointer(e);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        StopTrackingPointer();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopTrackingPointer();
        base.OnDetachedFromVisualTree(e);
    }

    private void TrackPointer(PointerEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not { } topLevel)
        {
            return;
        }

        var wasTracking = _pointerPosition.HasValue;
        _pointerPosition = topLevel.PointToScreen(e.GetPosition(topLevel));
        if (!wasTracking)
        {
            LayoutUpdated += HandleLayoutUpdatedWhilePointerOver;
            if (IsStackEnabled)
            {
                ItemsPanelRoot?.InvalidateMeasure();
            }
            StackHoverChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void StopTrackingPointer()
    {
        if (!_pointerPosition.HasValue)
        {
            return;
        }

        _pointerPosition = null;
        LayoutUpdated -= HandleLayoutUpdatedWhilePointerOver;
        if (IsStackEnabled)
        {
            ItemsPanelRoot?.InvalidateMeasure();
        }
        StackHoverChanged?.Invoke(this, EventArgs.Empty);
    }

    private void HandleLayoutUpdatedWhilePointerOver(object? sender, EventArgs e)
    {
        RevalidatePointerPosition();
    }

    private void RevalidatePointerPosition()
    {
        // An ancestor can move the whole stack without a pointer event or a local bounds change.
        if (_pointerPosition is { } position && TopLevel.GetTopLevel(this) is { } topLevel &&
            topLevel.TranslatePoint(topLevel.PointToClient(position), this) is { } local &&
            new Rect(Bounds.Size).Contains(local))
        {
            StackHoverChanged?.Invoke(this, EventArgs.Empty);
            return;
        }
        StopTrackingPointer();
    }
}
