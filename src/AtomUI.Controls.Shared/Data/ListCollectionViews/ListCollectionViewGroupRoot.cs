using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace AtomUI.Controls.Data;

// The grouping index owns only business memberships. A page is a slice through their
// depth-first order. Slicing never reruns selectors or expands a multi-key record again.
internal sealed class ListCollectionViewGroupRoot
{
    internal readonly ListCollectionViewGroupInternal Root = new("Root", null);
    internal readonly List<ListGroupMembership> Members = [];
    internal readonly List<ListCollectionEntry> Logical = [];
    internal readonly HashSet<INotifyPropertyChanged> Rules = new(ReferenceEqualityComparer.Instance);
    internal int Depth { get; private set; }

    private readonly GroupDescriptionList _descriptions;
    private readonly Func<ListCollectionViewGroup, int, IListGroupDescription?>? _selector;
    private readonly CultureInfo _culture;
    private readonly bool _inGroupOrder;
    private readonly Dictionary<long, object?>? _keys;

    internal ListCollectionViewGroupRoot(GroupDescriptionList descriptions,
        Func<ListCollectionViewGroup, int, IListGroupDescription?>? selector, CultureInfo culture,
        bool inGroupOrder, IReadOnlyList<ListCollectionEntry> ordered, ListCollectionEntry? draft,
        ListCollectionViewGroupRoot? previous, bool tailAppend)
    {
        _descriptions = descriptions;
        Depth = descriptions.Count;
        _selector = selector;
        _culture = culture;
        _inGroupOrder = inGroupOrder;
        if (descriptions.Count == 1 && selector is null)
        {
            _keys = new(ordered.Count);
        }

        if (tailAppend && previous?._keys is not null && _keys is not null)
        {
            AppendToExistingGroups(previous, ordered);
        }
        else
        {
            Initialize(Root, 0);
            foreach (var entry in ordered)
            {
                if (entry.Id != draft?.Id)
                {
                    AddRecord(entry, previous);
                }
            }
        }

        var seen = new HashSet<long>();
        Flatten(Root, seen);
        if (draft is not null)
        {
            Logical.Add(draft);
        }
    }

    private void AddRecord(ListCollectionEntry entry, ListCollectionViewGroupRoot? previous)
    {
        if (previous?._keys?.TryGetValue(entry.Id, out var key) != true)
        {
            key = Root.Rule!.GroupKeyFromItem(entry.Item!, 0, _culture);
            if (key is ICollection keys)
            {
                key = keys.Cast<object?>().ToArray();
            }
        }
        _keys?.Add(entry.Id, key);
        Add(Root, entry, key);
    }

    private void AppendToExistingGroups(ListCollectionViewGroupRoot previous, IReadOnlyList<ListCollectionEntry> ordered)
    {
        Root.Rule = previous.Root.Rule;
        Rules.UnionWith(previous.Rules);
        foreach (var pair in previous._keys!)
        {
            _keys!.Add(pair.Key, pair.Value);
        }
        // Copy the existing leaf order directly. Re-running a custom KeysMatch over all existing
        // records would turn a single append into an entire regroup.
        foreach (ListCollectionViewGroupInternal leaf in previous.Root.Items)
        {
            var group = new ListCollectionViewGroupInternal(leaf.Key, leaf.Path) { IsBottomLevel = true };
            if (leaf.Members is not null)
            {
                foreach (var member in leaf.Members)
                {
                    group.AddMember(member.Entry, member.Key);
                }
            }
            Root.AddGroup(group);
        }
        for (var index = previous._keys.Count; index < ordered.Count; index++)
        {
            AddRecord(ordered[index], null);
        }
    }

    private void Initialize(ListCollectionViewGroupInternal group, int level)
    {
        var rule = level == 0 ? _descriptions[0] : _selector?.Invoke(group, level);
        if (rule is null && level < _descriptions.Count)
        {
            rule = _descriptions[level];
        }
        group.Rule = rule;
        group.IsBottomLevel = rule is null;
        if (rule is null)
        {
            return;
        }
        if (rule is INotifyPropertyChanged observable)
        {
            Rules.Add(observable);
        }
        Depth = Math.Max(Depth, level + 1);
        foreach (var key in rule.GroupKeys)
        {
            CreateChild(group, key);
        }
    }

    private ListCollectionViewGroupInternal CreateChild(ListCollectionViewGroupInternal parent, object key)
    {
        var path = new ListGroupPath(parent.Path, key, parent.Rule!);
        var group = new ListCollectionViewGroupInternal(key, path);
        Initialize(group, path.Depth);
        parent.AddGroup(group);
        return group;
    }

    private void Add(ListCollectionViewGroupInternal parent, ListCollectionEntry entry, object? key)
    {
        if (key is ICollection keys)
        {
            foreach (var value in keys)
            {
                if (value is not null)
                {
                    AddToGroup(parent, entry, value);
                }
            }
        }
        else if (key is not null)
        {
            AddToGroup(parent, entry, key);
        }
    }

    private void AddToGroup(ListCollectionViewGroupInternal parent, ListCollectionEntry entry, object key)
    {
        var child = parent.FindGroup(key, _inGroupOrder) ?? CreateChild(parent, key);
        if (child.Rule is { } rule)
        {
            Add(child, entry, rule.GroupKeyFromItem(entry.Item!, child.Path!.Depth, _culture));
        }
        else
        {
            child.AddMember(entry, key);
        }
    }

    private void Flatten(ListCollectionViewGroupInternal group, HashSet<long> seen)
    {
        group.Start = Members.Count;
        if (group.Members is { } records)
        {
            foreach (var member in records)
            {
                Members.Add(member);
                if (seen.Add(member.Entry.Id))
                {
                    Logical.Add(member.Entry);
                }
            }
        }
        else if (!group.IsBottomLevel)
        {
            foreach (ListCollectionViewGroupInternal child in group.Items)
            {
                Flatten(child, seen);
            }
        }
        group.ItemCount = Members.Count - group.Start;
    }
}
