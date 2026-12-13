using AtomUI.Desktop.Controls.Primitives;
using Avalonia;

namespace AtomUI.Desktop.Controls;

internal enum TimeColumnKind
{
    Hour,
    Minute,
    Second,
    TimePeriod
}

/// <summary>
/// A local-time grid with inclusive bounds. Both the column choices and the editor
/// validate against the same grid. An empty intersection has no selectable time.
/// </summary>
internal readonly record struct TimePickerRules(
    int HourStep, int MinuteStep, int SecondStep, bool HasSeconds, bool Is12Hour,
    TimeOnly Minimum, TimeOnly Maximum)
{
    internal static TimePickerRules From(InfoPickerInput owner, TimePickerFormattingHelper format) =>
        new(owner.GetValue(TimePicker.HourIncrementProperty), owner.GetValue(TimePicker.MinuteIncrementProperty),
            owner.GetValue(TimePicker.SecondIncrementProperty), format.HasSeconds, format.Is12Hour,
            owner.GetValue(TimePicker.MinTimeProperty) ?? TimeOnly.MinValue,
            owner.GetValue(TimePicker.MaxTimeProperty) ?? TimeOnly.MaxValue);

    internal static bool AffectsRules(AvaloniaProperty property) =>
        property == TimePicker.HourIncrementProperty || property == TimePicker.MinuteIncrementProperty ||
        property == TimePicker.SecondIncrementProperty || property == TimePicker.MinTimeProperty ||
        property == TimePicker.MaxTimeProperty || property == TimePicker.PickerDisplayTimeProperty;

    internal bool Contains(TimeOnly time) =>
        time >= Minimum && time <= Maximum && time.Ticks % TimeSpan.TicksPerSecond == 0 &&
        time.Hour % HourStep == 0 && time.Minute % MinuteStep == 0 &&
        (HasSeconds ? time.Second % SecondStep == 0 : time.Second == 0);

    internal TimeOnly Floor(TimeOnly time) => new(time.Hour / HourStep * HourStep,
        time.Minute / MinuteStep * MinuteStep, HasSeconds ? time.Second / SecondStep * SecondStep : 0);

    internal int HourLabel(int hour) => Is12Hour ? (hour + 11) % 12 + 1 : hour;

    // Pick the closest feasible lower fields when an upper column changes. An exact
    // lower field is never rounded when the user explicitly selected that field.
    internal TimeOnly? Choose(TimeOnly cursor, TimeColumnKind column, int value)
    {
        switch (column)
        {
            case TimeColumnKind.Hour:
                var hour = Is12Hour ? value % 12 + cursor.Hour / 12 * 12 : value;
                return InHour(hour, cursor);
            case TimeColumnKind.Minute:
                return InMinute(cursor.Hour, value, cursor.Second);
            case TimeColumnKind.Second:
                var time = new TimeOnly(cursor.Hour, cursor.Minute, value);
                return Contains(time) ? time : null;
            case TimeColumnKind.TimePeriod:
                return Nearest(new TimeOnly(cursor.Hour % 12 + value * 12, cursor.Minute, cursor.Second), value);
            default:
                throw new ArgumentOutOfRangeException(nameof(column));
        }
    }

    internal TimeOnly? Nearest(TimeOnly seed, int? period = null)
    {
        if (Minimum > Maximum)
        {
            return null;
        }
        seed = seed < Minimum ? Minimum : seed > Maximum ? Maximum : seed;
        var preferred = Floor(seed);
        if (Contains(preferred) && (period is null || preferred.Hour / 12 == period))
        {
            return preferred;
        }

        TimeOnly? best = null;
        for (var hour = 0; hour < 24; hour += HourStep)
        {
            if ((period is null || hour / 12 == period) && InHour(hour, seed) is { } option &&
                (best is null || Math.Abs(option.Ticks - seed.Ticks) < Math.Abs(best.Value.Ticks - seed.Ticks)))
            {
                best = option;
            }
        }
        return best;
    }

    private TimeOnly? InHour(int hour, TimeOnly seed)
    {
        if (hour < Minimum.Hour || hour > Maximum.Hour || hour % HourStep != 0)
        {
            return null;
        }
        var minute = seed.Minute / MinuteStep * MinuteStep;
        if (InMinute(hour, minute, seed.Second) is { } preferred)
        {
            return preferred;
        }

        // Only boundary hours can require searching the remaining minute slots.
        TimeOnly? best = null;
        for (var m = 0; m < 60; m += MinuteStep)
        {
            if (InMinute(hour, m, seed.Second) is { } option &&
                (best is null || Math.Abs(m - minute) < Math.Abs(best.Value.Minute - minute)))
            {
                best = option;
            }
        }
        return best;
    }

    private TimeOnly? InMinute(int hour, int minute, int second)
    {
        if (hour % HourStep != 0 || minute % MinuteStep != 0)
        {
            return null;
        }
        var start = new TimeOnly(hour, minute).Ticks;
        var increment = (HasSeconds ? SecondStep : 60) * TimeSpan.TicksPerSecond;
        var end = Math.Min(Maximum.Ticks - start, TimeSpan.TicksPerMinute - 1);
        var first = (Math.Max(0, Minimum.Ticks - start) + increment - 1) / increment;
        if (end < 0 || first > end / increment)
        {
            return null;
        }

        var index = Math.Clamp(second * TimeSpan.TicksPerSecond / increment, first, end / increment);
        return new TimeOnly(start + index * increment);
    }
}

internal readonly record struct TimeViewState(TimePickerRules Rules, TimeOnly Cursor, bool HasSelection);
