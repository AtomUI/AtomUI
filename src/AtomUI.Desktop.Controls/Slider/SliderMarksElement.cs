using AtomUI.Media;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Internal child element that paints the mark dots and mark labels. It only renders: <see cref="SliderTrack" />
/// pushes the geometry and text data in on layout and state changes, so that the visual stacking order
/// rail → tracks → track → mark → thumb stays the same after the marks became an element.
/// </summary>
internal sealed class SliderMarksElement : Control
{
    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> MarkBorderBrushProperty =
        AvaloniaProperty.Register<SliderMarksElement, IBrush?>(nameof(MarkBorderBrush));

    internal static readonly StyledProperty<IBrush?> MarkBorderActiveBrushProperty =
        AvaloniaProperty.Register<SliderMarksElement, IBrush?>(nameof(MarkBorderActiveBrush));

    internal static readonly StyledProperty<double> DotSizeProperty =
        AvaloniaProperty.Register<SliderMarksElement, double>(nameof(DotSize));

    internal static readonly StyledProperty<IBrush?> DotBackgroundProperty =
        AvaloniaProperty.Register<SliderMarksElement, IBrush?>(nameof(DotBackground));

    internal static readonly StyledProperty<Thickness> DotBorderThicknessProperty =
        AvaloniaProperty.Register<SliderMarksElement, Thickness>(nameof(DotBorderThickness));

    internal IBrush? MarkBorderBrush
    {
        get => GetValue(MarkBorderBrushProperty);
        set => SetValue(MarkBorderBrushProperty, value);
    }

    internal IBrush? MarkBorderActiveBrush
    {
        get => GetValue(MarkBorderActiveBrushProperty);
        set => SetValue(MarkBorderActiveBrushProperty, value);
    }

    internal double DotSize
    {
        get => GetValue(DotSizeProperty);
        set => SetValue(DotSizeProperty, value);
    }

    internal IBrush? DotBackground
    {
        get => GetValue(DotBackgroundProperty);
        set => SetValue(DotBackgroundProperty, value);
    }

    internal Thickness DotBorderThickness
    {
        get => GetValue(DotBorderThicknessProperty);
        set => SetValue(DotBorderThicknessProperty, value);
    }

    #endregion

    internal List<(Point Center, bool Active)> Dots { get; } = [];

    internal List<(Rect Bounds, SliderMark Mark, FormattedText Text)> Labels { get; } = [];

    private IPen? _markBorderPen;
    private IPen? _markBorderActivePen;

    static SliderMarksElement()
    {
        AffectsRender<SliderMarksElement>(MarkBorderBrushProperty, MarkBorderActiveBrushProperty,
            DotSizeProperty, DotBackgroundProperty, DotBorderThicknessProperty);
    }

    public override void Render(DrawingContext context)
    {
        if (Dots.Count > 0 && DotSize > 0)
        {
            // DotSize includes the border. DrawEllipse centers the stroke on the ellipse.
            var outerRadius = DotSize / 2;
            var borderWidth = Math.Clamp(DotBorderThickness.Left, 0, outerRadius);
            var brush       = DotBackground;
            PenUtils.TryModifyOrCreate(ref _markBorderActivePen, MarkBorderActiveBrush, borderWidth);
            PenUtils.TryModifyOrCreate(ref _markBorderPen, MarkBorderBrush, borderWidth);
            foreach (var (center, active) in Dots)
            {
                var pen    = active ? _markBorderActivePen : _markBorderPen;
                var radius = outerRadius - (pen?.Thickness ?? 0) / 2;
                context.DrawEllipse(brush, pen, center, radius, radius);
            }
        }

        foreach (var (bounds, _, text) in Labels)
        {
            context.DrawText(text, bounds.Position);
        }
    }
}
