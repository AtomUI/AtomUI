using System.Reactive.Disposables;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The menu item that a <see cref="NavFlyout" /> shows for an <see cref="INavNode" />. The header template receives
/// the node, while the menu keeps the node's caption in <c>Header</c>. The child entries become its submenu.
/// <c>:nav-selected</c> marks the selected node and <c>:selected-path</c> its ancestors, both read from the
/// selection state of the owning navigation control.
/// <c>:selected</c> keeps the meaning Avalonia gives it: the item highlighted by the pointer or the keyboard.
/// </summary>
[PseudoClasses(NavSelectedPseudoClass, SelectedPathPseudoClass)]
internal sealed class NavFlyoutItem : MenuItem
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsDarkStyleProperty =
        NavFlyoutPresenter.IsDarkStyleProperty.AddOwner<NavFlyoutItem>();

    internal static readonly DirectProperty<NavFlyoutItem, INavNode?> NodeProperty =
        AvaloniaProperty.RegisterDirect<NavFlyoutItem, INavNode?>(nameof(Node), item => item.Node);

    internal bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    private INavNode? _node;

    /// <summary>
    /// The entry supplied to the header template. A control implementing <see cref="INavNode" /> can leave
    /// the container's <c>DataContext</c> inherited from its parent.
    /// </summary>
    internal INavNode? Node
    {
        get => _node;
        private set => SetAndRaise(NodeProperty, ref _node, value);
    }

    #endregion

    #region 内部协作 API

    internal const string NavSelectedPseudoClass = ":nav-selected";

    internal const string SelectedPathPseudoClass = ":selected-path";

    internal NavSelectionState? NavSelection { get; private set; }

    internal bool IsLeaf => ItemCount == 0;

    internal void PrepareNode(INavNode node, NavSelectionState? selection)
    {
        Node         = node;
        NavSelection = selection;
        SetCurrentValue(ItemsSourceProperty, node.Entries);
        ApplySelectionMarks();
        if (_isAttachedToVisualTree)
        {
            BindNodeValues();
        }

        UpdateCommandSubscription();
    }

    internal void ClearNode()
    {
        ReleaseNodeBindings();
        Node         = null;
        NavSelection = null;
        ClearValue(ItemsSourceProperty);
        ApplySelectionMarks();
        UpdateCommandSubscription();
    }

    /// <summary>
    /// Reads the selection marks again for every realized item under <paramref name="owner" />, at any depth, also
    /// while the items are not in a visual tree.
    /// </summary>
    internal static void RefreshSelectionMarks(ItemsControl owner)
    {
        foreach (var container in owner.GetRealizedContainers())
        {
            if (container is NavFlyoutItem item)
            {
                item.ApplySelectionMarks();
            }

            if (container is ItemsControl children)
            {
                RefreshSelectionMarks(children);
            }
        }
    }

    internal static bool NeedsEntryContainer(object? item, out object? recycleKey)
    {
        recycleKey = item switch
        {
            INavNode => NodeRecycleKey,
            NavGroup => GroupRecycleKey,
            NavDivider => DividerRecycleKey,
            _ => throw new InvalidOperationException(
                $"Unsupported navigation flyout entry type {item?.GetType().Name ?? "<null>"}.")
        };
        return true;
    }

    internal static Control CreateEntryContainer(object? item)
    {
        return item switch
        {
            INavNode => new NavFlyoutItem(),
            NavGroup => new NavFlyoutItemGroup(),
            NavDivider => new NavFlyoutSeparator(),
            _ => throw new InvalidOperationException(
                $"Unsupported navigation flyout entry type {item?.GetType().Name ?? "<null>"}.")
        };
    }

    internal static void PrepareEntryContainer(Control container, object? item, NavSelectionState? selection)
    {
        switch (container, item)
        {
            case (NavFlyoutItem navItem, INavNode node):
                navItem.PrepareNode(node, selection);
                break;

            case (NavFlyoutItemGroup groupItem, NavGroup group):
                groupItem.PrepareGroup(group, selection);
                break;

            case (MenuSeparator separator, NavDivider):
                separator.Orientation = Orientation.Horizontal;
                break;

            default:
                throw new InvalidOperationException(
                    $"Navigation flyout container {container.GetType().Name} is incompatible with entry " +
                    $"{item?.GetType().Name ?? "<null>"}.");
        }
    }

    internal static void ClearEntryContainer(Control container)
    {
        switch (container)
        {
            case NavFlyoutItem navItem:
                navItem.ClearNode();
                break;

            case NavFlyoutItemGroup groupItem:
                groupItem.ClearGroup();
                break;
        }
    }

    #endregion

    private static readonly object NodeRecycleKey = new();

    private static readonly object GroupRecycleKey = new();

    private static readonly object DividerRecycleKey = new();

    private CompositeDisposable? _nodeBindings;

    private readonly NavCommandState _commandState;

    // IsAttachedToVisualTree() still reports true inside OnDetachedFromVisualTree, so attachment is tracked here.
    private bool _isAttachedToVisualTree;

    public NavFlyoutItem()
    {
        _commandState = new NavCommandState(UpdateIsEffectivelyEnabled);
    }

    // The item reads the command state of the node so that it looks and behaves as the expanded navigation item; it
    // never executes the command.
    protected override bool IsEnabledCore => base.IsEnabledCore && _commandState.CanExecute;

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsEntryContainer(item, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return CreateEntryContainer(item);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        PrepareEntryContainer(container, item, NavSelection);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttachedToVisualTree = true;
        // The flyout refreshes the marks of its realized items on every change of the selection, so this finds them
        // current and starts no transition; it only covers a container prepared outside the flyout.
        ApplySelectionMarks();
        BindNodeValues();
        UpdateCommandSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _isAttachedToVisualTree = false;
        // A closed popup releases the node: no subscription keeps the item alive, and the node icon gets no parent.
        ReleaseNodeBindings();
        UpdateCommandSubscription();
    }

    // The command holds the item through CanExecuteChanged only while the item is attached and bound to a node, so a
    // closed popup or a recycled container is never kept alive by the command.
    private void UpdateCommandSubscription()
    {
        _commandState.Observe(_isAttachedToVisualTree ? Node : null);
    }

    private void BindNodeValues()
    {
        ReleaseNodeBindings();
        if (Node is not { } node)
        {
            return;
        }

        // The menu owns the runtime item only during this opening. The node can outlive the popup.
        var scope = _nodeBindings = new CompositeDisposable(7)
        {
            BindUtils.RelayBind(node, nameof(INavNode.Header), n => n.Header, this, HeaderProperty),
            BindUtils.RelayBind(node, nameof(INavNode.Icon), n => n.Icon, this, IconProperty),
            BindUtils.RelayBind(node, nameof(INavNode.IsEnabled), n => n.IsEnabled, this, IsEnabledProperty),
            BindUtils.RelayBind(node, nameof(INavNode.IsDanger), n => n.IsDanger, this, IsDangerProperty)
        };
        if (NavSelection is { } selection)
        {
            if (node is NavNode navNode)
            {
                scope.Add(navNode.AttachResourceHost(selection.Owner));
            }

            NavEntryBinding.BindHeaderTemplate(scope, selection.Owner, node, this, HeaderTemplateProperty);
        }
    }

    private void ReleaseNodeBindings()
    {
        _nodeBindings?.Dispose();
        _nodeBindings = null;
    }

    private void ApplySelectionMarks()
    {
        var node = Node;
        PseudoClasses.Set(NavSelectedPseudoClass, node is not null && NavSelection?.IsSelected(node) == true);
        PseudoClasses.Set(SelectedPathPseudoClass, node is not null && NavSelection?.IsInSelectedPath(node) == true);
    }
}
