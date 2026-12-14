namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of the circle progress control with a closed ring. The ring starts at the top and runs
/// clockwise; in step mode it is divided into <see cref="AbstractCircleProgress.StepCount" /> arcs separated by
/// <see cref="AbstractCircleProgress.StepGap" /> degrees each.
/// </summary>
public abstract class AbstractGeneralCircleProgress : AbstractCircleProgress
{
    /// <inheritdoc />
    private protected override double ArcStart => -90d;
    /// <inheritdoc />
    private protected override double ArcSpan => 360d;
    /// <inheritdoc />
    private protected override bool WrapsIndeterminateTrack => true;
    /// <inheritdoc />
    private protected override double DefaultIndeterminateArcRatio => 0.28d;
}
