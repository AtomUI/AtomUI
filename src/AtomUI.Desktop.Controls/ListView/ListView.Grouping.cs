using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using AtomUI.Controls.Data;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    private HashSet<object>? _collapsedGroupKeys;
    private GroupPresentation? _groupPresentation;

    #region 内部协作接口

    internal void ToggleGroup(GroupHeaderItem header)
    {
        if (_collectionView is not ListCollectionView view || _groupPresentation is not { } presentation ||
            _collapsedGroupKeys is not { } collapsed ||
            header.DataContext is not GroupListItemData { GroupKey: { } key, IsGroupItem: true })
        {
            return;
        }

        if (!collapsed.Add(key))
        {
            collapsed.Remove(key);
        }
        header.IsGroupExpanded = !collapsed.Contains(key);
        if (!presentation.ApplyGroup(view, key, header.IsGroupExpanded))
        {
            presentation.Rebuild(view, collapsed);
        }
        UpdateContainerSelection();
    }

    #endregion

    private void ConfigureGroupPresentation()
    {
        if (IsGroupEnabled && IsGroupExpansionEnabled && _collectionView is ListCollectionView)
        {
            _collapsedGroupKeys ??= [];
            _groupPresentation ??= new GroupPresentation();
            RefreshGroupPresentation();
        }
        else
        {
            ClearGroupPresentation();
        }

        var source = (IEnumerable?)_groupPresentation ?? _collectionView;
        if (!ReferenceEquals(ItemsSource, source))
        {
            SetPresentationItemsSource(source);
        }
    }

    private void ClearGroupPresentation()
    {
        _collapsedGroupKeys = null;
        _groupPresentation = null;
    }

    private void RefreshGroupPresentation()
    {
        if (_groupPresentation is not { } presentation ||
            _collapsedGroupKeys is not { } collapsed || _collectionView is not ListCollectionView view)
        {
            return;
        }

        presentation.Rebuild(view, collapsed);
    }

    private void PrepareGroupHeader(GroupHeaderItem header, GroupListItemData? item)
    {
        var key = item?.GroupKey;
        header.IsGroupExpanded = key is null || _collapsedGroupKeys?.Contains(key) != true;
        header.IsExpandable = _groupPresentation is not null && key is not null;
    }

    private bool TryGetPresentationNode(int index, out ListCollectionViewNode? node)
    {
        node = null;
        if (_groupPresentation is { } presentation)
        {
            if ((uint)index >= (uint)presentation.ViewIndexes.Count)
            {
                return false;
            }
            index = presentation.ViewIndexes[index];
        }

        return _entryView?.TryGetViewNode(index, out node) == true;
    }

    /// <summary>
    /// Publishes the current page's visible rows while the collection view remains the data and selection owner.
    /// Toggling a contiguous group sends one indexed notification and leaves its header container in place.
    /// </summary>
    private sealed class GroupPresentation : ReadOnlyCollection<object?>, INotifyCollectionChanged, INotifyPropertyChanged
    {
        private readonly List<object?> _rows;

        internal GroupPresentation() : this([]) { }

        private GroupPresentation(List<object?> rows) : base(rows)
        {
            _rows = rows;
        }

        public event NotifyCollectionChangedEventHandler? CollectionChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        internal List<int> ViewIndexes { get; } = [];
        private readonly Dictionary<object, (int Start, int Count)> _ranges = [];
        private readonly Dictionary<long, List<int>> _otherOccurrences = [];

        internal bool TryGetVisibleIndex(ListCollectionView view, long entryId, out int index)
        {
            if (view.TryGetViewIndex(entryId, out var first))
            {
                index = ViewIndexes.BinarySearch(first);
                if (index >= 0)
                {
                    return true;
                }
                if (_otherOccurrences.TryGetValue(entryId, out var others))
                {
                    foreach (var occurrence in others)
                    {
                        index = ViewIndexes.BinarySearch(occurrence);
                        if (index >= 0)
                        {
                            return true;
                        }
                    }
                }
            }
            index = -1;
            return false;
        }

        internal void Rebuild(ListCollectionView view, HashSet<object> collapsed)
        {
            _ranges.Clear();
            _otherOccurrences.Clear();
            ViewIndexes.Clear();
            var count = view.Count;
            var values = new List<object?>(count);
            var visible = true;
            object? key = null;
            var start = 0;
            for (var index = 0; index < count; index++)
            {
                view.TryGetViewNode(index, out var node);
                var item = node?.Item ?? view.GetItemAt(index);
                if (item is GroupListItemData { IsGroupItem: true } header)
                {
                    RecordRange(key, start, index);
                    key = header.GroupKey;
                    start = index + 1;
                    visible = key is null || !collapsed.Contains(key);
                }
                else if (node?.Entry is { } draft && ReferenceEquals(draft, view.GroupedDraftEntry))
                {
                    RecordRange(key, start, index);
                    key = null;
                    visible = true;
                }
                else if (node?.Entry is { } entry && view.TryGetViewIndex(entry.Id, out var first) && first != index)
                {
                    if (!_otherOccurrences.TryGetValue(entry.Id, out var others))
                    {
                        _otherOccurrences.Add(entry.Id, others = []);
                    }
                    others.Add(index);
                }
                if (visible || item is GroupListItemData { IsGroupItem: true })
                {
                    ViewIndexes.Add(index);
                    values.Add(item);
                }
            }
            RecordRange(key, start, count);
            Apply(values);
        }

        private void RecordRange(object? key, int start, int end)
        {
            if (key is not null && !_ranges.TryAdd(key, (start, end - start)))
            {
                // Equal keys can occur under different parents. Publish all disjoint intervals together.
                _ranges[key] = (0, -1);
            }
        }

        internal bool ApplyGroup(ListCollectionView view, object key, bool expanded)
        {
            if (!_ranges.TryGetValue(key, out var range) || range.Count < 0)
            {
                return false;
            }
            if (range.Count == 0)
            {
                return true;
            }
            var index = ViewIndexes.BinarySearch(range.Start - 1) + 1;
            var changed = new object?[range.Count];
            if (expanded)
            {
                var indexes = new int[range.Count];
                for (var offset = 0; offset < range.Count; offset++)
                {
                    indexes[offset] = range.Start + offset;
                    view.TryGetViewNode(indexes[offset], out var node);
                    changed[offset] = node?.Item ?? view.GetItemAt(indexes[offset]);
                }
                ViewIndexes.InsertRange(index, indexes);
                _rows.InsertRange(index, changed);
            }
            else
            {
                _rows.CopyTo(index, changed, 0, range.Count);
                ViewIndexes.RemoveRange(index, range.Count);
                _rows.RemoveRange(index, range.Count);
            }
            PublishChange(new NotifyCollectionChangedEventArgs(
                expanded ? NotifyCollectionChangedAction.Add : NotifyCollectionChangedAction.Remove, changed, index), true);
            return true;
        }

        private void Apply(List<object?> values)
        {
            var before = Count;
            var after = values.Count;
            var prefix = 0;
            while (prefix < before && prefix < after && ReferenceEquals(Items[prefix], values[prefix]))
            {
                prefix++;
            }
            if (prefix == before && prefix == after)
            {
                return;
            }

            var suffix = 0;
            while (suffix < before - prefix && suffix < after - prefix &&
                   ReferenceEquals(Items[before - suffix - 1], values[after - suffix - 1]))
            {
                suffix++;
            }

            var removed = before - prefix - suffix;
            var added = after - prefix - suffix;
            var change = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
            if (removed == 0)
            {
                change = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add,
                    values.GetRange(prefix, added), prefix);
            }
            else if (added == 0)
            {
                change = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove,
                    _rows.GetRange(prefix, removed), prefix);
            }

            _rows.Clear();
            _rows.AddRange(values);
            PublishChange(change, before != after);
        }

        private void PublishChange(NotifyCollectionChangedEventArgs change, bool countChanged)
        {
            if (countChanged)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            CollectionChanged?.Invoke(this, change);
        }
    }
}
