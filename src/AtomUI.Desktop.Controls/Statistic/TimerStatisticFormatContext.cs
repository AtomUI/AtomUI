namespace AtomUI.Desktop.Controls;

/// <summary>
/// Inputs to one <see cref="TimerStatistic.Formatter" /> invocation.
/// </summary>
public readonly struct TimerStatisticFormatContext
{
    internal TimerStatisticFormatContext(TimerStatistic owner, TimeSpan duration)
    {
        Owner = owner;
        Duration = duration;
    }

    /// <summary>
    /// The control requesting the formatted text.
    /// </summary>
    public TimerStatistic Owner { get; }

    /// <summary>
    /// The remaining or elapsed time for this refresh.
    /// </summary>
    public TimeSpan Duration { get; }

    /// <summary>
    /// Formats this input with the owner's built-in settings without invoking the callback again.
    /// </summary>
    public string FormatDefault() => Owner.FormatDefault(Duration);
}
