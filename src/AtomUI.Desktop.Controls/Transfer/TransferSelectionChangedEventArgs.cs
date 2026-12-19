using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Carries the final checked keys on both sides of a transfer, including keys hidden by filtering or paging.
/// </summary>
public class TransferSelectionChangedEventArgs : EventArgs
{
    /// <summary>
    /// The checked keys belonging to the source panel.
    /// </summary>
    public IReadOnlyList<EntityKey> SourceSelectedKeys { get; }
    /// <summary>
    /// The checked keys belonging to the target panel.
    /// </summary>
    public IReadOnlyList<EntityKey> TargetSelectedKeys { get; }

    /// <summary>
    /// Initializes the event data with the final checked keys on both sides.
    /// </summary>
    /// <param name="sourceSelectedKeys">
    /// Keys checked on the source side, including selections hidden by a filter or page. A null sequence gives an empty snapshot.
    /// </param>
    /// <param name="targetSelectedKeys">
    /// Keys checked on the target side, including selections hidden by a filter or page. A null sequence gives an empty snapshot.
    /// </param>
    public TransferSelectionChangedEventArgs(IEnumerable<EntityKey>? sourceSelectedKeys, IEnumerable<EntityKey>? targetSelectedKeys)
        : this(sourceSelectedKeys?.ToArray() ?? [], targetSelectedKeys?.ToArray() ?? [])
    {
    }

    // The owner replaces both arrays on each selection change and never edits a published array.
    internal static TransferSelectionChangedEventArgs FromSnapshot(EntityKey[] source, EntityKey[] target)
    {
        return new TransferSelectionChangedEventArgs(source, target);
    }

    private TransferSelectionChangedEventArgs(EntityKey[] sourceSelectedKeys, EntityKey[] targetSelectedKeys)
    {
        SourceSelectedKeys = Array.AsReadOnly(sourceSelectedKeys);
        TargetSelectedKeys = Array.AsReadOnly(targetSelectedKeys);
    }
}
