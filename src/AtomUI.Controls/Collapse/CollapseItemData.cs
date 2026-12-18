namespace AtomUI.Controls;

/// <summary>
/// A ready-made <see cref="ICollapseItemData" /> for the items of an <see cref="AbstractCollapse" />, describing one
/// panel by its header, its initial expansion, its availability and the visibility of its expand icon.
/// </summary>
public record CollapseItemData : ICollapseItemData
{
    /// <inheritdoc />
    public bool IsSelected { get; init; }
    /// <inheritdoc />
    public bool IsEnabled { get; init; } = true;
    /// <inheritdoc />
    public bool IsExpandIconVisible { get; init; } = true;
    /// <inheritdoc />
    public object? Header { get; init; }
}
