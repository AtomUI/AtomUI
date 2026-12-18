namespace AtomUI.Controls;

/// <summary>
/// Supplies the title, availability, initial expansion and arrow visibility of a generated panel.
/// The selection model reads the initial expansion when the entry joins the collection.
/// </summary>
public interface ICollapseItemData
{
    /// <summary>
    /// Whether the panel starts expanded when the entry joins the collection.
    /// In accordion mode only one panel stays selected, so a panel that arrives selected does not take the
    /// selection away from an earlier selected panel.
    /// </summary>
    bool IsSelected { get; }
    /// <summary>
    /// Whether the generated panel accepts user input.
    /// </summary>
    bool IsEnabled { get; }
    /// <summary>
    /// Whether the panel that displays the item shows the expand icon in its header.
    /// </summary>
    bool IsExpandIconVisible { get; }
    /// <summary>
    /// The content shown in the header of the panel that displays the item. <see langword="null" /> leaves the
    /// header empty.
    /// </summary>
    object? Header { get; }
}
