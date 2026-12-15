using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// Keeps scoped decorations beside the scroll child. The presenter still owns content realization,
/// recycling and the scroll range, even when a layer is requested during child attachment.
/// </summary>
internal class LayeredScrollContentPresenter : ScrollContentPresenter
{
    #region 内部协作 API

    internal Panel GetOrCreateLayerHost()
    {
        if (_layerHost is null)
        {
            // The panel is needed only when a scoped layer is requested. A template wrapper would
            // replace the direct child through which the presenter detects logical scrolling.
            _layerHost = new Panel { ZIndex = LayerLadder.ContentOverlay };
            LogicalChildren.Add(_layerHost);
            VisualChildren.Add(_layerHost);
            InvalidateMeasure();
        }
        return _layerHost;
    }

    #endregion

    private Panel? _layerHost;

    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);
        _layerHost?.Measure(availableSize);
        return desired;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (_layerHost is not null)
        {
            // Logical offsets count items. Their panel has already positioned the realized children.
            var physical = Child is not ILogicalScrollable { IsLogicalScrollEnabled: true };
            var bounds = physical
                ? new Rect(-Offset.X, -Offset.Y, Math.Max(size.Width, Extent.Width), Math.Max(size.Height, Extent.Height))
                : new Rect(size);
            _layerHost.Arrange(bounds);
        }
        return size;
    }
}
