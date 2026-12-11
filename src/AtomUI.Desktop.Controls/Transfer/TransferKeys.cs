using System.Collections.Specialized;
using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

internal static class TransferKeys
{
    internal static void Observe(ref INotifyCollectionChanged? current, IList<EntityKey>? keys,
                                 NotifyCollectionChangedEventHandler changed)
    {
        var next = keys as INotifyCollectionChanged;
        if (ReferenceEquals(current, next))
        {
            return;
        }
        if (current is not null)
        {
            current.CollectionChanged -= changed;
        }
        current = next;
        if (next is not null)
        {
            next.CollectionChanged += changed;
        }
    }

    internal static bool Equivalent(ICollection<EntityKey>? current, ICollection<EntityKey>? next)
    {
        if (ReferenceEquals(current, next))
        {
            return true;
        }
        if ((current?.Count ?? 0) != (next?.Count ?? 0))
        {
            return false;
        }
        return current is null || current.Count == 0 || current.SequenceEqual(next!) ||
               current.ToHashSet().SetEquals(next!);
    }
}
