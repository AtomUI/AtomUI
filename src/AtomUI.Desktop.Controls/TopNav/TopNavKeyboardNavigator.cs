using Avalonia.Input;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The keyboard navigation of a <see cref="TopNav" />. It keeps a keyboard active node that moves over the
/// effectively enabled top-level nodes, also those of root groups, in display order, and marks the item of that node
/// while the keyboard focus is visible.
/// </summary>
/// <remarks>
/// <para>
/// The keyboard focus is visible after a key the navigator handles and after the navigation receives focus by Tab or
/// directional navigation; a pointer press, a loss of focus of the navigation itself and a detach hide it. While it
/// is visible a focus outline is drawn on the header of the active item, or on the navigation itself while it owns
/// focus and no node is active.
/// </para>
/// <para>
/// The keys inside an open flyout belong to the menu.
/// </para>
/// </remarks>
internal sealed class TopNavKeyboardNavigator
{
    private readonly TopNav _nav;
    private readonly NavKeyboardFocus _focus;

    public TopNavKeyboardNavigator(TopNav nav)
    {
        _nav   = nav;
        _focus = new NavKeyboardFocus(nav, node => nav.FindRealizedItem(node), IsNavigable);
    }

    /// <summary>
    /// The realized container of the keyboard active node, or <see langword="null" /> when no node is active.
    /// </summary>
    public TopNavItem? ActiveItem => _focus.ActiveItem as TopNavItem;

    /// <summary>
    /// Handles a key pressed while the navigation has focus and returns whether the key was used. Right and Left move
    /// to the next and the previous item and wrap around; they are swapped in a right-to-left layout. Down, Enter and
    /// Space open the flyout of an active node with entries and move the focus into it; Enter and Space activate an
    /// active leaf through <see cref="TopNavActivation.Commit" />. Escape closes an open flyout. Other keys, Down on a
    /// leaf and Escape while no flyout is open are not used.
    /// </summary>
    public bool HandleKey(Key key)
    {
        if (_nav.FlowDirection == FlowDirection.RightToLeft)
        {
            key = key switch
            {
                Key.Left => Key.Right,
                Key.Right => Key.Left,
                _ => key
            };
        }

        var handled = key switch
        {
            Key.Right => Move(1),
            Key.Left => Move(-1),
            Key.Down => OpenActiveFlyout(),
            Key.Enter or Key.Space => ActivateActiveNode(),
            Key.Escape => CloseOpenFlyout(),
            _ => false
        };
        if (handled)
        {
            _focus.SetFocusVisible(true);
        }

        return handled;
    }

    /// <summary>
    /// Makes <paramref name="node" /> the active node and gives the keyboard focus back to the navigation, with the
    /// focus visible. A flyout that the keyboard opened calls it after it closes.
    /// </summary>
    public void ReturnFocus(INavNode node) => _focus.ReturnFocus(node);

    /// <summary>
    /// Shows or hides the keyboard focus indication: the active item mark and the focus outline.
    /// </summary>
    public void SetFocusVisible(bool isVisible) => _focus.SetFocusVisible(isVisible);

    /// <summary>
    /// Gives a prepared item the keyboard active mark when <paramref name="node" /> is the active node.
    /// </summary>
    public void ApplyActiveMark(TopNavItem item, INavNode node) => _focus.ApplyActiveMark(item, node);

    /// <summary>
    /// Drops the reference to an item container that is about to be cleared. The active node is kept, so a container
    /// prepared for it later is marked again.
    /// </summary>
    public void Forget(TopNavItem item) => _focus.Forget(item);

    /// <summary>
    /// Forgets the active node when it can no longer be reached by the keyboard: it left the navigation or it was
    /// disabled.
    /// </summary>
    public void Revalidate() => _focus.Revalidate();

    /// <summary>
    /// Forgets the active node and hides the keyboard focus indication. The owner calls it when it leaves the visual
    /// tree.
    /// </summary>
    public void Reset() => _focus.Reset();

    /// <summary>
    /// Refreshes the focus outline after the focus of the navigation changed.
    /// </summary>
    public void UpdateFocusOutline() => _focus.UpdateFocusOutline();

    // Without an active node the walk starts from the top-level node of the selection, else at the first node.
    private bool Move(int delta)
    {
        _focus.Move(EnumerateNavigableNodes().ToList(), TopLevelNodeOf(_nav.SelectedItem), delta);
        return true;
    }

    private bool OpenActiveFlyout()
    {
        return _focus.ValidActiveNode is { } node && node.Entries.Any() &&
               _nav.FindRealizedItem(node)?.OpenFlyout(focusMenu: true) == true;
    }

    // Enter and Space never commit a node with entries: they only open its flyout, also when it cannot open.
    private bool ActivateActiveNode()
    {
        if (_focus.ValidActiveNode is not { } node)
        {
            return Move(1);
        }

        if (node.Entries.Any())
        {
            OpenActiveFlyout();
        }
        else
        {
            _nav.Activation.Commit(node);
        }

        return true;
    }

    private bool CloseOpenFlyout()
    {
        if (NavItemFlyout.CloseOpen(_nav.EnumerateRealizedItems()) is not TopNavItem { Node: { } openNode })
        {
            return false;
        }

        _focus.SetActiveNode(IsNavigable(openNode) ? openNode : null);
        return true;
    }

    // A node is reachable while it is a top-level node of the navigation and it can be activated.
    private bool IsNavigable(INavNode node)
    {
        return node.ParentNode is not INavNode && _nav.ContainsNode(node) && NavEntryGraph.IsEffectivelyEnabled(node);
    }

    private IEnumerable<INavNode> EnumerateNavigableNodes()
    {
        return NavEntryGraph.EnumerateNodes(_nav.Items).Where(NavEntryGraph.IsEffectivelyEnabled);
    }

    private static INavNode? TopLevelNodeOf(INavNode? node)
    {
        while (node?.ParentNode is INavNode parent)
        {
            node = parent;
        }

        return node;
    }
}
