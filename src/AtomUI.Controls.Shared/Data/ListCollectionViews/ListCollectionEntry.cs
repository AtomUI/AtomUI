namespace AtomUI.Controls.Data;

/// <summary>
/// One immutable source occurrence. Moving the occurrence or replacing its value in place preserves its id.
/// </summary>
public sealed class ListCollectionEntry
{
    /// <summary>
    /// Identity within this view's source lifecycle, independent of the value's equality and hash code.
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// Business value in this occurrence.
    /// </summary>
    public object? Item { get; }

    private ListCollectionViewNode? _node;
    internal ListCollectionViewNode Node => _node ??= ListCollectionViewNode.ForEntry(this);

    /// <summary>
    /// Creates a source occurrence.
    /// </summary>
    /// <param name="id">
    /// A unique id allocated by the owning view.
    /// </param>
    /// <param name="item">
    /// The value at this source slot.
    /// </param>
    public ListCollectionEntry(long id, object? item)
    {
        Id = id;
        Item = item;
    }
}

/// <summary>
/// The id and value of an occurrence before a collection change.
/// </summary>
/// <param name="Id">
/// Identity before the change.
/// </param>
/// <param name="Item">
/// Value before the change.
/// </param>
public readonly record struct ListCollectionEntrySnapshot(long Id, object? Item);
