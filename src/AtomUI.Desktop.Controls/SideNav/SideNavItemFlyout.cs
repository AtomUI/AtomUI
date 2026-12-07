using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The flyouts of the top-level <see cref="SideNavItem" />s of a collapsed <see cref="SideNav" />: which rail item may
/// open one, how a <see cref="NavItemFlyout" /> is created for it, and the coordination of the flyouts of all rail
/// items.
/// </summary>
/// <remarks>
/// <see cref="ReleaseAll" /> runs before the navigation expands, so that the flyout items give the node icons back
/// before the inline items show them again; <see cref="ReconcilePinned" /> applies
/// <c>SideNav.IsPopupPinnedOpen</c>.
/// </remarks>
internal static class SideNavItemFlyout
{
    /// <summary>
    /// Returns whether <paramref name="item" /> can open a flyout: it is a top-level item with child items of a
    /// collapsed navigation, and its template has a <see cref="FlyoutHost" />.
    /// </summary>
    public static bool CanOpen(SideNavItem item)
    {
        return item is { IsNavCollapsed: true, IsTopLevel: true, HasChildren: true, OwnerNav: not null, Node: not null } &&
               item.FlyoutHostPart is not null;
    }

    /// <summary>
    /// Creates the flyout of <paramref name="item" />, which <see cref="CanOpen" /> allows. A leaf chosen in it is
    /// activated like a leaf on the rail; a flyout that the keyboard opened gives the focus back to the rail item.
    /// </summary>
    public static NavItemFlyout Create(SideNavItem item, FlyoutHost host)
    {
        var nav = item.OwnerNav!;
        return new NavItemFlyout(host, item.Node!, nav, nav.SelectionState, SideNav.IsDarkStyleProperty,
            node => item.OwnerNav?.Activation.Commit(node),
            () =>
            {
                if (item.OwnerNav is { } ownerNav && item.Node is { } node)
                {
                    ownerNav.KeyboardNavigator.ReturnFocus(node);
                }
            });
    }

    /// <summary>
    /// Releases the flyouts of every rail item.
    /// </summary>
    public static void ReleaseAll(SideNav nav) => NavItemFlyout.ReleaseAll(EnumerateRailItems(nav));

    /// <summary>
    /// Closes the open flyout of a rail item, if any, and returns its item.
    /// </summary>
    public static SideNavItem? CloseOpen(SideNav nav) => (SideNavItem?)NavItemFlyout.CloseOpen(EnumerateRailItems(nav));

    /// <summary>
    /// Applies <c>SideNav.IsPopupPinnedOpen</c>: while it and <c>SideNav.IsCollapsed</c> are set and the navigation
    /// is in a visual tree, exactly one rail item pins its flyout open, as <see cref="NavItemFlyout.ReconcilePinned" />
    /// decides.
    /// </summary>
    public static void ReconcilePinned(SideNav nav)
    {
        NavItemFlyout.ReconcilePinned(EnumerateRailItems(nav),
            nav is { IsPopupPinnedOpen: true, IsCollapsed: true } && nav.IsAttachedToVisualTree());
    }

    // The items of the rail: the realized top-level items, also those inside top-level groups.
    private static IEnumerable<SideNavItem> EnumerateRailItems(ItemsControl owner)
    {
        foreach (var container in owner.GetRealizedContainers())
        {
            switch (container)
            {
                case SideNavItem item:
                    yield return item;
                    break;
                case SideNavGroupItem group:
                    foreach (var groupedItem in EnumerateRailItems(group))
                    {
                        yield return groupedItem;
                    }
                    break;
            }
        }
    }
}
