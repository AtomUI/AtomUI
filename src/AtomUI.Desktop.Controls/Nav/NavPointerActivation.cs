using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The pointer activation transaction of a navigation control. A primary-button press on an item header only
/// prepares the activation: it records the pending item, shows the pointer-hold background and captures the pointer
/// on the header. A release of the same pointer over that header commits through the commit callback; every other
/// end of the press cancels without calling back.
/// </summary>
/// <remarks>
/// <para>
/// The transaction accepts only headers owned by this navigation. The guard is evaluated at the press and
/// again at the release, so an item that was removed from the owner or disabled during the press cancels.
/// </para>
/// <para>
/// A transaction is cancelled by a release outside the pressed header or of another button, by the loss of the
/// capture, by any other press, also one handled by another control or a second mouse button, by
/// <see cref="Forget" /> of the pressed item, and by the detachment of the owner.
/// </para>
/// <para>
/// The transaction does not move the keyboard focus. The items are not focusable; Avalonia gives the focus to the
/// nearest focusable ancestor of the event source, the owner, when a mouse press or a touch release tunnels.
/// </para>
/// </remarks>
internal sealed class NavPointerActivation
{
    private readonly Control _owner;
    private readonly Action<INavNode> _commit;
    private INavItem? _pressedTarget;
    private IPointer? _pressedPointer;
    private Control? _captureTarget;
    private INavItem? _pointerHoldTarget;

    public NavPointerActivation(Control owner, Action<INavNode> commit)
    {
        _owner = owner;
        _commit = commit;
        // Presses already handled by another control are seen too, so that they still end a pending transaction.
        _owner.AddHandler(InputElement.PointerPressedEvent, HandlePointerPressed, handledEventsToo: true);
        _owner.AddHandler(InputElement.PointerMovedEvent, HandlePointerMoved);
        _owner.AddHandler(InputElement.PointerReleasedEvent, HandlePointerReleased);
        _owner.DetachedFromVisualTree += HandleOwnerDetachedFromVisualTree;
    }

    /// <summary>
    /// Ends the pending transaction, if any, without committing it.
    /// </summary>
    public void Cancel() => EndTransaction(preservePointerHold: false);

    /// <summary>
    /// Drops every reference to <paramref name="target" />, cancelling its pending transaction. The owner calls it
    /// before the container is cleared for recycling.
    /// </summary>
    /// <param name="target">
    /// The item whose container is cleared.
    /// </param>
    public void Forget(INavItem target)
    {
        if (ReferenceEquals(_pressedTarget, target))
        {
            Cancel();
        }
        else if (ReferenceEquals(_pointerHoldTarget, target))
        {
            SetPointerHoldTarget(null);
        }
    }

    // Stop at the first item boundary. A click in a nested navigation must not activate its host.
    private INavItem? FindItemOfHeader(object? source)
    {
        for (var current = source as Visual; current is not null; current = current.GetVisualParent())
        {
            if (current is INavItem)
            {
                return null;
            }

            if (current is Control { TemplatedParent: INavItem item } header &&
                ReferenceEquals(item.HeaderPart, header))
            {
                return ReferenceEquals(item.Navigation, _owner) ? item : null;
            }
        }

        return null;
    }

    // Starts a transaction for the target, replacing any pending one. Nothing is committed until a release of the
    // pointer over the header of the target.
    private void Begin(INavItem target, IPointer pointer)
    {
        Cancel();
        if (target.HeaderPart is not { } header || target.Node is null || !target.IsEffectivelyEnabled)
        {
            return;
        }

        _pressedTarget  = target;
        _pressedPointer = pointer;
        _captureTarget  = header;
        // A lost capture is raised only on the capture target, so the header is subscribed for the duration of the
        // transaction. The hold state is set before the capture so the header never falls back to its default
        // background while the capture changes its pointer-over state.
        header.PointerCaptureLost += HandleCaptureLost;
        SetPointerHoldTarget(target);
        pointer.Capture(header);
    }

    private void HandlePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Handled ||
            e.GetCurrentPoint(_owner).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed ||
            FindItemOfHeader(e.Source) is not { } target)
        {
            // A new press replaces the pending transaction even when it starts none itself, also when another
            // control handled it.
            Cancel();
            return;
        }

        Begin(target, e.Pointer);
        e.Handled = ReferenceEquals(_pressedTarget, target);
    }

    private void HandlePointerMoved(object? sender, PointerEventArgs e)
    {
        if (_pressedTarget is not { } target || !ReferenceEquals(e.Pointer, _pressedPointer))
        {
            return;
        }

        // A mouse reports another button pressed during the hold as a move of the same pointer, not as a press.
        // It is a new press all the same, so it ends the transaction.
        if (e.GetCurrentPoint(_owner).Properties.PointerUpdateKind is PointerUpdateKind.MiddleButtonPressed or
            PointerUpdateKind.RightButtonPressed or PointerUpdateKind.XButton1Pressed or
            PointerUpdateKind.XButton2Pressed)
        {
            Cancel();
            return;
        }

        SetPointerHoldTarget(IsOverHeader(target, e) ? target : null);
    }

    private void HandlePointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_pressedTarget is not { } target || !ReferenceEquals(e.Pointer, _pressedPointer))
        {
            return;
        }

        if (target.Node is not { } node ||
            e.InitialPressMouseButton != MouseButton.Left ||
            !target.IsEffectivelyEnabled ||
            !IsOverHeader(target, e))
        {
            Cancel();
            return;
        }

        // The capture and the transaction fields are released before user code runs, so a command that removes
        // the node or re-enters the owner finds no stale transaction. The hold background stays until the commit
        // and its callbacks finish.
        EndTransaction(preservePointerHold: true);
        e.Handled = true;
        try
        {
            // Capture loss can synchronously recycle the container before the release reaches the model.
            if (ReferenceEquals(target.Navigation, _owner) && ReferenceEquals(target.Node, node) && target.IsEffectivelyEnabled)
            {
                _commit(node);
            }
        }
        finally
        {
            SetPointerHoldTarget(null);
        }
    }

    private void HandleCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (ReferenceEquals(e.Pointer, _pressedPointer))
        {
            Cancel();
        }
    }

    private void HandleOwnerDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e) => Cancel();

    // The end of a transaction first drops the capture-lost subscription and releases the capture, then clears the
    // hold state, so that the header never shows a transparent background in between.
    private void EndTransaction(bool preservePointerHold)
    {
        var pointer       = _pressedPointer;
        var captureTarget = _captureTarget;
        _pressedTarget  = null;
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
            SetPointerHoldTarget(null);
        }
    }

    private void SetPointerHoldTarget(INavItem? target)
    {
        if (ReferenceEquals(_pointerHoldTarget, target))
        {
            return;
        }

        var previousTarget = _pointerHoldTarget;
        _pointerHoldTarget = target;
        if (previousTarget is not null)
        {
            previousTarget.IsPointerHold = false;
        }

        if (target is not null)
        {
            target.IsPointerHold = true;
        }
    }

    // A release commits only over the header of the pressed item. The child items of an expanded node are inside
    // the node's container but not inside its header, so pressing a parent and releasing on a child cancels.
    // IsPointerOver is not used because it is unreliable while the pointer is captured.
    private static bool IsOverHeader(INavItem target, PointerEventArgs e)
    {
        return target.HeaderPart is { } header && header.GetVisualAt(e.GetPosition(header)) is not null;
    }
}
