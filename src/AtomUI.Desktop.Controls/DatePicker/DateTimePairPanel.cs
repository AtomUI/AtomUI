using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Places the calendar viewer beside an optional time view and constrains the time view to the calendar's height in
/// one measure pass so both panels stay flush without hardcoded heights.
/// </summary>
internal sealed class DateTimePairPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0)
        {
            return default;
        }

        var primary = Children[0];
        primary.Measure(availableSize);
        var totalWidth  = primary.IsVisible ? primary.DesiredSize.Width : 0d;
        var panelHeight = primary.IsVisible ? primary.DesiredSize.Height : 0d;

        for (var i = 1; i < Children.Count; i++)
        {
            var child = Children[i];
            if (!child.IsVisible)
            {
                continue;
            }

            var remainingWidth = double.IsInfinity(availableSize.Width)
                ? double.PositiveInfinity
                : Math.Max(0d, availableSize.Width - totalWidth);
            var childHeight = primary.IsVisible ? panelHeight : availableSize.Height;
            child.Measure(new Size(remainingWidth, childHeight));
            totalWidth += child.DesiredSize.Width;
            if (!primary.IsVisible)
            {
                panelHeight = Math.Max(panelHeight, child.DesiredSize.Height);
            }
        }

        return new Size(totalWidth, panelHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var x = 0d;
        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            if (!child.IsVisible)
            {
                continue;
            }

            var width = child.DesiredSize.Width;
            child.Arrange(new Rect(x, 0d, width, finalSize.Height));
            x += width;
        }

        return finalSize;
    }
}
