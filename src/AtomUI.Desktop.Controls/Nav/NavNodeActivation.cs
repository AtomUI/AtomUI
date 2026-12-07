namespace AtomUI.Desktop.Controls;

/// <summary>
/// The user activation of a node of a navigation control, the single sequence shared by pointer release, keyboard
/// activation and leaves chosen in a flyout.
/// </summary>
internal static class NavNodeActivation
{
    /// <summary>
    /// Activates <paramref name="node" /> of <paramref name="owner" /> as the user would. It does nothing when the
    /// node is not in the control or cannot be activated, as <see cref="NavEntryGraph.IsEffectivelyEnabled" />
    /// decides. A leaf commits the selection, which raises the node-selected event, and stops when the selection no
    /// longer holds the node; a node with entries runs <paramref name="parentAction" /> and leaves the selection as it
    /// is. Then the node command runs when it can execute, and the item-click event is raised.
    /// </summary>
    public static void Commit(INavActivationOwner owner, INavNode node, Action<INavNode> parentAction)
    {
        if (!owner.ContainsNode(node) || !NavEntryGraph.IsEffectivelyEnabled(node))
        {
            return;
        }

        if (node.Entries.Any())
        {
            parentAction(node);
        }
        else if (!owner.CommitSelection(node))
        {
            return;
        }

        if (node.Command is { } command && command.CanExecute(node.CommandParameter))
        {
            command.Execute(node.CommandParameter);
        }

        owner.RaiseItemClick(node);
    }
}
