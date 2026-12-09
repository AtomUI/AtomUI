using System.Collections.Specialized;
using AtomUI.Animations;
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
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A side navigation that shows a tree of <see cref="INavNode" /> entries, with optional groups and dividers. A node
/// that has child entries expands in place: its children are shown below its header. Which nodes are expanded is
/// kept by node inside the control, so it survives the recycling of item containers.
/// </summary>
/// <remarks>
/// <para>
/// The control never sets or coerces its own <c>Width</c> or <c>MinWidth</c>; it is laid out by its content and its
/// parent.
/// </para>
/// <para>
/// The control is a single Tab stop and keeps the keyboard focus itself. The arrow keys move a keyboard active item
/// over the visible enabled items, Right and Left expand and collapse, and Enter and Space activate the active item
/// like a pointer release. Automation sees the control as a list.
/// </para>
/// <para>
/// While <see cref="IsCollapsed" /> is set the control shows an icon rail of the <c>InlineCollapsedWidth</c> token,
/// and the drawn width moves between the two states with <see cref="CollapseMotion" /> and <see cref="ExpandMotion" />,
/// which the design language supplies. The item containers and the
/// expansion of the nodes are kept. A top-level node with entries opens its entries as a cascading menu flyout,
/// through a <see cref="FlyoutHost" /> of its item; the flyout is created when it opens for the first time.
/// </para>
/// </remarks>
[PseudoClasses(SideNavPseudoClass.DarkStyle, SideNavPseudoClass.LightStyle, SideNavPseudoClass.Collapsed)]
public partial class SideNav : ItemsControl, IMotionAwareControl, INavActivationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsAccordion" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAccordionProperty =
        AvaloniaProperty.Register<SideNav, bool>(nameof(IsAccordion));

    /// <summary>
    /// Identifies the <see cref="DefaultExpandedPaths" /> property.
    /// </summary>
    public static readonly DirectProperty<SideNav, IList<TreeNodePath>?> DefaultExpandedPathsProperty =
        AvaloniaProperty.RegisterDirect<SideNav, IList<TreeNodePath>?>(
            nameof(DefaultExpandedPaths),
            o => o.DefaultExpandedPaths,
            (o, v) => o.DefaultExpandedPaths = v);

    /// <summary>
    /// Identifies the <see cref="SelectedItem" /> property.
    /// </summary>
    public static readonly DirectProperty<SideNav, INavNode?> SelectedItemProperty =
        AvaloniaProperty.RegisterDirect<SideNav, INavNode?>(
            nameof(SelectedItem),
            o => o.SelectedItem,
            (o, v) => o.SelectedItem = v,
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="DefaultSelectedPath" /> property.
    /// </summary>
    public static readonly DirectProperty<SideNav, TreeNodePath?> DefaultSelectedPathProperty =
        AvaloniaProperty.RegisterDirect<SideNav, TreeNodePath?>(
            nameof(DefaultSelectedPath),
            o => o.DefaultSelectedPath,
            (o, v) => o.DefaultSelectedPath = v);

    /// <summary>
    /// Identifies the <see cref="Header" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<SideNav, object?>(nameof(Header));

    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<SideNav, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>
    /// Identifies the <see cref="Footer" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<SideNav, object?>(nameof(Footer));

    /// <summary>
    /// Identifies the <see cref="FooterTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.Register<SideNav, IDataTemplate?>(nameof(FooterTemplate));

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<SideNav, double>(nameof(ItemSpacing), inherits: true);

    /// <summary>
    /// Identifies the <see cref="IsDarkStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<SideNav, bool>(nameof(IsDarkStyle));

    /// <summary>
    /// Identifies the <see cref="IsItemBackgroundEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsItemBackgroundEnabledProperty =
        AvaloniaProperty.Register<SideNav, bool>(nameof(IsItemBackgroundEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SideNav>();

    /// <summary>
    /// Identifies the <see cref="IsCollapsed" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCollapsedProperty =
        AvaloniaProperty.Register<SideNav, bool>(nameof(IsCollapsed));

    /// <summary>
    /// Identifies the <see cref="IsCollapsedTooltipEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCollapsedTooltipEnabledProperty =
        AvaloniaProperty.Register<SideNav, bool>(nameof(IsCollapsedTooltipEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        FlyoutHost.IsPopupPinnedOpenProperty.AddOwner<SideNav>();

    /// <summary>
    /// Identifies the <see cref="CollapseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CollapseMotionProperty =
        AvaloniaProperty.Register<SideNav, AbstractMotion?>(nameof(CollapseMotion));

    /// <summary>
    /// Identifies the <see cref="ExpandMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> ExpandMotionProperty =
        AvaloniaProperty.Register<SideNav, AbstractMotion?>(nameof(ExpandMotion));

    /// <summary>
    /// Identifies the <see cref="SubMenuOpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> SubMenuOpenMotionProperty =
        AvaloniaProperty.Register<SideNav, AbstractMotion?>(nameof(SubMenuOpenMotion));

    /// <summary>
    /// Identifies the <see cref="SubMenuCloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> SubMenuCloseMotionProperty =
        AvaloniaProperty.Register<SideNav, AbstractMotion?>(nameof(SubMenuCloseMotion));

    /// <summary>
    /// Gets or sets whether at most one top-level node is expanded: expanding one collapses the other top-level
    /// nodes. Nested nodes are not affected. Turning it on collapses every top-level node.
    /// </summary>
    public bool IsAccordion
    {
        get => GetValue(IsAccordionProperty);
        set => SetValue(IsAccordionProperty, value);
    }

    private IList<TreeNodePath>? _defaultExpandedPaths;

    /// <summary>
    /// Gets or sets the paths of the nodes that are expanded when the control loads for the first time. The segments
    /// of a path are matched against the <c>ItemKey</c> of the nodes, from a top-level node down. Every node on a
    /// path is expanded, the last one included; a path that does not match stops at its last matching node. Later
    /// loads and later changes of the value have no effect.
    /// </summary>
    public IList<TreeNodePath>? DefaultExpandedPaths
    {
        get => _defaultExpandedPaths;
        set => SetAndRaise(DefaultExpandedPathsProperty, ref _defaultExpandedPaths, value);
    }

    /// <summary>
    /// Gets or sets the selected node, or <see langword="null" /> for no selection. The item of the node is marked
    /// selected and the items of its ancestors are marked as its path, also while they are collapsed; setting the
    /// value expands no node and creates no item container. Setting a node raises <see cref="NodeSelected" /> when
    /// the property still holds the node after its change notification; it does not run the node command or raise
    /// <see cref="ItemClick" />. The value returns to <see langword="null" /> when a change of the entries removes
    /// the node from the navigation. A node that is not in the entries of the control is accepted as well and raises
    /// <see cref="NodeSelected" />; the next change of the entries at any depth that removes, replaces or resets
    /// entries returns the value to <see langword="null" /> while the entries do not contain the node.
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
            ApplySelectionMarks();
            RaisePropertyChanged(SelectedItemProperty, oldValue, value);
            if (value is not null && ReferenceEquals(_selectionState.Selected, value))
            {
                RaiseEvent(new NavNodeSelectedEventArgs(NodeSelectedEvent, value));
            }
        }
    }

    private TreeNodePath? _defaultSelectedPath;

    /// <summary>
    /// Gets or sets the path of the node that is selected each time the control loads while
    /// <see cref="SelectedItem" /> is <see langword="null" />. The segments of the path are matched against the
    /// <c>ItemKey</c> of the nodes, from a top-level node down; a path that does not match completely selects nothing.
    /// The selection expands no node and raises <see cref="NodeSelected" /> like an assignment to
    /// <see cref="SelectedItem" />.
    /// </summary>
    public TreeNodePath? DefaultSelectedPath
    {
        get => _defaultSelectedPath;
        set => SetAndRaise(DefaultSelectedPathProperty, ref _defaultSelectedPath, value);
    }

    /// <summary>
    /// Gets or sets the content shown above the items. It is hidden while the value is <see langword="null" />.
    /// </summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used to display <see cref="Header" />.
    /// </summary>
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown below the items. It is hidden while the value is <see langword="null" />.
    /// </summary>
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>
    /// Gets or sets the template used to display <see cref="Footer" />.
    /// </summary>
    public IDataTemplate? FooterTemplate
    {
        get => GetValue(FooterTemplateProperty);
        set => SetValue(FooterTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the gap between the top-level items and between the items inside each expanded node and group.
    /// The theme takes the value from the <c>VerticalItemsPanelSpacing</c> token when no value is set.
    /// </summary>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the control and its items are painted with the dark <c>SideNavToken</c> colors, such as
    /// <c>DarkMenuBg</c> and <c>DarkItemColor</c>, instead of the light ones.
    /// </summary>
    public bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the child items of an expanded node are drawn on their own background,
    /// <c>SubMenuItemBg</c>. When it is <see langword="false" /> that area is transparent.
    /// </summary>
    public bool IsItemBackgroundEnabled
    {
        get => GetValue(IsItemBackgroundEnabledProperty);
        set => SetValue(IsItemBackgroundEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the items play their motion, such as the expansion and collapse of child items. The
    /// theme supplies the <c>EnableMotion</c> token when no value is set.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the control shows an icon rail: the headers of the top-level items show only their icon,
    /// or the first character of the title when there is no icon, and the child items are hidden. A top-level node
    /// with entries opens them in a cascading menu flyout on the right, when the pointer rests on its item or when the
    /// keyboard activates it. The item containers and the expansion of the nodes are kept, so turning the value off
    /// shows the expanded nodes again. The rail is <c>InlineCollapsedWidth</c> wide: a navigation that stretches
    /// narrows inside its layout slot, any other one reports the narrower width to the layout. While
    /// <see cref="IsMotionEnabled" /> is set the width moves with <see cref="CollapseMotion" /> and
    /// <see cref="ExpandMotion" />, like the width of an antd inline menu whose <c>inlineCollapsed</c> changes; the
    /// control never sets <c>Width</c> itself.
    /// </summary>
    public bool IsCollapsed
    {
        get => GetValue(IsCollapsedProperty);
        set => SetValue(IsCollapsedProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a top-level node without entries shows a tooltip on its item while
    /// <see cref="IsCollapsed" /> is set. The tooltip shows the <c>Tooltip</c> of the node, or its <c>Header</c> when
    /// it has none; a node whose <c>IsTooltipEnabled</c> is <see langword="false" /> shows none. The tooltip opens on
    /// the right after 400 milliseconds, or at once within 100 milliseconds after another tooltip closed; the
    /// <c>ToolTip.Placement</c>, <c>ToolTip.ShowDelay</c> and <c>ToolTip.BetweenShowDelay</c> attached properties set
    /// on the control replace these values.
    /// </summary>
    public bool IsCollapsedTooltipEnabled
    {
        get => GetValue(IsCollapsedTooltipEnabledProperty);
        set => SetValue(IsCollapsedTooltipEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the flyout of one top-level item stays open without user interaction while
    /// <see cref="IsCollapsed" /> is set, so that the parts of the flyout can be inspected, as Gallery semantic
    /// previews do. The flyout that is open is kept; otherwise the first enabled top-level item with entries opens
    /// its flyout. The value is forwarded to the <see cref="FlyoutHost" /> of that item and has no effect while the
    /// control is expanded.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that narrows the control to its icon rail when <see cref="IsCollapsed" /> turns on, or
    /// <see langword="null" /> to narrow it at once. The theme sets the <c>SideNavCollapse</c> motion of the design
    /// language. The motion plays on the root of the template, which carries the width of the rail; a
    /// <see cref="NavigationRailMotion" /> also decides whether the open lists fold away with their motion.
    /// </summary>
    public AbstractMotion? CollapseMotion
    {
        get => GetValue(CollapseMotionProperty);
        set => SetValue(CollapseMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that widens the control back when <see cref="IsCollapsed" /> turns off, or
    /// <see langword="null" /> to widen it at once. The theme sets the <c>SideNavExpand</c> motion of the design
    /// language. A <see cref="NavigationRailMotion" /> also decides whether the open lists unfold with their motion and
    /// which motion the titles of the rail items play.
    /// </summary>
    public AbstractMotion? ExpandMotion
    {
        get => GetValue(ExpandMotionProperty);
        set => SetValue(ExpandMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that shows the child items of a node when it expands, or <see langword="null" /> to
    /// show them at once. The theme sets the <c>InlineExpand</c> motion of the design language.
    /// </summary>
    public AbstractMotion? SubMenuOpenMotion
    {
        get => GetValue(SubMenuOpenMotionProperty);
        set => SetValue(SubMenuOpenMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that hides the child items of a node when it collapses, or <see langword="null" /> to
    /// hide them at once. The theme sets the <c>InlineCollapse</c> motion of the design language.
    /// </summary>
    public AbstractMotion? SubMenuCloseMotion
    {
        get => GetValue(SubMenuCloseMotionProperty);
        set => SetValue(SubMenuCloseMotionProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="NodeSelected" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<NavNodeSelectedEventArgs> NodeSelectedEvent =
        RoutedEvent.Register<SideNav, NavNodeSelectedEventArgs>(nameof(NodeSelected), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="ItemClick" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<NavItemClickEventArgs> ItemClickEvent =
        RoutedEvent.Register<SideNav, NavItemClickEventArgs>(nameof(ItemClick), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised after a selection is committed, while <see cref="SelectedItem" /> holds the node: for a node without
    /// entries that the user activated, for a node assigned to <see cref="SelectedItem" /> and for a node reached
    /// through <see cref="DefaultSelectedPath" />. It is not raised when <see cref="SelectedItem" /> no longer holds
    /// the node after its change notification, for <see langword="null" />, or when the selected node is activated
    /// again. During a user activation it comes before the node command; a handler that changes
    /// <see cref="SelectedItem" /> stops that activation, so the command does not run and <see cref="ItemClick" /> is
    /// not raised.
    /// </summary>
    public event EventHandler<NavNodeSelectedEventArgs>? NodeSelected
    {
        add => AddHandler(NodeSelectedEvent, value);
        remove => RemoveHandler(NodeSelectedEvent, value);
    }

    /// <summary>
    /// Raised each time the user activates a node, after the node command ran. For a node without entries it follows
    /// the selection and <see cref="NodeSelected" />; for a node with entries it follows the toggle of the expansion,
    /// and the selection is unchanged. A press that is released outside the header of the item raises nothing.
    /// </summary>
    public event EventHandler<NavItemClickEventArgs>? ItemClick
    {
        add => AddHandler(ItemClickEvent, value);
        remove => RemoveHandler(ItemClickEvent, value);
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() => new StackPanel());

    private readonly NavExpansionState _expansionState = new();
    private readonly NavSelectionState _selectionState = new();
    private readonly HashSet<SideNavItem> _selectionMarkedItems = new(ReferenceEqualityComparer.Instance);
    private readonly NavEntryOwnershipCoordinator _entryOwnershipCoordinator;
    private readonly NavEntryTreeObserver _entryTreeObserver;
    private readonly SideNavActivation _activation;
    private readonly SideNavKeyboardNavigator _keyboardNavigator;
    private SideNavCollapseFrame? _collapseFrame;
    private bool _defaultExpandedPathsApplied;
    private bool _isApplyingDefaultExpandedPaths;

    static SideNav()
    {
        ItemsPanelProperty.OverrideDefaultValue<SideNav>(DefaultPanel);
        KeyboardNavigation.TabNavigationProperty.OverrideDefaultValue<SideNav>(KeyboardNavigationMode.Once);
        FocusableProperty.OverrideDefaultValue<SideNav>(true);
        AutomationProperties.AccessibilityViewProperty.OverrideDefaultValue<SideNav>(AccessibilityView.Control);
        AutomationProperties.ControlTypeOverrideProperty.OverrideDefaultValue<SideNav>(AutomationControlType.List);
    }

    /// <summary>
    /// Creates an empty side navigation. Entries added to <c>Items</c> are checked so that an entry belongs to at most
    /// one owner.
    /// </summary>
    public SideNav()
    {
        _entryOwnershipCoordinator = new NavEntryOwnershipCoordinator(this, () => Items);
        _entryTreeObserver         = new NavEntryTreeObserver(HandleEntryTreeChanged);
        _activation                = new SideNavActivation(this);
        _keyboardNavigator         = new SideNavKeyboardNavigator(this);
        Items.CollectionChanged += HandleItemsCollectionChanged;
        UpdatePseudoClasses();
    }

    /// <summary>
    /// Returns whether <paramref name="node" /> is expanded. The answer does not depend on whether an item container
    /// exists for the node.
    /// </summary>
    public bool IsNodeExpanded(INavNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return _expansionState.Contains(node);
    }

    /// <summary>
    /// Expands or collapses <paramref name="node" />. The state is kept even when no item container exists for the
    /// node, and a container that is created later shows it. While <see cref="IsAccordion" /> is set, expanding a
    /// top-level node collapses the other top-level nodes.
    /// </summary>
    public void SetNodeExpanded(INavNode node, bool isExpanded)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (!_expansionState.Set(node, isExpanded))
        {
            return;
        }

        if (isExpanded && IsAccordion && IsTopLevelNode(node))
        {
            CollapseTopLevelNodes(node);
        }

        FindRealizedItem(node)?.ApplyExpanded(isExpanded, !_isApplyingDefaultExpandedPaths);
        if (!isExpanded)
        {
            _keyboardNavigator.Revalidate();
        }
    }

    /// <summary>
    /// Calls the base method, then refreshes the <c>:dark</c> and <c>:light</c> pseudo-classes after
    /// <see cref="IsDarkStyle" /> changes, switches the icon rail after <see cref="IsCollapsed" /> changes, applies
    /// <see cref="IsPopupPinnedOpen" /> and collapses every top-level node when <see cref="IsAccordion" /> turns on.
    /// A derived override must call this method.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsDarkStyleProperty)
        {
            UpdatePseudoClasses();
        }
        else if (change.Property == IsCollapsedProperty)
        {
            // The flyouts give the icons of the child nodes back before the item containers, which follow this
            // property through their relays, show them inline again.
            if (!change.GetNewValue<bool>())
            {
                SideNavItemFlyout.ReleaseAll(this);
            }

            UpdatePseudoClasses();
            _keyboardNavigator.Revalidate();
            SideNavItemFlyout.ReconcilePinned(this);
            PlayRailMotion(change.GetNewValue<bool>());
        }
        else if (change.Property == IsPopupPinnedOpenProperty)
        {
            SideNavItemFlyout.ReconcilePinned(this);
        }
        else if (change.Property == IsAccordionProperty && change.GetNewValue<bool>())
        {
            CollapseTopLevelNodes(null);
        }
    }

    /// <summary>
    /// Calls the base method, then applies <see cref="DefaultExpandedPaths" /> on the first load and
    /// <see cref="DefaultSelectedPath" /> on every load while no node is selected. A derived override must call this
    /// method.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ApplyDefaultExpandedPaths();
        ApplyDefaultSelectedPath();
    }

    /// <summary>
    /// Lets the keyboard navigation handle a key without modifiers that is pressed while the control itself has
    /// focus, then calls the base method. Keys of a focused element inside the control, such as one in
    /// <see cref="Header" />, are left to that element. A derived override must call this method.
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
    /// Calls the base method, then forgets the keyboard active item and removes the keyboard focus outline. A derived
    /// override must call this method.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _keyboardNavigator.Reset();
    }

    /// <summary>
    /// Calls the base method, then pins the flyout of a top-level item open again when
    /// <see cref="IsPopupPinnedOpen" /> and <see cref="IsCollapsed" /> are set. A derived override must call this
    /// method.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SideNavItemFlyout.ReconcilePinned(this);
    }

    private void ApplyDefaultSelectedPath()
    {
        if (SelectedItem is null && DefaultSelectedPath is { Length: > 0 } path)
        {
            var nodes = NavEntryGraph.ResolvePath(Items, path);
            if (nodes.Count == path.Length)
            {
                SetCurrentValue(SelectedItemProperty, nodes[^1]);
            }
        }
    }

    private void ApplyDefaultExpandedPaths()
    {
        if (_defaultExpandedPathsApplied)
        {
            return;
        }

        _defaultExpandedPathsApplied = true;
        if (DefaultExpandedPaths is not { } paths)
        {
            return;
        }

        _isApplyingDefaultExpandedPaths = true;
        try
        {
            foreach (var path in paths)
            {
                foreach (var node in NavEntryGraph.ResolvePath(Items, path))
                {
                    SetNodeExpanded(node, true);
                }
            }
        }
        finally
        {
            _isApplyingDefaultExpandedPaths = false;
        }
    }

    /// <summary>
    /// Returns <see langword="true" /> for every entry and sets <paramref name="recycleKey" /> to the key of its kind,
    /// so that containers are recycled only within their kind. An entry of another type throws
    /// <see cref="InvalidOperationException" />.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return SideNavEntryContainers.NeedsEntryContainer(this, item, index, out recycleKey);
    }

    /// <summary>
    /// Creates the container for an entry from its recycle key: an item for a node, a group container for a group and
    /// a divider container for a divider.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return SideNavEntryContainers.CreateEntryContainer(item, index, recycleKey);
    }

    /// <summary>
    /// Calls the base method, then binds a generated container to its entry and gives an item the expansion state of
    /// its node.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        SideNavEntryContainers.PrepareEntryContainer(this, container, item, index);
    }

    /// <summary>
    /// Releases what a generated container borrowed from its entry before the base method recycles it.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control container)
    {
        SideNavEntryContainers.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    private void HandleItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _entryOwnershipCoordinator.Synchronize(e);
        _entryTreeObserver.Observe(Items);
        HandleEntryTreeChanged(e);
    }

    // Runs after a change of the entries at any depth: the root entries, the entries of a node or of a group.
    private void HandleEntryTreeChanged(NotifyCollectionChangedEventArgs e)
    {
        if (e.Action is not (NotifyCollectionChangedAction.Remove or
                             NotifyCollectionChangedAction.Replace or
                             NotifyCollectionChangedAction.Reset))
        {
            return;
        }

        _expansionState.Prune(IsNodeInTree);
        _keyboardNavigator.Revalidate();
        if (SelectedItem is { } selected && !IsNodeInTree(selected))
        {
            SetCurrentValue(SelectedItemProperty, null);
        }
    }

    // Recomputes the marks of every item that carries one and of every realized item on the selected path. The
    // marked set is needed because a removal can cut the ParentNode chain that led from the old selection to them.
    private void ApplySelectionMarks()
    {
        foreach (var item in _selectionMarkedItems.ToArray())
        {
            if (item.Node is { } node)
            {
                ApplySelectionMarks(item, node);
            }
        }

        for (var node = SelectedItem; node is not null; node = node.ParentNode as INavNode)
        {
            if (FindRealizedItem(node) is { } item)
            {
                ApplySelectionMarks(item, node);
            }
        }
    }

    /// <summary>
    /// Calls the base method, then takes the root of the template, which carries the width of the rail, and puts it
    /// in the state of <see cref="IsCollapsed" /> without motion. A derived override must call this method.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _collapseFrame = e.NameScope.Find<SideNavCollapseFrame>("PART_CollapseFrame");
        _collapseFrame?.SnapTo(IsCollapsed);
    }

    // Narrows or widens the template root with the motion of the change. A null motion, or a control outside a visual
    // tree, takes the end state at once; the motion system applies the end state at once as well while motion is off.
    private void PlayRailMotion(bool isCollapsed)
    {
        if (_collapseFrame is not { } frame)
        {
            return;
        }

        var motion = isCollapsed ? CollapseMotion : ExpandMotion;
        if (motion is null || !frame.IsAttachedToVisualTree())
        {
            frame.SnapTo(isCollapsed);
            return;
        }

        _ = PlayRailMotionAsync(motion, frame);
        if (!isCollapsed && motion is NavigationRailMotion { TitleMotion: { } titleMotion } && IsMotionEnabled)
        {
            // The titles of the rail items fade in, like the titles of an antd menu that leaves inlineCollapsed.
            foreach (var header in EnumerateRailHeaders())
            {
                header.PlayTitleMotion(titleMotion);
            }
        }
    }

    private async Task PlayRailMotionAsync(AbstractMotion motion, SideNavCollapseFrame frame)
    {
        try
        {
            await motion.PlayAsync(frame);
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?
                .Log(this, "SideNav rail motion failed: {Exception}", exception);
            frame.SnapTo(IsCollapsed);
        }
    }

    // The headers of the realized top-level items, also those inside top-level groups.
    private IEnumerable<SideNavItemHeader> EnumerateRailHeaders()
    {
        foreach (var item in EnumerateTopLevelItems(this))
        {
            if (item.HeaderPart is SideNavItemHeader header)
            {
                yield return header;
            }
        }

        static IEnumerable<SideNavItem> EnumerateTopLevelItems(ItemsControl owner)
        {
            foreach (var container in owner.GetRealizedContainers())
            {
                switch (container)
                {
                    case SideNavItem item:
                        yield return item;
                        break;
                    case SideNavGroupItem group:
                        foreach (var groupedItem in EnumerateTopLevelItems(group))
                        {
                            yield return groupedItem;
                        }
                        break;
                }
            }
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(SideNavPseudoClass.DarkStyle, IsDarkStyle);
        PseudoClasses.Set(SideNavPseudoClass.LightStyle, !IsDarkStyle);
        PseudoClasses.Set(SideNavPseudoClass.Collapsed, IsCollapsed);
    }

    private void CollapseTopLevelNodes(INavNode? except)
    {
        foreach (var node in NavEntryGraph.EnumerateNodes(Items))
        {
            if (!ReferenceEquals(node, except))
            {
                SetNodeExpanded(node, false);
            }
        }
    }

    private bool IsTopLevelNode(INavNode node)
    {
        return node.ParentNode is null && NavEntryGraph.ContainsDirectNode(Items, node);
    }

    #region 内部协作 API

    internal SideNavActivation Activation => _activation;

    internal SideNavKeyboardNavigator KeyboardNavigator => _keyboardNavigator;

    internal NavSelectionState SelectionState => _selectionState;

    bool INavActivationOwner.ContainsNode(INavNode node) => ContainsNode(node);
    bool INavActivationOwner.CommitSelection(INavNode node) => CommitSelection(node);
    void INavActivationOwner.RaiseItemClick(INavNode node) => RaiseItemClick(node);

    internal bool ContainsNode(INavNode node) => IsNodeInTree(node);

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
    /// Gives a prepared item the selection marks of <paramref name="node" /> from the selection state.
    /// </summary>
    internal void ApplySelectionMarks(SideNavItem item, INavNode node)
    {
        var isSelected       = _selectionState.IsSelected(node);
        var isInSelectedPath = _selectionState.IsInSelectedPath(node);
        if (isSelected || isInSelectedPath)
        {
            _selectionMarkedItems.Add(item);
        }
        else
        {
            _selectionMarkedItems.Remove(item);
        }

        item.ApplySelection(isSelected, isInSelectedPath);
    }

    /// <summary>
    /// Drops every reference to an item container that is about to be cleared for recycling.
    /// </summary>
    internal void ForgetItem(SideNavItem item)
    {
        _selectionMarkedItems.Remove(item);
        _activation.Forget(item);
        _keyboardNavigator.Forget(item);
    }

    #endregion

    private bool IsNodeInTree(INavNode node)
    {
        return NavEntryGraph.ContainsNode(Items, node);
    }

    /// <summary>
    /// Returns the realized item container of <paramref name="node" />, or <see langword="null" /> when the container
    /// of the node or of one of its ancestors does not exist. No container is created.
    /// </summary>
    internal SideNavItem? FindRealizedItem(INavNode node)
    {
        var path = new List<INavNode>();
        for (var current = node; current is not null; current = current.ParentNode as INavNode)
        {
            path.Insert(0, current);
        }

        ItemsControl owner = this;
        SideNavItem? item = null;
        foreach (var pathNode in path)
        {
            item = FindDirectItem(owner, pathNode);
            if (item is null)
            {
                return null;
            }

            owner = item;
        }

        return item;
    }

    private static SideNavItem? FindDirectItem(ItemsControl owner, INavNode node)
    {
        if (owner.ContainerFromItem(node) is SideNavItem directItem)
        {
            return directItem;
        }

        for (var i = 0; i < owner.ItemCount; i++)
        {
            if (owner.ContainerFromIndex(i) is SideNavGroupItem group && FindDirectItem(group, node) is { } groupedItem)
            {
                return groupedItem;
            }
        }

        return null;
    }
}
