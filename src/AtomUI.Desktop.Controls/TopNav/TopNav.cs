using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A top navigation that lays out the top-level <see cref="INavNode" /> entries of a tree in a row and marks the
/// selected one with an active bar. A top-level node with entries opens them below its item as a cascading menu
/// flyout, through a <see cref="FlyoutHost" /> of the item; the flyout is created when it opens for the first time.
/// The control creates item containers for the top-level entries only.
/// </summary>
/// <remarks>
/// <para>
/// A <see cref="NavGroup" /> at the root contributes its entries to the row in place, in order, as top-level entries;
/// its title is not shown. So the same entry tree can be given to this control or to a side navigation. A
/// <see cref="NavDivider" /> at the root is shown as a vertical line between two items.
/// </para>
/// <para>
/// The control never sets or coerces its own <c>Width</c> or <c>Height</c>; the row takes its height from its
/// template. Entries that do not fit are not collapsed into an overflow menu.
/// </para>
/// <para>
/// The control is a single Tab stop and keeps the keyboard focus itself. Left and Right move a keyboard active item
/// over the enabled items; Down, Enter and Space open the flyout of an item with entries and move the focus into the
/// menu, and Enter and Space activate an item without entries like a pointer release. Escape in the flyout closes it
/// and gives the focus back to its item. Automation sees the control as a list.
/// </para>
/// <para>
/// Semantic parts: <c>item</c>, <c>itemIcon</c> and <c>itemContent</c> are the top-level items of the row, their
/// icons and their content areas, also those of items that a root group contributes. <c>subMenu.item</c>,
/// <c>subMenu.itemIcon</c> and <c>subMenu.itemContent</c> are the items of the flyouts at every depth, and
/// <c>subMenu.itemTitle</c> and <c>subMenu.list</c> the titles and entry lists of the groups inside the flyouts.
/// <c>popup.root</c> is the frame of each flyout popup and of its submenu popups. The row has no group titles or
/// lists, so there are no top-level <c>itemTitle</c> and <c>list</c> parts.
/// </para>
/// </remarks>
[PseudoClasses(TopNavPseudoClass.DarkStyle, TopNavPseudoClass.LightStyle)]
public partial class TopNav : ItemsControl, IMotionAwareControl, INavActivationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SelectedItem" /> property.
    /// </summary>
    public static readonly DirectProperty<TopNav, INavNode?> SelectedItemProperty =
        AvaloniaProperty.RegisterDirect<TopNav, INavNode?>(
            nameof(SelectedItem),
            o => o.SelectedItem,
            (o, v) => o.SelectedItem = v,
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="DefaultSelectedPath" /> property.
    /// </summary>
    public static readonly DirectProperty<TopNav, TreeNodePath?> DefaultSelectedPathProperty =
        AvaloniaProperty.RegisterDirect<TopNav, TreeNodePath?>(
            nameof(DefaultSelectedPath),
            o => o.DefaultSelectedPath,
            (o, v) => o.DefaultSelectedPath = v);

    /// <summary>
    /// Identifies the <see cref="IsDarkStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<TopNav, bool>(nameof(IsDarkStyle));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TopNav>();

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        FlyoutHost.IsPopupPinnedOpenProperty.AddOwner<TopNav>();

    private readonly NavSelectionState _selectionState;

    /// <summary>
    /// Gets or sets the selected node, or <see langword="null" /> for no selection. The item of a selected top-level
    /// node is marked selected; for a deeper node the item of its top-level ancestor is marked as its path, and no
    /// flyout opens. Setting a node raises <see cref="NodeSelected" /> when the property still holds the node after its
    /// change notification; it does not run the node command or raise <see cref="ItemClick" />. The value returns to
    /// <see langword="null" /> when a change of the entries removes the node from the navigation. A node that is not
    /// in the entries of the control is accepted as well and raises <see cref="NodeSelected" />; the next change of the
    /// entries at any depth that removes, replaces or resets entries returns the value to <see langword="null" /> while
    /// the entries do not contain the node.
    /// </summary>
    public INavNode? SelectedItem
    {
        get => _selectionState.Selected;
        set
        {
            var oldValue = _selectionState.Selected;
            if (!_selectionState.Set(value))
            {
                return;
            }

            // The item marks are applied before observers of the property run. An observer can select another
            // node; the event is then left to that newer selection.
            RaisePropertyChanged(SelectedItemProperty, oldValue, value);
            if (value is not null && ReferenceEquals(_selectionState.Selected, value))
            {
                RaiseNodeSelected(value);
            }
        }
    }

    private TreeNodePath? _defaultSelectedPath;

    /// <summary>
    /// Gets or sets the path of the node that is selected each time the control loads while
    /// <see cref="SelectedItem" /> is <see langword="null" />. The segments of the path are matched against the
    /// <c>ItemKey</c> of the nodes, from a top-level node down; a path that does not match completely selects nothing.
    /// The selection opens no flyout and raises <see cref="NodeSelected" /> like an assignment to
    /// <see cref="SelectedItem" />.
    /// </summary>
    public TreeNodePath? DefaultSelectedPath
    {
        get => _defaultSelectedPath;
        set => SetAndRaise(DefaultSelectedPathProperty, ref _defaultSelectedPath, value);
    }

    /// <summary>
    /// Gets or sets whether the control, its items and their flyouts are painted with the dark colors, such as the
    /// <c>DarkMenuBg</c> and <c>DarkItemColor</c> tokens of <c>TopNavToken</c>, instead of the light ones.
    /// </summary>
    public bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the items play their state transitions and the flyouts their open and close motion. The
    /// theme supplies the <c>EnableMotion</c> token when no value is set.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the flyout of one top-level item stays open without user interaction, so that the parts
    /// of the flyout can be inspected, as Gallery semantic previews do. The flyout that is open is kept; otherwise the
    /// first enabled top-level item with entries opens its flyout. The value is forwarded to the
    /// <see cref="FlyoutHost" /> of that item.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="NodeSelected" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<NavNodeSelectedEventArgs> NodeSelectedEvent =
        RoutedEvent.Register<TopNav, NavNodeSelectedEventArgs>(nameof(NodeSelected), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="ItemClick" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<NavItemClickEventArgs> ItemClickEvent =
        RoutedEvent.Register<TopNav, NavItemClickEventArgs>(nameof(ItemClick), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised after a selection is committed, while <see cref="SelectedItem" /> holds the node: for a node without
    /// entries that the user activated, in the row or in a flyout, for a node assigned to <see cref="SelectedItem" />
    /// and for a node reached through <see cref="DefaultSelectedPath" />. It is not raised when
    /// <see cref="SelectedItem" /> no longer holds the node after its change notification, for
    /// <see langword="null" />, or when the selected node is activated again. During a user activation it comes before
    /// the node command; a handler that changes <see cref="SelectedItem" /> stops that activation, so the command does
    /// not run and <see cref="ItemClick" /> is not raised.
    /// </summary>
    public event EventHandler<NavNodeSelectedEventArgs>? NodeSelected
    {
        add => AddHandler(NodeSelectedEvent, value);
        remove => RemoveHandler(NodeSelectedEvent, value);
    }

    /// <summary>
    /// Raised after user activation and any node command. A leaf must still be selected and the node
    /// must still belong to this navigation. Removing or disabling the node during selection cancels
    /// the pending command and click. Releasing outside the pressed header also cancels activation.
    /// Pointer activation of a parent opens its flyout without selecting it. Opening a flyout with
    /// the keyboard raises no click.
    /// </summary>
    public event EventHandler<NavItemClickEventArgs>? ItemClick
    {
        add => AddHandler(ItemClickEvent, value);
        remove => RemoveHandler(ItemClickEvent, value);
    }

    #endregion

    #region 内部协作 API

    internal void ActivateNode(INavNode node) => NavNodeActivation.Commit(this, node);

    internal TopNavKeyboardNavigator KeyboardNavigator => _keyboardNavigator;

    internal NavSelectionState SelectionState => _selectionState;

    internal bool ContainsNode(INavNode node) => NavEntryGraph.ContainsNode(Items, node);

    /// <summary>
    /// Applies a user selection of <paramref name="node" /> through <see cref="SelectedItem" />, whose setter raises
    /// <see cref="NodeSelected" />; an already selected node is left as it is. Returns whether
    /// <see cref="SelectedItem" /> still holds the node afterwards, so that the activation stops when an observer or an
    /// event handler selected another node.
    /// </summary>
    internal bool CommitSelection(INavNode node)
    {
        if (ReferenceEquals(SelectedItem, node))
        {
            return true;
        }

        SetCurrentValue(SelectedItemProperty, node);
        return ReferenceEquals(SelectedItem, node);
    }

    internal void RaiseItemClick(INavNode node)
    {
        RaiseEvent(new NavItemClickEventArgs(ItemClickEvent, node));
    }

    /// <summary>
    /// Drops every reference to an item container that is about to be cleared for recycling.
    /// </summary>
    internal void ForgetItem(TopNavItem item)
    {
        _selectionState.Forget(item);
        _activation.Forget(item);
        _keyboardNavigator.Forget(item);
    }

    /// <summary>
    /// Applies <see cref="IsPopupPinnedOpen" />: while it is set and the navigation is in a visual tree, exactly one
    /// item pins its flyout open.
    /// </summary>
    internal void ReconcilePinned()
    {
        NavItemFlyout.ReconcilePinned(EnumerateRealizedItems(), IsPopupPinnedOpen && this.IsAttachedToVisualTree());
    }

    /// <summary>
    /// Returns the realized item container of the top-level <paramref name="node" />, or <see langword="null" />. No
    /// container is created.
    /// </summary>
    internal TopNavItem? FindRealizedItem(INavNode node)
    {
        return _selectionState.Find(node) as TopNavItem;
    }

    /// <summary>
    /// The realized item containers in display order, also those inside the containers of root groups.
    /// </summary>
    internal IEnumerable<TopNavItem> EnumerateRealizedItems() => EnumerateRealizedItems(this);

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel =
        new(() => new StackPanel { Orientation = Orientation.Horizontal });

    private readonly NavEntryOwnershipCoordinator _entryOwnershipCoordinator;

    private readonly NavEntryTreeObserver _entryTreeObserver;

    private readonly NavPointerActivation _activation;

    private readonly TopNavKeyboardNavigator _keyboardNavigator;

    static TopNav()
    {
        ItemsPanelProperty.OverrideDefaultValue<TopNav>(DefaultPanel);
        KeyboardNavigation.TabNavigationProperty.OverrideDefaultValue<TopNav>(KeyboardNavigationMode.Once);
        FocusableProperty.OverrideDefaultValue<TopNav>(true);
        AutomationProperties.AccessibilityViewProperty.OverrideDefaultValue<TopNav>(AccessibilityView.Control);
        AutomationProperties.ControlTypeOverrideProperty.OverrideDefaultValue<TopNav>(AutomationControlType.List);
    }

    /// <summary>
    /// Creates an empty top navigation. Entries added to <c>Items</c> are checked so that an entry belongs to at most
    /// one owner.
    /// </summary>
    public TopNav()
    {
        _selectionState            = new NavSelectionState(this);
        _entryOwnershipCoordinator = new NavEntryOwnershipCoordinator(this, () => Items);
        _entryTreeObserver         = new NavEntryTreeObserver(Items, HandleEntryTreeChanged);
        _activation                = new NavPointerActivation(this, ActivateNode);
        _keyboardNavigator         = new TopNavKeyboardNavigator(this);
        Items.CollectionChanged += HandleItemsCollectionChanged;
        UpdatePseudoClasses();
    }

    /// <summary>
    /// Calls the base method, then refreshes the <c>:dark</c> and <c>:light</c> pseudo-classes after
    /// <see cref="IsDarkStyle" /> changes and applies <see cref="IsPopupPinnedOpen" />. A derived override must call
    /// this method.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsDarkStyleProperty)
        {
            UpdatePseudoClasses();
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            ReconcilePinned();
        }
    }

    /// <summary>
    /// Calls the base method, then applies <see cref="DefaultSelectedPath" /> while no node is selected. A derived
    /// override must call this method.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (SelectedItem is null && DefaultSelectedPath is { Length: > 0 } path)
        {
            var nodes = NavEntryGraph.ResolvePath(Items, path);
            if (nodes.Count == path.Length)
            {
                SetCurrentValue(SelectedItemProperty, nodes[^1]);
            }
        }
    }

    /// <summary>
    /// Lets the keyboard navigation handle a key without modifiers that is pressed while the control itself has
    /// focus, then calls the base method. A derived override must call this method.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled &&
            ReferenceEquals(e.Source, this) &&
            e.KeyModifiers == KeyModifiers.None &&
            _keyboardNavigator.HandleKey(e.Key))
        {
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }

    /// <summary>
    /// Calls the base method, then makes the keyboard focus visible when the control itself received focus by Tab or
    /// directional navigation, and hides it when an element inside the control received focus. A derived override
    /// must call this method.
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (!ReferenceEquals(e.Source, this))
        {
            _keyboardNavigator.SetFocusVisible(false);
        }
        else if (e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)
        {
            _keyboardNavigator.SetFocusVisible(true);
        }

        _keyboardNavigator.UpdateFocusOutline();
    }

    /// <summary>
    /// Calls the base method, then hides the keyboard focus indication when the control itself lost focus. A derived
    /// override must call this method.
    /// </summary>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        if (ReferenceEquals(e.Source, this))
        {
            _keyboardNavigator.SetFocusVisible(false);
        }

        _keyboardNavigator.UpdateFocusOutline();
    }

    /// <summary>
    /// Calls the base method, then pins the flyout of a top-level item open again when
    /// <see cref="IsPopupPinnedOpen" /> is set. A derived override must call this method.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ReconcilePinned();
    }

    /// <summary>
    /// Calls the base method, then forgets the keyboard active item and removes the keyboard focus outline. A derived
    /// override must call this method.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _keyboardNavigator.Reset();
    }

    /// <summary>
    /// Returns <see langword="true" /> for every entry and sets <paramref name="recycleKey" /> to the key of its kind,
    /// so that containers are recycled only within their kind. An entry of another type throws
    /// <see cref="InvalidOperationException" />.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return TopNavEntryContainers.NeedsEntryContainer(this, item, index, out recycleKey);
    }

    /// <summary>
    /// Creates the container for an entry from its recycle key: an item for a node, a container that continues the
    /// row for a group and a vertical line for a divider.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return TopNavEntryContainers.CreateEntryContainer(item, index, recycleKey);
    }

    /// <summary>
    /// Calls the base method, then binds a generated container to its entry and gives an item the selection marks of
    /// its node.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        TopNavEntryContainers.PrepareEntryContainer(this, container, item, index);
    }

    /// <summary>
    /// Releases what a generated container borrowed from its entry before the base method recycles it.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control container)
    {
        TopNavEntryContainers.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    /// <summary>
    /// Provides single-selection automation without realizing hidden items.
    /// </summary>
    protected override AutomationPeer OnCreateAutomationPeer() => new NavAutomationPeer(this, _selectionState);

    #region 实现 INavActivationOwner 接口

    void INavActivationOwner.ActivateParent(INavNode node)
    {
        FindRealizedItem(node)?.OpenFlyout(focusMenu: false);
    }

    bool INavActivationOwner.ContainsNode(INavNode node) => ContainsNode(node);

    bool INavActivationOwner.CommitSelection(INavNode node) => CommitSelection(node);

    void INavActivationOwner.RaiseItemClick(INavNode node) => RaiseItemClick(node);

    #endregion

    private void HandleItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _entryOwnershipCoordinator.Synchronize(e);
        _entryTreeObserver.RootChanged(e);
    }

    private void RaiseNodeSelected(INavNode node)
    {
        RaiseEvent(new NavNodeSelectedEventArgs(NodeSelectedEvent, node));
    }

    private void HandleEntryTreeChanged(INotifyCollectionChanged? source, NotifyCollectionChangedEventArgs e)
    {
        if (source is NavEntryCollection { Owner: INavNode node })
        {
            FindRealizedItem(node)?.UpdateHasChildren();
        }
        else if (source is not null and not NavEntryCollection)
        {
            // Custom nodes may share one collection. Only anchors that use this source can change role.
            foreach (var item in EnumerateRealizedItems())
            {
                if (ReferenceEquals(item.Node?.Entries, source))
                {
                    item.UpdateHasChildren();
                }
            }
        }

        if (e.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace or
            NotifyCollectionChangedAction.Reset)
        {
            _keyboardNavigator.Revalidate();
            if (SelectedItem is { } selected && !ContainsNode(selected))
            {
                SetCurrentValue(SelectedItemProperty, null);
            }

            if (IsPopupPinnedOpen)
            {
                ReconcilePinned();
            }
        }

        _selectionState.RefreshPath();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(TopNavPseudoClass.DarkStyle, IsDarkStyle);
        PseudoClasses.Set(TopNavPseudoClass.LightStyle, !IsDarkStyle);
    }

    private static IEnumerable<TopNavItem> EnumerateRealizedItems(ItemsControl owner)
    {
        foreach (var container in owner.GetRealizedContainers())
        {
            switch (container)
            {
                case TopNavItem item:
                    yield return item;
                    break;
                case TopNavGroupItem group:
                    foreach (var groupedItem in EnumerateRealizedItems(group))
                    {
                        yield return groupedItem;
                    }
                    break;
            }
        }
    }
}
