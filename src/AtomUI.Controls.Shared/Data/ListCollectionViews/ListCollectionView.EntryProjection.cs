using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

namespace AtomUI.Controls.Data;

internal partial class ListCollectionView : IListCollectionEntryView
{
    private readonly ListCollectionEntryStore _entryStore = new();
    private readonly List<ListCollectionEntry> _logicalEntries = [];
    private readonly List<ListCollectionViewNode> _viewNodes = [];
    private readonly Dictionary<long, int> _viewIndexByEntryId = [];

    // A page cuts through the ordered occurrences, while selection ranges visit each source entry once.
    private List<(object Item, ListCollectionEntry? Entry, object? GroupKey)>? _groupedLeaves;
    private int _groupedLeavesVersion;

    int IListCollectionEntryView.SourceEntryCount => _entryStore.Entries.Count;
    IReadOnlyList<ListCollectionEntry> IListCollectionEntryView.LogicalEntries => _logicalEntries;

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

    private void InitializeEntryProjection()
    {
        _entryStore.Reset(_sourceCollection);
        _logicalEntries.Clear();
        _viewNodes.Clear();
        _viewIndexByEntryId.Clear();
    }

    private void RebuildUngroupedProjection()
    {
        RebuildEntryProjection();
    }

    private void RebuildEntryProjection()
    {
        _viewNodes.Clear();
        _viewIndexByEntryId.Clear();

        if (!IsGrouping)
        {
            _groupedLeaves = null;
            _logicalEntries.Clear();
            var visibleEntries = GetFilteredSortedEntries();
            _logicalEntries.AddRange(visibleEntries);
            var offset = (int)Math.Min((long)Math.Max(0, PageIndex) * PageSize, visibleEntries.Count);
            var countOnPage = PageSize == 0 ? visibleEntries.Count : Math.Min(PageSize, visibleEntries.Count - offset);
            for (var index = 0; index < countOnPage; index++)
            {
                var entry = visibleEntries[offset + index];
                _viewNodes.Add(ListCollectionViewNode.ForEntry(entry));
                _viewIndexByEntryId[entry.Id] = index;
            }
            return;
        }

        var occurrences = new EntryOccurrences();
        if (PageSize > 0)
        {
            var (start, end) = GetGroupedPageBounds();
            for (var index = start; index < end; index++)
            {
                var (item, entry, _) = _groupedLeaves![index];
                if (entry is not null)
                {
                    occurrences.Add(item, entry);
                }
            }
        }
        else
        {
            _logicalEntries.Clear();
            AddSourceOccurrences(occurrences);
        }

        var leaves = _group.GetLeafEnumerator();
        while (leaves.MoveNext())
        {
            var item = leaves.Current;
            if (item is GroupListItemData { IsGroupItem: true } header)
            {
                _viewNodes.Add(ListCollectionViewNode.ForGroupHeader(header));
            }
            else if ((occurrences.Next(item) ?? (ReferenceEquals(GroupedDraftEntry?.Item, item) ? GroupedDraftEntry : null)) is { } entry)
            {
                if (_viewIndexByEntryId.TryAdd(entry.Id, _viewNodes.Count) && PageSize == 0)
                {
                    _logicalEntries.Add(entry);
                }
                _viewNodes.Add(ListCollectionViewNode.ForEntry(entry));
            }
            else
            {
                _viewNodes.Add(ListCollectionViewNode.ForUntrackedItem(item));
            }
        }
    }

    private void AddSourceOccurrences(EntryOccurrences occurrences)
    {
        foreach (var entry in _entryStore.Entries)
        {
            if (entry.Item is { } item)
            {
                occurrences.Add(item, entry);
            }
        }
    }

    private (int Start, int End) GetGroupedPageBounds()
    {
        EnsureGroupedLeaves();
        var count = Math.Min(InternalCount, _groupedLeaves!.Count);
        var start = (int)Math.Min((long)Math.Max(0, PageIndex) * PageSize, count);
        return (start, PageIndex < 0 ? start : start + Math.Min(PageSize, count - start));
    }

    private void EnsureGroupedLeaves()
    {
        if (_groupedLeaves is not null && _groupedLeavesVersion == _temporaryGroup.Version)
        {
            return;
        }

        var occurrences = new EntryOccurrences();
        AddSourceOccurrences(occurrences);
        var seen = new HashSet<long>();
        var leaves = new List<(object, ListCollectionEntry?, object?)>(_temporaryGroup.ItemCount);
        _logicalEntries.Clear();
        void AddLeaf(object item, object? key)
        {
            var entry = occurrences.Next(item);
            if (entry is not null && seen.Add(entry.Id))
            {
                _logicalEntries.Add(entry);
            }
            leaves.Add((item, entry, key));
        }

        if (_temporaryGroup.GroupDescriptions.Count == 1 && _temporaryGroup.CanReusePageKeys)
        {
            foreach (var child in _temporaryGroup.Items)
            {
                if (child is ListCollectionViewGroupInternal group)
                {
                    foreach (var item in group.Items)
                    {
                        AddLeaf(item, group.Key);
                    }
                }
                else
                {
                    AddLeaf(child, null);
                }
            }
        }
        else
        {
            var iterator = _temporaryGroup.GetLeafEnumerator();
            while (iterator.MoveNext())
            {
                AddLeaf(iterator.Current!, null);
            }
        }
        _groupedLeaves = leaves;
        _groupedLeavesVersion = _temporaryGroup.Version;
    }

    private IReadOnlyList<ListCollectionEntry> GetFilteredSortedEntries()
    {
        var entries = _entryStore.Entries;
        if (Filter is not null)
        {
            entries = entries.Where(entry => entry.Item is not null && PassesFilter(entry.Item)).ToList();
        }

        if (!CheckFlag(CollectionViewFlags.IsDataSorted) && SortDescriptions.Count > 0)
        {
            var itemType = ItemType;
            if (itemType is not null)
            {
                IEnumerable<ListCollectionEntry> sequence = entries;
                IOrderedEnumerable<ListCollectionEntry>? ordered = null;
                foreach (var sort in SortDescriptions)
                {
                    (sort as ListSortDescription)?.Initialize(itemType, _dataMemberAccessorDescriptor);
                    ordered = ordered is null
                        ? sequence.OrderBy(entry => (object)entry.Item!, sort.Comparer)
                        : ordered.ThenBy(entry => (object)entry.Item!, sort.Comparer);
                    sequence = ordered;
                }

                entries = sequence.ToList();
            }
        }

        return entries;
    }

    // Most items occur once. Only repeated references (or equal value types) need a rotating queue
    // to map the next group membership back to the corresponding source slot.
    private sealed class EntryOccurrences
    {
        private readonly Dictionary<object, (ListCollectionEntry First, Queue<ListCollectionEntry>? Repeated)> _items =
            new(OccurrenceComparer.Instance);

        internal void Add(object item, ListCollectionEntry entry)
        {
            if (_items.TryAdd(item, (entry, null)))
            {
                return;
            }
            var (first, repeated) = _items[item];
            if (repeated is null)
            {
                repeated = new();
                repeated.Enqueue(first);
                _items[item] = (first, repeated);
            }
            repeated.Enqueue(entry);
        }

        internal ListCollectionEntry? Next(object? item)
        {
            if (item is null || !_items.TryGetValue(item, out var occurrence))
            {
                return null;
            }
            if (occurrence.Repeated is not { } repeated)
            {
                return occurrence.First;
            }
            var entry = repeated.Dequeue();
            repeated.Enqueue(entry);
            return entry;
        }
    }

    private sealed class OccurrenceComparer : IEqualityComparer<object>
    {
        internal static OccurrenceComparer Instance { get; } = new();

        bool IEqualityComparer<object>.Equals(object? left, object? right)
            => ReferenceEquals(left, right) || (left is ValueType && left.Equals(right));

        public int GetHashCode(object value)
            => value is ValueType ? value.GetHashCode() : RuntimeHelpers.GetHashCode(value);
    }

    internal bool TryGetSourceEntry(int sourceIndex, out ListCollectionEntry? entry)
        => _entryStore.TryGetEntry(sourceIndex, out entry);

    internal bool TryGetViewNode(int viewIndex, out ListCollectionViewNode? node)
    {
        if ((uint)viewIndex < (uint)_viewNodes.Count)
        {
            node = _viewNodes[viewIndex];
            return true;
        }

        node = null;
        return false;
    }

    internal bool TryGetSourceIndex(long entryId, out int sourceIndex)
        => _entryStore.TryGetSourceIndex(entryId, out sourceIndex);

    internal bool TryGetViewIndex(long entryId, out int viewIndex)
        => _viewIndexByEntryId.TryGetValue(entryId, out viewIndex);

    internal IReadOnlyList<ListCollectionEntry> LogicalEntries => _logicalEntries;

    internal event EventHandler<ListCollectionEntryChangeEventArgs>? EntryChangePrepared;
    internal event EventHandler? EntryChangeCommitted;
    internal event EventHandler? ProjectionCommitted;

    private bool TryProcessEntryCollectionChanged(NotifyCollectionChangedEventArgs args)
    {
        if (Filter is not null || SortDescriptions.Count > 0 || GroupDescriptions.Count > 0 || PageSize > 0 || IsGrouping)
        {
            return false;
        }

        ListCollectionEntryChangeSet change;
        switch (args.Action)
        {
            case NotifyCollectionChangedAction.Add:
                if (args.NewItems is null || args.NewStartingIndex < 0)
                {
                    throw new InvalidOperationException("An indexed Add notification is required.");
                }

                change = _entryStore.Add(args.NewStartingIndex, args.NewItems);
                InsertInternalRange(args.NewStartingIndex, args.NewItems);
                break;
            case NotifyCollectionChangedAction.Remove:
                if (args.OldItems is null || args.OldStartingIndex < 0)
                {
                    throw new InvalidOperationException("An indexed Remove notification is required.");
                }

                change = _entryStore.Remove(args.OldStartingIndex, args.OldItems.Count);
                RemoveInternalRange(args.OldStartingIndex, args.OldItems.Count);
                break;
            case NotifyCollectionChangedAction.Move:
                if (args.OldItems is null || args.OldStartingIndex < 0 || args.NewStartingIndex < 0)
                {
                    throw new InvalidOperationException("An indexed Move notification is required.");
                }

                change = _entryStore.Move(args.OldStartingIndex, args.NewStartingIndex, args.OldItems.Count);
                var movedItems = GetInternalRange(args.OldStartingIndex, args.OldItems.Count);
                RemoveInternalRange(args.OldStartingIndex, args.OldItems.Count);
                InsertInternalRange(args.NewStartingIndex, movedItems);
                break;
            case NotifyCollectionChangedAction.Replace:
                if (args.OldItems is null || args.NewItems is null || args.OldStartingIndex < 0)
                {
                    throw new InvalidOperationException("An indexed Replace notification is required.");
                }

                change = _entryStore.Replace(args.OldStartingIndex, args.OldItems, args.NewItems);
                RemoveInternalRange(args.OldStartingIndex, args.OldItems.Count);
                InsertInternalRange(args.OldStartingIndex, args.NewItems);
                break;
            case NotifyCollectionChangedAction.Reset:
                change = _entryStore.Reset(_sourceCollection);
                RebuildEntryProjection();
                EntryChangePrepared?.Invoke(this, new ListCollectionEntryChangeEventArgs(change));
                try
                {
                    RefreshInternal();
                }
                finally
                {
                    EntryChangeCommitted?.Invoke(this, EventArgs.Empty);
                }

                return true;
            default:
                throw new InvalidOperationException($"Unsupported collection change action: {args.Action}.");
        }

        RebuildUngroupedProjection();
        EntryChangePrepared?.Invoke(this, new ListCollectionEntryChangeEventArgs(change));
        try
        {
            NotifyCollectionChangedEventArgs publicChange = args.Action switch
            {
                NotifyCollectionChangedAction.Add => new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Add, args.NewItems, args.NewStartingIndex),
                NotifyCollectionChangedAction.Remove => new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Remove, args.OldItems, args.OldStartingIndex),
                NotifyCollectionChangedAction.Move => new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Move, args.NewItems ?? args.OldItems, args.NewStartingIndex, args.OldStartingIndex),
                NotifyCollectionChangedAction.Replace => new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Replace, args.NewItems!, args.OldItems!, args.OldStartingIndex),
                _ => throw new InvalidOperationException(),
            };
            HandleCollectionChanged(publicChange);
            if (args.Action == NotifyCollectionChangedAction.Replace &&
                args.OldItems!.Count != args.NewItems!.Count)
            {
                NotifyPropertyChanged(nameof(ItemCount));
            }
        }
        finally
        {
            EntryChangeCommitted?.Invoke(this, EventArgs.Empty);
        }

        return true;
    }

    private List<object?> GetInternalRange(int index, int count)
    {
        var result = new List<object?>(count);
        for (var offset = 0; offset < count; offset++)
        {
            result.Add(_internalList[index + offset]);
        }

        return result;
    }

    private void RemoveInternalRange(int index, int count)
    {
        for (var offset = count - 1; offset >= 0; offset--)
        {
            _internalList.RemoveAt(index + offset);
        }
    }

    private void InsertInternalRange(int index, IList items)
    {
        for (var offset = 0; offset < items.Count; offset++)
        {
            _internalList.Insert(index + offset, items[offset]);
        }
    }
}
