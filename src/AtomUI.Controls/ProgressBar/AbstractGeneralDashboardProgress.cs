using Avalonia;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of the dashboard progress control: an arc that leaves out a gap of <see cref="GapDegree" />
/// degrees centered on the side selected by <see cref="DashboardGapPosition" />. The indicator starts at the
/// clockwise end of the gap; in step mode the arc is divided into <see cref="AbstractCircleProgress.StepCount" /> steps.
/// </summary>
public abstract class AbstractGeneralDashboardProgress : AbstractCircleProgress
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="DashboardGapPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<DashboardGapPosition> DashboardGapPositionProperty =
        AvaloniaProperty.Register<AbstractGeneralDashboardProgress, DashboardGapPosition>(
            nameof(DashboardGapPosition), DashboardGapPosition.Bottom);

    /// <summary>
    /// Identifies the <see cref="GapDegree" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GapDegreeProperty =
        AvaloniaProperty.Register<AbstractGeneralDashboardProgress, double>(
            nameof(GapDegree), DEFAULT_GAP_DEGREE,
            validate: double.IsFinite, coerce: (o, value) => Math.Clamp(value, MIN_GAP_DEGREE, MAX_GAP_DEGREE));

    /// <summary>
    /// Side of the circle the gap is centered on. The indicator starts at the clockwise end of the gap. The
    /// default is Bottom.
    /// </summary>
    public DashboardGapPosition DashboardGapPosition
    {
        get => GetValue(DashboardGapPositionProperty);
        set => SetValue(DashboardGapPositionProperty, value);
    }

    /// <summary>
    /// Finite gap angle in degrees, clamped to the range from <see cref="MIN_GAP_DEGREE" /> to
    /// <see cref="MAX_GAP_DEGREE" />. The default is <see cref="DEFAULT_GAP_DEGREE" />.
    /// </summary>
    public double GapDegree
    {
        get => GetValue(GapDegreeProperty);
        set => SetValue(GapDegreeProperty, value);
    }

    #endregion

    /// <summary>
    /// Width of the gap, in degrees, used when <see cref="GapDegree" /> is not set.
    /// </summary>
    public const double DEFAULT_GAP_DEGREE = 75;
    /// <summary>
    /// Smallest gap width, in degrees, that <see cref="GapDegree" /> accepts; smaller values are coerced to it.
    /// </summary>
    public const double MIN_GAP_DEGREE = 0;
    /// <summary>
    /// Largest gap width, in degrees, that <see cref="GapDegree" /> accepts; larger values are coerced to it.
    /// </summary>
    public const double MAX_GAP_DEGREE = 295;

    static AbstractGeneralDashboardProgress()
    {
        AffectsRender<AbstractGeneralDashboardProgress>(DashboardGapPositionProperty,
            GapDegreeProperty);
    }

    /// <inheritdoc />
    private protected override double ArcStart => GapDegree / 2 + (DashboardGapPosition switch
    {
        DashboardGapPosition.Bottom => 90,
        DashboardGapPosition.Left => 180,
        DashboardGapPosition.Top => 270,
        _ => 0
    });

    /// <inheritdoc />
    private protected override double ArcSpan => 360d - GapDegree;
    /// <inheritdoc />
    private protected override bool WrapsIndeterminateTrack => false;
    /// <inheritdoc />
    private protected override double DefaultIndeterminateArcRatio => 0.35d;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == GapDegreeProperty || change.Property == DashboardGapPositionProperty)
        {
            RefreshTemplateProgressVisuals();
        }
    }
}
