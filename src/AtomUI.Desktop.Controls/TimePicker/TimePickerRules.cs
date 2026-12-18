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
/// The columns follow a step grid within the inclusive time window. Typed values
/// must also follow the grid while strict step validation is enabled.
/// </summary>
internal readonly record struct TimePickerRules(
    int HourStep, int MinuteStep, int SecondStep, bool HasSeconds, bool Is12Hour,
    TimeOnly Minimum, TimeOnly Maximum, bool IsStrictStepEnabled = true,
    bool IsAllowOvernight = false, bool IsUnbounded = false)
{
    internal static TimePickerRules From(InfoPickerInput owner, TimePickerFormattingHelper format) =>
        new(owner.GetValue(TimePicker.HourIncrementProperty), owner.GetValue(TimePicker.MinuteIncrementProperty),
            owner.GetValue(TimePicker.SecondIncrementProperty), format.HasSeconds, format.Is12Hour,
            owner.GetValue(TimePicker.MinTimeProperty) ?? TimeOnly.MinValue,
            owner.GetValue(TimePicker.MaxTimeProperty) ?? TimeOnly.MaxValue,
            owner.GetValue(TimePicker.IsStrictStepEnabledProperty), owner.GetValue(TimePicker.IsAllowOvernightProperty),
            owner.GetValue(TimePicker.MinTimeProperty) is null && owner.GetValue(TimePicker.MaxTimeProperty) is null);

    internal static bool AffectsRules(AvaloniaProperty property) =>
        property == TimePicker.HourIncrementProperty || property == TimePicker.MinuteIncrementProperty ||
        property == TimePicker.SecondIncrementProperty || property == TimePicker.MinTimeProperty ||
        property == TimePicker.MaxTimeProperty || property == TimePicker.PickerDisplayTimeProperty ||
        property == TimePicker.IsStrictStepEnabledProperty || property == TimePicker.IsAllowOvernightProperty;

    private bool IsWrapped => IsAllowOvernight && Minimum > Maximum;

    private bool IsWithinBounds(TimeOnly time) => IsWrapped
        ? time >= Minimum || time <= Maximum
        : time >= Minimum && time <= Maximum;

    internal bool CanCommit(TimeOnly time) => IsStrictStepEnabled ? Contains(time) : IsWithinBounds(time);

    internal bool CanCommit(TimeRange range)
    {
        if (!CanCommit(range.Start) || !CanCommit(range.End))
        {
            return false;
        }

        if (IsAllowOvernight && IsUnbounded)
        {
            return true;
        }

        // Compare distances along a single permitted window so an early-morning start
        // cannot be paired with a late-evening end across the excluded daytime gap.
        return range.Start - Minimum <= range.End - Minimum;
    }

    internal TimePickerRules ForEndpoint(RangeEndpoint endpoint, TimeOnly other)
    {
        if (IsAllowOvernight && IsUnbounded || !IsWithinBounds(other))
        {
            return this;
        }

        return endpoint == RangeEndpoint.End
            ? this with { Minimum = other }
            : this with { Maximum = other };
    }

    internal bool Contains(TimeOnly time) =>
        IsWithinBounds(time) && time.Ticks % TimeSpan.TicksPerSecond == 0 &&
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
        if (IsWrapped)
        {
            return Closest(seed, Morning.Nearest(seed, period), Evening.Nearest(seed, period));
        }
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

    private TimePickerRules Morning => this with { Minimum = TimeOnly.MinValue };
    private TimePickerRules Evening => this with { Maximum = TimeOnly.MaxValue };

    private static TimeOnly? Closest(TimeOnly seed, TimeOnly? first, TimeOnly? second) =>
        first is null || second is not null && Math.Abs(second.Value.Ticks - seed.Ticks) <
            Math.Abs(first.Value.Ticks - seed.Ticks) ? second : first;

    private TimeOnly? InHour(int hour, TimeOnly seed)
    {
        if (IsWrapped)
        {
            return Closest(seed, Morning.InHour(hour, seed), Evening.InHour(hour, seed));
        }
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
        if (IsWrapped)
        {
            return Closest(new TimeOnly(hour, minute, second),
                Morning.InMinute(hour, minute, second), Evening.InMinute(hour, minute, second));
        }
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
