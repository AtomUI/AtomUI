namespace AtomUI.Desktop.Controls;

/// <summary>
/// The navigation control that <see cref="NavNodeActivation.Commit" /> activates a node of.
/// </summary>
internal interface INavActivationOwner
{
    INavNode? SelectedItem { get; set; }

    void ActivateParent(INavNode node);

    /// <summary>
    /// Returns whether <paramref name="node" /> is in the entry tree of the control.
    /// </summary>
    bool ContainsNode(INavNode node);

    /// <summary>
    /// Selects <paramref name="node" /> as the user would, raising the node-selected event, and returns whether the
    /// selection still holds the node afterwards.
    /// </summary>
    bool CommitSelection(INavNode node);

    /// <summary>
    /// Raises the item-click event for <paramref name="node" />.
    /// </summary>
    void RaiseItemClick(INavNode node);
}
