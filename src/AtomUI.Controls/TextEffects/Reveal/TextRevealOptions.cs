namespace AtomUI.Controls;

/// <summary>
/// Determines when a text entrance may start automatically.
/// </summary>
public enum TextRevealTrigger
{
    /// <summary>
    /// Plays once after attachment and a visible layout.
    /// </summary>
    OnAttached,
    /// <summary>
    /// Waits for the text to cross the configured viewport threshold.
    /// </summary>
    OnEnterViewport,
    /// <summary>
    /// Plays only when explicitly replayed.
    /// </summary>
    Manual
}

/// <summary>
/// Specifies the visual treatment of a text entrance.
/// </summary>
public enum TextRevealMode
{
    /// <summary>
    /// Moves text upward and fades it in.
    /// </summary>
    Slide,
    /// <summary>
    /// Fades text in at its final position.
    /// </summary>
    Fade,
    /// <summary>
    /// Reveals text with a clip moving along its flow direction.
    /// </summary>
    Wipe
}

/// <summary>
/// Specifies how slide and fade group text for staggered playback.
/// </summary>
public enum TextRevealGranularity
{
    /// <summary>
    /// Uses safe word or shaped cluster boundaries when available.
    /// </summary>
    Auto,
    /// <summary>
    /// Animates the entire text together.
    /// </summary>
    WholeText,
    /// <summary>
    /// Animates one formatted line at a time.
    /// </summary>
    Line,
    /// <summary>
    /// Prefers words and falls back to lines when they cannot be isolated safely.
    /// </summary>
    Word
}
