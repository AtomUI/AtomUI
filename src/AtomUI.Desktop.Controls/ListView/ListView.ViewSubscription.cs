using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using AtomUI.Controls.Data;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    // A view exposed through ItemsSource can be displayed by several lists, including lists currently off
    // screen. Share its source subscription until the last list leaves, without rooting any of those lists.
    private sealed class ViewSubscription
    {
        private static readonly ConditionalWeakTable<IListCollectionView, ViewSubscription> Subscriptions = new();

        private readonly IListCollectionView _view;
        private WeakReference<ListView>[] _owners = [];
        private bool _ownsSource;

        private ViewSubscription(IListCollectionView view)
        {
            _view = view;
            view.CollectionChanged += CollectionChanged;
            view.PropertyChanged += PropertyChanged;
            view.PageChanged += PageChanged;
            if (view is IListCollectionEntryView entries)
            {
                entries.EntryChangePrepared += EntryChangePrepared;
                entries.EntryChangeCommitted += EntryChangeCommitted;
                entries.ProjectionCommitted += ProjectionCommitted;
            }
        }

        internal static ViewSubscription Attach(ListView owner, IListCollectionView view, bool ownsSource)
        {
            var subscription = Subscriptions.GetValue(view, static source => new ViewSubscription(source));
            subscription._ownsSource |= ownsSource;
            var owners = subscription._owners;
            if (owners.Length == 0)
            {
                subscription._owners = [new(owner)];
            }
            else
            {
                subscription._owners = [.. owners.Where(reference => reference.TryGetTarget(out _)), new(owner)];
            }
            return subscription;
        }

        internal void Detach(ListView? owner)
        {
            _owners = Array.FindAll(_owners, reference => reference.TryGetTarget(out var target) && target != owner);
            if (_owners.Length != 0)
            {
                return;
            }

            Subscriptions.Remove(_view);
            _view.CollectionChanged -= CollectionChanged;
            _view.PropertyChanged -= PropertyChanged;
            _view.PageChanged -= PageChanged;
            if (_view is IListCollectionEntryView entries)
            {
                entries.EntryChangePrepared -= EntryChangePrepared;
                entries.EntryChangeCommitted -= EntryChangeCommitted;
                entries.ProjectionCommitted -= ProjectionCommitted;
            }
            if (_ownsSource)
            {
                ((ListCollectionView)_view).SuspendSourceTracking();
            }
        }

        private void Notify<T>(T args, Action<ListView, T> notify)
        {
            var prune = false;
            Exception? failure = null;
            foreach (var reference in _owners)
            {
                if (!reference.TryGetTarget(out var owner))
                {
                    prune = true;
                }
                else if (ReferenceEquals(owner._viewSubscription, this))
                {
                    try
                    {
                        notify(owner, args);
                    }
                    catch (Exception error)
                    {
                        // Each list commits independently. Deliver the change to the remaining owners
                        // before returning the original error (for example, an ambiguous selection key).
                        failure ??= error;
                    }
                }
            }
            if (prune && _owners.Length != 0)
            {
                Detach(null);
            }
            if (failure is not null)
            {
                ExceptionDispatchInfo.Throw(failure);
            }
        }

        private void CollectionChanged(object? sender, NotifyCollectionChangedEventArgs args) =>
            Notify(args, static (owner, _) => owner.HandleCollectionViewChanged());

        private void PropertyChanged(object? sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(IListCollectionView.TotalItemCount))
            {
                Notify(args, static (owner, _) => owner.SyncViewState());
            }
            else if (args.PropertyName == nameof(IListCollectionView.PageSize))
            {
                Notify(args, static (owner, _) => owner.SyncPaginationState());
            }
        }

        private void PageChanged(object? sender, EventArgs args) =>
            Notify(args, static (owner, _) => owner.SyncPaginationState());

        private void EntryChangePrepared(object? sender, ListCollectionEntryChangeEventArgs args) =>
            Notify(args, static (owner, e) => owner._selection.PrepareEntryChange(e.ChangeSet));

        private void EntryChangeCommitted(object? sender, EventArgs args) =>
            Notify(args, static (owner, _) =>
            {
                owner._selection.CommitEntryChange(owner.ItemKeySelector);
                owner.UpdateContainerSelection();
                if (owner._refreshSelectedValueOnCommit)
                {
                    owner.UpdateSelectedValueFromItem();
                }
            });

        private void ProjectionCommitted(object? sender, EventArgs args) =>
            Notify(args, static (owner, _) =>
            {
                owner._selection.OnProjectionCommitted();
                owner.UpdateContainerSelection();
                if (owner.SelectedValueBinding is not null)
                {
                    if (owner._selection.HasPendingEntryChange)
                    {
                        owner._refreshSelectedValueOnCommit = true;
                    }
                    else
                    {
                        owner.UpdateSelectedValueFromItem(refreshBinding: true);
                    }
                }
            });
    }
}
