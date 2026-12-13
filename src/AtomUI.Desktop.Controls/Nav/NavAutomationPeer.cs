using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Reports the selected container when realized. A query must never expand a branch or open a menu.
/// </summary>
internal sealed class NavAutomationPeer(ItemsControl owner, NavSelectionState selection)
    : ControlAutomationPeer(owner), ISelectionProvider
{
    public bool CanSelectMultiple => false;
    public bool IsSelectionRequired => false;

    public IReadOnlyList<AutomationPeer> GetSelection()
    {
        return selection.Selected is { } node && selection.Find(node) is Control item
            ? [GetOrCreate(item)]
            : [];
    }

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.List;
}

/// <summary>
/// Separates selection from invocation. Opening a submenu does not run its command or change the selected page.
/// </summary>
internal class NavItemAutomationPeer : ControlAutomationPeer, IInvokeProvider, ISelectionItemProvider, IExpandCollapseProvider
{
    private readonly INavItem _item;
    private ExpandCollapseState _lastState;

    public NavItemAutomationPeer(Control owner) : base(owner)
    {
        _item = (INavItem)owner;
        _lastState = ExpandCollapseState;
    }

    public bool IsSelected => _item.IsSelected;

    public ISelectionProvider? SelectionContainer => _item.Navigation is { } navigation
        ? GetOrCreate(navigation).GetProvider<ISelectionProvider>()
        : null;

    public virtual bool ShowsMenu => _item.HasChildren;

    public ExpandCollapseState ExpandCollapseState => !_item.HasChildren ? ExpandCollapseState.LeafNode
        : IsExpanded ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;

    protected virtual bool IsExpanded => _item.ItemFlyout?.IsOpen == true;

    public void Invoke()
    {
        var (owner, node) = GetTarget();
        NavNodeActivation.Commit(owner, node);
    }

    public void Select()
    {
        var (owner, node) = GetTarget();
        owner.SelectedItem = node;
    }

    public void AddToSelection()
    {
        var (owner, node) = GetTarget();
        if (owner.SelectedItem is not null && !ReferenceEquals(owner.SelectedItem, node))
        {
            throw new InvalidOperationException("Navigation supports only one selected item.");
        }

        owner.SelectedItem = node;
    }

    public void RemoveFromSelection()
    {
        var (owner, node) = GetTarget();
        if (ReferenceEquals(owner.SelectedItem, node))
        {
            owner.SelectedItem = null;
        }
    }

    public void Expand()
    {
        var (_, node) = GetTarget();
        if (!_item.HasChildren)
        {
            throw new InvalidOperationException("The item has no child entries.");
        }

        ExpandCore(node);
    }

    public void Collapse()
    {
        var (_, node) = GetTarget();
        if (!_item.HasChildren)
        {
            throw new InvalidOperationException("The item has no child entries.");
        }

        CollapseCore(node);
    }

    protected virtual void ExpandCore(INavNode node) => _item.EnsureFlyout()?.Open(focusMenu: true);

    protected virtual void CollapseCore(INavNode node) => _item.ItemFlyout?.Close();

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ListItem;

    protected override string? GetNameCore() => base.GetNameCore() ?? _item.Node?.Header as string;

    protected override object? GetProviderCore(Type providerType)
    {
        if ((providerType == typeof(IExpandCollapseProvider) && !_item.HasChildren) ||
            (providerType == typeof(IInvokeProvider) && _item.HasChildren))
        {
            return null;
        }

        return base.GetProviderCore(providerType);
    }

    internal void NotifyExpansionChanged()
    {
        var oldState = _lastState;
        var newState = ExpandCollapseState;
        if (oldState != newState)
        {
            _lastState = newState;
            RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, oldState, newState);
        }
    }

    internal void NotifySelectionChanged(bool oldValue, bool newValue)
    {
        RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, oldValue, newValue);
    }

    private (INavActivationOwner Owner, INavNode Node) GetTarget()
    {
        EnsureEnabled();
        if (_item.Navigation is not INavActivationOwner navigation || _item.Node is not { } node ||
            !navigation.ContainsNode(node))
        {
            throw new InvalidOperationException("The navigation item is no longer available.");
        }

        return (navigation, node);
    }
}
