using System.Reactive.Disposables;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// Observes visible viewport entry and exit for one visual attachment. The owner supplies the intersection
/// policy, rechecks it on size changes and disposes the observer on detach or when it stops waiting.
/// </summary>
internal sealed class ViewportObserver : IDisposable
{
    private readonly Control _owner;
    private readonly Func<Control, Rect, bool> _intersects;
    private readonly Action<bool> _changed;
    private readonly CompositeDisposable _visibility = new();
    private Rect? _viewport;
    private bool _isVisible;

    internal bool IsInViewport { get; private set; }

    internal ViewportObserver(Control owner, Func<Control, Rect, bool> intersects, Action<bool> changed)
    {
        _owner = owner;
        _intersects = intersects;
        _changed = changed;
        owner.EffectiveViewportChanged += HandleViewportChanged;
        // An ancestor can become visible again without a new viewport or a layout pass.
        owner.TrackEffectiveVisibility(HandleVisibilityChanged, _visibility);
    }

    internal void Update()
    {
        if (_visibility.IsDisposed)
        {
            return;
        }
        var visible = _isVisible && _viewport is { } viewport && _intersects(_owner, viewport);
        if (visible != IsInViewport)
        {
            IsInViewport = visible;
            _changed(visible);
        }
    }

    // An empty auto-sized axis has a position before the first measure of the deferred child.
    // An explicit zero, an empty viewport and an edge touching the far boundary never count.
    internal static bool Intersects(Control owner, Rect viewport)
    {
        return viewport.Width > 0 && viewport.Height > 0 &&
               IntersectsAxis(owner.Bounds.Width, owner.Width, viewport.X, viewport.Right) &&
               IntersectsAxis(owner.Bounds.Height, owner.Height, viewport.Y, viewport.Bottom);
    }

    public void Dispose()
    {
        _owner.EffectiveViewportChanged -= HandleViewportChanged;
        _visibility.Dispose();
    }

    private static bool IntersectsAxis(double length, double requested, double start, double end)
    {
        return end > 0 && (length > 0 ? start < length : double.IsNaN(requested) && start <= 0);
    }

    private void HandleVisibilityChanged(bool isVisible)
    {
        _isVisible = isVisible;
        Update();
    }

    private void HandleViewportChanged(object? sender, EffectiveViewportChangedEventArgs args)
    {
        _viewport = args.EffectiveViewport;
        Update();
    }
}
