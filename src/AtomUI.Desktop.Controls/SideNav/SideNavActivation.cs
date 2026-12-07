using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The item activation transaction of a <see cref="SideNav" />. A primary-button press on an item header only
/// prepares the activation: it records the pending item, shows the pointer-hold background and captures the pointer
/// on the header. A release of the same pointer over that header commits through <see cref="Commit" />; every other
/// end of the press cancels without changing the selection, running a command or raising an event.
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
    private SideNavItem? _pressedItem;
    private IPointer? _pressedPointer;
    private Control? _captureTarget;
    private SideNavItem? _pointerHoldItem;

    public SideNavActivation(SideNav nav)
    {
        _nav = nav;
        // The handlers live as long as the navigation that owns this object, so they are never removed.
        // Presses already handled by another control are seen too, so that they still end a pending transaction.
        nav.AddHandler(InputElement.PointerPressedEvent, HandlePointerPressed, handledEventsToo: true);
        nav.AddHandler(InputElement.PointerMovedEvent, HandlePointerMoved);
        nav.AddHandler(InputElement.PointerReleasedEvent, HandlePointerReleased);
        nav.DetachedFromVisualTree += (_, _) => Cancel();
    }

    /// <summary>
    /// Starts a transaction for <paramref name="item" />, replacing any pending one. Nothing is committed until a
    /// release of <paramref name="pointer" /> over the header of the item.
    /// </summary>
    public void Begin(SideNavItem item, IPointer pointer)
    {
        Cancel();
        if (item.HeaderPart is not { } header ||
            !ReferenceEquals(item.OwnerNav, _nav) ||
            item.Node is null ||
            !item.IsEffectivelyEnabled)
        {
            return;
        }

        _pressedItem    = item;
        _pressedPointer = pointer;
        _captureTarget  = header;
        // A lost capture is raised only on the capture target, so the header is subscribed for the duration of the
        // transaction. The hold state is set before the capture so the header never falls back to its default
        // background while the capture changes its pointer-over state.
        header.PointerCaptureLost += HandleCaptureLost;
        SetPointerHoldItem(item);
        pointer.Capture(header);
        item.Focus();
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
    public void Cancel() => EndTransaction(preservePointerHold: false);

    /// <summary>
    /// Drops every reference to <paramref name="item" />, cancelling its pending transaction. The owner calls it
    /// before the container is cleared for recycling.
    /// </summary>
    public void Forget(SideNavItem item)
    {
        if (ReferenceEquals(_pressedItem, item))
        {
            Cancel();
        }
        else if (ReferenceEquals(_pointerHoldItem, item))
        {
            SetPointerHoldItem(null);
        }
    }

    private void HandlePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Handled ||
            e.GetCurrentPoint(_nav).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed ||
            FindItemOfHeader(e.Source as Visual) is not { } item)
        {
            // A new press replaces the pending transaction even when it starts none itself, also when another
            // control handled it.
            Cancel();
            return;
        }

        Begin(item, e.Pointer);
        e.Handled = ReferenceEquals(_pressedItem, item);
    }

    private void HandlePointerMoved(object? sender, PointerEventArgs e)
    {
        if (_pressedItem is not { } item || !ReferenceEquals(e.Pointer, _pressedPointer))
        {
            return;
        }

        // A mouse reports another button pressed during the hold as a move of the same pointer, not as a press.
        // It is a new press all the same, so it ends the transaction.
        if (e.GetCurrentPoint(_nav).Properties.PointerUpdateKind is PointerUpdateKind.MiddleButtonPressed or
            PointerUpdateKind.RightButtonPressed or PointerUpdateKind.XButton1Pressed or
            PointerUpdateKind.XButton2Pressed)
        {
            Cancel();
            return;
        }

        SetPointerHoldItem(IsOverHeader(item, e) ? item : null);
    }

    private void HandlePointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_pressedItem is not { } item || !ReferenceEquals(e.Pointer, _pressedPointer))
        {
            return;
        }

        var node = item.Node;
        if (node is null ||
            e.InitialPressMouseButton != MouseButton.Left ||
            !ReferenceEquals(item.OwnerNav, _nav) ||
            !item.IsEffectivelyEnabled ||
            !IsOverHeader(item, e))
        {
            Cancel();
            return;
        }

        // The capture and the transaction fields are released before user code runs, so a command that removes
        // the node or re-enters the navigation finds no stale transaction. The hold background stays until the
        // commit and its callbacks finish.
        EndTransaction(preservePointerHold: true);
        e.Handled = true;
        try
        {
            Commit(node);
        }
        finally
        {
            SetPointerHoldItem(null);
        }
    }

    private void HandleCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (ReferenceEquals(e.Pointer, _pressedPointer))
        {
            Cancel();
        }
    }

    private void EndTransaction(bool preservePointerHold)
    {
        var pointer       = _pressedPointer;
        var captureTarget = _captureTarget;
        _pressedItem    = null;
        _pressedPointer = null;
        _captureTarget  = null;
        if (captureTarget is not null)
        {
            captureTarget.PointerCaptureLost -= HandleCaptureLost;
        }

        // A capture that the platform already moved to another control belongs to that control.
        if (pointer is not null && ReferenceEquals(pointer.Captured, captureTarget))
        {
            pointer.Capture(null);
        }

        if (!preservePointerHold)
        {
            SetPointerHoldItem(null);
        }
    }

    private void SetPointerHoldItem(SideNavItem? item)
    {
        if (ReferenceEquals(_pointerHoldItem, item))
        {
            return;
        }

        var previousItem = _pointerHoldItem;
        _pointerHoldItem = item;
        previousItem?.SetCurrentValue(SideNavItem.IsPointerHoldProperty, false);
        item?.SetCurrentValue(SideNavItem.IsPointerHoldProperty, true);
    }

    private SideNavItem? FindItemOfHeader(Visual? source)
    {
        for (var current = source; current is not null; current = current.GetVisualParent())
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

    // A release commits only over the header of the pressed item. The child items of an expanded node are inside
    // the node's container but not inside its header, so pressing a parent and releasing on a child cancels.
    // IsPointerOver is not used because it is unreliable while the pointer is captured.
    private static bool IsOverHeader(SideNavItem item, PointerEventArgs e)
    {
        return item.HeaderPart is { } header && header.GetVisualAt(e.GetPosition(header)) is not null;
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
