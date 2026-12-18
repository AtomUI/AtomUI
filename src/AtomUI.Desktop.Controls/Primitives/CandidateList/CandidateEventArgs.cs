using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Records the active candidate when a list commits or cancels navigation. Handlers may change
/// the list without changing the item or source index seen by later handlers.
/// </summary>
public class CandidateEventArgs : RoutedEventArgs
{
    /// <summary>
    /// The candidate, or <see langword="null" /> if navigation was canceled without one.
    /// </summary>
    public object? Item { get; }

    /// <summary>
    /// The index in the original source, or -1 if no candidate was active.
    /// </summary>
    public int SourceIndex { get; }

    internal bool IsPointerCommit { get; init; }

    /// <summary>
    /// Creates an event for a candidate list, including a custom implementation of <see cref="ICandidateList" />.
    /// </summary>
    /// <param name="routedEvent">
    /// The commit or cancellation event to raise.
    /// </param>
    /// <param name="item">
    /// The active item at the time of the interaction.
    /// </param>
    /// <param name="sourceIndex">
    /// The source index of that item, or -1 when there is no active item.
    /// </param>
    public CandidateEventArgs(RoutedEvent<CandidateEventArgs> routedEvent, object? item, int sourceIndex)
        : base(routedEvent)
    {
        if (item is null ? sourceIndex != -1 : sourceIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sourceIndex));
        }
        Item = item;
        SourceIndex = sourceIndex;
    }
}
