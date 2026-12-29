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

    static InputTextPanel()
    {
        AffectsArrange<InputTextPanel>(UseLayoutRoundingProperty);
    }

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

        // Avalonia already centers the font within a line that fits its natural height.
        // A shorter line can retain the full ascent and push the baseline down.
        var metrics = run.TextMetrics;
        if (line.Height >= metrics.LineHeight)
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

        // Center the natural line box and account for the presenter's existing alignment.
        var targetBaseline = metrics.Baseline + (height - metrics.LineHeight) / 2;
        var baseline = line.Baseline;
        var origin = text.VerticalAlignment == VerticalAlignment.Center ? (height - layout.Height) / 2 : 0;
        if (UseLayoutRounding)
        {
            targetBaseline = LayoutHelper.RoundLayoutValue(targetBaseline, scale);
            baseline = LayoutHelper.RoundLayoutValue(baseline, scale);
            origin = Math.Round(origin * scale, MidpointRounding.AwayFromZero) / scale;
        }

        return targetBaseline - baseline - origin;
    }
}
