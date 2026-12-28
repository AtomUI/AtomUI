using System.ComponentModel;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Animations;
using AtomUI.Native;
using AtomUI.Reflection;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaPopup = Avalonia.Controls.Primitives.Popup;

// A Token-owner transparent container: popup content (drop-down options, popup frames) inherits the host's Token
// owner; the Popup's own visuals read PopupTokenResource explicitly.
/// <summary>
/// A popup with open and close motions, a shadow that follows its host kind, and anchor placement that reports
/// when it flips. The content is shown in its own window or in the overlay layer of the parent window, and
/// inherits the Token owner of the control that hosts it.
/// </summary>
[TokenOwnerTransparent]
public partial class Popup : AvaloniaPopup, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PopupRootShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> PopupRootShadowProperty =
        AvaloniaProperty.Register<Popup, BoxShadows>(nameof(PopupRootShadow));

    /// <summary>
    /// Identifies the <see cref="OverlayHostShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> OverlayHostShadowProperty =
        AvaloniaProperty.Register<Popup, BoxShadows>(nameof(OverlayHostShadow));

    /// <summary>
    /// Identifies the <see cref="SurfaceBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SurfaceBackgroundProperty =
        AvaloniaProperty.Register<Popup, IBrush?>(nameof(SurfaceBackground), defaultValue: null);

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<Popup>();

    /// <summary>
    /// Identifies the <see cref="IsHorizontalFlipped" /> property.
    /// </summary>
    public static readonly DirectProperty<Popup, bool> IsHorizontalFlippedProperty =
        AvaloniaProperty.RegisterDirect<Popup, bool>(nameof(IsHorizontalFlipped),
            o => o.IsHorizontalFlipped,
            (o, v) => o.IsHorizontalFlipped = v);

    /// <summary>
    /// Identifies the <see cref="IsVerticalFlipped" /> property.
    /// </summary>
    public static readonly DirectProperty<Popup, bool> IsVerticalFlippedProperty =
        AvaloniaProperty.RegisterDirect<Popup, bool>(nameof(IsVerticalFlipped),
            o => o.IsVerticalFlipped,
            (o, v) => o.IsVerticalFlipped = v);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Popup>();

    /// <summary>
    /// Identifies the <see cref="IsVisualFeedbackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<Popup>();

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        AvaloniaProperty.Register<Popup, AbstractMotion?>(nameof(OpenMotion));

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        AvaloniaProperty.Register<Popup, AbstractMotion?>(nameof(CloseMotion));

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public new static readonly StyledProperty<PlacementMode> PlacementProperty =
        AvaloniaProperty.Register<Popup, PlacementMode>(nameof(Placement), PlacementMode.Bottom);

    /// <summary>
    /// Identifies the <see cref="PlacementStrategy" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupPlacementStrategy> PlacementStrategyProperty =
        AvaloniaProperty.Register<Popup, PopupPlacementStrategy>(
            nameof(PlacementStrategy), PopupPlacementStrategy.Enhanced,
            validate: static strategy => Enum.IsDefined(strategy));

    /// <summary>
    /// Identifies the <see cref="MarginToAnchor" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MarginToAnchorProperty =
        AvaloniaProperty.Register<Popup, double>(nameof(MarginToAnchor));

    /// <summary>
    /// Identifies the <see cref="IsPointAtCenter" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPointAtCenterProperty =
        AvaloniaProperty.Register<Popup, bool>(nameof(IsPointAtCenter));

    /// <summary>
    /// Identifies the <see cref="CustomPlacementCallback" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomPlacementCallback?> CustomPlacementCallbackProperty =
        AvaloniaProperty.Register<Popup, CustomPlacementCallback?>(nameof(CustomPlacementCallback));

    /// <summary>
    /// Shadow painted around the frame of the popup surface while the popup is hosted in its own window; the
    /// overlay layer host uses <see cref="OverlayHostShadow" /> instead. The placement pass also takes its
    /// thickness into account when it offsets the popup from the placement target. The Popup theme supplies the
    /// Popup token value.
    /// </summary>
    public BoxShadows PopupRootShadow
    {
        get => GetValue(PopupRootShadowProperty);
        set => SetValue(PopupRootShadowProperty, value);
    }

    /// <summary>
    /// Shadow used in place of <see cref="PopupRootShadow" /> while the popup is hosted in the overlay layer of
    /// its parent window. It feeds the same frame painting and placement offset.
    /// </summary>
    public BoxShadows OverlayHostShadow
    {
        get => GetValue(OverlayHostShadowProperty);
        set => SetValue(OverlayHostShadowProperty, value);
    }

    /// <summary>
    /// Background that the frame of the popup surface paints as a rounded rectangle together with the shadow. The
    /// value is relayed to the shadow-aware container of the content. <see langword="null" />, the default, paints
    /// the surface transparent.
    /// </summary>
    public IBrush? SurfaceBackground
    {
        get => GetValue(SurfaceBackgroundProperty);
        set => SetValue(SurfaceBackgroundProperty, value);
    }

    /// <summary>
    /// Duration of the <see cref="OpenMotion" /> and the <see cref="CloseMotion" /> playback. The Popup theme
    /// supplies the Popup token value; clearing a local value falls back to it.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    private bool _isHorizontalFlipped;

    /// <summary>
    /// Whether the last placement pass showed the popup on the other side of its target along the X axis. It is
    /// updated before <see cref="PositionFlipped" /> is raised, and a centered popup reports
    /// <see langword="false" />.
    /// </summary>
    public bool IsHorizontalFlipped
    {
        get => _isHorizontalFlipped;
        private set => SetAndRaise(IsHorizontalFlippedProperty, ref _isHorizontalFlipped, value);
    }

    private bool _isVerticalFlipped;

    /// <summary>
    /// Whether the last placement pass showed the popup on the other side of its target along the Y axis. It is
    /// updated before <see cref="PositionFlipped" /> is raised, and a centered popup reports
    /// <see langword="false" />.
    /// </summary>
    public bool IsVerticalFlipped
    {
        get => _isVerticalFlipped;
        private set => SetAndRaise(IsVerticalFlippedProperty, ref _isVerticalFlipped, value);
    }

    /// <summary>
    /// Enables the playback of <see cref="OpenMotion" /> and <see cref="CloseMotion" />. Playback additionally
    /// requires <c>Motion.IsAnimationEnabled</c> for the motion target. Setting it to <see langword="false" />
    /// while a motion is in progress cancels the playback and completes a close that waits for its exit motion.
    /// The Popup theme supplies the Popup token value.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Switches interaction feedback. <see cref="Popup" /> has no interaction effect of its own and does not read
    /// this value; it only exposes the property. The default is <see langword="false" /> and the Popup theme sets no
    /// value.
    /// </summary>
    /// <remarks>
    /// Only extra visual effects are affected. Hover and focus cues remain available.
    /// </remarks>
    public bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    /// <summary>
    /// Motion played on the popup surface when the popup opens, or <see langword="null" /> to show it without an
    /// entry animation. It starts after the <c>Opened</c> event once the surface is ready, and plays for
    /// <see cref="MotionDuration" /> only while <see cref="IsMotionEnabled" /> is true. Owning controls set it in
    /// their ControlTheme, typically from <c>PopupMotionDefaults</c>.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// Motion played on the popup surface before the popup closes, or <see langword="null" /> to close without an
    /// exit animation. While it plays the close is put off; the popup closes once the motion has ended. It is
    /// skipped when the entry motion has not presented the popup yet or the placement target can no longer be
    /// located. Owning controls set it in their ControlTheme, typically from <c>PopupMotionDefaults</c>.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the requested placement relative to the target. The default is
    /// <see cref="PlacementMode.Bottom" />. The value stays unchanged when the popup flips.
    /// Use <see cref="PlacementMode.Custom" /> with <see cref="AvaloniaPopup.CustomPopupPlacementCallback" />
    /// to supply the positioning callback directly.
    /// </summary>
    public new PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Selects enhanced or native placement. The default is <see cref="PopupPlacementStrategy.Enhanced" />.
    /// Explicit custom placement uses the caller's callback with either strategy.
    /// </summary>
    public PopupPlacementStrategy PlacementStrategy
    {
        get => GetValue(PlacementStrategyProperty);
        set => SetValue(PlacementStrategyProperty, value);
    }

    /// <summary>
    /// Gap in device-independent pixels kept between the popup and its placement target. A centered popup ignores
    /// it. The default is <c>0</c>.
    /// </summary>
    public double MarginToAnchor
    {
        get => GetValue(MarginToAnchorProperty);
        set => SetValue(MarginToAnchorProperty, value);
    }

    /// <summary>
    /// Moves the popup so that its arrow points at the center of the placement target. It takes effect only when
    /// the content shows an arrow and the placement allows one; it is ignored for the <c>Pointer</c> and
    /// <c>Center</c> placements. The default is <see langword="false" />.
    /// </summary>
    public bool IsPointAtCenter
    {
        get => GetValue(IsPointAtCenterProperty);
        set => SetValue(IsPointAtCenterProperty, value);
    }

    /// <summary>
    /// Callback that lets the owner of the popup adjust the placement that was computed for
    /// <see cref="Placement" />. It runs after <see cref="PositionFlipped" /> was raised and also for a
    /// centered popup, which reports both flip values as <see langword="false" />. <see langword="null" />, the
    /// default, keeps the computed placement unchanged.
    /// </summary>
    public CustomPlacementCallback? CustomPlacementCallback
    {
        get => GetValue(CustomPlacementCallbackProperty);
        set => SetValue(CustomPlacementCallbackProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the placement pass of the popup completes, with the flip result for both axes, after
    /// <see cref="IsHorizontalFlipped" /> and <see cref="IsVerticalFlipped" /> were updated and before
    /// <see cref="CustomPlacementCallback" /> runs. A centered popup raises it with both values of
    /// <see cref="PopupFlippedEventArgs" /> set to <see langword="false" />.
    /// </summary>
    public event EventHandler<PopupFlippedEventArgs>? PositionFlipped;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<BoxShadows> FrameShadowProperty =
        AvaloniaProperty.Register<Popup, BoxShadows>(nameof(FrameShadow));

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        AvaloniaProperty.Register<Popup, bool>(nameof(IsPopupPinnedOpen));

    internal static readonly DirectProperty<Popup, bool> IsPlayingCloseMotionProperty =
        AvaloniaProperty.RegisterDirect<Popup, bool>(nameof(IsPlayingCloseMotion), popup => popup.IsPlayingCloseMotion);

    internal static readonly StyledProperty<Thickness> MotionMarginProperty =
        AvaloniaProperty.Register<Popup, Thickness>(nameof(MotionMargin));

    internal static readonly StyledProperty<Thickness> PlacementTargetGapProperty =
        AvaloniaProperty.Register<Popup, Thickness>(nameof(PlacementTargetGap));

    internal static readonly StyledProperty<Control?> VerticalPlacementFrameProperty =
        AvaloniaProperty.Register<Popup, Control?>(nameof(VerticalPlacementFrame));

    internal static readonly DirectProperty<Popup, double> HorizontalSlideProperty =
        AvaloniaProperty.RegisterDirect<Popup, double>(nameof(HorizontalSlide), popup => popup.HorizontalSlide);

    internal static readonly StyledProperty<bool> IsOverlayHeightConstrainedToAnchorProperty =
        AvaloniaProperty.Register<Popup, bool>(nameof(IsOverlayHeightConstrainedToAnchor));

    internal BoxShadows FrameShadow
    {
        get => GetValue(FrameShadowProperty);
        set => SetValue(FrameShadowProperty, value);
    }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    private PopupCloseState _closeMotionState;

    internal bool IsPlayingCloseMotion =>
        _closeMotionState is PopupCloseState.Pending or PopupCloseState.Playing or PopupCloseState.Completing;

    internal Thickness MotionMargin
    {
        get => GetValue(MotionMarginProperty);
        private set => SetCurrentValue(MotionMarginProperty, value);
    }

    internal Thickness PlacementTargetGap
    {
        get => GetValue(PlacementTargetGapProperty);
        set => SetValue(PlacementTargetGapProperty, value);
    }

    internal Control? VerticalPlacementFrame
    {
        get => GetValue(VerticalPlacementFrameProperty);
        set => SetValue(VerticalPlacementFrameProperty, value);
    }

    private double _horizontalSlide;

    /// <summary>
    /// Signed movement in DIPs from the flipped alignment to the constrained popup position.
    /// </summary>
    internal double HorizontalSlide
    {
        get => _horizontalSlide;
        private set => SetAndRaise(HorizontalSlideProperty, ref _horizontalSlide, value);
    }

    internal bool IsOverlayHeightConstrainedToAnchor
    {
        get => GetValue(IsOverlayHeightConstrainedToAnchorProperty);
        set => SetValue(IsOverlayHeightConstrainedToAnchorProperty, value);
    }

    /// <summary>
    /// Whether the open motion (including the wait for the first frame to be prepared) or the close motion is in
    /// progress.
    /// </summary>
    internal bool IsPlayingMotion => _isOpenMotionActive || IsPlayingCloseMotion;

    internal bool IsHostOpen => _hasRaisedOpened;

    #endregion

    #region 内部事件定义

    internal event EventHandler<CancelEventArgs>? CloseRequested;

    #endregion

    #region 运行时字段

    private bool _isOpenMotionActive;

    private bool _hasRaisedOpened;

    private bool _isLogicallyAttachedAtOpen;

    private long _motionVersion;

    private IDisposable? _entryPreparation;

    private Control? _motionTarget;

    private TopLevel? _openTopLevel;

    private Point? _pointerPlacementAnchor;

    // Active while an open session is placed against an anchor inside drawn window decorations.
    private DetachedTitleBarPopupSupport.AnchorRedirect? _decorationAnchor;

    private PopupLightDismissRegistration? _lightDismissRegistration;

    private ShadowsAwareContainer? _motionFrame;

    private RelativePoint? _activeDefaultOrigin;

    // Lets input pass through the shadow area of a popup hosted in its own window. It is attached and
    // released with each open session.
    private IPopupShadowHitTest? _shadowHitTest;

    // Keeps wheel events raised inside the popup from bubbling out and scrolling an ancestor ScrollViewer of
    // the placement target unintentionally.
    // The subscribed element is recorded so that the subscription made on open is removed again on close.
    private InputElement? _wheelGuardSubscribedOn;

    private int _lifecycleCloseDepth;

    private DispatcherOperation? _pendingPinnedOpen;

    private List<Visual>? _pinnedOpenTargetStateSubscriptions;

    private Control? _pinnedOpenTrackingTarget;

    private Control? _placementTransformTrackingTarget;

    private IDisposable? _placementTransformTracker;

    private ContentControl? _popupHost;

    private DispatcherOperation? _pendingDirectionPlacement;

    #endregion

    #region 构造函数

    static Popup()
    {
        // Avalonia reads its own non-virtual Placement when positioning the host. Only project
        // Custom onto that property. The caller's placement and bindings remain on this type.
        AvaloniaPopup.PlacementProperty.OverrideMetadata<Popup>(new StyledPropertyMetadata<PlacementMode>(
            coerce: static (owner, _) => ((Popup)owner).HostPlacement));
        CustomPopupPlacementCallbackProperty.OverrideMetadata<Popup>(new StyledPropertyMetadata<CustomPopupPlacementCallback?>(
            coerce: static (owner, value) => owner switch
            {
                Popup { IsEnhancedPlacementEnabled: true } popup => popup.HandleCustomPlacement,
                Popup { IsNativeOverlayPlacementEnabled: true } popup => popup.HandleNativeOverlayPlacement,
                _ => value
            }));
        // The base class attaches the new logical child before we transfer the host content.
        ChildProperty.Changed.AddClassHandler<Popup>(static (popup, change) => popup.HandleChildChanged(change));
        IsOpenProperty.OverrideMetadata<Popup>(
            new StyledPropertyMetadata<bool>(coerce: CoerceIsOpen));
        IsLightDismissEnabledProperty.OverrideMetadata<Popup>(
            new StyledPropertyMetadata<bool>(coerce: (sender, value) => value && !((Popup)sender).IsPopupPinnedOpen));
    }

    public Popup()
    {
        UpdateHostPlacement();
        this.AddClosingEventHandler(HandlePopupClosing);
        Opened += HandlePopupOpened;
        Closed += HandlePopupClosed;
    }

    #endregion

    #region 控件 API

    /// <summary>
    /// Called when a property of this popup changes. After the base implementation has run it brings placement,
    /// frame shadow, light dismiss, pinned-open state, motion playback and motion host size in step with the new
    /// value, and cancels a pending close when the popup opens again. When the templated parent is cleared it
    /// closes the popup and detaches the content that the discarded template created.
    /// Overrides must call the base implementation, otherwise the popup stops reacting to its own properties.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TemplatedParentProperty &&
            change.OldValue is AvaloniaObject previousOwner && change.NewValue is null)
        {
            ReleaseTemplateContent(previousOwner);
        }
        else if (change.Property == IsMotionEnabledProperty && !CanPlayMotion)
        {
            // Theme resources can change while Avalonia walks the owner's inheritance children.
            // Closing the host here can remove the popup from that very list.
            FinishMotion(closeImmediately: false);
        }
        else if (change.Property == IsOpenProperty)
        {
            // Avalonia opens from its IsOpen class handler, which runs after this override, so the redirect is
            // in place before the host is resolved.
            if (change.GetNewValue<bool>())
            {
                RedirectDecorationAnchor();
                CancelCloseAnimation();
            }
            else if (!_hasRaisedOpened)
            {
                ReleaseDecorationAnchor();
            }
        }
        else if (change.Property == PlacementProperty || change.Property == PlacementStrategyProperty ||
                 change.Property == IsOverlayHeightConstrainedToAnchorProperty)
        {
            UpdateHostPlacement();
        }
        else if (change.Property == CustomPopupPlacementCallbackProperty && Placement == PlacementMode.Custom)
        {
            if (_hasRaisedOpened)
            {
                this.HandlePositionChange();
            }
        }
        else if (change.Property == MarginToAnchorProperty ||
                 change.Property == PlacementTargetGapProperty ||
                 change.Property == VerticalPlacementFrameProperty ||
                 change.Property == IsPointAtCenterProperty ||
                 change.Property == CustomPlacementCallbackProperty ||
                 (change.Property == PlacementGravityProperty && Placement == PlacementMode.AnchorAndGravity))
        {
            if (_hasRaisedOpened && (IsEnhancedPlacementEnabled ||
                                    (change.Property == PlacementGravityProperty && IsNativeOverlayPlacementEnabled)))
            {
                this.HandlePositionChange();
            }
        }
        else if (change.Property == PopupRootShadowProperty ||
                 change.Property == OverlayHostShadowProperty ||
                 change.Property == IsUsingOverlayLayerProperty)
        {
            ConfigureFrameShadow();
        }
        else if (change.Property == IsLightDismissEnabledProperty ||
                 change.Property == OverlayInputPassThroughElementProperty)
        {
            UpdateLightDismissRegistration();
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            CoerceValue(IsLightDismissEnabledProperty);
            if (change.GetNewValue<bool>())
            {
                CancelCloseAnimation();
                UpdatePinnedOpenTargetSubscription();
                QueuePinnedOpen();
            }
            else
            {
                ClearPinnedOpenTargetSubscription();
                if (!IsOpen)
                {
                    CloseForLifecycle();
                }
            }
        }

        if (change.Property == PlacementTargetProperty ||
            change.Property == PlacementProperty)
        {
            UpdatePlacementTransformTracker();
            if (change.Property == PlacementTargetProperty)
            {
                CancelPendingDirectionPlacement();
                if (IsPopupPinnedOpen)
                {
                    UpdatePinnedOpenTargetSubscription();
                    QueuePinnedOpen();
                }
            }
        }

        if ((change.Property == WidthProperty || change.Property == MinWidthProperty || change.Property == MaxWidthProperty ||
             change.Property == HeightProperty || change.Property == MinHeightProperty || change.Property == MaxHeightProperty) &&
            MotionMargin != default && _motionTarget is { } surface && TopLevel.GetTopLevel(surface) is PopupRoot root)
        {
            UpdateMotionHostSizing(root);
        }
    }

    /// <summary>
    /// Called when the popup is attached to a logical tree. It selects the frame shadow for the host kind in use
    /// and, while the popup is pinned open, queues the open. Overrides must call the base member to keep both.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ConfigureFrameShadow();
        if (IsPopupPinnedOpen)
        {
            UpdatePinnedOpenTargetSubscription();
            QueuePinnedOpen();
        }
    }

    /// <summary>
    /// Called when the popup is detached from a logical tree. It invalidates a queued open of the pinned-open mode
    /// and releases the subscriptions to its placement target. Overrides must call the base member to keep both.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        ClearPinnedOpenTargetSubscription();
        DetachPopupHost();
        base.OnDetachedFromLogicalTree(e);
    }

    #endregion

    #region 内部协作 API

    internal void CancelCloseAnimation()
    {
        if (_closeMotionState == PopupCloseState.Requesting)
        {
            RestoreCancelledCloseRequest();
            return;
        }
        if (!IsPlayingCloseMotion)
        {
            return;
        }

        var version = ++_motionVersion;
        CloseMotionState = PopupCloseState.Idle;
        if (version != _motionVersion)
        {
            return;
        }
        SetCurrentValue(IsOpenProperty, true);
        if (version != _motionVersion)
        {
            return;
        }
        StartOpenMotion();
        _shadowHitTest?.Invalidate();
    }

    internal void CloseWithoutMotion()
    {
        if (!IsPlayingCloseMotion)
        {
            Close();
        }
        if (IsPlayingCloseMotion)
        {
            FinishMotion(closeImmediately: true);
        }
    }

    internal void CloseForLifecycle()
    {
        CancelPendingPinnedOpen();
        CancelMotion();
        CloseMotionState = PopupCloseState.Idle;
        try
        {
            ++_lifecycleCloseDepth;
            Close();
        }
        finally
        {
            --_lifecycleCloseDepth;
        }
    }

    internal void ReleaseDetachedContentCompositionCaches()
    {
        if (IsHostOpen || Child is not { } child)
        {
            return;
        }

        // A reusable Flyout presenter must not retain the retired host's
        // positioning target through Border's cached composition ancestors.
        foreach (var border in GetContentBorders(child))
        {
            border.ReleaseDetachedCompositionCache();
        }
    }

    internal void NotifySurfaceReady(Control target)
    {
        var changed = !ReferenceEquals(_motionTarget, target);
        var closing = IsPlayingCloseMotion;
        var version = _motionVersion;
        if (changed)
        {
            version = CancelMotion();
            if (version != _motionVersion)
            {
                return;
            }
            _motionTarget = target;
            if (!IsCurrentMotion(version, target))
            {
                return;
            }
        }
        if (changed && closing)
        {
            // The old template is gone. Keep the replacement hidden and finish
            // the current close intent; a re-open invalidates this queued close.
            PrepareSurface(target);
            if (IsCurrentMotion(version, target) && IsPlayingCloseMotion)
            {
                QueueFinalClose(version, target);
            }
            return;
        }
        if (CanPlayMotion && OpenMotion is not null && _entryPreparation is null && (changed || !_hasRaisedOpened))
        {
            // The host calls this during logical attach, before its first Show.
            // A scoped override preserves the application's underlying opacity.
            PrepareSurface(target);
        }
        if (!IsCurrentMotion(version, target))
        {
            return;
        }
        if (_hasRaisedOpened)
        {
            // An empty overlay can materialize its template after Opened.
            AttachPopupHost();
            if (changed && IsOpen && _closeMotionState == PopupCloseState.Idle)
            {
                StartOpenMotion();
            }
        }
    }

    internal bool CanOpenPinnedPopup()
    {
        return Child is not null && HasValidPinnedOpenTarget();
    }

    #endregion

    #region 内部实现

    private void ReleaseTemplateContent(AvaloniaObject previousOwner)
    {
        // The framework clears visual template descendants. Popup.Child lives
        // outside that traversal; its template bindings can otherwise keep a
        // retained business presenter parented to the discarded popup frame.
        var borders = Child is { } child ? GetContentBorders(child).ToArray() : null;
        var parts = Child?.GetSelfAndLogicalDescendants().OfType<StyledElement>()
            .Where(part => ReferenceEquals(part.TemplatedParent, previousOwner)).ToArray();
        CloseForLifecycle();
        if (borders is not null)
        {
            foreach (var border in borders)
            {
                border.ReleaseDetachedCompositionCache();
            }
        }
        if (parts is null || TemplatedParent is not null)
        {
            return;
        }
        foreach (var part in parts)
        {
            if (ReferenceEquals(part.TemplatedParent, previousOwner) &&
                ReferenceEquals(part.FindLogicalAncestorOfType<Popup>(), this))
            {
                part.SetTemplatedParent(null);
            }
        }
    }

    private static IEnumerable<Border> GetContentBorders(Control root)
    {
        // Closed content can still be logical content while its presenter is
        // no longer a visual child. Walk both existing trees, without creating
        // templates or retaining this traversal after the retirement boundary.
        var pending = new Stack<Control>();
        var visited = new HashSet<Control>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current))
            {
                continue;
            }
            if (current is Border border)
            {
                yield return border;
            }
            foreach (var visual in current.GetVisualChildren().OfType<Control>())
            {
                pending.Push(visual);
            }
            foreach (var logical in current.GetLogicalChildren().OfType<Control>())
            {
                pending.Push(logical);
            }
        }
    }

    private PopupCloseState CloseMotionState
    {
        get => _closeMotionState;
        set
        {
            var wasClosing = IsPlayingCloseMotion;
            _closeMotionState = value;
            var isClosing = IsPlayingCloseMotion;
            if (wasClosing != isClosing)
            {
                RaisePropertyChanged(IsPlayingCloseMotionProperty, wasClosing, isClosing);
            }
        }
    }

    private void UpdateLightDismissRegistration()
    {
        if (!_hasRaisedOpened)
        {
            return;
        }
        // A session opened with dismissal disabled has no native lease to adopt. Acquire on first use.
        if (_lightDismissRegistration is null && IsLightDismissEnabled && ResolvePlacementTarget() is { } target)
        {
            _lightDismissRegistration = PopupLightDismissRegistration.Acquire(this, target, CloseWithoutMotion);
        }
        _lightDismissRegistration?.Update(this);
    }

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        _hasRaisedOpened = true;
        _isLogicallyAttachedAtOpen = ((ILogical)this).IsAttachedToLogicalTree;
        _openTopLevel = ResolvePlacementAnchor().GetOwningTopLevel();
        _lightDismissRegistration?.Dispose();
        _lightDismissRegistration = null;
        UpdateLightDismissRegistration();
        CloseMotionState = PopupCloseState.Idle;
        AttachWheelGuard();
        UpdatePlacementTransformTracker();
        AttachPopupHost();
        // Avalonia resolves the actual host at open time, including fallback from a popup window.
        if (IsNativeOverlayPlacementEnabled)
        {
            UpdateHostPlacement();
        }
        StartOpenMotion();
        AttachShadowHitTest();
    }

    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        _pointerPlacementAnchor = null;
        ReleaseDecorationAnchor();
        DetachShadowHitTest();
        DetachPopupHost();
        var restoreNativePlacement = IsNativeOverlayPlacementEnabled;
        _hasRaisedOpened = false;
        if (restoreNativePlacement)
        {
            UpdateHostPlacement();
        }
        _isOpenMotionActive = false;
        _activeDefaultOrigin = null;
        var lightDismiss = _lightDismissRegistration;
        _lightDismissRegistration = null;
        var previousVersion = _motionVersion;
        lightDismiss?.Dispose();
        if (previousVersion != _motionVersion)
        {
            return;
        }
        var version = CancelMotion();
        if (version != _motionVersion)
        {
            return;
        }
        MotionMargin = default;
        if (version != _motionVersion)
        {
            return;
        }
        CloseMotionState = PopupCloseState.Idle;
        if (version != _motionVersion)
        {
            return;
        }
        _isLogicallyAttachedAtOpen = false;
        _openTopLevel = null;
        ClearPlacementTransformTracker();
        DetachWheelGuard();
    }

    private void HandlePopupClosing(object? sender, CancelEventArgs e)
    {
        if (_lifecycleCloseDepth > 0 ||
            !HasLivePlacementTarget() ||
            (IsPopupPinnedOpen && !HasValidPinnedOpenTarget()))
        {
            return;
        }

        if (IsPopupPinnedOpen)
        {
            e.Cancel = true;
            return;
        }

        if (_closeMotionState == PopupCloseState.Completing)
        {
            // Publish completion only after Avalonia has disposed the old host.
            // A synchronous observer may open a new host from that notification.
            return;
        }

        if (_closeMotionState != PopupCloseState.Idle)
        {
            e.Cancel = true;
            return;
        }

        CloseMotionState = PopupCloseState.Requesting;
        try
        {
            CloseRequested?.Invoke(this, e);
        }
        catch
        {
            RestoreCancelledCloseRequest();
            throw;
        }
        if (e.Cancel || _closeMotionState != PopupCloseState.Requesting)
        {
            e.Cancel = true;
            RestoreCancelledCloseRequest();
            return;
        }

        // An entry which still owns its transparency preparation has not been
        // presented. Close the hidden host without exposing a full-size exit.
        if (_entryPreparation is not null || !CanPlayMotion ||
            CloseMotion is null ||
            _motionTarget is not { } target)
        {
            CloseMotionState = PopupCloseState.Idle;
            return;
        }

        e.Cancel = true;
        _isOpenMotionActive = false;
        var version = ++_motionVersion;
        CloseMotionState = PopupCloseState.Pending;
        if (!IsCurrentMotion(version, target) || _closeMotionState != PopupCloseState.Pending)
        {
            return;
        }
        _shadowHitTest?.Invalidate();
        Dispatcher.Post(() => _ = PlayCloseMotionAndCloseAsync(version, target), DispatcherPriority.Loaded);
    }

    private void RestoreCancelledCloseRequest()
    {
        if (_closeMotionState == PopupCloseState.Requesting)
        {
            CloseMotionState = PopupCloseState.Idle;
            SetCurrentValue(IsOpenProperty, true);
        }
    }

    private bool HasLivePlacementTarget()
    {
        if (_openTopLevel is null ||
            (_isLogicallyAttachedAtOpen && !((ILogical)this).IsAttachedToLogicalTree))
        {
            return false;
        }

        var target = ResolvePlacementAnchor();
        return target is not null &&
               target.IsAttachedToVisualTree() &&
               ReferenceEquals(target.GetOwningTopLevel(), _openTopLevel) &&
               target.TransformToVisual(_openTopLevel) is not null;
    }

    private void AttachShadowHitTest()
    {
        DetachShadowHitTest();
        // Once open, Child is parented under the host: for a popup in its own window the TopLevel is the PopupRoot,
        // for an overlay popup it is the owning window.
        if (_popupHost is not PopupRoot popupRoot)
        {
            return;
        }

        // On Windows, Avalonia hit tests the rendered body and arrow. The shadow is outside the hit region.
        // Disabled content still counts as part of the content shape.
        // Platforms that submit the input region in advance (X11, Wayland) cannot query point by point, so the same
        // rounded rectangle and arrow geometry are provided and AtomUI.Native rasterizes them.
        _shadowHitTest = NativePopupShadowHitTest.TryAttach(
            popupRoot,
            () => IsPlayingMotion,
            point => popupRoot.InputHitTest(point, enabledElementsOnly: false) is not null,
            () => popupRoot.GetVisualDescendants().OfType<ShadowsAwareContainer>().FirstOrDefault()
                           ?.GetContentShape(popupRoot));
    }

    // The Child of a popup in its own window is attached to the visual tree during the first layout of the
    // PopupRoot, before the native window is mapped (WindowBase.Show lays out first and then calls
    // PlatformImpl.Show).
    // This is the only moment before Opened that yields a PopupRoot that is not mapped yet; Avalonia offers no
    // other public callback for it.
    private void HandleChildAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        // In Avalonia 12 the visual root is the TopLevelHost that wraps the TopLevel, so this check uses the owning
        // TopLevel.
        if (_shadowHitTest is null && sender is Visual child && TopLevel.GetTopLevel(child) is PopupRoot popupRoot)
        {
            NativePopupShadowHitTest.SuspendInputBeforeShow(popupRoot);
        }
    }

    private void DetachShadowHitTest()
    {
        var shadowHitTest = _shadowHitTest;
        _shadowHitTest = null;
        shadowHitTest?.Dispose();
    }

    private enum PopupCloseState
    {
        Idle,
        Requesting,
        Pending,
        Playing,
        Completing
    }

    private void QueuePinnedOpen()
    {
        // Coalesce ancestor notifications until layout has restored the anchor's bounds.
        if (Child is not null)
        {
            _pendingPinnedOpen ??= Dispatcher.InvokeAsync(ReconcilePinnedOpenTargetState, DispatcherPriority.Loaded);
        }
    }

    private void CancelPendingPinnedOpen()
    {
        _pendingPinnedOpen?.Abort();
        _pendingPinnedOpen = null;
    }

    private void UpdatePinnedOpenTargetSubscription()
    {
        var target = IsPopupPinnedOpen ? ResolvePlacementAnchor() : null;
        if (ReferenceEquals(_pinnedOpenTrackingTarget, target))
        {
            return;
        }

        ClearPinnedOpenTargetSubscription();
        if (target is null)
        {
            return;
        }

        _pinnedOpenTrackingTarget = target;
        target.AttachedToVisualTree += HandlePinnedOpenTargetAttached;
        target.DetachedFromVisualTree += HandlePinnedOpenTargetDetached;
        if (target.IsAttachedToVisualTree())
        {
            SubscribeToPinnedOpenTargetState(target);
        }
    }

    private void ClearPinnedOpenTargetSubscription()
    {
        CancelPendingPinnedOpen();
        if (_pinnedOpenTrackingTarget is not null)
        {
            _pinnedOpenTrackingTarget.AttachedToVisualTree -= HandlePinnedOpenTargetAttached;
            _pinnedOpenTrackingTarget.DetachedFromVisualTree -= HandlePinnedOpenTargetDetached;
            _pinnedOpenTrackingTarget = null;
        }
        ClearPinnedOpenTargetStateSubscriptions();
    }

    private void HandlePinnedOpenTargetAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control target && ReferenceEquals(target, _pinnedOpenTrackingTarget))
        {
            SubscribeToPinnedOpenTargetState(target);
            QueuePinnedOpen();
        }
    }

    private void HandlePinnedOpenTargetDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (!ReferenceEquals(sender, _pinnedOpenTrackingTarget))
        {
            return;
        }

        ClearPinnedOpenTargetStateSubscriptions();
        CloseForLifecycle();
    }

    private void SubscribeToPinnedOpenTargetState(Control target)
    {
        ClearPinnedOpenTargetStateSubscriptions();
        _pinnedOpenTargetStateSubscriptions ??= [];
        Visual? current = target;
        while (current is not null)
        {
            current.PropertyChanged += HandlePinnedOpenTargetStatePropertyChanged;
            _pinnedOpenTargetStateSubscriptions.Add(current);
            current = current.GetVisualParent();
        }
    }

    private void ClearPinnedOpenTargetStateSubscriptions()
    {
        if (_pinnedOpenTargetStateSubscriptions is null)
        {
            return;
        }
        foreach (var visual in _pinnedOpenTargetStateSubscriptions)
        {
            visual.PropertyChanged -= HandlePinnedOpenTargetStatePropertyChanged;
        }
        _pinnedOpenTargetStateSubscriptions.Clear();
    }

    private void HandlePinnedOpenTargetStatePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Visual.IsVisibleProperty ||
            e.Property == Visual.BoundsProperty ||
            e.Property == InputElement.IsEffectivelyEnabledProperty)
        {
            QueuePinnedOpen();
        }
    }

    private void ReconcilePinnedOpenTargetState()
    {
        _pendingPinnedOpen = null;
        if (!IsPopupPinnedOpen || Child is null)
        {
            return;
        }
        if (!HasValidPinnedOpenTarget())
        {
            if (_hasRaisedOpened)
            {
                CloseForLifecycle();
            }
            return;
        }
        if (!IsOpen)
        {
            SetCurrentValue(IsOpenProperty, true);
            CoerceValue(IsOpenProperty);
        }
    }

    private bool HasValidPinnedOpenTarget()
    {
        var target = ResolvePlacementAnchor();
        if (target is not { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } ||
            !target.IsAttachedToVisualTree() ||
            target.GetOwningTopLevel() is not { } topLevel)
        {
            return false;
        }

        return IsPlacementTargetVisibleInTopLevel(target, target.TransformToVisual(topLevel));
    }

    private static bool CoerceIsOpen(AvaloniaObject sender, bool value)
    {
        var popup = (Popup)sender;
        if (!popup.IsPopupPinnedOpen || popup._lifecycleCloseDepth > 0)
        {
            return value;
        }

        // Reject a normal close before observers can see a false transition on a still-mounted host.
        return (value || (popup.IsHostOpen && popup.HasLivePlacementTarget())) && popup.CanOpenPinnedPopup();
    }

    private void ConfigureFrameShadow()
    {
        FrameShadow = IsUsingOverlayLayer ? OverlayHostShadow : PopupRootShadow;
    }

    private void HandleChildChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is Control oldChild)
        {
            oldChild.AttachedToVisualTree -= HandleChildAttachedToVisualTree;
        }
        if (Child is { } child)
        {
            child.AttachedToVisualTree += HandleChildAttachedToVisualTree;
        }
        if (_hasRaisedOpened)
        {
            DetachWheelGuard();
            AttachWheelGuard();
            UpdateHostContent();
            _shadowHitTest?.Invalidate();
        }
        if (IsPopupPinnedOpen)
        {
            if (Child is null)
            {
                CloseForLifecycle();
            }
            else
            {
                QueuePinnedOpen();
            }
        }
    }

    private void UpdateHostContent()
    {
        // The framework copies Child to a runtime-created host at local priority only on open.
        // A theme setter cannot replace that local value or release the old host content.
        if (_popupHost is { } host && !ReferenceEquals(host.Content, Child))
        {
            host.Content = Child;
        }
    }

    private void AttachWheelGuard()
    {
        if (_wheelGuardSubscribedOn is not null)
        {
            return;
        }
        if (Child is not InputElement child)
        {
            return;
        }
        child.AddHandler(InputElement.PointerWheelChangedEvent, HandleChildPointerWheelBubbled,
            RoutingStrategies.Bubble);
        _wheelGuardSubscribedOn = child;
    }

    private void DetachWheelGuard()
    {
        if (_wheelGuardSubscribedOn is null)
        {
            return;
        }
        _wheelGuardSubscribedOn.RemoveHandler(InputElement.PointerWheelChangedEvent, HandleChildPointerWheelBubbled);
        _wheelGuardSubscribedOn = null;
    }

    private static void HandleChildPointerWheelBubbled(object? sender, PointerWheelEventArgs e)
    {
        // AddHandler did not ask for handledEventsToo, so an inner ScrollViewer or list that already marked the
        // event Handled keeps this handler from being called.
        // Reaching this point means nothing inside the popup consumed the event: swallow it at the popup boundary
        // so that it does not leak to an outer ScrollViewer and cause unintended scrolling.
        e.Handled = true;
    }

    private void AttachPopupHost()
    {
        if (_popupHost is not null)
        {
            return;
        }
        var surface = _motionTarget ?? Child;
        ContentControl? host = surface?.FindAncestorOfType<OverlayPopupHost>();
        host ??= surface?.FindAncestorOfType<PopupRoot>();
        if (host is not null)
        {
            _popupHost = host;
            host.PropertyChanged += HandlePlacementHostDirectionChanged;
            UpdateHostContent();
        }
    }

    private void DetachPopupHost()
    {
        if (_popupHost is { } host)
        {
            host.PropertyChanged -= HandlePlacementHostDirectionChanged;
            _popupHost = null;
        }
        CancelPendingDirectionPlacement();
    }

    #endregion
}

/// <summary>
/// Reports the flip result of a placement pass of a <see cref="Popup" />, raised with the
/// <see cref="Popup.PositionFlipped" /> event.
/// </summary>
public class PopupFlippedEventArgs : EventArgs
{
    /// <summary>
    /// Whether the popup is shown on the other side of its target along the X axis.
    /// </summary>
    public bool HorizontalFlipped { get; set; }
    /// <summary>
    /// Whether the popup is shown on the other side of its target along the Y axis.
    /// </summary>
    public bool VerticalFlipped { get; set; }

    /// <summary>
    /// Initializes the instance with the flip results of both axes.
    /// </summary>
    /// <param name="horizontalFlipped">
    /// Whether the popup is shown on the other side of its target along the X axis.
    /// </param>
    /// <param name="verticalFlipped">
    /// Whether the popup is shown on the other side of its target along the Y axis.
    /// </param>
    public PopupFlippedEventArgs(bool horizontalFlipped, bool verticalFlipped)
    {
        HorizontalFlipped = horizontalFlipped;
        VerticalFlipped   = verticalFlipped;
    }
}
