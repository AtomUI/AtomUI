using System.Collections;
using System.Collections.Specialized;

namespace AtomUI.Controls.Data;

internal sealed partial class ListCollectionView
{
    private sealed class WeakCollectionChangedForwarder : IDisposable
    {
        private readonly WeakReference<ListCollectionView> _weakView;
        private INotifyCollectionChanged? _source;
        private readonly Action<ListCollectionView, NotifyCollectionChangedEventArgs> _onChange;

        public WeakCollectionChangedForwarder(ListCollectionView view, INotifyCollectionChanged source,
                                              Action<ListCollectionView, NotifyCollectionChangedEventArgs> onChange)
        {
            _onChange = onChange;
            _weakView = new WeakReference<ListCollectionView>(view);
            _source   = source;
            source.CollectionChanged += OnCollectionChanged;
        }

        internal bool Observes(INotifyCollectionChanged source) => ReferenceEquals(_source, source);

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
        {
            if (_source is null)
            {
                return;
            }
            if (_weakView.TryGetTarget(out var view))
            {
                _onChange(view, args);
            }
            else
            {
                // The view has been GC'd — self-unsubscribe to release the forwarder too.
                Dispose();
            }
        }

        public void Dispose()
        {
            if (_source != null)
            {
                _source.CollectionChanged -= OnCollectionChanged;
                _source = null;
            }
        }
    }

    private ListCollectionEntryStore? _pendingStore;
    private ListCollectionEntryChangeSet? _pendingChange;
    private bool _writingSource;
    private NotifyCollectionChangedEventArgs? _sourceEdit;

    private List<WeakCollectionChangedForwarder>? _conditionSubscriptions;

    private void ObserveConditions()
    {
        if (_conditionSubscriptions is not null)
        {
            foreach (var subscription in _conditionSubscriptions)
            {
                subscription.Dispose();
            }
            _conditionSubscriptions.Clear();
        }
        if (_filters is not { Count: > 0 })
        {
            return;
        }
        _conditionSubscriptions ??= [];
        foreach (var filter in _filters)
        {
            var conditions = filter.FilterConditions;
            if (_conditionSubscriptions.Exists(x => x.Observes(conditions)))
            {
                continue;
            }
            _conditionSubscriptions.Add(new WeakCollectionChangedForwarder(this, conditions,
                static (view, _) =>
                {
                    view.VerifyConfigurationChange();
                    view.Configure(nameof(FilterDescriptions), firstPage: true);
                }));
        }
    }

    private void SubscribeSource()
    {
        if (SourceCollection is INotifyCollectionChanged source)
        {
            _sourceSubscription = new WeakCollectionChangedForwarder(this, source,
                static (view, change) => view.ProcessCollectionChanged(change));
        }
    }

    internal void SuspendSourceTracking()
    {
        if (!_suspended && !_disposed)
        {
            _sourceSubscription?.Dispose();
            _sourceSubscription = null;
            _suspended = true;
        }
    }

    internal bool TryResumeSourceTracking()
    {
        if (!_suspended || _disposed)
        {
            return false;
        }
        _suspended = false;
        SubscribeSource();
        try
        {
            ProcessCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            return true;
        }
        catch
        {
            SuspendSourceTracking();
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        SuspendSourceTracking();
        _disposed = true;
        _version++;
        SourceCollection = Array.Empty<object>();
        _filter = null;
        _effectiveFilter = null;
        _groupSelector = null;
        _descriptor = null;
        _filters?.Attach(null);
        _sorts?.Attach(null);
        _groups?.Attach(null);
        _filters = null;
        ObserveConditions();
        _sorts = null;
        _groups = null;
        _rules?.Dispose();
        _rules = null;
        _pendingStore = null;
        _pendingChange = null;
        _draft = null;
        _store = new ListCollectionEntryStore();
        _projection = new Projection(_store.Entries, null, null, 0, -1);
        CollectionChanged = null;
        PropertyChanged = null;
        PageChanged = null;
        PageChanging = null;
        EntryChangePrepared = null;
        EntryChangeCommitted = null;
        ProjectionCommitted = null;
    }

    private void ProcessCollectionChanged(NotifyCollectionChangedEventArgs args)
    {
        if (_suspended || _disposed)
        {
            return;
        }
        if (_writingSource)
        {
            if (_sourceEdit is not null)
            {
                _sourceInvalid = true;
            }
            _sourceEdit = args;
            return;
        }
        if (_updating)
        {
            _sourceInvalid = true;
            throw new InvalidOperationException("The source changed during a view update. Refresh the view.");
        }
        if (_sourceInvalid)
        {
            Invalidate();
            return;
        }

        // A plain list is the ordered projection itself. Its indexed mutations need neither a copy
        // nor a second identity map. Capture scalar counts before editing this shared sequence.
        if (_deferLevel == 0 && !_dirty && !IsAddingNew && _projection.IsSourceOrder && PageSize == 0 &&
            args.Action != NotifyCollectionChangedAction.Reset)
        {
            var before = Counts();
            var change = Apply(_store, args);
            _updating = true;
            try
            {
                Publish(before, change, args);
            }
            finally
            {
                _updating = false;
            }
            return;
        }
        QueueChange(args);
    }

    private void QueueChange(NotifyCollectionChangedEventArgs args)
    {
        var next = _pendingStore ?? _store;
        ListCollectionEntryChangeSet change;
        if (args.Action == NotifyCollectionChangedAction.Reset)
        {
            next = next.Reload(SourceCollection);
            change = next.DescribeReset(_store, true);
        }
        else
        {
            if (_pendingStore is null)
            {
                next = _store.Fork();
            }
            change = Apply(next, args);
        }
        _pendingStore = next;
        _pendingChange = _pendingChange is null ? change :
            next.DescribeReset(_store, _pendingChange.StartsNewLifecycle || change.StartsNewLifecycle);
        Invalidate();
    }

    private static ListCollectionEntryChangeSet Apply(ListCollectionEntryStore store, NotifyCollectionChangedEventArgs args)
    {
        return args.Action switch
        {
            NotifyCollectionChangedAction.Add when args.NewItems is not null && args.NewStartingIndex >= 0
                => store.Add(args.NewStartingIndex, args.NewItems),
            NotifyCollectionChangedAction.Remove when args.OldItems is not null && args.OldStartingIndex >= 0
                => store.Remove(args.OldStartingIndex, args.OldItems.Count),
            NotifyCollectionChangedAction.Move when args.OldItems is not null && args.NewStartingIndex >= 0 && args.OldStartingIndex >= 0
                => store.Move(args.OldStartingIndex, args.NewStartingIndex, args.OldItems.Count),
            NotifyCollectionChangedAction.Replace when args.OldItems is not null && args.NewItems is not null &&
                                                        args.NewStartingIndex == args.OldStartingIndex && args.OldStartingIndex >= 0
                => store.Replace(args.OldStartingIndex, args.OldItems, args.NewItems),
            _ => throw new InvalidOperationException($"An indexed collection notification is required for {args.Action}.")
        };
    }
}
