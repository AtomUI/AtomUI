using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Stores selection independently of realization. The path snapshot keeps the previous ancestors available
/// even after a collection has broken their parent links. Flyouts read the same state but own separate containers.
/// </summary>
internal sealed class NavSelectionState(ItemsControl owner)
{
    private readonly Dictionary<INavNode, INavItem> _items = new(ReferenceEqualityComparer.Instance);
    private INavNode[] _ancestors = [];

    public ItemsControl Owner { get; } = owner;

    public INavNode? Selected { get; private set; }
    public event EventHandler? Changed;

    public INavItem? Find(INavNode node) => _items.GetValueOrDefault(node);

    public void Prepare(INavNode node, INavItem item)
    {
        _items[node] = item;
        item.ApplySelection(IsSelected(node), IsInSelectedPath(node));
    }

    public void Forget(INavItem item)
    {
        if (item.Node is { } node && ReferenceEquals(Find(node), item))
        {
            _items.Remove(node);
        }
    }

    public bool IsSelected(INavNode? node) => ReferenceEquals(Selected, node);

    public bool IsInSelectedPath(INavNode node)
    {
        foreach (var ancestor in _ancestors)
        {
            if (ReferenceEquals(ancestor, node))
            {
                return true;
            }
        }

        return false;
    }

    public bool Set(INavNode? node)
    {
        if (IsSelected(node))
        {
            return false;
        }

        var ancestors = GetAncestors(node);
        var previous = Selected;
        Selected = node;
        UpdatePath(previous, ancestors);
        return true;
    }

    // A pre-bound selection can acquire a parent after the property notification. Reproject it without
    // publishing a second selection event or opening any ancestors.
    public void RefreshPath()
    {
        var index = 0;
        for (var parent = Selected?.ParentNode as INavNode; parent is not null; parent = parent.ParentNode as INavNode)
        {
            if (index == _ancestors.Length || !ReferenceEquals(parent, _ancestors[index]))
            {
                UpdatePath(Selected, GetAncestors(Selected));
                return;
            }

            index++;
        }

        if (index != _ancestors.Length)
        {
            UpdatePath(Selected, GetAncestors(Selected));
        }
    }

    private void UpdatePath(INavNode? previous, INavNode[] ancestors)
    {
        var oldAncestors = _ancestors;
        _ancestors = ancestors;
        if (previous is not null)
        {
            Apply(previous);
        }

        foreach (var old in oldAncestors)
        {
            if (!IsInSelectedPath(old))
            {
                Apply(old);
            }
        }

        if (Selected is { } selected)
        {
            Apply(selected);
        }

        foreach (var ancestor in _ancestors)
        {
            Apply(ancestor);
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Apply(INavNode node) => Find(node)?.ApplySelection(IsSelected(node), IsInSelectedPath(node));

    private static INavNode[] GetAncestors(INavNode? node)
    {
        if (node?.ParentNode is not INavNode parent)
        {
            return [];
        }

        // A custom node may be selected before its tree has been attached and validated.
        var count = 0;
        INavNode? slow = node;
        for (INavNode? current = parent; current is not null; current = current.ParentNode as INavNode)
        {
            count++;
            if (count % 2 == 0)
            {
                slow = slow?.ParentNode as INavNode;
            }

            if (ReferenceEquals(slow, current))
            {
                throw new InvalidOperationException("The selected node has a cyclic parent chain.");
            }
        }

        var path = new INavNode[count];
        for (var i = 0; i < count; i++)
        {
            path[i] = parent;
            if (i + 1 < count)
            {
                parent = (INavNode)parent.ParentNode!;
            }
        }

        return path;
    }
}
