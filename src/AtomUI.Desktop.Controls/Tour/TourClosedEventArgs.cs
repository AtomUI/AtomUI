namespace AtomUI.Desktop.Controls;

/// <summary>
/// The final state of a tour before its index was reset.
/// </summary>
public sealed class TourClosedEventArgs : EventArgs
{
    /// <summary>
    /// Whether the user completed the tour with the Finish action.
    /// </summary>
    public bool IsFinished { get; }

    /// <summary>
    /// The zero-based index of the step displayed before closing.
    /// </summary>
    public int LastIndex { get; }

    internal TourClosedEventArgs(bool isFinished, int lastIndex)
    {
        IsFinished = isFinished;
        LastIndex = lastIndex;
    }
}
