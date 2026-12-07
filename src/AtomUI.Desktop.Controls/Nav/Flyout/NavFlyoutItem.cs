using System.Reactive.Disposables;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The menu item that a <see cref="NavFlyout" /> shows for an <see cref="INavNode" />. Its <c>DataContext</c> is the
/// node; header, header template, icon, enabled state and danger flag are read from the node while the item is in
/// a visual tree, and the child entries of the node become its submenu. <c>:selected</c> marks the selected node and
/// <c>:selected-path</c> its ancestors, both read from the selection state of the owning navigation control.
/// Avalonia also writes <c>:selected</c> for its menu highlight (<c>IsSelected</c>); the item restores the navigation
/// value after it.
/// </summary>
[PseudoClasses(SelectedPseudoClass, SelectedPathPseudoClass)]
internal sealed class NavFlyoutItem : MenuItem
{
    internal const string SelectedPseudoClass = ":selected";
    internal const string SelectedPathPseudoClass = ":selected-path";

    internal static readonly StyledProperty<bool> IsDarkStyleProperty =
        NavFlyoutPresenter.IsDarkStyleProperty.AddOwner<NavFlyoutItem>();

    private static readonly object NodeRecycleKey = new();
    private static readonly object GroupRecycleKey = new();
    private static readonly object DividerRecycleKey = new();

    private CompositeDisposable? _nodeBindings;

    static NavFlyoutItem()
    {
        // Avalonia's SelectableMixin writes ":selected" from IsSelected (the menu highlight) and then raises
        // IsSelectedChanged; the item takes the class back for the navigation selection right after.
        SelectingItemsControl.IsSelectedChangedEvent.AddClassHandler<NavFlyoutItem>(
            (item, e) => item.HandleIsSelectedChanged(e));
    }

    internal bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    /// <summary>
    /// The node that the item shows, or <see langword="null" /> while the item is not prepared for a node.
    /// </summary>
    internal INavNode? Node { get; private set; }

    internal NavSelectionState? NavSelection { get; private set; }

    internal bool IsLeaf => ItemCount == 0;

    internal void PrepareNode(INavNode node, NavSelectionState? selection)
    {
        Node         = node;
        NavSelection = selection;
        SetCurrentValue(ItemsSourceProperty, node.Entries);
        ApplySelectionMarks();
        if (this.IsAttachedToVisualTree())
        {
            BindNodeValues();
        }
    }

    internal void ClearNode()
    {
        ReleaseNodeBindings();
        Node         = null;
        NavSelection = null;
        ClearValue(ItemsSourceProperty);
        ApplySelectionMarks();
    }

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
        // The flyout keeps its containers between openings, and the owner commits the selection while the popup is
        // closed, so the marks are read again on every opening.
        ApplySelectionMarks();
        BindNodeValues();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        // A closed popup releases the node: no subscription keeps the item alive, and the node icon gets no parent.
        ReleaseNodeBindings();
    }

    private void BindNodeValues()
    {
        ReleaseNodeBindings();
        if (Node is not { } node)
        {
            return;
        }

        _nodeBindings = new CompositeDisposable(5)
        {
            BindUtils.RelayBind(node, nameof(INavNode.Header), n => n.Header, this, HeaderProperty),
            BindUtils.RelayBind(node, nameof(INavNode.HeaderTemplate), n => n.HeaderTemplate, this,
                HeaderTemplateProperty),
            BindUtils.RelayBind(node, nameof(INavNode.Icon), n => n.Icon, this, IconProperty),
            BindUtils.RelayBind(node, nameof(INavNode.IsEnabled), n => n.IsEnabled, this, IsEnabledProperty),
            BindUtils.RelayBind(node, nameof(INavNode.IsDanger), n => n.IsDanger, this, IsDangerProperty)
        };
    }

    private void ReleaseNodeBindings()
    {
        _nodeBindings?.Dispose();
        _nodeBindings = null;
    }

    private void ApplySelectionMarks()
    {
        var node = Node;
        PseudoClasses.Set(SelectedPseudoClass, node is not null && NavSelection?.IsSelected(node) == true);
        PseudoClasses.Set(SelectedPathPseudoClass, node is not null && NavSelection?.IsInSelectedPath(node) == true);
    }

    private void HandleIsSelectedChanged(RoutedEventArgs e)
    {
        if (ReferenceEquals(e.Source, this))
        {
            ApplySelectionMarks();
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
            NavDivider => new MenuSeparator(),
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
}
