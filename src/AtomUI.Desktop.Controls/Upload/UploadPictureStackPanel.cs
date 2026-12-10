using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Stacks the text content of a picture-card or picture-circle item vertically, centred, with
/// <see cref="Spacing" /> between the visible children. With <see cref="FitsCircle" /> set, the panel lays out inside
/// the circle inscribed in its available size, and is expected to be centred in that size: each child gets the width
/// of the circle's chord at the child's edge farther from the centre, less <see cref="CircleMargin" /> on each side, so
/// that text and progress bars near the middle of the circle use most of its width and still stay inside it.
/// </summary>
internal sealed class UploadPictureStackPanel : Panel
{
    /// <summary>
    /// Identifies the <see cref="Spacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> SpacingProperty =
        StackPanel.SpacingProperty.AddOwner<UploadPictureStackPanel>();

    /// <summary>
    /// Identifies the <see cref="FitsCircle" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> FitsCircleProperty =
        AvaloniaProperty.Register<UploadPictureStackPanel, bool>(nameof(FitsCircle));

    /// <summary>
    /// Identifies the <see cref="CircleMargin" /> property.
    /// </summary>
    public static readonly StyledProperty<double> CircleMarginProperty =
        AvaloniaProperty.Register<UploadPictureStackPanel, double>(nameof(CircleMargin), 2);

    // Each pass narrows a child to the chord at its edges, which can make wrapped text taller; a few passes settle it.
    private const int MaxFitPasses = 6;

    private double[] _childWidths = [];

    static UploadPictureStackPanel()
    {
        AffectsMeasure<UploadPictureStackPanel>(SpacingProperty, FitsCircleProperty, CircleMarginProperty);
    }

    /// <summary>
    /// Gets or sets the vertical space between two visible children.
    /// </summary>
    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the children are narrowed to fit the circle inscribed in the available size.
    /// </summary>
    public bool FitsCircle
    {
        get => GetValue(FitsCircleProperty);
        set => SetValue(FitsCircleProperty, value);
    }

    /// <summary>
    /// Gets or sets the distance that each child keeps from the circle on both sides when <see cref="FitsCircle" />
    /// is set.
    /// </summary>
    public double CircleMargin
    {
        get => GetValue(CircleMarginProperty);
        set => SetValue(CircleMarginProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var children = VisibleChildren();
        _childWidths = new double[children.Count];
        var diameter = Math.Min(availableSize.Width, availableSize.Height);
        var fits     = FitsCircle && double.IsFinite(diameter) && diameter > 0;
        Array.Fill(_childWidths, fits ? diameter : availableSize.Width);

        var heights = MeasureChildren(children);
        if (fits)
        {
            var radius = diameter / 2;
            for (var pass = 0; pass < MaxFitPasses; pass++)
            {
                if (!NarrowToChords(heights, radius))
                {
                    break;
                }

                heights = MeasureChildren(children);
            }
        }

        var width = 0.0;
        foreach (var child in children)
        {
            width = Math.Max(width, child.DesiredSize.Width);
        }

        return new Size(width, StackHeight(heights));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var children = VisibleChildren();
        var spacing  = Spacing;
        var y        = 0.0;
        for (var i = 0; i < children.Count; i++)
        {
            var child  = children[i];
            var width  = FitsCircle && i < _childWidths.Length ? Math.Min(finalSize.Width, _childWidths[i]) : finalSize.Width;
            var height = child.DesiredSize.Height;
            child.Arrange(new Rect((finalSize.Width - width) / 2, y, width, height));
            y += height + spacing;
        }

        return finalSize;
    }

    private List<Control> VisibleChildren()
    {
        var visible = new List<Control>(Children.Count);
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                visible.Add(child);
            }
        }

        return visible;
    }

    private double[] MeasureChildren(List<Control> children)
    {
        var heights = new double[children.Count];
        for (var i = 0; i < children.Count; i++)
        {
            children[i].Measure(new Size(_childWidths[i], double.PositiveInfinity));
            heights[i] = children[i].DesiredSize.Height;
        }

        return heights;
    }

    private double StackHeight(double[] heights)
    {
        var height = 0.0;
        foreach (var h in heights)
        {
            height += h;
        }

        return heights.Length > 0 ? height + Spacing * (heights.Length - 1) : 0;
    }

    // Narrows each child to the chord at its edge farther from the centre of the circle, the stack being centred
    // vertically in it. Returns whether any width changed. Widths only shrink, so the passes settle.
    private bool NarrowToChords(double[] heights, double radius)
    {
        var changed = false;
        var top     = -StackHeight(heights) / 2;
        for (var i = 0; i < heights.Length; i++)
        {
            var bottom   = top + heights[i];
            var distance = Math.Max(Math.Abs(top), Math.Abs(bottom));
            var halfChord = distance < radius ? Math.Sqrt(radius * radius - distance * distance) : 0;
            var width    = Math.Max(0, 2 * (halfChord - CircleMargin));
            if (width < _childWidths[i] - 0.01)
            {
                _childWidths[i] = width;
                changed         = true;
            }

            top = bottom + Spacing;
        }

        return changed;
    }
}
