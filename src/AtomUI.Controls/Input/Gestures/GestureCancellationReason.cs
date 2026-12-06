namespace AtomUI.Controls.Input;

/// <summary>
/// Indicates why a gesture ended without completing.
/// </summary>
public enum GestureCancellationReason
{
    /// <summary>
    /// The gesture completed successfully.
    /// </summary>
    None,

    /// <summary>
    /// The pointer was released before the required hold duration had elapsed.
    /// </summary>
    EarlyRelease,

    /// <summary>
    /// The pointer left the permitted hold area.
    /// </summary>
    OutsideArea,

    /// <summary>
    /// The gesture lost its pointer capture.
    /// </summary>
    CaptureLost,

    /// <summary>
    /// The host or input no longer satisfied the conditions for completion.
    /// </summary>
    Invalidated,

    /// <summary>
    /// The consumer explicitly canceled the gesture.
    /// </summary>
    ExplicitlyCanceled
}
