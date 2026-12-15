using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Icons.AntDesign;
using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using ControlList = Avalonia.Controls.Controls;

/// <summary>
/// The side of the trigger button of a float button group at which the menu of items opens.
/// </summary>
public enum FloatButtonGroupMenuPlacement
{
    /// <summary>
    /// The menu opens above the trigger button, which stacks the items vertically. This is the value in effect when
    /// the menu placement is unset.
    /// </summary>
    Top,
    /// <summary>
    /// The menu opens below the trigger button, which stacks the items vertically.
    /// </summary>
    Bottom,
    /// <summary>
    /// The menu opens to the left of the trigger button, which lays the items out horizontally.
    /// </summary>
    Left,
    /// <summary>
    /// The menu opens to the right of the trigger button, which lays the items out horizontally.
    /// </summary>
    Right
}

/// <summary>
/// How a float button group presents its items: as a plain list, or as a menu that a trigger button opens.
/// </summary>
public enum FloatButtonGroupTrigger
{
    /// <summary>
    /// The group is a plain list of its items and has neither a trigger button nor a menu. This is the value in
    /// effect when the trigger is unset.
    /// </summary>
    Default,
    /// <summary>
    /// A trigger button toggles the menu when it is clicked or activated with Enter or Space, and a click outside
    /// the group closes the menu.
    /// </summary>
    Click,
    /// <summary>
    /// The menu is shown while the pointer is over the group, trigger and menu included.
    /// </summary>
    Hover
}

/// <summary>
/// A group of float buttons. With <see cref="Trigger" /> set to <see cref="FloatButtonGroupTrigger.Default" />,
/// the group is a plain list of the buttons in <see cref="Children" />; otherwise a trigger button opens and
/// closes them as a menu. When its parent resolves to a scoped overlay layer, the group positions itself in that
/// layer from <see cref="Placement" /> and the float offsets.
/// </summary>
public partial class FloatButtonGroup : TemplatedControl, IMotionAwareControl
{

    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<FloatButtonPlacement> PlacementProperty =
        AbstractFloatButton.PlacementProperty.AddOwner<FloatButtonGroup>();
    
    /// <summary>
    /// Identifies the <see cref="FloatOffsetX" /> property.
    /// </summary>
    public static readonly StyledProperty<double> FloatOffsetXProperty =
        AbstractFloatButton.FloatOffsetXProperty.AddOwner<FloatButtonGroup>();
    
    /// <summary>
    /// Identifies the <see cref="FloatOffsetY" /> property.
    /// </summary>
    public static readonly StyledProperty<double> FloatOffsetYProperty =
        AbstractFloatButton.FloatOffsetYProperty.AddOwner<FloatButtonGroup>();
    
    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<FloatButtonGroup, PathIcon?>(nameof(Icon));
    
    /// <summary>
    /// Identifies the <see cref="CloseIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> CloseIconProperty =
        AvaloniaProperty.Register<FloatButtonGroup, PathIcon?>(nameof(CloseIcon));
    
    /// <summary>
    /// Identifies the <see cref="ButtonType" /> property.
    /// </summary>
    public static readonly StyledProperty<FloatButtonType> ButtonTypeProperty =
        AbstractFloatButton.ButtonTypeProperty.AddOwner<FloatButtonGroup>();

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public static readonly StyledProperty<FloatButtonShape> ShapeProperty =
        AbstractFloatButton.ShapeProperty.AddOwner<FloatButtonGroup>();
    
    /// <summary>
    /// Identifies the <see cref="BoxShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<FloatButtonGroup>();
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<FloatButtonGroup>();
    
    /// <summary>
    /// Identifies the <see cref="MenuPlacement" /> property.
    /// </summary>
    public static readonly StyledProperty<FloatButtonGroupMenuPlacement> MenuPlacementProperty =
        AvaloniaProperty.Register<FloatButtonGroup, FloatButtonGroupMenuPlacement>(nameof(MenuPlacement), FloatButtonGroupMenuPlacement.Top);
    
    /// <summary>
    /// Identifies the <see cref="Trigger" /> property.
    /// </summary>
    public static readonly StyledProperty<FloatButtonGroupTrigger> TriggerProperty =
        AvaloniaProperty.Register<FloatButtonGroup, FloatButtonGroupTrigger>(nameof(Trigger), FloatButtonGroupTrigger.Default);
    
    /// <summary>
    /// Identifies the <see cref="IsOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<FloatButtonGroup, bool>(
            nameof(IsOpen),
            defaultBindingMode: BindingMode.TwoWay);
    
    /// <summary>
    /// Identifies the <see cref="MenuMotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MenuMotionDurationProperty =
        AvaloniaProperty.Register<FloatButtonGroup, TimeSpan>(nameof(MenuMotionDuration));

    /// <summary>
    /// Identifies the <see cref="MenuOpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> MenuOpenMotionProperty =
        AvaloniaProperty.Register<FloatButtonGroup, AbstractMotion?>(nameof(MenuOpenMotion));

    /// <summary>
    /// Identifies the <see cref="MenuCloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> MenuCloseMotionProperty =
        AvaloniaProperty.Register<FloatButtonGroup, AbstractMotion?>(nameof(MenuCloseMotion));
    
    /// <summary>
    /// Gets or sets the edge or corner of the scoped overlay layer that the group is anchored to. It applies when
    /// the parent of the group resolves to such a layer, as inside a floating surface host. Unset means
    /// <see cref="FloatButtonPlacement.Top" />.
    /// </summary>
    public FloatButtonPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the horizontal offset, in device-independent pixels, of the group from the position chosen by
    /// <see cref="Placement" />. A positive value moves the group right, or left when the placement is <c>Right</c>,
    /// <c>TopRight</c> or <c>BottomRight</c>; a negative value moves it the other way. Unset means <c>0</c>,
    /// which is no offset.
    /// </summary>
    public double FloatOffsetX
    {
        get => GetValue(FloatOffsetXProperty);
        set => SetValue(FloatOffsetXProperty, value);
    }

    /// <summary>
    /// Gets or sets the vertical offset, in device-independent pixels, of the group from the position chosen by
    /// <see cref="Placement" />. A positive value moves the group down, or up when the placement is <c>Bottom</c>,
    /// <c>BottomLeft</c> or <c>BottomRight</c>; a negative value moves it the other way. Unset means <c>0</c>,
    /// which is no offset.
    /// </summary>
    public double FloatOffsetY
    {
        get => GetValue(FloatOffsetYProperty);
        set => SetValue(FloatOffsetYProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the icon of the trigger button. It applies when <see cref="Trigger" /> is <c>Click</c> or
    /// <c>Hover</c>; while the menu is open the trigger shows <see cref="CloseIcon" /> instead. When no icon is set
    /// when the group is initialized, a default file icon is substituted. Setting it to <see langword="null" />
    /// afterwards leaves the trigger without an icon.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the icon that the trigger button shows while the menu is open. When no icon is set when the
    /// group is initialized, a default close icon is substituted.
    /// </summary>
    public PathIcon? CloseIcon
    {
        get => GetValue(CloseIconProperty);
        set => SetValue(CloseIconProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the visual type of the trigger button, which selects its icon color and background in the
    /// normal, hovered and pressed states. Unset means <see cref="FloatButtonType.Default" />.
    /// </summary>
    public FloatButtonType ButtonType
    {
        get => GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the shape of the group. The trigger button and the list of items take this value, and each
    /// float button added to <see cref="Children" /> follows it. Unset means
    /// <see cref="FloatButtonShape.Circle" />.
    /// </summary>
    public FloatButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the shadow drawn under the list of items. Unset means no shadow, except for a square group,
    /// whose theme sets it from the <c>FloatButtonShadows</c> Token of the floating button.
    /// </summary>
    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the menu of the group animates when it opens and closes. Each float button added to
    /// <see cref="Children" /> follows this value as well. When unset, the theme sets it from the
    /// <c>EnableMotion</c> Token of the float button group.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the side of the trigger button at which the menu of the group opens. It applies when
    /// <see cref="Trigger" /> is <c>Click</c> or <c>Hover</c>. <c>Top</c> and <c>Bottom</c> stack the items
    /// vertically; <c>Left</c> and <c>Right</c> lay them out horizontally. Unset means
    /// <see cref="FloatButtonGroupMenuPlacement.Top" />.
    /// </summary>
    public FloatButtonGroupMenuPlacement MenuPlacement
    {
        get => GetValue(MenuPlacementProperty);
        set => SetValue(MenuPlacementProperty, value);
    }
    
    /// <summary>
    /// Gets or sets how the items of the group are shown. With <see cref="FloatButtonGroupTrigger.Default" /> the
    /// group is a plain list of its items. With <c>Click</c> a trigger button toggles the menu when it is clicked
    /// or activated with Enter or Space, and a click outside the group closes the menu; with <c>Hover</c> the menu
    /// is shown while the pointer is over the group. Unset means <see cref="FloatButtonGroupTrigger.Default" />.
    /// </summary>
    public FloatButtonGroupTrigger Trigger
    {
        get => GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the menu of the group is open. It applies when <see cref="Trigger" /> is <c>Click</c>
    /// or <c>Hover</c>: <see langword="true" /> shows the menu and <see langword="false" /> hides it. The property
    /// binds two-way by default, and interactions change the value without replacing a binding; a disabled group
    /// ignores their requests. Unset means <see langword="false" />.
    /// </summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a duration that replaces the duration of <see cref="MenuOpenMotion" /> and
    /// <see cref="MenuCloseMotion" />. Zero, the default, keeps the duration that the motions give, which comes from
    /// the design language. It applies when <see cref="Trigger" /> is <c>Click</c> or <c>Hover</c> and
    /// <see cref="IsMotionEnabled" /> is <see langword="true" />.
    /// </summary>
    public TimeSpan MenuMotionDuration
    {
        get => GetValue(MenuMotionDurationProperty);
        set => SetValue(MenuMotionDurationProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that shows the menu of the group, or <see langword="null" /> to show it at once. The
    /// theme sets the <c>FloatButtonMenuOpen</c> motion of the design language. A motion that implements
    /// <see cref="IPlacementAwareMotion" /> is resolved with <see cref="MenuPlacement" /> as the placement and the
    /// trigger button as the anchor, as <see cref="FloatButtonMenuMotion" /> needs.
    /// </summary>
    public AbstractMotion? MenuOpenMotion
    {
        get => GetValue(MenuOpenMotionProperty);
        set => SetValue(MenuOpenMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that hides the menu of the group, or <see langword="null" /> to hide it at once. The
    /// theme sets the <c>FloatButtonMenuClose</c> motion of the design language; it is resolved like
    /// <see cref="MenuOpenMotion" />.
    /// </summary>
    public AbstractMotion? MenuCloseMotion
    {
        get => GetValue(MenuCloseMotionProperty);
        set => SetValue(MenuCloseMotionProperty, value);
    }

    /// <summary>
    /// Gets the items of the group. Once the template is applied, changes of this collection are forwarded to the
    /// list of items in the template. Each float button added to the collection follows the <see cref="Shape" />
    /// and <see cref="IsMotionEnabled" /> of the group while presented and resumes its own settings on removal.
    /// </summary>
    [Content] 
    public ControlList Children { get; } = new ();
    
    #endregion

    #region 公共事件定义
    /// <summary>
    /// Identifies the <see cref="Clicked" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClickedEvent =
        RoutedEvent.Register<FloatButtonGroup, RoutedEventArgs>(nameof(Clicked), RoutingStrategies.Bubble);
    
    /// <summary>
    /// Identifies the <see cref="Closed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClosedEvent =
        RoutedEvent.Register<FloatButtonGroup, RoutedEventArgs>(nameof(Closed), RoutingStrategies.Bubble);
    
    /// <summary>
    /// Identifies the <see cref="Opened" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> OpenedEvent =
        RoutedEvent.Register<FloatButtonGroup, RoutedEventArgs>(nameof(Opened), RoutingStrategies.Bubble);
    
    /// <summary>
    /// Raised when the trigger button of the group is clicked, so only when <see cref="Trigger" /> is <c>Click</c>
    /// or <c>Hover</c>. Handling the event does not cancel the toggle in <c>Click</c> mode.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Clicked
    {
        add => AddHandler(ClickedEvent, value);
        remove => RemoveHandler(ClickedEvent, value);
    }
    
    /// <summary>
    /// Raised after <see cref="IsOpen" /> changes to <see langword="false" /> and the menu has been updated to match.
    /// The change is already effective when the event is raised, and it cannot be canceled.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }
    
    /// <summary>
    /// Raised after <see cref="IsOpen" /> changes to <see langword="true" /> and the menu has been updated to match.
    /// The change is already effective when the event is raised, and it cannot be canceled.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    #endregion

    #region 内部协作 API

    internal void AttachItemsLayout(FloatButtonItemsControl presenter)
    {
        if (ReferenceEquals(presenter, _itemsControl))
        {
            SetItemsLayout(presenter.ItemsLayout);
        }
    }

    #endregion

    private FloatButtonItemsControl? _itemsControl;
    private StackPanel? _itemsLayout;
    private FloatButton? _triggerButton;
    private ScopeAwareOverlayLayer? _overlayLayer;
    private Border? _menuSurface;
    private IDisposable? _outsideClickSubscription;

    /// <summary>
    /// Creates a group that presents the controls added to <see cref="Children" />.
    /// </summary>
    public FloatButtonGroup()
    {
        Children.CollectionChanged += NotifyChildrenChanged;
    }

    /// <summary>
    /// Called when the group is initialized. It substitutes a default file icon for <see cref="Icon" /> and a default
    /// close icon for <see cref="CloseIcon" /> when they are still <see langword="null" />. Call the base member first.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Icon == null)
        {
            SetCurrentValue(IconProperty, new FileTextOutlined());
        }

        if (CloseIcon == null)
        {
            SetCurrentValue(CloseIconProperty, new CloseOutlined());
        }
    }

    /// <summary>
    /// Updates the group position, child settings and menu when their inputs change. The open or closed
    /// event follows the change to <see cref="IsOpen" />. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == ParentProperty)
        {
            SetupParentLayer(Parent);
        }
        if (property == ParentProperty || property == FloatOffsetXProperty ||
            property == FloatOffsetYProperty || property == PlacementProperty)
        {
            UpdatePosition();
        }
        else if (property == ShapeProperty || property == IsMotionEnabledProperty)
        {
            if (_itemsLayout is not null)
            {
                foreach (var child in _itemsLayout.Children)
                {
                    if (child is AbstractFloatButton button)
                    {
                        NotifyAddItem(button);
                    }
                }
            }
        }
        else if (property == TriggerProperty || property == IsOpenProperty)
        {
            UpdateOutsideClickSubscription();
            if (property == IsOpenProperty)
            {
                UpdateMenuMotion();
                RaiseEvent(new RoutedEventArgs(IsOpen ? OpenedEvent : ClosedEvent));
            }
        }
        else if (property == MenuOpenMotionProperty || property == MenuCloseMotionProperty)
        {
            UpdateMenuMotion();
        }
    }

    /// <summary>
    /// Transfers the children and the trigger handler to the new template. Overrides must call the base
    /// implementation to release the previous parts.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        SetItemsLayout(null);
        if (_triggerButton is not null)
        {
            _triggerButton.Click -= HandleTriggerButtonClick;
        }
        _itemsControl = e.NameScope.Find<FloatButtonItemsControl>("ItemsControl");
        _triggerButton = e.NameScope.Find<FloatButton>("Trigger");
        _menuSurface = e.NameScope.Find<Border>("PART_MenuSurface");
        if (_triggerButton is not null)
        {
            _triggerButton.Click += HandleTriggerButtonClick;
        }
        SetItemsLayout(_itemsControl?.ItemsLayout);
        if (_menuSurface is not null)
        {
            UpdateMenuMotion();
            Motion.SnapVisibility(_menuSurface);
        }
    }

    /// <summary>
    /// Keeps the active list in step with <see cref="Children" /> and releases the settings of removed buttons.
    /// Overrides must call the base implementation.
    /// </summary>
    protected virtual void NotifyChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_itemsLayout is not { } layout)
        {
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            SetItemsLayout(null);
            SetItemsLayout(layout);
            return;
        }

        if (e.Action != NotifyCollectionChangedAction.Move && e.NewItems is { } added)
        {
            foreach (var child in added)
            {
                if (child is AbstractFloatButton button)
                {
                    NotifyAddItem(button);
                }
            }
        }
        FloatButtonItemsControl.ApplyChange(layout.Children, Children, e);
        if (e.Action != NotifyCollectionChangedAction.Move && e.OldItems is { } removed)
        {
            foreach (var child in removed)
            {
                if (child is AbstractFloatButton button)
                {
                    button.SetGroupOptions(null);
                }
            }
        }
    }

    /// <summary>
    /// Applies the group's shape and motion to a presented button without replacing its own bindings.
    /// </summary>
    protected void NotifyAddItem(AbstractFloatButton floatButton)
    {
        floatButton.SetGroupOptions((Shape, IsMotionEnabled));
    }

    /// <summary>
    /// Called when the pointer enters the group, menu included. With <see cref="Trigger" /> set to <c>Hover</c> it
    /// requests the menu to open. Call the base member first.
    /// </summary>
    // Hover is tracked on the whole group rather than the trigger button: the menu
    // surface lives in the group's visual tree, so moving from the trigger onto the
    // menu keeps the group hovered and the menu stays reachable.
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (Trigger == FloatButtonGroupTrigger.Hover)
        {
            RequestOpenStateChange(true);
        }
    }
    
    /// <summary>
    /// Called when the pointer leaves the group. With <see cref="Trigger" /> set to <c>Hover</c> it requests the menu
    /// to close. Call the base member first.
    /// </summary>
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (Trigger == FloatButtonGroupTrigger.Hover)
        {
            RequestOpenStateChange(false);
        }
    }

    /// <summary>
    /// Restores outside-click handling for an open menu. Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateOutsideClickSubscription();
    }

    /// <summary>
    /// Releases the outside-click subscription. Overrides must call the base implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _outsideClickSubscription?.Dispose();
        _outsideClickSubscription = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Keeps the group anchored when its size changes. Overrides must call the base implementation.
    /// </summary>
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        UpdatePosition();
    }

    private void SetItemsLayout(StackPanel? layout)
    {
        if (ReferenceEquals(layout, _itemsLayout))
        {
            return;
        }
        if (_itemsLayout is { } previous)
        {
            foreach (var child in previous.Children)
            {
                if (child is AbstractFloatButton button)
                {
                    button.SetGroupOptions(null);
                }
            }
            previous.Children.Clear();
        }

        _itemsLayout = layout;
        if (layout is not null)
        {
            foreach (var child in Children)
            {
                if (child is AbstractFloatButton button)
                {
                    NotifyAddItem(button);
                }
            }
            layout.Children.AddRange(Children);
        }
    }

    private void RequestOpenStateChange(bool isOpen)
    {
        if (IsEffectivelyEnabled && IsOpen != isOpen)
        {
            SetCurrentValue(IsOpenProperty, isOpen);
        }
    }

    private void HandleTriggerButtonClick(object? sender, RoutedEventArgs e)
    {
        RaiseEvent(new RoutedEventArgs(ClickedEvent));
        if (Trigger == FloatButtonGroupTrigger.Click)
        {
            RequestOpenStateChange(!IsOpen);
        }
    }

    private void UpdateOutsideClickSubscription()
    {
        _outsideClickSubscription?.Dispose();
        _outsideClickSubscription = null;
        if (IsOpen && Trigger == FloatButtonGroupTrigger.Click && this.IsAttachedToVisualTree())
        {
            // Inspect the hit before Button.Click can change IsOpen and replace the trigger icon.
            // The release that opens the menu must not also dismiss it.
            var input = AvaloniaLocator.Current.GetService(typeof(IInputManager)) as IInputManager;
            _outsideClickSubscription = input?.PreProcess.Subscribe(HandleOutsideClick);
        }
    }

    private void HandleOutsideClick(RawInputEventArgs args)
    {
        if (args is RawPointerEventArgs { Type: RawPointerEventType.LeftButtonUp } pointer &&
            !pointer.IsPointLogicalIn(this) && !pointer.IsPointLogicalIn(_itemsControl))
        {
            RequestOpenStateChange(false);
        }
    }

    private void UpdatePosition()
    {
        if (_overlayLayer is not null)
        {
            AbstractFloatButton.CalculatePosition(this, _overlayLayer.Bounds.Size, Placement, FloatOffsetX, FloatOffsetY);
        }
    }

    private void SetupParentLayer(StyledElement? parent)
    {
        if (_overlayLayer != null)
        {
            _overlayLayer.SizeChanged -= HandleLayerSizeChanged;
        }
        if (FloatingSurfaceHost.ResolveLayer(parent) is { } scopeAwareOverlayLayer)
        {
            _overlayLayer                      =  scopeAwareOverlayLayer;
            scopeAwareOverlayLayer.SizeChanged += HandleLayerSizeChanged;
        }
        else
        {
            _overlayLayer = null;
        }
    }

    private void HandleLayerSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        AbstractFloatButton.CalculatePosition(this, e.NewSize, Placement, FloatOffsetX, FloatOffsetY);
    }

    private static AbstractMotion? ResolveMenuMotion(AbstractMotion? motion, in PlacementMotionContext geometry) =>
        motion is IPlacementAwareMotion placementAware ? placementAware.Resolve(geometry, null) : motion;

    private void UpdateMenuMotion()
    {
        if (_menuSurface is not { } surface || Trigger == FloatButtonGroupTrigger.Default)
        {
            return;
        }

        // The travel is the trigger's current DIP size, rather than the animated menu's size. Motion definitions are
        // plain snapshot inputs, so a placement-aware motion receives the side of the menu and the trigger when the
        // menu plays.
        var placement = MenuPlacement switch
        {
            FloatButtonGroupMenuPlacement.Top => PlacementMode.Top,
            FloatButtonGroupMenuPlacement.Bottom => PlacementMode.Bottom,
            FloatButtonGroupMenuPlacement.Left => PlacementMode.Left,
            _ => PlacementMode.Right
        };
        var geometry = new PlacementMotionContext(placement, false, false, FlowDirection, new Rect(surface.Bounds.Size),
            new Rect(_triggerButton?.Bounds.Size ?? Bounds.Size), true, 0);
        Motion.SetEnter(surface, ResolveMenuMotion(MenuOpenMotion, geometry));
        Motion.SetLeave(surface, ResolveMenuMotion(MenuCloseMotion, geometry));
        Motion.SetIsVisible(surface, IsOpen);
    }
}
