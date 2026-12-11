namespace AtomUI.Controls.Data;

/// <summary>
/// Identity and selection bridge for views that support repeated records and grouped memberships.
/// </summary>
public interface IListCollectionEntryView
{
    /// <summary>
    /// Number of source slots, including filtered and off-page entries.
    /// </summary>
    int SourceEntryCount { get; }

    /// <summary>
    /// Selection order across all pages, with each source id included once at its first membership.
    /// </summary>
    IReadOnlyList<ListCollectionEntry> LogicalEntries { get; }

    /// <summary>
    /// Resolves a zero-based source slot.
    /// </summary>
    /// <param name="sourceIndex">
    /// Source position.
    /// </param>
    /// <param name="entry">
    /// Entry for this slot, or null.
    /// </param>
    /// <returns>
    /// True when the source slot exists.
    /// </returns>
    bool TryGetSourceEntry(int sourceIndex, out ListCollectionEntry? entry);

    /// <summary>
    /// Resolves a current-page position, including headers.
    /// </summary>
    /// <param name="viewIndex">
    /// Page position before any list-local folding.
    /// </param>
    /// <param name="node">
    /// Matching row, or null.
    /// </param>
    /// <returns>
    /// True for a valid position.
    /// </returns>
    bool TryGetViewNode(int viewIndex, out ListCollectionViewNode? node);

    /// <summary>
    /// Resolves a stable identity back to its current source position.
    /// </summary>
    /// <param name="entryId">
    /// Identity to find.
    /// </param>
    /// <param name="sourceIndex">
    /// Source index when found.
    /// </param>
    /// <returns>
    /// True when the occurrence still exists.
    /// </returns>
    bool TryGetSourceIndex(long entryId, out int sourceIndex);

    /// <summary>
    /// Finds the first membership of a source occurrence on the current page.
    /// </summary>
    /// <param name="entryId">
    /// Identity to find.
    /// </param>
    /// <param name="viewIndex">
    /// Page index of the row, or -1.
    /// </param>
    /// <returns>
    /// True when a membership is present on this page.
    /// </returns>
    bool TryGetViewIndex(long entryId, out int viewIndex);

    /// <summary>
    /// Finds every position belonging to an entry on the current page.
    /// </summary>
    /// <param name="entryId">
    /// Identity to find.
    /// </param>
    /// <returns>
    /// Zero-based positions in ascending order.
    /// </returns>
    IEnumerable<int> GetViewIndexes(long entryId);

    /// <summary>
    /// Raised after the new mapping is installed, before collection notifications.
    /// </summary>
    event EventHandler<ListCollectionEntryChangeEventArgs>? EntryChangePrepared;

    /// <summary>
    /// Completes the source transaction even if a public notification handler failed.
    /// </summary>
    event EventHandler? EntryChangeCommitted;

    /// <summary>
    /// Reports a completed view projection, including a projection-only change.
    /// </summary>
    event EventHandler? ProjectionCommitted;
}
