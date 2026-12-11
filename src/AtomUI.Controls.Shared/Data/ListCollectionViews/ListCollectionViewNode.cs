namespace AtomUI.Controls.Data;

/// <summary>
/// A row in the current page, representing either a source occurrence or a generated group header.
/// </summary>
public sealed class ListCollectionViewNode
{
    /// <summary>
    /// The source occurrence, or null for a header.
    /// </summary>
    public ListCollectionEntry? Entry { get; }

    /// <summary>
    /// Presentation data for a group header, or null for a business row.
    /// </summary>
    public GroupListItemData? GroupHeader { get; }

    /// <summary>
    /// Whether this row is a non-selectable header.
    /// </summary>
    public bool IsGroupHeader => GroupHeader is not null;

    /// <summary>
    /// The value exposed by the list indexer at this position.
    /// </summary>
    public object? Item => Entry is not null ? Entry.Item : GroupHeader;

    private ListCollectionViewNode(ListCollectionEntry? entry, GroupListItemData? header)
    {
        Entry = entry;
        GroupHeader = header;
    }

    /// <summary>
    /// Wraps one data occurrence for display.
    /// </summary>
    /// <param name="entry">
    /// The source slot for the row.
    /// </param>
    /// <returns>
    /// A selectable row when the underlying item is enabled.
    /// </returns>
    public static ListCollectionViewNode ForEntry(ListCollectionEntry entry) => new(entry, null);

    /// <summary>
    /// Creates a heading without a source identity.
    /// </summary>
    /// <param name="header">
    /// The data used by the heading template.
    /// </param>
    /// <returns>
    /// A non-selectable row.
    /// </returns>
    public static ListCollectionViewNode ForGroupHeader(GroupListItemData header) => new(null, header);
}
