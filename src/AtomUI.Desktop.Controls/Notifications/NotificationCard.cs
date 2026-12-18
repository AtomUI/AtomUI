using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Icons.AntDesign;
using AtomUI.Reflection;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The card that <see cref="WindowNotificationManager" /> shows for one notification: a status icon, a title, the
/// description and an optional actions area, with a close button at the top right corner and an optional progress
/// bar at the bottom. A card created without a manager is standalone and gets no hover pause.
/// </summary>
[PseudoClasses(StdPseudoClass.Error, StdPseudoClass.Information, StdPseudoClass.Success, StdPseudoClass.Warning)]
public partial class NotificationCard : ContentControl,
    IMotionAwareControl,
    IFeedbackStackItem,
    IFeedbackStackTransitionSnapshotItem
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsCloseRequested" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCloseRequestedProperty =
        AvaloniaProperty.Register<NotificationCard, bool>(nameof(IsCloseRequested));

    /// <summary>
    /// Identifies the <see cref="IsClosing" /> property.
    /// </summary>
    public static readonly DirectProperty<NotificationCard, bool> IsClosingProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, bool>(nameof(IsClosing), o => o.IsClosing);

    /// <summary>
    /// Identifies the <see cref="IsClosed" /> property.
    /// </summary>
    public static readonly DirectProperty<NotificationCard, bool> IsClosedProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, bool>(nameof(IsClosed), o => o.IsClosed);

    /// <summary>
    /// Identifies the <see cref="IsProgressBarEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsProgressBarEnabledProperty =
        AvaloniaProperty.Register<NotificationCard, bool>(nameof(IsProgressBarEnabled));

    /// <summary>
    /// Identifies the <see cref="NotificationType" /> property.
    /// </summary>
    public static readonly StyledProperty<NotificationType> NotificationTypeProperty =
        AvaloniaProperty.Register<NotificationCard, NotificationType>(
            nameof(NotificationType),
            NotificationType.Default);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<NotificationCard>();

    /// <summary>
    /// Identifies the <see cref="EnterMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> EnterMotionProperty =
        AvaloniaProperty.Register<NotificationCard, AbstractMotion?>(nameof(EnterMotion));

    /// <summary>
    /// Identifies the <see cref="LeaveMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> LeaveMotionProperty =
        AvaloniaProperty.Register<NotificationCard, AbstractMotion?>(nameof(LeaveMotion));

    /// <summary>
    /// Identifies the <see cref="Title" /> property.
    /// </summary>
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<NotificationCard, string>(nameof(Title));

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<NotificationCard, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="Actions" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ActionsProperty =
        AvaloniaProperty.Register<NotificationCard, object?>(nameof(Actions));

    /// <summary>
    /// Identifies the <see cref="ActionsTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ActionsTemplateProperty =
        AvaloniaProperty.Register<NotificationCard, IDataTemplate?>(nameof(ActionsTemplate));

    /// <summary>
    /// Identifies the <see cref="BoxShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<NotificationCard>();

    /// <summary>
    /// Identifies the <see cref="Expiration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan?> ExpirationProperty =
        AvaloniaProperty.Register<NotificationCard, TimeSpan?>(nameof(Expiration));

    /// <summary>
    /// Set to <see langword="true" /> to request the same dismissal as <see cref="Close" />.
    /// The default is <see langword="false" />. Resetting the request does not cancel dismissal
    /// or reopen the card. The card never writes back to the request binding.
    /// </summary>
    public bool IsCloseRequested
    {
        get => GetValue(IsCloseRequestedProperty);
        set => SetValue(IsCloseRequestedProperty, value);
    }

    private bool _isClosing;

    /// <summary>
    /// Reports that the card has started closing. It becomes <see langword="true" /> when <see cref="Close" /> is
    /// called and stays so; the close motion starts at that moment, and <see cref="IsClosed" /> is set when it has
    /// finished.
    /// </summary>
    public bool IsClosing
    {
        get => _isClosing;
        private set => SetAndRaise(IsClosingProperty, ref _isClosing, value);
    }

    private bool _isClosed;

    /// <summary>
    /// Reports that the card has closed. The card sets it when the close motion has finished, then raises
    /// <see cref="NotificationClosed" />. The theme uses it to drop the card's margin.
    /// </summary>
    public bool IsClosed
    {
        get => _isClosed;
        private set => SetAndRaise(IsClosedProperty, ref _isClosed, value);
    }

    /// <summary>
    /// Displays remaining time at the bottom of a card with a positive <see cref="Expiration" />.
    /// Off by default. Changing visibility does not reset the countdown.
    /// </summary>
    public bool IsProgressBarEnabled
    {
        get => GetValue(IsProgressBarEnabledProperty);
        set => SetValue(IsProgressBarEnabledProperty, value);
    }

    /// <summary>
    /// Severity of the notification; <c>Default</c> when not set. It selects the shadow and status icon color of the
    /// theme, and the card supplies a matching filled status icon unless the application sets <see cref="Icon" />.
    /// </summary>
    public NotificationType NotificationType
    {
        get => GetValue(NotificationTypeProperty);
        set => SetValue(NotificationTypeProperty, value);
    }

    /// <summary>
    /// Controls the motion of the card: the transitions of the theme, the close motion and the stack collapse
    /// snapshot. The theme sets it from the <c>EnableMotion</c> token when no value is set on the card.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// The entry motion. An explicit null disables this direction.
    /// </summary>
    public AbstractMotion? EnterMotion
    {
        get => GetValue(EnterMotionProperty);
        set => SetValue(EnterMotionProperty, value);
    }

    /// <summary>
    /// The exit motion. An explicit null disables this direction.
    /// </summary>
    public AbstractMotion? LeaveMotion
    {
        get => GetValue(LeaveMotionProperty);
        set => SetValue(LeaveMotionProperty, value);
    }

    /// <summary>
    /// The title shown above the description in the content area of the card.
    /// </summary>
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Custom icon in front of the text. When null, the template shows the current severity icon
    /// without writing that fallback into this property. The default severity has no icon.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Content of the actions area at the bottom of the card, aligned to the right. The area is visible only while
    /// the value is not <see langword="null" />.
    /// </summary>
    public object? Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }

    /// <summary>
    /// The data template used to present <see cref="Actions" />.
    /// </summary>
    public IDataTemplate? ActionsTemplate
    {
        get => GetValue(ActionsTemplateProperty);
        set => SetValue(ActionsTemplateProperty, value);
    }

    /// <summary>
    /// Shadow of the card surface, painted by the frame of the template. The frame reads the value from the card,
    /// so a value set on the card, including one from an owner-scoped semantic style, reaches the frame. The theme
    /// supplies the shadow of <see cref="NotificationType" />.
    /// </summary>
    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    /// <summary>
    /// Total duration excluding pauses. A new positive value restarts a managed card's countdown,
    /// preserving any pause. A null (default) or nonpositive value cancels dismissal and hides the bar.
    /// A standalone card has no countdown.
    /// </summary>
    public TimeSpan? Expiration
    {
        get => GetValue(ExpirationProperty);
        set => SetValue(ExpirationProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="NotificationClosed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> NotificationClosedEvent =
        RoutedEvent.Register<NotificationCard, RoutedEventArgs>(nameof(NotificationClosed), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised once after the card finishes closing. The event bubbles and cannot be canceled.
    /// A manager removes only the card that originated the event, then invokes its close callback.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? NotificationClosed
    {
        add => AddHandler(NotificationClosedEvent, value);
        remove => RemoveHandler(NotificationClosedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<NotificationCard, NotificationPosition> PositionProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, NotificationPosition>(
            nameof(Position),
            o => o.Position,
            (o, v) => o.Position = v);

    internal static readonly DirectProperty<NotificationCard, TimeSpan> OpenCloseMotionDurationProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, TimeSpan>(nameof(OpenCloseMotionDuration),
            o => o.OpenCloseMotionDuration,
            (o, v) => o.OpenCloseMotionDuration = v);

    internal static readonly DirectProperty<NotificationCard, PathIcon?> EffectiveIconProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, PathIcon?>(nameof(EffectiveIcon), o => o.EffectiveIcon);

    private NotificationPosition _position;

    internal NotificationPosition Position
    {
        get => _position;
        set => SetAndRaise(PositionProperty, ref _position, value);
    }

    private TimeSpan _openCloseMotionDuration;

    internal TimeSpan OpenCloseMotionDuration
    {
        get => _openCloseMotionDuration;
        set => SetAndRaise(OpenCloseMotionDurationProperty, ref _openCloseMotionDuration, value);
    }

    private PathIcon? _effectiveIcon;

    internal PathIcon? EffectiveIcon
    {
        get => _effectiveIcon;
        private set => SetAndRaise(EffectiveIconProperty, ref _effectiveIcon, value);
    }

    #endregion

    #region 内部协作 API

    /// <summary>
    /// Callback invoked when the user clicks the card. <see cref="WindowNotificationManager" /> assigns it from the
    /// notification, so the manager needs no lambda closure per card.
    /// </summary>
    internal Action? OnClick { get; set; }

    /// <summary>
    /// Callback invoked when the card closes. <see cref="WindowNotificationManager" /> assigns it from the
    /// notification, so the manager needs no lambda closure per card.
    /// </summary>
    internal Action? OnClose { get; set; }

    internal void ReleaseOwner()
    {
        ReleaseStackTransitionSnapshot();
        _motionCoordinator.Dispose();
        _notificationManager = null;
        OnClick = null;
        OnClose = null;
    }

    #endregion

    private bool _isStackVisible = true;
    private readonly FeedbackCardMotionCoordinator _motionCoordinator;
    private WindowNotificationManager? _notificationManager;
    private Grid? _layout;
    private IconButton? _closeButton;
    private NotificationProgressBar? _progressBar;
    private Control? _motionTarget;
    private FeedbackStackTransitionSnapshotHost? _stackTransitionSnapshotHost;
    private Matrix _stackCollapseSnapshotTarget;
    private bool _isStackCollapseSnapshotArmed;
    private (IPointer Pointer, Rect Area)? _press;

    internal NotificationCard(WindowNotificationManager manager) : this()
    {
        _notificationManager = manager;
    }

    /// <summary>
    /// Initializes a standalone notification card that is not hosted by a
    /// <see cref="WindowNotificationManager" />. Hover-pause feedback is a manager
    /// capability and does not apply to standalone cards.
    /// </summary>
    public NotificationCard()
    {
        _motionCoordinator = new FeedbackCardMotionCoordinator(CompleteCloseMotion, SelectMotion);
    }

    /// <summary>
    /// Starts closing the card by setting <see cref="IsClosing" />, which starts the close motion. When that motion
    /// has finished, the card sets <see cref="IsClosed" /> and raises <see cref="NotificationClosed" />. A call
    /// while the card is already closing returns at once.
    /// </summary>
    public void Close()
    {
        if (IsClosing)
        {
            return;
        }

        IsClosing = true;
        ReleaseStackTransitionSnapshot();
        InvalidateFeedbackStackMeasure();
        _motionCoordinator.StartClose(IsClosed, IsMotionEnabled, Position, OpenCloseMotionDuration);
    }

    /// <summary>
    /// Restores the motion target and any timed progress after entering the visual tree.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        NotificationPseudoClass.SetPosition(PseudoClasses, Position);
        ApplyMotionTarget();
        ConfigureProgressBar();
    }

    /// <summary>
    /// When the card leaves the visual tree, releases the resources that depend on the template: the stack transition
    /// snapshot, the motion target of the close motion, and the progress bar.
    /// An override must call this member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseStackTransitionSnapshot();
        _press = null;
        _motionCoordinator.DetachTarget(IsClosing, IsClosed);
        ClearProgressBar();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Binds the template parts (layout grid, close button, frame as motion target and snapshot host), subscribes to
    /// the close button and rebuilds the progress bar for the current <see cref="IsProgressBarEnabled" /> and
    /// <see cref="Expiration" />. An override must call this member.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseStackTransitionSnapshot();
        base.OnApplyTemplate(e);

        if (_closeButton is not null)
        {
            _closeButton.Click -= HandleCloseButtonClose;
        }
        ClearProgressBar();
        _layout      = e.NameScope.Find<Grid>("PART_Layout");
        _closeButton = e.NameScope.Find<IconButton>("PART_CloseButton");
        _motionTarget = e.NameScope.Find<Control>("Frame");
        _stackTransitionSnapshotHost = e.NameScope.Find<FeedbackStackTransitionSnapshotHost>(
            FeedbackStackTransitionSnapshotHost.SnapshotHostPart);

        if (_closeButton is not null)
        {
            _closeButton.Click += HandleCloseButtonClose;
        }

        ApplyMotionTarget();
        ConfigureProgressBar();
    }

    /// <summary>
    /// Recomputes the effective icon and presentation when inputs change. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsCloseRequestedProperty && change.GetNewValue<bool>())
        {
            Close();
        }
        else if (change.Property == NotificationTypeProperty || change.Property == IconProperty)
        {
            if (change.Property == NotificationTypeProperty)
            {
                SetupNotificationTypePseudoClasses();
            }
            EffectiveIcon = Icon ?? CreateDefaultNotificationIcon();
        }
        else if (change.Property == RenderTransformProperty)
        {
            TryCompleteStackTransitionSnapshot(change.GetNewValue<ITransform?>());
        }
        else if (change.Property == PositionProperty)
        {
            ReleaseStackTransitionSnapshot();
            NotificationPseudoClass.SetPosition(PseudoClasses, Position);
            UpdateMotionConfiguration();
        }
        else if (change.Property == IsProgressBarEnabledProperty || change.Property == ExpirationProperty)
        {
            if (change.Property == ExpirationProperty)
            {
                _notificationManager?.UpdateExpiration(this);
            }
            ConfigureProgressBar();
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == OpenCloseMotionDurationProperty)
        {
            if (!IsMotionEnabled)
            {
                ReleaseStackTransitionSnapshot();
            }
            UpdateMotionConfiguration();
        }
    }

    /// <summary>
    /// Asks the manager that shows the card to pause it while the pointer is over it, after the base member has run.
    /// A standalone card has no manager and is not paused. An override must call this member.
    /// </summary>
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _notificationManager?.SetItemPaused(this, true);
    }

    /// <summary>
    /// Asks the manager that shows the card to resume it, after the base member has run. A standalone card has no
    /// manager. An override must call this member.
    /// </summary>
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _press = null;
        _notificationManager?.SetItemPaused(this, false);
    }

    /// <summary>
    /// Starts tracking an unhandled primary press on this card without capturing the pointer.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        _press = null;
        if (OnClick is null || IsClosing || e.Handled || !e.Properties.IsLeftButtonPressed ||
            Application.Current?.PlatformSettings is not { } settings)
        {
            return;
        }
        for (var target = e.Source as Visual; target is not null; target = target.GetVisualParent())
        {
            if (ReferenceEquals(target, this))
            {
                var tolerance = settings.GetTapSize(e.Pointer.Type);
                _press = (e.Pointer, new Rect(e.GetPosition(this), default(Size))
                    .Inflate(new Thickness(tolerance.Width, tolerance.Height)));
                return;
            }
            if (target is Avalonia.Controls.Button or NotificationCard)
            {
                return;
            }
        }
    }

    /// <summary>
    /// Cancels a press when the pointer moves outside the platform tap area. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_press is { } press && press.Pointer == e.Pointer && !press.Area.Contains(e.GetPosition(this)))
        {
            _press = null;
        }
    }

    /// <summary>
    /// Invokes the card callback only for a completed primary click. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        var press = _press;
        _press = null;
        if (press is { } start && start.Pointer == e.Pointer && !IsClosing && !e.Handled &&
            e.InitialPressMouseButton == MouseButton.Left && start.Area.Contains(e.GetPosition(this)))
        {
            OnClick?.Invoke();
        }
    }

    /// <summary>
    /// Cancels any pending click when capture changes. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        _press = null;
        base.OnPointerCaptureLost(e);
    }

    #region 实现 IFeedbackStackItem 接口

    bool IFeedbackStackItem.IsStackVisible
    {
        get => _isStackVisible;
        set
        {
            if (_isStackVisible != value)
            {
                _isStackVisible = value;
                PseudoClasses.Set(":stack-hidden", !value);
                if (value)
                {
                    RestoreProgress();
                }
            }
        }
    }

    object? IFeedbackStackItem.Request { get; set; }

    bool IFeedbackStackItem.IsProgressVisible => _progressBar is not null;

    void IFeedbackLifetimeItem.RequestClose()
    {
        Close();
    }

    void IFeedbackLifetimeItem.UpdateRemaining(TimeSpan remaining)
    {
        if (Expiration is { } duration)
        {
            _progressBar?.UpdateProgress(remaining, duration);
        }
    }

    #endregion

    #region 实现 IFeedbackStackTransitionSnapshotItem 接口

    bool IFeedbackStackTransitionSnapshotItem.TryBeginStackCollapseSnapshot()
    {
        ReleaseStackTransitionSnapshot();
        return _stackTransitionSnapshotHost?.TryBeginSnapshot() == true;
    }

    void IFeedbackStackTransitionSnapshotItem.ArmStackCollapseSnapshot(ITransform targetTransform)
    {
        if (_stackTransitionSnapshotHost?.IsSnapshotActive != true)
        {
            return;
        }

        if (!HasStackTransformTransition())
        {
            ReleaseStackTransitionSnapshot();
            return;
        }

        _stackCollapseSnapshotTarget = targetTransform.Value;
        _isStackCollapseSnapshotArmed = true;
    }

    void IFeedbackStackTransitionSnapshotItem.ReleaseStackTransitionSnapshot()
    {
        ReleaseStackTransitionSnapshot();
    }

    #endregion

    private AbstractMotion? SelectMotion(bool entering) => ComponentMotionSelection.Resolve(this,
        entering ? EnterMotionProperty : LeaveMotionProperty, entering ? MotionSlot.NotificationEnter : MotionSlot.NotificationLeave);

    private void ApplyMotionTarget()
    {
        _motionCoordinator.ApplyTarget(
            _motionTarget,
            IsClosing,
            IsClosed,
            IsMotionEnabled,
            Position,
            OpenCloseMotionDuration);
    }

    private void CompleteCloseMotion()
    {
        IsClosed = true;
        UpdateMotionConfiguration();
        RaiseEvent(new RoutedEventArgs(NotificationClosedEvent));
    }

    private void HandleCloseButtonClose(object? sender, EventArgs args)
    {
        Close();
    }

    private bool HasStackTransformTransition()
    {
        if (!IsMotionEnabled || Transitions is null)
        {
            return false;
        }

        for (var i = 0; i < Transitions.Count; i++)
        {
            var transition = Transitions[i];
            if (transition.Property == RenderTransformProperty &&
                transition is TransformOperationsTransition { Duration: var duration } &&
                duration > TimeSpan.Zero)
            {
                return true;
            }
        }

        return false;
    }

    private void TryCompleteStackTransitionSnapshot(ITransform? currentTransform)
    {
        if (!_isStackCollapseSnapshotArmed ||
            currentTransform is null ||
            !MatricesAreClose(currentTransform.Value, _stackCollapseSnapshotTarget))
        {
            return;
        }

        ReleaseStackTransitionSnapshot();
    }

    private void ReleaseStackTransitionSnapshot()
    {
        _isStackCollapseSnapshotArmed = false;
        _stackCollapseSnapshotTarget = default;
        _stackTransitionSnapshotHost?.ReleaseSnapshot();
    }

    private static bool MatricesAreClose(Matrix first, Matrix second)
    {
        const double tolerance = 0.0001;
        return MathUtils.AreClose(first.M11, second.M11, tolerance) &&
               MathUtils.AreClose(first.M12, second.M12, tolerance) &&
               MathUtils.AreClose(first.M21, second.M21, tolerance) &&
               MathUtils.AreClose(first.M22, second.M22, tolerance) &&
               MathUtils.AreClose(first.M31, second.M31, tolerance) &&
               MathUtils.AreClose(first.M32, second.M32, tolerance);
    }

    private void UpdateMotionConfiguration()
    {
        _motionCoordinator.UpdateConfiguration(
            IsClosing,
            IsClosed,
            IsMotionEnabled,
            Position,
            OpenCloseMotionDuration);
    }

    private void InvalidateFeedbackStackMeasure()
    {
        InvalidateMeasure();
        if (this.GetVisualParent() is Control parent)
        {
            parent.InvalidateMeasure();
        }
    }

    private void ConfigureProgressBar()
    {
        if (!IsProgressBarEnabled || Expiration is not { } duration || duration <= TimeSpan.Zero || IsClosing)
        {
            ClearProgressBar();
            return;
        }
        if (_layout is null || !this.IsAttachedToVisualTree())
        {
            return;
        }

        if (_progressBar is null)
        {
            _progressBar = new NotificationProgressBar
            {
                Name = "ProgressBar"
            };
            // The optional runtime part has no template node until a timed card requests progress.
            // Give it the template parent for owner styles and release it together with the part.
            _progressBar.Classes.Add(NotificationCardSemanticParts.ProgressClass);
            _progressBar.SetTemplatedParent(this);
            Grid.SetRow(_progressBar, 1);
            _layout.Children.Add(_progressBar);
            _notificationManager?.RefreshProgress();
        }
        RestoreProgress();
    }

    private void RestoreProgress()
    {
        if (_progressBar is not null && Expiration is { } duration)
        {
            _progressBar.UpdateProgress(_notificationManager?.GetRemaining(this) ?? duration, duration);
        }
    }

    private void ClearProgressBar()
    {
        if (_progressBar is null)
        {
            return;
        }

        _layout?.Children.Remove(_progressBar);
        _progressBar.SetTemplatedParent(null);
        _progressBar = null;
        _notificationManager?.RefreshProgress();
    }

    private void SetupNotificationTypePseudoClasses()
    {
        PseudoClasses.Set(StdPseudoClass.Error, NotificationType == NotificationType.Error);
        PseudoClasses.Set(StdPseudoClass.Information, NotificationType == NotificationType.Information);
        PseudoClasses.Set(StdPseudoClass.Success, NotificationType == NotificationType.Success);
        PseudoClasses.Set(StdPseudoClass.Warning, NotificationType == NotificationType.Warning);
    }

    private PathIcon? CreateDefaultNotificationIcon() => NotificationType switch
    {
        NotificationType.Information => new InfoCircleFilled(),
        NotificationType.Success => new CheckCircleFilled(),
        NotificationType.Error => new CloseCircleFilled(),
        NotificationType.Warning => new ExclamationCircleFilled(),
        _ => null
    };
}
