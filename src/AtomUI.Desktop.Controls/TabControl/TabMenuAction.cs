namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects which tabs a built-in menu entry closes, relative to the tab that requested the menu.
/// </summary>
public enum TabMenuAction
{
    /// <summary>
    /// Closes the target tab.
    /// </summary>
    Close,
    /// <summary>
    /// Closes the other tabs in the same control.
    /// </summary>
    CloseOthers,
    /// <summary>
    /// Closes all tabs in the control, including the target.
    /// </summary>
    CloseAll,
    /// <summary>
    /// Closes tabs earlier in the collection, above the target in a vertical strip.
    /// </summary>
    CloseBefore,
    /// <summary>
    /// Closes tabs later in the collection, below the target in a vertical strip.
    /// </summary>
    CloseAfter
}
