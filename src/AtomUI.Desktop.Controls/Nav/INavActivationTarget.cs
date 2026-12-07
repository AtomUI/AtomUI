using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A navigation item that a <see cref="NavPointerActivation" /> can press and release: the container of one node
/// with a header.
/// </summary>
internal interface INavActivationTarget
{
    /// <summary>
    /// The header of the item. A press is captured on it, and a release commits only when it hits its visual subtree.
    /// </summary>
    Control? HeaderPart { get; }

    /// <summary>
    /// The node that the item shows, or <see langword="null" /> while the item is not bound to a node.
    /// </summary>
    INavNode? Node { get; }

    /// <summary>
    /// Whether a pending pointer activation of the item is held over its header. It drives the pressed background of
    /// the header and never changes the selection.
    /// </summary>
    bool IsPointerHold { get; set; }
}
