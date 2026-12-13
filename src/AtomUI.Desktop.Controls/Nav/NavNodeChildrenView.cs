using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace AtomUI.Desktop.Controls;

internal sealed class NavNodeChildrenView : IReadOnlyList<INavNode>, INotifyCollectionChanged, INotifyPropertyChanged
{
    private readonly IList<INavEntry> _entries;
    private readonly INotifyCollectionChanged _rootNotifier;
    private readonly HashSet<INotifyCollectionChanged> _groupNotifiers = [];

    public NavNodeChildrenView(IList<INavEntry> entries)
    {
        _entries      = entries;
        _rootNotifier = (INotifyCollectionChanged)entries;
        _rootNotifier.CollectionChanged += HandleRootCollectionChanged;
        RebuildGroupSubscriptions();
    }

    public event NotifyCollectionChangedEventHandler? CollectionChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public int Count => NavEntryGraph.EnumerateNodes(_entries).Count();

    public INavNode this[int index] => NavEntryGraph.EnumerateNodes(_entries).ElementAt(index);

    public IEnumerator<INavNode> GetEnumerator() => NavEntryGraph.EnumerateNodes(_entries).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void HandleRootCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateGroups(e);
        RaiseViewPropertiesChanged();

        if (CanForwardRootChange(e))
        {
            CollectionChanged?.Invoke(this, e);
        }
        else
        {
            RaiseReset();
        }
    }

    private void HandleGroupCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateGroups(e);
        RaiseViewPropertiesChanged();
        RaiseReset();
    }

    private bool CanForwardRootChange(NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset ||
            _entries.Any(entry => entry is not INavNode))
        {
            return false;
        }

        return ContainsOnlyNodes(e.NewItems) && ContainsOnlyNodes(e.OldItems);
    }

    private static bool ContainsOnlyNodes(IList? items)
    {
        if (items is null)
        {
            return true;
        }

        foreach (var item in items)
        {
            if (item is not INavNode)
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateGroups(NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset ||
            e.NewItems?.OfType<NavGroup>().Any() == true || e.OldItems?.OfType<NavGroup>().Any() == true)
        {
            RebuildGroupSubscriptions();
        }
    }

    private void RebuildGroupSubscriptions()
    {
        foreach (var notifier in _groupNotifiers)
        {
            notifier.CollectionChanged -= HandleGroupCollectionChanged;
        }
        _groupNotifiers.Clear();

        SubscribeGroups(_entries);
    }

    private void SubscribeGroups(IEnumerable<INavEntry> entries)
    {
        foreach (var entry in entries)
        {
            if (entry is not NavGroup group)
            {
                continue;
            }

            if (group.Entries is INotifyCollectionChanged notifier &&
                _groupNotifiers.Add(notifier))
            {
                notifier.CollectionChanged += HandleGroupCollectionChanged;
            }

            SubscribeGroups(group.Entries);
        }
    }

    private void RaiseViewPropertiesChanged()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
    }

    private void RaiseReset()
    {
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }
}
