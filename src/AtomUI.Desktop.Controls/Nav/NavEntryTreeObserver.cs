using System.Collections;
using System.Collections.Specialized;
using Avalonia.Collections;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Reports changes of the nested entry collections of an entry tree: the entries of every node and every group below
/// the root entries. The root collection itself is observed by the owner, which calls <see cref="Observe" /> after
/// each change of it so that newly added subtrees are observed too.
/// </summary>
/// <remarks>
/// <para>
/// The subscriptions are weak, so the entry tree does not keep the owning control alive. After a nested change the
/// observer resubscribes to the current tree before it reports the change.
/// </para>
/// </remarks>
internal sealed class NavEntryTreeObserver
{
    private readonly Action<NotifyCollectionChangedEventArgs> _nestedChanged;
    private readonly Dictionary<INotifyCollectionChanged, IDisposable> _subscriptions =
        new(ReferenceEqualityComparer.Instance);
    private IEnumerable? _rootEntries;

    public NavEntryTreeObserver(Action<NotifyCollectionChangedEventArgs> nestedChanged)
    {
        _nestedChanged = nestedChanged;
    }

    /// <summary>
    /// Subscribes to the entry collections of every node and group below <paramref name="rootEntries" /> and drops
    /// the subscriptions of collections that are no longer in the tree.
    /// </summary>
    public void Observe(IEnumerable rootEntries)
    {
        _rootEntries = rootEntries;
        var sources = new HashSet<INotifyCollectionChanged>(ReferenceEqualityComparer.Instance);
        CollectSources(rootEntries, sources, new HashSet<INavEntry>(ReferenceEqualityComparer.Instance));

        foreach (var source in _subscriptions.Keys.ToArray())
        {
            if (!sources.Contains(source) && _subscriptions.Remove(source, out var subscription))
            {
                subscription.Dispose();
            }
        }

        foreach (var source in sources)
        {
            if (!_subscriptions.ContainsKey(source))
            {
                _subscriptions.Add(source, source.WeakSubscribe(HandleNestedSourceChanged));
            }
        }
    }

    private void HandleNestedSourceChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_rootEntries is { } rootEntries)
        {
            Observe(rootEntries);
        }

        _nestedChanged(e);
    }

    private static void CollectSources(IEnumerable entries,
                                       HashSet<INotifyCollectionChanged> sources,
                                       HashSet<INavEntry> visited)
    {
        foreach (var item in entries)
        {
            IEnumerable? childEntries = item switch
            {
                INavNode node => node.Entries,
                NavGroup group => group.Entries,
                _ => null
            };
            // The visited set stops at a cyclic custom tree; the ownership checks report such a tree separately.
            if (childEntries is null || !visited.Add((INavEntry)item!))
            {
                continue;
            }

            if (childEntries is INotifyCollectionChanged source)
            {
                sources.Add(source);
            }

            CollectSources(childEntries, sources, visited);
        }
    }
}
