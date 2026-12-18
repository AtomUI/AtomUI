using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

// The template supplies the two actions, the seam background and the divider.
// Only an inset separator adds to the natural width. A solid seam uses the start
// of the secondary slot and adjacent outlines share one border.
internal sealed class SplitButtonPanel : Panel
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> UseInsetSeparatorProperty =
        SplitButton.UseInsetSeparatorProperty.AddOwner<SplitButtonPanel>();

    internal bool UseInsetSeparator
    {
        get => GetValue(UseInsetSeparatorProperty);
        set => SetValue(UseInsetSeparatorProperty, value);
    }

    #endregion

    static SplitButtonPanel()
    {
        AffectsMeasure<SplitButtonPanel>(UseInsetSeparatorProperty);
        AffectsParentArrange<SplitButtonPanel>(Button.EffectiveVariantProperty, Button.BorderThicknessProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var primary   = Children[0];
        var secondary = Children[1];
        var separator = Children[2];
        secondary.Measure(availableSize);
        separator.Measure(availableSize);
        Children[3].Measure(separator.DesiredSize);

        var reserved = secondary.DesiredSize.Width;
        if (UseInsetSeparator)
        {
            reserved += separator.DesiredSize.Width;
        }

        primary.Measure(new Size(Math.Max(0, availableSize.Width - reserved), availableSize.Height));
        return new Size(primary.DesiredSize.Width + reserved,
            Math.Max(primary.DesiredSize.Height, secondary.DesiredSize.Height));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var primary   = Children[0];
        var secondary = (Button)Children[1];
        var separator = Children[2];
        var seam      = Math.Min(separator.DesiredSize.Width, finalSize.Width);
        var split     = Math.Max(0, finalSize.Width - secondary.DesiredSize.Width - (UseInsetSeparator ? seam : 0));
        var start     = Math.Min(finalSize.Width, split + seam);
        if (secondary.EffectiveVariant is ButtonVariant.Outlined or ButtonVariant.Dashed)
        {
            start = Math.Max(0, split - BorderUtils.BuildRenderScaleAwareThickness(this, secondary.BorderThickness.Left));
        }

        primary.Arrange(new Rect(0, 0, split, finalSize.Height));
        secondary.Arrange(new Rect(start, 0, finalSize.Width - start, finalSize.Height));
        var slotWidth = Math.Max(0, start - split);
        separator.Arrange(new Rect(split, 0, slotWidth, finalSize.Height));

        // The full-height divider uses the logical border width before layout
        // rounding. Only the inset stroke stays one physical pixel wide.
        var stroke = UseInsetSeparator ? 1 / LayoutHelper.GetLayoutScale(this) : separator.Width;
        var lineWidth = Math.Min(slotWidth, stroke);
        Children[3].Arrange(new Rect(start - lineWidth, 0, lineWidth, finalSize.Height));
        return finalSize;
    }
}
