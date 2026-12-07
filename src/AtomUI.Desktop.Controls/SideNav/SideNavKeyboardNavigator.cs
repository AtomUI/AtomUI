using System.Collections;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The keyboard navigation of a <see cref="SideNav" />. It keeps a keyboard active node that moves over the visible,
/// effectively enabled nodes in display order, and marks the item of that node while the keyboard focus is visible.
/// </summary>
/// <remarks>
/// <para>
/// The visible nodes are read from the entry tree and the expansion state, so the navigator never needs the
/// containers of collapsed branches. The active item is the realized container of the active node; a container that
/// is prepared for that node later takes the mark when it is prepared.
/// </para>
/// <para>
/// The keyboard focus is visible after a key the navigator handles and after the navigation receives focus by Tab or
/// directional navigation; a pointer press, a loss of focus of the navigation itself and a detach hide it. While it
/// is visible a focus outline is drawn on the header of the active item, or on the navigation itself while it owns
/// focus and no node is active.
/// </para>
/// <para>
/// While the navigation is collapsed only the nodes of the rail are visible: the top-level nodes, also those inside
/// top-level groups. A node with entries then opens its flyout instead of expanding, and the keys inside the flyout
/// belong to the menu.
/// </para>
/// </remarks>
internal sealed class SideNavKeyboardNavigator
{
    private readonly SideNav _nav;
    private readonly ManagedFocusOutline _focusOutline = new();
    private INavNode? _activeNode;
    private bool _isFocusVisible;

    public SideNavKeyboardNavigator(SideNav nav)
    {
        _nav = nav;
        // The handler lives as long as the navigation that owns this object, so it is never removed. It also sees
        // presses that the activation transaction handled.
        nav.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetFocusVisible(false),
            RoutingStrategies.Bubble, handledEventsToo: true);
    }

    /// <summary>
    /// The realized container of the keyboard active node, or <see langword="null" /> when no node is active or the
    /// container of the active node does not exist.
    /// </summary>
    public SideNavItem? ActiveItem { get; private set; }

    /// <summary>
    /// Handles a key pressed while the navigation has focus and returns whether the key was used. Up and Down move
    /// over the visible enabled nodes and wrap around; Home and End go to the first and the last of them. Right
    /// expands the active node; Left collapses the active node when it is expanded and otherwise moves to its parent.
    /// Enter and Space activate the active node through <see cref="SideNavActivation.Commit" />. Left and Right are
    /// swapped in a right-to-left layout. While the navigation is collapsed, Right, Enter and Space open the flyout of
    /// an active node with entries and move the focus into it, Enter and Space activate an active leaf, Left is used
    /// without effect, and Escape closes an open flyout. Other keys, and Escape while no flyout is open, are not used.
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

        if (_nav.IsCollapsed && HandleCollapsedKey(key) is { } handled)
        {
            if (handled)
            {
                SetFocusVisible(true);
            }

            return handled;
        }

        switch (key)
        {
            case Key.Down:
                Move(1);
                break;
            case Key.Up:
                Move(-1);
                break;
            case Key.Home:
                SetActiveNode(EnumerateNavigableNodes().FirstOrDefault());
                break;
            case Key.End:
                SetActiveNode(EnumerateNavigableNodes().LastOrDefault());
                break;
            case Key.Right:
                ExpandActiveNode();
                break;
            case Key.Left:
                CollapseOrLeaveActiveNode();
                break;
            case Key.Enter:
            case Key.Space:
                CommitActiveNode();
                break;
            default:
                return false;
        }

        SetFocusVisible(true);
        return true;
    }

    /// <summary>
    /// Makes <paramref name="node" /> the active node and gives the keyboard focus back to the navigation, with the
    /// focus visible. A flyout that the keyboard opened calls it after it closes.
    /// </summary>
    public void ReturnFocus(INavNode node)
    {
        SetActiveNode(IsNavigable(node) ? node : null);
        _nav.Focus(NavigationMethod.Directional);
        SetFocusVisible(true);
    }

    /// <summary>
    /// Shows or hides the keyboard focus indication: the active item mark and the focus outline.
    /// </summary>
    public void SetFocusVisible(bool isVisible)
    {
        if (_isFocusVisible == isVisible)
        {
            return;
        }

        _isFocusVisible = isVisible;
        ActiveItem?.SetCurrentValue(SideNavItem.IsKeyboardActiveProperty, isVisible);
        UpdateFocusOutline();
    }

    /// <summary>
    /// Gives a prepared item the keyboard active mark when <paramref name="node" /> is the active node.
    /// </summary>
    public void ApplyActiveMark(SideNavItem item, INavNode node)
    {
        if (!ReferenceEquals(node, _activeNode) || ReferenceEquals(item, ActiveItem))
        {
            return;
        }

        ActiveItem?.SetCurrentValue(SideNavItem.IsKeyboardActiveProperty, false);
        ActiveItem = item;
        item.SetCurrentValue(SideNavItem.IsKeyboardActiveProperty, _isFocusVisible);
        UpdateFocusOutline();
    }

    /// <summary>
    /// Drops the reference to an item container that is about to be cleared. The active node is kept, so a container
    /// prepared for it later is marked again.
    /// </summary>
    public void Forget(SideNavItem item)
    {
        if (!ReferenceEquals(item, ActiveItem))
        {
            return;
        }

        item.SetCurrentValue(SideNavItem.IsKeyboardActiveProperty, false);
        ActiveItem = null;
        UpdateFocusOutline();
    }

    /// <summary>
    /// Forgets the active node when it can no longer be reached by the keyboard: it left the navigation, an ancestor
    /// collapsed, or it was disabled.
    /// </summary>
    public void Revalidate()
    {
        if (_activeNode is { } node && !IsNavigable(node))
        {
            SetActiveNode(null);
        }
    }

    /// <summary>
    /// Forgets the active node and hides the keyboard focus indication. The owner calls it when it leaves the visual
    /// tree.
    /// </summary>
    public void Reset()
    {
        // The focus indication is dropped first, so forgetting the node cannot move the outline to the navigation.
        _isFocusVisible = false;
        SetActiveNode(null);
        _focusOutline.Hide();
    }

    /// <summary>
    /// Refreshes the focus outline after the focus of the navigation changed.
    /// </summary>
    public void UpdateFocusOutline()
    {
        var target = !_isFocusVisible ? null
            : ActiveItem is { } item ? item.HeaderPart
            : _activeNode is null && _nav.IsFocused ? _nav
            : null;
        if (target is null)
        {
            _focusOutline.Hide();
        }
        else
        {
            _focusOutline.Show(target);
        }
    }

    private void Move(int delta)
    {
        var nodes = EnumerateNavigableNodes().ToList();
        if (nodes.Count == 0)
        {
            SetActiveNode(null);
            return;
        }

        // Without an active node the walk starts from the selected node when it is visible, else at the first node.
        var anchor = GetValidActiveNode() ?? _nav.SelectedItem;
        var index = anchor is null ? -1 : nodes.FindIndex(node => ReferenceEquals(node, anchor));
        SetActiveNode(index < 0 ? nodes[0] : nodes[(index + delta + nodes.Count) % nodes.Count]);
    }

    // The keys whose meaning changes on the rail, or null for the keys that keep the expanded meaning.
    private bool? HandleCollapsedKey(Key key)
    {
        switch (key)
        {
            case Key.Right:
            case Key.Enter:
            case Key.Space:
                if (GetValidActiveNode() is { } node && node.Entries.Any())
                {
                    _nav.FindRealizedItem(node)?.OpenFlyout(focusMenu: true);
                    return true;
                }

                return key == Key.Right ? true : null;
            case Key.Left:
                return true;
            case Key.Escape:
                if (SideNavItemFlyout.CloseOpen(_nav) is { Node: { } openNode })
                {
                    SetActiveNode(IsNavigable(openNode) ? openNode : null);
                    return true;
                }

                return false;
            default:
                return null;
        }
    }

    private void ExpandActiveNode()
    {
        if (GetValidActiveNode() is { } node && node.Entries.Any() && !_nav.IsNodeExpanded(node))
        {
            _nav.SetNodeExpanded(node, true);
        }
    }

    private void CollapseOrLeaveActiveNode()
    {
        if (GetValidActiveNode() is not { } node)
        {
            return;
        }

        if (node.Entries.Any() && _nav.IsNodeExpanded(node))
        {
            _nav.SetNodeExpanded(node, false);
        }
        else if (node.ParentNode is INavNode parent)
        {
            SetActiveNode(parent);
        }
    }

    private void CommitActiveNode()
    {
        if (GetValidActiveNode() is { } node)
        {
            _nav.Activation.Commit(node);
        }
        else
        {
            Move(1);
        }
    }

    private INavNode? GetValidActiveNode()
    {
        return _activeNode is { } node && IsNavigable(node) ? node : null;
    }

    private void SetActiveNode(INavNode? node)
    {
        if (ReferenceEquals(node, _activeNode))
        {
            return;
        }

        _activeNode = node;
        var item = node is null ? null : _nav.FindRealizedItem(node);
        if (!ReferenceEquals(item, ActiveItem))
        {
            ActiveItem?.SetCurrentValue(SideNavItem.IsKeyboardActiveProperty, false);
            ActiveItem = item;
            item?.SetCurrentValue(SideNavItem.IsKeyboardActiveProperty, _isFocusVisible);
        }

        UpdateFocusOutline();
    }

    // A node is reachable while it is in the navigation, every ancestor is expanded and it can be activated. On the
    // rail of a collapsed navigation only top-level nodes are reachable.
    private bool IsNavigable(INavNode node)
    {
        if (!_nav.ContainsNode(node) || !SideNavActivation.IsEffectivelyEnabled(node))
        {
            return false;
        }

        if (_nav.IsCollapsed)
        {
            return node.ParentNode is null;
        }

        for (var parent = node.ParentNode as INavNode; parent is not null; parent = parent.ParentNode as INavNode)
        {
            if (!_nav.IsNodeExpanded(parent))
            {
                return false;
            }
        }

        return true;
    }

    // The visible nodes in display order: entries of groups in place, entries of expanded nodes below their node
    // unless the navigation is collapsed.
    private IEnumerable<INavNode> EnumerateNavigableNodes()
    {
        return EnumerateVisibleNodes(_nav.Items).Where(SideNavActivation.IsEffectivelyEnabled);
    }

    private IEnumerable<INavNode> EnumerateVisibleNodes(IEnumerable entries)
    {
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case INavNode node:
                    yield return node;
                    if (!_nav.IsCollapsed && _nav.IsNodeExpanded(node))
                    {
                        foreach (var child in EnumerateVisibleNodes(node.Entries))
                        {
                            yield return child;
                        }
                    }
                    break;

                case NavGroup group:
                    foreach (var groupedNode in EnumerateVisibleNodes(group.Entries))
                    {
                        yield return groupedNode;
                    }
                    break;
            }
        }
    }
}
