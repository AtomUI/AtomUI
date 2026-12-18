namespace AtomUI.Desktop.Controls;

/// <summary>
/// Inputs to one <see cref="Statistic.Formatter" /> invocation.
/// </summary>
public readonly struct StatisticFormatContext
{
    internal StatisticFormatContext(Statistic owner, object? value)
    {
        Owner = owner;
        Value = value;
    }

    /// <summary>
    /// The control requesting the formatted text.
    /// </summary>
    public Statistic Owner { get; }

    /// <summary>
    /// The current business value, including null.
    /// </summary>
    public object? Value { get; }

    /// <summary>
    /// Formats this input with the owner's built-in settings without invoking the callback again.
    /// </summary>
    public string? FormatDefault() => Owner.FormatDefault(Value, out _);
}
