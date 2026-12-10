namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data for the <see cref="TreeView.TreeItemLoaded" /> event: the outcome of loading the children of one node,
/// and the node itself.
/// </summary>
public class TreeViewItemLoadedEventArgs : EventArgs
{
    /// <summary>
    /// The outcome of the load: the children when it succeeded, otherwise the failure.
    /// </summary>
    public TreeItemLoadResult Result { get; }
    /// <summary>
    /// The node whose children were loaded.
    /// </summary>
    public ITreeItemNode Node { get; }

    /// <summary>
    /// The current container of the node, or null when the row is unrealized.
    /// </summary>
    public TreeViewItem? Target { get; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="TreeViewItemLoadedEventArgs" /> class.
    /// </summary>
    /// <param name="node">
    /// The data node whose request completed.
    /// </param>
    /// <param name="target">
    /// Its current container, if realized.
    /// </param>
    /// <param name="result">
    /// The outcome of the load.
    /// </param>
    public TreeViewItemLoadedEventArgs(ITreeItemNode node, TreeViewItem? target, TreeItemLoadResult result)
    {
        Node = node;
        Target = target;
        Result = result;
    }
}