using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The automation peer of a <see cref="SideNavItem" />: a list item that, when its node has child entries, exposes
/// the expand and collapse pattern over the expansion state of its owning <see cref="SideNav" />.
/// </summary>
internal sealed class SideNavItemAutomationPeer : ControlAutomationPeer, IExpandCollapseProvider
{
    private ExpandCollapseState _lastState;

    public SideNavItemAutomationPeer(SideNavItem owner)
        : base(owner)
    {
        _lastState = ExpandCollapseState;
        owner.PropertyChanged += HandleOwnerPropertyChanged;
    }

    public new SideNavItem Owner => (SideNavItem)base.Owner;

    public ExpandCollapseState ExpandCollapseState => !Owner.HasChildren ? ExpandCollapseState.LeafNode
        : Owner.IsExpanded ? ExpandCollapseState.Expanded
        : ExpandCollapseState.Collapsed;

    public bool ShowsMenu => false;

    public void Expand() => SetExpanded(true);

    public void Collapse() => SetExpanded(false);

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ListItem;

    protected override string? GetNameCore() => base.GetNameCore() ?? Owner.Node?.Header as string;

    // A leaf item has nothing to expand, so it does not expose the pattern at all.
    protected override object? GetProviderCore(Type providerType)
    {
        if (providerType == typeof(IExpandCollapseProvider) && !Owner.HasChildren)
        {
            return null;
        }

        return base.GetProviderCore(providerType);
    }

    private void SetExpanded(bool isExpanded)
    {
        EnsureEnabled();
        if (!Owner.HasChildren || Owner.OwnerNav is not { } nav || Owner.Node is not { } node)
        {
            throw new InvalidOperationException("The item has no child entries to expand or collapse.");
        }

        nav.SetNodeExpanded(node, isExpanded);
    }

    private void HandleOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != SideNavItem.IsExpandedProperty && e.Property != SideNavItem.HasChildrenProperty)
        {
            return;
        }

        var oldState = _lastState;
        var newState = ExpandCollapseState;
        if (oldState != newState)
        {
            _lastState = newState;
            RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, oldState,
                newState);
        }
    }
}
