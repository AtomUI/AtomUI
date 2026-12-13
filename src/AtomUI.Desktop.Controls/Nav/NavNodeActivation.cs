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
    /// longer holds the node; a node with entries performs its parent action and leaves the selection as it
    /// is. Then the node command runs when it can execute, and the item-click event is raised.
    /// </summary>
    public static void Commit(INavActivationOwner owner, INavNode node)
    {
        if (!owner.ContainsNode(node) || !NavEntryGraph.IsEffectivelyEnabled(node))
        {
            return;
        }

        var isParent = node.Entries.Any();
        if (isParent)
        {
            owner.ActivateParent(node);
        }
        else if (!owner.CommitSelection(node))
        {
            return;
        }

        // Selection and expansion callbacks can disable the item, detach its branch or replace its command.
        if (!owner.ContainsNode(node) || !NavEntryGraph.IsEffectivelyEnabled(node))
        {
            return;
        }

        if (node.Command is { } command)
        {
            command.Execute(node.CommandParameter);
        }

        if ((isParent || ReferenceEquals(node, owner.SelectedItem)) && owner.ContainsNode(node))
        {
            owner.RaiseItemClick(node);
        }
    }
}
