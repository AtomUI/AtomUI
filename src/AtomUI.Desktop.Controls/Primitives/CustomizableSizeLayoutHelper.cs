using Avalonia;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

internal static class CustomizableSizeLayoutHelper
{
    // A template panel can keep its final rectangle when a preset and the explicit height
    // change together. Its children still need fresh slots for their new desired widths.
    public static readonly AttachedProperty<CustomizableSizeType> ArrangeSizeTypeProperty =
        AvaloniaProperty.RegisterAttached<Layoutable, CustomizableSizeType>(
            "ArrangeSizeType", typeof(CustomizableSizeLayoutHelper), CustomizableSizeType.Middle);

    static CustomizableSizeLayoutHelper()
    {
        ArrangeSizeTypeProperty.Changed.AddClassHandler<Layoutable>(static (panel, _) => panel.InvalidateArrange());
    }

    public static CustomizableSizeType GetArrangeSizeType(Layoutable panel) => panel.GetValue(ArrangeSizeTypeProperty);

    public static void SetArrangeSizeType(Layoutable panel, CustomizableSizeType value) =>
        panel.SetValue(ArrangeSizeTypeProperty, value);

    public static bool TryCalculateCustomContentHeight(
        CustomizableSizeType sizeType,
        double controlHeight,
        double maxHeight,
        Thickness contentPadding,
        Thickness borderThickness,
        double minContentHeight,
        out double contentHeight)
    {
        contentHeight = double.NaN;
        var height = double.IsNaN(controlHeight) ? maxHeight : Math.Min(controlHeight, maxHeight);
        if (!CanUseCustomMetrics(sizeType, height, minContentHeight))
        {
            return false;
        }

        var availableHeight = CalculateAvailableContentHeight(height, contentPadding, borderThickness);
        contentHeight = Math.Max(0, availableHeight);
        return true;
    }

    // Only the theme default is fitted. A local or styled Padding replaces the entire binding.
    public static Thickness FitVerticalPadding(Thickness padding, double height, double lineHeight)
    {
        var total = padding.Top + padding.Bottom;
        if (!double.IsFinite(height) || total <= 0 || height >= lineHeight + total)
        {
            return padding;
        }

        var ratio = Math.Max(0, height - lineHeight) / total;
        return new Thickness(padding.Left, padding.Top * ratio, padding.Right, padding.Bottom * ratio);
    }

    private static bool CanUseCustomMetrics(
        CustomizableSizeType sizeType,
        double controlHeight,
        double minContentHeight)
    {
        return sizeType == CustomizableSizeType.Custom &&
               IsUsablePositiveNumber(controlHeight) &&
               IsUsablePositiveNumber(minContentHeight);
    }

    private static double CalculateAvailableContentHeight(
        double controlHeight,
        Thickness contentPadding,
        Thickness borderThickness)
    {
        return controlHeight -
               contentPadding.Top -
               contentPadding.Bottom -
               borderThickness.Top -
               borderThickness.Bottom;
    }

    private static bool IsUsablePositiveNumber(double value)
    {
        return !double.IsNaN(value) &&
               !double.IsInfinity(value) &&
               value > 0;
    }
}
