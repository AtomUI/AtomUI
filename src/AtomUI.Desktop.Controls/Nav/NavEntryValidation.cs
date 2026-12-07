namespace AtomUI.Desktop.Controls;

internal static class NavEntryValidation
{
    public static INavEntry Validate(object? item, object owner, int index)
    {
        switch (item)
        {
            case INavNode node:
                return node;

            case NavGroup group:
                return group;

            case NavDivider divider:
                return divider;

            case INavEntry entry:
                throw new InvalidOperationException(
                    $"{owner.GetType().Name} contains an unsupported navigation entry at index {index}. " +
                    $"Expected {nameof(INavNode)}, {nameof(NavGroup)}, or {nameof(NavDivider)}, " +
                    $"actual {entry.GetType().Name}.");
        }

        var actualType = item?.GetType().Name ?? "<null>";
        throw new InvalidOperationException(
            $"{owner.GetType().Name} contains an invalid navigation entry at index {index}. " +
            $"Expected {nameof(INavEntry)}, actual {actualType}.");
    }
}
