using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Keeps empty content and disabled axes out of the physical scroll range.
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

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        // Fixed-size children can exceed their constraint. Normalize the physical range before
        // the base presenter publishes it to the viewer, including when only the axis mode changes.
        if ((change.Property == ExtentProperty || change.Property == CanHorizontallyScrollProperty ||
             change.Property == CanVerticallyScrollProperty || change.Property == ViewportProperty) &&
            Child is not ILogicalScrollable { IsLogicalScrollEnabled: true })
        {
            var extent = Extent;
            if (extent.Width > Viewport.Width && !CanHorizontallyScroll)
            {
                extent = extent.WithWidth(Viewport.Width);
            }
            if (extent.Height > Viewport.Height && !CanVerticallyScroll)
            {
                extent = extent.WithHeight(Viewport.Height);
            }
            if (extent != Extent)
            {
                SetExtent(this, extent);
                if (change.Property == ExtentProperty)
                {
                    // The corrected extent has already been published by the setter.
                    return;
                }
            }
        }

        base.OnPropertyChanged(change);
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Extent")]
    private static extern void SetExtent(ScrollContentPresenter presenter, Size extent);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Viewport")]
    private static extern void SetViewport(ScrollContentPresenter presenter, Size viewport);
}
