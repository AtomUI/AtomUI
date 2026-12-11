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
        var visibleEntries = GetFilteredSortedEntries();
        _logicalEntries.Clear();
        _viewNodes.Clear();
        _viewIndexByEntryId.Clear();

        if (!IsGrouping)
        {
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

        var occurrences = new Dictionary<object, Queue<ListCollectionEntry>>(OccurrenceComparer.Instance);
        foreach (var entry in visibleEntries)
        {
            if (entry.Item is null)
            {
                continue;
            }
            AddOccurrence(occurrences, entry.Item, entry);
        }

        if (PageSize > 0)
        {
            // The selection range spans the ordered leaves of every page. Containers only need the
            // occurrences belonging to this page, including repeated references in distinct source slots.
            var pageStart = (long)Math.Max(0, PageIndex) * PageSize;
            var pageOccurrences = new Dictionary<object, Queue<ListCollectionEntry>>(OccurrenceComparer.Instance);
            var seen = new HashSet<long>();
            var leaves = _temporaryGroup.GetLeafEnumerator();
            for (var index = 0; leaves.MoveNext(); index++)
            {
                if (leaves.Current is { } item && TakeOccurrence(item, occurrences) is { } entry)
                {
                    if (seen.Add(entry.Id))
                    {
                        _logicalEntries.Add(entry);
                    }
                    if (index >= pageStart && index < pageStart + PageSize)
                    {
                        AddOccurrence(pageOccurrences, item, entry);
                    }
                }
            }
            occurrences = pageOccurrences;
        }

        var count = Count;
        for (var index = 0; index < count; index++)
        {
            var item = GetItemAt(index);
            if (item is GroupListItemData groupHeader && groupHeader.IsGroupItem)
            {
                _viewNodes.Add(ListCollectionViewNode.ForGroupHeader(groupHeader));
                continue;
            }

            var entry = TakeOccurrence(item, occurrences);
            if (entry is null)
            {
                continue;
            }

            if (_viewIndexByEntryId.TryAdd(entry.Id, _viewNodes.Count) && PageSize == 0)
            {
                _logicalEntries.Add(entry);
            }
            _viewNodes.Add(ListCollectionViewNode.ForEntry(entry));
        }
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

    private static void AddOccurrence(Dictionary<object, Queue<ListCollectionEntry>> occurrences, object item,
                                      ListCollectionEntry entry)
    {
        if (!occurrences.TryGetValue(item, out var queue))
        {
            queue = new Queue<ListCollectionEntry>();
            occurrences.Add(item, queue);
        }
        queue.Enqueue(entry);
    }

    private static ListCollectionEntry? TakeOccurrence(
        object? item, Dictionary<object, Queue<ListCollectionEntry>> occurrences)
    {
        if (item is null || !occurrences.TryGetValue(item, out var queue))
        {
            return null;
        }

        var entry = queue.Dequeue();
        // A record may appear again in a different group. Each group sees its source occurrences in order.
        queue.Enqueue(entry);
        return entry;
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
