using Avalonia.Input;
using Avalonia.Interactivity;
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
    private readonly ManagedFocusOutline _focusOutline = new();
    private INavNode? _activeNode;
    private bool _isFocusVisible;

    public TopNavKeyboardNavigator(TopNav nav)
    {
        _nav = nav;
        // The handler lives as long as the navigation that owns this object, so it is never removed. It also sees
        // presses that the activation transaction handled.
        nav.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetFocusVisible(false),
            RoutingStrategies.Bubble, handledEventsToo: true);
    }

    /// <summary>
    /// The realized container of the keyboard active node, or <see langword="null" /> when no node is active.
    /// </summary>
    public TopNavItem? ActiveItem { get; private set; }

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
            Key.Enter or Key.Space => OpenActiveFlyout() || CommitActiveNode(),
            Key.Escape => CloseOpenFlyout(),
            _ => false
        };
        if (handled)
        {
            SetFocusVisible(true);
        }

        return handled;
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
        ActiveItem?.SetCurrentValue(TopNavItem.IsKeyboardActiveProperty, isVisible);
        UpdateFocusOutline();
    }

    /// <summary>
    /// Gives a prepared item the keyboard active mark when <paramref name="node" /> is the active node.
    /// </summary>
    public void ApplyActiveMark(TopNavItem item, INavNode node)
    {
        if (!ReferenceEquals(node, _activeNode) || ReferenceEquals(item, ActiveItem))
        {
            return;
        }

        ActiveItem?.SetCurrentValue(TopNavItem.IsKeyboardActiveProperty, false);
        ActiveItem = item;
        item.SetCurrentValue(TopNavItem.IsKeyboardActiveProperty, _isFocusVisible);
        UpdateFocusOutline();
    }

    /// <summary>
    /// Drops the reference to an item container that is about to be cleared. The active node is kept, so a container
    /// prepared for it later is marked again.
    /// </summary>
    public void Forget(TopNavItem item)
    {
        if (!ReferenceEquals(item, ActiveItem))
        {
            return;
        }

        item.SetCurrentValue(TopNavItem.IsKeyboardActiveProperty, false);
        ActiveItem = null;
        UpdateFocusOutline();
    }

    /// <summary>
    /// Forgets the active node when it can no longer be reached by the keyboard: it left the navigation or it was
    /// disabled.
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

    private bool Move(int delta)
    {
        var nodes = EnumerateNavigableNodes().ToList();
        if (nodes.Count == 0)
        {
            SetActiveNode(null);
            return true;
        }

        // Without an active node the walk starts from the selected top-level node, else at the first node.
        var anchor = GetValidActiveNode() ?? TopLevelNodeOf(_nav.SelectedItem);
        var index = anchor is null ? -1 : nodes.FindIndex(node => ReferenceEquals(node, anchor));
        SetActiveNode(index < 0 ? nodes[0] : nodes[(index + delta + nodes.Count) % nodes.Count]);
        return true;
    }

    private bool OpenActiveFlyout()
    {
        return GetValidActiveNode() is { } node && node.Entries.Any() &&
               _nav.FindRealizedItem(node)?.OpenFlyout(focusMenu: true) == true;
    }

    private bool CommitActiveNode()
    {
        if (GetValidActiveNode() is { } node)
        {
            _nav.Activation.Commit(node);
        }
        else
        {
            Move(1);
        }

        return true;
    }

    private bool CloseOpenFlyout()
    {
        if (NavItemFlyout.CloseOpen(_nav.EnumerateRealizedItems()) is not TopNavItem { Node: { } openNode })
        {
            return false;
        }

        SetActiveNode(IsNavigable(openNode) ? openNode : null);
        return true;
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
            ActiveItem?.SetCurrentValue(TopNavItem.IsKeyboardActiveProperty, false);
            ActiveItem = item;
            item?.SetCurrentValue(TopNavItem.IsKeyboardActiveProperty, _isFocusVisible);
        }

        UpdateFocusOutline();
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
