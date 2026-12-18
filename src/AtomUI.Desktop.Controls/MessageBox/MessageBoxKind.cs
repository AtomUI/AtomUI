namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects the status icon and color that a <see cref="MessageBox" /> shows.
/// </summary>
public enum MessageBoxKind
{
    /// <summary>
    /// Shows no icon.
    /// </summary>
    Normal,
    /// <summary>
    /// Shows an exclamation-circle icon.
    /// </summary>
    Confirm,
    /// <summary>
    /// Shows an information icon.
    /// </summary>
    Information,
    /// <summary>
    /// Shows a check-circle icon.
    /// </summary>
    Success,
    /// <summary>
    /// Shows an exclamation-circle icon.
    /// </summary>
    Warning,
    /// <summary>
    /// Shows a close-circle icon.
    /// </summary>
    Error
}
