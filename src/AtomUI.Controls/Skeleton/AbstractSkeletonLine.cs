using Avalonia;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base of a single skeleton bar, such as a title or one line of a paragraph. The template root
/// is arranged to <see cref="LineWidth" /> inside the control.
/// </summary>
public abstract class AbstractSkeletonLine : AbstractSkeleton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="LineWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<Dimension> LineWidthProperty =
        AvaloniaProperty.Register<AbstractSkeletonLine, Dimension>(nameof(LineWidth), new Dimension(100.0, DimensionUnitType.Percentage),
            validate: IsValidLineWidth);

    /// <summary>
    /// Identifies the <see cref="IsRound" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRoundProperty =
        AvaloniaProperty.Register<AbstractSkeletonLine, bool>(nameof(IsRound));

    /// <summary>
    /// Width of the bar. A pixel width must be finite and nonnegative; a percentage is taken of the width offered to the
    /// control and never exceeds it. The default fills the offered width.
    /// </summary>
    public Dimension LineWidth
    {
        get => GetValue(LineWidthProperty);
        set => SetValue(LineWidthProperty, value);
    }

    /// <summary>
    /// Selects the corner style of the bar: true gives it rounded ends, false gives it the block corner radius.
    /// </summary>
    public bool IsRound
    {
        get => GetValue(IsRoundProperty);
        set => SetValue(IsRoundProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal static bool IsValidLineWidth(Dimension width) =>
        width.IsPercentage || (width.IsAbsolute && double.IsFinite(width.Value) && width.Value >= 0);

    #endregion

    static AbstractSkeletonLine()
    {
        AffectsMeasure<AbstractSkeletonLine>(LineWidthProperty);
    }

    /// <summary>
    /// Measures the control with <see cref="LineWidth" /> in place of the offered width when the width is a pixel
    /// value, so that the template is sized to the bar. Overrides must call the base member.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var actualWidth = availableSize.Width;
        if (LineWidth.IsAbsolute)
        {
            actualWidth = Math.Min(actualWidth, LineWidth.Value);
        }
        var measured = base.MeasureOverride(new Size(actualWidth, availableSize.Height));
        // A fixed bar has an intrinsic width even when its template contains only an empty border.
        return LineWidth.IsAbsolute ? measured.WithWidth(actualWidth) : measured;
    }

    /// <summary>
    /// Arranges the template root to the resolved <see cref="LineWidth" />, capped at the width the control was
    /// given; the control itself keeps the full size it was given. Overrides must call the base member.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = Math.Min(finalSize.Width, LineWidth.Resolve(finalSize.Width));
        base.ArrangeOverride(new Size(width, finalSize.Height));
        return finalSize;
    }
}
