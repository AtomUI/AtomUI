using System.Collections.Specialized;
using System.ComponentModel;
using AtomUI.Controls.Data;
using Avalonia.Utilities;

namespace AtomUI.Desktop.Controls;

public partial class ListBox
{
    private LiveFilterIndex? _liveFilterIndex;

    private void StopLiveFiltering()
    {
        var index = _liveFilterIndex;
        _liveFilterIndex = null;
        index?.Dispose();
    }

    private void UpdateLiveFiltering(NotifyCollectionChangedEventArgs? change)
    {
        if (!IsLiveFilteringEnabled)
        {
            StopLiveFiltering();
            return;
        }
        if (_liveFilterIndex is not null &&
            (change is null || _liveFilterIndex.TryApplyChange(change)))
        {
            return;
        }

        StopLiveFiltering();
        _liveFilterIndex = new LiveFilterIndex(this);
        _liveFilterIndex.Initialize();
    }

    // A position belongs to both the source order and a chain of references to the same object.
    // Moving a range changes indices only. Removing one position never restarts the other subscriptions.
    private sealed class FilterPosition(INotifyPropertyChanged item, int index)
    {
        public INotifyPropertyChanged Item { get; } = item;
        public int Index { get; set; } = index;
        public FilterPosition? Previous { get; set; }
        public FilterPosition? Next { get; set; }
    }

    private sealed class LiveFilterIndex(ListBox owner) : IWeakEventSubscriber<PropertyChangedEventArgs>, IDisposable
    {
        private readonly Dictionary<INotifyPropertyChanged, FilterPosition> _first = new(ReferenceEqualityComparer.Instance);
        private readonly List<FilterPosition?> _slots = new(owner.ItemCount);

        public void Initialize()
        {
            for (var i = 0; i < owner.ItemCount; i++)
            {
                _slots.Add(Observe(owner.Items[i], i));
            }
        }

        public bool TryApplyChange(NotifyCollectionChangedEventArgs change)
        {
            var removed = change.OldItems?.Count ?? 0;
            var added = change.NewItems?.Count ?? 0;
            var from = change.OldStartingIndex;
            var to = change.NewStartingIndex;
            if (change.Action == NotifyCollectionChangedAction.Reset ||
                _slots.Count - removed + added != owner.ItemCount ||
                (removed > 0 && (from < 0 || from > _slots.Count - removed)) ||
                (added > 0 && (to < 0 || to > _slots.Count - removed)))
            {
                return false;
            }

            if (change.Action == NotifyCollectionChangedAction.Move)
            {
                var moved = _slots.GetRange(from, removed);
                _slots.RemoveRange(from, removed);
                _slots.InsertRange(to, moved);
                Reindex(Math.Min(from, to), Math.Max(from, to) + added);
                return true;
            }

            if (removed > 0)
            {
                for (var i = 0; i < removed; i++)
                {
                    if (_slots[from + i] is { } position)
                    {
                        Remove(position);
                    }
                }
                _slots.RemoveRange(from, removed);
            }
            if (added > 0)
            {
                var positions = new FilterPosition?[added];
                for (var i = 0; i < added; i++)
                {
                    positions[i] = Observe(change.NewItems![i], to + i);
                }
                _slots.InsertRange(to, positions);
            }
            if (removed != added)
            {
                Reindex(added > 0 ? to + added : from, _slots.Count);
            }
            return true;
        }

        private void Reindex(int start, int end)
        {
            for (var i = start; i < end; i++)
            {
                if (_slots[i] is { } position)
                {
                    position.Index = i;
                }
            }
        }

        private FilterPosition? Observe(object? value, int index)
        {
            // Supplied rows already refresh for Content changes. Their presentation properties
            // also send notifications and must never cause another filter pass.
            if (value is ListBoxItem || value is not INotifyPropertyChanged item)
            {
                return null;
            }
            var position = new FilterPosition(item, index);
            if (_first.TryGetValue(item, out var first))
            {
                position.Next = first;
                first.Previous = position;
            }
            else
            {
                WeakEvents.ThreadSafePropertyChanged.Subscribe(item, this);
            }
            _first[item] = position;
            return position;
        }

        private void Remove(FilterPosition position)
        {
            if (position.Next is { } next)
            {
                next.Previous = position.Previous;
            }
            if (position.Previous is { } previous)
            {
                previous.Next = position.Next;
            }
            else if (position.Next is { } first)
            {
                _first[position.Item] = first;
            }
            else
            {
                _first.Remove(position.Item);
                WeakEvents.ThreadSafePropertyChanged.Unsubscribe(position.Item, this);
            }
        }

        public void OnEvent(object? sender, WeakEvent ev, PropertyChangedEventArgs e)
        {
            if (!ReferenceEquals(this, owner._liveFilterIndex) ||
                sender is not INotifyPropertyChanged item || !_first.TryGetValue(item, out var first))
            {
                return;
            }
            if (owner.FilterValueSelector is null && item is IListItemData &&
                !string.IsNullOrEmpty(e.PropertyName) && e.PropertyName != nameof(IListItemData.Content))
            {
                return;
            }
            owner.UpdateFilter(changedItem: first);
        }

        public void Dispose()
        {
            foreach (var item in _first.Keys)
            {
                WeakEvents.ThreadSafePropertyChanged.Unsubscribe(item, this);
            }
        }
    }
}
