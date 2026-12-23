using AtomUI.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

public partial class TreeView
{
    private CancellationTokenSource? _pathNavigation;

    /// <summary>
    /// Finds an existing node by its key or value at each level, without expanding or loading nodes.
    /// Returns null for an empty or missing path. An exact key takes priority over a matching value.
    /// </summary>
    public ITreeItemNode? FindItemByPath(TreeNodePath path)
    {
        ArgumentNullException.ThrowIfNull(path);
        ITreeItemNode? node = null;
        foreach (var segment in path.Segments)
        {
            node = FindChild(node, segment);
            if (node == null)
            {
                return null;
            }
        }
        return node;
    }

    private ITreeItemNode? FindChild(ITreeItemNode? parent, string segment)
    {
        var children = parent?.Children ?? Items.OfType<ITreeItemNode>();
        ITreeItemNode? match = null;
        var best = PathMatch.None;
        foreach (var child in children)
        {
            var priority = MatchPathSegment(child, segment);
            if (priority == PathMatch.Key)
            {
                return child;
            }
            if (priority > best)
            {
                match = child;
                best = priority;
            }
        }
        return match;
    }

    /// <summary>
    /// Expands the ancestors of a node and scrolls its header into view. Missing children are requested from
    /// the current loader. Returns false for an unavailable path or when superseded by another navigation.
    /// </summary>
    /// <param name="path">
    /// The node path, starting at the root level.
    /// </param>
    /// <param name="select">
    /// Whether to select the target if selection is enabled.
    /// </param>
    /// <param name="focus">
    /// Whether to give the tree keyboard focus and activate the target.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels navigation without canceling shared child loads.
    /// </param>
    public async Task<bool> ScrollToPathAsync(TreeNodePath path, bool select = false, bool focus = false,
                                             CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(path);
        cancellationToken.ThrowIfCancellationRequested();
        if (!_isTreeDataControllerAttached || path.Length == 0)
        {
            return false;
        }

        using var navigation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var previous = _pathNavigation;
        _pathNavigation = navigation;
        previous?.Cancel();
        try
        {
            ITreeItemNode? parent = null;
            var nodes = new List<ITreeItemNode>(path.Length);
            foreach (var segment in path.Segments)
            {
                navigation.Token.ThrowIfCancellationRequested();
                var node = FindChild(parent, segment);
                if (node == null && parent is { IsLeaf: false } && DataLoader is { } loader &&
                    ItemsSource != null && _treeDataController.Contains(parent) && !_loadedNodes.TryGetValue(parent, out _))
                {
                    await StartNodeLoad(parent, loader, expandOnCompletion: false).WaitAsync(navigation.Token);
                    navigation.Token.ThrowIfCancellationRequested();
                    node = FindChild(parent, segment);
                }
                if (node == null)
                {
                    return false;
                }
                nodes.Add(node);
                parent = node;
            }

            return RevealPath(nodes, select, focus, navigation.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && navigation.IsCancellationRequested)
        {
            return false;
        }
        finally
        {
            if (ReferenceEquals(_pathNavigation, navigation))
            {
                _pathNavigation = null;
            }
        }
    }

    private bool RevealPath(List<ITreeItemNode> nodes, bool select, bool focus, CancellationToken token)
    {
        ItemsControl owner = this;
        var expanding = IsExpandAllProcess;
        try
        {
            // Lay out the expanded branch before requesting the final header rectangle.
            IsExpandAllProcess = true;
            foreach (var node in nodes)
            {
                token.ThrowIfCancellationRequested();
                var index = IndexOfReference(owner.Items, node);
                if (index < 0 || RealizeContainer(owner, index) is not { } item)
                {
                    return false;
                }
                owner = item;
                if (!ReferenceEquals(node, nodes[^1]))
                {
                    item.SetCurrentValue(TreeViewItem.IsExpandedProperty, true);
                    EnsureTreeViewItemContainers(item);
                }
            }
        }
        finally
        {
            IsExpandAllProcess = expanding;
        }

        UpdateLayout();
        token.ThrowIfCancellationRequested();
        var target = (TreeViewItem)owner;
        if (!target.IsEffectivelyVisible)
        {
            return false;
        }
        if (select && IsSelectable && target.IsHeaderEffectivelyEnabled)
        {
            SetCurrentValue(SelectedItemProperty, nodes[^1]);
        }
        token.ThrowIfCancellationRequested();
        if (focus && target.IsHeaderEffectivelyEnabled && Focus(NavigationMethod.Tab))
        {
            SetKeyboardActiveItem(target);
            SetKeyboardActiveVisible(true);
        }
        token.ThrowIfCancellationRequested();
        target.BringHeaderIntoView();
        return true;
    }
}
