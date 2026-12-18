namespace AtomUI.Desktop.Controls;

/// <summary>
/// The physical edge at which a visible column remains fixed during horizontal scrolling.
/// </summary>
public enum DataGridFrozenPosition
{
    /// <summary>
    /// Follows the grid's minimum frozen column counts.
    /// </summary>
    None,

    /// <summary>
    /// Keeps the column at the left edge, including in a right-to-left layout.
    /// </summary>
    Left,

    /// <summary>
    /// Keeps the column at the right edge, including in a right-to-left layout.
    /// </summary>
    Right
}
