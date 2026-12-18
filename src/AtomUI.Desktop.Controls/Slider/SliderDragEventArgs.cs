namespace AtomUI.Desktop.Controls;

/// <summary>
/// The initial value of a drag or a candidate after snapping and boundary constraints.
/// </summary>
public class SliderDragEventArgs : EventArgs
{
    /// <summary>
    /// Index in ascending value order, zero for a single value and null when moving the whole range.
    /// </summary>
    public int? HandleIndex { get; }

    /// <summary>
    /// The candidate in single-value mode, otherwise null.
    /// </summary>
    public double? Value { get; }

    /// <summary>
    /// An immutable snapshot of the candidates in range mode, otherwise null.
    /// </summary>
    public IReadOnlyList<double>? RangeValues { get; }

    internal SliderDragEventArgs(int? handleIndex, double? value, IReadOnlyList<double>? rangeValues)
    {
        HandleIndex = handleIndex;
        Value = value;
        RangeValues = rangeValues;
    }
}

/// <summary>
/// The final candidate of a drag, including an uncommitted preview when canceled or in manual mode.
/// </summary>
public sealed class SliderDragCompletedEventArgs : SliderDragEventArgs
{
    /// <summary>
    /// True when the drag was interrupted before a normal pointer release.
    /// </summary>
    public bool IsCanceled { get; }

    internal SliderDragCompletedEventArgs(SliderDragEventArgs candidate, bool isCanceled)
        : base(candidate.HandleIndex, candidate.Value, candidate.RangeValues)
    {
        IsCanceled = isCanceled;
    }
}
