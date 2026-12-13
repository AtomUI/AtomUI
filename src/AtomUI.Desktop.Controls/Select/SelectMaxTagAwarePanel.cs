using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal class SelectMaxTagAwarePanel : StackPanel
{
    #region 公共属性定义

    public static readonly StyledProperty<int?> MaxTagCountProperty =
        AvaloniaProperty.Register<SelectMaxTagAwarePanel, int?>(nameof(MaxTagCount));

    public int? MaxTagCount
    {
        get => GetValue(MaxTagCountProperty);
        set => SetValue(MaxTagCountProperty, value);
    }
    #endregion

    private int _visibleCount;

    static SelectMaxTagAwarePanel()
    {
        AffectsMeasure<SelectMaxTagAwarePanel>(MaxTagCountProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        // Both hosts place the summary and editor after the option tags. Only reserve the summary
        // when the uncollapsed row exceeds either limit.
        if (Children.Count < 2 || Children[^2] is not SelectRemainInfoTag summary ||
            Children[^1] is not SelectFilterTextBox editor)
        {
            return size;
        }

        var count = Children.Count - 2;
        var limit = Math.Clamp(MaxTagCount ?? count, 0, count);
        var inputWidth = editor.IsVisible ? editor.DesiredSize.Width : 0;
        var width = 0d;
        _visibleCount = 0;
        while (_visibleCount < limit)
        {
            var next = width + Children[_visibleCount].DesiredSize.Width;
            if (next + (editor.IsVisible ? Spacing + inputWidth : 0) > availableSize.Width)
            {
                break;
            }
            width = next + Spacing;
            _visibleCount++;
        }

        if (_visibleCount == count)
        {
            var naturalWidth = editor.IsVisible ? width + inputWidth : Math.Max(0, width - Spacing);
            return size.WithWidth(naturalWidth);
        }

        // Removing a tag can change the number of digits in the summary. Measure the actual text
        // before accepting the last visible tag.
        var constraint = new Size(double.PositiveInfinity, availableSize.Height);
        while (true)
        {
            summary.SetRemainText(count - _visibleCount);
            summary.Measure(constraint);
            var collapsed = width + summary.DesiredSize.Width + (editor.IsVisible ? Spacing + inputWidth : 0);
            if (_visibleCount == 0 || collapsed <= availableSize.Width)
            {
                return size.WithWidth(collapsed);
            }
            _visibleCount--;
            width -= Children[_visibleCount].DesiredSize.Width + Spacing;
        }
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count < 2 || Children[^2] is not SelectRemainInfoTag summary ||
            Children[^1] is not SelectFilterTextBox editor)
        {
            return base.ArrangeOverride(finalSize);
        }

        var x = 0d;
        var count = Children.Count - 2;
        for (var i = 0; i <= count; i++)
        {
            var child = Children[i];
            var visible = child == summary ? _visibleCount < count : i < _visibleCount;
            if (visible)
            {
                var width = Math.Min(child.DesiredSize.Width, Math.Max(0, finalSize.Width - x));
                child.Arrange(new Rect(x, 0, width, finalSize.Height));
                x += width + Spacing;
            }
            else
            {
                child.Arrange(new Rect(finalSize.Width, 0, 0, 0));
            }
        }
        editor.Arrange(new Rect(x, 0, Math.Max(0, finalSize.Width - x), finalSize.Height));
        RaiseEvent(new RoutedEventArgs(HorizontalSnapPointsChangedEvent));
        return finalSize;
    }
}
