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
    public IList<EntityKey>? SourceSelectedKeys { get; }
    /// <summary>
    /// The checked keys belonging to the target panel.
    /// </summary>
    public IList<EntityKey>? TargetSelectedKeys { get; }

    /// <summary>
    /// Initializes the event data with the final checked keys on both sides.
    /// </summary>
    /// <param name="sourceSelectedKeys">
    /// Keys checked on the source side, including selections hidden by a filter or page.
    /// </param>
    /// <param name="targetSelectedKeys">
    /// Keys checked on the target side, including selections hidden by a filter or page.
    /// </param>
    public TransferSelectionChangedEventArgs(IList<EntityKey>? sourceSelectedKeys, IList<EntityKey>? targetSelectedKeys)
    {
        SourceSelectedKeys = sourceSelectedKeys;
        TargetSelectedKeys = targetSelectedKeys;
    }
}