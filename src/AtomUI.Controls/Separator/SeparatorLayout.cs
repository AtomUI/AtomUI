using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal readonly record struct SeparatorLayout(Panel Panel, SeparatorRail Start, TextBlock Title, SeparatorRail End)
{
    private const double MaxTitleShare = 0.75;

    private bool HasTitle(AbstractSeparator owner) => !string.IsNullOrEmpty(owner.Title) && Title.IsVisible;

    private bool IsNearStart(AbstractSeparator owner) =>
        (owner.TitlePosition == SeparatorTitlePosition.Left) != (Panel.FlowDirection == FlowDirection.RightToLeft);

    internal Size Measure(AbstractSeparator owner, Size availableSize)
    {
        if (owner.Orientation == Orientation.Vertical)
        {
            var thickness = Math.Max(1, Start.LineWidth) + Math.Max(0, owner.VerticalMarginInline);
            var height = double.IsFinite(availableSize.Height) ? Math.Max(owner.FontSize, availableSize.Height) : owner.FontSize;
            return new Size(thickness, height);
        }

        var hasTitle = HasTitle(owner);
        var width = availableSize.Width;
        if (double.IsPositiveInfinity(width))
        {
            width = hasTitle ? (Title.DesiredSize.Width + 2 * GetTitlePadding(owner)) / MaxTitleShare : 0;
        }
        if (!hasTitle)
        {
            return new Size(width, Start.LineWidth * 3);
        }

        var lineWidth = owner.IsTitleEdgeLineVisible || owner.TitlePosition == SeparatorTitlePosition.Center
            ? Math.Max(Start.LineWidth, End.LineWidth)
            : IsNearStart(owner) ? End.LineWidth : Start.LineWidth;
        return new Size(width, Math.Max(Title.DesiredSize.Height, lineWidth));
    }

    internal void Arrange(AbstractSeparator owner, Size finalSize)
    {
        if (owner.Orientation == Orientation.Vertical || !HasTitle(owner))
        {
            Start.Arrange(owner.Orientation == Orientation.Vertical ? GetVerticalRail(owner, finalSize) : new Rect(finalSize));
            End.Arrange(default);
            Title.Arrange(default);
            return;
        }

        var width      = finalSize.Width;
        var titleSpace = width * MaxTitleShare;
        var padding    = Math.Min(GetTitlePadding(owner), titleSpace / 3);
        var textWidth  = Math.Min(Title.DesiredSize.Width, titleSpace - padding * 2);
        var center     = (width - textWidth) / 2;
        var centered   = owner.TitlePosition == SeparatorTitlePosition.Center;
        var distance   = owner.TitleEdgeDistance ?? (width * Math.Clamp(owner.OrientationMarginPercent, 0, 1) + padding);
        var near       = centered ? center : Math.Min(distance, center);
        var nearStart  = IsNearStart(owner);
        var textLeft   = nearStart ? near : width - textWidth - near;
        var showNear   = centered || owner.IsTitleEdgeLineVisible;
        var startWidth = showNear || !nearStart ? Math.Max(0, textLeft - padding) : 0;
        var endWidth   = showNear || nearStart ? Math.Max(0, width - textLeft - textWidth - padding) : 0;

        // Round the width directly. Rounding both edges can lose a pixel and ellipsize a title that fits.
        if (Panel.UseLayoutRounding)
        {
            var scale = LayoutHelper.GetLayoutScale(Panel);
            textWidth  = LayoutHelper.RoundLayoutValue(textWidth, scale);
            textLeft   = Math.Min(width - textWidth, LayoutHelper.RoundLayoutValue(textLeft, scale));
            startWidth = Math.Min(textLeft, LayoutHelper.RoundLayoutValue(startWidth, scale));
            endWidth   = Math.Min(Math.Max(0, width - textLeft - textWidth), LayoutHelper.RoundLayoutValue(endWidth, scale));
        }

        Start.Arrange(new Rect(0, 0, startWidth, finalSize.Height));
        Title.Arrange(new Rect(textLeft, 0, textWidth, finalSize.Height));
        End.Arrange(new Rect(width - endWidth, 0, endWidth, finalSize.Height));
    }

    private static double GetTitlePadding(AbstractSeparator owner) =>
        Math.Max(0, owner.TextPaddingInline) * owner.FontSize;

    private static Rect GetVerticalRail(AbstractSeparator owner, Size size)
    {
        var margin = owner.DefaultVerticalMarginBlock;
        if (margin.Top == 0 && margin.Bottom == 0 &&
            double.IsNaN(owner.Height) && owner.VerticalAlignment != VerticalAlignment.Stretch)
        {
            var inset = Math.Round(size.Height * 0.2);
            margin = new Thickness(0, inset);
        }

        var top    = Math.Clamp(owner.TopInset ?? margin.Top, 0, size.Height);
        var bottom = Math.Max(0, owner.BottomInset ?? margin.Bottom);
        return new Rect(0, top, size.Width, Math.Max(0, size.Height - top - bottom));
    }
}
