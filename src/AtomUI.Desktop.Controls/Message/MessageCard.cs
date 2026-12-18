using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One message of a <see cref="WindowMessageManager" />: a status icon and a text that enter, stack and close
/// with a motion.
/// </summary>
[PseudoClasses(MessageCardPseudoClass.Error,
    MessageCardPseudoClass.Information,
    MessageCardPseudoClass.Success,
    MessageCardPseudoClass.Warning,
    MessageCardPseudoClass.Loading)]
public partial class MessageCard : TemplatedControl, IMotionAwareControl, IFeedbackStackItem
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsCloseRequested" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCloseRequestedProperty =
        AvaloniaProperty.Register<MessageCard, bool>(nameof(IsCloseRequested));

    /// <summary>
    /// Defines the <see cref="IsClosing" /> property.
    /// </summary>
    public static readonly DirectProperty<MessageCard, bool> IsClosingProperty =
        AvaloniaProperty.RegisterDirect<MessageCard, bool>(nameof(IsClosing), o => o.IsClosing);

    /// <summary>
    /// Defines the <see cref="IsClosed" /> property.
    /// </summary>
    public static readonly DirectProperty<MessageCard, bool> IsClosedProperty =
        AvaloniaProperty.RegisterDirect<MessageCard, bool>(nameof(IsClosed), card => card.IsClosed);

    /// <summary>
    /// Identifies the <see cref="MessageType" /> property.
    /// </summary>
    public static readonly StyledProperty<MessageType> MessageTypeProperty =
        AvaloniaProperty.Register<MessageCard, MessageType>(nameof(MessageType));

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<MessageCard, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="Message" /> property.
    /// </summary>
    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<MessageCard, string>(nameof(Message));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<MessageCard>();

    /// <summary>
    /// Identifies the <see cref="EnterMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> EnterMotionProperty =
        AvaloniaProperty.Register<MessageCard, AbstractMotion?>(nameof(EnterMotion));

    /// <summary>
    /// Identifies the <see cref="LeaveMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> LeaveMotionProperty =
        AvaloniaProperty.Register<MessageCard, AbstractMotion?>(nameof(LeaveMotion));

    /// <summary>
    /// Defines the <see cref="BoxShadow" /> property. The card frame projects it onto the template's
    /// frame border, so the implicit <c>root</c> Semantic Part can express the upstream card shadow.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<MessageCard>();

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
    /// Tells that the card is closing. <see cref="Close" /> sets it and nothing resets it: it turns
    /// <see langword="true" /> when the close starts and stays so after the card is closed.
    /// </summary>
    public bool IsClosing
    {
        get => _isClosing;
        private set => SetAndRaise(IsClosingProperty, ref _isClosing, value);
    }

    private bool _isClosed;

    /// <summary>
    /// Gets whether the close motion has finished. Without motion, closing completes synchronously.
    /// The card raises <see cref="MessageClosed" /> once after this becomes true.
    /// </summary>
    public bool IsClosed
    {
        get => _isClosed;
        private set => SetAndRaise(IsClosedProperty, ref _isClosed, value);
    }

    /// <summary>
    /// The kind of message. It selects the status icon that the card shows while <see cref="Icon" /> is
    /// <see langword="null" />, and the colors of the card.
    /// </summary>
    public MessageType MessageType
    {
        get => GetValue(MessageTypeProperty);
        set => SetValue(MessageTypeProperty, value);
    }

    /// <summary>
    /// An optional custom icon. A null value shows the status icon of the current
    /// <see cref="MessageType" /> without replacing the caller's binding.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// The text shown in the body of the card.
    /// </summary>
    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>
    /// Controls whether the card plays an entry motion when it appears and a close motion when it closes; both use
    /// <see cref="Position" /> and <see cref="OpenCloseMotionDuration" />. With <see langword="false" /> the card is
    /// shown and closed at once. The theme takes the value from the <c>EnableMotion</c> design Token, and
    /// <see cref="WindowMessageManager" /> relays its own value to every card it shows.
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
    /// Gets or sets the shadow painted on the card frame.
    /// </summary>
    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Defines the <see cref="MessageClosed" /> event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> MessageClosedEvent =
        RoutedEvent.Register<MessageCard, RoutedEventArgs>(nameof(MessageClosed), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised after <see cref="IsClosed" /> became <see langword="true" />, that is, when the close has completed.
    /// <see cref="WindowMessageManager" /> handles it by removing the card and then running the close callback of
    /// the message. The event bubbles up.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? MessageClosed
    {
        add => AddHandler(MessageClosedEvent, value);
        remove => RemoveHandler(MessageClosedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<MessageCard, NotificationPosition> PositionProperty =
        AvaloniaProperty.RegisterDirect<MessageCard, NotificationPosition>(
            nameof(Position),
            card => card.Position,
            (card, value) => card.Position = value);

    internal static readonly DirectProperty<MessageCard, TimeSpan> OpenCloseMotionDurationProperty =
        AvaloniaProperty.RegisterDirect<MessageCard, TimeSpan>(nameof(OpenCloseMotionDuration),
            o => o.OpenCloseMotionDuration,
            (o, v) => o.OpenCloseMotionDuration = v);

    internal static readonly DirectProperty<MessageCard, PathIcon?> EffectiveIconProperty =
        AvaloniaProperty.RegisterDirect<MessageCard, PathIcon?>(nameof(EffectiveIcon), card => card.EffectiveIcon);

    private NotificationPosition _position = NotificationPosition.TopCenter;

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
    /// Callback that runs once the card has closed. <see cref="WindowMessageManager" /> sets it to avoid a lambda
    /// closure.
    /// </summary>
    internal Action? OnClose { get; set; }

    internal Action<IFeedbackStackItem, bool>? HoverChanged { get; set; }

    internal void ReleaseOwner()
    {
        _motionCoordinator.Dispose();
        HoverChanged = null;
        OnClose = null;
    }

    #endregion

    private bool _isStackVisible = true;
    private readonly FeedbackCardMotionCoordinator _motionCoordinator;
    private Control? _motionTarget;

    /// <summary>
    /// Creates an information card with no custom icon.
    /// </summary>
    public MessageCard()
    {
        _motionCoordinator = new FeedbackCardMotionCoordinator(CompleteCloseMotion, SelectMotion);
        UpdatePseudoClasses();
    }

    /// <summary>
    /// Starts dismissal once. The stack makes room for other cards immediately.
    /// With motion disabled, the card raises <see cref="MessageClosed" /> before this method returns.
    /// </summary>
    public void Close()
    {
        if (IsClosing)
        {
            return;
        }

        IsClosing = true;
        InvalidateFeedbackStackMeasure();
        _motionCoordinator.StartClose(IsClosed, IsMotionEnabled, Position, OpenCloseMotionDuration);
    }

    /// <summary>
    /// Reports through <see cref="HoverChanged" /> that the pointer is over the card, which lets the owner pause the
    /// expiry of the card. Calls the base method first.
    /// </summary>
    protected override void OnPointerEntered(Avalonia.Input.PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        HoverChanged?.Invoke(this, true);
    }

    /// <summary>
    /// Reports through <see cref="HoverChanged" /> that the pointer left the card. Calls the base method first.
    /// </summary>
    protected override void OnPointerExited(Avalonia.Input.PointerEventArgs e)
    {
        base.OnPointerExited(e);
        HoverChanged?.Invoke(this, false);
    }

    /// <summary>
    /// Handles dismissal requests and updates the status independently of attachment.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsCloseRequestedProperty && change.GetNewValue<bool>())
        {
            Close();
        }
        else if (change.Property == MessageTypeProperty || change.Property == IconProperty)
        {
            if (change.Property == MessageTypeProperty)
            {
                UpdatePseudoClasses();
            }
            // Resolve the initial icon in OnApplyTemplate so changes made before the template
            // exists do not create status icons that the presenter will never display.
            EffectiveIcon = VisualChildren.Count == 0 ? null : Icon ?? CreateDefaultIcon();
        }
        else if (change.Property == IsMotionEnabledProperty ||
                 change.Property == PositionProperty ||
                 change.Property == OpenCloseMotionDurationProperty)
        {
            UpdateMotionConfiguration();
        }
    }

    /// <summary>
    /// Resolves the initial icon and connects the frame to the motion coordinator.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        EffectiveIcon ??= Icon ?? CreateDefaultIcon();
        _motionTarget = e.NameScope.Find<Control>("PART_Frame");
        ApplyMotionTarget();
    }

    /// <summary>
    /// Hands the motion target back to the motion coordinator, because detaching released it. Calls the base
    /// method first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ApplyMotionTarget();
    }

    /// <summary>
    /// Releases the motion target before the base method is called. A card that is closing is closed at once here.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _motionCoordinator.DetachTarget(IsClosing, IsClosed);
        base.OnDetachedFromVisualTree(e);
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
            }
        }
    }

    object? IFeedbackStackItem.Request { get; set; }

    bool IFeedbackStackItem.IsProgressVisible => false;

    void IFeedbackLifetimeItem.RequestClose()
    {
        Close();
    }

    void IFeedbackLifetimeItem.UpdateRemaining(TimeSpan remaining)
    {
    }

    #endregion

    private void InvalidateFeedbackStackMeasure()
    {
        InvalidateMeasure();
        if (this.GetVisualParent() is Control parent)
        {
            parent.InvalidateMeasure();
        }
    }

    private AbstractMotion? SelectMotion(bool entering) => ComponentMotionSelection.Resolve(this,
        entering ? EnterMotionProperty : LeaveMotionProperty, entering ? MotionSlot.MessageEnter : MotionSlot.MessageLeave);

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

    private void UpdateMotionConfiguration()
    {
        _motionCoordinator.UpdateConfiguration(IsClosing, IsClosed, IsMotionEnabled, Position, OpenCloseMotionDuration);
    }

    private void CompleteCloseMotion()
    {
        IsClosed = true;
        UpdateMotionConfiguration();
        RaiseEvent(new RoutedEventArgs(MessageClosedEvent));
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(MessageCardPseudoClass.Error, MessageType == MessageType.Error);
        PseudoClasses.Set(MessageCardPseudoClass.Information, MessageType == MessageType.Information);
        PseudoClasses.Set(MessageCardPseudoClass.Success, MessageType == MessageType.Success);
        PseudoClasses.Set(MessageCardPseudoClass.Warning, MessageType == MessageType.Warning);
        PseudoClasses.Set(MessageCardPseudoClass.Loading, MessageType == MessageType.Loading);
    }

    private PathIcon? CreateDefaultIcon() => MessageType switch
    {
        MessageType.Information => new InfoCircleFilled(),
        MessageType.Success => new CheckCircleFilled(),
        MessageType.Warning => new ExclamationCircleFilled(),
        MessageType.Error => new CloseCircleFilled(),
        MessageType.Loading => new LoadingOutlined { LoadingAnimation = IconAnimation.Spin },
        _ => null
    };
}
