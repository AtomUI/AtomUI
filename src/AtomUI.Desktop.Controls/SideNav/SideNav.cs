using System.Collections.Specialized;
using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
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
/// </remarks>
[PseudoClasses(SideNavPseudoClass.DarkStyle, SideNavPseudoClass.LightStyle)]
public class SideNav : ItemsControl, IMotionAwareControl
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

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() => new StackPanel());
    private static readonly object NodeRecycleKey = new();
    private static readonly object GroupRecycleKey = new();
    private static readonly object DividerRecycleKey = new();

    private readonly NavExpansionState _expansionState = new();
    private readonly NavEntryOwnershipCoordinator _entryOwnershipCoordinator;
    private bool _defaultExpandedPathsApplied;
    private bool _isApplyingDefaultExpandedPaths;

    static SideNav()
    {
        ItemsPanelProperty.OverrideDefaultValue<SideNav>(DefaultPanel);
    }

    /// <summary>
    /// Creates an empty side navigation. Entries added to <c>Items</c> are checked so that an entry belongs to at most
    /// one owner.
    /// </summary>
    public SideNav()
    {
        _entryOwnershipCoordinator = new NavEntryOwnershipCoordinator(this, () => Items);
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
    }

    /// <summary>
    /// Calls the base method, then refreshes the <c>:dark</c> and <c>:light</c> pseudo-classes after
    /// <see cref="IsDarkStyle" /> changes and collapses every top-level node when <see cref="IsAccordion" /> turns
    /// on. A derived override must call this method.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsDarkStyleProperty)
        {
            UpdatePseudoClasses();
        }
        else if (change.Property == IsAccordionProperty && change.GetNewValue<bool>())
        {
            CollapseTopLevelNodes(null);
        }
    }

    /// <summary>
    /// Calls the base method, then applies <see cref="DefaultExpandedPaths" /> the first time the control loads. A
    /// derived override must call this method.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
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
                foreach (var node in ResolvePathNodes(path))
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
        return NeedsEntryContainer(this, item, index, out recycleKey);
    }

    /// <summary>
    /// Creates the container for an entry from its recycle key: an item for a node, a group container for a group and
    /// a divider container for a divider.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return CreateEntryContainer(item, index, recycleKey);
    }

    /// <summary>
    /// Calls the base method, then binds a generated container to its entry and gives an item the expansion state of
    /// its node.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        PrepareEntryContainer(this, container, item, index);
    }

    /// <summary>
    /// Releases what a generated container borrowed from its entry before the base method recycles it.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control container)
    {
        ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    private void HandleItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _entryOwnershipCoordinator.Synchronize(e);
        if (e.Action is NotifyCollectionChangedAction.Remove or
            NotifyCollectionChangedAction.Replace or
            NotifyCollectionChangedAction.Reset)
        {
            _expansionState.Prune(IsNodeInTree);
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(SideNavPseudoClass.DarkStyle, IsDarkStyle);
        PseudoClasses.Set(SideNavPseudoClass.LightStyle, !IsDarkStyle);
    }

    private void CollapseTopLevelNodes(INavNode? except)
    {
        foreach (var node in EnumerateTopLevelNodes(Items))
        {
            if (!ReferenceEquals(node, except))
            {
                SetNodeExpanded(node, false);
            }
        }
    }

    private static IEnumerable<INavNode> EnumerateTopLevelNodes(IEnumerable<object?> entries)
    {
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case INavNode node:
                    yield return node;
                    break;
                case NavGroup group:
                    foreach (var groupedNode in EnumerateTopLevelNodes(group.Entries))
                    {
                        yield return groupedNode;
                    }
                    break;
            }
        }
    }

    private bool IsTopLevelNode(INavNode node)
    {
        return node.ParentNode is null && NavEntryGraph.ContainsDirectNode(Items, node);
    }

    private bool IsNodeInTree(INavNode node)
    {
        var root = node;
        while (root.ParentNode is INavNode parent)
        {
            root = parent;
        }

        return NavEntryGraph.ContainsDirectNode(Items, root);
    }

    private List<INavNode> ResolvePathNodes(TreeNodePath path)
    {
        var nodes = new List<INavNode>(path.Length);
        IEnumerable<object?> entries = Items;
        foreach (var segment in path.Segments)
        {
            var match = EnumerateTopLevelNodes(entries)
                .FirstOrDefault(node => node.ItemKey is { } key && key.Value == segment);
            if (match is null)
            {
                break;
            }

            nodes.Add(match);
            entries = match.Entries;
        }

        return nodes;
    }

    private SideNavItem? FindRealizedItem(INavNode node)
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

    #region 内部协作 API

    // Container creation and binding shared by SideNav, SideNavItem and SideNavGroupItem, the three owners of entries.

    internal static bool NeedsEntryContainer(ItemsControl owner, object? item, int index, out object? recycleKey)
    {
        var entry = NavEntryValidation.Validate(item, owner, index);
        recycleKey = entry switch
        {
            INavNode => NodeRecycleKey,
            NavGroup => GroupRecycleKey,
            NavDivider => DividerRecycleKey,
            _ => throw new InvalidOperationException($"Unsupported SideNav entry type {entry.GetType().Name}.")
        };
        return true;
    }

    internal static Control CreateEntryContainer(object? item, int index, object? recycleKey)
    {
        return item switch
        {
            INavNode when ReferenceEquals(recycleKey, NodeRecycleKey) => new SideNavItem(),
            NavGroup when ReferenceEquals(recycleKey, GroupRecycleKey) => new SideNavGroupItem(),
            NavDivider when ReferenceEquals(recycleKey, DividerRecycleKey) => new SideNavDividerItem(),
            _ => throw new InvalidOperationException(
                $"Cannot create a SideNav container for index {index} and type {item?.GetType().Name ?? "<null>"}.")
        };
    }

    internal static void PrepareEntryContainer(ItemsControl owner, Control container, object? item, int index)
    {
        (SideNav? OwnerNav, SideNavItem? ParentItem, int Level, bool IsTopLevel) context = owner switch
        {
            SideNav nav => (nav, null, 0, true),
            SideNavItem parent => (parent.OwnerNav, parent, parent.Level + 1, false),
            SideNavGroupItem group => (group.OwnerNav, group.ParentItem, group.Level, group.IsTopLevel),
            _ => throw new InvalidOperationException($"Unsupported SideNav entry owner {owner.GetType().Name}.")
        };

        switch (container, item)
        {
            case (SideNavItem navItem, INavNode node):
                navItem.UpdateEntryContext(context.OwnerNav, context.ParentItem, context.Level, context.IsTopLevel);
                PrepareNodeContainer(owner, context.OwnerNav, navItem, node);
                break;

            case (SideNavGroupItem groupItem, NavGroup group):
                groupItem.UpdateEntryContext(context.OwnerNav, context.ParentItem, context.Level, context.IsTopLevel);
                PrepareGroupContainer(owner, context.OwnerNav, groupItem, group);
                break;

            case (SideNavDividerItem, NavDivider):
                break;

            default:
                throw new InvalidOperationException(
                    $"SideNav container {container.GetType().Name} is incompatible with entry {item?.GetType().Name ?? "<null>"} at index {index}.");
        }
    }

    internal static void ClearEntryContainer(Control container)
    {
        switch (container)
        {
            case SideNavItem navItem:
                navItem.ClearEntryContext();
                break;

            case SideNavGroupItem groupItem:
                groupItem.ClearEntryContext();
                break;
        }
    }

    private static void PrepareNodeContainer(ItemsControl owner, SideNav? ownerNav, SideNavItem navItem, INavNode node)
    {
        var bindings = navItem.ResetEntryBindings();
        Control resourceHost = ownerNav is not null ? ownerNav : owner;
        navItem.SetCurrentValue(HeaderedItemsControl.HeaderProperty, node);
        BindEntryLifetime(resourceHost, scope =>
        {
            if (node is NavNode navNode)
            {
                scope.Add(navNode.AttachResourceHost(resourceHost));
            }

            BindValue(scope, nameof(INavNode.Icon), n => n.Icon, SideNavItem.IconProperty);
            BindValue(scope, nameof(INavNode.IsEnabled), n => n.IsEnabled, IsEnabledProperty);
            BindValue(scope, nameof(INavNode.IsDanger), n => n.IsDanger, SideNavItem.IsDangerProperty);
        }, bindings);
        if (bindings.IsDisposed)
        {
            return;
        }

        bindings.Add(navItem.Bind(HeaderedItemsControl.HeaderTemplateProperty,
            ObserveHeaderTemplate(node).CombineLatest(owner.GetObservable(ItemTemplateProperty),
                (template, fallback) => template ?? fallback)));

        if (ownerNav is not null)
        {
            bindings.Add(BindUtils.RelayBind(ownerNav, IsDarkStyleProperty, navItem, SideNavItem.IsDarkStyleProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, IsItemBackgroundEnabledProperty, navItem,
                SideNavItem.IsItemBackgroundEnabledProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, IsMotionEnabledProperty, navItem, SideNavItem.IsMotionEnabledProperty));
            navItem.ApplyExpanded(ownerNav.IsNodeExpanded(node), false);
        }

        void BindValue<T>(CompositeDisposable scope, string propertyName, Func<INavNode, T> getter,
                          AvaloniaProperty<T> targetProperty)
        {
            if (!scope.IsDisposed)
            {
                scope.Add(BindUtils.RelayBind(node, propertyName, getter, navItem, targetProperty));
            }
        }
    }

    private static void PrepareGroupContainer(ItemsControl owner, SideNav? ownerNav, SideNavGroupItem groupItem,
                                              NavGroup group)
    {
        var bindings = groupItem.ResetEntryBindings();
        Control resourceHost = ownerNav is not null ? ownerNav : owner;
        BindEntryLifetime(resourceHost, scope =>
        {
            scope.Add(group.AttachResourceHost(resourceHost));
            if (!scope.IsDisposed)
            {
                scope.Add(BindUtils.RelayBind(group, NavGroup.HeaderProperty, groupItem, SideNavGroupItem.HeaderProperty));
            }

            if (!scope.IsDisposed)
            {
                scope.Add(BindUtils.RelayBind(group, NavGroup.HeaderTemplateProperty, groupItem,
                    SideNavGroupItem.HeaderTemplateProperty));
            }
        }, bindings);
        if (bindings.IsDisposed)
        {
            return;
        }

        groupItem.SetCurrentValue(ItemsSourceProperty, group.Entries);
        bindings.Add(BindUtils.RelayBind(owner, ItemTemplateProperty, groupItem, ItemTemplateProperty));
        if (ownerNav is not null)
        {
            bindings.Add(BindUtils.RelayBind(ownerNav, IsDarkStyleProperty, groupItem, SideNavGroupItem.IsDarkStyleProperty));
        }
    }

    private static IObservable<IDataTemplate?> ObserveHeaderTemplate(INavNode node)
    {
        return node switch
        {
            NavNode navNode => navNode.GetObservable(NavNode.HeaderTemplateProperty),
            INotifyPropertyChanged observableNode => Observable
                .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                    handler => observableNode.PropertyChanged += handler,
                    handler => observableNode.PropertyChanged -= handler)
                .Where(change => string.IsNullOrEmpty(change.EventArgs.PropertyName) ||
                                 change.EventArgs.PropertyName == nameof(INavNode.HeaderTemplate))
                .Select(_ => node.HeaderTemplate)
                .StartWith(node.HeaderTemplate),
            _ => Observable.Return(node.HeaderTemplate)
        };
    }

    // Binds the entry while the resource host is attached to a visual tree, so that the resources of a node resolve
    // against the mounted navigation and the subscriptions do not outlive it.
    private static void BindEntryLifetime(Control host, Action<CompositeDisposable> bindEntry,
                                          CompositeDisposable disposables)
    {
        var attachment = new SerialDisposable();

        void BindCurrentEntry()
        {
            var scope = new CompositeDisposable();
            // Own the scope before publishing values: a callback can recycle the container.
            attachment.Disposable = scope;
            if (!scope.IsDisposed)
            {
                bindEntry(scope);
            }

            if (!host.IsAttachedToVisualTree())
            {
                scope.Dispose();
            }
        }

        void Attach(object? sender, VisualTreeAttachmentEventArgs e) => BindCurrentEntry();
        void Detach(object? sender, VisualTreeAttachmentEventArgs e) => attachment.Disposable = null;

        host.AttachedToVisualTree   += Attach;
        host.DetachedFromVisualTree += Detach;
        disposables.Add(Disposable.Create(() =>
        {
            host.AttachedToVisualTree   -= Attach;
            host.DetachedFromVisualTree -= Detach;
            attachment.Dispose();
        }));
        if (host.IsAttachedToVisualTree())
        {
            BindCurrentEntry();
        }
    }

    #endregion
}
