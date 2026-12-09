namespace AtomUI.Desktop.Controls;

/// <summary>
/// The committed selection of one navigation control. It is the only store of the selection: item containers read
/// it when they are prepared, so the selection does not depend on which containers are realized. The selected path
/// is derived from the <c>ParentNode</c> chain of the selected node. <see cref="Changed" /> tells the flyouts of the
/// control, whose items keep their containers while closed, to read it again.
/// </summary>
internal sealed class NavSelectionState
{
    public INavNode? Selected { get; private set; }

    /// <summary>
    /// Raised after <see cref="Set" /> changed the selected node.
    /// </summary>
    public event EventHandler? Changed;

    public bool IsSelected(INavNode node) => ReferenceEquals(Selected, node);

    /// <summary>
    /// Returns whether <paramref name="node" /> is an ancestor of the selected node. The selected node itself is not
    /// in its own path.
    /// </summary>
    public bool IsInSelectedPath(INavNode node)
    {
        for (var current = Selected?.ParentNode as INavNode; current is not null; current = current.ParentNode as INavNode)
        {
            if (ReferenceEquals(current, node))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Records <paramref name="node" /> as the selected node and returns whether the stored selection changed.
    /// </summary>
    public bool Set(INavNode? node)
    {
        if (ReferenceEquals(Selected, node))
        {
            return false;
        }

        Selected = node;
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }
}
