using System.Collections.Specialized;
using System.ComponentModel;

namespace AtomUI.Controls.Data;

internal sealed partial class ListCollectionView
{
    int IListCollectionEntryView.SourceEntryCount => SourceCount;
    IReadOnlyList<ListCollectionEntry> IListCollectionEntryView.LogicalEntries => _projection.Logical;
    internal IReadOnlyList<ListCollectionEntry> LogicalEntries => _projection.Logical;

    bool IListCollectionEntryView.TryGetSourceEntry(int sourceIndex, out ListCollectionEntry? entry)
        => TryGetSourceEntry(sourceIndex, out entry);

    bool IListCollectionEntryView.TryGetViewNode(int viewIndex, out ListCollectionViewNode? node)
        => TryGetViewNode(viewIndex, out node);

    bool IListCollectionEntryView.TryGetSourceIndex(long entryId, out int sourceIndex)
        => TryGetSourceIndex(entryId, out sourceIndex);

    bool IListCollectionEntryView.TryGetViewIndex(long entryId, out int viewIndex)
        => TryGetViewIndex(entryId, out viewIndex);

    event EventHandler<ListCollectionEntryChangeEventArgs>? IListCollectionEntryView.EntryChangePrepared
    {
        add => EntryChangePrepared += value;
        remove => EntryChangePrepared -= value;
    }

    event EventHandler? IListCollectionEntryView.EntryChangeCommitted
    {
        add => EntryChangeCommitted += value;
        remove => EntryChangeCommitted -= value;
    }

    event EventHandler? IListCollectionEntryView.ProjectionCommitted
    {
        add => ProjectionCommitted += value;
        remove => ProjectionCommitted -= value;
    }

    internal bool TryGetSourceEntry(int sourceIndex, out ListCollectionEntry? entry)
        => _store.TryGetEntry(sourceIndex, out entry);

    internal bool TryGetSourceIndex(long entryId, out int sourceIndex)
        => _store.TryGetSourceIndex(entryId, out sourceIndex);

    internal bool TryGetViewNode(int viewIndex, out ListCollectionViewNode? node)
    {
        if ((uint)viewIndex < (uint)_projection.Count)
        {
            node = _projection.NodeAt(viewIndex);
            return true;
        }
        node = null;
        return false;
    }

    internal bool TryGetViewIndex(long entryId, out int viewIndex)
    {
        if (_projection.IsSourceOrder && _store.TryGetSourceIndex(entryId, out var index))
        {
            viewIndex = index - _projection.Offset;
            if ((uint)viewIndex < (uint)_projection.Count)
            {
                return true;
            }
        }
        else if (_projection.Indexes?.TryGetValue(entryId, out viewIndex) == true)
        {
            return true;
        }
        viewIndex = -1;
        return false;
    }

    public IEnumerable<int> GetViewIndexes(long entryId)
    {
        if (TryGetViewIndex(entryId, out var first))
        {
            yield return first;
            if (_projection.OtherIndexes?.TryGetValue(entryId, out var others) == true)
            {
                foreach (var index in others)
                {
                    yield return index;
                }
            }
        }
    }

    private bool Matches(object? item)
    {
        if (_filter is not null && !_filter(item!))
        {
            return false;
        }
        if (_filters is not null)
        {
            foreach (var filter in _filters)
            {
                if (item is null || !filter.FilterBy(item))
                {
                    return false;
                }
            }
        }
        return true;
    }

    private bool HasTransforms => _filter is not null || _filters is { Count: > 0 } ||
                                  (!_preSorted && _sorts is { Count: > 0 });

    private IReadOnlyList<ListCollectionEntry> BuildOrder(ListCollectionEntryStore store,
        ListCollectionEntryChangeSet? change, ListCollectionEntry? draft, bool incremental)
    {
        if (!HasTransforms && draft is null)
        {
            return store.Entries;
        }

        var sorted = !_preSorted && _sorts is { Count: > 0 } && store.Entries.Count != 0;
        var comparer = sorted ? new EntryComparer(this, store) : null;
        if (incremental && change is { Action: NotifyCollectionChangedAction.Add or
            NotifyCollectionChangedAction.Move or NotifyCollectionChangedAction.Replace })
        {
            return UpdateOrder(store, change, comparer);
        }

        var ordered = new List<ListCollectionEntry>(store.Entries.Count);
        foreach (var entry in store.Entries)
        {
            if (entry.Id != draft?.Id && Matches(entry.Item))
            {
                ordered.Add(entry);
            }
        }
        if (comparer is not null)
        {
            ordered.Sort(comparer);
        }
        if (draft is not null)
        {
            ordered.Add(draft);
        }
        return ordered;
    }

    private IReadOnlyList<ListCollectionEntry> UpdateOrder(ListCollectionEntryStore store,
        ListCollectionEntryChangeSet change, EntryComparer? comparer)
    {
        var result = new List<ListCollectionEntry>(_projection.Ordered.Count + change.NewEntries.Count);
        if (change.OldEntries.Count == 0)
        {
            result.AddRange(_projection.Ordered);
        }
        else
        {
            var removed = change.OldEntries.Select(x => x.Id).ToHashSet();
            foreach (var current in _projection.Ordered)
            {
                if (!removed.Contains(current.Id))
                {
                    result.Add(current);
                }
            }
        }
        foreach (var entry in change.NewEntries)
        {
            if (!Matches(entry.Item))
            {
                continue;
            }
            int index;
            if (comparer is not null)
            {
                index = ~result.BinarySearch(entry, comparer);
            }
            else if (change.NewStartingIndex + change.NewEntries.Count == store.Entries.Count)
            {
                index = result.Count;
            }
            else
            {
                index = SourceOrderPosition(store, result, entry);
            }
            result.Insert(index, entry);
        }
        return result;
    }

    private static int SourceOrderPosition(ListCollectionEntryStore store, List<ListCollectionEntry> ordered,
                                           ListCollectionEntry entry)
    {
        store.TryGetSourceIndex(entry.Id, out var target);
        var low = 0;
        var high = ordered.Count;
        while (low < high)
        {
            var mid = low + (high - low) / 2;
            store.TryGetSourceIndex(ordered[mid].Id, out var position);
            if (position < target)
            {
                low = mid + 1;
            }
            else
            {
                high = mid;
            }
        }
        return low;
    }

    // Equal sort keys use source order in both the full sort and binary insertion. A bound
    // path accessor belongs to this view, even when its description is shared by several views.
    private sealed class EntryComparer : IComparer<ListCollectionEntry>
    {
        private readonly IComparer<object>[] _levels;
        private readonly ListCollectionEntryStore _store;

        internal EntryComparer(ListCollectionView view, ListCollectionEntryStore store)
        {
            _store = store;
            var sorts = view._sorts!;
            Type? type = null;
            _levels = new IComparer<object>[sorts.Count];
            for (var i = 0; i < sorts.Count; i++)
            {
                _levels[i] = sorts[i] is ListSortDescription { HasPropertyPath: true } sort
                    ? sort.Bind(type ??= view.SortItemType(store), view._descriptor)
                    : sorts[i].Comparer;
            }
        }

        public int Compare(ListCollectionEntry? x, ListCollectionEntry? y)
        {
            foreach (var level in _levels)
            {
                var order = level.Compare(x!.Item, y!.Item);
                if (order != 0)
                {
                    return order;
                }
            }
            _store.TryGetSourceIndex(x!.Id, out var left);
            _store.TryGetSourceIndex(y!.Id, out var right);
            return left.CompareTo(right);
        }
    }
}
