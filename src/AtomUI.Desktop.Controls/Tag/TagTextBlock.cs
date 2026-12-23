using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class TagTextBlock : TextBlock
{
    public static readonly StyledProperty<bool> IsInkCenteredProperty =
        AvaloniaProperty.Register<TagTextBlock, bool>(nameof(IsInkCentered));

    public bool IsInkCentered
    {
        get => GetValue(IsInkCenteredProperty);
        set => SetValue(IsInkCenteredProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(TextBlock);

    static TagTextBlock()
    {
        AffectsRender<TagTextBlock>(IsInkCenteredProperty);
    }

    protected override void RenderTextLayout(DrawingContext context, Point origin)
    {
        var layout = TextLayout;
        if (IsInkCentered && layout.TextLines.Count == 1 && layout.Extent > 0)
        {
            // The line box includes the font's ascent and descent. Align the visible ink
            // with the close button even when the line is taller than the available slot.
            var top = (Bounds.Height + Padding.Top - Padding.Bottom - layout.Extent) / 2;
            if (UseLayoutRounding)
            {
                top = LayoutHelper.RoundLayoutValue(top, LayoutHelper.GetLayoutScale(this));
            }

            var inkTop = layout.Height + layout.OverhangAfter - layout.Extent;
            origin = origin.WithY(top - inkTop);
        }

        base.RenderTextLayout(context, origin);
    }
}
