namespace AtomUI.Desktop.Controls;

/// <summary>
/// Determines how a pointer drag updates a slider or standalone track.
/// </summary>
public enum DragValueUpdateMode
{
    /// <summary>
    /// Writes each distinct candidate as the pointer moves.
    /// </summary>
    Continuous,

    /// <summary>
    /// Writes the final candidate on a normal release.
    /// </summary>
    OnRelease,

    /// <summary>
    /// Reports candidates without writing to the value properties.
    /// </summary>
    Manual
}
