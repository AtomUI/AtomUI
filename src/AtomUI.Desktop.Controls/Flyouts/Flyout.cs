using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Animations;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls;

using PopupControl = Popup;
using AvaloniaPopup = Avalonia.Controls.Primitives.Popup;

/// <summary>
/// A flyout that shows <see cref="Content" /> in a <see cref="FlyoutPresenter" /> hosted by an AtomUI
/// <c>Popup</c>, which adds an anchor arrow, AtomUI placement with flipping, open and close motions and shadows.
/// </summary>
public class Flyout : PopupFlyoutBase, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PopupRootShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> PopupRootShadowProperty =
        PopupControl.PopupRootShadowProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="OverlayHostShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> OverlayHostShadowProperty =
        PopupControl.OverlayHostShadowProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        ArrowDecoratedBox.IsArrowVisibleProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="MarginToAnchor" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MarginToAnchorProperty =
        PopupControl.MarginToAnchorProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="RequestedPlacement" /> property.
    /// </summary>
    public static readonly StyledProperty<PlacementMode?> RequestedPlacementProperty =
        AvaloniaProperty.Register<Flyout, PlacementMode?>(nameof(RequestedPlacement));

    /// <summary>
    /// Identifies the <see cref="IsPointAtCenter" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPointAtCenterProperty =
        AvaloniaProperty.Register<Flyout, bool>(nameof(IsPointAtCenter));

    /// <summary>
    /// Identifies the <see cref="Content" /> property.
    /// </summary>
    public static readonly StyledProperty<object> ContentProperty =
        AvaloniaProperty.Register<Flyout, object>(nameof(Content));

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        PopupControl.OpenMotionProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        PopupControl.CloseMotionProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<Flyout>();

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        AvaloniaProperty.Register<Flyout, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay);

    /// <summary>
    /// Identifies the <see cref="IsLightDismissEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLightDismissEnabledProperty =
        AvaloniaPopup.IsLightDismissEnabledProperty.AddOwner<Flyout>();

    /// <summary>
    /// Shadow of the flyout while its popup is a native top-level window rather than the overlay layer, where
    /// <see cref="OverlayHostShadow" /> applies. While the flyout is shown, the value follows the PopupRootShadow
    /// token of <see cref="FlyoutHost" /> in the placement target's theme scope unless it is set explicitly.
    /// </summary>
    public BoxShadows PopupRootShadow
    {
        get => GetValue(PopupRootShadowProperty);
        set => SetValue(PopupRootShadowProperty, value);
    }

    /// <summary>
    /// Shadow of the flyout while its popup is shown in the overlay layer rather than as a native top-level
    /// window, where <see cref="PopupRootShadow" /> applies. While the flyout is shown, the value follows the
    /// OverlayHostShadow token of <see cref="FlyoutHost" /> in the placement target's theme scope unless it is
    /// set explicitly.
    /// </summary>
    public BoxShadows OverlayHostShadow
    {
        get => GetValue(OverlayHostShadowProperty);
        set => SetValue(OverlayHostShadowProperty, value);
    }

    /// <summary>
    /// Draws an arrow that points from the flyout to its placement target. The arrow is drawn only when the
    /// placement also supports one: <see cref="RequestedPlacement" />, or else
    /// <see cref="PopupFlyoutBase.Placement" />, together with the placement anchor and gravity.
    /// The default is <see langword="false" />.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Gap between the flyout and its placement target, in device-independent pixels. It applies to the AtomUI
    /// positioning that <see cref="RequestedPlacement" /> enables; the default is <c>0</c>.
    /// </summary>
    public double MarginToAnchor
    {
        get => GetValue(MarginToAnchorProperty);
        set => SetValue(MarginToAnchorProperty, value);
    }

    /// <summary>
    /// Requests AtomUI placement with an anchor gap, arrow and flip reporting. The popup projects the
    /// request over the native placement supplied by the flyout. Clearing the request restores that placement.
    /// </summary>
    public PlacementMode? RequestedPlacement
    {
        get => GetValue(RequestedPlacementProperty);
        set => SetValue(RequestedPlacementProperty, value);
    }

    /// <summary>
    /// Moves the flyout so that its arrow points at the center of the placement target. It has an effect only
    /// with the AtomUI positioning of <see cref="RequestedPlacement" /> and only while the arrow is drawn.
    /// </summary>
    public bool IsPointAtCenter
    {
        get => GetValue(IsPointAtCenterProperty);
        set => SetValue(IsPointAtCenterProperty, value);
    }

    /// <summary>
    /// The object the flyout displays. It is bound one-way to the presenter created by <see cref="CreatePresenter" />
    /// and is the XAML content property, so markup children of the flyout become its value.
    /// </summary>
    [Content]
    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>
    /// Motion played when the flyout opens. It is forwarded to the popup. Without an explicit value it falls
    /// back to the popover open motion, or to what <see cref="FlyoutHost" /> supplies when it hosts the flyout.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// Motion played when the flyout closes. It is forwarded to the popup and is played only while
    /// <see cref="IsMotionEnabled" /> is <see langword="true" />; without such a motion, hiding removes the
    /// flyout at once. Without an explicit value it falls back to the popover close motion, or to what
    /// <see cref="FlyoutHost" /> supplies when it hosts the flyout.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// Switches the open and close motions on or off. When it is <see langword="false" />, hiding the flyout
    /// removes it at once instead of starting <see cref="CloseMotion" />. The value is forwarded to the popup and
    /// to the presenter.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Duration used when the open and close motions are played. While the flyout is shown, the value follows
    /// the shared MotionDurationMid token in the placement target's theme scope unless it is set explicitly.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// The preferred host for the flyout. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }

    /// <summary>
    /// Closes the flyout when the user clicks or taps outside of it. The value is pushed to the popup when the
    /// flyout is shown and whenever it changes while the popup exists. The default is <see langword="true" />;
    /// <see cref="FlyoutStateHelper" /> sets it to <see langword="true" /> only when its trigger is Click.
    /// </summary>
    public bool IsLightDismissEnabled
    {
        get => GetValue(IsLightDismissEnabledProperty);
        set => SetValue(IsLightDismissEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<Flyout, bool> IsArrowVisibleEffectiveProperty =
        AvaloniaProperty.RegisterDirect<Flyout, bool>(nameof(IsArrowVisibleEffective),
            o => o.IsArrowVisibleEffective,
            (o, v) => o.IsArrowVisibleEffective = v);

    internal static readonly DirectProperty<Flyout, bool> IsPopupHorizontalFlippedProperty =
        AvaloniaProperty.RegisterDirect<Flyout, bool>(nameof(IsPopupHorizontalFlipped),
            o => o.IsPopupHorizontalFlipped,
            (o, v) => o.IsPopupHorizontalFlipped = v);

    internal static readonly DirectProperty<Flyout, bool> IsPopupVerticalFlippedProperty =
        AvaloniaProperty.RegisterDirect<Flyout, bool>(nameof(IsPopupVerticalFlipped),
            o => o.IsPopupVerticalFlipped,
            (o, v) => o.IsPopupVerticalFlipped = v);

    internal static readonly StyledProperty<ArrowPosition> ArrowPositionProperty =
        ArrowDecoratedBox.ArrowPositionProperty.AddOwner<Flyout>();

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        PopupControl.IsPopupPinnedOpenProperty.AddOwner<Flyout>();

    private bool _isArrowVisibleEffective;

    internal bool IsArrowVisibleEffective
    {
        get => _isArrowVisibleEffective;
        private set => SetAndRaise(IsArrowVisibleEffectiveProperty, ref _isArrowVisibleEffective, value);
    }

    private bool _isPopupHorizontalFlipped;

    internal bool IsPopupHorizontalFlipped
    {
        get => _isPopupHorizontalFlipped;
        private set => SetAndRaise(IsPopupHorizontalFlippedProperty, ref _isPopupHorizontalFlipped, value);
    }

    private bool _isPopupVerticalFlipped;

    internal bool IsPopupVerticalFlipped
    {
        get => _isPopupVerticalFlipped;
        private set => SetAndRaise(IsPopupVerticalFlippedProperty, ref _isPopupVerticalFlipped, value);
    }

    internal ArrowPosition ArrowPosition
    {
        get => GetValue(ArrowPositionProperty);
        set => SetValue(ArrowPositionProperty, value);
    }

    // Hosts sharing this flyout hand the configuration over at the next opening.
    internal IFlyoutConfigurationOwner? ConfigurationOwner { get; private set; }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 运行时字段

    private object? _pointerHorizontalOffsetTokenKey;

    private object? _pointerVerticalOffsetTokenKey;

    private CompositeDisposable? _globalResourceBindingDisposables;
    private OwnerTokenPropertyBindings? _resourceTokens;
    private Control? _resourcePlacementTarget;

    private IDisposable? _pointerHorizontalOffsetBinding;

    private IDisposable? _pointerVerticalOffsetBinding;

    private bool _hasPendingPinnedOpen;

    private PopupControl? _popupControl;
    private bool _showAtPointer;

    private CompositeDisposable? _defaultMotionValues;

    private (Control Target, IInputElement Element)? _clickOpenRequest;
    private IInputElement? _sessionOverlayInputPassThroughElement;

    #endregion

    #region 构造函数

    static Flyout()
    {
        IsArrowVisibleProperty.OverrideDefaultValue<Flyout>(false);
        IsLightDismissEnabledProperty.OverrideDefaultValue<Flyout>(true);
    }

    public Flyout()
    {
        this.SetPopupLazy(new Lazy<AvaloniaPopup>(CreatePopup));
    }

    #endregion

    #region 控件 API

    /// <summary>
    /// Cancels the opening while the flyout is in the pinned-open state and the popup cannot host a pinned popup
    /// at that moment, and holds the open request as pending.
    /// </summary>
    /// <remarks>
    /// A pending request keeps the placement token bindings of <see cref="ShowAtCore" /> until the popup opens or
    /// the pinned state is released. Overrides call the base method first; an opening that is already canceled
    /// is not held as pending.
    /// </remarks>
    protected override void OnOpening(CancelEventArgs args)
    {
        var session = _resourceTokens;
        base.OnOpening(args);
        // Replacing the flyout during Opening retires the session before the popup is visible.
        if (!ReferenceEquals(session, _resourceTokens))
        {
            args.Cancel = true;
        }

        if (!args.Cancel &&
            IsPopupPinnedOpen &&
            Popup is PopupControl popup &&
            !popup.CanOpenPinnedPopup())
        {
            _hasPendingPinnedOpen = true;
            args.Cancel = true;
        }

        if (!args.Cancel)
        {
            ApplyOverlayInputPassThrough(Popup);
        }
    }

    /// <summary>
    /// Hides the flyout. When a close motion applies, it only starts that motion and the flyout is removed when
    /// the motion ends.
    /// </summary>
    /// <param name="canCancel">
    /// With <see langword="true" /> the hide is refused while the flyout is pinned open
    /// (<c>IsPopupPinnedOpen</c>). With <see langword="false" /> the popup host is closed first and the flyout
    /// is removed without a close motion.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the hide was accepted, including when the close motion was only started.
    /// <see langword="false" /> when the hide was refused or when the base implementation did not hide the
    /// flyout.
    /// </returns>
    protected override bool HideCore(bool canCancel = true)
    {
        if (!canCancel && _popupControl is { IsHostOpen: true } physicalPopup)
        {
            // Base teardown clears placement and parent immediately. Retire the
            // physical host first; a false IsOpen may still own a leaving host.
            physicalPopup.CloseForLifecycle();
        }

        if (canCancel && IsPopupPinnedOpen)
        {
            return false;
        }

        if (canCancel && _popupControl is { } popup &&
            (popup.IsPlayingCloseMotion || IsMotionEnabled && CloseMotion is not null && popup.IsOpen))
        {
            popup.IsOpen = false;
            return true;
        }

        var closed = base.HideCore(canCancel);
        // PopupFlyoutBase clears Target after Closed returns. A synchronous ShowAt in that event
        // already owns a new placement session and its target must survive the older close.
        if (closed && IsOpen && Target is null)
        {
            Target = _resourcePlacementTarget;
        }
        return closed;
    }

    /// <summary>
    /// Shows the flyout at <paramref name="placementTarget" />, or at the pointer position when
    /// <paramref name="showAtPointer" /> is <see langword="true" />, after the flyout's token bindings are attached
    /// to that target's theme scope.
    /// </summary>
    /// <param name="placementTarget">
    /// The control the flyout is placed at and whose theme scope supplies the flyout's token values.
    /// </param>
    /// <param name="showAtPointer">
    /// <see langword="true" /> to place the flyout at the pointer position instead of the control.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the flyout is open. <see langword="false" /> when the open was refused, for
    /// example because the flyout is already open at the same target or the opening was canceled.
    /// </returns>
    /// <remarks>
    /// A flyout that is open at another control is hidden without cancellation before it is shown at the new
    /// target. A flyout that is playing its close motion for the same target reopens instead. The token bindings
    /// of the placement session are acquired here; they are released when the open is refused without a pending
    /// pinned open, and on close.
    /// </remarks>
    protected override bool ShowAtCore(Control placementTarget, bool showAtPointer = false)
    {
        ArgumentNullException.ThrowIfNull(placementTarget);
        IInputElement? clickAnchor = null;
        if (_clickOpenRequest is { } request && ReferenceEquals(request.Target, placementTarget))
        {
            clickAnchor = request.Element;
            _clickOpenRequest = null;
        }

        if (IsOpen && !ReferenceEquals(Target, placementTarget))
        {
            // Retire the old session before acquiring the new target's bindings; its OnClosed
            // cleanup must not dispose resources belonging to the next positioning session.
            _ = HideCore(canCancel: false);
        }
        try
        {
            EnsurePlacementTokenBindings(placementTarget);
            if (clickAnchor is not null)
            {
                _sessionOverlayInputPassThroughElement = clickAnchor;
            }
            if (Popup is PopupControl popup)
            {
                if (!IsOpen)
                {
                    _showAtPointer = showAtPointer;
                    ApplyPopupPlacement(popup);
                }
                popup.SetCurrentValue(PopupControl.IsPopupPinnedOpenProperty, IsPopupPinnedOpen);
                ApplyLightDismissConfiguration(popup);
                if (IsOpen && popup.IsPlayingCloseMotion && ReferenceEquals(popup.PlacementTarget, placementTarget))
                {
                    popup.CancelCloseAnimation();
                    return true;
                }
            }
            return base.ShowAtCore(placementTarget, showAtPointer);
        }
        finally
        {
            if (!IsOpen && !_hasPendingPinnedOpen)
            {
                // Opening can be cancelled after the parent and target have been assigned.
                // A closed flyout never reaches the normal HideCore cleanup in that case.
                if (ReferenceEquals(Target, placementTarget))
                {
                    Popup.PlacementTarget = null;
                    Popup.SetPopupParent(null);
                    Target = null;
                    this.ClearDefaultPlacementTarget();
                }
                ReleasePlacementSession();
            }
        }
    }

    /// <summary>
    /// Releases the closed session's input anchor and placement bindings before raising the Closed event.
    /// </summary>
    protected override void OnClosed()
    {
        ReleasePlacementSession();
        base.OnClosed();
    }

    /// <summary>
    /// Creates the <see cref="FlyoutPresenter" /> hosted by the popup. It carries the popup root semantic part
    /// class and is bound one-way to the flyout's <see cref="Content" />, <see cref="IsMotionEnabled" />,
    /// effective arrow visibility and arrow position.
    /// </summary>
    protected override Control CreatePresenter()
    {
        var presenter = new FlyoutPresenter();
        presenter.Classes.Add(FlyoutHostSemanticParts.PopupRootClass);
        // The flyout creates its presenter outside a ControlTemplate. Both share the popup lifetime.
        presenter[!FlyoutPresenter.ContentProperty]         = this[!ContentProperty];
        presenter[!FlyoutPresenter.IsMotionEnabledProperty] = this[!IsMotionEnabledProperty];
        presenter[!FlyoutPresenter.IsArrowVisibleProperty]     = this[!IsArrowVisibleEffectiveProperty];
        presenter[!FlyoutPresenter.ArrowPositionProperty]   = this[!ArrowPositionProperty];
        ConfigureShowArrowEffective();
        ConfigureArrowPosition();
        return presenter;
    }

    /// <summary>
    /// Keeps the popup and the arrow in step with property changes: it pushes the light dismiss setting to the
    /// popup, updates the effective arrow visibility and the arrow position, and, when
    /// <see cref="RequestedPlacement" /> changes, re-evaluates the
    /// pointer offset bindings. Overrides call the base method to keep this in place.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPopupPinnedOpenProperty &&
            !change.GetNewValue<bool>())
        {
            CancelPendingPinnedOpen();
        }

        if ((change.Property == IsPopupPinnedOpenProperty ||
             change.Property == IsLightDismissEnabledProperty) &&
            _popupControl is { } popup)
        {
            ApplyLightDismissConfiguration(popup);
        }

        if (change.Property == OverlayInputPassThroughElementProperty &&
            _sessionOverlayInputPassThroughElement is not null && _popupControl is not null)
        {
            ApplyOverlayInputPassThrough(_popupControl);
        }

        if (change.Property == IsArrowVisibleProperty ||
            change.Property == PlacementProperty ||
            change.Property == RequestedPlacementProperty ||
            change.Property == PlacementAnchorProperty ||
            change.Property == PlacementGravityProperty)
        {
            ConfigureShowArrowEffective();
        }

        if (change.Property == PlacementProperty ||
            change.Property == RequestedPlacementProperty ||
            change.Property == PlacementAnchorProperty ||
            change.Property == PlacementGravityProperty ||
            change.Property == IsPopupHorizontalFlippedProperty ||
            change.Property == IsPopupVerticalFlippedProperty)
        {
            ConfigureArrowPosition();
        }

        if (change.Property == RequestedPlacementProperty)
        {
            UpdatePointerOffsetTokenBindings();
        }
        if ((change.Property == PlacementProperty || change.Property == RequestedPlacementProperty) &&
            _popupControl is { } placementPopup)
        {
            ApplyPopupPlacement(placementPopup);
        }
        if (change.Property == CustomPopupPlacementCallbackProperty && _popupControl is { } callbackPopup)
        {
            callbackPopup.CustomPopupPlacementCallback = CustomPopupPlacementCallback;
        }
    }

    /// <summary>
    /// Updates the effective arrow visibility, which is <see langword="true" /> only while
    /// <see cref="IsArrowVisible" /> is <see langword="true" /> and <see cref="RequestedPlacement" />, or else
    /// <see cref="PopupFlyoutBase.Placement" />, supports an arrow for the placement anchor and gravity. The
    /// result is bound to the presenter. Derived flyouts call it when they change one of these inputs themselves.
    /// </summary>
    protected void ConfigureShowArrowEffective()
    {
        if (!IsArrowVisible)
        {
            SetCurrentValue(IsArrowVisibleEffectiveProperty, false);
        }
        else
        {
            var placement = RequestedPlacement ?? Placement;
            SetCurrentValue(IsArrowVisibleEffectiveProperty, PopupUtils.CanEnabledArrow(placement, PlacementAnchor, PlacementGravity));
        }
    }

    /// <summary>
    /// Updates the side of the presenter that carries the arrow, derived from <see cref="RequestedPlacement" />,
    /// or else <see cref="PopupFlyoutBase.Placement" />, the placement anchor and gravity, and mirrored when the
    /// popup reports a horizontal or vertical flip. A placement without an arrow position leaves the value
    /// unchanged. The result is bound to the presenter. Derived flyouts call it when they change one of these
    /// inputs themselves.
    /// </summary>
    protected void ConfigureArrowPosition()
    {
        var placement     = RequestedPlacement ?? Placement;
        var arrowPosition = PopupUtils.CalculateArrowPosition(placement, PlacementAnchor, PlacementGravity);
        if (arrowPosition.HasValue)
        {
            arrowPosition = ArrowPositionUtils.FlipArrowPosition(arrowPosition.Value, IsPopupHorizontalFlipped, IsPopupVerticalFlipped);
            SetCurrentValue(ArrowPositionProperty, arrowPosition);
        }
    }

    /// <summary>
    /// Binds <see cref="PopupFlyoutBase.HorizontalOffsetProperty" /> and
    /// <see cref="PopupFlyoutBase.VerticalOffsetProperty" /> to the given resource keys only while
    /// <see cref="RequestedPlacement" /> is <see cref="PlacementMode.Pointer" />.
    /// FlyoutHost Own token keys are normalized to that control identity; Shared, custom and already-typed keys
    /// retain their meaning in the placement target's resource scope.
    /// For non-pointer placements the offsets stay at their default values so edge-aligned placements (for
    /// example <c>BottomEdgeAlignedRight</c>) are not shifted off anchor.
    /// </summary>
    protected void BindPointerPlacementOffsets(object horizontalOffsetTokenKey, object verticalOffsetTokenKey)
    {
        _pointerHorizontalOffsetTokenKey = horizontalOffsetTokenKey;
        _pointerVerticalOffsetTokenKey   = verticalOffsetTokenKey;
        UpdatePointerOffsetTokenBindings();
    }

    #endregion

    #region 内部协作 API

    internal virtual (object PopupRoot, object OverlayHost) GetPopupShadowTokenResourceKeys() =>
        (ControlTokenResourceKey.Own(typeof(FlyoutHost), FlyoutHostTokenKey.PopupRootShadow),
         ControlTokenResourceKey.Own(typeof(FlyoutHost), FlyoutHostTokenKey.OverlayHostShadow));

    /// <summary>
    /// Returns the popover open motion. The flyout installs it as the default <see cref="OpenMotion" />, below a
    /// value set directly on the property, when it creates its popup and no host has taken over the configuration of
    /// the popup. Derived flyouts override it to start with another motion; they need not call the base
    /// implementation.
    /// </summary>
    internal virtual AbstractMotion GetDefaultOpenMotion() => PopupMotionDefaults.PopoverOpen;

    /// <summary>
    /// Returns the popover close motion. The flyout installs it as the default <see cref="CloseMotion" />, below a
    /// value set directly on the property, when it creates its popup and no host has taken over the configuration of
    /// the popup. Derived flyouts override it to start with another motion; they need not call the base
    /// implementation.
    /// </summary>
    internal virtual AbstractMotion GetDefaultCloseMotion() => PopupMotionDefaults.PopoverClose;

    internal virtual MotionSlot OpenMotionSlot => MotionSlot.PopoverOpen;
    internal virtual MotionSlot CloseMotionSlot => MotionSlot.PopoverClose;

    internal void ShowAt(Control placementTarget, IInputElement overlayInputPassThroughElement)
    {
        // ShowAt dispatches through the overridable ShowAtCore. Keep the click request scoped to that call.
        var previous = _clickOpenRequest;
        _clickOpenRequest = (placementTarget, overlayInputPassThroughElement);
        try
        {
            ShowAt(placementTarget);
        }
        finally
        {
            _clickOpenRequest = previous;
        }
    }

    private protected void BindItemsPresenter(ItemsControl presenter, ItemCollection items,
                                              AvaloniaProperty itemTemplate, CompositeDisposable bindings)
    {
        // The popup creates the presenter outside a template. Its owner releases these one-way
        // bindings and the collection adapter together on replacement, retaining them across reopens.
        bindings.Add(new FlyoutItemThemeScope(presenter));
        bindings.Add(FlyoutItemsSource.Attach(presenter, items));
        bindings.Add(BindUtils.RelayBind(this, itemTemplate, presenter, ItemsControl.ItemTemplateProperty));
        bindings.Add(BindUtils.RelayBind(this, ItemsControl.ItemContainerThemeProperty, presenter));
        bindings.Add(BindUtils.RelayBind(this, IsArrowVisibleEffectiveProperty, presenter, IsArrowVisibleProperty));
        bindings.Add(BindUtils.RelayBind(this, IsMotionEnabledProperty, presenter));
        bindings.Add(BindUtils.RelayBind(this, ArrowPositionProperty, presenter));
        bindings.Add(BindUtils.RelayBind(this, IsPopupPinnedOpenProperty, presenter));
        ConfigureShowArrowEffective();
        ConfigureArrowPosition();
    }

    private protected void ApplyPresenterTheme(ControlTheme? theme)
    {
        // The popup owns a reusable presenter outside the template. Keep a closed flyout lazy
        // and release our local override when the caller returns to implicit theme lookup.
        if (_popupControl?.Child is { } presenter)
        {
            if (theme is null)
            {
                presenter.ClearValue(StyledElement.ThemeProperty);
            }
            else
            {
                presenter.Theme = theme;
            }
        }
    }

    internal void CloseForLifecycle()
    {
        var session = _resourceTokens;
        if (_popupControl is { IsHostOpen: true } physicalPopup)
        {
            physicalPopup.CloseForLifecycle();
        }

        // Closing the physical host may synchronously close or replace this session.
        if (!ReferenceEquals(session, _resourceTokens))
        {
            return;
        }

        if (IsOpen)
        {
            HideCore(canCancel: false);
        }
        else
        {
            CancelPendingPinnedOpen();
            ReleasePlacementSession();
        }
    }

    internal void SetConfigurationOwner(IFlyoutConfigurationOwner? owner)
    {
        if (ReferenceEquals(ConfigurationOwner, owner))
        {
            return;
        }
        ConfigurationOwner = owner;
        ConfigureDefaultMotionValues();
    }

    internal void ClearConfigurationOwner(IFlyoutConfigurationOwner owner)
    {
        if (ReferenceEquals(ConfigurationOwner, owner))
        {
            if (_popupControl?.IsHostOpen != true)
            {
                this.ClearDefaultPlacementTarget();
                _popupControl?.ReleaseDetachedContentCompositionCaches();
            }
            SetConfigurationOwner(null);
        }
    }

    #endregion

    #region 内部实现

    private void EnsurePlacementTokenBindings(Control context)
    {
        if (ReferenceEquals(_resourcePlacementTarget, context))
        {
            return;
        }

        ReleasePlacementSession();
        // The Flyout is non-visual. Its values follow the runtime placement target's theme scope.
        var tokens = new OwnerTokenPropertyBindings(context, 5, BindingPriority.Template);
        var bindings = new CompositeDisposable(3);
        _resourceTokens = tokens;
        _resourcePlacementTarget = context;
        _globalResourceBindingDisposables = bindings;
        try
        {
            var (popupRootKey, overlayHostKey) = GetPopupShadowTokenResourceKeys();
            var popupRoot = tokens.Observe(0, popupRootKey);
            var overlayHost = Equals(popupRootKey, overlayHostKey) ? popupRoot : tokens.Observe(1, overlayHostKey);
            bindings.Add(Bind(PopupRootShadowProperty, popupRoot, BindingPriority.Template));
            bindings.Add(Bind(OverlayHostShadowProperty, overlayHost, BindingPriority.Template));
            bindings.Add(Bind(MotionDurationProperty,
                tokens.Observe(2, ControlTokenResourceKey.Global(typeof(FlyoutHost), SharedTokenKey.MotionDurationMid)),
                BindingPriority.Template));
            context.ResourcesChanged += HandlePlacementTargetResourcesChanged;
            UpdatePointerOffsetTokenBindings();
            ConfigureDefaultMotionValues();
        }
        catch
        {
            ReleasePlacementSession();
            throw;
        }
    }

    private void ReleasePlacementSession()
    {
        if (_sessionOverlayInputPassThroughElement is not null)
        {
            _sessionOverlayInputPassThroughElement = null;
            if (_popupControl is { } popup)
            {
                ApplyOverlayInputPassThrough(popup);
            }
        }

        if (_resourcePlacementTarget is { } target)
        {
            target.ResourcesChanged -= HandlePlacementTargetResourcesChanged;
        }
        _pointerHorizontalOffsetBinding?.Dispose();
        _pointerVerticalOffsetBinding?.Dispose();
        _pointerHorizontalOffsetBinding = null;
        _pointerVerticalOffsetBinding   = null;

        _globalResourceBindingDisposables?.Dispose();
        _globalResourceBindingDisposables = null;
        _resourceTokens?.Dispose();
        _resourceTokens = null;
        _resourcePlacementTarget = null;
    }

    private void HandlePlacementTargetResourcesChanged(object? sender, ResourcesChangedEventArgs e)
    {
        if (sender is StyledElement owner && ThemeScope.ResolveContext(owner) is { } scope &&
            scope.LastPublish.Previous is { } previous && previous.Variant != scope.Snapshot.Variant)
        {
            ConfigureDefaultMotionValues();
        }
        // PopupFlyoutBase sets the placement target as the popup's logical parent without adding it to LogicalChildren.
        // Resource lookup follows that parent, but the popup needs the placement session to relay change notifications.
        if (_popupControl is { } popup && ReferenceEquals(popup.Parent, sender))
        {
            ((IResourceHost)popup).NotifyHostedResourcesChanged(e);
        }
    }

    private void ApplyPopupPlacement(PopupControl popup)
    {
        // PopupFlyoutBase supplies an implicit pointer placement for context requests.
        // An explicit AtomUI placement takes precedence for this flyout.
        popup.Placement = RequestedPlacement ?? (_showAtPointer ? PlacementMode.Pointer : Placement);
        popup.PlacementStrategy = RequestedPlacement.HasValue
            ? PopupPlacementStrategy.Enhanced
            : PopupPlacementStrategy.Native;
    }

    private Popup CreatePopup()
    {
        var popup = new PopupControl
        {
            WindowManagerAddShadowHint = false,
        };
        _popupControl = popup;
        // This non-visual Flyout has no ControlTheme; install independently
        // created defaults at Style priority before forwarding configuration.
        ConfigureDefaultMotionValues();

        // The non-visual flyout creates and owns this popup for its lifetime, outside any ControlTemplate.
        ApplyPopupPlacement(popup);
        if (this is MenuFlyout)
        {
            popup[!PopupControl.IsOverlayHeightConstrainedToAnchorProperty] = this[!MenuFlyout.IsScrollEnabledProperty];
        }
        else
        {
            popup.IsOverlayHeightConstrainedToAnchor = true;
        }
        popup[!PopupControl.PlacementAnchorProperty]        = this[!PlacementAnchorProperty];
        popup[!PopupControl.PlacementGravityProperty]       = this[!PlacementGravityProperty];
        popup[!PopupControl.PopupRootShadowProperty]        = this[!PopupRootShadowProperty];
        popup[!PopupControl.OverlayHostShadowProperty]      = this[!OverlayHostShadowProperty];
        popup[!PopupControl.MotionDurationProperty]         = this[!MotionDurationProperty];
        popup[!PopupControl.OpenMotionProperty]             = this[!OpenMotionProperty];
        popup[!PopupControl.CloseMotionProperty]            = this[!CloseMotionProperty];
        popup[!PopupControl.IsMotionEnabledProperty]        = this[!IsMotionEnabledProperty];
        popup[!PopupControl.MarginToAnchorProperty]         = this[!MarginToAnchorProperty];
        popup[!PopupControl.IsPointAtCenterProperty]        = this[!IsPointAtCenterProperty];
        popup[!PopupControl.IsPopupPinnedOpenProperty]      = this[!IsPopupPinnedOpenProperty];
        // This popup is created outside the control template, so no TemplateBinding can reach its owner.
        popup.Bind(PopupControl.ShouldUseOverlayLayerProperty,
            this.GetObservable(PopupHostModeProperty, PopupHostModeConverter.ShouldUseOverlayLayer));
        this[!IsPopupHorizontalFlippedProperty]             = popup[!PopupControl.IsHorizontalFlippedProperty];
        this[!IsPopupVerticalFlippedProperty]               = popup[!PopupControl.IsVerticalFlippedProperty];
        ApplyLightDismissConfiguration(popup);

        popup.Opened += HandlePopupOpened;
        popup.Opened += this.OnPopupOpened;
        popup.Closed += this.OnPopupClosed;
        popup.CloseRequested += HandlePopupClosing;
        popup.KeyUp += this.OnPlacementTargetOrPopupKeyUp;

        return popup;
    }

    private void ConfigureDefaultMotionValues()
    {
        var previous = _defaultMotionValues;
        _defaultMotionValues = null;
        previous?.Dispose();
        if (ConfigurationOwner is not null || _popupControl is null || _defaultMotionValues is not null)
        {
            return;
        }

        // Flyout is non-visual and has no ControlTheme. These Style-priority
        // defaults exist only while it owns configuration; a host takeover
        // disposes them before installing its one-way configuration relay.
        var bindings = new CompositeDisposable(2);
        _defaultMotionValues = bindings;
        try
        {
            var anchor = _resourcePlacementTarget;
            var opening = anchor is not null && ScopedMotionSelection.TryResolve(anchor, OpenMotionSlot, out var open)
                ? open : GetDefaultOpenMotion();
            bindings.Add(SetValue(OpenMotionProperty, opening, BindingPriority.Style)!);
            if (ReferenceEquals(_defaultMotionValues, bindings))
            {
                var closing = anchor is not null && ScopedMotionSelection.TryResolve(anchor, CloseMotionSlot, out var close)
                    ? close : GetDefaultCloseMotion();
                bindings.Add(SetValue(CloseMotionProperty, closing, BindingPriority.Style)!);
            }
        }
        catch
        {
            if (ReferenceEquals(_defaultMotionValues, bindings))
            {
                _defaultMotionValues = null;
            }
            bindings.Dispose();
            throw;
        }
    }

    private void HandlePopupClosing(object? sender, CancelEventArgs e)
    {
        if (!e.Cancel)
        {
            this.OnPopupClosing(sender, e);
        }
    }

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        _hasPendingPinnedOpen = false;
    }

    private void CancelPendingPinnedOpen()
    {
        if (!_hasPendingPinnedOpen)
        {
            return;
        }

        _hasPendingPinnedOpen = false;
        if (Popup is PopupControl popup)
        {
            popup.CloseForLifecycle();
            popup.PlacementTarget = null;
            popup.SetPopupParent(null);
        }
        Target = null;
        ReleasePlacementSession();
    }

    private void ApplyLightDismissConfiguration(PopupControl popup)
    {
        popup.SetCurrentValue(
            AvaloniaPopup.IsLightDismissEnabledProperty,
            IsLightDismissEnabled);
        ApplyOverlayInputPassThrough(popup);
    }

    private void ApplyOverlayInputPassThrough(AvaloniaPopup popup)
    {
        // PopupFlyoutBase copies the public value before Opening; the click anchor supplies the session default.
        popup.SetCurrentValue(AvaloniaPopup.OverlayInputPassThroughElementProperty,
            OverlayInputPassThroughElement ?? (IsLightDismissEnabled ? _sessionOverlayInputPassThroughElement : null));
    }

    private void UpdatePointerOffsetTokenBindings()
    {
        _pointerHorizontalOffsetBinding?.Dispose();
        _pointerVerticalOffsetBinding?.Dispose();
        _pointerHorizontalOffsetBinding = null;
        _pointerVerticalOffsetBinding   = null;

        if (_resourceTokens is not { } tokens)
        {
            return;
        }

        if (RequestedPlacement == PlacementMode.Pointer &&
            _pointerHorizontalOffsetTokenKey != null &&
            _pointerVerticalOffsetTokenKey != null)
        {
            // Pointer offsets are configured on this non-visual Flyout, so AXAML cannot bind them to
            // the runtime placement target. The open-session bindings are released on close / detach.
            var horizontalKey = _pointerHorizontalOffsetTokenKey is FlyoutHostTokenKey horizontalToken
                ? ControlTokenResourceKey.Own(typeof(FlyoutHost), horizontalToken) : _pointerHorizontalOffsetTokenKey;
            var verticalKey = _pointerVerticalOffsetTokenKey is FlyoutHostTokenKey verticalToken
                ? ControlTokenResourceKey.Own(typeof(FlyoutHost), verticalToken) : _pointerVerticalOffsetTokenKey;
            _pointerHorizontalOffsetBinding = this.Bind(HorizontalOffsetProperty,
                tokens.Observe(3, horizontalKey), BindingPriority.Style);
            _pointerVerticalOffsetBinding = this.Bind(VerticalOffsetProperty,
                tokens.Observe(4, verticalKey), BindingPriority.Style);
        }
        else
        {
            tokens.ClearKey(3);
            tokens.ClearKey(4);
        }
    }

    #endregion
}
