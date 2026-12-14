using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Shows notifications as cards at one edge of a window and closes each of them after its expiration. A manager
/// created with a <see cref="TopLevel" /> installs itself into the feedback layer of that window; one created
/// without a host renders inline wherever the caller places it.
/// </summary>
[TemplatePart("PART_Items", typeof(FeedbackStackPresenter))]
[PseudoClasses(NotificationPseudoClass.TopLeft,
    NotificationPseudoClass.TopRight,
    NotificationPseudoClass.BottomLeft,
    NotificationPseudoClass.BottomRight,
    NotificationPseudoClass.TopCenter,
    NotificationPseudoClass.BottomCenter)]
public partial class WindowNotificationManager : TemplatedControl, INotificationManager, IMotionAwareControl, IDisposable
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Position" /> property.
    /// </summary>
    public static readonly StyledProperty<NotificationPosition> PositionProperty =
        AvaloniaProperty.Register<WindowNotificationManager, NotificationPosition>(
            nameof(Position), NotificationPosition.TopRight);

    /// <summary>
    /// Identifies the <see cref="MaxItems" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxItemsProperty =
        AvaloniaProperty.Register<WindowNotificationManager, int>(nameof(MaxItems));

    /// <summary>
    /// Identifies the <see cref="IsStackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsStackEnabledProperty =
        AvaloniaProperty.Register<WindowNotificationManager, bool>(nameof(IsStackEnabled));

    /// <summary>
    /// Identifies the <see cref="StackThreshold" /> property.
    /// </summary>
    public static readonly StyledProperty<int> StackThresholdProperty =
        AvaloniaProperty.Register<WindowNotificationManager, int>(nameof(StackThreshold), 3);

    /// <summary>
    /// Identifies the <see cref="IsPauseOnHover" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPauseOnHoverProperty =
        AvaloniaProperty.Register<WindowNotificationManager, bool>(nameof(IsPauseOnHover), true);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<WindowNotificationManager>();

    /// <summary>
    /// The window edge where the cards appear; the card list is aligned to that corner or side. The item presenter
    /// and every card shown receive the value, and the card uses it for its entry and close motion. The theme also
    /// derives the default <c>Padding</c> of the manager, which becomes the margin of the card list, from the
    /// value. The default is <see cref="NotificationPosition.TopRight" />.
    /// </summary>
    public NotificationPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    /// <summary>
    /// The greatest number of cards that may be open at the same time. When a notification is shown and more cards
    /// are open, the oldest ones that are not closing are closed until the number fits. A value of <c>0</c> or
    /// less removes the limit; the default is <c>0</c>.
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
    /// The number of open cards that may be listed before they pile up into a stack. The stack is used while more
    /// cards than this are open and <see cref="IsStackEnabled" /> is <see langword="true" />. Values below <c>1</c>
    /// count as <c>1</c>. The default is <c>3</c>.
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
    /// which use it for their motion. The theme takes the value from the <c>EnableMotion</c> design Token. Without
    /// a value from a style or the control it is <see langword="false" />.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    // Position selectors update the theme default, leaving public Padding at normal style priority.
    internal static readonly StyledProperty<Thickness> ThemePaddingProperty =
        AvaloniaProperty.Register<WindowNotificationManager, Thickness>(nameof(ThemePadding));

    internal Thickness ThemePadding
    {
        get => GetValue(ThemePaddingProperty);
        set => SetValue(ThemePaddingProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void RefreshProgress() => _stack.RefreshProgress();

    internal void SetItemPaused(IFeedbackStackItem item, bool isPaused) => _stack.SetItemPaused(item, isPaused);

    #endregion

    private readonly FeedbackStack<NotificationCard> _stack;
    private readonly WindowFeedbackHost? _host;

    /// <summary>
    /// Creates a notification manager for inline use without installing a window layer.
    /// </summary>
    public WindowNotificationManager()
    {
        _stack = new FeedbackStack<NotificationCard>(ReleaseCard);
    }

    /// <summary>
    /// Creates the manager and, when <paramref name="host" /> is not <see langword="null" />, installs it into the
    /// feedback layer of that window, or into the adorner layer of the window while it has no feedback layer. When
    /// neither layer exists yet, the installation is retried later.
    /// </summary>
    /// <param name="host">
    /// The window that hosts the cards. Pass <see langword="null" /> to place the manager in a visual tree yourself.
    /// </param>
    public WindowNotificationManager(TopLevel? host) : this()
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
            _stack.UpdateCards(this, PositionProperty, NotificationCard.PositionProperty);
        }
        else if (change.Property == IsMotionEnabledProperty)
        {
            _stack.UpdateCards(this, IsMotionEnabledProperty, NotificationCard.IsMotionEnabledProperty);
        }
        else if (change.Property == IsPauseOnHoverProperty)
        {
            _stack.SetPauseOnHover(change.GetNewValue<bool>());
        }
    }

    /// <summary>
    /// Adds a card that shows the values of <paramref name="notification" /> and moves the manager to the top of
    /// its host layer. When the expiration of the notification is greater than <see cref="TimeSpan.Zero" />, the
    /// countdown to its automatic close starts; when more cards are open than <see cref="MaxItems" /> allows, the
    /// oldest ones are closed. The values are copied into the card, so changing the notification later has no
    /// effect on it. May be called before the manager is attached to a visual tree; the countdown then starts
    /// when it is attached. Must be called on the UI thread; does nothing after <see cref="Dispose" />.
    /// </summary>
    /// <param name="notification">
    /// The notification to show: its text, type, icon and actions, how long it stays open and its callbacks.
    /// </param>
    /// <param name="classes">
    /// Style classes to add to the card, or <see langword="null" /> to add none.
    /// </param>
    public void Show(INotification notification, string[]? classes = null)
    {
        Dispatcher.VerifyAccess();
        if (_stack.IsDisposed)
        {
            return;
        }

        var expiration = notification.Expiration;
        var card = new NotificationCard(this)
        {
            Title = notification.Title,
            Content = notification.Content,
            Position = Position,
            IsMotionEnabled = IsMotionEnabled,
            Icon = notification.Icon,
            NotificationType = notification.Type,
            Expiration = expiration == TimeSpan.Zero ? null : expiration,
            IsShowProgress = notification.ShowProgress,
            OnClick = notification.OnClick,
            OnClose = notification.OnClose,
            Actions = notification.Actions,
            ActionsTemplate = notification.ActionsTemplate
        };
        if (classes is not null)
        {
            for (var i = 0; i < classes.Length; i++)
            {
                card.Classes.Add(classes[i]);
            }
        }

        card.PointerPressed += OnNotificationPointerPressed;
        card.NotificationClosed += OnNotificationClosed;
        _stack.Add(card, expiration, MaxItems, _host);
    }

    /// <summary>
    /// Closes every card, the newest first; the <see cref="INotification.OnClose" /> callback of a card runs when
    /// its close has completed. Must be called on the UI thread; does nothing after <see cref="Dispose" />.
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

    private static void OnNotificationPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is NotificationCard card)
        {
            card.OnClick?.Invoke();
        }
    }

    private void OnNotificationClosed(object? sender, RoutedEventArgs e)
    {
        if (sender is NotificationCard card)
        {
            _stack.CompleteClose(card);
        }
    }

    private Action? ReleaseCard(NotificationCard card)
    {
        card.PointerPressed -= OnNotificationPointerPressed;
        card.NotificationClosed -= OnNotificationClosed;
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
