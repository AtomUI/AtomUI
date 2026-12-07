using Avalonia.Automation.Peers;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Exposes a <see cref="TopNavItem" /> as an item of the list that the owning <see cref="TopNav" /> is, named by
/// the header of its node unless an automation name is set.
/// </summary>
internal sealed class TopNavItemAutomationPeer : ControlAutomationPeer
{
    public TopNavItemAutomationPeer(TopNavItem owner)
        : base(owner)
    {
    }

    public new TopNavItem Owner => (TopNavItem)base.Owner;

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ListItem;

    protected override string? GetNameCore() => base.GetNameCore() ?? Owner.Node?.Header as string;
}
