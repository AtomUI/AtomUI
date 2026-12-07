using Avalonia;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The item activation of a <see cref="SideNav" />. A primary-button press on an item header only prepares the
/// activation; the <see cref="NavPointerActivation" /> that this object owns runs that pointer transaction, and a
/// release of the same pointer over that header commits through <see cref="Commit" />. Every other end of the press
/// cancels without changing the selection, running a command or raising an event.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Commit" /> is the single entry of user activation, shared by pointer release, keyboard activation and
/// item choices made in a flyout. A leaf commits the selection, raises <c>NodeSelected</c>, runs the node
/// <c>Command</c> and raises <c>ItemClick</c>, stopping as soon as <see cref="SideNav.SelectedItem" /> no longer holds
/// the node. A node with entries performs its expansion action, runs its <c>Command</c> and raises <c>ItemClick</c>
/// without touching the selection: the action toggles its expansion, or, on the rail of a collapsed navigation, opens
/// its flyout and leaves the hidden expansion unchanged. The keyboard does not commit a parent on the rail; it only
/// opens the flyout.
/// </para>
/// </remarks>
internal sealed class SideNavActivation
{
    private readonly SideNav _nav;
    private readonly NavPointerActivation _pointerActivation;

    public SideNavActivation(SideNav nav)
    {
        _nav               = nav;
        _pointerActivation = new NavPointerActivation(nav, FindItemOfHeader, CanActivate, CommitPointerActivation);
        // The handlers live as long as the navigation that owns this object, so they are never removed.
        _pointerActivation.Attach();
    }

    /// <summary>
    /// Activates <paramref name="node" /> as the user would. It does nothing when the node is not in the navigation
    /// or is not effectively enabled, as <see cref="IsEffectivelyEnabled" /> decides.
    /// </summary>
    public void Commit(INavNode node)
    {
        if (!_nav.ContainsNode(node) || !IsEffectivelyEnabled(node))
        {
            return;
        }

        if (node.Entries.Any())
        {
            // The expansion action of a parent. On the rail of a collapsed navigation it opens the flyout of the
            // node and leaves the hidden expansion as it is.
            if (_nav.IsCollapsed)
            {
                _nav.FindRealizedItem(node)?.OpenFlyout(focusMenu: false);
            }
            else
            {
                _nav.SetNodeExpanded(node, !_nav.IsNodeExpanded(node));
            }
        }
        else if (!_nav.CommitSelection(node))
        {
            return;
        }

        if (node.Command is { } command && command.CanExecute(node.CommandParameter))
        {
            command.Execute(node.CommandParameter);
        }

        _nav.RaiseItemClick(node);
    }

    /// <summary>
    /// Ends the pending transaction, if any, without committing it.
    /// </summary>
    public void Cancel() => _pointerActivation.Cancel();

    /// <summary>
    /// Drops every reference to <paramref name="item" />, cancelling its pending transaction. The owner calls it
    /// before the container is cleared for recycling.
    /// </summary>
    public void Forget(SideNavItem item) => _pointerActivation.Forget(item);

    // A pressed item can be activated while it still belongs to this navigation and is effectively enabled.
    private bool CanActivate(INavActivationTarget target)
    {
        return target is SideNavItem item && ReferenceEquals(item.OwnerNav, _nav) && item.IsEffectivelyEnabled;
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
        for (var current = source as Visual; current is not null; current = current.GetVisualParent())
        {
            if (current is SideNavItem)
            {
                // The source is inside an item but outside its header, such as the area of its child items.
                return null;
            }

            if (current is SideNavItemHeader header &&
                header.TemplatedParent is SideNavItem item &&
                ReferenceEquals(item.HeaderPart, header))
            {
                return ReferenceEquals(item.OwnerNav, _nav) ? item : null;
            }
        }

        return null;
    }

    /// <summary>
    /// Returns whether <paramref name="node" /> can be activated: neither the node nor one of its ancestors is
    /// disabled or has a command that cannot execute. These are the conditions that disable an item, either its own
    /// or through the disabled item of an ancestor.
    /// </summary>
    internal static bool IsEffectivelyEnabled(INavNode node)
    {
        for (INavNode? current = node; current is not null; current = current.ParentNode as INavNode)
        {
            if (!current.IsEnabled || current.Command?.CanExecute(current.CommandParameter) == false)
            {
                return false;
            }
        }

        return true;
    }
}
