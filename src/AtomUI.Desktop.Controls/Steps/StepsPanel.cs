using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

internal class StepsPanel : Panel
{
    #region 公共属性定义

    public static readonly StyledProperty<StepsType> TypeProperty =
        AvaloniaProperty.Register<StepsPanel, StepsType>(nameof(Type), StepsType.Default);

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<StepsPanel, Orientation>(nameof(Orientation), Orientation.Horizontal);

    public static readonly StyledProperty<Orientation> TitlePlacementProperty =
        AvaloniaProperty.Register<StepsPanel, Orientation>(nameof(TitlePlacement), Orientation.Horizontal);

    public static readonly StyledProperty<int> OffsetProperty =
        AvaloniaProperty.Register<StepsPanel, int>(nameof(Offset));

    public static readonly StyledProperty<HorizontalAlignment> HorizontalContentAlignmentProperty =
        AvaloniaProperty.Register<StepsPanel, HorizontalAlignment>(
            nameof(HorizontalContentAlignment),
            HorizontalAlignment.Center);

    public static readonly StyledProperty<double> MinItemWidthProperty =
        AvaloniaProperty.Register<StepsPanel, double>(nameof(MinItemWidth));

    public StepsType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public Orientation TitlePlacement
    {
        get => GetValue(TitlePlacementProperty);
        set => SetValue(TitlePlacementProperty, value);
    }

    public int Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    public HorizontalAlignment HorizontalContentAlignment
    {
        get => GetValue(HorizontalContentAlignmentProperty);
        set => SetValue(HorizontalContentAlignmentProperty, value);
    }

    public double MinItemWidth
    {
        get => GetValue(MinItemWidthProperty);
        set => SetValue(MinItemWidthProperty, value);
    }

    #endregion

    // Reverse the entire signed range so earlier panel arrows paint above the following frame.
    public static readonly IValueConverter PanelOrderConverter = new FuncValueConverter<int, int>(number => ~number);

    private double[] _itemBases        = [];
    private double[] _contentBases     = [];
    private double[] _computedWidths   = [];
    private double   _computedForWidth = double.NaN;

    static StepsPanel()
    {
        AffectsMeasure<StepsPanel>(
            TypeProperty,
            OrientationProperty,
            TitlePlacementProperty,
            OffsetProperty,
            MinItemWidthProperty);
        AffectsArrange<StepsPanel>(
            TypeProperty,
            OrientationProperty,
            TitlePlacementProperty,
            OffsetProperty,
            HorizontalContentAlignmentProperty,
            MinItemWidthProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        return Orientation == Orientation.Vertical
            ? MeasureVertically(availableSize)
            : MeasureHorizontally(availableSize);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Orientation == Orientation.Vertical)
        {
            ArrangeVertically(finalSize);
        }
        else if (_computedWidths.Length > 0)
        {
            ArrangeHorizontally(finalSize);
        }
        return finalSize;
    }

    private bool HasEqualCells => Type is StepsType.Navigation or StepsType.Panel ||
        StepsItemLayoutPanel.ResolveTitlePlacement(Type, Orientation, TitlePlacement) == Orientation.Vertical;

    private int LeadingCells => Type == StepsType.Inline ? Math.Max(0, Offset) : 0;

    private Size MeasureVertically(Size availableSize)
    {
        var width  = 0d;
        var height = 0d;
        foreach (var child in Children)
        {
            child.Measure(availableSize);
            if (!child.IsVisible)
            {
                continue;
            }

            width = Math.Max(width, child.DesiredSize.Width);
            height += child.DesiredSize.Height;
        }

        return new Size(width, height);
    }

    private Size MeasureHorizontally(Size availableSize)
    {
        var count = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                count++;
            }
        }
        if (_itemBases.Length != count)
        {
            _itemBases = new double[count];
            _contentBases = new double[count];
            _computedWidths = new double[count];
        }

        var index = 0;
        var natural = new Size(double.PositiveInfinity, availableSize.Height);
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                child.Measure(availableSize);
                continue;
            }

            child.Measure(natural);
            var basis = child.DesiredSize.Width;
            var connector = child is StepsItem item ? item.MeasuredConnectorWidth : 0;
            _itemBases[index] = basis;
            _contentBases[index++] = Math.Max(0, basis - connector);
        }
        if (count == 0)
        {
            return default;
        }

        // Auto-sized parents need the intrinsic width. Only arrange consumes extra stretch space.
        ComputeWidths(Math.Min(availableSize.Width, CalculateNaturalWidth()));
        var width = _computedWidths[0] * LeadingCells;
        var height = 0d;
        index = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                var cell = _computedWidths[index++];
                child.Measure(new Size(cell, availableSize.Height));
                width += cell;
                height = Math.Max(height, child.DesiredSize.Height);
            }
        }

        return new Size(width, height);
    }

    private double CalculateNaturalWidth()
    {
        var minWidth = Type == StepsType.Panel ? 0 : Math.Max(0, MinItemWidth);
        var cellWidth = minWidth;
        for (var index = 0; index < _itemBases.Length - 1; index++)
        {
            cellWidth = Math.Max(cellWidth, _itemBases[index]);
        }

        var last = Math.Max(minWidth, _itemBases[^1]);
        return HasEqualCells
            ? Math.Max(cellWidth, last) * (_itemBases.Length + (double)LeadingCells)
            : cellWidth * (_itemBases.Length - 1) + last;
    }

    private void ComputeWidths(double availableWidth)
    {
        _computedForWidth = availableWidth;
        var count = _itemBases.Length;
        var minimum = Type == StepsType.Panel ? 0 : Math.Max(0, MinItemWidth);
        if (HasEqualCells)
        {
            Array.Fill(_computedWidths, Math.Max(minimum, availableWidth / (count + (double)LeadingCells)));
            return;
        }

        if (count == 1)
        {
            _computedWidths[0] = Math.Max(minimum, Math.Min(_itemBases[0], availableWidth));
            return;
        }

        var total = 0d;
        var content = 0d;
        for (var i = 0; i < count; i++)
        {
            total += Math.Max(minimum, _itemBases[i]);
            content += Math.Max(minimum, _contentBases[i]);
        }

        if (total <= availableWidth)
        {
            StretchItems(availableWidth, minimum);
        }
        else if (content <= availableWidth)
        {
            // Only the preceding items have rails. Shrinking their whole widths proportionally can
            // erase the last heading while those rails still have space to give up.
            var fraction = (availableWidth - content) / (total - content);
            for (var i = 0; i < count; i++)
            {
                var body = Math.Max(minimum, _contentBases[i]);
                _computedWidths[i] = body + (Math.Max(minimum, _itemBases[i]) - body) * fraction;
            }
        }
        else
        {
            ShrinkItems(availableWidth, minimum);
        }
    }

    private void StretchItems(double availableWidth, double minimum)
    {
        // Keep the last item at its content width. Reserve wide headings before dividing the
        // remaining space, otherwise a heading wider than the average pushes the last item out.
        var last = _itemBases.Length - 1;
        _computedWidths[last] = Math.Max(minimum, _itemBases[last]);
        var remaining = availableWidth - _computedWidths[last];
        var share = remaining / last;
        while (true)
        {
            var reserved = 0d;
            var flexible = 0;
            for (var i = 0; i < last; i++)
            {
                if (_itemBases[i] > share)
                {
                    reserved += _itemBases[i];
                }
                else
                {
                    flexible++;
                }
            }

            if (flexible == 0 || (remaining - reserved) / flexible >= share)
            {
                break;
            }
            share = (remaining - reserved) / flexible;
        }

        for (var i = 0; i < last; i++)
        {
            _computedWidths[i] = Math.Max(share, _itemBases[i]);
        }
    }

    private void ShrinkItems(double availableWidth, double minimum)
    {
        // Scale unfrozen items proportionally, redistributing the cost of each minimum width.
        var scale = 1d;
        while (true)
        {
            var active = 0d;
            var remaining = availableWidth;
            foreach (var basis in _contentBases)
            {
                if (basis * scale <= minimum)
                {
                    remaining -= minimum;
                }
                else
                {
                    active += basis;
                }
            }

            if (active <= 0 || remaining <= 0)
            {
                Array.Fill(_computedWidths, minimum);
                return;
            }
            if (remaining / active >= scale)
            {
                break;
            }
            scale = remaining / active;
        }

        for (var i = 0; i < _contentBases.Length; i++)
        {
            _computedWidths[i] = Math.Max(minimum, _contentBases[i] * scale);
        }
    }

    private void ArrangeHorizontally(Size finalSize)
    {
        if (!MathUtils.AreClose(finalSize.Width, _computedForWidth))
        {
            ComputeWidths(finalSize.Width);
        }

        var height = finalSize.Height;
        if (Type is not (StepsType.Navigation or StepsType.Panel))
        {
            var desired = 0d;
            foreach (var child in Children)
            {
                if (child.IsVisible)
                {
                    desired = Math.Max(desired, child.DesiredSize.Height);
                }
            }
            height = Math.Min(height, desired);
        }

        var y = Math.Max(0, (finalSize.Height - height) / 2);
        var scale = UseLayoutRounding ? LayoutHelper.GetLayoutScale(this) : 0;
        var x = _computedWidths[0] * LeadingCells;
        var left = scale > 0 ? LayoutHelper.RoundLayoutValue(x, scale) : x;
        var index = 0;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            // Round shared edges once. Rounding each width independently can overlap adjacent hit targets.
            x += _computedWidths[index++];
            var right = scale > 0 ? LayoutHelper.RoundLayoutValue(x, scale) : x;
            child.Arrange(new Rect(left, y, right - left, height));
            left = right;
        }
    }

    private void ArrangeVertically(Size finalSize)
    {
        var width = finalSize.Width;
        var x = 0d;
        if (Type == StepsType.Navigation && HorizontalContentAlignment != HorizontalAlignment.Stretch)
        {
            var desired = 0d;
            foreach (var child in Children)
            {
                if (child.IsVisible)
                {
                    desired = Math.Max(desired, child.DesiredSize.Width);
                }
            }

            width = Math.Min(width, desired);
            x = HorizontalContentAlignment switch
            {
                HorizontalAlignment.Right  => finalSize.Width - width,
                HorizontalAlignment.Center => (finalSize.Width - width) / 2,
                _                          => 0
            };
        }

        var y = 0d;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                var height = child.DesiredSize.Height;
                child.Arrange(new Rect(x, y, width, height));
                y += height;
            }
        }
    }
}
