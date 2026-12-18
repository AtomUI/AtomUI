using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

// The editor and both affixes move together. Hover changes only the arranged viewport, so an
// auto-sized spinner keeps its natural width throughout the handle transition.
internal sealed class ButtonSpinnerContentViewport : Decorator
{
    internal static readonly StyledProperty<double> ContentLeftShiftProperty =
        ButtonSpinnerDecoratedBox.ContentLeftShiftProperty.AddOwner<ButtonSpinnerContentViewport>();

    internal static readonly StyledProperty<double> ContentRightShiftProperty =
        ButtonSpinnerDecoratedBox.ContentRightShiftProperty.AddOwner<ButtonSpinnerContentViewport>();

    internal double ContentLeftShift
    {
        get => GetValue(ContentLeftShiftProperty);
        set => SetValue(ContentLeftShiftProperty, value);
    }

    internal double ContentRightShift
    {
        get => GetValue(ContentRightShiftProperty);
        set => SetValue(ContentRightShiftProperty, value);
    }

    static ButtonSpinnerContentViewport()
    {
        AffectsArrange<ButtonSpinnerContentViewport>(ContentLeftShiftProperty, ContentRightShiftProperty);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var left = Math.Clamp(ContentLeftShift, 0, finalSize.Width);
        var right = Math.Clamp(finalSize.Width + ContentRightShift, left, finalSize.Width);
        if (UseLayoutRounding)
        {
            var scale = LayoutHelper.GetLayoutScale(this);
            left = LayoutHelper.RoundLayoutValue(left, scale);
            right = LayoutHelper.RoundLayoutValue(right, scale);
        }
        Child?.Arrange(new Rect(left, 0, right - left, finalSize.Height));
        return finalSize;
    }
}
