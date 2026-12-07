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
/// without touching the selection. The keyboard does not commit a node with entries; it only opens the flyout.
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
    public void Commit(INavNode node) =>
        NavNodeActivation.Commit(_nav, node, parent => _nav.FindRealizedItem(parent)?.OpenFlyout(focusMenu: false));

    /// <summary>
    /// Ends the pending transaction, if any, without committing it.
    /// </summary>
    public void Cancel() => _pointerActivation.Cancel();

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
            Commit(node);
        }
    }

    private INavActivationTarget? FindItemOfHeader(object? source)
    {
        return NavPointerActivation.FindItemOfHeader<TopNavItem>(source, item => ReferenceEquals(item.OwnerNav, _nav));
    }
}
