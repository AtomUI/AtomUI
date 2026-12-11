using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.ExceptionServices;

namespace AtomUI.Controls.Data;

internal sealed partial class ListCollectionView
{
    private List<string>? _changedProperties;
    private bool _editChanged;

    private readonly record struct ViewCounts(int Source, int Filtered, int Total, int Rows, int Page, int Pages, int Depth);

    private ViewCounts Counts() => new(SourceCount, FilteredCount, TotalItemCount, _projection.Count, PageIndex, PageCount, GroupingDepth);

    private void Configure(string property, bool firstPage = false)
    {
        _changedProperties ??= [];
        if (!_changedProperties.Contains(property))
        {
            _changedProperties.Add(property);
        }
        if (firstPage)
        {
            _requestedPage = 0;
        }
        Invalidate();
    }

    private void Invalidate()
    {
        _dirty = true;
        if (_deferLevel == 0)
        {
            CommitPending();
        }
    }

    private void CommitPending()
    {
        VerifyWrite();
        _updating = true;
        try
        {
            var before = Counts();
            var store = _pendingStore ?? _store;
            var change = _pendingChange;
            if (_sourceInvalid || (_explicitRefresh && SourceCollection is not INotifyCollectionChanged))
            {
                var read = store.Reload(SourceCollection);
                if (_sourceInvalid || !store.SameSlots(read))
                {
                    store = read;
                    change = store.DescribeReset(_store, true);
                }
                _sourceInvalid = false;
            }

            var size = _requestedSize ?? PageSize;
            var page = _requestedPage ?? PageIndex;
            if (page >= 0 && page != PageIndex && size > 0)
            {
                var changing = new PageChangingEventArgs(page);
                try
                {
                    PageChanging?.Invoke(this, changing);
                }
                catch
                {
                    _requestedPage = null;
                    throw;
                }
                if (changing.Cancel || IsAddingNew)
                {
                    page = PageIndex;
                    _requestedPage = null;
                    if (!_dirty)
                    {
                        if (!changing.Cancel)
                        {
                            PageChanged?.Invoke(this, EventArgs.Empty);
                        }
                        return;
                    }
                }
                else
                {
                    IsPageChanging = true;
                    Notify(nameof(IsPageChanging));
                }
            }

            // Build everything that can invoke user code before publishing any new identities.
            var draft = _draft;
            if (draft is not null && !store.TryGetSourceIndex(draft.Id, out _))
            {
                draft = null;
                _editChanged = true;
            }
            var incremental = change is { Action: not NotifyCollectionChangedAction.Reset } &&
                              !_explicitRefresh && !_editChanged &&
                              _changedProperties is not { Count: > 0 } && draft is null;
            var ordered = _dirty ? BuildOrder(store, change, draft, incremental) : _projection.Ordered;
            var grouping = _projection.Grouping;
            if (_dirty)
            {
                var reuseGroups = incremental && change!.Action != NotifyCollectionChangedAction.Replace;
                var tailAppend = reuseGroups && change!.Action == NotifyCollectionChangedAction.Add &&
                                 change.NewStartingIndex == SourceCount && _sorts is not { Count: > 0 };
                grouping = _groups is { Count: > 0 }
                    ? new ListCollectionViewGroupRoot(_groups, _groupSelector, Culture, _groupOrdered, ordered, draft,
                        reuseGroups ? grouping : null, tailAppend)
                    : null;
            }
            var next = new Projection(ordered, grouping, draft, size, page, ReferenceEquals(ordered, store.Entries));
            var notification = Difference(next, change);
            if (_sourceInvalid)
            {
                throw new InvalidOperationException("The source changed while evaluating view rules.");
            }
            if (_dirty)
            {
                ObserveRules(grouping);
                if (_changedProperties?.Contains(nameof(FilterDescriptions)) == true)
                {
                    ObserveConditions();
                }
            }
            _store = store;
            _draft = draft;
            _projection = next;
            _pageSize = size;
            _pendingStore = null;
            _pendingChange = null;
            _requestedPage = null;
            _requestedSize = null;
            _dirty = false;
            _explicitRefresh = false;
            Publish(before, change, notification);
        }
        finally
        {
            _updating = false;
            if (IsPageChanging)
            {
                IsPageChanging = false;
                Notify(nameof(IsPageChanging));
            }
        }
    }

    private NotifyCollectionChangedEventArgs? Difference(Projection next, ListCollectionEntryChangeSet? change)
    {
        if (_explicitRefresh || _changedProperties is { Count: > 0 } || change?.StartsNewLifecycle == true ||
            next.PageIndex != PageIndex || _editChanged)
        {
            return new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
        }
        var before = _projection.Count;
        var after = next.Count;
        var prefix = 0;
        while (prefix < before && prefix < after && SameRow(next, prefix, prefix))
        {
            prefix++;
        }
        if (prefix == before && prefix == after)
        {
            return null;
        }

        var suffix = 0;
        while (suffix < before - prefix && suffix < after - prefix &&
               SameRow(next, before - suffix - 1, after - suffix - 1))
        {
            suffix++;
        }
        var removed = before - prefix - suffix;
        var added = after - prefix - suffix;
        if (removed == 0)
        {
            return new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, Items(next, prefix, added), prefix);
        }
        if (added == 0)
        {
            return new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, Items(_projection, prefix, removed), prefix);
        }
        if (change is { Action: NotifyCollectionChangedAction.Move, NewEntries.Count: 1 } &&
            removed == added && !IsGrouping)
        {
            var entry = change.NewEntries[0];
            if (TryGetViewIndex(entry.Id, out var from) && next.Indexes?.TryGetValue(entry.Id, out var to) == true &&
                Math.Abs(from - to) + 1 == added)
            {
                return new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Move, entry.Item, to, from);
            }
        }
        if (removed == 1 && added == 1)
        {
            return new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, next.ItemAt(prefix),
                _projection.ItemAt(prefix), prefix);
        }
        return new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
    }

    private bool SameRow(Projection next, int oldIndex, int newIndex)
    {
        var entry = _projection.EntryAt(oldIndex);
        if (entry is not null)
        {
            return ReferenceEquals(entry, next.EntryAt(newIndex));
        }
        return _projection.ItemAt(oldIndex) is GroupListItemData oldHeader &&
               next.ItemAt(newIndex) is GroupListItemData header &&
               Equals(oldHeader.Path, header.Path) && Equals(oldHeader.Content, header.Content);
    }

    private static object?[] Items(Projection view, int start, int count)
    {
        var result = new object?[count];
        for (var i = 0; i < count; i++)
        {
            result[i] = view.ItemAt(start + i);
        }
        return result;
    }

    private void Publish(ViewCounts before, ListCollectionEntryChangeSet? change, NotifyCollectionChangedEventArgs? rows)
    {
        var changed = _changedProperties;
        _changedProperties = null;
        var edited = _editChanged;
        _editChanged = false;
        if (rows is not null)
        {
            _version++;
        }
        Exception? failure = null;
        try
        {
            if (change is not null)
            {
                if (EntryChangePrepared is { } prepared)
                {
                    Deliver(prepared, new ListCollectionEntryChangeEventArgs(change),
                        static (handler, owner, args) => handler(owner, args), ref failure);
                }
            }
            if (changed is not null)
            {
                foreach (var name in changed)
                {
                    Changed(name);
                }
            }
            if (edited)
            {
                Changed(nameof(CurrentAddItem));
                Changed(nameof(IsAddingNew));
                Changed(nameof(CanRemove));
            }
            if (before.Source != SourceCount)
            {
                Changed(nameof(SourceCount));
            }
            if (before.Filtered != FilteredCount)
            {
                Changed(nameof(FilteredCount));
            }
            if (before.Total != TotalItemCount)
            {
                Changed(nameof(TotalItemCount));
                if ((before.Total == 0) != IsEmpty)
                {
                    Changed(nameof(IsEmpty));
                }
            }
            if (before.Depth != GroupingDepth)
            {
                Changed(nameof(GroupingDepth));
                if ((before.Depth == 0) != (GroupingDepth == 0))
                {
                    Changed(nameof(IsGrouping));
                }
            }
            if ((before.Depth != 0 || IsGrouping) && rows is not null)
            {
                Changed(nameof(Groups));
            }
            if (before.Pages != PageCount)
            {
                Changed(nameof(PageCount));
            }
            if (IsPageChanging)
            {
                IsPageChanging = false;
                Changed(nameof(IsPageChanging));
            }
            if (before.Page != PageIndex)
            {
                Changed(nameof(PageIndex));
                Deliver(PageChanged, EventArgs.Empty, static (handler, owner, args) => handler(owner, args), ref failure);
            }
            if (before.Rows != Count)
            {
                Changed(nameof(Count));
            }
            if (rows is not null)
            {
                Deliver(CollectionChanged, rows, static (handler, owner, args) => handler(owner, args), ref failure);
            }
            Deliver(ProjectionCommitted, EventArgs.Empty, static (handler, owner, args) => handler(owner, args), ref failure);
        }
        finally
        {
            if (change is not null)
            {
                Deliver(EntryChangeCommitted, EventArgs.Empty, static (handler, owner, args) => handler(owner, args), ref failure);
            }
        }
        if (failure is not null)
        {
            ExceptionDispatchInfo.Throw(failure);
        }

        void Changed(string property)
        {
            if (PropertyChanged is { } changedHandlers)
            {
                Deliver(changedHandlers, new PropertyChangedEventArgs(property),
                    static (handler, owner, args) => handler(owner, args), ref failure);
            }
        }
    }

    // All observers of a committed generation must be brought up to date, including the selection
    // bridge of another ListView. Propagate the first failure once the transaction has closed.
    private void Deliver<THandler, TArgs>(THandler? handlers, TArgs args, Action<THandler, ListCollectionView, TArgs> invoke,
                                         ref Exception? failure) where THandler : Delegate
    {
        if (handlers is null)
        {
            return;
        }
        foreach (THandler handler in handlers.GetInvocationList())
        {
            try
            {
                invoke(handler, this, args);
            }
            catch (Exception error)
            {
                failure ??= error;
            }
        }
    }

    private void Notify(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
