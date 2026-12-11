using System.Collections.Specialized;

namespace AtomUI.Controls.Data;

/// <summary>
/// One change of the entries of a list collection view, in terms of entries instead of raw items: the
/// collection change action, the starting indexes, the removed entries as snapshots and the added entries.
/// <c>StartsNewLifecycle</c> is <see langword="true" /> only for <c>Reset</c>, which replaces every entry.
/// <c>ListCollectionEntryStore</c> creates it; the selection model of <c>ListView</c> in
/// AtomUI.Desktop.Controls consumes it to keep the selection in step with the entries.
/// </summary>
public sealed class ListCollectionEntryChangeSet
{
    /// <summary>
    /// Source operation, or Reset for a coalesced batch.
    /// </summary>
    public NotifyCollectionChangedAction Action { get; }
    /// <summary>
    /// First affected old slot, or -1 for a reset or insertion.
    /// </summary>
    public int OldStartingIndex { get; }
    /// <summary>
    /// First affected new slot, or -1 for a reset or removal.
    /// </summary>
    public int NewStartingIndex { get; }
    /// <summary>
    /// Occurrences before the update.
    /// </summary>
    public IReadOnlyList<ListCollectionEntrySnapshot> OldEntries { get; }
    /// <summary>
    /// Occurrences after the update.
    /// </summary>
    public IReadOnlyList<ListCollectionEntry> NewEntries { get; }
    /// <summary>
    /// True when old identities must be restored by unique business key.
    /// </summary>
    public bool StartsNewLifecycle { get; }

    /// <summary>
    /// Captures the source operation for selection consumers.
    /// </summary>
    /// <param name="action">
    /// Source operation, or Reset for a coalesced batch.
    /// </param>
    /// <param name="oldStartingIndex">
    /// First affected old slot, or -1 for a reset or insertion.
    /// </param>
    /// <param name="newStartingIndex">
    /// First affected new slot, or -1 for a reset or removal.
    /// </param>
    /// <param name="oldEntries">
    /// Occurrences before the update.
    /// </param>
    /// <param name="newEntries">
    /// Occurrences after the update.
    /// </param>
    /// <param name="startsNewLifecycle">
    /// True when old identities must be restored by unique business key.
    /// </param>
    public ListCollectionEntryChangeSet(
        NotifyCollectionChangedAction action,
        int oldStartingIndex,
        int newStartingIndex,
        IReadOnlyList<ListCollectionEntrySnapshot> oldEntries,
        IReadOnlyList<ListCollectionEntry> newEntries,
        bool startsNewLifecycle)
    {
        Action           = action;
        OldStartingIndex = oldStartingIndex;
        NewStartingIndex = newStartingIndex;
        OldEntries       = oldEntries;
        NewEntries       = newEntries;
        StartsNewLifecycle = startsNewLifecycle;
    }
}

/// <summary>
/// Carries a <see cref="ListCollectionEntryChangeSet" /> to the <c>EntryChangePrepared</c> event of an entry view.
/// The event is raised after the store and projection are installed and before the view handles the
/// public collection change. <c>ListView</c> in AtomUI.Desktop.Controls handles it to keep its selection in step.
/// </summary>
public sealed class ListCollectionEntryChangeEventArgs : EventArgs
{
    /// <summary>
    /// Source changes associated with the notification.
    /// </summary>
    public ListCollectionEntryChangeSet ChangeSet { get; }

    /// <summary>
    /// Wraps a prepared source change.
    /// </summary>
    /// <param name="changeSet">
    /// Source changes associated with the notification.
    /// </param>
    public ListCollectionEntryChangeEventArgs(ListCollectionEntryChangeSet changeSet)
    {
        ChangeSet = changeSet;
    }
}
