using AtomUI.Controls;
using Avalonia;

namespace AtomUI.Desktop.Controls;

internal sealed class DualMonthArrowDecoratedBox : ArrowDecoratedBox
{
    #region 内部属性定义

    internal static readonly DirectProperty<DualMonthArrowDecoratedBox, double> RangePickerIndicatorOffsetStartProperty =
        AvaloniaProperty.RegisterDirect<DualMonthArrowDecoratedBox, double>(nameof(RangePickerIndicatorOffsetStart),
            o => o.RangePickerIndicatorOffsetStart,
            (o, v) => o.RangePickerIndicatorOffsetStart = v);

    internal static readonly DirectProperty<DualMonthArrowDecoratedBox, double> RangePickerIndicatorOffsetEndProperty =
        AvaloniaProperty.RegisterDirect<DualMonthArrowDecoratedBox, double>(nameof(RangePickerIndicatorOffsetEnd),
            o => o.RangePickerIndicatorOffsetEnd,
            (o, v) => o.RangePickerIndicatorOffsetEnd = v);

    internal static readonly DirectProperty<DualMonthArrowDecoratedBox, bool> IsHorizontalFlippedProperty =
        AvaloniaProperty.RegisterDirect<DualMonthArrowDecoratedBox, bool>(nameof(IsHorizontalFlipped),
            o => o.IsHorizontalFlipped,
            (o, v) => o.IsHorizontalFlipped = v);

    internal static readonly DirectProperty<DualMonthArrowDecoratedBox, double> HorizontalSlideProperty =
        AvaloniaProperty.RegisterDirect<DualMonthArrowDecoratedBox, double>(nameof(HorizontalSlide),
            box => box.HorizontalSlide, (box, value) => box.HorizontalSlide = value);

    private double _rangePickerIndicatorStart;

    internal double RangePickerIndicatorOffsetStart
    {
        get => _rangePickerIndicatorStart;
        set => SetAndRaise(RangePickerIndicatorOffsetStartProperty, ref _rangePickerIndicatorStart, value);
    }

    private double _rangePickerIndicatorEnd;

    internal double RangePickerIndicatorOffsetEnd
    {
        get => _rangePickerIndicatorEnd;
        set => SetAndRaise(RangePickerIndicatorOffsetEndProperty, ref _rangePickerIndicatorEnd, value);
    }

    private bool _isHorizontalFlipped;

    internal bool IsHorizontalFlipped
    {
        get => _isHorizontalFlipped;
        private set => SetAndRaise(IsHorizontalFlippedProperty, ref _isHorizontalFlipped, value);
    }

    private double _horizontalSlide;

    internal double HorizontalSlide
    {
        get => _horizontalSlide;
        set => SetAndRaise(HorizontalSlideProperty, ref _horizontalSlide, value);
    }

    #endregion

    static DualMonthArrowDecoratedBox()
    {
        AffectsArrange<DualMonthArrowDecoratedBox>(RangePickerIndicatorOffsetStartProperty,
            RangePickerIndicatorOffsetEndProperty,
            IsHorizontalFlippedProperty, HorizontalSlideProperty);
    }

    /// <inheritdoc />
    protected override Point AdjustArrowOffset(Point offset, Size finalSize, Size arrowSize)
    {
        if (ArrowDirection is Direction.Left or Direction.Right)
        {
            return offset;
        }

        // The picker reports the active input's inset from both ends. Resolve it against the actual popup width
        // before the shared layout applies the anchor override and corner limits.
        var x = IsHorizontalFlipped
            ? finalSize.Width - Math.Max(RangePickerIndicatorOffsetEnd, arrowSize.Width)
            : Math.Max(RangePickerIndicatorOffsetStart, arrowSize.Width);
        // Sliding moves the popup, while the active input stays in place.
        return offset.WithX(x - HorizontalSlide);
    }
}
