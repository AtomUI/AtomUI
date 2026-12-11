using Avalonia.Collections;

namespace AtomUI.Controls.Data;

/// <summary>
/// A group in a committed page. Children are business records or subgroups. Header rows belong
/// to the page projection and never participate in the group's membership or counts.
/// </summary>
public abstract class ListCollectionViewGroup
{
    /// <summary>
    /// The display key of this group among its siblings.
    /// </summary>
    public object Key { get; }

    /// <summary>
    /// Number of business memberships in this subtree, including nested groups.
    /// </summary>
    public int ItemCount { get; internal set; }

    /// <summary>
    /// Direct children in group order. Explicit empty subgroups are retained.
    /// </summary>
    public IAvaloniaReadOnlyList<object> Items => Children;

    /// <summary>
    /// True for a group whose children are records.
    /// </summary>
    public bool IsBottomLevel { get; internal set; }

    internal AvaloniaList<object> Children { get; } = [];

    internal ListCollectionViewGroup(object key)
    {
        Key = key;
    }
}
