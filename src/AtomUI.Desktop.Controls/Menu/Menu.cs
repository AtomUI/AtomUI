using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaMenu = Avalonia.Controls.Menu;

/// <summary>
/// A horizontal menu bar whose entries open their submenu in a dropdown.
/// Each item is shown by a first-level <see cref="MenuItem" /> container; a <see cref="MenuItemGroupData" /> item
/// becomes a titled <see cref="MenuItemGroup" /> and a <see cref="MenuSeparatorData" /> item a vertical separator.
/// A menu hosted in a detached title-bar popup lies outside the visual tree of its host window, so it relays
/// item clicks to that window itself.
/// </summary>
public partial class Menu : AvaloniaMenu,
                            ICustomizableSizeTypeAware,
                            IMotionAwareControl,
                            IScrollAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Menu>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Menu>();

    /// <summary>
    /// Identifies the <see cref="IsScrollEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollEnabledProperty =
        ScrollAwareControlProperty.IsScrollEnabledProperty.AddOwner<Menu>();

    /// <summary>
    /// Identifies the <see cref="MaxVisibleRows" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxVisibleRowsProperty =
        AvaloniaProperty.Register<Menu, int>(nameof(MaxVisibleRows), 10, inherits: true, validate: static rows => rows > 0);

    /// <summary>
    /// Identifies the <see cref="MaxPopupHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> MaxPopupHeightProperty =
        AvaloniaProperty.Register<Menu, double?>(nameof(MaxPopupHeight), inherits: true,
            validate: static height => height is null || height > 0 && double.IsFinite(height.Value));

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        Flyout.PopupHostModeProperty.AddOwner<Menu>();

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<Menu>();

    /// <summary>
    /// Size preset of the bar and its first-level entries. The default is <c>Middle</c>. In <c>Custom</c>
    /// the theme supplies base values and leaves sizing to the caller. Local values on an entry take
    /// precedence over the defaults supplied by the menu.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Enables the motion of the submenu popups. The theme sets it from the <c>EnableMotion</c> token of the menu.
    /// The value is bound through to every first-level <see cref="MenuItem" />, so the entries and their popups
    /// follow it. Popup exit animations do not defer the logical close of the menu.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the items of a submenu popup are hosted in a scroll viewer. A submenu with more than
    /// <see cref="MaxVisibleRows" /> rows is then limited to that many item rows plus the popup padding and
    /// scrolls. The value inherits, so the menu items and popups below the menu follow the value set on it.
    /// The default is <see langword="true" />.
    /// </summary>
    public bool IsScrollEnabled
    {
        get => GetValue(IsScrollEnabledProperty);
        set => SetValue(IsScrollEnabledProperty, value);
    }

    /// <summary>
    /// Positive number of rows used to limit the popup height when <see cref="IsScrollEnabled" /> is
    /// <see langword="true" />. The default is 10. Entries inherit this value unless a branch overrides it.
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
    /// The preferred host for the submenus. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }

    /// <summary>
    /// Keeps one submenu open without user interaction: the selected entry, or the first entry that has a submenu
    /// when the selected one has none. The entry becomes the selected item and stays open until this property is
    /// cleared or the menu leaves the visual tree; <see cref="Close" /> does nothing meanwhile. The request waits
    /// while no entry has a submenu yet and is applied when one is created. The value is set without replacing a
    /// binding. Gallery semantic previews pin the popup open this way so the popup parts can be inspected and
    /// highlighted.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void ReleasePinnedItem(MenuItem item)
    {
        if (ReferenceEquals(item, _pinnedOpenMenuItem))
        {
            _pinnedOpenMenuItem = null;
            item.CloseForLifecycle();
        }
    }

    #endregion

    private bool _isClosingForLifecycle;
    private bool _isApplyingPinnedOpen;
    private IDisposable? _detachedTitleBarPopupDismissRoot;
    private MenuItem? _pinnedOpenMenuItem;

    static Menu()
    {
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<Menu>(false);
    }

    /// <summary>
    /// Creates a menu bar with the standard pointer and keyboard interaction handler.
    /// </summary>
    public Menu()
        : base(new DefaultMenuInteractionHandler(false))
    {
        AddHandler(MenuItem.ClickEvent, RelayDetachedTitleBarPopupClickToHostWindow);
        AddHandler(MenuItem.IsCheckStateChangedEvent, SyncDetachedTitleBarRadioGroup);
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
        MenuContainer.Attach(this, container, item, MenuSemanticLevel.TopLevel);
        if (container is MenuItem menuItem)
        {
            PrepareMenuItem(menuItem, item, index);
        }
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        if (IsPopupPinnedOpen && container is MenuItem candidate && _pinnedOpenMenuItem is null && CanPin(candidate))
        {
            ApplyPinnedOpenMenuItem(candidate, index);
        }
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        // ItemCount changes before the presenter removes the old container. Only the updated
        // indices can identify its replacement when selection stays at the same numeric index.
        if (IsPopupPinnedOpen && _pinnedOpenMenuItem?.Parent != this && container is MenuItem)
        {
            EnsurePinnedOpenMenuItem();
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        MenuContainer.Clear(container);
        base.ClearContainerForItemOverride(container);
    }

    /// <summary>
    /// Keeps the pinned-open submenu in step after the base member has handled the change: turning
    /// <see cref="IsPopupPinnedOpen" /> on pins an entry and turning it off releases the pinned one; while a
    /// submenu is pinned, a change of <c>SelectedIndex</c> makes the pinned submenu follow the selection, unless
    /// the menu is closing because it leaves the visual tree.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty && IsOpen)
        {
            _pendingClose?.Interrupt();
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            if (change.GetNewValue<bool>())
            {
                EnsurePinnedOpenMenuItem();
            }
            else
            {
                ClearPinnedOpenMenuItem();
            }
        }
        else if (change.Property == SelectedIndexProperty && IsPopupPinnedOpen && !_isClosingForLifecycle)
        {
            EnsurePinnedOpenMenuItem();
        }
    }

    /// <summary>
    /// Calls the base member, then applies a pending <see cref="IsPopupPinnedOpen" /> request. Pinning needs item
    /// containers that are realized inside the visual tree.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        EnsurePinnedOpenMenuItem();
    }

    /// <summary>
    /// Closes the pinned-open submenu before the base member is called, because the menu leaves the visual tree:
    /// every entry is closed together with its submenus, and <c>Closed</c> is raised when the menu was open.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (IsPopupPinnedOpen || IsOpen || _pendingClose is not null)
        {
            CloseForLifecycle();
        }

        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Called for each first-level <see cref="MenuItem" /> container after the menu has filled in its header, its
    /// item data and the forwarded properties, and before the pinned-open request is applied to it. Not called for
    /// separators and groups. The default implementation does nothing.
    /// </summary>
    protected virtual void PrepareMenuItem(MenuItem menuItem, object? item, int index)
    {
    }

    /// <summary>
    /// Registers this menu as the dismiss root of its detached title-bar popup, if any.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ConfigureDetachedTitleBarPopupDismissRoot();
    }

    /// <summary>
    /// Releases the registration of the menu as the dismiss root of a detached title-bar popup, then calls the
    /// base member.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        DetachedTitleBarPopupSupport.ClearDismissRoot(ref _detachedTitleBarPopupDismissRoot);
        base.OnDetachedFromLogicalTree(e);
    }

    /// <summary>
    /// Calls the base member, then refreshes the registration of the menu as the dismiss root of a detached
    /// title-bar popup, so that it follows the host window the menu has at that time.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ConfigureDetachedTitleBarPopupDismissRoot();
    }

    /// <summary>
    /// Closes the active branches and publishes one closed event synchronously. Each popup finishes its
    /// own exit motion. A pinned menu stays open until the pin is released or its host is detached.
    /// </summary>
    public override void Close()
    {
        RequestClose();
    }

    private void EnsurePinnedOpenMenuItem()
    {
        if (!IsPopupPinnedOpen || !this.IsAttachedToVisualTree() || _isApplyingPinnedOpen)
        {
            return;
        }

        MenuItem? menuItem = null;
        var index = SelectedIndex;
        if (index >= 0 && ContainerFromIndex(index) is MenuItem selectedItem && CanPin(selectedItem))
        {
            menuItem = selectedItem;
        }
        else
        {
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is MenuItem candidate && CanPin(candidate))
                {
                    menuItem = candidate;
                    index = i;
                    break;
                }
            }
        }

        if (menuItem is not null)
        {
            ApplyPinnedOpenMenuItem(menuItem, index);
        }
        else if (_pinnedOpenMenuItem is { } previous)
        {
            ClearPinnedOpenMenuItem();
            previous.CloseForLifecycle();
        }
    }

    private bool CanPin(MenuItem item)
    {
        return ReferenceEquals(item.Parent, this) && item.HasSubMenu && item.IsEffectivelyEnabled && item.IsVisible;
    }

    private void ApplyPinnedOpenMenuItem(MenuItem menuItem, int index)
    {
        if (_isApplyingPinnedOpen || _isClosingForLifecycle)
        {
            return;
        }

        // SetCurrentValue(SelectedIndexProperty) triggers the pinning evaluation again. The re-entrancy guard
        // keeps it from being applied twice.
        _isApplyingPinnedOpen = true;
        try
        {
            if (!ReferenceEquals(_pinnedOpenMenuItem, menuItem))
            {
                if (_pinnedOpenMenuItem != null)
                {
                    _pinnedOpenMenuItem.CloseForLifecycle();
                }

                _pinnedOpenMenuItem = menuItem;
            }

            SetCurrentValue(SelectedIndexProperty, index);
            menuItem.IsPopupPinnedOpen = true;
        }
        finally
        {
            _isApplyingPinnedOpen = false;
        }
    }

    private void ClearPinnedOpenMenuItem()
    {
        if (_pinnedOpenMenuItem == null)
        {
            return;
        }

        _pinnedOpenMenuItem.IsPopupPinnedOpen = false;
        _pinnedOpenMenuItem = null;
    }

    private void CancelHover()
    {
        if (InteractionHandler is DefaultMenuInteractionHandler interactionHandler)
        {
            interactionHandler.CancelPendingHoverOperations();
        }
    }

    private void CloseForLifecycle()
    {
        _isClosingForLifecycle = true;
        try
        {
            CancelHover();
            ClearPinnedOpenMenuItem();
            if (_pendingClose is { } closing)
            {
                closing.CloseForLifecycle();
            }
            else if (IsOpen)
            {
                RequestClose();
            }
            else
            {
                MenuContainer.CloseForLifecycle(this);
                SetCurrentValue(SelectedIndexProperty, -1);
            }
        }
        finally
        {
            _isClosingForLifecycle = false;
        }
    }

    private void HandleMenuClosed()
    {
        IsOpen = false;
        SetCurrentValue(SelectedIndexProperty, -1);
        RaiseEvent(new RoutedEventArgs
        {
            RoutedEvent = ClosedEvent,
            Source      = this
        });
    }

    private void ConfigureDetachedTitleBarPopupDismissRoot()
    {
        _detachedTitleBarPopupDismissRoot =
            DetachedTitleBarPopupSupport.UpdateDismissRoot(
                this,
                _detachedTitleBarPopupDismissRoot,
                () => IsOpen,
                Close,
                IsInteractionInsideMenu);
    }

    // Title-bar overlay menus are outside the host Window's visual tree, so the
    // default menu root cannot relay clicks or manage radio groups for this case.
    private void RelayDetachedTitleBarPopupClickToHostWindow(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not MenuItem ||
            !DetachedTitleBarPopupSupport.TryResolveHostWindow(this, out var hostWindow))
        {
            return;
        }

        var relayedArgs = new RoutedEventArgs(MenuItem.ClickEvent)
        {
            Source = e.Source
        };
        hostWindow.RaiseRoutedEventFromOverlay((MenuItem)e.Source, relayedArgs);
        e.Handled = relayedArgs.Handled;
    }

    private void SyncDetachedTitleBarRadioGroup(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not MenuItem checkedItem ||
            !checkedItem.IsChecked ||
            checkedItem.ToggleType != MenuItemToggleType.Radio ||
            !DetachedTitleBarPopupSupport.TryResolveHostWindow(this, out _))
        {
            return;
        }

        if (string.IsNullOrEmpty(checkedItem.GroupName))
        {
            UncheckSiblingRadioItems(checkedItem);
        }
        else
        {
            UncheckNamedRadioGroup(checkedItem);
        }
    }

    private static void UncheckSiblingRadioItems(MenuItem checkedItem)
    {
        var parent = ((ILogical)checkedItem).LogicalParent;
        if (parent is null)
        {
            return;
        }

        foreach (var sibling in parent.LogicalChildren)
        {
            if (sibling is MenuItem menuItem &&
                !ReferenceEquals(menuItem, checkedItem) &&
                menuItem.ToggleType == MenuItemToggleType.Radio &&
                string.IsNullOrEmpty(menuItem.GroupName) &&
                menuItem.IsChecked)
            {
                menuItem.SetCurrentValue(MenuItem.IsCheckedProperty, false);
            }
        }
    }

    private void UncheckNamedRadioGroup(MenuItem checkedItem)
    {
        foreach (var menuItem in EnumerateMenuItems(this))
        {
            if (!ReferenceEquals(menuItem, checkedItem) &&
                menuItem.ToggleType == MenuItemToggleType.Radio &&
                menuItem.GroupName == checkedItem.GroupName &&
                menuItem.IsChecked)
            {
                menuItem.SetCurrentValue(MenuItem.IsCheckedProperty, false);
            }
        }
    }

    private static IEnumerable<MenuItem> EnumerateMenuItems(ILogical owner)
    {
        foreach (var child in owner.LogicalChildren)
        {
            if (child is MenuItem menuItem)
            {
                yield return menuItem;
            }

            if (child is MenuItem or MenuItemGroup)
            {
                foreach (var descendant in EnumerateMenuItems(child))
                {
                    yield return descendant;
                }
            }
        }
    }

    private bool IsInteractionInsideMenu(ILogical control)
    {
        if (this.IsLogicalAncestorOf(control))
        {
            return true;
        }

        var current = control as StyledElement;
        while (current is not null)
        {
            if (ReferenceEquals(current, this))
            {
                return true;
            }

            current = current.Parent;
        }

        return false;
    }
}
