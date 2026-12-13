using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

internal sealed class TimelineStackPanel : StackPanel
{
    internal AbstractTimelineItem? PendingItem { get; private set; }

    private int _firstChanged;
    private int _visibleCount;
    private bool _hasLabels;

    internal void SetPending(AbstractTimelineItem? item)
    {
        // The generator owns Children. Its inserts always precede
        // this trailing visual, so generator lookups and collection resets stay valid.
        if (PendingItem is { } old)
        {
            VisualChildren.Remove(old);
        }
        PendingItem = item;
        if (item is not null)
        {
            VisualChildren.Add(item);
        }
        InvalidatePositions();
    }

    internal void InvalidatePositions()
    {
        _firstChanged = 0;
        InvalidateMeasure();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (TemplatedParent is AbstractTimeline timeline)
        {
            timeline.UpdatePending(this);
        }
        InvalidatePositions();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (PendingItem?.Parent is AbstractTimeline timeline)
        {
            timeline.ReleasePending(this);
        }
        base.OnDetachedFromVisualTree(e);
    }

    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        base.ChildrenChanged(sender, e);
        if (e.OldItems is not null && e.Action != NotifyCollectionChangedAction.Move)
        {
            // Explicit containers do not go through ClearContainerForItemOverride.
            foreach (AbstractTimelineItem item in e.OldItems)
            {
                item.ClearPosition();
            }
        }
        var index = e.Action switch
        {
            NotifyCollectionChangedAction.Add => e.NewStartingIndex,
            NotifyCollectionChangedAction.Remove => e.OldStartingIndex,
            NotifyCollectionChangedAction.Move => Math.Min(e.OldStartingIndex, e.NewStartingIndex),
            _ => 0
        };
        _firstChanged = Math.Min(_firstChanged, Math.Max(0, index));
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (_firstChanged != int.MaxValue && TemplatedParent is AbstractTimeline timeline)
        {
            var count = 0;
            var labels = false;
            for (var i = 0; i < VisualChildren.Count; i++)
            {
                if (VisualChildren[i] is AbstractTimelineItem { IsVisible: true } item)
                {
                    count++;
                    labels |= item.HasLabel;
                }
            }
            var start = labels == _hasLabels ? _firstChanged : 0;
            _hasLabels = labels;
            _visibleCount = count;
            _firstChanged = int.MaxValue;
            timeline.ProjectPositions(VisualChildren, count, labels, start);
        }

        if (_visibleCount == 0)
        {
            return default;
        }

        var horizontal = Orientation == Orientation.Horizontal;
        var bounded = horizontal && double.IsFinite(availableSize.Width);
        var scale = UseLayoutRounding ? LayoutHelper.GetLayoutScale(this) : 0;
        var gap = Spacing * (_visibleCount - 1);
        var extent = gap;
        var cross = 0d;
        var index = 0;
        var reverse = TemplatedParent is AbstractTimeline { IsReverse: true };
        for (var i = 0; i < VisualChildren.Count; i++)
        {
            var child = ItemAt(i, reverse);
            if (!child.IsVisible)
            {
                continue;
            }
            var slot = bounded ? Slot(availableSize.Width, index, scale).Width : availableSize.Width;
            child.Measure(new Size(slot, horizontal ? availableSize.Height : double.PositiveInfinity));
            extent += horizontal ? child.DesiredSize.Width : child.DesiredSize.Height;
            cross = Math.Max(cross, horizontal ? child.DesiredSize.Height : child.DesiredSize.Width);
            index++;
        }

        return horizontal ? new Size(bounded ? availableSize.Width : extent, cross) : new Size(cross, extent);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var reverse = TemplatedParent is AbstractTimeline { IsReverse: true };
        if (Orientation == Orientation.Horizontal)
        {
            ArrangeHorizontal(finalSize, reverse);
            RaiseEvent(new RoutedEventArgs(HorizontalSnapPointsChangedEvent));
        }
        else
        {
            ArrangeVertical(finalSize, reverse);
            RaiseEvent(new RoutedEventArgs(VerticalSnapPointsChangedEvent));
        }
        return finalSize;
    }

    private AbstractTimelineItem ItemAt(int index, bool reverse) =>
        (AbstractTimelineItem)VisualChildren[reverse ? VisualChildren.Count - index - 1 : index];

    private (double X, double Width) Slot(double width, int index, double scale)
    {
        var slot = Math.Max(0, width - Spacing * (_visibleCount - 1)) / _visibleCount;
        var left = index * (slot + Spacing);
        var right = (index + 1) * (slot + Spacing) - Spacing;
        // Round shared edges once. Rounding each origin and width independently
        // paints a translucent rail twice at fractional slot boundaries.
        if (scale > 0)
        {
            left = LayoutHelper.RoundLayoutValue(left, scale);
            right = LayoutHelper.RoundLayoutValue(right, scale);
        }
        return (left, Math.Max(0, right - left));
    }

    private void ArrangeHorizontal(Size size, bool reverse)
    {
        var scale = UseLayoutRounding ? LayoutHelper.GetLayoutScale(this) : 0;
        var index = 0;
        for (var i = 0; i < VisualChildren.Count; i++)
        {
            var item = ItemAt(i, reverse);
            if (item.IsVisible)
            {
                var (x, width) = Slot(size.Width, index++, scale);
                item.Arrange(new Rect(x, 0, width, size.Height));
            }
        }
    }

    private void ArrangeVertical(Size size, bool reverse)
    {
        var bottom = 0d;
        for (var i = 0; i < VisualChildren.Count; i++)
        {
            if (VisualChildren[i] is AbstractTimelineItem { IsVisible: true } item)
            {
                bottom += item.DesiredSize.Height + Spacing;
            }
        }

        // Arrange from the last visible event up. Its actual node edge is then
        // available to the preceding rail even for mixed font and icon sizes.
        double? nextTop = null;
        for (var i = VisualChildren.Count - 1; i >= 0; i--)
        {
            var item = ItemAt(i, reverse);
            if (!item.IsVisible)
            {
                continue;
            }
            bottom -= Spacing;
            var indicator = item.Section?.Indicator;
            if (indicator is not null)
            {
                indicator.SetNextNodeOffset(nextTop.GetValueOrDefault(bottom) - bottom + item.Margin.Bottom);
            }
            var height = item.DesiredSize.Height;
            bottom -= height;
            item.Arrange(new Rect(0, bottom, Math.Max(size.Width, item.DesiredSize.Width), height));
            nextTop = indicator?.NodeTopIn(this);
        }
    }
}
