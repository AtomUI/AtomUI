using System.Collections;

namespace AtomUI.Desktop.Controls;

internal static class NavEntryGraph
{
    public static void ValidateInsertion(INavEntry owner, INavEntry candidate)
    {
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
                    $"Adding {candidate.GetType().Name} to {owner.GetType().Name} would create a NavMenu entry cycle.");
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
