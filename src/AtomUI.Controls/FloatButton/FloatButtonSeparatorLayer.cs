using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal sealed class FloatButtonSeparatorLayer : Decorator
{
    #region 公共属性定义

    public static readonly StyledProperty<IBrush?> SeparatorBrushProperty =
        AvaloniaProperty.Register<FloatButtonSeparatorLayer, IBrush?>(nameof(SeparatorBrush));

    public IBrush? SeparatorBrush
    {
        get => GetValue(SeparatorBrushProperty);
        set => SetValue(SeparatorBrushProperty, value);
    }

    #endregion

    private IPen? _separatorPen;

    static FloatButtonSeparatorLayer()
    {
        AffectsRender<FloatButtonSeparatorLayer>(SeparatorBrushProperty, UseLayoutRoundingProperty);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        // Individual children can move without changing the overall size of the group.
        if (SeparatorBrush is not null)
        {
            InvalidateVisual();
        }
        return size;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (SeparatorBrush is not { } brush || Child is not StackPanel panel || panel.Children.Count < 2)
        {
            return;
        }

        var lineWidth = BorderUtils.BuildRenderScaleAwareThickness(this, 1.0);
        PenUtils.TryModifyOrCreate(ref _separatorPen, brush, lineWidth);
        if (_separatorPen is null)
        {
            return;
        }

        Control? previous = null;
        foreach (var child in panel.Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }
            if (previous is not null)
            {
                var edge = previous.Bounds;
                if (panel.Orientation == Orientation.Horizontal)
                {
                    var x = panel.Bounds.X + edge.Right;
                    context.DrawLine(_separatorPen, new Point(x, 0), new Point(x, Bounds.Height));
                }
                else
                {
                    var y = panel.Bounds.Y + edge.Bottom;
                    context.DrawLine(_separatorPen, new Point(0, y), new Point(Bounds.Width, y));
                }
            }
            previous = child;
        }
    }
}
