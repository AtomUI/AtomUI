using Avalonia;

namespace AtomUI.Controls.Input;

/// <summary>
/// Specifies the threshold and starting policy of a hold gesture.
/// </summary>
public readonly struct HoldGestureOptions(TimeSpan duration)
{
    /// <summary>
    /// Gets the full hold duration, which must be positive.
    /// </summary>
    public TimeSpan Duration { get; } = duration;

    /// <summary>
    /// Gets the nonnegative DIP outsets applied to the target's current bounds when checking the pointer.
    /// </summary>
    public Thickness HitOutsets { get; init; }

    /// <summary>
    /// Gets a policy evaluated on press that returns initial progress in [0, 1), or null to decline the hold.
    /// </summary>
    public Func<double?>? Start { get; init; }
}
