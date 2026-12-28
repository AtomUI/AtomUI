using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia;

namespace AtomUI.Desktop.Controls;

internal class PopupSurface : Panel
{
    private bool _isOverlayHeightConstrained;
    private (double Top, double Bottom)? _verticalAnchor;

    internal void SetOverlayHeightConstraint(bool enabled, (double Top, double Bottom)? anchor = null)
    {
        if (_isOverlayHeightConstrained != enabled || _verticalAnchor != anchor)
        {
            _isOverlayHeightConstrained = enabled;
            _verticalAnchor = anchor;
            InvalidateMeasure();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // The overlay is measured with the new window size before ClientSize changes.
        // Side menus can use the entire visible frame. Vertical lists must also clear their anchor.
        if (_isOverlayHeightConstrained && TopLevel.GetTopLevel(this) is { } topLevel)
        {
            var bounds = PopupUtils.GetOverlayBounds(topLevel, availableSize, out _);
            var space = _verticalAnchor is { } anchor
                ? Math.Max(anchor.Top - bounds.Top, bounds.Bottom - anchor.Bottom)
                : bounds.Height;
            var scale = topLevel.RenderScaling;
            var height = Math.Floor(Math.Min(bounds.Height, space) * scale) / scale;
            if (height > 0)
            {
                availableSize = availableSize.WithHeight(height);
            }
        }
        return base.MeasureOverride(availableSize);
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        this.FindLogicalAncestorOfType<Popup>()?.NotifySurfaceReady(this);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        // A directly opened Popup has no rooted logical owner, so its host does
        // not raise logical attach. Visual attach still precedes the first draw.
        this.FindLogicalAncestorOfType<Popup>()?.NotifySurfaceReady(this);
    }
}
