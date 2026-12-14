using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Controls.Commons;

internal sealed class CircleProgressPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var child in Children)
        {
            child.Measure(availableSize);
        }

        return default;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (TemplatedParent is not AbstractCircleProgress owner)
        {
            foreach (var child in Children)
            {
                child.Arrange(new Rect(finalSize));
            }

            return finalSize;
        }

        var pathRect = owner.GetCircleProgressPathRect(finalSize);
        foreach (var child in Children)
        {
            var slot = child.Name switch
            {
                AbstractProgressBar.ProgressRailPart or AbstractProgressBar.ProgressTrackPart or
                    AbstractProgressBar.ProgressSuccessPart => pathRect,
                AbstractProgressBar.ProgressIndicatorPart =>
                    new Rect(finalSize).CenterRect(new Rect(0, 0, finalSize.Width, child.DesiredSize.Height)),
                _ => new Rect(finalSize)
            };
            child.Arrange(slot);
        }

        return finalSize;
    }
}
