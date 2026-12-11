using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal sealed class ListViewSelectionModel : IListViewSelection
{
    private readonly HashSet<long> _selectedEntryIds = [];
    private IListCollectionEntryView? _view;
    private long? _anchorEntryId;
    private long? _activeEntryId;
    private SelectionMode _mode = SelectionMode.Single;
    private int _batchDepth;
    private ListViewSelectionSnapshot _snapshot = ListViewSelectionSnapshot.Empty;
    private ListViewSelectionSnapshot? _batchOldState;
    private ListCollectionEntryChangeSet? _entryChange;

    public SelectionMode Mode
    {
        get => _mode;
        set => _mode = value;
    }

    public int AnchorIndex => _snapshot.AnchorIndex;
    public int SelectedIndex => _snapshot.SelectedIndex;
    public IReadOnlyList<int> SelectedIndexes => _snapshot.SelectedIndexes;
    public object? SelectedItem => _snapshot.SelectedItem;
    public IReadOnlyList<object?> SelectedItems => _snapshot.SelectedItems;

    internal bool ContainsEntry(long entryId) => _selectedEntryIds.Contains(entryId);

    internal void AttachView(IListCollectionEntryView? view, ListItemKeySelector? selector)
    {
        var oldView = _view;
        _view = view;
        _entryChange = null;
        RestoreSelection(SourceEntries(oldView), selector);
    }

    public bool IsSelected(int sourceIndex)
        => TryGetEntry(sourceIndex, out var entry) && _selectedEntryIds.Contains(entry!.Id);

    public void Select(int sourceIndex)
    {
        if (!TryGetEntry(sourceIndex, out var entry) || !IsEnabled(entry!.Item))
        {
            return;
        }

        Mutate(() =>
        {
            if (HasAllFlags(_mode, SelectionMode.Toggle) && HasAllFlags(_mode, SelectionMode.Multiple))
            {
                if (_selectedEntryIds.Remove(entry.Id))
                {
                    if (_activeEntryId == entry.Id)
                    {
                        _activeEntryId = null;
                    }
                    _anchorEntryId = entry.Id;
                    ApplyAlwaysSelectedFallback();
                    return;
                }
                _selectedEntryIds.Add(entry.Id);
            }
            else
            {
                if (!HasAllFlags(_mode, SelectionMode.Multiple))
                {
                    _selectedEntryIds.Clear();
                }

                _selectedEntryIds.Add(entry.Id);
            }

            _anchorEntryId = entry.Id;
            _activeEntryId = entry.Id;
        });
    }

    public void Deselect(int sourceIndex)
    {
        if (!TryGetEntry(sourceIndex, out var entry))
        {
            return;
        }

        Mutate(() =>
        {
            if (_selectedEntryIds.Remove(entry!.Id))
            {
                if (_anchorEntryId == entry.Id)
                {
                    _anchorEntryId = null;
                }

                if (_activeEntryId == entry.Id)
                {
                    _activeEntryId = null;
                }
            }

            ApplyAlwaysSelectedFallback();
        });
    }

    public void Clear()
    {
        Mutate(() =>
        {
            _selectedEntryIds.Clear();
            _anchorEntryId = null;
            _activeEntryId = null;
            ApplyAlwaysSelectedFallback();
        });
    }

    public void SelectAll()
    {
        Mutate(() =>
        {
            foreach (var entry in _view?.LogicalEntries ?? Array.Empty<ListCollectionEntry>())
            {
                if (IsEnabled(entry.Item))
                {
                    _selectedEntryIds.Add(entry.Id);
                }
            }

            var first = _view?.LogicalEntries.FirstOrDefault(entry => IsEnabled(entry.Item));
            if (first is not null)
            {
                _anchorEntryId ??= first.Id;
                _activeEntryId ??= first.Id;
            }
        });
    }

    internal void SelectRangeToEntry(long entryId, bool preserveExisting)
    {
        if (_view is null || !_view.TryGetSourceIndex(entryId, out _) || !TryGetLogicalIndex(entryId, out var targetIndex))
        {
            return;
        }

        var anchorId = _anchorEntryId;
        if (anchorId is null || !TryGetLogicalIndex(anchorId.Value, out var anchorIndex))
        {
            Select(ResolveSourceIndex(entryId));
            return;
        }

        SetRange(anchorId.Value, anchorIndex, targetIndex, preserveExisting);
    }

    private void SetRange(long anchorId, int anchorIndex, int targetIndex, bool preserveExisting)
    {
        Mutate(() =>
        {
            if (!preserveExisting)
            {
                _selectedEntryIds.Clear();
            }

            _anchorEntryId = anchorId;
            _activeEntryId = null;
            var step = anchorIndex <= targetIndex ? 1 : -1;
            for (var index = anchorIndex; ; index += step)
            {
                var entry = _view!.LogicalEntries[index];
                if (IsEnabled(entry.Item))
                {
                    _selectedEntryIds.Add(entry.Id);
                    _activeEntryId = entry.Id;
                }
                if (index == targetIndex)
                {
                    break;
                }
            }
            ApplyAlwaysSelectedFallback();
        });
    }

    internal IDisposable BeginSelectionBatchUpdate() => new BatchScope(this);

    public void SelectRange(int start, int end)
    {
        if (TryGetEntry(start, out var first) && TryGetEntry(end, out var last) &&
            TryGetLogicalIndex(first!.Id, out var anchorIndex) && TryGetLogicalIndex(last!.Id, out var targetIndex))
        {
            SetRange(first.Id, anchorIndex, targetIndex, preserveExisting: false);
        }
    }

    internal bool HasPendingEntryChange => _entryChange is not null;

    internal void PrepareEntryChange(ListCollectionEntryChangeSet change)
    {
        _entryChange = change;
    }

    internal void CommitEntryChange(ListItemKeySelector? selector)
    {
        var change = _entryChange;
        _entryChange = null;
        if (change is null)
        {
            return;
        }

        if (change.StartsNewLifecycle)
        {
            RestoreSelection(change.OldEntries.Select(entry => (entry.Id, entry.Item)), selector);
        }
        else
        {
            RemoveStaleEntries();
            ApplyAlwaysSelectedFallback();
            CommitSelection();
        }
    }

    private static IEnumerable<(long Id, object? Item)> SourceEntries(IListCollectionEntryView? view)
    {
        if (view is not null)
        {
            for (var i = 0; i < view.SourceEntryCount; i++)
            {
                if (view.TryGetSourceEntry(i, out var entry))
                {
                    yield return (entry!.Id, entry.Item);
                }
            }
        }
    }

    private void RestoreSelection(IEnumerable<(long Id, object? Item)> oldEntries, ListItemKeySelector? selector)
    {
        Dictionary<long, long>? restored = null;
        try
        {
            if (_view is not null && (_selectedEntryIds.Count > 0 || _anchorEntryId.HasValue || _activeEntryId.HasValue))
            {
                restored = MatchKeys(oldEntries, selector);
            }
        }
        finally
        {
            var selected = _snapshot.EntryIds;
            _selectedEntryIds.Clear();
            if (restored is not null)
            {
                foreach (var id in selected)
                {
                    if (restored.TryGetValue(id, out var replacement))
                    {
                        _selectedEntryIds.Add(replacement);
                    }
                }
            }
            _anchorEntryId = Remap(_anchorEntryId, restored);
            _activeEntryId = Remap(_activeEntryId, restored);
            ApplyAlwaysSelectedFallback();
            CommitSelection(restored, newLifecycle: true);
        }
    }

    private Dictionary<long, long> MatchKeys(IEnumerable<(long Id, object? Item)> oldEntries, ListItemKeySelector? selector)
    {
        EntityKey? Key(object? item) => selector is null ? (item as IListItemData)?.ItemKey : selector(item);
        var keys = new Dictionary<EntityKey, long>();
        var seen = new HashSet<EntityKey>();
        var duplicates = new HashSet<EntityKey>();
        foreach (var (id, item) in oldEntries)
        {
            if (Key(item) is not { Value.Length: > 0 } key)
            {
                continue;
            }
            if (!seen.Add(key))
            {
                duplicates.Add(key);
            }
            if (_selectedEntryIds.Contains(id) || id == _activeEntryId || id == _anchorEntryId)
            {
                keys[key] = id;
            }
        }
        foreach (var key in duplicates)
        {
            if (keys.ContainsKey(key))
            {
                throw new InvalidOperationException($"Duplicate selection key '{key}' in the old source.");
            }
        }

        seen.Clear();
        var result = new Dictionary<long, long>();
        foreach (var (id, item) in SourceEntries(_view))
        {
            if (Key(item) is { Value.Length: > 0 } key && keys.TryGetValue(key, out var oldId))
            {
                if (!seen.Add(key))
                {
                    throw new InvalidOperationException($"Duplicate selection key '{key}' in the new source.");
                }
                if (IsEnabled(item))
                {
                    result.Add(oldId, id);
                }
            }
        }
        return result;
    }

    private static long? Remap(long? id, Dictionary<long, long>? restored)
    {
        return id is { } oldId && restored is not null && restored.TryGetValue(oldId, out var mapped)
            ? mapped : null;
    }

    internal event EventHandler<ListViewSelectionChange>? Changed;

    private void Mutate(Action action)
    {
        action();
        CommitSelection();
    }

    private void CommitSelection(Dictionary<long, long>? restored = null, bool newLifecycle = false)
    {
        var previous = _snapshot;
        _snapshot = BuildSnapshot();
        if (_batchDepth == 0)
        {
            Publish(previous, restored, newLifecycle);
        }
    }

    private void Publish(ListViewSelectionSnapshot previous, Dictionary<long, long>? restored = null, bool newLifecycle = false)
    {
        var current = _snapshot;
        if (ReferenceEquals(previous, current))
        {
            return;
        }
        if (!newLifecycle && previous.EntryIds.SequenceEqual(current.EntryIds) &&
            previous.SelectedIndexes.SequenceEqual(current.SelectedIndexes) &&
            previous.SelectedItems.SequenceEqual(current.SelectedItems, ReferenceEqualityComparer.Instance) &&
            previous.SelectedIndex == current.SelectedIndex && previous.AnchorIndex == current.AnchorIndex &&
            ReferenceEquals(previous.SelectedItem, current.SelectedItem))
        {
            return;
        }
        var oldIndexes = new List<int>();
        var oldItems = new List<object?>();
        var retained = new HashSet<long>();
        for (var i = 0; i < previous.EntryIds.Count; i++)
        {
            var oldId = previous.EntryIds[i];
            var id = newLifecycle ? Remap(oldId, restored) : oldId;
            if (id.HasValue && _selectedEntryIds.Contains(id.Value) &&
                _view!.TryGetSourceIndex(id.Value, out var index) && TryGetEntry(index, out var entry) &&
                ReferenceEquals(entry!.Item, previous.SelectedItems[i]))
            {
                retained.Add(id.Value);
            }
            else
            {
                oldIndexes.Add(previous.SelectedIndexes[i]);
                oldItems.Add(previous.SelectedItems[i]);
            }
        }

        var addedIndexes = new List<int>();
        var addedItems = new List<object?>();
        for (var i = 0; i < current.EntryIds.Count; i++)
        {
            if (!retained.Contains(current.EntryIds[i]))
            {
                addedIndexes.Add(current.SelectedIndexes[i]);
                addedItems.Add(current.SelectedItems[i]);
            }
        }
        Changed?.Invoke(this, new ListViewSelectionChange(previous, current, oldIndexes, oldItems,
            addedIndexes, addedItems, oldIndexes.Count > 0 || addedIndexes.Count > 0));
    }

    private ListViewSelectionSnapshot BuildSnapshot()
    {
        if (_selectedEntryIds.Count == 0 && !_anchorEntryId.HasValue && !_activeEntryId.HasValue)
        {
            return ListViewSelectionSnapshot.Empty;
        }

        var indexes = _selectedEntryIds.Select(id => ResolveSourceIndex(id)).Order().ToArray();
        var ids = new long[indexes.Length];
        var items = new object?[indexes.Length];
        for (var i = 0; i < indexes.Length; i++)
        {
            if (TryGetEntry(indexes[i], out var entry))
            {
                ids[i] = entry!.Id;
                items[i] = entry.Item;
            }
        }
        var active = ResolveSourceIndex(_activeEntryId);
        TryGetEntry(active, out var activeEntry);
        return new ListViewSelectionSnapshot(ids, active, ResolveSourceIndex(_anchorEntryId),
            Array.AsReadOnly(indexes), activeEntry?.Item, Array.AsReadOnly(items));
    }

    private int ResolveSourceIndex(long? entryId)
        => entryId is not null && _view?.TryGetSourceIndex(entryId.Value, out var index) == true ? index : -1;

    private bool TryGetEntry(int sourceIndex, out ListCollectionEntry? entry)
    {
        if (_view?.TryGetSourceEntry(sourceIndex, out entry) == true)
        {
            return true;
        }

        entry = null;
        return false;
    }

    private bool TryGetLogicalIndex(long entryId, out int index)
    {
        if (_view is not null)
        {
            for (index = 0; index < _view.LogicalEntries.Count; index++)
            {
                if (_view.LogicalEntries[index].Id == entryId)
                {
                    return true;
                }
            }
        }

        index = -1;
        return false;
    }

    private void RemoveStaleEntries()
    {
        _selectedEntryIds.RemoveWhere(id => _view?.TryGetSourceIndex(id, out _) != true);
        if (_anchorEntryId is not null && _view?.TryGetSourceIndex(_anchorEntryId.Value, out _) != true)
        {
            _anchorEntryId = null;
        }

        if (_activeEntryId is not null && _view?.TryGetSourceIndex(_activeEntryId.Value, out _) != true)
        {
            _activeEntryId = null;
        }
    }

    private void ApplyAlwaysSelectedFallback()
    {
        if (!HasAllFlags(_mode, SelectionMode.AlwaysSelected) || _selectedEntryIds.Count != 0)
        {
            return;
        }

        var first = _view?.LogicalEntries.FirstOrDefault(entry => IsEnabled(entry.Item));
        if (first is not null)
        {
            _selectedEntryIds.Add(first.Id);
            _anchorEntryId = first.Id;
            _activeEntryId = first.Id;
        }
    }

    private static bool IsEnabled(object? item)
        => item is not IListItemData data || data.IsEnabled;

    private static bool HasAllFlags(SelectionMode value, SelectionMode flags)
        => (value & flags) == flags;

    private sealed class BatchScope : IDisposable
    {
        private ListViewSelectionModel? _owner;

        public BatchScope(ListViewSelectionModel owner)
        {
            _owner = owner;
            if (owner._batchDepth++ == 0)
            {
                owner._batchOldState = owner._snapshot;
            }
        }

        public void Dispose()
        {
            if (_owner is not { } owner)
            {
                return;
            }

            _owner = null;
            if (--owner._batchDepth == 0 && owner._batchOldState is { } oldState)
            {
                owner._batchOldState = null;
                owner.Publish(oldState);
            }
        }
    }
}

internal sealed class ListViewSelectionSnapshot
{
    internal static readonly ListViewSelectionSnapshot Empty = new([], -1, -1, [], null, []);

    public IReadOnlyList<long> EntryIds { get; }
    public int SelectedIndex { get; }
    public int AnchorIndex { get; }
    public IReadOnlyList<int> SelectedIndexes { get; }
    public object? SelectedItem { get; }
    public IReadOnlyList<object?> SelectedItems { get; }

    public ListViewSelectionSnapshot(
        IReadOnlyList<long> entryIds,
        int selectedIndex,
        int anchorIndex,
        IReadOnlyList<int> selectedIndexes,
        object? selectedItem,
        IReadOnlyList<object?> selectedItems)
    {
        EntryIds        = entryIds;
        SelectedIndex   = selectedIndex;
        AnchorIndex     = anchorIndex;
        SelectedIndexes = selectedIndexes;
        SelectedItem    = selectedItem;
        SelectedItems   = selectedItems;
    }
}

internal sealed class ListViewSelectionChange
{
    public ListViewSelectionSnapshot OldState { get; }
    public ListViewSelectionSnapshot NewState { get; }
    public IReadOnlyList<int> DeselectedIndexes { get; }
    public IReadOnlyList<object?> DeselectedItems { get; }
    public IReadOnlyList<int> SelectedIndexes { get; }
    public IReadOnlyList<object?> SelectedItems { get; }
    public bool HasBusinessSelectionChange { get; }

    public ListViewSelectionChange(
        ListViewSelectionSnapshot oldState,
        ListViewSelectionSnapshot newState,
        IReadOnlyList<int> deselectedIndexes,
        IReadOnlyList<object?> deselectedItems,
        IReadOnlyList<int> selectedIndexes,
        IReadOnlyList<object?> selectedItems,
        bool hasBusinessSelectionChange)
    {
        OldState                   = oldState;
        NewState                   = newState;
        DeselectedIndexes          = deselectedIndexes;
        DeselectedItems            = deselectedItems;
        SelectedIndexes            = selectedIndexes;
        SelectedItems              = selectedItems;
        HasBusinessSelectionChange = hasBusinessSelectionChange;
    }
}
