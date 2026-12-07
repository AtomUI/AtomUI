namespace AtomUI.Desktop.Controls;

/// <summary>
/// The set of expanded nodes of one navigation control. It is the only store of the expansion state: item
/// containers read it when they are prepared and write user changes back to it, so the state survives
/// container recycling and does not depend on which containers are realized.
/// </summary>
internal sealed class NavExpansionState
{
    private readonly HashSet<INavNode> _expandedNodes = new(ReferenceEqualityComparer.Instance);

    public bool Contains(INavNode node) => _expandedNodes.Contains(node);

    /// <summary>
    /// Records whether <paramref name="node" /> is expanded and returns whether the stored state changed.
    /// </summary>
    public bool Set(INavNode node, bool isExpanded)
    {
        return isExpanded ? _expandedNodes.Add(node) : _expandedNodes.Remove(node);
    }

    /// <summary>
    /// Forgets every expanded node for which <paramref name="isAlive" /> returns <see langword="false" />.
    /// </summary>
    public void Prune(Func<INavNode, bool> isAlive)
    {
        _expandedNodes.RemoveWhere(node => !isAlive(node));
    }
}
