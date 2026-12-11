namespace AtomUI.Controls.Data;

internal sealed class ListCollectionViewNode
{
    public ListCollectionEntry? Entry { get; }
    public GroupListItemData? GroupHeader => _item as GroupListItemData;
    public bool IsGroupHeader => GroupHeader is { IsGroupItem: true };
    public object? Item => Entry is not null ? Entry.Item : _item;

    private readonly object? _item;

    private ListCollectionViewNode(ListCollectionEntry? entry, object? item)
    {
        Entry = entry;
        _item = item;
    }

    public static ListCollectionViewNode ForEntry(ListCollectionEntry entry)
        => new(entry, null);

    public static ListCollectionViewNode ForUntrackedItem(object? item)
        => new(null, item);

    public static ListCollectionViewNode ForGroupHeader(GroupListItemData header)
        => new(null, header);
}
