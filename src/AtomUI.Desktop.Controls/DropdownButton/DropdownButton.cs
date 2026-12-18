using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using FlyoutControl = Flyout;

/// <summary>
/// A button that opens the <see cref="MenuFlyout" /> set as <see cref="DropdownFlyout" /> when the user
/// hovers over it, clicks it or focuses it, as selected by <see cref="TriggerType" />. Its placement,
/// arrow, motion and popup settings are forwarded to that flyout, and a click on one of its items raises
/// <see cref="MenuItemClicked" />.
/// </summary>
public partial class DropdownButton : Button, IFlyoutConfigurationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="DropdownFlyout" /> property.
    /// </summary>
    public static readonly StyledProperty<MenuFlyout?> DropdownFlyoutProperty =
        AvaloniaProperty.Register<DropdownButton, MenuFlyout?>(nameof(DropdownFlyout));

    /// <summary>
    /// Identifies the <see cref="TriggerType" /> property.
    /// </summary>
    public static readonly StyledProperty<FlyoutTriggerType> TriggerTypeProperty =
        FlyoutStateHelper.TriggerTypeProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        ArrowDecoratedBox.IsArrowVisibleProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="IsPointAtCenter" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPointAtCenterProperty =
        FlyoutControl.IsPointAtCenterProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<PlacementMode> PlacementProperty =
        Avalonia.Controls.Primitives.Popup.PlacementProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="PlacementAnchor" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupAnchor> PlacementAnchorProperty =
        Avalonia.Controls.Primitives.Popup.PlacementAnchorProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="PlacementGravity" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupGravity> PlacementGravityProperty =
        Avalonia.Controls.Primitives.Popup.PlacementGravityProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="MarginToAnchor" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MarginToAnchorProperty =
        Popup.MarginToAnchorProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="MouseEnterDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MouseEnterDelayProperty =
        FlyoutStateHelper.MouseEnterDelayProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="MouseLeaveDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MouseLeaveDelayProperty =
        FlyoutStateHelper.MouseLeaveDelayProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Identifies the <see cref="IsOpenIndicatorVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOpenIndicatorVisibleProperty =
        AvaloniaProperty.Register<DropdownButton, bool>(nameof(IsOpenIndicatorVisible), true);

    /// <summary>
    /// Identifies the <see cref="OpenIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> OpenIndicatorProperty =
        AvaloniaProperty.Register<DropdownButton, PathIcon?>(nameof(OpenIndicator));

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        AvaloniaProperty.Register<DropdownButton, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay);

    /// <summary>
    /// Identifies the <see cref="IsPopupMatchButtonWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupMatchButtonWidthProperty =
        AvaloniaProperty.Register<DropdownButton, bool>(nameof(IsPopupMatchButtonWidth));

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        FlyoutControl.IsPopupPinnedOpenProperty.AddOwner<DropdownButton>();

    /// <summary>
    /// Motion played when the dropdown flyout opens. The value is forwarded to the flyout. The theme sets it to
    /// <c>PopupMotionDefaults.DropdownOpen</c>; without a value the flyout falls back to the popover open motion.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// Motion played when the dropdown flyout closes. The value is forwarded to the flyout, which plays it only
    /// while <c>IsMotionEnabled</c> is <see langword="true" />. Without a close motion the flyout is removed at
    /// once. The theme sets it to <c>PopupMotionDefaults.DropdownClose</c>.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// Menu opened by this button, or <see langword="null" /> for no menu. When buttons share a menu,
    /// the trigger that opens it supplies its placement, arrow, motion and popup settings. Replacing the
    /// menu or detaching the owning button closes it and releases that configuration.
    /// </summary>
    public MenuFlyout? DropdownFlyout
    {
        get => GetValue(DropdownFlyoutProperty);
        set => SetValue(DropdownFlyoutProperty, value);
    }

    /// <summary>
    /// Opens the menu on click (the default), hover or focus. Click toggles the menu and enables light
    /// dismissal. Hover uses the enter and leave delays. Focus tracks the button and its open menu together.
    /// </summary>
    public FlyoutTriggerType TriggerType
    {
        get => GetValue(TriggerTypeProperty);
        set => SetValue(TriggerTypeProperty, value);
    }

    /// <summary>
    /// Draws an arrow on the flyout that points at the button. The value is forwarded to the flyout, which
    /// draws the arrow only when <see cref="Placement" />, <see cref="PlacementAnchor" /> and
    /// <see cref="PlacementGravity" /> allow one. The default is <see langword="false" />.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Moves the flyout so that its arrow points at the center of the button. The value is forwarded to the flyout
    /// and has an effect only while the flyout draws an arrow.
    /// </summary>
    public bool IsPointAtCenter
    {
        get => GetValue(IsPointAtCenterProperty);
        set => SetValue(IsPointAtCenterProperty, value);
    }

    /// <summary>
    /// The position of the flyout relative to the button. An explicit left or right placement names a physical
    /// edge. The default value is <see cref="PlacementMode.BottomEdgeAlignedLeft" /> and aligns to reading start.
    /// </summary>
    public PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set
        {
            // In RTL an explicit value equal to the default changes the physical edge without
            // changing the property value. In that case OnPropertyChanged does not run.
            var wasImplicit = FlowDirection == FlowDirection.RightToLeft && !IsSet(PlacementProperty) && Placement == value;
            SetValue(PlacementProperty, value);
            if (wasImplicit)
            {
                UpdatePopupPlacement();
            }
        }
    }

    /// <summary>
    /// The point on the button at which the flyout is anchored. The value is forwarded to the flyout.
    /// </summary>
    public PopupAnchor PlacementAnchor
    {
        get => GetValue(PlacementAnchorProperty);
        set => SetValue(PlacementAnchorProperty, value);
    }

    /// <summary>
    /// The direction in which the flyout extends from its anchor point on the button. The value is forwarded to the
    /// flyout.
    /// </summary>
    public PopupGravity PlacementGravity
    {
        get => GetValue(PlacementGravityProperty);
        set => SetValue(PlacementGravityProperty, value);
    }

    /// <summary>
    /// The gap between the flyout and the button, in device-independent pixels. The value is forwarded to
    /// the flyout. The theme supplies the <c>MarginToAnchor</c> token of the dropdown button; without it the
    /// value is <c>0</c>.
    /// </summary>
    public double MarginToAnchor
    {
        get => GetValue(MarginToAnchorProperty);
        set => SetValue(MarginToAnchorProperty, value);
    }

    /// <summary>
    /// The time, in milliseconds, that the pointer must rest on the button before the flyout opens. <c>0</c> opens
    /// the flyout at once. It takes effect with the hover trigger. The default is <c>200</c>.
    /// </summary>
    public int MouseEnterDelay
    {
        get => GetValue(MouseEnterDelayProperty);
        set => SetValue(MouseEnterDelayProperty, value);
    }

    /// <summary>
    /// The time, in milliseconds, between the pointer leaving the button and the flyout closing. <c>0</c> closes
    /// the flyout at once. It takes effect with the hover trigger. The default is <c>200</c>.
    /// </summary>
    public int MouseLeaveDelay
    {
        get => GetValue(MouseLeaveDelayProperty);
        set => SetValue(MouseLeaveDelayProperty, value);
    }

    /// <summary>
    /// Shows the <see cref="OpenIndicator" /> on the button by default. Set this to <see langword="false" />
    /// to hide it and reclaim its space without changing <see cref="IsArrowVisible" />.
    /// </summary>
    public bool IsOpenIndicatorVisible
    {
        get => GetValue(IsOpenIndicatorVisibleProperty);
        set => SetValue(IsOpenIndicatorVisibleProperty, value);
    }

    /// <summary>
    /// Icon at the trailing edge of the button. The theme supplies a separate <c>DownOutlined</c> for
    /// each button. Clearing a local icon restores that default. <see cref="IsOpenIndicatorVisible" />
    /// controls visibility independently of the popup arrow.
    /// </summary>
    public PathIcon? OpenIndicator
    {
        get => GetValue(OpenIndicatorProperty);
        set => SetValue(OpenIndicatorProperty, value);
    }

    /// <summary>
    /// The preferred host for the menu flyout. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }

    /// <summary>
    /// Uses the current button width as a lower bound for the open menu, subject to layout constraints.
    /// A wider menu keeps its natural width. The default is <see langword="false" />.
    /// </summary>
    public bool IsPopupMatchButtonWidth
    {
        get => GetValue(IsPopupMatchButtonWidthProperty);
        set => SetValue(IsPopupMatchButtonWidthProperty, value);
    }

    /// <summary>
    /// Keeps the dropdown flyout open. While it is <see langword="true" />, the flyout ignores light-dismiss close
    /// requests, and setting it while the button is attached opens the flyout without delay. Setting it to
    /// <see langword="false" /> cancels an open that is still queued. The Gallery uses it to keep the
    /// <c>popup.*</c> semantic parts of a preview highlighted.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="MenuItemClicked" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<FlyoutMenuItemClickedEventArgs> MenuItemClickedEvent =
        RoutedEvent.Register<DropdownButton, FlyoutMenuItemClickedEventArgs>(
            nameof(MenuItemClicked),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when an item of the dropdown flyout is clicked. The event bubbles up from the button, and
    /// <see cref="FlyoutMenuItemClickedEventArgs.Item" /> holds the clicked item.
    /// </summary>
    public event EventHandler<FlyoutMenuItemClickedEventArgs>? MenuItemClicked
    {
        add => AddHandler(MenuItemClickedEvent, value);
        remove => RemoveHandler(MenuItemClickedEvent, value);
    }

    #endregion

    #region 内部属性定义

    private static readonly DirectProperty<DropdownButton, PlacementMode?> PopupPlacementProperty =
        AvaloniaProperty.RegisterDirect<DropdownButton, PlacementMode?>(nameof(PopupPlacement), button => button.PopupPlacement);

    private PlacementMode? _popupPlacement;

    private PlacementMode? PopupPlacement => _popupPlacement;

    #endregion

    private static readonly (AvaloniaProperty Source, AvaloniaProperty Target)[] FlyoutPropertyBindings =
    [
        (OpenMotionProperty, FlyoutControl.OpenMotionProperty),
        (CloseMotionProperty, FlyoutControl.CloseMotionProperty),
        (PopupPlacementProperty, FlyoutControl.RequestedPlacementProperty),
        (PlacementAnchorProperty, FlyoutControl.PlacementAnchorProperty),
        (PlacementGravityProperty, FlyoutControl.PlacementGravityProperty),
        (IsArrowVisibleProperty, FlyoutControl.IsArrowVisibleProperty),
        (IsPointAtCenterProperty, FlyoutControl.IsPointAtCenterProperty),
        (MarginToAnchorProperty, FlyoutControl.MarginToAnchorProperty),
        (IsMotionEnabledProperty, FlyoutControl.IsMotionEnabledProperty),
        (PopupHostModeProperty, MenuFlyout.PopupHostModeProperty),
        (IsPopupPinnedOpenProperty, FlyoutControl.IsPopupPinnedOpenProperty)
    ];

    private readonly FlyoutStateHelper _flyoutStateHelper;
    private CompositeDisposable? _flyoutBindingDisposables;
    private CompositeDisposable? _pinnedVisibility;
    private int _pinnedOpenGeneration;
    private MenuFlyout? _registeredDropdownFlyout;

    static DropdownButton()
    {
        PlacementProperty.OverrideDefaultValue<DropdownButton>(PlacementMode.BottomEdgeAlignedLeft);
        IsArrowVisibleProperty.OverrideDefaultValue<DropdownButton>(false);
    }

    /// <summary>
    /// Creates a trigger whose menu and delays can be configured before attachment.
    /// </summary>
    public DropdownButton()
    {
        _flyoutStateHelper = new FlyoutStateHelper(this)
        {
            AnchorTarget = this
        };
        // The trigger helper is owned by this button outside the template and survives re-templating.
        _flyoutStateHelper.FlyoutAboutToShow += HandleFlyoutAboutToShow;
        _flyoutStateHelper[!FlyoutStateHelper.FlyoutProperty]          = this[!DropdownFlyoutProperty];
        _flyoutStateHelper[!FlyoutStateHelper.MouseEnterDelayProperty] = this[!MouseEnterDelayProperty];
        _flyoutStateHelper[!FlyoutStateHelper.MouseLeaveDelayProperty] = this[!MouseLeaveDelayProperty];
        _flyoutStateHelper[!FlyoutStateHelper.TriggerTypeProperty]     = this[!TriggerTypeProperty];
    }

    /// <summary>
    /// Called when the button is attached to the visual tree. It hands the attachment to the flyout state helper
    /// that drives the trigger and registers <see cref="DropdownFlyout" />. Call the base member first; an
    /// override that skips this method leaves the flyout unregistered and no trigger active.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _flyoutStateHelper.NotifyAttachedToVisualTree();
        RegisterDropdownFlyout();
        UpdatePinnedOpenTracking();
    }

    /// <summary>
    /// Called when the button is detached from the visual tree. It hands the detachment to the flyout state helper
    /// and unregisters the current <see cref="DropdownFlyout" />, which closes the flyout and removes its bindings
    /// to this button. Call the base member first.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        StopPinnedOpenTracking();
        _flyoutStateHelper.NotifyDetachedFromVisualTree();
        UnregisterDropdownFlyout(_registeredDropdownFlyout);
    }

    /// <summary>
    /// Updates the active menu when the trigger, placement or width constraint changes.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PlacementProperty || change.Property == FlowDirectionProperty)
        {
            UpdatePopupPlacement();
        }
        else if (change.Property == DropdownFlyoutProperty)
        {
            UnregisterDropdownFlyout(change.GetOldValue<MenuFlyout?>());
            if (this.IsAttachedToVisualTree())
            {
                RegisterDropdownFlyout();
                UpdatePinnedOpenTracking();
            }
        }
        else if (change.Property == IsPopupPinnedOpenProperty && this.IsAttachedToVisualTree())
        {
            UpdatePinnedOpenTracking();
        }
        else if (change.Property == IsEffectivelyEnabledProperty && _pinnedVisibility is not null)
        {
            RequestPinnedOpen(IsEffectivelyVisible);
        }
        else if (change.Property == IsPopupMatchButtonWidthProperty ||
                 (change.Property == BoundsProperty && IsPopupMatchButtonWidth &&
                  change.GetOldValue<Rect>().Width != change.GetNewValue<Rect>().Width))
        {
            if (_registeredDropdownFlyout is { IsOpen: true } flyout && ReferenceEquals(flyout.Target, this))
            {
                flyout.Popup.Child?.InvalidateMeasure();
            }
        }
    }

    #region 实现 IFlyoutConfigurationOwner 接口

    void IFlyoutConfigurationOwner.ReleaseFlyoutConfiguration(FlyoutControl flyout)
    {
        UnregisterDropdownFlyout(flyout as MenuFlyout);
        if (!ReferenceEquals(flyout, DropdownFlyout) && this.IsAttachedToVisualTree())
        {
            RegisterDropdownFlyout();
        }
    }

    #endregion

    private void HandleFlyoutAboutToShow(object? sender, EventArgs e)
    {
        RegisterDropdownFlyout();
    }

    private void RegisterDropdownFlyout()
    {
        if (_flyoutBindingDisposables is not null ||
            DropdownFlyout is not { ConfigurationOwner: null } menuFlyout)
        {
            return;
        }

        var bindings = new CompositeDisposable(FlyoutPropertyBindings.Length);
        _registeredDropdownFlyout = menuFlyout;
        _flyoutBindingDisposables = bindings;
        try
        {
            menuFlyout.SetConfigurationOwner(this);
            if (bindings.IsDisposed)
            {
                return;
            }

            menuFlyout.MenuItemClicked += HandleMenuItemClicked;
            menuFlyout.Opening += HandleMenuFlyoutOpening;
            menuFlyout.Opened += HandleMenuFlyoutOpened;
            menuFlyout.Closed += HandleMenuFlyoutClosed;
            UpdatePopupPlacement();

            // The replaceable menu lives outside the template. A relay can synchronously replace it,
            // so stop acquiring bindings as soon as this registration is retired.
            foreach (var (source, target) in FlyoutPropertyBindings)
            {
                if (bindings.IsDisposed)
                {
                    return;
                }
                bindings.Add(BindUtils.RelayBind(this, source, menuFlyout, target));
            }
        }
        catch
        {
            if (ReferenceEquals(_flyoutBindingDisposables, bindings))
            {
                UnregisterDropdownFlyout(menuFlyout);
            }
            throw;
        }
    }

    private void UnregisterDropdownFlyout(MenuFlyout? menuFlyout)
    {
        if (menuFlyout is null || !ReferenceEquals(_registeredDropdownFlyout, menuFlyout))
        {
            return;
        }

        menuFlyout.MenuItemClicked -= HandleMenuItemClicked;
        menuFlyout.Opening -= HandleMenuFlyoutOpening;
        menuFlyout.Opened -= HandleMenuFlyoutOpened;
        menuFlyout.Closed -= HandleMenuFlyoutClosed;
        ++_pinnedOpenGeneration;
        _registeredDropdownFlyout = null;

        // Keep the configuration alive until the physical host closes. Closed can assign another
        // menu, which must wait for the old bindings to be released before it can register.
        try
        {
            SetCurrentValue(IsExternalPopupOpenProperty, false);
            menuFlyout.CloseForLifecycle();
        }
        finally
        {
            try
            {
                _flyoutBindingDisposables!.Dispose();
            }
            finally
            {
                _flyoutBindingDisposables = null;
                menuFlyout.ClearConfigurationOwner(this);
            }
        }
    }

    private void HandleMenuItemClicked(object? sender, FlyoutMenuItemClickedEventArgs args)
    {
        var eventArgs = new FlyoutMenuItemClickedEventArgs(MenuItemClickedEvent, args.Item);
        RaiseEvent(eventArgs);
    }

    private void HandleMenuFlyoutOpening(object? sender, EventArgs e)
    {
        UpdatePopupPlacement();
        // The same presenter can reopen at another anchor with identical layout constraints.
        _registeredDropdownFlyout?.Popup.Child?.InvalidateMeasure();
    }

    private void HandleMenuFlyoutOpened(object? sender, EventArgs e)
    {
        if (sender is MenuFlyout menuFlyout && ReferenceEquals(menuFlyout.Target, this))
        {
            SetCurrentValue(IsExternalPopupOpenProperty, true);
        }
    }

    private void HandleMenuFlyoutClosed(object? sender, EventArgs e)
    {
        // An earlier Closed handler may already have reopened the menu.
        if (sender is MenuFlyout flyout && ReferenceEquals(flyout, _registeredDropdownFlyout))
        {
            SetCurrentValue(IsExternalPopupOpenProperty, flyout.IsOpen && ReferenceEquals(flyout.Target, this));
        }
    }

    private void UpdatePopupPlacement()
    {
        // The popup mirrors requested alignment in RTL. Encode an explicit physical edge in its anchor coordinates.
        var placement = FlowDirection == FlowDirection.RightToLeft && IsSet(PlacementProperty)
            ? PlacementGeometry.MirrorPlacement(Placement)
            : Placement;
        SetAndRaise(PopupPlacementProperty, ref _popupPlacement, placement);
    }

    private void UpdatePinnedOpenTracking()
    {
        StopPinnedOpenTracking();
        if (IsPopupPinnedOpen && DropdownFlyout is not null)
        {
            // A hidden tab keeps its button mounted. The popup closes when the anchor becomes
            // invalid, but only the trigger can start a new session when the tab returns.
            _pinnedVisibility = new CompositeDisposable();
            this.TrackEffectiveVisibility(RequestPinnedOpen, _pinnedVisibility);
        }
    }

    private void StopPinnedOpenTracking()
    {
        ++_pinnedOpenGeneration;
        _pinnedVisibility?.Dispose();
        _pinnedVisibility = null;
    }

    private void RequestPinnedOpen(bool visible)
    {
        var generation = ++_pinnedOpenGeneration;
        if (!visible || !IsEffectivelyEnabled)
        {
            return;
        }

        var flyout = DropdownFlyout;
        Dispatcher.Post(() =>
        {
            if (generation == _pinnedOpenGeneration &&
                IsPopupPinnedOpen &&
                this.IsAttachedToVisualTree() &&
                ReferenceEquals(flyout, DropdownFlyout))
            {
                _flyoutStateHelper.ShowFlyout(immediately: true);
            }
        });
    }
}
