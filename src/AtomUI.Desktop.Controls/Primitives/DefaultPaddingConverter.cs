using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls;

internal sealed class DefaultPaddingConverter : IMultiValueConverter
{
    public static readonly DefaultPaddingConverter Input = new();
    public static readonly DefaultPaddingConverter TextArea = new();
    public static readonly DefaultPaddingConverter Table = new();

    private DefaultPaddingConverter()
    {
    }

    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values is not [Thickness padding, double height, double lineHeight, ..])
        {
            return BindingOperations.DoNothing;
        }

        if (this == Table)
        {
            return CustomizableSizeLayoutHelper.FitVerticalPadding(padding, height, lineHeight);
        }

        if (values is not [_, _, _, Thickness border, double maxHeight, CustomizableSizeType size, ..])
        {
            return BindingOperations.DoNothing;
        }

        if (this == TextArea)
        {
            // The trailing gutter shares its space with the scroll bar.
            padding = new Thickness(padding.Left, padding.Top, padding.Right / 4, padding.Bottom);
        }

        if (size != CustomizableSizeType.Custom)
        {
            return padding;
        }

        if (values is [_, _, _, _, _, _, SelectMode or bool, bool empty, Thickness single, Thickness multiple, double tagHeight]
            && values[6] is not (SelectMode.Single or false))
        {
            padding = empty ? single : multiple;
            if (!empty)
            {
                lineHeight = tagHeight;
            }
        }

        var limit = double.IsNaN(height) ? maxHeight : Math.Min(height, maxHeight);
        return CustomizableSizeLayoutHelper.FitVerticalPadding(padding, limit - border.Top - border.Bottom, lineHeight);
    }
}
