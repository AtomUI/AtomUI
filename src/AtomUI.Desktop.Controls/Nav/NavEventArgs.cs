using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Carries the node that the user selected, for the node-selected event of a navigation control.
/// </summary>
public class NavNodeSelectedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the event arguments that report <paramref name="node" /> as the selected node.
    /// </summary>
    public NavNodeSelectedEventArgs(RoutedEvent routedEvent, INavNode node)
        : base(routedEvent)
    {
        Node = node;
    }

    /// <summary>
    /// Gets the node that was selected.
    /// </summary>
    public INavNode Node { get; }
}

/// <summary>
/// Carries the node that the user activated, for the item-click event of a navigation control.
/// </summary>
public class NavItemClickEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Creates the event arguments that report <paramref name="node" /> as the activated node.
    /// </summary>
    public NavItemClickEventArgs(RoutedEvent routedEvent, INavNode node)
        : base(routedEvent)
    {
        Node = node;
    }

    /// <summary>
    /// Gets the node whose item was activated.
    /// </summary>
    public INavNode Node { get; }
}
