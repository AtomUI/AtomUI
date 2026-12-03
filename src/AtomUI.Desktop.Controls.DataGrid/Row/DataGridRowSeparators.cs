using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Paints the row separators in the body viewport, above the rows and below its scrollbars.
/// </summary>
internal sealed class DataGridRowSeparators : Control
{
    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (TemplatedParent is DataGrid grid)
        {
            using var clip = context.PushClip(new Rect(Bounds.Size));
            grid.RenderViewportRowSeparators(context, this);
        }
    }
}
