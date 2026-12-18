using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Presents the items of a <see cref="AtomUI.Desktop.Controls.MenuFlyout" /> as the menu of its popup. The
/// theme wraps the items in an arrow decorated box and a scroll host, and limits the height of the popup
/// to <see cref="MaxVisibleRows" /> item rows while <see cref="IsScrollEnabled" /> is <see langword="true" />.
/// The flyout that creates the presenter relays its arrow, motion and scrolling settings to it; the
/// presenter relays motion, size type, page size and the overlay popup switch to its menu items.
/// </summary>
public class MenuFlyoutPresenter : MenuBase,
                                   IArrowAwareShadowMaskInfoProvider,
                                   IMotionAwareControl,
                                   ICustomizableSizeTypeAware,
                                   IScrollAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        ArrowDecoratedBox.IsArrowVisibleProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="ArrowPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<ArrowPosition> ArrowPositionProperty =
        ArrowDecoratedBox.ArrowPositionProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="MaxVisibleRows" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxVisibleRowsProperty =
        Menu.MaxVisibleRowsProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="MaxPopupHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> MaxPopupHeightProperty =
        Menu.MaxPopupHeightProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="IsScrollEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollEnabledProperty =
        ScrollAwareControlProperty.IsScrollEnabledProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        Menu.PopupHostModeProperty.AddOwner<MenuFlyoutPresenter>();

    /// <summary>
    /// Gets or sets whether the popup shows its indicator arrow. The theme forwards the value to the
    /// <see cref="ArrowDecoratedBox" /> of the template: while it is <see langword="false" />, the arrow is not
    /// laid out and the outline of a bordered box leaves it out. The hosting flyout relays its effective arrow
    /// visibility here. Without a value, the default that the arrow decorated box gives the property applies.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets the edge of the popup box that carries the indicator arrow and, for the edge-aligned
    /// values, the end of the edge it sits toward. The value moves only the arrow; where the popup lies next
    /// to its target is up to the host. The theme forwards the value to the <see cref="ArrowDecoratedBox" /> of
    /// the template, and the hosting flyout relays its own arrow position here. Without a value, the default
    /// that the arrow decorated box gives the property applies.
    /// </summary>
    public ArrowPosition ArrowPosition
    {
        get => GetValue(ArrowPositionProperty);
        set => SetValue(ArrowPositionProperty, value);
    }

    /// <summary>
    /// Positive number of rows used to limit the popup height when <see cref="IsScrollEnabled" /> is
    /// <see langword="true" />. The registered default is 10. Nested menus can override the inherited value.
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
    /// Gets or sets the size type of the menu. The presenter does not read the value itself; it is relayed to
    /// every <see cref="MenuItem" /> container.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether motion is enabled for the popup. The theme forwards the value to the scroll host of
    /// the template, the presenter relays it to every <see cref="MenuItem" /> container, and the hosting flyout
    /// relays its own value here. Without a value, the <c>EnableMotion</c> token of the theme applies.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the popup scrolls. The theme forwards the value to the scroll host of the template,
    /// and the hosting flyout relays its own value here. While it is <see langword="true" />, the height of the
    /// popup is limited to <see cref="MaxVisibleRows" /> item rows plus the padding; while it is
    /// <see langword="false" />, the popup has no height limit.
    /// </summary>
    public bool IsScrollEnabled
    {
        get => GetValue(IsScrollEnabledProperty);
        set => SetValue(IsScrollEnabledProperty, value);
    }

    /// <summary>
    /// The preferred host for the submenus. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }

    /// <summary>
    /// The flyout that created this presenter, or <see langword="null" />. A flyout assigns itself here when it
    /// creates the presenter.
    /// </summary>
    public MenuFlyout? MenuFlyout { get; set; }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="MenuItemClicked" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<FlyoutMenuItemClickedEventArgs> MenuItemClickedEvent =
        RoutedEvent.Register<MenuFlyoutPresenter, FlyoutMenuItemClickedEventArgs>(
            nameof(MenuItemClicked),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised when the click of a <see cref="MenuItem" /> reaches the presenter. The sender is the presenter and
    /// <see cref="FlyoutMenuItemClickedEventArgs.Item" /> is the clicked item. The event bubbles up from the
    /// presenter; the hosting flyout forwards it unchanged.
    /// </summary>
    public event EventHandler<FlyoutMenuItemClickedEventArgs>? MenuItemClicked
    {
        add => AddHandler(MenuItemClickedEvent, value);
        remove => RemoveHandler(MenuItemClickedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<MenuFlyoutPresenter, double>(nameof(ItemHeight));

    // The presenter pins only its active branch; leaf and sibling containers do not inherit the pin.
    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<MenuFlyoutPresenter>();

    internal static readonly StyledProperty<double> EffectiveMaxPopupHeightProperty =
        AvaloniaProperty.Register<MenuFlyoutPresenter, double>(nameof(EffectiveMaxPopupHeight));

    internal double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetValue(IsPopupPinnedOpenProperty, value);
    }

    internal double EffectiveMaxPopupHeight
    {
        get => GetValue(EffectiveMaxPopupHeightProperty);
        set => SetValue(EffectiveMaxPopupHeightProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void ReconcilePinnedOpenChildren()
    {
        if (IsPopupPinnedOpen)
        {
            (_pinnedOpenScope ??= new MenuPinnedOpenScope(this)).Reconcile();
        }
        else
        {
            _pinnedOpenScope?.Release();
        }
    }

    #endregion

    private ArrowDecoratedBox? _arrowDecoratedBox;
    private MenuPinnedOpenScope? _pinnedOpenScope;

    static MenuFlyoutPresenter()
    {
        // Executing a menu item's command marks Click handled before it reaches the presenter.
        // The menu still reports that activation without executing the command again.
        Avalonia.Controls.MenuItem.ClickEvent.AddClassHandler<MenuFlyoutPresenter>(
            (presenter, args) => presenter.HandleMenuItemClicked(args),
            RoutingStrategies.Bubble,
            handledEventsToo: true);
    }

    public MenuFlyoutPresenter()
        : base(new DefaultMenuInteractionHandler(true))
    {
    }

    /// <summary>
    /// Creates the presenter with <paramref name="menuInteractionHandler" /> as the handler of its menu
    /// interaction. Use it to install a handler other than the <c>DefaultMenuInteractionHandler</c> that the
    /// parameterless constructor installs.
    /// </summary>
    public MenuFlyoutPresenter(IMenuInteractionHandler menuInteractionHandler)
        : base(menuInteractionHandler)
    {
    }

    /// <summary>
    /// Closes the popup that hosts the presenter: cancels the hover operations that the default interaction
    /// handler has pending, resets <c>SelectedIndex</c> to -1 and sets <c>IsOpen</c> to <see langword="false" />
    /// on the <see cref="Popup" /> that is a logical ancestor of the presenter. Without such a
    /// <see cref="Popup" />, only the hover operations are canceled. Nothing happens while the popup is pinned
    /// open.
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

        // DefaultMenuInteractionHandler calls this
        var host = this.FindLogicalAncestorOfType<Popup>();
        if (host != null)
        {
            SelectedIndex = -1;
            host.IsOpen   = false;
        }
    }

    /// <summary>
    /// Called when a property of the presenter changes. After the base call it recalculates the maximum popup
    /// height when <see cref="MaxVisibleRows" />, <see cref="IsScrollEnabled" />, <c>ItemHeight</c> or
    /// <c>Padding</c> changes, applies the pinned-open state to the item containers or releases it when
    /// <c>IsPopupPinnedOpen</c> or the item count changes, and passes a change of <c>SelectedIndex</c> on to
    /// the pinned-open scope while the popup is pinned. Overrides must call the base member to keep these in
    /// effect.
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
        else if (change.Property == IsPopupPinnedOpenProperty || change.Property == ItemCountProperty)
        {
            ReconcilePinnedOpenChildren();
        }
        else if (change.Property == SelectedIndexProperty)
        {
            _pinnedOpenScope?.SelectCurrent();
        }
    }

    /// <summary>
    /// Measures the menu against its current trigger. The presenter can be reused by another button,
    /// so the trigger's width only participates in this measurement and leaves the menu's own minimum intact.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (MenuFlyout?.Target is not DropdownButton button || !ReferenceEquals(button.DropdownFlyout, MenuFlyout))
        {
            return base.MeasureOverride(availableSize);
        }

        var request = button.PopupWidth;
        if (request == DropdownButtonPopupWidth.Auto)
        {
            return base.MeasureOverride(availableSize);
        }

        var width = Math.Min(availableSize.Width, request.Resolve(button.Bounds.Width));
        if (request == DropdownButtonPopupWidth.AtLeastButtonWidth)
        {
            var size = base.MeasureOverride(availableSize);
            return size.WithWidth(Math.Max(size.Width, width));
        }

        return base.MeasureOverride(availableSize.WithWidth(width)).WithWidth(width);
    }

    /// <summary>
    /// Called after the base member has prepared the container of an item. It re-applies the pinned-open state
    /// of the presenter, so that the new container follows it. Overrides must call the base member to keep
    /// this.
    /// </summary>
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        ReconcilePinnedOpenChildren();
    }

    /// <summary>
    /// Called when a submenu opens inside the presenter. It tells the pinned-open scope which menu item opened
    /// its submenu, so that the pin follows that branch, and then calls the base member. Overrides must call
    /// the base member.
    /// </summary>
    protected override void OnSubmenuOpened(RoutedEventArgs e)
    {
        if (e.Source is MenuItem item)
        {
            _pinnedOpenScope?.SubmenuOpened(item);
        }
        base.OnSubmenuOpened(e);
    }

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
    /// Called after the base presenter prepares a <see cref="MenuItem" /> and the presenter supplies
    /// its owner settings. The default implementation does nothing. Groups and separators skip this hook.
    /// </summary>
    protected virtual void PrepareMenuItem(MenuItem menuItem, object? item, int index)
    {
    }

    /// <summary>
    /// Always throws; the presenter cannot be opened from here.
    /// </summary>
    /// <exception cref="NotSupportedException">
    /// Thrown on every call. The flyout creates and opens the presenter; call <c>ShowAt</c> of the flyout
    /// instead.
    /// </exception>
    public override void Open()
    {
        throw new NotSupportedException("Use MenuFlyout.ShowAt(Control) instead");
    }

    /// <summary>
    /// Called when the template of the presenter is applied. After the base call it captures the
    /// <see cref="ArrowDecoratedBox" /> of the template, adds the popup root marker class of
    /// <c>DropdownButtonSemanticParts</c> to it, and recalculates the maximum popup height. Overrides must call
    /// the base member to keep the arrow, the shadow mask information and the height limit working.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _arrowDecoratedBox =
            e.NameScope.Find<ArrowDecoratedBox>(AbstractArrowDecoratedBox.ArrowDecoratorPart);
        // The popup.root semantic part is the root visual of the popup (the ArrowDecoratedBox), not the shared
        // MenuFlyoutPresenter container: the border, background and corner radius are rendered by the
        // PART_ContentDecorator of the ArrowDecoratedBox. The marker class cannot be declared statically in the
        // shared ArrowDecoratedBox theme, because that would also mark other ArrowDecoratedBox popups, so it is
        // injected at runtime when the template is applied, as the DropdownButton semantic part contract defines.
        _arrowDecoratedBox?.Classes.Add(DropdownButtonSemanticParts.PopupRootClass);
        ConfigureEffectiveMaxPopupHeight();
    }

    /// <summary>
    /// Called when the presenter leaves the visual tree. After the base call it closes the submenu of every
    /// top-level menu item, unless the popup is pinned open: that close is temporary and must keep the
    /// declarative submenu state. Overrides must call the base member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        // A pinned popup closes because its placement target is gone (its tab was switched away or it scrolled out
        // of the viewport). That is a recoverable temporary close, not the user collapsing the menu: the
        // declarative submenu state is kept, and MenuItem restores the submenu presentation with its deferred
        // synchronization once the menu tree is attached again. The cleanup below is for an ordinary close only,
        // so that it does not wipe the declarative expanded state.
        if (IsPopupPinnedOpen)
        {
            return;
        }

        MenuContainer.CloseBranches(this);
    }

    /// <summary>
    /// Returns the corner radius of the arrow decorated box of the template, for the shadow mask. Returns a
    /// corner radius of <c>0</c> before the template is applied or when the template has no arrow decorated box.
    /// </summary>
    public CornerRadius GetMaskCornerRadius()
    {
        if (_arrowDecoratedBox is not null)
        {
            return _arrowDecoratedBox.GetMaskCornerRadius();
        }

        return new CornerRadius(0);
    }

    /// <summary>
    /// Returns the mask bounds that the arrow decorated box of the template reports, translated into the
    /// coordinate space of the presenter, for the shadow mask. Returns <c>Bounds</c> of the presenter before
    /// the template is applied or when the template has no arrow decorated box.
    /// </summary>
    public Rect GetMaskBounds()
    {
        return _arrowDecoratedBox is { } box && box.TryGetCurrentMaskBounds(this, out var bounds)
            ? bounds
            : Bounds;
    }

    /// <summary>
    /// Returns the background of the arrow decorated box of the template, for the shadow mask, or
    /// <see langword="null" /> before the template is applied, when the template has no arrow decorated box, or
    /// when the box has no background.
    /// </summary>
    public IBrush? GetMaskBackground()
    {
        return _arrowDecoratedBox?.Background;
    }

    #region 实现 IArrowAwareShadowMaskInfoProvider 接口

    AbstractArrowDecoratedBox? IArrowAwareShadowMaskInfoProvider.GetArrowDecoratedBox() => _arrowDecoratedBox;

    #endregion

    private void HandleMenuItemClicked(RoutedEventArgs args)
    {
        if (args.Source is MenuItem menuItem)
        {
            var ev = new FlyoutMenuItemClickedEventArgs(MenuItemClickedEvent, menuItem);
            RaiseEvent(ev);
        }
    }

    private void ConfigureEffectiveMaxPopupHeight()
    {
        SetCurrentValue(EffectiveMaxPopupHeightProperty,
            MenuPopupScrollHost.CalculateMaxHeight(IsScrollEnabled, MaxVisibleRows, MaxPopupHeight, ItemHeight, Padding));
    }
}

/// <summary>
/// The arguments of the <see cref="MenuFlyoutPresenter.MenuItemClicked" /> event: they carry the menu item
/// that was clicked.
/// </summary>
public class FlyoutMenuItemClickedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// The menu item whose click raised the event.
    /// </summary>
    public MenuItem Item { get; }

    /// <summary>
    /// Creates the arguments for a click on the given menu item.
    /// </summary>
    /// <param name="routedEvent">
    /// The routed event that the arguments are raised with; the presenter passes
    /// <see cref="MenuFlyoutPresenter.MenuItemClickedEvent" />.
    /// </param>
    /// <param name="menuItem">
    /// The clicked menu item, exposed as <see cref="Item" />.
    /// </param>
    public FlyoutMenuItemClickedEventArgs(RoutedEvent routedEvent, MenuItem menuItem)
        : base(routedEvent)
    {
        Item = menuItem;
    }
}
