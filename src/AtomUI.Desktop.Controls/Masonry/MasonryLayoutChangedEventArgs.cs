using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Provides data for the <see cref="Masonry.LayoutChanged" /> event.
/// </summary>
/// <remarks>
/// A notification describes the latest completed arrangement. A container replacement or reorder
/// counts as a change even when column numbers are unchanged. Pixel-only changes are silent.
/// </remarks>
public class MasonryLayoutChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the container assignments in child order. Snapshots raised by Masonry remain unchanged
    /// across later layouts, including after the collection becomes empty.
    /// </summary>
    public IReadOnlyList<MasonryItemLayout> Items { get; }

    /// <summary>
    /// Initializes the event data with the column assignment of every child.
    /// </summary>
    /// <param name="items">
    /// The effective column assignment for every child, in child order.
    /// </param>
    public MasonryLayoutChangedEventArgs(IReadOnlyList<MasonryItemLayout> items)
    {
        Items = items;
    }
}

/// <summary>
/// Describes the effective layout result of a single Masonry child.
/// </summary>
public readonly record struct MasonryItemLayout
{
    /// <summary>
    /// The original data item at arrangement time, or the child itself for directly supplied controls.
    /// </summary>
    public object? Item { get; init; }

    /// <summary>
    /// The child element reference.
    /// </summary>
    public Control Element { get; init; }

    /// <summary>
    /// The index of the child in child order.
    /// </summary>
    public int Index { get; init; }

    /// <summary>
    /// The zero-based column the child was placed into, or <c>-1</c> when the child is not visible.
    /// For a full-span item this is <c>0</c>.
    /// </summary>
    public int Column { get; init; }

    /// <summary>
    /// Whether the child occupies the full Masonry width.
    /// </summary>
    public bool IsFullSpan { get; init; }

    /// <summary>
    /// Initializes the layout result of a single child.
    /// </summary>
    /// <param name="element">
    /// The child element.
    /// </param>
    /// <param name="index">
    /// The zero-based index of the child in child order.
    /// </param>
    /// <param name="column">
    /// The zero-based column the child occupies: <c>0</c> for a full-span child, <c>-1</c> for a child that is not
    /// visible.
    /// </param>
    /// <param name="isFullSpan">
    /// Whether the child occupies the full Masonry width.
    /// </param>
    public MasonryItemLayout(Control element, int index, int column, bool isFullSpan)
    {
        Item        = element;
        Element     = element;
        Index       = index;
        Column      = column;
        IsFullSpan  = isFullSpan;
    }
}
