using System.Globalization;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A complete pair of local times. An end earlier than the start denotes the following day
/// when <see cref="RangeTimePicker.IsAllowOvernight" /> is enabled.
/// </summary>
/// <param name="Start">
/// The first time of day.
/// </param>
/// <param name="End">
/// The last time of day.
/// </param>
public readonly record struct TimeRange(TimeOnly Start, TimeOnly End)
{
    /// <summary>
    /// Parses an invariant start and end separated by a slash, for example <c>09:00/18:30</c>.
    /// Each time may include seconds. The picker validates order and limits when editing.
    /// </summary>
    public static TimeRange Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var separator = value.IndexOf('/');
        if (separator <= 0)
        {
            throw new FormatException("Expected a time range such as 09:00/18:30.");
        }

        return new TimeRange(ParseTime(value.AsSpan(0, separator)), ParseTime(value.AsSpan(separator + 1)));
    }

    private static TimeOnly ParseTime(ReadOnlySpan<char> value)
    {
        value = value.Trim();
        return TimeOnly.ParseExact(value, value.Length == 5 ? "HH:mm" : "HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
