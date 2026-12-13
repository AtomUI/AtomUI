using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Lays out the two rails and the intervening title in the separator template.
/// </summary>
internal sealed class SeparatorPanel : Panel
{
    private const double MaxTitleShare = 0.75;

    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);
        if (TemplatedParent is not AbstractSeparator owner)
        {
            return desired;
        }

        if (owner.Orientation == Orientation.Vertical)
        {
            var thickness = Math.Max(1, owner.LineWidth) + Math.Max(0, owner.VerticalMarginInline);
            var height    = double.IsFinite(availableSize.Height) ? Math.Max(owner.FontSize, availableSize.Height) : owner.FontSize;
            return new Size(thickness, height);
        }

        var hasTitle = Children is [_, TextBlock { IsVisible: true }, _];
        var width = availableSize.Width;
        if (double.IsPositiveInfinity(width))
        {
            width = hasTitle ? (desired.Width + 2 * GetTitlePadding(owner)) / MaxTitleShare : 0;
        }

        return new Size(width, hasTitle ? Math.Max(desired.Height, owner.LineWidth) : owner.LineWidth * 3);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (TemplatedParent is not AbstractSeparator owner ||
            Children is not [SeparatorRail start, TextBlock title, SeparatorRail end])
        {
            return base.ArrangeOverride(finalSize);
        }

        if (owner.Orientation == Orientation.Vertical || !title.IsVisible)
        {
            start.Arrange(owner.Orientation == Orientation.Vertical ? GetVerticalRail(owner, finalSize) : new Rect(finalSize));
            end.Arrange(default);
            title.Arrange(default);
            return finalSize;
        }

        // Keep a quarter of the width for the rails. On a narrow line the gaps shrink before the text disappears.
        var width      = finalSize.Width;
        var titleSpace = width * MaxTitleShare;
        var padding    = Math.Min(GetTitlePadding(owner), titleSpace / 3);
        var textWidth  = Math.Min(title.DesiredSize.Width, titleSpace - padding * 2);
        var remaining  = Math.Max(0, width - textWidth - padding * 2);
        var position   = owner.TitlePosition;
        var centered   = position == SeparatorTitlePosition.Center;
        var automatic  = double.IsNaN(owner.TitleEdgeDistance);
        var nearWidth  = automatic ? width * Math.Clamp(owner.OrientationMarginPercent, 0, 1) : owner.TitleEdgeDistance;
        nearWidth = Math.Min(nearWidth, remaining / 2);

        // The visual tree mirrors the local coordinates in RTL. Left and Right name physical edges.
        var nearStart  = (position == SeparatorTitlePosition.Left) != (owner.FlowDirection == FlowDirection.RightToLeft);
        var before     = centered ? remaining / 2 : nearStart ? nearWidth : remaining - nearWidth;
        var textLeft   = before + padding;
        var startWidth = centered || automatic || !nearStart ? before : 0;
        var endWidth   = centered || automatic || nearStart ? remaining - before : 0;

        // Round the width directly. Rounding both edges can lose a pixel and ellipsize a title that fits.
        if (UseLayoutRounding)
        {
            var scale = LayoutHelper.GetLayoutScale(this);
            textWidth  = LayoutHelper.RoundLayoutValue(textWidth, scale);
            textLeft   = Math.Min(width - textWidth, LayoutHelper.RoundLayoutValue(textLeft, scale));
            startWidth = Math.Min(textLeft, LayoutHelper.RoundLayoutValue(startWidth, scale));
            endWidth   = Math.Min(Math.Max(0, width - textLeft - textWidth), LayoutHelper.RoundLayoutValue(endWidth, scale));
        }

        start.Arrange(new Rect(0, 0, startWidth, finalSize.Height));
        title.Arrange(new Rect(textLeft, 0, textWidth, finalSize.Height));
        end.Arrange(new Rect(width - endWidth, 0, endWidth, finalSize.Height));
        return finalSize;
    }

    private static double GetTitlePadding(AbstractSeparator owner) =>
        Math.Max(0, owner.TextPaddingInline) * owner.FontSize;

    private static Rect GetVerticalRail(AbstractSeparator owner, Size size)
    {
        var margin = owner.VerticalMarginBlock ?? owner.DefaultVerticalMarginBlock;
        if (owner.VerticalMarginBlock is null && margin == default &&
            double.IsNaN(owner.Height) && owner.VerticalAlignment != VerticalAlignment.Stretch)
        {
            var inset = Math.Round(size.Height * 0.2);
            margin = new Thickness(0, inset);
        }

        var top    = Math.Clamp(margin.Top, 0, size.Height);
        var bottom = Math.Max(0, margin.Bottom);
        return new Rect(0, top, size.Width, Math.Max(0, size.Height - top - bottom));
    }
}
