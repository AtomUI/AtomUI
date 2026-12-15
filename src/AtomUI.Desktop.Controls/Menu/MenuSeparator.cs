using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

using AvaloniaSeparator = Avalonia.Controls.Separator;

/// <summary>
/// A separator line inside a menu. The host menu creates one for each <see cref="MenuSeparatorData" /> entry.
/// The control has no template: <see cref="Render" /> paints the line itself.
/// </summary>
public class MenuSeparator : AvaloniaSeparator
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<MenuSeparator, Orientation>(nameof(Orientation), Orientation.Horizontal);

    /// <summary>
    /// Identifies the <see cref="LineWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineWidthProperty =
        AvaloniaProperty.Register<MenuSeparator, double>(nameof(LineWidth), 1);

    /// <summary>
    /// The direction of the line. Menu bars default to vertical separators and popup menus to horizontal ones.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Thickness of the separator line in device-independent units, rounded at the current render scale.
    /// </summary>
    public double LineWidth
    {
        get => GetValue(LineWidthProperty);
        set => SetValue(LineWidthProperty, value);
    }
    #endregion

    private IPen? _linePen;

    static MenuSeparator()
    {
        AffectsRender<MenuSeparator>(OrientationProperty, LineWidthProperty, BorderBrushProperty, UseLayoutRoundingProperty);
    }

    /// <summary>
    /// Draws a centered line in the local coordinate space of the separator.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        var lineWidth = BorderUtils.BuildRenderScaleAwareThickness(this, LineWidth);
        PenUtils.TryModifyOrCreate(ref _linePen, (IBrush?)BorderBrush, lineWidth);
        if (_linePen is null)
        {
            return;
        }

        var size = Bounds.Size;
        if (Orientation == Orientation.Vertical)
        {
            var x = size.Width / 2;
            context.DrawLine(_linePen, new Point(x, 0), new Point(x, size.Height));
        }
        else
        {
            var y = size.Height / 2;
            context.DrawLine(_linePen, new Point(0, y), new Point(size.Width, y));
        }
    }
}
