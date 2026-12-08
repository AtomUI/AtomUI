namespace AtomUI.Desktop.Controls;

/// <summary>
/// The item activation of a <see cref="TopNav" />. A primary-button press on an item header only prepares the
/// activation; the <see cref="NavPointerActivation" /> that this object owns runs that pointer transaction, and a
/// release of the same pointer over that header commits through <see cref="Commit" />. Every other end of the press
/// cancels without changing the selection, running a command or raising an event.
/// </summary>
/// <remarks>
/// <see cref="Commit" /> is the single entry of user activation, shared by pointer release, keyboard activation of a
/// leaf and leaves chosen in a flyout. A leaf commits the selection, raises <c>NodeSelected</c>, runs the node
/// <c>Command</c> and raises <c>ItemClick</c>, stopping as soon as <see cref="TopNav.SelectedItem" /> no longer holds
/// the node. A top-level node with entries opens its flyout, runs its <c>Command</c> and raises <c>ItemClick</c>
/// without touching the selection; a pointer click on it while its flyout is open closes the flyout instead. The
/// keyboard does not commit a node with entries; it only opens the flyout.
/// </remarks>
internal sealed class TopNavActivation
{
    private readonly TopNav _nav;
    private readonly NavPointerActivation _pointerActivation;

    public TopNavActivation(TopNav nav)
    {
        _nav               = nav;
        _pointerActivation = new NavPointerActivation(nav, FindItemOfHeader, CanActivate, CommitPointerActivation);
        // The handlers live as long as the navigation that owns this object, so they are never removed.
        _pointerActivation.Attach();
    }

    /// <summary>
    /// Activates <paramref name="node" /> as the user would, through <see cref="NavNodeActivation.Commit" />. The action
    /// of a node with entries opens its flyout.
    /// </summary>
    public void Commit(INavNode node) => Commit(node, toggleFlyout: false);

    // A pointer click on the header of a node whose flyout is open closes the flyout instead of opening it.
    private void Commit(INavNode node, bool toggleFlyout) =>
        NavNodeActivation.Commit(_nav, node, parent =>
        {
            if (_nav.FindRealizedItem(parent) is not { } item)
            {
                return;
            }

            if (toggleFlyout && item.ItemFlyout is { IsOpen: true } itemFlyout)
            {
                itemFlyout.Close();
            }
            else
            {
                item.OpenFlyout(focusMenu: false);
            }
        });

    /// <summary>
    /// Drops every reference to <paramref name="item" />, cancelling its pending transaction. The owner calls it
    /// before the container is cleared for recycling.
    /// </summary>
    public void Forget(TopNavItem item) => _pointerActivation.Forget(item);

    // A pressed item can be activated while it still belongs to this navigation and is effectively enabled.
    private bool CanActivate(INavActivationTarget target)
    {
        return target is TopNavItem item && ReferenceEquals(item.OwnerNav, _nav) && item.IsEffectivelyEnabled;
    }

    private void CommitPointerActivation(INavActivationTarget target)
    {
        // A node unbound from the item while the capture was released commits nothing.
        if (target.Node is { } node)
        {
            Commit(node, toggleFlyout: true);
        }
    }

    private INavActivationTarget? FindItemOfHeader(object? source)
    {
        return NavPointerActivation.FindItemOfHeader<TopNavItem>(source, item => ReferenceEquals(item.OwnerNav, _nav));
    }
}
