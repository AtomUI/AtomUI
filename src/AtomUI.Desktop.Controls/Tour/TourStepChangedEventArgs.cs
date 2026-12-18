namespace AtomUI.Desktop.Controls;

/// <summary>
/// The step indices before and after navigation in an open tour.
/// </summary>
public sealed class TourStepChangedEventArgs : EventArgs
{
    /// <summary>
    /// The zero-based index of the previous step.
    /// </summary>
    public int OldIndex { get; }

    /// <summary>
    /// The zero-based index of the new step.
    /// </summary>
    public int NewIndex { get; }

    internal TourStepChangedEventArgs(int oldIndex, int newIndex)
    {
        OldIndex = oldIndex;
        NewIndex = newIndex;
    }
}
