using System.Globalization;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Turns a motion duration property of a control into the value of <c>Motion.DurationOverride</c>: a positive
/// duration overrides the duration of the motion, and zero, the default, leaves it to the motion, so that the duration
/// the design language gives its motion applies.
/// </summary>
internal sealed class MotionDurationOverrideConverter : IValueConverter
{
    /// <summary>
    /// The shared instance.
    /// </summary>
    public static readonly MotionDurationOverrideConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is TimeSpan duration && duration > TimeSpan.Zero ? duration : null;

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
