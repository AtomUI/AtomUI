using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media.TextFormatting;
using AvaloniaTextBlock = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls;

internal sealed class InputTextPanel : Panel
{
    // Existing content and validation styles target the original template panel.
    protected override Type StyleKeyOverride => typeof(Panel);

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var child in Children)
        {
            var offset = child.IsVisible ? GetTextOffset(child, finalSize.Height) : 0;
            child.Arrange(new Rect(0, offset, finalSize.Width, finalSize.Height));
        }

        return finalSize;
    }

    private double GetTextOffset(Control child, double height)
    {
        var text = child switch
        {
            VisualLayerManager { Child: TextPresenter presenter } => presenter,
            ContentPresenter { ContentTemplate: null, Content: not Control, Child: AvaloniaTextBlock block } => block,
            _ => child
        };

        if (height <= 0 || text.VerticalAlignment is VerticalAlignment.Top or VerticalAlignment.Bottom)
        {
            return 0;
        }

        var layout = text switch
        {
            TextPresenter presenter => presenter.TextLayout,
            AvaloniaTextBlock block => block.TextLayout,
            _ => null
        };

        if (layout?.TextLines is not [var line] || line.TextRuns is not [ShapedTextRun run, ..])
        {
            return 0;
        }

        // Match the presenter's arranged line box, including the small text area's margins.
        var scale = UseLayoutRounding ? LayoutHelper.GetLayoutScale(this) : 1;
        var margin = UseLayoutRounding ? LayoutHelper.RoundLayoutThickness(text.Margin, scale) : text.Margin;
        height -= margin.Top + margin.Bottom;
        var lineHeight = UseLayoutRounding ? LayoutHelper.RoundLayoutValueUp(layout.Height, scale) : layout.Height;
        if (height <= 0 || (height > lineHeight && text.VerticalAlignment != VerticalAlignment.Center))
        {
            return 0;
        }

        // A short line box can retain the font's full ascent. The font's strike position
        // gives a stable optical midline even as the user types letters with descenders.
        var metrics = run.TextMetrics;
        if (metrics.StrikethroughPosition >= 0)
        {
            return 0;
        }

        // Glyphs snap to the baseline before the font's optical offset is applied.
        // Account for the existing center alignment separately, including overflow.
        var baseline = UseLayoutRounding ? LayoutHelper.RoundLayoutValue(line.Baseline, scale) : line.Baseline;
        var offset = height / 2 - baseline - metrics.StrikethroughPosition;
        var origin = text.VerticalAlignment == VerticalAlignment.Center ? (height - layout.Height) / 2 : 0;
        if (UseLayoutRounding)
        {
            return (Math.Truncate(offset * scale) - Math.Round(origin * scale, MidpointRounding.AwayFromZero)) / scale;
        }

        return offset - origin;
    }
}
