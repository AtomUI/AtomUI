using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaContextMenu = Avalonia.Controls.ContextMenu;

/// <summary>
/// A context menu: the menu that a control attaches through its <c>ContextMenu</c> property. An item that is a
/// <see cref="MenuSeparatorData" /> or <see cref="MenuItemGroupData" /> creates a separator or group. Other entries use a
/// <see cref="MenuItem" />. The items are shown in a <see cref="Popup" /> owned by the menu, to which the shadow
/// and motion settings of the menu are handed.
/// </summary>
public class ContextMenu : AvaloniaContextMenu,
                           ICustomizableSizeTypeAware,
                           IMotionAwareControl,
                           IScrollAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PopupRootShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> PopupRootShadowProperty =
        Popup.PopupRootShadowProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="OverlayHostShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> OverlayHostShadowProperty =
        Popup.OverlayHostShadowProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="IsScrollEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollEnabledProperty =
        ScrollAwareControlProperty.IsScrollEnabledProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="MaxVisibleRows" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxVisibleRowsProperty =
        Menu.MaxVisibleRowsProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="MaxPopupHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> MaxPopupHeightProperty =
        Menu.MaxPopupHeightProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        Menu.PopupHostModeProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<ContextMenu>();

    /// <summary>
    /// Shadow around the frame of the popup of the menu while the popup is not hosted in the overlay layer, which
    /// requires a native popup window. The value is handed to
    /// the popup through a binding. The theme sets it from the <c>MenuPopupShadows</c> token of the context menu,
    /// the same value as <see cref="OverlayHostShadow" />.
    /// </summary>
    public BoxShadows PopupRootShadow
    {
        get => GetValue(PopupRootShadowProperty);
        set => SetValue(PopupRootShadowProperty, value);
    }

    /// <summary>
    /// Shadow around the frame of the popup of the menu while the popup is hosted in the overlay layer of the
    /// window, including the fallback for a native popup request. The value
    /// is handed to the popup through a binding. The theme sets it from the <c>MenuPopupShadows</c> token of the
    /// context menu, the same value as <see cref="PopupRootShadow" />.
    /// </summary>
    public BoxShadows OverlayHostShadow
    {
        get => GetValue(OverlayHostShadowProperty);
        set => SetValue(OverlayHostShadowProperty, value);
    }

    /// <summary>
    /// Size preset of the menu items, bound through to every <see cref="MenuItem" /> the menu creates, whose theme
    /// applies the preset. Set it on the context menu: the value does not inherit. The theme of the context menu
    /// sets no value, so the default is <c>Middle</c>.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Enables the open and close motion of the popup of the menu. The theme sets it from the <c>EnableMotion</c>
    /// token of the context menu. The value is handed to the popup and bound through to every
    /// <see cref="MenuItem" />, so the entries and their popups follow it.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the items are hosted in a scroll viewer. With it, a menu with more than
    /// <see cref="MaxVisibleRows" /> rows is limited to that many item heights plus the padding of the menu and
    /// scrolls. Without it the popup gets no height limit from the menu and the items are shown without a scroll
    /// viewer. The value inherits, so the menu items follow the value set on the context menu. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsScrollEnabled
    {
        get => GetValue(IsScrollEnabledProperty);
        set => SetValue(IsScrollEnabledProperty, value);
    }

    /// <summary>
    /// Positive number of rows used to limit the popup height when <see cref="IsScrollEnabled" /> is
    /// <see langword="true" />. The theme sets 8. Nested menus can override the inherited value.
    /// </summary>
    public int MaxVisibleRows
    {
        get => GetValue(MaxVisibleRowsProperty);
        set => SetValue(MaxVisibleRowsProperty, value);
    }

    /// <summary>
    /// Optional positive, finite height limit in device-independent pixels, including popup padding.
    /// Scrolling uses the smaller of this limit and the height calculated from <see cref="MaxVisibleRows" />.
    /// The default is <see langword="null" />. Disabling scrolling suspends both limits.
    /// </summary>
    public double? MaxPopupHeight
    {
        get => GetValue(MaxPopupHeightProperty);
        set => SetValue(MaxPopupHeightProperty, value);
    }

    /// <summary>
    /// The preferred host for the context menu and its submenus. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }

    /// <summary>
    /// Duration of the open and close motion of the popup of the menu. The value is handed to the popup through a
    /// binding. The theme sets it from the <c>MotionDurationMid</c> token of the context menu.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// Motion played when the popup of the menu opens, or <see langword="null" /> to open it without motion. The
    /// value is handed to the popup through a binding. The theme sets <c>PopupMotionDefaults.DropdownOpen</c>.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// Motion played when the popup of the menu closes, or <see langword="null" /> to close it without motion. The
    /// value is handed to the popup through a binding. The theme sets <c>PopupMotionDefaults.DropdownClose</c>.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<ContextMenu, double>(nameof(ItemHeight));

    internal static readonly StyledProperty<double> EffectiveMaxPopupHeightProperty =
        AvaloniaProperty.Register<ContextMenu, double>(nameof(EffectiveMaxPopupHeight));

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<ContextMenu>();

    internal double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    internal double EffectiveMaxPopupHeight
    {
        get => GetValue(EffectiveMaxPopupHeightProperty);
        set => SetValue(EffectiveMaxPopupHeightProperty, value);
    }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 运行时字段

    private Popup? _popup;

    private IDisposable? _ownerWindowSubscription;

    private Control? _pinnedOpenOwner;

    #endregion

    #region 构造函数

    static ContextMenu()
    {
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<ContextMenu>(false);
        Control.ContextMenuProperty.Changed.AddClassHandler<Control>(HandleOwnerContextMenuChanged);
    }

    /// <summary>
    /// Creates a context menu with an AtomUI popup and the shared menu interaction handler.
    /// </summary>
    public ContextMenu()
        : base(new DefaultMenuInteractionHandler(true))
    {
        CreatePopup();
    }

    #endregion

    #region 控件 API

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return MenuContainer.Create(item);
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = MenuContainer.RecycleKey(item);
        return recycleKey is not null;
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        MenuContainer.PrepareData(this, container, item);
        base.PrepareContainerForItemOverride(container, item, index);
        MenuContainer.Attach(this, container, item, MenuSemanticLevel.None);
        if (container is MenuItem menuItem)
        {
            PrepareMenuItem(menuItem, item, index);
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        MenuContainer.Clear(container);
        base.ClearContainerForItemOverride(container);
    }

    /// <summary>
    /// Called for each <see cref="MenuItem" /> container after the context menu has filled in its header, its item
    /// data and the forwarded properties. Not called for separators. The default implementation does nothing.
    /// </summary>
    protected virtual void PrepareMenuItem(MenuItem menuItem, object? item, int index)
    {
    }

    /// <summary>
    /// Closes the popup of the context menu. Does nothing while the popup is pinned open (<c>IsPopupPinnedOpen</c>).
    /// Otherwise the pending hover operations of the interaction handler are canceled first; when the menu is not
    /// open, the call ends there, and when it is open, the popup is closed.
    /// </summary>
    public override void Close()
    {
        if (IsPopupPinnedOpen)
        {
            return;
        }

        if (InteractionHandler is DefaultMenuInteractionHandler interactionHandler)
        {
            interactionHandler.CancelPendingHoverOperations();
        }

        if (!IsOpen)
        {
            return;
        }

        _popup!.IsOpen = false;
    }

    /// <summary>
    /// Keeps the popup of the menu in step with the menu after the base member has run. A change of
    /// <see cref="MaxVisibleRows" />, <c>ItemHeight</c>, <c>Padding</c> or <see cref="IsScrollEnabled" />
    /// recalculates the maximum height of the popup. The menu supplies its placement to the popup
    /// as an AtomUI placement request. <see langword="true" /> for
    /// <c>IsPopupPinnedOpen</c> opens the menu on its owner when the menu is closed and the owner is attached
    /// to the visual tree.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MaxVisibleRowsProperty ||
            change.Property == MaxPopupHeightProperty ||
            change.Property == ItemHeightProperty ||
            change.Property == PaddingProperty ||
            change.Property == IsScrollEnabledProperty)
        {
            ConfigureEffectiveMaxPopupHeight();
        }
        else if (change.Property == PlacementProperty && _popup is not null)
        {
            _popup.Placement = Placement;
        }
        else if (change.Property == IsPopupPinnedOpenProperty && change.GetNewValue<bool>())
        {
            TryOpenPinned();
        }
    }

    /// <summary>
    /// Recalculates the maximum height of the popup after the template has been applied.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ConfigureEffectiveMaxPopupHeight();
    }

    #endregion

    #region 内部实现

    private void CreatePopup()
    {
        _popup = new Popup
        {
            Placement             = Placement,
            IsLightDismissEnabled          = true,
            OverlayDismissEventPassThrough = true,
            TakesFocusFromNativeControl    = Popup.GetTakesFocusFromNativeControl(this),
        };
        _popup.Opened         += HandlePopupOpened;
        _popup.Closed         += HandlePopupClosed;
        _popup.CloseRequested += HandlePopupClosing;
        _popup.KeyUp          += HandlePopupKeyUp;

        // The menu owns one runtime popup outside its template, including across template changes.
        _popup[!Popup.IsOverlayHeightConstrainedToAnchorProperty] = this[!IsScrollEnabledProperty];
        _popup[!Popup.PopupRootShadowProperty]       = this[!PopupRootShadowProperty];
        _popup[!Popup.OverlayHostShadowProperty]     = this[!OverlayHostShadowProperty];
        _popup[!Popup.MotionDurationProperty]        = this[!MotionDurationProperty];
        _popup[!Popup.OpenMotionProperty]            = this[!OpenMotionProperty];
        _popup[!Popup.CloseMotionProperty]           = this[!CloseMotionProperty];
        _popup[!Popup.IsMotionEnabledProperty]       = this[!IsMotionEnabledProperty];
        // This popup is created outside the control template, so no TemplateBinding can reach its owner.
        _popup.Bind(Popup.ShouldUseOverlayLayerProperty,
            this.GetObservable(PopupHostModeProperty, PopupHostModeConverter.ShouldUseOverlayLayer));
        _popup[!Popup.IsPopupPinnedOpenProperty]     = this[!IsPopupPinnedOpenProperty];

        this.SetPopup(_popup);
    }

    private void HandlePopupClosing(object? sender, CancelEventArgs e)
    {
        if (InteractionHandler is DefaultMenuInteractionHandler interactionHandler)
        {
            interactionHandler.CancelPendingHoverOperations();
        }

        if (!e.Cancel)
        {
            this.OnPopupClosing(sender, e);
        }
        if (!e.Cancel)
        {
            MenuContainer.CloseBranches(this);
        }
    }

    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        _ownerWindowSubscription?.Dispose();
        _ownerWindowSubscription = null;
        this.OnPopupClosed(sender, e);
    }

    private void HandlePopupKeyUp(object? sender, KeyEventArgs e)
    {
        var keymap = Application.Current?.PlatformSettings?.HotkeyConfiguration;
        if (IsOpen && keymap?.OpenContextMenu.Any(key => key.Matches(e)) == true)
        {
            Close();
            e.Handled = _popup?.IsPlayingCloseMotion == true || !IsOpen;
        }
    }

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        this.OnPopupOpened(sender, e);
        if (_popup?.PlacementTarget is { } target)
        {
            var topLevel = TopLevel.GetTopLevel(target);
            _ownerWindowSubscription?.Dispose();
            _ownerWindowSubscription = SubscribeToOwnerWindow(topLevel);
        }
    }

    private IDisposable? SubscribeToOwnerWindow(TopLevel? topLevel)
    {
        var deactivation = TopLevelDeactivation.Subscribe(topLevel, HandleWindowDeactivated);
        if (topLevel is not Avalonia.Controls.Window window)
        {
            return deactivation;
        }

        // Presses on drawn window decorations are dismissed by the popup's light-dismiss lease. A pointer menu
        // additionally closes when its owner moves or resizes, since its anchor is a point in the old geometry.
        window.PositionChanged += HandleOwnerGeometryChanged;
        window.Resized += HandleOwnerGeometryChanged;
        return Disposable.Create(() =>
        {
            window.PositionChanged -= HandleOwnerGeometryChanged;
            window.Resized -= HandleOwnerGeometryChanged;
            deactivation?.Dispose();
        });
    }

    private void HandleOwnerGeometryChanged(object? sender, EventArgs e) => DismissPointerMenu();

    private void DismissPointerMenu()
    {
        if (_popup is { Placement: PlacementMode.Pointer, IsLightDismissEnabled: true } popup)
        {
            popup.CloseWithoutMotion();
        }
    }

    private void HandleWindowDeactivated(object? sender, EventArgs e)
    {
        Close();
    }

    private static void HandleOwnerContextMenuChanged(Control owner, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is ContextMenu oldContextMenu &&
            ReferenceEquals(oldContextMenu._pinnedOpenOwner, owner))
        {
            oldContextMenu.SetPinnedOpenOwner(null);
        }

        if (change.NewValue is ContextMenu newContextMenu)
        {
            newContextMenu.SetPinnedOpenOwner(owner);
        }
    }

    private void SetPinnedOpenOwner(Control? owner)
    {
        if (ReferenceEquals(_pinnedOpenOwner, owner))
        {
            return;
        }

        if (_pinnedOpenOwner != null)
        {
            _pinnedOpenOwner.AttachedToVisualTree -= HandlePinnedOpenOwnerAttached;
            _pinnedOpenOwner.DetachedFromVisualTree -= HandlePinnedOpenOwnerDetached;
            CloseForLifecycle();
        }

        _pinnedOpenOwner = owner;
        if (_pinnedOpenOwner != null)
        {
            _pinnedOpenOwner.AttachedToVisualTree += HandlePinnedOpenOwnerAttached;
            _pinnedOpenOwner.DetachedFromVisualTree += HandlePinnedOpenOwnerDetached;
            TryOpenPinned();
        }
    }

    private void HandlePinnedOpenOwnerAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        TryOpenPinned();
    }

    private void HandlePinnedOpenOwnerDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        CloseForLifecycle();
    }

    private void TryOpenPinned()
    {
        if (!IsPopupPinnedOpen ||
            IsOpen ||
            _pinnedOpenOwner == null ||
            !_pinnedOpenOwner.IsAttachedToVisualTree())
        {
            return;
        }

        Open(_pinnedOpenOwner);
    }

    internal void CloseForLifecycle()
    {
        MenuContainer.CloseForLifecycle(this);
        _popup?.CloseForLifecycle();
        _ownerWindowSubscription?.Dispose();
        _ownerWindowSubscription = null;
    }

    private void ConfigureEffectiveMaxPopupHeight()
    {
        SetCurrentValue(EffectiveMaxPopupHeightProperty,
            MenuPopupScrollHost.CalculateMaxHeight(IsScrollEnabled, MaxVisibleRows, MaxPopupHeight, ItemHeight, Padding));
    }

    #endregion
}
