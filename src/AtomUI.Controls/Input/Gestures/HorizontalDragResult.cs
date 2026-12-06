namespace AtomUI.Controls.Input;

/// <summary>
/// Reports the settled offset and outcome of a recognized horizontal drag.
/// </summary>
/// <param name="Offset">
/// The cumulative horizontal DIP displacement from recognition, positive toward the logical trailing edge.
/// </param>
/// <param name="CancellationReason">
/// The reason the drag ended, or <see cref="GestureCancellationReason.None" /> on normal release.
/// </param>
public readonly record struct HorizontalDragResult(double Offset, GestureCancellationReason CancellationReason);
