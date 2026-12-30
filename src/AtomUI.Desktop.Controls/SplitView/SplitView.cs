using AtomUI.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaSplitView = Avalonia.Controls.SplitView;

/// <summary>
/// A split view that animates the pane between its open and closed position, with a separate duration for
/// opening and for closing.
/// </summary>
public class SplitView : AvaloniaSplitView, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PaneDismissTriggers" /> property.
    /// </summary>
    public static readonly StyledProperty<SplitViewPaneDismissTriggers> PaneDismissTriggersProperty =
        AvaloniaProperty.Register<SplitView, SplitViewPaneDismissTriggers>(
            nameof(PaneDismissTriggers), SplitViewPaneDismissTriggers.All);

    /// <summary>
    /// Gets or sets which input actions can dismiss an open overlay pane. The default is
    /// <see cref="SplitViewPaneDismissTriggers.All" />. Inline panes and programmatic changes
    /// to <see cref="AvaloniaSplitView.IsPaneOpen" /> are unaffected.
    /// </summary>
    public SplitViewPaneDismissTriggers PaneDismissTriggers
    {
        get => GetValue(PaneDismissTriggersProperty);
        set => SetValue(PaneDismissTriggersProperty, value);
    }


    /// <summary>
    /// Identifies the <see cref="PaneMotionEasing" /> property.
    /// </summary>
    public static readonly StyledProperty<Easing?> PaneMotionEasingProperty =
        AvaloniaProperty.Register<SplitView, Easing?>(nameof(PaneMotionEasing));

    /// <summary>
    /// Identifies the <see cref="PaneOpenMotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> PaneOpenMotionDurationProperty =
        AvaloniaProperty.Register<SplitView, TimeSpan>(nameof(PaneOpenMotionDuration));

    /// <summary>
    /// Identifies the <see cref="PaneCloseMotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> PaneCloseMotionDurationProperty =
        AvaloniaProperty.Register<SplitView, TimeSpan>(nameof(PaneCloseMotionDuration));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SplitView>();

    /// <summary>
    /// Easing curve of the pane open and close animations. It is used only while <see cref="IsMotionEnabled" />
    /// is <see langword="true" />. The theme sets it from <see cref="SplitViewToken.PaneMotionEasing" />, so an
    /// explicit value overrides the token and clearing it returns to the token value.
    /// </summary>
    public Easing? PaneMotionEasing
    {
        get => GetValue(PaneMotionEasingProperty);
        set => SetValue(PaneMotionEasingProperty, value);
    }

    /// <summary>
    /// Duration of the animation that opens the pane. It is used only while <see cref="IsMotionEnabled" /> is
    /// <see langword="true" />. A non-positive duration opens immediately. The theme sets the default
    /// from <see cref="SplitViewToken.PaneOpenMotionDuration" />. Clearing an explicit value restores that default.
    /// </summary>
    public TimeSpan PaneOpenMotionDuration
    {
        get => GetValue(PaneOpenMotionDurationProperty);
        set => SetValue(PaneOpenMotionDurationProperty, value);
    }

    /// <summary>
    /// Duration of the animation that closes the pane. It is used only while <see cref="IsMotionEnabled" /> is
    /// <see langword="true" />. A non-positive duration closes immediately. The theme sets the default
    /// from <see cref="SplitViewToken.PaneCloseMotionDuration" />. Clearing an explicit value restores that default.
    /// </summary>
    public TimeSpan PaneCloseMotionDuration
    {
        get => GetValue(PaneCloseMotionDurationProperty);
        set => SetValue(PaneCloseMotionDurationProperty, value);
    }

    /// <summary>
    /// Enables the animation of the pane between its open and closed position. When it is
    /// <see langword="false" /> the pane jumps to its new position. The theme sets it from the token value
    /// <c>EnableMotion</c>, so an explicit value overrides that value and clearing it returns to it.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<SplitView, Transitions?> PaneTransitionsProperty =
        AvaloniaProperty.RegisterDirect<SplitView, Transitions?>(nameof(PaneTransitions), o => o.PaneTransitions);

    internal static readonly DirectProperty<SplitView, Thickness> CompactOverlayInsetProperty =
        AvaloniaProperty.RegisterDirect<SplitView, Thickness>(nameof(CompactOverlayInset), o => o.CompactOverlayInset);

    private Transitions? _paneTransitions;

    internal Transitions? PaneTransitions
    {
        get => _paneTransitions;
        private set => SetAndRaise(PaneTransitionsProperty, ref _paneTransitions, value);
    }

    private Thickness _compactOverlayInset;

    internal Thickness CompactOverlayInset
    {
        get => _compactOverlayInset;
        private set => SetAndRaise(CompactOverlayInsetProperty, ref _compactOverlayInset, value);
    }

    #endregion

    private Panel? _paneRoot;
    private Control? _contentPresenter;
    private InputElement? _pointerRoot;
    private TopLevel? _backRoot;
    private IPointer? _pressedPointer;
    private InputElement? _pressTarget;
    private WeakReference<Control>? _focusBeforeOpen;

    static SplitView()
    {
        IsPaneOpenProperty.OverrideMetadata<SplitView>(
            new StyledPropertyMetadata<bool>(false, BindingMode.TwoWay));
    }

    private bool IsOverlayOpen =>
        IsPaneOpen && DisplayMode is SplitViewDisplayMode.Overlay or SplitViewDisplayMode.CompactOverlay;

    /// <inheritdoc />
    protected override bool OnCoerceIsPaneOpen(bool value)
    {
        return value == IsPaneOpen ? value : base.OnCoerceIsPaneOpen(value);
    }

    /// <inheritdoc />
    protected override void OnPaneOpened(RoutedEventArgs args)
    {
        // Avalonia also installs unconditional pointer and back handlers here. Keep the routed
        // event and let the same trigger policy handle first attachment and reattachment.
        UpdateDismissSubscription();
        RaiseEvent(args);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ClearDismissSubscription();
        base.OnApplyTemplate(e);
        this.ReleaseNativeLightDismiss();
        _paneRoot = e.NameScope.Find<Panel>("PART_PaneRoot");
        _contentPresenter = e.NameScope.Find<Control>("PART_ContentPresenter");
        UpdateDismissSubscription();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateDismissSubscription();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClearDismissSubscription();
        _focusBeforeOpen = null;
        PaneTransitions = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && IsOverlayOpen &&
            !PaneDismissTriggers.HasFlag(SplitViewPaneDismissTriggers.Escape))
        {
            return;
        }
        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        // The base class switches the open/closed selectors synchronously. Prepare the
        // transition before the size changes so a reversal starts at the current length.
        if (change.Property == IsPaneOpenProperty && IsLoaded)
        {
            UpdatePaneTransition();
        }
        else if (change.Property == PanePlacementProperty &&
                 IsHorizontal(change.GetOldValue<SplitViewPanePlacement>()) != IsHorizontal(PanePlacement))
        {
            // The old axis returns to Auto. It must never animate to or from NaN.
            PaneTransitions = null;
        }

        if (change.Property == IsPaneOpenProperty)
        {
            if (IsPaneOpen)
            {
                _focusBeforeOpen = this.GetOwningTopLevel()?.FocusManager.GetFocusedElement() is Control focus
                    ? new WeakReference<Control>(focus)
                    : null;
            }
            else
            {
                ClearDismissSubscription();
                RestorePaneFocus();
                _focusBeforeOpen = null;
            }
        }
        else if (!IsPaneOpen && (change.Property == DisplayModeProperty || change.Property == CompactPaneLengthProperty))
        {
            RestorePaneFocus();
        }

        base.OnPropertyChanged(change);

        if (change.Property == DisplayModeProperty)
        {
            this.ReleaseNativeLightDismiss();
        }
        if (change.Property == DisplayModeProperty || change.Property == PaneDismissTriggersProperty)
        {
            UpdateDismissSubscription();
        }

        if (change.Property == DisplayModeProperty || change.Property == PanePlacementProperty ||
            change.Property == CompactPaneLengthProperty)
        {
            CompactOverlayInset = GetCompactOverlayInset();
        }
        else if (PaneTransitions is not null &&
                 (change.Property == IsMotionEnabledProperty || change.Property == PaneMotionEasingProperty ||
                  change.Property == (IsPaneOpen ? PaneOpenMotionDurationProperty : PaneCloseMotionDurationProperty)))
        {
            UpdatePaneTransition();
        }
    }

    private void UpdateDismissSubscription()
    {
        ClearDismissSubscription();
        if (!IsOverlayOpen || _paneRoot is null)
        {
            return;
        }

        if (PaneDismissTriggers.HasFlag(SplitViewPaneDismissTriggers.PointerOutside) &&
            this.GetVisualRoot() is InputElement root)
        {
            _pointerRoot = root;
            root.AddHandler(PointerPressedEvent, HandleOutsidePressed, RoutingStrategies.Tunnel, true);
            root.AddHandler(PointerReleasedEvent, HandleOutsideReleased, RoutingStrategies.Tunnel, true);
        }
        if (PaneDismissTriggers.HasFlag(SplitViewPaneDismissTriggers.Back) &&
            this.GetOwningTopLevel() is { } topLevel)
        {
            _backRoot = topLevel;
            topLevel.BackRequested += HandleBackRequested;
        }
    }

    private void ClearDismissSubscription()
    {
        ClearPointerPress();
        if (_pointerRoot is { } root)
        {
            root.RemoveHandler(PointerPressedEvent, HandleOutsidePressed);
            root.RemoveHandler(PointerReleasedEvent, HandleOutsideReleased);
            _pointerRoot = null;
        }
        if (_backRoot is { } topLevel)
        {
            topLevel.BackRequested -= HandleBackRequested;
            _backRoot = null;
        }
    }

    private void HandleBackRequested(object? sender, RoutedEventArgs e)
    {
        if (!e.Handled && IsOverlayOpen && ReferenceEquals(sender, _backRoot) &&
            PaneDismissTriggers.HasFlag(SplitViewPaneDismissTriggers.Back))
        {
            SetCurrentValue(IsPaneOpenProperty, false);
            e.Handled = true;
        }
    }

    private bool IsOutsidePane(PointerEventArgs e)
    {
        if (_pointerRoot is null || _paneRoot is null || !IsOverlayOpen ||
            !PaneDismissTriggers.HasFlag(SplitViewPaneDismissTriggers.PointerOutside) ||
            this.GetPointerHit(e) is not { } hit)
        {
            return false;
        }

        for (var current = hit; current is not null; current = current.GetVisualParent())
        {
            if (ReferenceEquals(current, _paneRoot) || current is PopupRoot or OverlayPopupHost)
            {
                return false;
            }
        }
        return true;
    }

    private void HandleOutsidePressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Pointer.IsPrimary && e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed)
        {
            ClearPointerPress();
            if (IsOutsidePane(e) && (e.Pointer.Captured ?? e.Source as IInputElement) is InputElement target)
            {
                _pressedPointer = e.Pointer;
                _pressTarget = target;
                target.PointerCaptureLost += HandleOutsideCaptureLost;
            }
        }
    }

    private void HandleOutsideReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!ReferenceEquals(_pressedPointer, e.Pointer))
        {
            return;
        }

        ClearPointerPress();
        if (e.InitialPressMouseButton == MouseButton.Left && IsOutsidePane(e))
        {
            SetCurrentValue(IsPaneOpenProperty, false);
            e.Handled = true;
        }
    }

    private void HandleOutsideCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (ReferenceEquals(_pressedPointer, e.Pointer))
        {
            ClearPointerPress();
        }
    }

    private void ClearPointerPress()
    {
        if (_pressTarget is { } target)
        {
            target.PointerCaptureLost -= HandleOutsideCaptureLost;
        }
        _pressedPointer = null;
        _pressTarget = null;
    }

    private void RestorePaneFocus()
    {
        if (_paneRoot is not { } pane || this.GetOwningTopLevel() is not { } root ||
            root.FocusManager.GetFocusedElement() is not Control focus || !pane.IsVisualAncestorOf(focus))
        {
            return;
        }

        if (DisplayMode is SplitViewDisplayMode.CompactOverlay or SplitViewDisplayMode.CompactInline &&
            CompactPaneLength > 0 && focus.TransformToVisual(pane) is { } transform)
        {
            var bounds = new Rect(focus.Bounds.Size).TransformToAABB(transform);
            if (IsHorizontal(PanePlacement)
                    ? bounds.Left < CompactPaneLength && bounds.Right > 0
                    : bounds.Top < CompactPaneLength && bounds.Bottom > 0)
            {
                return;
            }
        }

        if (_focusBeforeOpen?.TryGetTarget(out var previous) == true &&
            ReferenceEquals(previous.GetOwningTopLevel(), root) && !pane.IsVisualAncestorOf(previous) &&
            previous.IsEffectivelyVisible && previous.IsEffectivelyEnabled && previous.Focus())
        {
            return;
        }

        if (_contentPresenter is not null)
        {
            foreach (var visual in _contentPresenter.GetVisualDescendants())
            {
                if (visual is Control { Focusable: true, IsTabStop: true, IsEffectivelyEnabled: true,
                        IsEffectivelyVisible: true } target && target.Focus())
                {
                    return;
                }
            }
        }
        root.FocusManager.Focus(null);
    }

    private static bool IsHorizontal(SplitViewPanePlacement placement)
    {
        return placement is SplitViewPanePlacement.Left or SplitViewPanePlacement.Right;
    }

    private Thickness GetCompactOverlayInset()
    {
        if (DisplayMode != SplitViewDisplayMode.CompactOverlay)
        {
            return default;
        }

        var length = CompactPaneLength;
        return PanePlacement switch
        {
            SplitViewPanePlacement.Left => new Thickness(length, 0, 0, 0),
            SplitViewPanePlacement.Right => new Thickness(0, 0, length, 0),
            SplitViewPanePlacement.Top => new Thickness(0, length, 0, 0),
            SplitViewPanePlacement.Bottom => new Thickness(0, 0, 0, length),
            _ => throw new ArgumentOutOfRangeException(nameof(PanePlacement))
        };
    }

    private void UpdatePaneTransition()
    {
        var duration = IsPaneOpen ? PaneOpenMotionDuration : PaneCloseMotionDuration;
        if (!IsMotionEnabled || duration <= TimeSpan.Zero)
        {
            PaneTransitions = null;
            return;
        }

        if (PaneTransitions is [DoubleTransition transition])
        {
            transition.Duration = duration;
            transition.Easing   = PaneMotionEasing ?? new LinearEasing();
            return;
        }

        var axis = IsHorizontal(PanePlacement) ? WidthProperty : HeightProperty;
        PaneTransitions = [TransitionUtils.CreateTransition<DoubleTransition>(axis, duration, PaneMotionEasing)];
    }
}
