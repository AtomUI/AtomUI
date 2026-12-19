namespace AtomUI.Controls;

/// <summary>
/// Describes the space available for a pane's content after arrangement.
/// </summary>
public enum AdaptivePaneState
{
    /// <summary>
    /// The pane has no usable slot in this row.
    /// </summary>
    Collapsed,

    /// <summary>
    /// Only a reduced presentation fits. Below the minimum usable width even its
    /// actions are hidden while the slot continues to shrink.
    /// </summary>
    Compact,

    /// <summary>
    /// Enough space is available for the full presentation.
    /// </summary>
    Expanded
}
