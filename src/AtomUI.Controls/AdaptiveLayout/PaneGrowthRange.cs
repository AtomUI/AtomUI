using System.ComponentModel;
using System.Globalization;

namespace AtomUI.Controls;

/// <summary>
/// The interval of layout widths in which a side pane grows, in device-independent pixels.
/// </summary>
/// <remarks>
/// At <see cref="Start" /> the pane has zero width. From <see cref="End" /> onwards
/// it keeps the width <c>End - Start</c>. The AXAML form is two invariant numbers, e.g. <c>360,560</c>.
/// </remarks>
[TypeConverter(typeof(PaneGrowthRangeConverter))]
public readonly record struct PaneGrowthRange
{
    /// <summary>
    /// Creates a growth interval with finite endpoints.
    /// </summary>
    /// <param name="start">
    /// The nonnegative layout width where growth begins.
    /// </param>
    /// <param name="end">
    /// The layout width where growth stops, greater than <paramref name="start" />.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// An endpoint is out of range.
    /// </exception>
    public PaneGrowthRange(double start, double end)
    {
        if (!double.IsFinite(start) || start < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(start));
        }

        if (!double.IsFinite(end) || end <= start)
        {
            throw new ArgumentOutOfRangeException(nameof(end));
        }

        Start = start;
        End   = end;
    }

    /// <summary>
    /// Gets the layout width at which this pane starts taking additional space.
    /// </summary>
    public double Start { get; }

    /// <summary>
    /// Gets the layout width at which this pane stops growing.
    /// </summary>
    public double End { get; }

    /// <summary>
    /// Reads two comma-separated endpoints using the invariant culture.
    /// </summary>
    /// <param name="text">
    /// The interval in <c>start,end</c> form.
    /// </param>
    /// <returns>
    /// The specified growth interval.
    /// </returns>
    /// <exception cref="FormatException">
    /// The endpoints are invalid or out of order.
    /// </exception>
    public static PaneGrowthRange Parse(string text)
    {
        if (!TryParse(text, out var range))
        {
            throw new FormatException($"Expected a finite pane growth range '0 <= start < end', got '{text}'.");
        }

        return range;
    }

    /// <summary>
    /// Tries to read an interval using the invariant culture.
    /// </summary>
    /// <param name="text">
    /// Two comma-separated numbers with optional surrounding whitespace.
    /// </param>
    /// <param name="range">
    /// The parsed interval, or the default value on failure.
    /// </param>
    /// <returns>
    /// Whether the endpoints form a valid growth interval.
    /// </returns>
    public static bool TryParse(string? text, out PaneGrowthRange range)
    {
        var span = text.AsSpan();
        var separator = span.IndexOf(',');
        if (separator > 0 &&
            double.TryParse(span[..separator], NumberStyles.Float, CultureInfo.InvariantCulture, out var start) &&
            double.TryParse(span[(separator + 1)..], NumberStyles.Float, CultureInfo.InvariantCulture, out var end) &&
            double.IsFinite(start) && double.IsFinite(end) && start >= 0 && end > start)
        {
            range = new PaneGrowthRange(start, end);
            return true;
        }

        range = default;
        return false;
    }

    /// <inheritdoc />
    public override string ToString() => FormattableString.Invariant($"{Start:R},{End:R}");
}

/// <summary>
/// Converts invariant interval literals to <see cref="PaneGrowthRange" /> values in AXAML.
/// </summary>
public sealed class PaneGrowthRangeConverter : TypeConverter
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string text ? PaneGrowthRange.Parse(text) : base.ConvertFrom(context, culture, value);
}
