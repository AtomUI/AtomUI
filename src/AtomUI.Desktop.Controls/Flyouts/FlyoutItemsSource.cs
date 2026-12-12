using System.Collections;
using System.Collections.Specialized;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.Utilities;

namespace AtomUI.Desktop.Controls;

// Avalonia unwraps an ItemsSourceView to its current backing list. Keep the list seen by the
// presenter stable so replacing that backing list still updates its containers.
internal sealed class FlyoutItemsSource(ItemCollection items) : IList,
                                                                INotifyCollectionChanged,
                                                                IWeakEventSubscriber<NotifyCollectionChangedEventArgs>
{
    private event NotifyCollectionChangedEventHandler? CollectionChanged;

    internal static IDisposable Attach(ItemsControl presenter, ItemCollection items)
    {
        var source = new FlyoutItemsSource(items);
        WeakEvents.CollectionChanged.Subscribe(items, source);
        presenter.ItemsSource = source;

        return Disposable.Create(() =>
        {
            WeakEvents.CollectionChanged.Unsubscribe(items, source);
            if (ReferenceEquals(presenter.ItemsSource, source))
            {
                // Release own-container items before a replacement presenter uses them.
                presenter.ClearValue(ItemsControl.ItemsSourceProperty);
            }
        });
    }

    event NotifyCollectionChangedEventHandler? INotifyCollectionChanged.CollectionChanged
    {
        add => CollectionChanged += value;
        remove => CollectionChanged -= value;
    }

    void IWeakEventSubscriber<NotifyCollectionChangedEventArgs>.OnEvent(
        object? sender, WeakEvent ev, NotifyCollectionChangedEventArgs e)
    {
        CollectionChanged?.Invoke(this, e);
    }

    int ICollection.Count => items.Count;
    bool ICollection.IsSynchronized => false;
    object ICollection.SyncRoot => this;
    bool IList.IsFixedSize => false;
    bool IList.IsReadOnly => true;

    object? IList.this[int index]
    {
        get => items[index];
        set => throw new NotSupportedException();
    }

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)items).GetEnumerator();
    void ICollection.CopyTo(Array array, int index) => ((ICollection)items).CopyTo(array, index);
    bool IList.Contains(object? value) => items.Contains(value);
    int IList.IndexOf(object? value) => items.IndexOf(value);
    int IList.Add(object? value) => throw new NotSupportedException();
    void IList.Clear() => throw new NotSupportedException();
    void IList.Insert(int index, object? value) => throw new NotSupportedException();
    void IList.Remove(object? value) => throw new NotSupportedException();
    void IList.RemoveAt(int index) => throw new NotSupportedException();
}
