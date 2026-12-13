using System.Reactive.Disposables;
using System.Windows.Input;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Data;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A button whose primary part acts as a regular button and whose secondary part opens a <see cref="Flyout" />
/// anchored at it. The primary part shows <see cref="ContentControl.Content" /> and <see cref="Icon" />, the
/// secondary part shows <see cref="OpenIndicator" />.
/// </summary>
[TemplatePart("PART_PrimaryButton", typeof(Button))]
[TemplatePart("PART_SecondaryButton", typeof(Button))]
[PseudoClasses(StdPseudoClass.FlyoutOpen, StdPseudoClass.Pressed)]
public partial class SplitButton : ContentControl,
                                   ICommandSource,
                                   ICustomizableSizeTypeAware,
                                   IInteractionEffectAwareControl,
                                   ICompactSpaceAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="Command" /> property.
    /// </summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        Avalonia.Controls.Button.CommandProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="CommandParameter" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        Avalonia.Controls.Button.CommandParameterProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="Flyout" /> property.
    /// </summary>
    public static readonly StyledProperty<Flyout?> FlyoutProperty =
        AvaloniaProperty.Register<SplitButton, Flyout?>(nameof(Flyout));

    /// <summary>
    /// Identifies the <see cref="HotKey" /> property.
    /// </summary>
    public static readonly StyledProperty<KeyGesture?> HotKeyProperty =
        AvaloniaProperty.Register<SplitButton, KeyGesture?>(nameof(HotKey));

    /// <summary>
    /// Identifies the <see cref="TriggerType" /> property.
    /// </summary>
    public static readonly StyledProperty<FlyoutTriggerType> TriggerTypeProperty =
        FlyoutStateHelper.TriggerTypeProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        ArrowDecoratedBox.IsArrowVisibleProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="IsPointAtCenter" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPointAtCenterProperty =
        Flyout.IsPointAtCenterProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<PlacementMode> PlacementProperty =
        Popup.PlacementProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="PlacementAnchor" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupAnchor> PlacementAnchorProperty =
        Popup.PlacementAnchorProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="PlacementGravity" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupGravity> PlacementGravityProperty =
        Popup.PlacementGravityProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="GutterToFlyout" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GutterToFlyoutProperty =
        AvaloniaProperty.Register<SplitButton, double>(nameof(GutterToFlyout));

    /// <summary>
    /// Identifies the <see cref="MouseEnterDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MouseEnterDelayProperty =
        FlyoutStateHelper.MouseEnterDelayProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="MouseLeaveDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MouseLeaveDelayProperty =
        FlyoutStateHelper.MouseLeaveDelayProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        Button.IconProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="OpenIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> OpenIndicatorProperty =
        AvaloniaProperty.Register<SplitButton, PathIcon?>(nameof(OpenIndicator));

    /// <summary>
    /// Identifies the <see cref="IsDanger" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDangerProperty =
        Button.IsDangerProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="ButtonType" /> property.
    /// </summary>
    public static readonly StyledProperty<ButtonType> ButtonTypeProperty =
        Button.ButtonTypeProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="ShouldUseOverlayPopup" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> ShouldUseOverlayPopupProperty =
        Flyout.ShouldUseOverlayPopupProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Flyout.IsPopupPinnedOpenProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="IsInteractionEffectEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsInteractionEffectEnabledProperty =
        InteractionEffectAwareControlProperty.IsInteractionEffectEnabledProperty.AddOwner<SplitButton>();

    /// <summary>
    /// Identifies the <see cref="SplitSeparatorBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SplitSeparatorBrushProperty =
        AvaloniaProperty.Register<SplitButton, IBrush?>(nameof(SplitSeparatorBrush));

    /// <summary>
    /// The motion the flyout plays when it opens. The value is relayed to the flyout; without a local value the
    /// theme supplies <c>PopupMotionDefaults.DropdownOpen</c>.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// The motion the flyout plays when it closes. The value is relayed to the flyout; without a local value the
    /// theme supplies <c>PopupMotionDefaults.DropdownClose</c>. It is skipped while
    /// <see cref="IsMotionEnabled" /> is <see langword="false" />.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// The command that runs when the primary part is activated and the <see cref="Click" /> event was not marked
    /// handled. It runs only while it can execute with <see cref="CommandParameter" />, and while it cannot the
    /// control is effectively disabled.
    /// </summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>
    /// Gets or sets a parameter to be passed to the <see cref="Command" />.
    /// </summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// The flyout that opens at the secondary part when the input chosen by <see cref="TriggerType" /> occurs. Its
    /// motion, placement and arrow are relayed from the properties of this control.
    /// </summary>
    public Flyout? Flyout
    {
        get => GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>
    /// The keyboard shortcut that activates the primary button, including its cancellable click event.
    /// </summary>
    public KeyGesture? HotKey
    {
        get => GetValue(HotKeyProperty);
        set => SetValue(HotKeyProperty, value);
    }

    /// <summary>
    /// The input that opens and closes the flyout at the secondary part: a click on it, which is the default, the
    /// pointer resting on it and leaving it, timed by <see cref="MouseEnterDelay" /> and
    /// <see cref="MouseLeaveDelay" />, or its keyboard focus. Alt+Down and F4 open the flyout regardless of this
    /// value.
    /// </summary>
    public FlyoutTriggerType TriggerType
    {
        get => GetValue(TriggerTypeProperty);
        set => SetValue(TriggerTypeProperty, value);
    }

    /// <summary>
    /// Whether the flyout draws an arrow that points at the secondary part. The value is relayed to the flyout,
    /// and the arrow is drawn only while <see cref="Placement" />, <see cref="PlacementAnchor" /> and
    /// <see cref="PlacementGravity" /> allow one. The default is <see langword="false" />.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Moves the flyout so that its arrow points at the center of the secondary part. The value is relayed to the
    /// flyout and has an effect only while the arrow is drawn.
    /// </summary>
    public bool IsPointAtCenter
    {
        get => GetValue(IsPointAtCenterProperty);
        set => SetValue(IsPointAtCenterProperty, value);
    }

    /// <summary>
    /// Where the flyout is placed relative to the secondary part. The value is relayed to the flyout as its
    /// requested placement. The default is <c>BottomEdgeAlignedRight</c>.
    /// </summary>
    public PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// The point on the secondary part at which the flyout is placed, refining <see cref="Placement" />. The value
    /// is relayed to the flyout and also decides whether the arrow can be drawn.
    /// </summary>
    public PopupAnchor PlacementAnchor
    {
        get => GetValue(PlacementAnchorProperty);
        set => SetValue(PlacementAnchorProperty, value);
    }

    /// <summary>
    /// The direction in which the flyout opens from <see cref="PlacementAnchor" />, refining
    /// <see cref="Placement" />. The value is relayed to the flyout and also decides whether the arrow can be
    /// drawn.
    /// </summary>
    public PopupGravity PlacementGravity
    {
        get => GetValue(PlacementGravityProperty);
        set => SetValue(PlacementGravityProperty, value);
    }

    /// <summary>
    /// The gap between the control and its flyout, in DIPs. The theme takes the value from the
    /// <c>GutterToFlyout</c> token and the value is relayed to the flyout as its margin to the anchor.
    /// </summary>
    public double GutterToFlyout
    {
        get => GetValue(GutterToFlyoutProperty);
        set => SetValue(GutterToFlyoutProperty, value);
    }

    /// <summary>
    /// The time in milliseconds the pointer must rest on the secondary part before the flyout opens. It applies to
    /// the hover trigger only; 0 opens the flyout at once. The default is 200.
    /// </summary>
    public int MouseEnterDelay
    {
        get => GetValue(MouseEnterDelayProperty);
        set => SetValue(MouseEnterDelayProperty, value);
    }

    /// <summary>
    /// The time in milliseconds the flyout stays open after the pointer has left both the secondary part and the
    /// flyout. It applies to the hover trigger only; 0 closes the flyout at once. The default is 200.
    /// </summary>
    public int MouseLeaveDelay
    {
        get => GetValue(MouseLeaveDelayProperty);
        set => SetValue(MouseLeaveDelayProperty, value);
    }

    /// <summary>
    /// Size of the two buttons. With <see cref="CustomizableSizeType.Custom" />, the buttons share the
    /// padding and font size of the control. Width and minimum width always apply to the pair as a whole.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// The icon of the primary part, forwarded to its button. <see langword="null" /> shows no icon.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// The icon of the secondary part, forwarded to its button. A value that is still <see langword="null" />
    /// when the control is initialized is replaced with the default ellipsis icon.
    /// </summary>
    public PathIcon? OpenIndicator
    {
        get => GetValue(OpenIndicatorProperty);
        set => SetValue(OpenIndicatorProperty, value);
    }

    /// <summary>
    /// Draws both parts in the danger style of their button type. In the primary form it also switches the seam
    /// separator to the danger separator color.
    /// </summary>
    public bool IsDanger
    {
        get => GetValue(IsDangerProperty);
        set => SetValue(IsDangerProperty, value);
    }

    /// <summary>
    /// The visual kind of both buttons. The default is <see cref="ButtonType.Default" />.
    /// <see cref="ButtonType.Primary" /> adds the solid separator.
    /// </summary>
    public ButtonType ButtonType
    {
        get => GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }

    /// <summary>
    /// Switches the motion of the control on or off: the color transitions and the wave animation of both parts,
    /// and the open and close motion of the flyout. The value is forwarded to both buttons and relayed to the
    /// flyout. The theme takes it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the flyout is shown in the overlay layer of the window instead of a native popup window. The value
    /// is relayed to the flyout, which also uses the overlay layer on platforms without native popup windows. The
    /// default is <see langword="true" />.
    /// </summary>
    public bool ShouldUseOverlayPopup
    {
        get => GetValue(ShouldUseOverlayPopupProperty);
        set => SetValue(ShouldUseOverlayPopupProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the flyout popup stays pinned open. Used by
    /// Gallery semantic part previews to keep the cross-visual-root popup materialized.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// Enables the interaction feedback that both parts play when they are interacted with; it runs only while
    /// <see cref="IsMotionEnabled" /> is <see langword="true" />. The value is forwarded to both buttons, and the
    /// theme takes it from the <c>EnableInteractionEffect</c> token.
    /// </summary>
    public bool IsInteractionEffectEnabled
    {
        get => GetValue(IsInteractionEffectEnabledProperty);
        set => SetValue(IsInteractionEffectEnabledProperty, value);
    }

    /// <summary>
    /// Brush of the vertical divider between the primary and secondary action buttons of the split button.
    /// </summary>
    public IBrush? SplitSeparatorBrush
    {
        get => GetValue(SplitSeparatorBrushProperty);
        set => SetValue(SplitSeparatorBrushProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="Click" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<SplitButton, RoutedEventArgs>(
            nameof(Click),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Occurs when the primary part is activated, by pointer, keyboard or shortcut, while the control is
    /// effectively enabled. It is raised before <see cref="Command" /> runs, and a handler that marks the event
    /// handled prevents the command from running.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Click
    {
        add => AddHandler(ClickEvent, value);
        remove => RemoveHandler(ClickEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> UseInsetSeparatorProperty =
        AvaloniaProperty.Register<SplitButton, bool>(nameof(UseInsetSeparator));

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<SplitButton>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<SplitButton>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<SplitButton>();

    internal bool UseInsetSeparator
    {
        get => GetValue(UseInsetSeparatorProperty);
        set => SetValue(UseInsetSeparatorProperty, value);
    }

    internal SpaceItemPosition? CompactSpaceItemPosition
    {
        get => GetValue(CompactSpaceItemPositionProperty);
        set => SetValue(CompactSpaceItemPositionProperty, value);
    }

    internal Orientation CompactSpaceOrientation
    {
        get => GetValue(CompactSpaceOrientationProperty);
        set => SetValue(CompactSpaceOrientationProperty, value);
    }

    internal bool IsUsedInCompactSpace
    {
        get => GetValue(IsUsedInCompactSpaceProperty);
        set => SetValue(IsUsedInCompactSpaceProperty, value);
    }

    #endregion

    private readonly FlyoutStateHelper _flyoutStateHelper = new();
    private Button? _primaryButton;
    private Button? _secondaryButton;
    private CompositeDisposable? _flyoutBindings;
    private PrimaryHotKey? _hotKey;
    private bool _commandCanExecute = true;
    private Key? _pressedKey;

    static SplitButton()
    {
        PlacementProperty.OverrideDefaultValue<SplitButton>(PlacementMode.BottomEdgeAlignedRight);
        IsArrowVisibleProperty.OverrideDefaultValue<SplitButton>(false);
        HorizontalAlignmentProperty.OverrideDefaultValue<SplitButton>(HorizontalAlignment.Left);
        VerticalAlignmentProperty.OverrideDefaultValue<SplitButton>(VerticalAlignment.Top);
    }

    /// <summary>
    /// Creates a split button whose secondary action is triggered by click by default.
    /// </summary>
    public SplitButton()
    {
        _flyoutStateHelper.FlyoutAboutToShow += HandleFlyoutAboutToShow;
        _flyoutStateHelper.FlyoutOpened      += HandleFlyoutOpened;
        _flyoutStateHelper.FlyoutClosed      += HandleFlyoutClosed;
        _flyoutStateHelper.TriggerType        = TriggerType;
        _flyoutStateHelper.MouseEnterDelay    = MouseEnterDelay;
        _flyoutStateHelper.MouseLeaveDelay    = MouseLeaveDelay;
    }

    /// <summary>
    /// Also disables the control while <see cref="Command" /> cannot execute with
    /// <see cref="CommandParameter" />.
    /// </summary>
    protected override bool IsEnabledCore => base.IsEnabledCore && _commandCanExecute;

    /// <summary>
    /// Calls the base method and then replaces a <see langword="null" /> <see cref="OpenIndicator" /> with the
    /// default ellipsis icon.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (OpenIndicator == null)
        {
            SetCurrentValue(OpenIndicatorProperty, new EllipsisOutlined());
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseAnchor();
        if (_primaryButton is not null)
        {
            _primaryButton.Click -= HandlePrimaryButtonClick;
        }

        base.OnApplyTemplate(e);
        _primaryButton   = e.NameScope.Find<Button>("PART_PrimaryButton");
        _secondaryButton = e.NameScope.Find<Button>("PART_SecondaryButton");
        if (_primaryButton is not null)
        {
            _primaryButton.Click += HandlePrimaryButtonClick;
        }
        AttachAnchor();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateHotKey();
        AttachAnchor();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _hotKey?.Dispose();
        _hotKey = null;
        ReleaseAnchor();
        _pressedKey = null;
        UpdatePseudoClasses();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        if (Command is { } command)
        {
            command.CanExecuteChanged += HandleCanExecuteChanged;
        }
        UpdateCommandState();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        if (Command is { } command)
        {
            command.CanExecuteChanged -= HandleCanExecuteChanged;
        }
        base.OnDetachedFromLogicalTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CommandProperty && this.IsAttachedToLogicalTree())
        {
            var (previous, current) = change.GetOldAndNewValue<ICommand?>();
            if (previous is not null)
            {
                previous.CanExecuteChanged -= HandleCanExecuteChanged;
            }
            if (current is not null)
            {
                current.CanExecuteChanged += HandleCanExecuteChanged;
            }
            UpdateCommandState();
        }
        else if (change.Property == CommandParameterProperty && this.IsAttachedToLogicalTree())
        {
            UpdateCommandState();
        }
        else if (change.Property == HotKeyProperty)
        {
            UpdateHotKey();
        }
        else if (change.Property == FlyoutProperty)
        {
            ReleaseAnchor();
            AttachAnchor();
        }
        else if (change.Property == TriggerTypeProperty)
        {
            _flyoutStateHelper.TriggerType = TriggerType;
        }
        else if (change.Property == MouseEnterDelayProperty)
        {
            _flyoutStateHelper.MouseEnterDelay = MouseEnterDelay;
        }
        else if (change.Property == MouseLeaveDelayProperty)
        {
            _flyoutStateHelper.MouseLeaveDelay = MouseLeaveDelay;
        }
        else if (change.Property == IsEffectivelyEnabledProperty)
        {
            _hotKey?.NotifyCanExecuteChanged();
            if (IsPopupPinnedOpen)
            {
                UpdatePinnedOpen();
            }
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            UpdatePinnedOpen();
        }
        else if (change.Property == CornerRadiusProperty || change.Property == UseInsetSeparatorProperty ||
                 change.Property == CompactSpaceItemPositionProperty || change.Property == CompactSpaceOrientationProperty ||
                 change.Property == IsUsedInCompactSpaceProperty)
        {
            ConfigureButtonCornerRadius(Bounds.Height);
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        ConfigureButtonCornerRadius(finalSize.Height);
        return base.ArrangeOverride(finalSize);
    }

    /// <summary>
    /// Reflects the current anchor and keyboard gesture in the control's pseudo-classes.
    /// </summary>
    protected void UpdatePseudoClasses()
    {
        PseudoClasses.Set(StdPseudoClass.FlyoutOpen, IsFlyoutOpen);
        PseudoClasses.Set(StdPseudoClass.Pressed, _pressedKey is not null);
    }

    /// <summary>
    /// Opens the flyout immediately at the secondary button.
    /// </summary>
    protected void OpenFlyout()
    {
        if (IsEffectivelyEnabled && !IsFlyoutOpen)
        {
            _flyoutStateHelper.ShowFlyout(immediately: true);
        }
    }

    /// <summary>
    /// Closes the flyout if this control is its current anchor.
    /// </summary>
    protected void CloseFlyout()
    {
        if (IsFlyoutOpen)
        {
            _flyoutStateHelper.HideFlyout(immediately: true);
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        // A focused template Button owns its complete gesture, including Enter on key down.
        if (IsFocused && IsEffectivelyEnabled && e.Key is Key.Space or Key.Enter)
        {
            _pressedKey = e.Key;
            UpdatePseudoClasses();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (_pressedKey == e.Key)
        {
            _pressedKey = null;
            UpdatePseudoClasses();
            if (IsFocused && IsEffectivelyEnabled)
            {
                OnClickPrimary(null);
                e.Handled = true;
            }
        }
        else if (IsEffectivelyEnabled && Flyout is not null &&
                 (e.Key == Key.F4 || e.Key == Key.Down && e.KeyModifiers.HasFlag(KeyModifiers.Alt)))
        {
            OpenFlyout();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && IsFlyoutOpen)
        {
            CloseFlyout();
            e.Handled = true;
        }
        base.OnKeyUp(e);
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        _pressedKey = null;
        UpdatePseudoClasses();
        base.OnLostFocus(e);
    }

    /// <summary>
    /// Raises <see cref="Click" /> once and runs the current command unless the event was handled.
    /// </summary>
    /// <param name="e">
    /// The primary button event, or <see langword="null" /> for a shortcut or a gesture on the owner.
    /// </param>
    protected virtual void OnClickPrimary(RoutedEventArgs? e)
    {
        if (!IsEffectivelyEnabled)
        {
            return;
        }
        var args = new RoutedEventArgs(ClickEvent);
        RaiseEvent(args);
        if (!args.Handled && IsEffectivelyEnabled && Command is { } command)
        {
            var parameter = CommandParameter;
            if (command.CanExecute(parameter))
            {
                command.Execute(parameter);
            }
        }
    }

    /// <summary>
    /// Invoked when the split button's flyout is opened.
    /// </summary>
    protected virtual void OnFlyoutOpened()
    {
    }

    /// <summary>
    /// Invoked when the split button's flyout is closed.
    /// </summary>
    protected virtual void OnFlyoutClosed()
    {
    }

    /// <summary>
    /// Called through <c>ICompactSpaceAware</c> while the control sits in a compact <c>Space</c>: it returns the
    /// left border thickness in a horizontal space and the top border thickness in a vertical one, and 0 while
    /// the control is not used in a compact space.
    /// </summary>
    protected virtual double GetBorderThicknessForCompactSpace()
    {
        if (!IsUsedInCompactSpace)
        {
            return 0.0;
        }

        return CompactSpaceOrientation == Orientation.Horizontal ? BorderThickness.Left : BorderThickness.Top;
    }

    #region 实现 ICommandSource 接口

    void ICommandSource.CanExecuteChanged(object sender, EventArgs e) => UpdateCommandState();

    #endregion

    #region 实现 ICompactSpaceAware 接口

    void ICompactSpaceAware.NotifyPositionChange(SpaceItemPosition? position)
    {
        IsUsedInCompactSpace     = position != null;
        CompactSpaceItemPosition = position;
    }

    void ICompactSpaceAware.NotifyOrientationChange(Orientation orientation)
    {
        CompactSpaceOrientation = orientation;
    }

    double ICompactSpaceAware.GetBorderThickness() => GetBorderThicknessForCompactSpace();

    #endregion

    private bool IsFlyoutOpen => _secondaryButton is not null &&
        _flyoutStateHelper.Flyout is { IsOpen: true } flyout && ReferenceEquals(flyout.Target, _secondaryButton);

    private void HandleCanExecuteChanged(object? sender, EventArgs e) => UpdateCommandState();

    private void UpdateCommandState()
    {
        var canExecute = Command?.CanExecute(CommandParameter) ?? true;
        if (_commandCanExecute != canExecute)
        {
            _commandCanExecute = canExecute;
            UpdateIsEffectivelyEnabled();
        }
    }

    private void UpdateHotKey()
    {
        _hotKey?.Dispose();
        _hotKey = HotKey is { } gesture && TopLevel.GetTopLevel(this) is { } root
            ? new PrimaryHotKey(this, root, gesture)
            : null;
    }

    private void HandlePrimaryButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        OnClickPrimary(e);
    }

    private void ConfigureButtonCornerRadius(double height)
    {
        var effectiveCornerRadius = CompactSpace.CalculateEffectiveCornerRadius(
            CornerRadius,
            IsUsedInCompactSpace,
            CompactSpaceItemPosition,
            CompactSpaceOrientation);

        if (UseInsetSeparator && height > 0)
        {
            var cap = height / 2;
            effectiveCornerRadius = new CornerRadius(
                Math.Min(effectiveCornerRadius.TopLeft, cap),
                Math.Min(effectiveCornerRadius.TopRight, cap),
                Math.Min(effectiveCornerRadius.BottomRight, cap),
                Math.Min(effectiveCornerRadius.BottomLeft, cap));
        }

        var primaryButtonCornerRadius = new CornerRadius(effectiveCornerRadius.TopLeft,
            0,
            0,
            effectiveCornerRadius.BottomLeft);

        var secondaryButtonCornerRadius = new CornerRadius(0,
            effectiveCornerRadius.TopRight,
            effectiveCornerRadius.BottomRight,
            0);

        // The split radii go to the inner Buttons' internal host radius: their public CornerRadius keeps the Button
        // theme and user values, and the template frames follow the split shape.
        if (_primaryButton is { } primary && primary.HostCornerRadius != primaryButtonCornerRadius)
        {
            primary.HostCornerRadius = primaryButtonCornerRadius;
        }
        if (_secondaryButton is { } secondary && secondary.HostCornerRadius != secondaryButtonCornerRadius)
        {
            secondary.HostCornerRadius = secondaryButtonCornerRadius;
        }
    }

    private void AttachAnchor()
    {
        if (_secondaryButton is null || Flyout is null ||
            !this.IsAttachedToVisualTree() || _flyoutStateHelper.AnchorTarget is not null)
        {
            return;
        }

        _flyoutStateHelper.AnchorTarget = _secondaryButton;
        _flyoutStateHelper.Flyout = Flyout;
        _flyoutStateHelper.NotifyAttachedToVisualTree();
        UpdatePseudoClasses();
        UpdatePinnedOpen();
    }

    private void ReleaseAnchor()
    {
        LayoutUpdated -= HandlePinnedLayout;
        if (_flyoutStateHelper.Flyout is not Flyout flyout)
        {
            return;
        }

        _flyoutStateHelper.NotifyDetachedFromVisualTree();
        _flyoutStateHelper.AnchorTarget = null;
        _flyoutStateHelper.Flyout = null;
        UpdatePseudoClasses();
        try
        {
            if (ReferenceEquals(flyout.Target, _secondaryButton))
            {
                flyout.CloseForLifecycle();
            }
        }
        finally
        {
            ReleaseFlyoutBindings(flyout);
        }
    }

    private void HandleFlyoutAboutToShow(object? sender, EventArgs e)
    {
        if (_flyoutStateHelper.Flyout is not Flyout flyout || ReferenceEquals(flyout.MotionConfigurationOwner, this))
        {
            return;
        }

        // A shared flyout takes its configuration from the opening anchor. An inactive
        // sibling must neither replace these bindings on attach nor close it on detach.
        if (flyout.MotionConfigurationOwner is SplitButton previous)
        {
            previous.ReleaseFlyoutBindings(flyout);
        }

        // The replaceable flyout is outside the ControlTemplate. Keep one set of
        // one-way relays across reopens until the anchor or its ownership changes.
        var bindings = new CompositeDisposable(11);
        _flyoutBindings = bindings;
        try
        {
            flyout.SetMotionConfigurationOwner(this);
            Relay(OpenMotionProperty);
            Relay(CloseMotionProperty);
            Relay(PlacementProperty, Flyout.RequestedPlacementProperty);
            Relay(PlacementAnchorProperty);
            Relay(PlacementGravityProperty);
            Relay(IsArrowVisibleProperty);
            Relay(IsPointAtCenterProperty);
            Relay(GutterToFlyoutProperty, Flyout.MarginToAnchorProperty);
            Relay(IsMotionEnabledProperty);
            Relay(ShouldUseOverlayPopupProperty);
            Relay(IsPopupPinnedOpenProperty);
        }
        catch
        {
            if (ReferenceEquals(bindings, _flyoutBindings))
            {
                ReleaseFlyoutBindings(flyout);
            }
            throw;
        }

        void Relay(AvaloniaProperty source, AvaloniaProperty? target = null)
        {
            // Publishing a value can synchronously replace the flyout.
            if (!bindings.IsDisposed)
            {
                bindings.Add(BindUtils.RelayBind(this, source, flyout, target));
            }
        }
    }

    private void ReleaseFlyoutBindings(Flyout flyout)
    {
        if (!ReferenceEquals(flyout.MotionConfigurationOwner, this))
        {
            return;
        }

        var bindings = _flyoutBindings;
        _flyoutBindings = null;
        try
        {
            bindings?.Dispose();
        }
        finally
        {
            flyout.ClearMotionConfigurationOwner(this);
        }
    }

    private void HandleFlyoutOpened(object? sender, EventArgs e)
    {
        if (IsFlyoutOpen)
        {
            LayoutUpdated -= HandlePinnedLayout;
            UpdatePseudoClasses();
            OnFlyoutOpened();
        }
    }

    private void HandleFlyoutClosed(object? sender, EventArgs e)
    {
        if (_secondaryButton is not null && ReferenceEquals(_flyoutStateHelper.Flyout?.Target, _secondaryButton))
        {
            UpdatePseudoClasses();
            OnFlyoutClosed();
            if (IsPopupPinnedOpen)
            {
                UpdatePinnedOpen();
            }
        }
    }

    private void UpdatePinnedOpen()
    {
        LayoutUpdated -= HandlePinnedLayout;
        if (IsPopupPinnedOpen && _flyoutStateHelper.Flyout is not null && !IsFlyoutOpen && IsEffectivelyEnabled)
        {
            LayoutUpdated += HandlePinnedLayout;
            InvalidateArrange();
        }
    }

    private void HandlePinnedLayout(object? sender, EventArgs e)
    {
        if (_secondaryButton is { IsEffectivelyVisible: true, IsArrangeValid: true })
        {
            LayoutUpdated -= HandlePinnedLayout;
            OpenFlyout();
        }
    }

    // A template Button restores its cached gesture on reattachment, even when the
    // owner changed HotKey while detached. The window binding belongs to the owner
    // and must route through Click so a handled event can still cancel the command.
    private sealed class PrimaryHotKey : KeyBinding, ICommand, IDisposable
    {
        private readonly SplitButton _owner;
        private readonly TopLevel _root;

        internal PrimaryHotKey(SplitButton owner, TopLevel root, KeyGesture gesture)
        {
            _owner = owner;
            _root = root;
            Gesture = gesture;
            Command = this;
            root.KeyBindings.Add(this);
        }

        public event EventHandler? CanExecuteChanged;

        internal void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

        public bool CanExecute(object? parameter) => _owner.IsEffectivelyEnabled;

        public void Execute(object? parameter) => _owner.OnClickPrimary(null);

        public void Dispose() => _root.KeyBindings.Remove(this);
    }
}
