using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal class NumericUpDownInputPanel : Panel
{
    #region 内部属性定义

    internal static readonly StyledProperty<double> PrefixSpacingProperty =
        AvaloniaProperty.Register<NumericUpDownInputPanel, double>(nameof(PrefixSpacing));

    internal static readonly StyledProperty<double> SuffixSpacingProperty =
        AvaloniaProperty.Register<NumericUpDownInputPanel, double>(nameof(SuffixSpacing));

    internal double PrefixSpacing
    {
        get => GetValue(PrefixSpacingProperty);
        set => SetValue(PrefixSpacingProperty, value);
    }

    internal double SuffixSpacing
    {
        get => GetValue(SuffixSpacingProperty);
        set => SetValue(SuffixSpacingProperty, value);
    }

    #endregion

    private ButtonSpinnerDecoratedBox? _frame;

    static NumericUpDownInputPanel()
    {
        AffectsMeasure<NumericUpDownInputPanel>(PrefixSpacingProperty, SuffixSpacingProperty);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        // The current frame belongs to the nested spinner template. Only the layout pass needs its
        // animated offsets. Binding two copies through ancestor paths allocates observers on every
        // reparent. Read both from the same frame at arrange time and invalidate once per layout pass.
        _frame = this.FindAncestorOfType<ButtonSpinnerDecoratedBox>();
        if (_frame is not null)
        {
            _frame.PropertyChanged += HandleFramePropertyChanged;
        }
        InvalidateArrange();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_frame is not null)
        {
            _frame.PropertyChanged -= HandleFramePropertyChanged;
            _frame = null;
        }
        base.OnDetachedFromVisualTree(e);
    }

    // Both modes supply the same three children. Only the occupied slots contribute a gap.
    // Hover changes the arranged viewport, never the natural width of the whole field.
    protected override Size MeasureOverride(Size availableSize)
    {
        var prefix = Children[0];
        var suffix = Children[1];
        var editor = Children[2];

        prefix.Measure(availableSize);
        var reserved = prefix.DesiredSize.Width > 0 ? prefix.DesiredSize.Width + PrefixSpacing : 0;
        suffix.Measure(new Size(Math.Max(0, availableSize.Width - reserved), availableSize.Height));
        if (suffix.DesiredSize.Width > 0)
        {
            reserved += suffix.DesiredSize.Width + SuffixSpacing;
        }
        editor.Measure(new Size(Math.Max(0, availableSize.Width - reserved), availableSize.Height));
        return new Size(reserved + editor.DesiredSize.Width,
            Math.Max(editor.DesiredSize.Height, Math.Max(prefix.DesiredSize.Height, suffix.DesiredSize.Height)));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var prefix = Children[0];
        var suffix = Children[1];
        var editor = Children[2];
        var left = Math.Clamp(_frame?.ContentLeftShift ?? 0, 0d, finalSize.Width);
        var right = Math.Clamp(finalSize.Width + (_frame?.ContentRightShift ?? 0), left, finalSize.Width);
        if (UseLayoutRounding)
        {
            var scale = LayoutHelper.GetLayoutScale(this);
            left = LayoutHelper.RoundLayoutValue(left, scale);
            right = LayoutHelper.RoundLayoutValue(right, scale);
        }

        var prefixWidth = Math.Min(prefix.DesiredSize.Width, right - left);
        prefix.Arrange(new Rect(left, 0, prefixWidth, finalSize.Height));
        if (prefixWidth > 0)
        {
            left = Math.Min(right, left + prefixWidth + PrefixSpacing);
        }
        if (suffix.DesiredSize.Width > 0)
        {
            right = Math.Max(left, right - SuffixSpacing);
        }
        var suffixWidth = Math.Min(suffix.DesiredSize.Width, right - left);
        right -= suffixWidth;
        suffix.Arrange(new Rect(right, 0, suffixWidth, finalSize.Height));
        editor.Arrange(new Rect(left, 0, right - left, finalSize.Height));
        return finalSize;
    }

    private void HandleFramePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ButtonSpinnerDecoratedBox.ContentLeftShiftProperty ||
            e.Property == ButtonSpinnerDecoratedBox.ContentRightShiftProperty)
        {
            InvalidateArrange();
        }
    }
}
