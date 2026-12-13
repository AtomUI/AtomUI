using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Outline of a <see cref="SkeletonButton" /> placeholder.
/// </summary>
public enum SkeletonButtonShape
{
    /// <summary>
    /// Rectangle with the small corner radius the theme applies.
    /// </summary>
    Square,
    /// <summary>
    /// Rectangle with half its height as the corner radius, so both ends are fully rounded.
    /// </summary>
    Round,
    /// <summary>
    /// Block as wide as tall with a circular outline.
    /// </summary>
    Circle
}

/// <summary>
/// Block placeholder that stands in for a button, with the outline and the width chosen by
/// <see cref="Shape" />.
/// </summary>
public partial class SkeletonButton : SkeletonElement
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public static readonly StyledProperty<SkeletonButtonShape> ShapeProperty =
        AvaloniaProperty.Register<SkeletonButton, SkeletonButtonShape>(nameof(Shape));

    /// <summary>
    /// Outline of the placeholder: <c>Square</c> has the small corner radius the theme applies,
    /// <c>Round</c> has fully rounded ends, and <c>Circle</c> is as wide as tall. The default is <c>Square</c>.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     <c>Square</c> and <c>Round</c> are twice as wide as tall while
    ///     <see cref="SkeletonElement.IsBlock" /> is false. <c>Circle</c> sets its width to the height whenever
    ///     <see cref="Shape" /> or the height changes, whether or not <see cref="SkeletonElement.IsBlock" /> is true.
    ///     </para>
    /// </remarks>
    public SkeletonButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    #endregion

    /// <inheritdoc />
    private protected override double NaturalWidth => Height * 2;

    /// <summary>
    /// Updates the natural width when the shape, block mode or height changes.
    /// Overrides must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HeightProperty || change.Property == IsBlockProperty || change.Property == ShapeProperty)
        {
            SetNaturalWidth(Shape == SkeletonButtonShape.Circle ? Height : IsBlock ? double.NaN : NaturalWidth);
        }
    }
}
