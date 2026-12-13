using System.Collections;
using AtomUI.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal static class NavEntryGraph
{
    public static void ValidateInsertion(INavEntry owner, INavEntry candidate)
    {
        // A distinct built-in leaf has no outgoing edge, so it cannot close a cycle.
        if (!ReferenceEquals(owner, candidate) &&
            candidate is NavDivider or NavNode { Entries.Count: 0 } or NavGroup { Entries.Count: 0 })
        {
            return;
        }

        var visited = new HashSet<INavEntry>(ReferenceEqualityComparer.Instance);
        var active  = new HashSet<INavEntry>(ReferenceEqualityComparer.Instance);
        var pending = new Stack<(INavEntry Entry, bool Exit)>();
        pending.Push((candidate, false));

        while (pending.Count > 0)
        {
            var (entry, exit) = pending.Pop();
            if (exit)
            {
                active.Remove(entry);
                visited.Add(entry);
                continue;
            }

            if (ReferenceEquals(entry, owner) || !active.Add(entry))
            {
                throw new InvalidOperationException(
                    $"Adding {candidate.GetType().Name} to {owner.GetType().Name} would create a navigation " +
                    "entry cycle.");
            }

            if (visited.Contains(entry))
            {
                active.Remove(entry);
                continue;
            }

            pending.Push((entry, true));
            foreach (var child in EnumerateOwnedEntries(entry))
            {
                pending.Push((child, false));
            }
        }
    }

    public static bool ContainsDirectNode(IEnumerable entries, INavNode target)
    {
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case INavNode node when ReferenceEquals(node, target):
                    return true;

                case NavGroup group when ContainsDirectNode(group.Entries, target):
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Returns whether <paramref name="node" /> is in the tree of <paramref name="rootEntries" />: the top-level node
    /// that its <c>ParentNode</c> chain leads to is a root entry or an entry of a root group.
    /// </summary>
    public static bool ContainsNode(IEnumerable rootEntries, INavNode node)
    {
        var root = node;
        while (root.ParentNode is INavNode parent)
        {
            root = parent;
        }

        return ContainsDirectNode(rootEntries, root);
    }

    /// <summary>
    /// Enumerates the nodes of <paramref name="entries" /> in order, with the nodes of groups in place.
    /// </summary>
    public static IEnumerable<INavNode> EnumerateNodes(IEnumerable entries)
    {
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case INavNode node:
                    yield return node;
                    break;
                case NavGroup group:
                    foreach (var groupedNode in EnumerateNodes(group.Entries))
                    {
                        yield return groupedNode;
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// Returns the nodes that <paramref name="path" /> matches from the root entries down, by <c>ItemKey</c>. The
    /// list stops at the last matching segment, so it is shorter than the path when the path does not match fully.
    /// </summary>
    public static List<INavNode> ResolvePath(IEnumerable rootEntries, TreeNodePath path)
    {
        var nodes   = new List<INavNode>(path.Length);
        var entries = rootEntries;
        foreach (var segment in path.Segments)
        {
            var match = EnumerateNodes(entries).FirstOrDefault(node => node.ItemKey is { } key && key.Value == segment);
            if (match is null)
            {
                break;
            }

            nodes.Add(match);
            entries = match.Entries;
        }

        return nodes;
    }

    /// <summary>
    /// Returns whether <paramref name="node" /> can be activated: neither the node nor one of its ancestors is
    /// disabled or has a command that cannot execute. These are the conditions that disable an item, either its own
    /// or through the disabled item of an ancestor.
    /// </summary>
    public static bool IsEffectivelyEnabled(INavNode node)
    {
        for (INavNode? current = node; current is not null; current = current.ParentNode as INavNode)
        {
            if (!current.IsEnabled || current.Command?.CanExecute(current.CommandParameter) == false)
            {
                return false;
            }
        }

        return true;
    }

    private static IEnumerable<INavEntry> EnumerateOwnedEntries(INavEntry entry)
    {
        return entry switch
        {
            INavNode node => node.Entries,
            NavGroup group => group.Entries,
            _ => []
        };
    }
}
