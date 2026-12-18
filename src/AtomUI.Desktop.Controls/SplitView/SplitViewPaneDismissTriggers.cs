namespace AtomUI.Desktop.Controls;

/// <summary>
/// Specifies which input actions can close a SplitView overlay pane.
/// </summary>
[Flags]
public enum SplitViewPaneDismissTriggers
{
    /// <summary>
    /// Keep the pane open until closed programmatically.
    /// </summary>
    None = 0,

    /// <summary>
    /// Close after the same primary pointer presses and releases outside the pane.
    /// </summary>
    PointerOutside = 1,

    /// <summary>
    /// Close when the Escape key reaches the split view.
    /// </summary>
    Escape = 2,

    /// <summary>
    /// Close when the host requests back navigation.
    /// </summary>
    Back = 4,

    /// <summary>
    /// Allow all supported dismissal actions.
    /// </summary>
    All = PointerOutside | Escape | Back
}
