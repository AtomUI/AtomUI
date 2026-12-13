using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The keyboard active node of a navigation control and how it is shown: the mark on the realized item of the node
/// and the focus outline, both only while the keyboard focus is visible. The navigator of the control decides which
/// keys move the node; this object keeps the state.
/// </summary>
/// <remarks>
/// <para>
/// The active item is the realized container of the active node; a container that is prepared for that node later
/// takes the mark when it is prepared. While the focus is visible the outline is drawn on the header of the active
/// item, or on the control itself while it owns focus and no node is active.
/// </para>
/// <para>
/// A pointer press inside the control hides the keyboard focus, also a press that another handler handled.
/// </para>
/// </remarks>
internal sealed class NavKeyboardFocus
{
    private readonly Control _owner;
    private readonly Func<INavNode, INavItem?> _findRealizedItem;
    private readonly Func<INavNode, bool> _isNavigable;
    private readonly ManagedFocusOutline _focusOutline = new();
    private INavNode? _activeNode;
    private bool _isFocusVisible;

    /// <summary>
    /// Creates the keyboard focus state of <paramref name="owner" />.
    /// </summary>
    /// <param name="owner">
    /// The navigation control. It takes the focus back and carries the outline while no node is active.
    /// </param>
    /// <param name="findRealizedItem">
    /// Returns the realized item container of a node, or <see langword="null" />; it creates no container.
    /// </param>
    /// <param name="isNavigable">
    /// Returns whether the keyboard can reach a node now.
    /// </param>
    public NavKeyboardFocus(Control owner,
                            Func<INavNode, INavItem?> findRealizedItem,
                            Func<INavNode, bool> isNavigable)
    {
        _owner            = owner;
        _findRealizedItem = findRealizedItem;
        _isNavigable      = isNavigable;
        // The handler lives as long as the control that owns this object, so it is never removed. It also sees
        // presses that the activation transaction handled.
        owner.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetFocusVisible(false),
            RoutingStrategies.Bubble, handledEventsToo: true);
    }

    /// <summary>
    /// The realized container of the keyboard active node, or <see langword="null" /> when no node is active or the
    /// container of the active node does not exist.
    /// </summary>
    public INavItem? ActiveItem { get; private set; }

    /// <summary>
    /// The active node while the keyboard can still reach it, else <see langword="null" />.
    /// </summary>
    public INavNode? ValidActiveNode => _activeNode is { } node && _isNavigable(node) ? node : null;

    /// <summary>
    /// Makes <paramref name="node" /> the active node and gives the keyboard focus back to the control, with the
    /// focus visible.
    /// </summary>
    public void ReturnFocus(INavNode node)
    {
        SetActiveNode(_isNavigable(node) ? node : null);
        _owner.Focus(NavigationMethod.Directional);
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
        if (ActiveItem is { } item)
        {
            item.IsKeyboardActive = isVisible;
        }

        UpdateFocusOutline();
    }

    /// <summary>
    /// Gives a prepared item the keyboard active mark when <paramref name="node" /> is the active node.
    /// </summary>
    public void ApplyActiveMark(INavItem item, INavNode node)
    {
        if (!ReferenceEquals(node, _activeNode) || ReferenceEquals(item, ActiveItem))
        {
            return;
        }

        if (ActiveItem is { } previous)
        {
            previous.IsKeyboardActive = false;
        }

        ActiveItem            = item;
        item.IsKeyboardActive = _isFocusVisible;
        UpdateFocusOutline();
    }

    /// <summary>
    /// Drops the reference to an item container that is about to be cleared. The active node is kept, so a container
    /// prepared for it later is marked again.
    /// </summary>
    public void Forget(INavItem item)
    {
        if (!ReferenceEquals(item, ActiveItem))
        {
            return;
        }

        item.IsKeyboardActive = false;
        ActiveItem            = null;
        UpdateFocusOutline();
    }

    /// <summary>
    /// Forgets the active node when the keyboard can no longer reach it.
    /// </summary>
    public void Revalidate()
    {
        if (_activeNode is { } node && !_isNavigable(node))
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
        // The focus indication is dropped first, so forgetting the node cannot move the outline to the control.
        _isFocusVisible = false;
        SetActiveNode(null);
        _focusOutline.Hide();
    }

    /// <summary>
    /// Refreshes the focus outline after the focus of the control or the header of the active item changed.
    /// </summary>
    public void UpdateFocusOutline()
    {
        var target = !_isFocusVisible ? null
            : ActiveItem is { } item ? item.HeaderPart
            : _activeNode is null && _owner.IsFocused ? _owner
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

    /// <summary>
    /// Moves the active node by <paramref name="delta" /> over <paramref name="nodes" />, wrapping around. Without a
    /// valid active node the walk starts from <paramref name="fallbackAnchor" /> when it is in the list, else at the
    /// first node.
    /// </summary>
    public void Move(IEnumerable<INavNode> nodes, INavNode? fallbackAnchor, int delta)
    {
        var anchor = ValidActiveNode ?? fallbackAnchor;
        INavNode? first = null;
        INavNode? previous = null;
        foreach (var node in nodes)
        {
            first ??= node;
            if (anchor is not null && previous is not null)
            {
                if (delta > 0 && ReferenceEquals(previous, anchor))
                {
                    SetActiveNode(node);
                    return;
                }

                if (delta < 0 && ReferenceEquals(node, anchor))
                {
                    SetActiveNode(previous);
                    return;
                }
            }

            previous = node;
        }

        SetActiveNode(delta < 0 && ReferenceEquals(first, anchor) ? previous : first);
    }

    /// <summary>
    /// Makes <paramref name="node" /> the active node, or clears it, and moves the mark to its realized item.
    /// </summary>
    public void SetActiveNode(INavNode? node)
    {
        if (ReferenceEquals(node, _activeNode))
        {
            return;
        }

        _activeNode = node;
        var item = node is null ? null : _findRealizedItem(node);
        if (!ReferenceEquals(item, ActiveItem))
        {
            if (ActiveItem is { } previous)
            {
                previous.IsKeyboardActive = false;
            }

            ActiveItem = item;
            if (item is not null)
            {
                item.IsKeyboardActive = _isFocusVisible;
            }
        }

        // The navigation keeps actual keyboard focus. Reveal the header, not the full expanded subtree.
        ActiveItem?.HeaderPart?.BringIntoView();
        UpdateFocusOutline();
    }
}
