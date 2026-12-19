using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

public sealed partial class AdaptivePane
{
    private HashSet<IPointer>? _pressedPointers;

    internal bool IsClosing { get; set; }

    internal void MoveFocusOutside()
    {
        if (!IsKeyboardFocusWithin || TopLevel.GetTopLevel(this) is not { } root)
        {
            return;
        }

        if (TryFocus(FocusFallback, root))
        {
            return;
        }

        var manager = root.FocusManager;
        // Custom navigation and cyclic tab groups may return a candidate already visited.
        var visited = new HashSet<IInputElement>();
        var candidate = manager.GetFocusedElement();
        while (candidate != null && visited.Add(candidate))
        {
            candidate = manager.FindNextElement(NavigationDirection.Next,
                new FindNextElementOptions { FocusedElement = candidate });
            if (TryFocus(candidate as InputElement, root))
            {
                return;
            }
        }

        manager.Focus(null);
    }

    private static bool TryFocus(InputElement? target, TopLevel root)
    {
        if (target is not { Focusable: true, IsEffectivelyVisible: true, IsEffectivelyEnabled: true } ||
            TopLevel.GetTopLevel(target) != root)
        {
            return false;
        }

        for (Visual? current = target; current != null; current = current.GetVisualParent())
        {
            if (current is AdaptivePane { IsClosing: true })
            {
                return false;
            }
        }

        return target.Focus(NavigationMethod.Tab);
    }

    private void HandlePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        (_pressedPointers ??= []).Add(e.Pointer);
    }

    private void HandlePointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _pressedPointers?.Remove(e.Pointer);
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        _pressedPointers?.Remove(e.Pointer);
        base.OnPointerCaptureLost(e);
    }

    private void ReleaseCaptures()
    {
        // Capture(null) can synchronously raise PointerCaptureLost on this same pane.
        var pointers = _pressedPointers;
        _pressedPointers = null;
        if (pointers == null)
        {
            return;
        }

        foreach (var pointer in pointers)
        {
            if (pointer.Captured is Visual target && (target == this || this.IsVisualAncestorOf(target)))
            {
                pointer.Capture(null);
            }
        }
    }
}
