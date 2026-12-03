using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal static class DetachedTitleBarPopupSupport
{
    internal static IDisposable? UpdateDismissRoot(
        Control owner,
        IDisposable? current,
        Func<bool> isOpen,
        Action dismiss)
    {
        return UpdateDismissRoot(
            owner,
            current,
            isOpen,
            dismiss,
            control => owner.IsLogicalAncestorOf(control));
    }

    internal static IDisposable? UpdateDismissRoot(
        Control owner,
        IDisposable? current,
        Func<bool> isOpen,
        Action dismiss,
        Func<ILogical, bool> isInside)
    {
        if (!TryResolveHostWindow(owner, out var hostWindow))
        {
            current?.Dispose();
            return null;
        }

        if (current is DismissRootRegistration registration &&
            registration.Matches(owner, hostWindow))
        {
            return current;
        }

        current?.Dispose();
        return new DismissRootRegistration(owner, hostWindow, isOpen, dismiss, isInside);
    }

    internal static void ClearDismissRoot(ref IDisposable? current)
    {
        current?.Dispose();
        current = null;
    }

    internal static bool TryResolveHostWindow(Control control, out Window hostWindow)
    {
        hostWindow = null!;
        if (TopLevel.GetTopLevel(control) is not null)
        {
            return false;
        }

        var titleBar = control.FindLogicalAncestorOfType<WindowTitleBar>() ??
                       control.FindAncestorOfType<WindowTitleBar>();
        var window = titleBar?.HostWindow;
        if (window is not { IsCsdEnabled: true })
        {
            return false;
        }

        hostWindow = window;
        return true;
    }

    // Bounds of the anchor in host coordinates, as Avalonia derives them for an ordinary target. A right-to-left
    // anchor is mirrored, so its local origin is its visual top-right corner and both corners are mapped.
    private static bool TryCreatePlacementRect(Control anchor, TopLevel host, out Rect placementRect)
    {
        var bounds = new Rect(anchor.Bounds.Size);
        if (anchor.TransformToVisual(host) is { } transform)
        {
            placementRect = bounds.TransformToAABB(transform);
            return true;
        }

        try
        {
            var first  = host.PointToClient(anchor.PointToScreen(bounds.TopLeft));
            var second = host.PointToClient(anchor.PointToScreen(bounds.BottomRight));
            placementRect = new Rect(first, second).Normalize();
            return true;
        }
        catch (ArgumentException)
        {
            placementRect = default;
            return false;
        }
    }

    /// <summary>
    /// Stands the owning TopLevel in for a placement anchor inside drawn window decorations for one open session.
    /// Avalonia resolves the popup host from <c>PlacementTarget</c> with <c>TopLevel.GetTopLevel</c>, which
    /// finds nothing for the title bar, so the popup would stay requested and never show. The redirect sets
    /// <c>PlacementTarget</c> to the TopLevel and carries the anchor bounds in <c>PlacementRect</c>; disposing it
    /// restores both values.
    /// </summary>
    internal sealed class AnchorRedirect : IDisposable
    {
        private readonly Popup _popup;
        private readonly bool _hadTarget;
        private readonly Control? _target;
        private readonly bool _hadRect;
        private readonly Rect? _rect;
        private bool _isDisposed;

        private AnchorRedirect(Popup popup, Control anchor, TopLevel host)
        {
            _popup     = popup;
            Anchor     = anchor;
            Host       = host;
            _hadTarget = popup.IsSet(Popup.PlacementTargetProperty);
            _target    = popup.PlacementTarget;
            _hadRect   = popup.IsSet(Popup.PlacementRectProperty);
            _rect      = popup.PlacementRect;
        }

        /// <summary>
        /// The control the popup is placed against.
        /// </summary>
        public Control Anchor { get; }

        /// <summary>
        /// The TopLevel that hosts the decorations around the anchor.
        /// </summary>
        public TopLevel Host { get; }

        /// <summary>
        /// Returns a redirect for an anchor that sits in drawn window decorations, or <see langword="null" /> when
        /// the anchor resolves its TopLevel itself or belongs to none.
        /// </summary>
        public static AnchorRedirect? TryCreate(Popup popup, Control? anchor)
        {
            if (anchor is null ||
                TopLevel.GetTopLevel(anchor) is not null ||
                anchor.GetOwningTopLevel() is not { } host)
            {
                return null;
            }

            return new AnchorRedirect(popup, anchor, host);
        }

        /// <summary>
        /// Points the popup at the TopLevel and the anchor bounds within it.
        /// </summary>
        public void Apply()
        {
            _popup.SetCurrentValue(Popup.PlacementTargetProperty, Host);
            Update();
        }

        /// <summary>
        /// Moves the placement rectangle to the current anchor bounds, which repositions an open popup.
        /// </summary>
        public void Update()
        {
            if (!_isDisposed &&
                TryCreatePlacementRect(Anchor, Host, out var rect) &&
                _popup.PlacementRect != rect)
            {
                _popup.SetCurrentValue(Popup.PlacementRectProperty, rect);
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Restore(Popup.PlacementTargetProperty, _hadTarget, _target);
            Restore(Popup.PlacementRectProperty, _hadRect, _rect);
        }

        private void Restore<T>(StyledProperty<T> property, bool hadValue, T value)
        {
            if (hadValue)
            {
                _popup.SetCurrentValue(property, value);
            }
            else
            {
                _popup.ClearValue(property);
            }
        }
    }

    private sealed class DismissRootRegistration : IDisposable
    {
        private readonly Control _owner;
        private readonly Window _root;
        private readonly Func<bool> _isOpen;
        private readonly Action _dismiss;
        private readonly Func<ILogical, bool> _isInside;
        private bool _isDisposed;

        public DismissRootRegistration(
            Control owner,
            Window root,
            Func<bool> isOpen,
            Action dismiss,
            Func<ILogical, bool> isInside)
        {
            _owner    = owner;
            _root     = root;
            _isOpen   = isOpen;
            _dismiss  = dismiss;
            _isInside = isInside;
            _root.AddHandler(InputElement.PointerPressedEvent,
                HandleRootPointerPressed,
                RoutingStrategies.Tunnel);
            _root.Deactivated += HandleRootDeactivated;
        }

        public bool Matches(Control owner, Window root)
        {
            return ReferenceEquals(_owner, owner) &&
                   ReferenceEquals(_root, root);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _root.RemoveHandler(InputElement.PointerPressedEvent, HandleRootPointerPressed);
            _root.Deactivated -= HandleRootDeactivated;
            _isDisposed = true;
        }

        private void HandleRootPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (_isOpen() &&
                e.Source is ILogical control &&
                !_isInside(control))
            {
                _dismiss();
            }
        }

        private void HandleRootDeactivated(object? sender, EventArgs e)
        {
            _dismiss();
        }
    }
}
