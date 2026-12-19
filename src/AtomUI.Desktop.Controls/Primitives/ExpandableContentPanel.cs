using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

// Expander and CollapseItem dock the header first and give the remaining space to the viewport.
internal sealed class ExpandableContentPanel : DockPanel
{
    protected override Type StyleKeyOverride => typeof(DockPanel);

    protected override Size MeasureOverride(Size availableSize)
    {
        if (!IsArrangeValid || Children.Count == 0)
        {
            return base.MeasureOverride(availableSize);
        }

        // A new constraint can trigger measurement without invalidating arrangement. Avalonia
        // suppresses child size notifications during this pass, so an unchanged outer rect
        // would leave the viewport at the previous header edge.
        var header   = Children[0];
        var previous = header.DesiredSize;
        var desired  = base.MeasureOverride(availableSize);
        var current  = header.DesiredSize;
        var vertical = GetDock(header) is Dock.Top or Dock.Bottom;
        if (vertical ? previous.Height != current.Height : previous.Width != current.Width)
        {
            InvalidateArrange();
        }

        return desired;
    }
}
