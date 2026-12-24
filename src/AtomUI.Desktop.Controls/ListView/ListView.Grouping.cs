using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using AtomUI.Controls.Data;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    private HashSet<ListGroupPath>? _collapsedGroupKeys;
    private GroupPresentation? _groupPresentation;

    #region 内部协作接口

    internal void ToggleGroup(GroupHeaderItem header)
    {
        if (_collectionView is not ListCollectionView view || _groupPresentation is not { } presentation ||
            _collapsedGroupKeys is not { } collapsed ||
            header.DataContext is not GroupListItemData { Path: { } key, IsGroupItem: true })
        {
            return;
        }

        GroupHeaderItem? rowHeader = null;
        if (ReferenceEquals(_stickyHost?.Child, header))
        {
            ScrollToGroupCore(key.Key, key, out rowHeader);
        }
        if (!collapsed.Add(key))
        {
            collapsed.Remove(key);
        }
        var expanded = !collapsed.Contains(key);
        header.IsGroupExpanded = expanded;
        // A sticky toggle reveals the original header before its children change.
        // The row survives the indexed update, so container preparation will not refresh its arrow.
        if (rowHeader is not null)
        {
            rowHeader.IsGroupExpanded = expanded;
        }
        if (!presentation.ApplyGroup(view, key, collapsed))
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
            SetCurrentValue(ItemsSourceProperty, source);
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
        var key = item?.Path;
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
        private readonly Dictionary<ListGroupPath, (int Start, int End)> _ranges = [];

        internal bool TryGetVisibleIndex(ListCollectionView view, long entryId, out int index)
        {
            foreach (var position in view.GetViewIndexes(entryId))
            {
                index = ViewIndexes.BinarySearch(position);
                if (index >= 0)
                {
                    return true;
                }
            }
            index = -1;
            return false;
        }

        internal void Rebuild(ListCollectionView view, HashSet<ListGroupPath> collapsed)
        {
            _ranges.Clear();
            ViewIndexes.Clear();
            var rows = new List<object?>(view.Count);
            Collect(view, 0, view.Count, collapsed, ViewIndexes, rows);
            Apply(rows);
        }

        private void Collect(ListCollectionView view, int start, int end, HashSet<ListGroupPath> collapsed,
                             List<int> indexes, List<object?> rows)
        {
            for (var index = start; index < end; index++)
            {
                var item = view.GetItemAt(index);
                indexes.Add(index);
                rows.Add(item);
                if (item is GroupListItemData { Path: { } path } header)
                {
                    _ranges[path] = (index + 1, header.EndIndex);
                    if (collapsed.Contains(path))
                    {
                        index = header.EndIndex - 1;
                    }
                }
            }
        }

        internal bool ApplyGroup(ListCollectionView view, ListGroupPath key, HashSet<ListGroupPath> collapsed)
        {
            if (!_ranges.TryGetValue(key, out var range))
            {
                return false;
            }
            var header = ViewIndexes.BinarySearch(range.Start - 1);
            if (header < 0)
            {
                return false;
            }
            var index = header + 1;
            var expanded = !collapsed.Contains(key);
            List<object?> changed;
            if (expanded)
            {
                var indexes = new List<int>(range.End - range.Start);
                changed = new List<object?>(indexes.Capacity);
                Collect(view, range.Start, range.End, collapsed, indexes, changed);
                ViewIndexes.InsertRange(index, indexes);
                _rows.InsertRange(index, changed);
            }
            else
            {
                var end = ViewIndexes.BinarySearch(range.End);
                var length = (end < 0 ? ~end : end) - index;
                changed = _rows.GetRange(index, length);
                ViewIndexes.RemoveRange(index, length);
                _rows.RemoveRange(index, length);
            }
            if (changed.Count != 0)
            {
                PublishChange(new NotifyCollectionChangedEventArgs(
                    expanded ? NotifyCollectionChangedAction.Add : NotifyCollectionChangedAction.Remove, changed, index), true);
            }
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
