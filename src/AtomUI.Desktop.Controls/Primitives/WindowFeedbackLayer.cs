using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

internal sealed class WindowFeedbackLayer : Panel
{
    private readonly List<Rect> _occupied = new();

    static WindowFeedbackLayer()
    {
        AffectsParentArrange<WindowFeedbackLayer>(WindowMessageManager.PositionProperty,
            WindowNotificationManager.PositionProperty, FlowDirectionProperty, MarginProperty, TemplatedControl.PaddingProperty);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _occupied.Clear();
        // The most recently activated manager keeps its anchor. Only move whole stacks that intersect it.
        for (var i = Children.Count - 1; i >= 0; --i)
        {
            var child = Children[i];
            var position = child switch
            {
                WindowMessageManager messages => messages.Position,
                WindowNotificationManager notifications => notifications.Position,
                _ => (NotificationPosition?)null
            };
            var slot = new Rect(finalSize);
            if (position.HasValue && child is TemplatedControl manager && child.IsVisible)
            {
                slot = GetStackSlot(manager, position.Value, slot);
            }
            child.Arrange(slot);
        }
        return finalSize;
    }

    private Rect GetStackSlot(TemplatedControl manager, NotificationPosition position, Rect slot)
    {
        // The manager stretches across the safe area. Its template uses Padding as the stack margin.
        var insets = manager.Margin + manager.Padding;
        var size = manager.DesiredSize.Deflate(insets);
        if (size.Width <= 0 || size.Height <= 0)
        {
            return slot;
        }

        var area = slot.Deflate(insets);
        var bottom = FeedbackStackPanel.IsBottomPosition(position);
        var x = area.X + FeedbackStackPanel.ResolveX(position, manager.FlowDirection, area.Width - size.Width);
        var y = bottom ? area.Bottom - size.Height : area.Y;
        var stack = new Rect(x, y, size.Width, size.Height);
        for (var i = 0; i < _occupied.Count; ++i)
        {
            var occupied = _occupied[i];
            if (!stack.Intersects(occupied))
            {
                continue;
            }
            var next = bottom
                ? occupied.Top - FeedbackStackPanel.ExpandedGap - size.Height
                : occupied.Bottom + FeedbackStackPanel.ExpandedGap;
            if (next < area.Top || next + size.Height > area.Bottom)
            {
                // Preserve the safe area and activation order when the queues cannot fit together.
                break;
            }
            stack = stack.WithY(next);
            // Activation order need not be spatial order. Each move clears at least one more stack.
            i = -1;
        }
        _occupied.Add(stack);
        var offset = Math.Abs(stack.Y - y);
        return new Rect(0, bottom ? 0 : offset, slot.Width, slot.Height - offset);
    }

    internal static Panel? GetLayer(TopLevel topLevel)
    {
        var manager = LayerLadder.FindTopLevelLayerManager(topLevel);
        if (manager is null)
        {
            return null;
        }

        var layer = VisualLayerManagerUtils.FindLayer<WindowFeedbackLayer>(manager);
        if (layer is not null)
        {
            return layer;
        }

        layer = new WindowFeedbackLayer
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment   = VerticalAlignment.Stretch,
            ZIndex              = LayerLadder.WindowFeedback
        };
        LayerLadder.AddLayer(manager, layer, LayerLadder.WindowFeedback);
        return layer;
    }

    internal static void Activate(Panel? hostLayer, Control manager)
    {
        if (hostLayer is null)
        {
            return;
        }

        var children = hostLayer.Children;
        var lastIndex = children.Count - 1;
        if (lastIndex < 0 || ReferenceEquals(children[lastIndex], manager))
        {
            return;
        }

        var managerIndex = children.IndexOf(manager);
        if (managerIndex >= 0)
        {
            children.Move(managerIndex, lastIndex);
        }
    }
}
