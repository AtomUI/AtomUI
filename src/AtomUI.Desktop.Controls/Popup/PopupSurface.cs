using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia;

namespace AtomUI.Desktop.Controls;

internal class PopupSurface : Panel
{
    private (double Top, double Bottom)? _verticalAnchor;

    internal void SetVerticalAnchor((double Top, double Bottom)? anchor)
    {
        if (_verticalAnchor != anchor)
        {
            _verticalAnchor = anchor;
            InvalidateMeasure();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // The overlay is measured with the new window size before ClientSize changes.
        // Limit the scrolling viewport here so SlideY cannot move it over the editor.
        if (_verticalAnchor is { } anchor && TopLevel.GetTopLevel(this) is { } topLevel)
        {
            var bounds = PopupUtils.GetOverlayBounds(topLevel, availableSize, out _);
            var space = Math.Max(anchor.Top - bounds.Top, bounds.Bottom - anchor.Bottom);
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
