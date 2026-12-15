using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Reserves two equal editor slots around the separator. A long placeholder must not
/// contribute a minimum width to its column or push the opposite editor out of view.
/// </summary>
internal sealed class RangeDatePickerInputPanel : Panel
{
    #region 内部属性定义

    internal static readonly StyledProperty<double> EditorWidthProperty =
        AvaloniaProperty.Register<RangeDatePickerInputPanel, double>(nameof(EditorWidth));

    internal double EditorWidth
    {
        get => GetValue(EditorWidthProperty);
        set => SetValue(EditorWidthProperty, value);
    }

    #endregion

    static RangeDatePickerInputPanel()
    {
        AffectsMeasure<RangeDatePickerInputPanel>(EditorWidthProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count != 3)
        {
            return base.MeasureOverride(availableSize);
        }

        var separator = Children[1];
        separator.Measure(availableSize);
        var width = Math.Min(EditorWidth, Math.Max(0, availableSize.Width - separator.DesiredSize.Width) / 2);
        var slot = new Size(width, availableSize.Height);
        Children[0].Measure(slot);
        Children[2].Measure(slot);
        var height = Math.Max(Children[0].DesiredSize.Height, Children[2].DesiredSize.Height);
        return new Size(2 * width + separator.DesiredSize.Width, Math.Max(height, separator.DesiredSize.Height));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count != 3)
        {
            return base.ArrangeOverride(finalSize);
        }

        var separator = Math.Min(Children[1].DesiredSize.Width, finalSize.Width);
        var width = (finalSize.Width - separator) / 2;
        Children[0].Arrange(new Rect(0, 0, width, finalSize.Height));
        Children[1].Arrange(new Rect(width, 0, separator, finalSize.Height));
        Children[2].Arrange(new Rect(width + separator, 0, width, finalSize.Height));
        return finalSize;
    }
}
