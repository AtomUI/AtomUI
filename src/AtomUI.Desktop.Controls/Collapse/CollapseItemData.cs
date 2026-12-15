using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A ready-made <see cref="ICollapseItemData" /> for the items of a <see cref="Collapse" />, describing one
/// panel by its header, its initial expansion, its availability and the visibility of its expand icon.
/// </summary>
public record CollapseItemData : ICollapseItemData
{
    /// <inheritdoc />
    public bool IsSelected { get; init; }
    /// <inheritdoc />
    public bool IsEnabled { get; init; } = true;
    /// <inheritdoc />
    public bool IsShowExpandIcon { get; init; } = true;
    /// <inheritdoc />
    public object? Header { get; init; }
}
