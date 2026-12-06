namespace AtomUI.Controls.Input;

/// <summary>
/// Reports the settled progress and outcome of a hold.
/// </summary>
/// <param name="Progress">
/// One on completion, or the last reported progress on cancellation.
/// </param>
/// <param name="CancellationReason">
/// The reason the hold ended, or <see cref="GestureCancellationReason.None" /> if it completed.
/// </param>
public readonly record struct HoldGestureResult(double Progress, GestureCancellationReason CancellationReason);
