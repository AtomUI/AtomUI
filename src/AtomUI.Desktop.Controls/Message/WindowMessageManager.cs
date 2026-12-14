using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Shows transient messages at an edge of a window. Each message becomes a <see cref="MessageCard" /> that is
/// listed or folded into a stack with the other cards, and that closes by itself after its expiration. A manager
/// created with a <see cref="TopLevel" /> installs itself into the feedback layer of that window.
/// </summary>
[TemplatePart("PART_Items", typeof(FeedbackStackPresenter))]
[PseudoClasses(NotificationPseudoClass.TopLeft,
    NotificationPseudoClass.TopRight,
    NotificationPseudoClass.BottomLeft,
    NotificationPseudoClass.BottomRight,
    NotificationPseudoClass.TopCenter,
    NotificationPseudoClass.BottomCenter)]
public partial class WindowMessageManager : TemplatedControl, IMessageManager, IMotionAwareControl, IDisposable
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Position" /> property.
    /// </summary>
    public static readonly StyledProperty<NotificationPosition> PositionProperty =
        AvaloniaProperty.Register<WindowMessageManager, NotificationPosition>(
            nameof(Position), NotificationPosition.TopCenter);

    /// <summary>
    /// Identifies the <see cref="MaxItems" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxItemsProperty =
        AvaloniaProperty.Register<WindowMessageManager, int>(nameof(MaxItems));

    /// <summary>
    /// Identifies the <see cref="IsStackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsStackEnabledProperty =
        AvaloniaProperty.Register<WindowMessageManager, bool>(nameof(IsStackEnabled));

    /// <summary>
    /// Identifies the <see cref="StackThreshold" /> property.
    /// </summary>
    public static readonly StyledProperty<int> StackThresholdProperty =
        AvaloniaProperty.Register<WindowMessageManager, int>(nameof(StackThreshold), 3);

    /// <summary>
    /// Identifies the <see cref="IsPauseOnHover" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPauseOnHoverProperty =
        AvaloniaProperty.Register<WindowMessageManager, bool>(nameof(IsPauseOnHover), true);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<WindowMessageManager>();

    /// <summary>
    /// The window edge at which the messages appear; the cards are laid out from that edge. The item presenter and
    /// every card shown receive the value, and the card uses it for its entry and close motion. The default is
    /// <see cref="NotificationPosition.TopCenter" />.
    /// </summary>
    public NotificationPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    /// <summary>
    /// The greatest number of cards that may be open at the same time. When a message is shown and more cards are
    /// open, the oldest ones that are not closing are closed until the number fits. A value of <c>0</c> or less
    /// removes the limit; the default is <c>0</c>.
    /// </summary>
    public int MaxItems
    {
        get => GetValue(MaxItemsProperty);
        set => SetValue(MaxItemsProperty, value);
    }

    /// <summary>
    /// Lets the cards pile up into a stack while more than <see cref="StackThreshold" /> of them are open, instead
    /// of listing every card. The value is passed to the item presenter. The default is <see langword="false" />.
    /// </summary>
    public bool IsStackEnabled
    {
        get => GetValue(IsStackEnabledProperty);
        set => SetValue(IsStackEnabledProperty, value);
    }

    /// <summary>
    /// The number of open cards that may be listed before they pile up into a stack, which is used while more cards
    /// than this are open and <see cref="IsStackEnabled" /> is <see langword="true" />. Values below <c>1</c> count
    /// as <c>1</c>. The default is <c>3</c>.
    /// </summary>
    public int StackThreshold
    {
        get => GetValue(StackThresholdProperty);
        set => SetValue(StackThresholdProperty, value);
    }

    /// <summary>
    /// Pauses expiry under the pointer. With stacking enabled this includes all cards, even in the gaps
    /// between them. Otherwise only the hovered card pauses. Changes take effect under a stationary pointer.
    /// The default is <see langword="true" />.
    /// </summary>
    public bool IsPauseOnHover
    {
        get => GetValue(IsPauseOnHoverProperty);
        set => SetValue(IsPauseOnHoverProperty, value);
    }

    /// <summary>
    /// Controls whether the cards animate. The value is relayed to the item presenter and to every card shown,
    /// which use it for their motion. The theme takes the value from the <c>EnableMotion</c> design Token; without a
    /// value from a style or the control it is <see langword="false" />.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    private readonly FeedbackStack<MessageCard> _stack;
    private readonly WindowFeedbackHost? _host;

    static WindowMessageManager()
    {
        HorizontalAlignmentProperty.OverrideDefaultValue<WindowMessageManager>(HorizontalAlignment.Stretch);
        VerticalAlignmentProperty.OverrideDefaultValue<WindowMessageManager>(VerticalAlignment.Stretch);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WindowMessageManager" /> class without a host.
    /// The manager is not installed into any layer; it renders inline wherever the caller places it,
    /// which is the AtomUI equivalent of rendering a message list in a local container instead of the
    /// window feedback layer. This also makes the control declaratively usable from XAML, mirroring
    /// <see cref="WindowNotificationManager" />.
    /// </summary>
    public WindowMessageManager()
    {
        _stack = new FeedbackStack<MessageCard>(ReleaseCard);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WindowMessageManager" /> class.
    /// </summary>
    /// <param name="host">
    /// The TopLevel that will host the control. Pass <c>null</c> to skip installing
    /// the manager into a TopLevel layer; the manager then renders inline wherever the caller places it.
    /// </param>
    public WindowMessageManager(TopLevel? host) : this()
    {
        if (host is not null)
        {
            _host = new WindowFeedbackHost(this, host);
        }
    }

    /// <summary>
    /// Moves the card collection from the old presenter to the new <c>PART_Items</c> after the base call.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _stack.SetPresenter(null);
        base.OnApplyTemplate(e);
        _stack.SetPresenter(e.NameScope.Find<FeedbackStackPresenter>("PART_Items"));
        UpdatePseudoClasses(Position);
    }

    /// <summary>
    /// Resumes card deadlines after the base call.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _stack.Attach();
    }

    /// <summary>
    /// Pauses deadlines before the base call. Cards close after detach unless the manager has reattached.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _stack.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Updates card placement, motion and the current hover policy after the base call.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PositionProperty)
        {
            UpdatePseudoClasses(Position);
            _stack.UpdateCards(this, PositionProperty, MessageCard.PositionProperty);
        }
        else if (change.Property == IsMotionEnabledProperty)
        {
            _stack.UpdateCards(this, IsMotionEnabledProperty, MessageCard.IsMotionEnabledProperty);
        }
        else if (change.Property == IsPauseOnHoverProperty)
        {
            _stack.SetPauseOnHover(change.GetNewValue<bool>());
        }
    }

    /// <summary>
    /// Shows a message as a new <see cref="MessageCard" /> and closes the oldest cards beyond
    /// <see cref="MaxItems" />. A message with a positive expiration closes by itself after that time. Does nothing
    /// after <see cref="Dispose" />.
    /// </summary>
    /// <param name="message">
    /// The message to show: its type, icon and text, how long it stays open and the callback to run once it closed.
    /// </param>
    /// <param name="classes">
    /// Style classes to add to the card, or <see langword="null" /> to add none.
    /// </param>
    public void Show(IMessage message, string[]? classes = null)
    {
        Dispatcher.VerifyAccess();
        if (_stack.IsDisposed)
        {
            return;
        }

        var card = new MessageCard
        {
            Position = Position,
            IsMotionEnabled = IsMotionEnabled,
            Icon = message.Icon,
            Message = message.Content,
            MessageType = message.Type,
            OnClose = message.OnClose,
            HoverChanged = _stack.SetItemPaused
        };
        if (classes is not null)
        {
            for (var i = 0; i < classes.Length; i++)
            {
                card.Classes.Add(classes[i]);
            }
        }

        card.MessageClosed += OnMessageClosed;
        _stack.Add(card, message.Expiration, MaxItems, _host);
    }

    /// <summary>
    /// Closes every card, the newest first. A card leaves the manager when its close has completed. Must be called
    /// on the UI thread; does nothing after <see cref="Dispose" />.
    /// </summary>
    public void DestroyAll()
    {
        Dispatcher.VerifyAccess();
        _stack.DestroyAll();
    }

    /// <summary>
    /// Releases the manager. Every card is dropped without a close motion and without running its close callback,
    /// the expiry timers stop, and the manager is removed from the host layer. Later calls of <see cref="Show" />
    /// and <see cref="DestroyAll" /> do nothing.
    /// </summary>
    public void Dispose()
    {
        _stack.Dispose();
        _host?.Dispose();
    }

    private void OnMessageClosed(object? sender, RoutedEventArgs e)
    {
        if (sender is MessageCard card)
        {
            _stack.CompleteClose(card);
        }
    }

    private Action? ReleaseCard(MessageCard card)
    {
        card.MessageClosed -= OnMessageClosed;
        var callback = card.OnClose;
        card.ReleaseOwner();
        return callback;
    }

    private void UpdatePseudoClasses(NotificationPosition position)
    {
        PseudoClasses.Set(NotificationPseudoClass.TopLeft, position == NotificationPosition.TopLeft);
        PseudoClasses.Set(NotificationPseudoClass.TopRight, position == NotificationPosition.TopRight);
        PseudoClasses.Set(NotificationPseudoClass.BottomLeft, position == NotificationPosition.BottomLeft);
        PseudoClasses.Set(NotificationPseudoClass.BottomRight, position == NotificationPosition.BottomRight);
        PseudoClasses.Set(NotificationPseudoClass.TopCenter, position == NotificationPosition.TopCenter);
        PseudoClasses.Set(NotificationPseudoClass.BottomCenter, position == NotificationPosition.BottomCenter);
    }
}
