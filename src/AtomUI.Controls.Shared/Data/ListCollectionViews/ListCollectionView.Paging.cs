using System.Collections;
using Avalonia.Collections;

namespace AtomUI.Controls.Data;

internal sealed partial class ListCollectionView
{
    // Plain pages share the ordered sequence. Only groups and a draft pinned outside its
    // natural page need a separate row buffer.
    private sealed class Projection
    {
        internal IReadOnlyList<ListCollectionEntry> Ordered { get; }
        internal ListCollectionViewGroupRoot? Grouping { get; }
        internal IReadOnlyList<ListCollectionEntry> Logical => Grouping?.Logical ?? Ordered;
        internal IAvaloniaReadOnlyList<object>? Groups { get; }
        internal int Offset { get; }
        internal int PageIndex { get; }
        internal int PageCount { get; }
        internal int MembershipCount => Grouping is null ? Ordered.Count : Grouping.Members.Count + (_draft is null ? 0 : 1);
        internal int Count => _nodes?.Count ?? (_size == 0 ? Ordered.Count : Math.Min(_size, Ordered.Count - Offset));
        internal Dictionary<long, int>? Indexes { get; }
        internal Dictionary<long, List<int>>? OtherIndexes { get; private set; }
        internal bool IsSourceOrder => Indexes is null;
        private readonly List<ListCollectionViewNode>? _nodes;
        private readonly ListCollectionEntry? _draft;
        private readonly int _size;

        internal Projection(IReadOnlyList<ListCollectionEntry> ordered, ListCollectionViewGroupRoot? grouping,
                            ListCollectionEntry? draft, int size, int requestedPage, bool sourceOrder = true)
        {
            Ordered = ordered;
            Grouping = grouping;
            _draft = draft;
            _size = size;
            PageCount = size == 0 || MembershipCount == 0 ? 0 : (MembershipCount - 1) / size + 1;
            PageIndex = PageCount == 0 ? -1 : Math.Clamp(requestedPage, 0, PageCount - 1);
            Offset = Math.Max(0, PageIndex) * size;
            var length = size == 0 ? MembershipCount : Math.Min(size, MembershipCount - Offset);
            if (!sourceOrder || grouping is not null || draft is not null)
            {
                Indexes = new Dictionary<long, int>(length);
            }
            if (grouping is not null || draft is not null)
            {
                _nodes = new List<ListCollectionViewNode>(length);
                var end = Offset + length - (draft is null ? 0 : 1);
                if (grouping is not null)
                {
                    var groups = new AvaloniaList<object>();
                    AppendSubgroups(grouping.Root, groups, end);
                    Groups = groups;
                }
                else
                {
                    for (var i = Offset; i < end; i++)
                    {
                        AddRecord(ordered[i]);
                    }
                }
                if (draft is not null)
                {
                    AddRecord(draft);
                }
            }
            else if (Indexes is not null)
            {
                for (var i = 0; i < length; i++)
                {
                    Indexes.Add(ordered[Offset + i].Id, i);
                }
            }
        }

        private void AppendSubgroups(ListCollectionViewGroupInternal parent, AvaloniaList<object> result, int end)
        {
            for (var i = parent.FirstChildAt(Offset); i < parent.Items.Count; i++)
            {
                var group = (ListCollectionViewGroupInternal)parent.Items[i];
                if (group.Start >= end && i >= parent.Rule!.GroupKeys.Count)
                {
                    break;
                }
                var start = Math.Max(group.Start, Offset);
                var limit = Math.Min(group.Start + group.ItemCount, end);
                if (limit <= start)
                {
                    if (i < parent.Rule!.GroupKeys.Count)
                    {
                        result.Add(new ListCollectionViewGroupInternal(group.Key, group.Path)
                        {
                            IsBottomLevel = group.IsBottomLevel
                        });
                    }
                    continue;
                }

                var key = group.IsBottomLevel && group.Path!.Depth == 1 && parent.Rule!.GroupKeys.Count == 0
                    ? Grouping!.Members[start].Key : group.Key;
                var header = new GroupListItemData
                {
                    Content = key.ToString(),
                    GroupKey = key,
                    Path = group.Path,
                    IsGroupItem = true
                };
                _nodes!.Add(ListCollectionViewNode.ForGroupHeader(header));
                var pageGroup = new ListCollectionViewGroupInternal(key, group.Path)
                {
                    ItemCount = limit - start,
                    IsBottomLevel = group.IsBottomLevel
                };
                result.Add(pageGroup);
                if (group.IsBottomLevel)
                {
                    for (var index = start; index < limit; index++)
                    {
                        var entry = Grouping!.Members[index].Entry;
                        pageGroup.Children.Add(entry.Item!);
                        AddRecord(entry);
                    }
                }
                else
                {
                    AppendSubgroups(group, pageGroup.Children, limit);
                }
                header.EndIndex = _nodes.Count;
            }
        }

        private void AddRecord(ListCollectionEntry entry)
        {
            var index = _nodes!.Count;
            _nodes.Add(entry.Node);
            if (!Indexes!.TryAdd(entry.Id, index))
            {
                OtherIndexes ??= [];
                if (!OtherIndexes.TryGetValue(entry.Id, out var others))
                {
                    others = [];
                    OtherIndexes.Add(entry.Id, others);
                }
                others.Add(index);
            }
        }

        internal ListCollectionViewNode NodeAt(int index) => _nodes?[index] ?? Ordered[Offset + index].Node;
        internal ListCollectionEntry? EntryAt(int index) => _nodes is null ? Ordered[Offset + index] : _nodes[index].Entry;
        internal object? ItemAt(int index) => _nodes is null ? Ordered[Offset + index].Item : _nodes[index].Item;
    }

    public object? GetItemAt(int index)
    {
        if ((uint)index >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return _projection.ItemAt(index);
    }

    public int IndexOf(object? item)
    {
        var count = Count;
        for (var i = 0; i < count; i++)
        {
            if (Equals(item, _projection.ItemAt(i)))
            {
                return i;
            }
        }
        return -1;
    }

    public bool Contains(object? item) => IndexOf(item) >= 0;

    public int? PageIndexOf(object? item)
    {
        VerifyReadable();
        if (PageSize == 0)
        {
            return null;
        }
        if (_draft is not null && ReferenceEquals(item, _draft.Item))
        {
            return PageIndex;
        }
        var members = _projection.Grouping?.Members;
        var length = members?.Count ?? _projection.Ordered.Count;
        for (var i = 0; i < length; i++)
        {
            var entry = members is null ? _projection.Ordered[i] : members[i].Entry;
            if (Equals(item, entry.Item))
            {
                return i / PageSize;
            }
        }
        return null;
    }

    public IEnumerator GetEnumerator()
    {
        VerifyReadable();
        return Enumerate(_version);
    }

    private IEnumerator Enumerate(int version)
    {
        for (var index = 0; ; index++)
        {
            if (version != _version)
            {
                throw new InvalidOperationException("The view changed during enumeration.");
            }
            if (index >= _projection.Count)
            {
                yield break;
            }
            yield return _projection.ItemAt(index);
        }
    }

    void ICollection.CopyTo(Array array, int index)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        var count = Count;
        if (array.Rank != 1 || array.GetLowerBound(0) != 0 || array.Length - index < count)
        {
            throw new ArgumentException("The destination must have room for the current page.", nameof(array));
        }
        for (var i = 0; i < count; i++)
        {
            array.SetValue(_projection.ItemAt(i), index + i);
        }
    }

    public bool MoveToFirstPage() => MoveToPage(0);
    public bool MoveToLastPage() => MoveToPage(PageCount - 1);
    public bool MoveToNextPage() => MoveToPage(PageIndex + 1);
    public bool MoveToPreviousPage() => MoveToPage(PageIndex - 1);

    public bool MoveToPage(int pageIndex)
    {
        VerifyWrite();
        if (pageIndex < 0)
        {
            return false;
        }
        if (_deferLevel > 0)
        {
            _requestedPage = pageIndex;
            return false;
        }
        if (pageIndex >= PageCount || pageIndex == PageIndex)
        {
            return false;
        }
        var before = PageIndex;
        _requestedPage = pageIndex;
        CommitPending();
        return PageIndex != before;
    }
}
