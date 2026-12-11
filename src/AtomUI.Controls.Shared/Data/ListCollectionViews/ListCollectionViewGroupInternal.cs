namespace AtomUI.Controls.Data;

// Paths contain no links to a view or its group tree. A collapsed child is identified by all
// its ancestors, and a custom matching rule need not provide a compatible hash function.
internal sealed class ListGroupPath : IEquatable<ListGroupPath>
{
    internal ListGroupPath? Parent { get; }
    internal object Key { get; }
    internal int Depth { get; }
    private readonly IListGroupDescription? _matcher;
    private readonly int _hashCode;

    internal ListGroupPath(ListGroupPath? parent, object key, IListGroupDescription rule)
    {
        Parent = parent;
        Key = key;
        Depth = (parent?.Depth ?? 0) + 1;
        _matcher = rule.GetType() == typeof(ListGroupDescription) ? null : rule;
        _hashCode = HashCode.Combine(parent, _matcher is null ? key.GetHashCode() : 0);
    }

    public bool Equals(ListGroupPath? other)
    {
        return ReferenceEquals(this, other) ||
               (other is not null && Depth == other.Depth && Equals(Parent, other.Parent) &&
                ReferenceEquals(_matcher, other._matcher) && (_matcher?.KeysMatch(Key, other.Key) ?? Equals(Key, other.Key)));
    }

    public override bool Equals(object? obj) => obj is ListGroupPath other && Equals(other);
    public override int GetHashCode() => _hashCode;
}

internal readonly record struct ListGroupMembership(ListCollectionEntry Entry, object Key);

internal sealed class ListCollectionViewGroupInternal : ListCollectionViewGroup
{
    internal ListGroupPath? Path { get; }
    internal IListGroupDescription? Rule { get; set; }
    internal int Start { get; set; }

    // Once grouped, pages need only the intersecting siblings. Explicit empty groups are
    // part of the public group tree and must be kept even when their member interval is empty.
    internal int FirstChildAt(int offset)
    {
        if (Rule?.GroupKeys.Count > 0 || offset <= Start)
        {
            return 0;
        }
        var low = 0;
        var high = Children.Count;
        while (low < high)
        {
            var middle = low + (high - low) / 2;
            var child = (ListCollectionViewGroupInternal)Children[middle];
            if (child.Start + child.ItemCount <= offset)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }
        return low;
    }

    internal List<ListGroupMembership>? Members { get; private set; }
    private Dictionary<object, ListCollectionViewGroupInternal>? _index;
    private ListCollectionViewGroupInternal? _last;

    internal ListCollectionViewGroupInternal(object key, ListGroupPath? path) : base(key)
    {
        Path = path;
    }

    internal void AddMember(ListCollectionEntry entry, object key)
    {
        (Members ??= []).Add(new ListGroupMembership(entry, key));
        Children.Add(entry.Item!);
        ItemCount++;
    }

    internal void AddGroup(ListCollectionViewGroupInternal group)
    {
        Children.Add(group);
        if (Rule?.GetType() == typeof(ListGroupDescription))
        {
            (_index ??= new()).TryAdd(group.Key, group);
        }
        _last = group;
    }

    internal ListCollectionViewGroupInternal? FindGroup(object key, bool inGroupOrder)
    {
        if (_index is not null)
        {
            return _index.GetValueOrDefault(key);
        }
        if (inGroupOrder && _last is not null && Rule!.KeysMatch(_last.Key, key))
        {
            return _last;
        }
        foreach (ListCollectionViewGroupInternal child in Children)
        {
            if (Rule!.KeysMatch(child.Key, key))
            {
                _last = child;
                return child;
            }
        }
        return null;
    }
}
