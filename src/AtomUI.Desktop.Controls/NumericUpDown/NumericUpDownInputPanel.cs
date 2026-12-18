using Avalonia;
using Avalonia.Controls;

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

    static NumericUpDownInputPanel()
    {
        AffectsMeasure<NumericUpDownInputPanel>(PrefixSpacingProperty, SuffixSpacingProperty);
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
        var left = 0d;
        var right = finalSize.Width;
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
}
