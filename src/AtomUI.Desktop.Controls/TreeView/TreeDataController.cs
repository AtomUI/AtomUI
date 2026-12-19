using System.Collections;
using System.Collections.Specialized;
using AtomUI.Controls.AsyncLoad;
using Avalonia;

namespace AtomUI.Desktop.Controls;

internal readonly record struct TreeDropOperationResult(
    TreeViewItem DraggedViewItem,
    TreeViewItem? DroppedItem,
    int DropIndex);

internal sealed class TreeDataController
{
    private readonly TreeView _owner;
    private readonly TreeNodeIndex _nodeIndex = new();
    private readonly HashSet<ITreeItemNode> _movingNodes = new(ReferenceEqualityComparer<ITreeItemNode>.Instance);

    public TreeDataController(TreeView owner)
    {
        _owner = owner;
        _nodeIndex.NodesRemoved += owner.HandleIndexedNodesRemoved;
    }

    public void SetRootSource(IEnumerable? rootSource)
    {
        _nodeIndex.SetRootSource(rootSource);
    }

    public void ClearRootSource()
    {
        _nodeIndex.Clear();
    }

    public bool IsMovingNode(ITreeItemNode node)
    {
        if (_movingNodes.Count == 0)
        {
            return false;
        }
        for (var current = node; current is not null; current = current.ParentNode as ITreeItemNode)
        {
            if (_movingNodes.Contains(current))
            {
                return true;
            }
        }
        return false;
    }

    public bool HasCurrentRoot => ReferenceEquals(_nodeIndex.RootSource, _owner.ItemsSource ?? _owner.Items);

    public bool Contains(ITreeItemNode node)
    {
        if (!HasCurrentRoot)
        {
            return false;
        }
        for (var current = node; current is not null; current = current.ParentNode as ITreeItemNode)
        {
            if (!_nodeIndex.TryGetCollection(current, out var siblings))
            {
                return false;
            }
            // A plain list can change without telling the index. Validate its membership before accepting a load.
            var source = siblings is AtomUI.Collections.ItemCollection view ? view.Source : siblings;
            if (source is not INotifyCollectionChanged && source is IEnumerable items &&
                !items.Cast<object?>().Any(item => ReferenceEquals(item, current)))
            {
                _nodeIndex.RefreshMembership();
                return _nodeIndex.TryGetCollection(node, out _);
            }
            if (ReferenceEquals(siblings, _nodeIndex.RootSource))
            {
                return true;
            }
        }
        return false;
    }

    public bool Observes(object? collection) => _nodeIndex.Observes(collection);

    public bool TryMove(TreeViewItem sourceContainer, DropTargetInfo targetInfo, out TreeDropOperationResult result)
    {
        result = default;

        var sourceNode = _owner.ResolveTreeItemNode(sourceContainer);
        if (sourceNode is null ||
            !_nodeIndex.TryGetCollection(sourceNode, out var siblings) ||
            !MutableTreeNodeCollection.TryCreate(siblings, out var sourceCollection) ||
            !sourceCollection.CanWrite)
        {
            return false;
        }

        if (!TryResolveTargetCollection(targetInfo, out var targetCollection, out var targetParentNode, out var droppedContainer))
        {
            return false;
        }

        if (!targetCollection.CanWrite ||
            targetParentNode is not null && TreeNodeIndex.IsSelfOrDescendantOf(targetParentNode, sourceNode))
        {
            return false;
        }

        var sourceIndex = sourceCollection.IndexOf(sourceNode);
        if (sourceIndex < 0)
        {
            return false;
        }

        var targetIndex = Math.Clamp(targetInfo.Index, 0, targetCollection.Count);
        var isSameCollection = ReferenceEquals(sourceCollection.Identity, targetCollection.Identity);
        if (isSameCollection && sourceIndex < targetIndex)
        {
            targetIndex--;
        }

        if (isSameCollection && sourceIndex == targetIndex)
        {
            return false;
        }

        var moveState = CaptureMovedNodeState(sourceNode);
        using (BeginMove(sourceNode))
        {
            sourceCollection.RemoveAt(sourceIndex);
            if (sourceCollection.Identity is not INotifyCollectionChanged)
            {
                _nodeIndex.DetachNode(sourceNode);
            }
            targetCollection.Insert(targetIndex, sourceNode);
            if (!ReferenceEquals(sourceNode.ParentNode, targetParentNode))
            {
                sourceNode.SetParentNode(targetParentNode);
            }
            if (targetCollection.Identity is not INotifyCollectionChanged)
            {
                _nodeIndex.AttachNode(sourceNode, targetCollection.Identity);
            }
            RestoreMovedNodeState(sourceNode, moveState);
        }

        result = new TreeDropOperationResult(sourceContainer, droppedContainer, targetInfo.Index);
        return true;
    }

    public bool TryAppendChildren(ITreeItemNode parentNode, IReadOnlyList<ITreeItemNode> children, Func<bool> isCurrent)
    {
        if (children.Count == 0 ||
            !MutableTreeNodeCollection.TryCreate(parentNode.Children, out var collection) ||
            !collection.CanWrite)
        {
            return false;
        }

        for (var i = 0; i < children.Count; i++)
        {
            collection.Insert(collection.Count, children[i]);
            // Insert can synchronously replace the source, remove the parent or swap its children collection.
            if (!isCurrent() || !ReferenceEquals(collection.Identity, parentNode.Children))
            {
                return false;
            }
            if (!ReferenceEquals(children[i].ParentNode, parentNode))
            {
                children[i].SetParentNode(parentNode);
                if (!isCurrent() || !ReferenceEquals(collection.Identity, parentNode.Children))
                {
                    return false;
                }
            }
            if (collection.Identity is not INotifyCollectionChanged)
            {
                _nodeIndex.AttachNode(children[i], collection.Identity);
            }
        }

        return true;
    }

    private bool TryResolveTargetCollection(
        DropTargetInfo targetInfo,
        out MutableTreeNodeCollection targetCollection,
        out ITreeItemNode? targetParentNode,
        out TreeViewItem? droppedContainer)
    {
        targetCollection = default;
        targetParentNode = null;
        droppedContainer = null;

        if (targetInfo.IsRoot)
        {
            return MutableTreeNodeCollection.TryCreate(_nodeIndex.RootSource, out targetCollection);
        }

        if (targetInfo.TargetTreeItem is null)
        {
            return false;
        }

        targetParentNode = _owner.ResolveTreeItemNode(targetInfo.TargetTreeItem);
        if (targetParentNode is null)
        {
            return false;
        }

        droppedContainer = targetInfo.TargetTreeItem;
        return MutableTreeNodeCollection.TryCreate(targetParentNode.Children, out targetCollection);
    }

    private IDisposable BeginMove(ITreeItemNode node)
    {
        _movingNodes.Add(node);
        return new MoveScope(this, node);
    }

    private MoveNodeState CaptureMovedNodeState(ITreeItemNode node)
    {
        return new MoveNodeState(
            ReferenceEquals(_owner.SelectedItem, node),
            _owner.SelectedItems.Contains(node),
            _owner.CheckedItems.Contains(node));
    }

    private void RestoreMovedNodeState(ITreeItemNode node, MoveNodeState moveState)
    {
        if ((moveState.IsSelectedItem || node.IsSelected) &&
            !ReferenceEquals(_owner.SelectedItem, node))
        {
            _owner.SetCurrentValue(TreeView.SelectedItemProperty, node);
        }

        if ((moveState.IsInSelectedItems || node.IsSelected) &&
            !_owner.SelectedItems.Contains(node))
        {
            _owner.SelectedItems.Add(node);
        }

        if ((moveState.IsInCheckedItems || node.IsChecked == true) &&
            !_owner.CheckedItems.Contains(node))
        {
            _owner.CheckedItems.Add(node);
        }
    }

    private readonly record struct MoveNodeState(
        bool IsSelectedItem,
        bool IsInSelectedItems,
        bool IsInCheckedItems);

    private sealed class MoveScope : IDisposable
    {
        private readonly TreeDataController _owner;
        private readonly ITreeItemNode _node;

        public MoveScope(TreeDataController owner, ITreeItemNode node)
        {
            _owner = owner;
            _node  = node;
        }

        public void Dispose()
        {
            _owner._movingNodes.Remove(_node);
        }
    }
}

internal readonly struct MutableTreeNodeCollection
{
    private readonly IList? _list;
    private readonly IList<ITreeItemNode>? _genericList;

    public object Identity { get; }

    public int Count => _genericList?.Count ?? _list?.Count ?? 0;

    public bool CanWrite { get; }

    private MutableTreeNodeCollection(object identity, IList list)
    {
        Identity     = identity;
        _list        = list;
        _genericList = null;
        CanWrite     = !list.IsReadOnly && !list.IsFixedSize;
    }

    private MutableTreeNodeCollection(object identity, IList<ITreeItemNode> list)
    {
        Identity     = identity;
        _list        = null;
        _genericList = list;
        CanWrite     = !list.IsReadOnly;
    }

    public static bool TryCreate(object? source, out MutableTreeNodeCollection collection)
    {
        switch (source)
        {
            case IList list:
                collection = new MutableTreeNodeCollection(source, list);
                return true;
            case IList<ITreeItemNode> genericList:
                collection = new MutableTreeNodeCollection(source, genericList);
                return true;
            default:
                collection = default;
                return false;
        }
    }

    public int IndexOf(ITreeItemNode node)
    {
        for (var i = 0; i < Count; i++)
        {
            var item = _genericList is null ? _list![i] : _genericList[i];
            if (ReferenceEquals(item, node))
            {
                return i;
            }
        }
        return -1;
    }

    public void RemoveAt(int index)
    {
        if (_genericList is not null)
        {
            _genericList.RemoveAt(index);
            return;
        }

        _list!.RemoveAt(index);
    }

    public void Insert(int index, ITreeItemNode node)
    {
        if (_genericList is not null)
        {
            _genericList.Insert(index, node);
            return;
        }

        _list!.Insert(index, node);
    }
}

internal sealed class TreeNodeIndex
{
    private readonly Dictionary<ITreeItemNode, object> _collections = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<INotifyCollectionChanged> _subscriptions = new(ReferenceEqualityComparer.Instance);

    public IEnumerable? RootSource { get; private set; }
    public event Action<IEnumerable<ITreeItemNode>>? NodesRemoved;

    public void SetRootSource(IEnumerable? source)
    {
        Clear();
        RootSource = source;
        if (source is not null)
        {
            AttachCollection(source);
        }
    }

    public bool Observes(object? collection) =>
        collection is INotifyCollectionChanged source && _subscriptions.Contains(source);

    public bool TryGetCollection(ITreeItemNode node, out object? siblings) =>
        _collections.TryGetValue(node, out siblings);

    public static bool IsSelfOrDescendantOf(ITreeItemNode candidate, ITreeItemNode ancestor)
    {
        for (var current = candidate; current is not null; current = current.ParentNode as ITreeItemNode)
        {
            if (ReferenceEquals(current, ancestor))
            {
                return true;
            }
        }
        return false;
    }

    public void Clear()
    {
        foreach (var source in _subscriptions)
        {
            source.CollectionChanged -= HandleCollectionChanged;
        }
        foreach (var node in _collections.Keys.OfType<BindableTreeItemNode>())
        {
            node.PropertyChanged -= HandleBindableNodePropertyChanged;
        }
        _subscriptions.Clear();
        _collections.Clear();
        RootSource = null;
    }

    private void AttachCollection(IEnumerable items)
    {
        if (items is INotifyCollectionChanged observable && _subscriptions.Add(observable))
        {
            observable.CollectionChanged += HandleCollectionChanged;
        }
        foreach (var item in items)
        {
            if (item is ITreeItemNode node)
            {
                AttachNode(node, items);
            }
        }
    }

    public void AttachNode(ITreeItemNode node, object collection)
    {
        if (!_collections.TryAdd(node, collection))
        {
            _collections[node] = collection;
            return;
        }
        if (node is BindableTreeItemNode bindable)
        {
            bindable.PropertyChanged += HandleBindableNodePropertyChanged;
        }
        AttachCollection(node.Children);
    }

    private void DetachCollection(IEnumerable items, List<ITreeItemNode>? removed)
    {
        if (items is INotifyCollectionChanged observable && _subscriptions.Remove(observable))
        {
            observable.CollectionChanged -= HandleCollectionChanged;
        }
        foreach (var item in items)
        {
            if (item is ITreeItemNode node)
            {
                DetachNode(node, removed);
            }
        }
    }

    public void DetachNode(ITreeItemNode node, List<ITreeItemNode>? removed = null)
    {
        if (!_collections.Remove(node))
        {
            return;
        }
        if (node is BindableTreeItemNode bindable)
        {
            bindable.PropertyChanged -= HandleBindableNodePropertyChanged;
        }
        removed?.Add(node);
        DetachCollection(node.Children, removed);
    }

    private void HandleBindableNodePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is BindableTreeItemNode node && e.Property == BindableTreeItemNode.ChildrenProperty &&
            _collections.ContainsKey(node) && ReferenceEquals(node.Children, e.NewValue))
        {
            var removed = new List<ITreeItemNode>();
            if (e.GetOldValue<IList<ITreeItemNode>>() is { } oldChildren)
            {
                DetachCollection(oldChildren, removed);
            }
            AttachCollection(node.Children);
            NotifyRemoved(removed);
        }
    }

    private void HandleCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // An earlier subscriber can detach the tree or replace its source during this same dispatch.
        // Unsubscribing cannot retract a callback already in the publisher's invocation list.
        if (sender is null || !Observes(sender) || e.Action == NotifyCollectionChangedAction.Move)
        {
            return;
        }
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            RefreshMembership();
            return;
        }

        List<ITreeItemNode>? removed = null;
        if (e.OldItems is { } oldItems)
        {
            removed = new List<ITreeItemNode>(oldItems.Count);
            foreach (var item in oldItems)
            {
                if (item is ITreeItemNode node && _collections.TryGetValue(node, out var siblings) &&
                    ReferenceEquals(siblings, sender))
                {
                    DetachNode(node, removed);
                }
            }
        }
        if (e.NewItems is { } newItems)
        {
            foreach (var item in newItems)
            {
                if (item is ITreeItemNode node)
                {
                    AttachNode(node, sender);
                }
            }
        }
        if (removed is not null)
        {
            NotifyRemoved(removed);
        }
    }

    public void RefreshMembership()
    {
        var previous = _collections.Keys.ToArray();
        SetRootSource(RootSource);
        NotifyRemoved(previous);
    }

    private void NotifyRemoved(IEnumerable<ITreeItemNode> candidates)
    {
        NodesRemoved?.Invoke(candidates.Where(node => !_collections.ContainsKey(node)));
    }
}
