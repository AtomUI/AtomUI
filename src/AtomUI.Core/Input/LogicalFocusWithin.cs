using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Input;

/// <summary>
/// Tracks logical keyboard focus containment across a control's visual tree and any popups
/// (<see cref="OverlayPopupHost" /> or <see cref="PopupRoot" />) owned by that control.
/// </summary>
internal static class LogicalFocusWithin
{
    /// <summary>
    /// Marks a control as the logical focus scope host for descendant template frames (for example
    /// <c>AutoComplete</c> or <c>Mentions</c>, whose popup lives on the outer host rather than on the inner text input).
    /// </summary>
    internal static readonly AttachedProperty<bool> IsScopeHostProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("IsScopeHost", typeof(LogicalFocusWithin));

    internal static bool GetIsScopeHost(Control element) => element.GetValue(IsScopeHostProperty);

    internal static void SetIsScopeHost(Control element, bool value) => element.SetValue(IsScopeHostProperty, value);

    /// <summary>
    /// Determines whether <paramref name="element" /> lies inside <paramref name="scopeRoot" /> or inside any
    /// popup host owned by <paramref name="scopeRoot" /> (including nested popups).
    /// </summary>
    internal static bool IsElementWithinScope(Visual scopeRoot, IInputElement? element)
    {
        var current = element as Visual;
        var depth   = 0;
        while (current is not null && depth++ < 256)
        {
            if (ReferenceEquals(current, scopeRoot))
            {
                return true;
            }

            if (current is OverlayPopupHost or PopupRoot)
            {
                current = ((StyledElement)current).Parent as Visual;
                continue;
            }

            if (current is Popup popup)
            {
                current = popup.GetVisualParent() ?? popup.PlacementTarget;
                continue;
            }

            current = current.GetVisualParent();
        }

        return false;
    }
}

/// <summary>
/// Observes keyboard focus within a logical scope root (its visual subtree plus any owned popups) and notifies
/// listeners only when focus truly enters or leaves the scope, avoiding transient <c>true -&gt; false -&gt; true</c>
/// drops across popup visual-tree boundaries.
/// </summary>
internal sealed class LogicalFocusWithinTracker : IDisposable
{
    private readonly Control _scopeRoot;
    private readonly Action<bool> _onChanged;
    private InputElement? _trackedFocusedElement;
    private bool _isFocusWithin;
    private bool _disposed;

    internal LogicalFocusWithinTracker(Control scopeRoot, Action<bool> onChanged)
    {
        _scopeRoot = scopeRoot;
        _onChanged = onChanged;

        _scopeRoot.AddHandler(InputElement.GotFocusEvent, HandleScopeGotFocus, RoutingStrategies.Bubble, handledEventsToo: true);
        _scopeRoot.AttachedToVisualTree   += HandleAttachedToVisualTree;
        _scopeRoot.DetachedFromVisualTree += HandleDetachedFromVisualTree;

        if (_scopeRoot.IsAttachedToVisualTree())
        {
            ReconcileCurrentFocus();
        }
    }

    internal bool IsFocusWithin => _isFocusWithin;

    internal void ReconcileCurrentFocus()
    {
        if (_disposed)
        {
            return;
        }

        var focused = _scopeRoot.GetOwningTopLevel()?.FocusManager?.GetFocusedElement();
        if (focused is InputElement inputElement && LogicalFocusWithin.IsElementWithinScope(_scopeRoot, inputElement))
        {
            TrackFocusedElement(inputElement);
            SetIsFocusWithin(true);
        }
        else
        {
            UntrackFocusedElement();
            SetIsFocusWithin(false);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        UntrackFocusedElement();
        _scopeRoot.RemoveHandler(InputElement.GotFocusEvent, HandleScopeGotFocus);
        _scopeRoot.AttachedToVisualTree   -= HandleAttachedToVisualTree;
        _scopeRoot.DetachedFromVisualTree -= HandleDetachedFromVisualTree;
    }

    private void HandleAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ReconcileCurrentFocus();
    }

    private void HandleDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        UntrackFocusedElement();
        SetIsFocusWithin(false);
    }

    private void HandleScopeGotFocus(object? sender, FocusChangedEventArgs e)
    {
        if (_disposed)
        {
            return;
        }

        // Class handlers (such as ComboBox.OnGotFocus forwarding to PART_EditableTextBox) may redirect
        // focus re-entrantly before this instance handler runs; always track the live focused element.
        ReconcileCurrentFocus();
    }

    private void HandleTrackedElementLostFocus(object? sender, FocusChangedEventArgs e)
    {
        var tracked = _trackedFocusedElement;
        if (_disposed || tracked is null || !ReferenceEquals(sender, tracked))
        {
            return;
        }

        // LostFocus bubbles, so ignore notifications originating from descendants of the tracked element.
        if (!ReferenceEquals(e.Source, tracked))
        {
            return;
        }

        var liveFocused = _scopeRoot.GetOwningTopLevel()?.FocusManager?.GetFocusedElement() ?? e.NewFocusedElement;
        if (liveFocused is InputElement nextFocused &&
            !ReferenceEquals(nextFocused, tracked) &&
            LogicalFocusWithin.IsElementWithinScope(_scopeRoot, nextFocused))
        {
            // Focus remained within the same logical scope (including host <-> owned popup transitions).
            // Transfer tracking directly without pulsing IsFocusWithin to false.
            TrackFocusedElement(nextFocused);
            SetIsFocusWithin(true);
        }
        else if (ReferenceEquals(liveFocused, tracked) && tracked.IsFocused)
        {
            SetIsFocusWithin(true);
        }
        else
        {
            UntrackFocusedElement();
            SetIsFocusWithin(false);
        }
    }

    private void TrackFocusedElement(InputElement element)
    {
        if (ReferenceEquals(_trackedFocusedElement, element))
        {
            return;
        }

        UntrackFocusedElement();
        _trackedFocusedElement = element;
        _trackedFocusedElement.AddHandler(InputElement.LostFocusEvent, HandleTrackedElementLostFocus, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    private void UntrackFocusedElement()
    {
        if (_trackedFocusedElement is not null)
        {
            _trackedFocusedElement.RemoveHandler(InputElement.LostFocusEvent, HandleTrackedElementLostFocus);
            _trackedFocusedElement = null;
        }
    }

    private void SetIsFocusWithin(bool value)
    {
        if (_isFocusWithin == value)
        {
            return;
        }

        _isFocusWithin = value;
        _onChanged(value);
    }
}
