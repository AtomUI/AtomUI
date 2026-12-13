using System.Collections;
using System.Collections.Specialized;
using Avalonia.Collections;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Observes nested collections while they belong to this navigation. Report the collection itself because
/// custom nodes may share it. Weak subscriptions let a model outlive the view.
/// </summary>
internal sealed class NavEntryTreeObserver
{
    private readonly IEnumerable _roots;
    private readonly Action<INotifyCollectionChanged?, NotifyCollectionChangedEventArgs> _changed;
    private readonly Dictionary<INotifyCollectionChanged, IDisposable> _sources = new(ReferenceEqualityComparer.Instance);

    public NavEntryTreeObserver(IEnumerable roots, Action<INotifyCollectionChanged?, NotifyCollectionChangedEventArgs> changed)
    {
        _roots = roots;
        _changed = changed;
    }

    public void RootChanged(NotifyCollectionChangedEventArgs change) => Apply(null, change);

    private void HandleNestedChange(object? sender, NotifyCollectionChangedEventArgs change)
    {
        if (sender is INotifyCollectionChanged source && _sources.ContainsKey(source))
        {
            Apply(source, change);
        }
    }

    private void Apply(INotifyCollectionChanged? changedSource, NotifyCollectionChangedEventArgs change)
    {
        if (change.Action == NotifyCollectionChangedAction.Add && change.NewItems is { } added)
        {
            // Existing branches keep their subscriptions. The built-in collections are already validated trees.
            Observe(added, null, null);
        }
        else if (change.Action != NotifyCollectionChangedAction.Move)
        {
            // A reset has no old items and custom nodes may share a source. Reconcile against the surviving tree
            // before publishing the change so a reentrant edit cannot reach a removed subscription.
            var remaining = new HashSet<INotifyCollectionChanged>(_sources.Keys, ReferenceEqualityComparer.Instance);
            Observe(_roots, remaining, null);
            foreach (var source in remaining)
            {
                if (_sources.Remove(source, out var stale))
                {
                    stale.Dispose();
                }
            }
        }

        _changed(changedSource, change);
    }

    private void Observe(IEnumerable entries, HashSet<INotifyCollectionChanged>? remaining, HashSet<INavEntry>? custom)
    {
        foreach (var entry in entries)
        {
            if (entry is INavNode and not NavNode)
            {
                // A custom branch may contain a cycle of ordinary, non-observable enumerables.
                custom ??= new HashSet<INavEntry>(ReferenceEqualityComparer.Instance);
                if (!custom.Add((INavEntry)entry))
                {
                    continue;
                }
            }

            var children = entry switch
            {
                INavNode node => node.Entries,
                NavGroup group => group.Entries,
                _ => null
            };
            if (children is null)
            {
                continue;
            }

            if (children is INotifyCollectionChanged source)
            {
                if (_sources.ContainsKey(source))
                {
                    if (remaining is null || !remaining.Remove(source))
                    {
                        continue;
                    }
                }
                else
                {
                    _sources.Add(source, source.WeakSubscribe(HandleNestedChange));
                }
            }

            Observe(children, remaining, custom);
        }
    }
}
