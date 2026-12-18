namespace AtomUI.Desktop.Controls;

/// <summary>
/// Appearance of the frame and surfaces of a <see cref="Collapse" /> or <see cref="Expander" />.
/// </summary>
public enum FrameStyleVariant
{
    /// <summary>
    /// Draws the outer frame and a divider between header and body.
    /// </summary>
    Outlined,

    /// <summary>
    /// Extends the header background over the body. A group keeps separators between panels.
    /// </summary>
    Borderless,

    /// <summary>
    /// Leaves the surfaces transparent and omits the frame and all dividers.
    /// </summary>
    Ghost
}
