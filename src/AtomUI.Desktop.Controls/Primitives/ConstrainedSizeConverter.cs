using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls;

internal sealed class ConstrainedSizeConverter : IMultiValueConverter
{
    public static readonly ConstrainedSizeConverter Instance = new();
    public static readonly ConstrainedSizeConverter LineHeight = new();
    public static readonly ConstrainedSizeConverter CaretMargin = new();

    private ConstrainedSizeConverter()
    {
    }

    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (this == CaretMargin)
        {
            // In a fixed custom frame the host padding already locates the text and placeholder.
            return values is [CustomizableSizeType.Custom, double requested, double maximum] &&
                   (double.IsFinite(requested) || double.IsFinite(maximum))
                ? default(Thickness)
                : new Thickness(2, 0);
        }

        if (values is not [double natural, ..])
        {
            return BindingOperations.DoNothing;
        }

        if (values is not [_, CustomizableSizeType.Custom, double height, double maxHeight, ..])
        {
            return natural;
        }

        var limit = double.IsNaN(height) ? maxHeight : Math.Min(height, maxHeight);
        if (values is [_, _, _, _, Thickness padding, ..])
        {
            limit -= padding.Top + padding.Bottom;
        }
        if (values is [_, _, _, _, _, Thickness border])
        {
            limit -= border.Top + border.Bottom;
        }

        // LineHeight must remain positive when the host has no usable space.
        return this == LineHeight && limit <= 0 ? natural : Math.Clamp(limit, 0, natural);
    }
}
