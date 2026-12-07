namespace AtomUI.Desktop.Controls;

/// <summary>
/// An element of the entry tree of a <see cref="SideNav" /> or a <see cref="TopNav" />. The entry types are
/// <see cref="INavNode" />, <see cref="NavGroup" /> and <see cref="NavDivider" />; owners accept no other type.
/// </summary>
public interface INavEntry
{
}

/// <summary>
/// A divider line placed between the entries of a <see cref="SideNav" />, a <see cref="TopNav" />, a node or a
/// <see cref="NavGroup" />. It carries no state, so the same instance can be placed in several positions.
/// </summary>
public sealed class NavDivider : INavEntry
{
}

internal static class NavEntryOwnership
{
    public static bool IsTracked(INavEntry entry)
    {
        return entry is NavNode or NavGroup;
    }

    public static void EnsureCanAttach(INavEntry entry, object owner)
    {
        switch (entry)
        {
            case NavNode node:
                node.EnsureCanAttachStructuralOwner(owner);
                break;

            case NavGroup group:
                group.EnsureCanAttachStructuralOwner(owner);
                break;
        }
    }

    public static bool TryGetOwner(INavEntry entry, out object? owner)
    {
        switch (entry)
        {
            case NavNode node:
                return node.TryGetStructuralOwner(out owner);

            case NavGroup group:
                return group.TryGetStructuralOwner(out owner);

            default:
                owner = null;
                return false;
        }
    }

    public static void Attach(INavEntry entry, object owner)
    {
        switch (entry)
        {
            case NavNode node:
                node.AttachStructuralOwner(owner);
                break;

            case NavGroup group:
                group.AttachStructuralOwner(owner);
                break;
        }
    }

    public static void Detach(INavEntry entry, object owner)
    {
        switch (entry)
        {
            case NavNode node:
                node.DetachStructuralOwner(owner);
                break;

            case NavGroup group:
                group.DetachStructuralOwner(owner);
                break;
        }
    }

    public static InvalidOperationException CreateDuplicateException(INavEntry entry,
                                                                     object owner,
                                                                     int firstIndex,
                                                                     int duplicateIndex)
    {
        return new InvalidOperationException(
            $"{owner.GetType().Name} contains the same {entry.GetType().Name} instance at indexes " +
            $"{firstIndex} and {duplicateIndex}. Stateful navigation entries cannot appear more than once " +
            "in an entry tree.");
    }

    public static InvalidOperationException CreateTreeDuplicateException(INavEntry entry,
                                                                         object owner,
                                                                         object firstOwner,
                                                                         object duplicateOwner)
    {
        return new InvalidOperationException(
            $"{owner.GetType().Name} contains the same {entry.GetType().Name} instance in " +
            $"{firstOwner.GetType().Name} and {duplicateOwner.GetType().Name}. Stateful navigation entries " +
            "cannot appear more than once in an entry tree.");
    }

    public static InvalidOperationException CreateAlreadyAttachedException(INavEntry entry,
                                                                           object owner,
                                                                           object currentOwner)
    {
        return new InvalidOperationException(
            $"The {entry.GetType().Name} instance cannot be attached to {owner.GetType().Name} because it " +
            $"is already attached to {currentOwner.GetType().Name}. Remove it from its current owner before " +
            "adding it elsewhere in a navigation entry tree.");
    }
}
