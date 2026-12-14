using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Publishes the empty viewport when the last content is removed from a scroll viewer.
/// </summary>
internal sealed class ScrollViewportPresenter : ScrollContentPresenter
{
    protected override Type StyleKeyOverride => typeof(ScrollContentPresenter);

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (Child is null)
        {
            // The base presenter skips both metrics without a child. Its setters also notify the viewer
            // and coerce the offset, which a template binding on the scroll bars cannot do.
            SetExtent(this, default);
            SetViewport(this, size);
        }
        return size;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Extent")]
    private static extern void SetExtent(ScrollContentPresenter presenter, Size extent);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Viewport")]
    private static extern void SetViewport(ScrollContentPresenter presenter, Size viewport);
}
