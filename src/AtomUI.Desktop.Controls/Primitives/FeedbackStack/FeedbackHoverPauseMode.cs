namespace AtomUI.Desktop.Controls;

/// <summary>
/// Determines which message or notification countdowns pause while the pointer is over a list.
/// </summary>
public enum FeedbackHoverPauseMode
{
    /// <summary>
    /// Pause all cards when stacking is enabled, even below the collapse threshold, or only the hovered card otherwise.
    /// </summary>
    Auto,

    /// <summary>
    /// Keep countdowns running even when hovering expands a stack.
    /// </summary>
    None,

    /// <summary>
    /// Pause only the card under the pointer. A gap between cards pauses none.
    /// </summary>
    HoveredCard,

    /// <summary>
    /// Pause all cards in this manager, including new arrivals, over the list or a gap between cards.
    /// </summary>
    AllCards
}
