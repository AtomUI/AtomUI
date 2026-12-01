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
    private int[] _presentationViewIndexes = [];

    #region 内部协作接口

    internal void ToggleGroup(GroupHeaderItem header)
    {
        if (_collapsedGroupKeys is not { } collapsed ||
            header.DataContext is not GroupListItemData { GroupKey: { } key, IsGroupItem: true })
        {
            return;
        }

        if (!collapsed.Add(key))
        {
            collapsed.Remove(key);
        }
        header.IsGroupExpanded = !collapsed.Contains(key);
        RefreshGroupPresentation();
        OnProjectionCommitted(this, EventArgs.Empty);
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

        var source = (IEnumerable?)_groupPresentation?.View ?? _collectionView;
        if (!ReferenceEquals(ItemsSource, source))
        {
            SetPresentationItemsSource(source);
        }
    }

    private void ClearGroupPresentation()
    {
        _collapsedGroupKeys = null;
        _groupPresentation = null;
        _presentationViewIndexes = [];
    }

    private void RefreshGroupPresentation()
    {
        if (_groupPresentation is not { } presentation ||
            _collapsedGroupKeys is not { } collapsed || _collectionView is not ListCollectionView view)
        {
            return;
        }

        var count = view.Count;
        var indexes = new List<int>(count);
        var items = new List<object?>(count);
        presentation.IndexByEntryId.Clear();
        var showGroupItems = true;
        for (var index = 0; index < count; index++)
        {
            var item = view.GetItemAt(index);
            if (item is GroupListItemData { IsGroupItem: true } group)
            {
                showGroupItems = group.GroupKey is null || !collapsed.Contains(group.GroupKey);
            }
            else if (!showGroupItems)
            {
                continue;
            }

            if (view.TryGetViewNode(index, out var node) && node?.Entry is { } entry)
            {
                presentation.IndexByEntryId.TryAdd(entry.Id, items.Count);
            }
            indexes.Add(index);
            items.Add(item);
        }

        _presentationViewIndexes = indexes.ToArray();
        presentation.Apply(items);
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
        if (_groupPresentation is not null)
        {
            if ((uint)index >= (uint)_presentationViewIndexes.Length)
            {
                return false;
            }
            index = _presentationViewIndexes[index];
        }

        return _entryView?.TryGetViewNode(index, out node) == true;
    }

    /// <summary>
    /// Publishes the current page's visible rows while the collection view remains the data and selection owner.
    /// A single group expansion or collapse sends one indexed notification and leaves the header container in place.
    /// </summary>
    private sealed class GroupPresentation : ObservableCollection<object?>
    {
        internal GroupPresentation()
        {
            View = new ReadOnlyObservableCollection<object?>(this);
        }

        internal ReadOnlyObservableCollection<object?> View { get; }

        internal Dictionary<long, int> IndexByEntryId { get; } = new();

        internal void Apply(List<object?> values)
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
                    Items.Skip(prefix).Take(removed).ToArray(), prefix);
            }

            Items.Clear();
            foreach (var value in values)
            {
                Items.Add(value);
            }
            if (before != after)
            {
                OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
            }
            OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            OnCollectionChanged(change);
        }
    }
}
