namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects how a popup is positioned independently of the host used to display it.
/// </summary>
public enum PopupPlacementStrategy
{
    /// <summary>
    /// Applies AtomUI anchor margins, arrow and shadow compensation, and flip reporting.
    /// </summary>
    Enhanced,

    /// <summary>
    /// Uses Avalonia placement directly.
    /// </summary>
    Native
}
