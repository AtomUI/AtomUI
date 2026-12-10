using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Computes the corner radius of a part of an upload picture card, the single place that rounds the picture
/// forms. Given one value, the bounds of a control as a <see cref="Rect" />, it returns half of their smaller side,
/// which turns a square control into a circle. Given three values, an outer <see cref="CornerRadius" /> and the
/// inset of the inner area (a padding or margin) and the border thickness inside it as <see cref="Thickness" />, it
/// returns the radius of the inner area, so that the inner corners follow the outer ones.
/// </summary>
internal sealed class UploadThumbnailCornerRadiusConverter : IMultiValueConverter
{
    /// <summary>
    /// Returns the corner radius for the given values, or a zero radius when they have another shape.
    /// </summary>
    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count == 1)
        {
            return values[0] is Rect bounds
                ? new CornerRadius(Math.Max(0, Math.Min(bounds.Width, bounds.Height) / 2))
                : default;
        }

        if (values.Count != 3 || values[0] is not CornerRadius radius ||
            values[1] is not Thickness padding || values[2] is not Thickness borderThickness)
        {
            return default(CornerRadius);
        }

        var inset = padding + borderThickness;
        return new CornerRadius(
            Math.Max(0, radius.TopLeft - Math.Max(inset.Left, inset.Top)),
            Math.Max(0, radius.TopRight - Math.Max(inset.Right, inset.Top)),
            Math.Max(0, radius.BottomRight - Math.Max(inset.Right, inset.Bottom)),
            Math.Max(0, radius.BottomLeft - Math.Max(inset.Left, inset.Bottom)));
    }
}
