namespace AtomUI.Desktop.Controls;

/// <summary>
/// On the rail, expansion operates on the visible flyout and leaves the saved inline state intact.
/// </summary>
internal sealed class SideNavItemAutomationPeer(SideNavItem owner) : NavItemAutomationPeer(owner)
{
    private SideNavItem Item => (SideNavItem)Owner;

    public override bool ShowsMenu => Item.HasChildren && Item.IsTopLevel && Item.IsNavCollapsed;

    protected override bool IsExpanded => ShowsMenu ? base.IsExpanded : Item.IsExpanded;

    protected override void ExpandCore(INavNode node)
    {
        if (ShowsMenu)
        {
            base.ExpandCore(node);
        }
        else
        {
            Item.OwnerNav?.SetNodeExpanded(node, true);
        }
    }

    protected override void CollapseCore(INavNode node)
    {
        if (ShowsMenu)
        {
            base.CollapseCore(node);
        }
        else
        {
            Item.OwnerNav?.SetNodeExpanded(node, false);
        }
    }
}
