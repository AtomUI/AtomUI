using System.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal static class TabCloseOperations
{
    internal static bool ResolveIsClosable(object? item, bool defaultValue) =>
        item switch
        {
            TabItemData { IsClosableSet: false } => defaultValue,
            ITabItemData data => data.IsClosable,
            _ => defaultValue
        };

    internal static bool IsClosable(Control container) =>
        container is TabItem { IsClosable: true } or TabStripItem { IsClosable: true };

    internal static bool CanExecute(SelectingItemsControl owner, Control target, TabMenuAction action)
    {
        if (!TryGetRange(owner, target, action, out var list, out var range))
        {
            return false;
        }

        for (var i = range.Start; i < range.End; i++)
        {
            if (i != range.Excluded && GetCandidate(owner, list, i) is not null)
            {
                return true;
            }
        }
        return false;
    }

    internal static int Execute(SelectingItemsControl owner, Control? target, TabMenuAction action)
    {
        if (owner is not ITabMenuHost host || !TryGetRange(owner, target, action, out var list, out var range))
        {
            return 0;
        }
        if (action == TabMenuAction.Close)
        {
            return GetCandidate(owner, list, range.Start) is { } tab && host.TryCloseTab(tab) ? 1 : 0;
        }

        // Closing and selection handlers can reorder the source, replace it or recycle a container.
        // Freeze membership before the first callback and validate each pair again before closing.
        var candidates = new List<(Control Container, object? Item)>(range.End - range.Start);
        for (var i = range.End - 1; i >= range.Start; i--)
        {
            if (i != range.Excluded && GetCandidate(owner, list, i) is { } container)
            {
                candidates.Add((container, list[i]));
            }
        }

        var count = 0;
        foreach (var (container, item) in candidates)
        {
            if (!container.IsEffectivelyEnabled ||
                !TabReorderHelper.TryGetCurrentItemIndex(owner, list, container, item, out _))
            {
                continue;
            }

            if (host.TryCloseTab(container))
            {
                count++;
            }
        }
        return count;
    }

    private static Control? GetCandidate(SelectingItemsControl owner, IList list, int index)
    {
        var container = owner.ContainerFromIndex(index) ?? list[index] as Control;
        return container is { IsEffectivelyEnabled: true } && IsClosable(container) ? container : null;
    }

    private static bool TryGetRange(SelectingItemsControl owner, Control? target, TabMenuAction action,
        out IList list, out (int Start, int End, int Excluded) range)
    {
        range = default;
        if (!owner.IsEffectivelyEnabled ||
            !TabReorderHelper.TryResolveItemsList(owner, out list) ||
            !TabReorderHelper.CanMoveItems(list))
        {
            list = Array.Empty<object>();
            return false;
        }

        var index = target is null ? -1 : TabReorderHelper.FindContainerIndex(owner, list, target);
        if (action != TabMenuAction.CloseAll && !TabReorderHelper.IsValidIndex(index, list.Count))
        {
            return false;
        }

        range = action switch
        {
            TabMenuAction.Close => (index, index + 1, -1),
            TabMenuAction.CloseOthers => (0, list.Count, index),
            TabMenuAction.CloseAll => (0, list.Count, -1),
            TabMenuAction.CloseBefore => (0, index, -1),
            TabMenuAction.CloseAfter => (index + 1, list.Count, -1),
            _ => default
        };
        return range.Start < range.End;
    }
}
