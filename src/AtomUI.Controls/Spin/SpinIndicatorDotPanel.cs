using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Controls.Commons;

internal sealed class SpinIndicatorDotPanel : Panel
{
    #region 内部属性定义

    internal static readonly StyledProperty<double> DotSizeProperty =
        AbstractSpinIndicator.DotSizeProperty.AddOwner<SpinIndicatorDotPanel>();

    internal double DotSize
    {
        get => GetValue(DotSizeProperty);
        set => SetValue(DotSizeProperty, value);
    }

    #endregion

    static SpinIndicatorDotPanel()
    {
        AffectsMeasure<SpinIndicatorDotPanel>(DotSizeProperty, UseLayoutRoundingProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = GetDiameter();
        var dot = new Size(size, size);
        foreach (var child in Children)
        {
            child.Measure(dot);
        }
        return dot;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = GetDiameter();
        // Round the diameter before positioning each dot so opposite dots stay on the same pixel grid.
        if (UseLayoutRounding)
        {
            size = LayoutHelper.RoundLayoutValueUp(size, LayoutHelper.GetLayoutScale(this));
        }

        var x = (finalSize.Width - size) / 2;
        var y = (finalSize.Height - size) / 2;
        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Arrange(i switch
            {
                0 => new Rect(Math.Max(0, finalSize.Width - size), y, size, size),
                1 => new Rect(x, Math.Max(0, finalSize.Height - size), size, size),
                2 => new Rect(0, y, size, size),
                3 => new Rect(x, 0, size, size),
                _ => default
            });
        }
        return finalSize;
    }

    private double GetDiameter()
    {
        var size = DotSize;
        return double.IsFinite(size) && size > 0 ? size : 0;
    }
}
