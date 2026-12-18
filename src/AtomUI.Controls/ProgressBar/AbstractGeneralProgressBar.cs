using AtomUI.Theme;
using AtomUI.Controls.Primitives;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class for line progress bars. <see cref="PercentPosition" /> selects whether the progress info is
/// placed beside the bar or inside it.
/// It sizes the control, resolves the size type and the stroke thickness, and computes the rectangles of the
/// groove and of the info area for a horizontal or a vertical bar.
/// A template that provides a <c>LineProgressPanel</c> as <c>PART_ProgressBody</c> lets that panel draw the
/// bar; without such a panel the control draws the groove and the indicator itself.
/// </summary>
[PseudoClasses(ProgressBarPseudoClass.Indeterminate, ProgressBarPseudoClass.Completed)]
public abstract class AbstractGeneralProgressBar : AbstractLineProgress
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PercentPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<PercentPosition> PercentPositionProperty =
        AvaloniaProperty.Register<AbstractGeneralProgressBar, PercentPosition>(nameof(PercentPosition), new PercentPosition());

    /// <summary>
    /// Positions the progress info either inside the bar or outside it, at the start, the center or the end.
    /// </summary>
    /// <remarks>
    /// <see cref="PercentPosition.IsInner" /> selects inside or outside the bar and
    /// <see cref="PercentPosition.Alignment" /> the place. Outside the bar, <c>Start</c> and <c>End</c> place the
    /// info before and after the bar, and <c>Center</c> below a horizontal bar or beside a vertical one. Inside
    /// the bar, the info is drawn over the filled part at its start, center or end, and the bar is thickened so
    /// that the info fits. The position applies only while progress info is presented; it also affects the size
    /// of the control and sets the <c>:labelinner</c>, <c>:labelinner-start</c>, <c>:labelinner-center</c> and
    /// <c>:labelinner-end</c> pseudo-classes. The default places the info outside the bar, at its end.
    /// </remarks>
    public PercentPosition PercentPosition
    {
        get => GetValue(PercentPositionProperty);
        set => SetValue(PercentPositionProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<CornerRadius> TrackRadiusProperty =
        AvaloniaProperty.Register<AbstractGeneralProgressBar, CornerRadius>(nameof(TrackRadius));

    internal static readonly StyledProperty<double> LabelOpacityProperty =
        AvaloniaProperty.Register<AbstractGeneralProgressBar, double>(nameof(LabelOpacity), 1d);

    internal static readonly StyledProperty<ITransform?> LabelTransformProperty =
        AvaloniaProperty.Register<AbstractGeneralProgressBar, ITransform?>(nameof(LabelTransform));

    internal static readonly DirectProperty<AbstractGeneralProgressBar, IBrush?> DefaultLabelBrushProperty =
        AvaloniaProperty.RegisterDirect<AbstractGeneralProgressBar, IBrush?>(nameof(DefaultLabelBrush),
            owner => owner.DefaultLabelBrush);

    internal CornerRadius TrackRadius
    {
        get => GetValue(TrackRadiusProperty);
        set => SetValue(TrackRadiusProperty, value);
    }

    internal double LabelOpacity
    {
        get => GetValue(LabelOpacityProperty);
        set => SetValue(LabelOpacityProperty, value);
    }

    internal ITransform? LabelTransform
    {
        get => GetValue(LabelTransformProperty);
        set => SetValue(LabelTransformProperty, value);
    }

    private IBrush? _defaultLabelBrush;
    internal IBrush? DefaultLabelBrush => _defaultLabelBrush;
    /// <summary>
    /// Uses the theme label color when available, falling back to the inherited foreground.
    /// </summary>
    private protected override IBrush? AutomaticLabelBrush => DefaultLabelBrush ?? Foreground;

    #endregion

    #region 内部协作 API

    internal Rect GetLineProgressBarRect(Size size) => GetProgressBarRect(new Rect(size));

    internal Rect GetSuccessTrackRect(Rect grooveRect) => GetLineTrackRectByRatio(grooveRect, SuccessRatio);

    internal Rect GetLineTrackRectForRender(Rect grooveRect)
    {
        return IsDrawingIndeterminate
            ? GetIndeterminateTrackRect(grooveRect)
            : GetLineTrackRectByRatio(grooveRect, Percentage / 100d);
    }

    private Rect GetLineTrackRectByRatio(Rect grooveRect, double ratio)
    {
        var range = Orientation == Orientation.Horizontal ? grooveRect.Width : grooveRect.Height;
        var deflateValue = range * (1 - ratio);
        return Orientation == Orientation.Horizontal
            ? grooveRect.Deflate(new Thickness(0, 0, deflateValue, 0))
            : grooveRect.Deflate(new Thickness(0, 0, 0, deflateValue));
    }

    private Rect GetIndeterminateTrackRect(Rect grooveRect)
    {
        var extent = Orientation == Orientation.Horizontal ? grooveRect.Width : grooveRect.Height;
        var thickness = Orientation == Orientation.Horizontal ? grooveRect.Height : grooveRect.Width;
        var minimum = StrokeLineCap == PenLineCap.Round ? thickness / 2d : 1d;
        if (extent <= 0d)
        {
            return new Rect(grooveRect.Position, default(Size));
        }

        var ratio = Math.Min(1d, Math.Max(ResolveIndeterminateSegmentRatio(DefaultIndeterminateSegmentRatio), minimum / extent));
        var rawStart = (1d + ratio) * GetIndeterminatePosition() - ratio;
        var start = Math.Clamp(rawStart, 0d, 1d);
        var end = Math.Clamp(rawStart + ratio, 0d, 1d);
        var length = end - start;

        return Orientation == Orientation.Horizontal
            ? new Rect(
                grooveRect.X + grooveRect.Width * start,
                grooveRect.Y,
                grooveRect.Width * length,
                grooveRect.Height)
            : new Rect(
                grooveRect.X,
                grooveRect.Y + grooveRect.Height * start,
                grooveRect.Width,
                grooveRect.Height * length);
    }

    internal Rect GetLineProgressIndicatorRect(Size size)
    {
        return IsProgressInfoPresented
            ? GetExtraInfoRect(new Rect(default, size))
            : default;
    }

    internal bool IsLineTrackVisible(Rect rect)
    {
        return Orientation == Orientation.Horizontal
            ? StrokeLineCap == PenLineCap.Round ? rect.Width >= rect.Height / 2 : rect.Width >= 1
            : StrokeLineCap == PenLineCap.Round ? rect.Height >= rect.Width / 2 : rect.Height >= 1;
    }

    #endregion

    private static readonly AtomUI.Theme.Resources.ThemeTokenResolver LabelResolver = new();
    /// <inheritdoc />
    private protected override bool UsesInlinePercentage => PercentPosition.IsInner;

    private const double DefaultIndeterminateSegmentRatio = 0.35d;

    /// <inheritdoc />
    private protected override TimeSpan IndeterminateCycleDuration => TimeSpan.FromMilliseconds(1600);

    private LineProgressPanel? _progressBody;
    private (SurfaceColor? Label, SurfaceColor? Solid) _innerLabelColors;
    private InstanceSurfaceTracker? _labelTracker;
    private IDisposable? _labelFillSubscription;
    private IBrush? _observedLabelFill;

    /// <summary>
    /// Whether the applied template supplied the <c>PART_ProgressBody</c> panel, which then draws the groove
    /// and the indicator of the bar itself.
    /// </summary>
    private protected override bool HasTemplateProgressVisuals => _progressBody is not null;

    static AbstractGeneralProgressBar()
    {
        AffectsMeasure<AbstractGeneralProgressBar>(StrokeThicknessProperty, PercentPositionProperty);
    }

    /// <summary>
    /// Sizes the control to the available size along the bar and to the stroke thickness across it.
    /// </summary>
    /// <remarks>
    /// Info placed outside the bar at the center adds its own size and the info margin across the bar. Along the
    /// bar the control takes the available size when it is finite, otherwise the minimum size
    /// (<see cref="Layoutable.MinWidth" /> or <see cref="Layoutable.MinHeight" />), otherwise zero.
    /// </remarks>
    protected override Size MeasureOverride(Size availableSize)
    {
        base.MeasureOverride(availableSize);
        double targetWidth  = 0;
        double targetHeight = 0;
        if (Orientation == Orientation.Horizontal)
        {
            targetHeight = EffectiveStrokeThickness;
            if (!PercentPosition.IsInner && IsProgressInfoPresented)
            {
                if (PercentPosition.Alignment == LinePercentAlignment.Center)
                {
                    targetHeight += _extraInfoSize.Height + LineExtraInfoMargin;
                }
            }

            if (!double.IsInfinity(availableSize.Width))
            {
                targetWidth = availableSize.Width;
            }
            else if (!double.IsNaN(MinWidth))
            {
                targetWidth = MinWidth;
            }
        }
        else
        {
            targetWidth = EffectiveStrokeThickness;
            if (!PercentPosition.IsInner && IsProgressInfoPresented)
            {
                if (PercentPosition.Alignment == LinePercentAlignment.Center)
                {
                    targetWidth += _extraInfoSize.Width + LineExtraInfoMargin;
                }
            }

            targetWidth = Math.Max(targetWidth, MinWidth);
            if (!double.IsInfinity(availableSize.Height))
            {
                targetHeight = availableSize.Height;
            }
            else if (!double.IsNaN(MinHeight))
            {
                targetHeight = MinHeight;
            }
        }

        return new Size(targetWidth, targetHeight);
    }

    /// <summary>
    /// Draws the groove on the bar rectangle computed from the control bounds, and stores that rectangle as the
    /// groove used by <see cref="RenderIndicatorBar" />.
    /// </summary>
    /// <remarks>
    /// The base class calls it from <c>Render</c> only when the template has no progress body panel.
    /// </remarks>
    protected override void RenderGroove(DrawingContext context)
    {
        var controlRect = new Rect(new Point(0, 0), Bounds.Size);
        _grooveRect = GetProgressBarRect(controlRect);
        DrawProgressRectangle(context, EffectiveRailBrush, _grooveRect);
    }

    /// <inheritdoc />
    protected override void RenderIndicatorBar(DrawingContext context)
    {
        var fill = GetLineTrackRectForRender(_grooveRect);
        if (IsLineTrackVisible(fill))
        {
            DrawProgressRectangle(context, EffectiveStrokeBrush, fill);
        }
        if (!IsDrawingIndeterminate && !double.IsNaN(SuccessThreshold))
        {
            var success = GetSuccessTrackRect(_grooveRect);
            if (IsLineTrackVisible(success))
            {
                DrawProgressRectangle(context, EffectiveSuccessStrokeBrush, success);
            }
        }
    }

    private void DrawProgressRectangle(
        DrawingContext context,
        IBrush? fallbackBrush,
        Rect rect)
    {
        var brush = fallbackBrush;
        if (brush is null)
        {
            return;
        }

        if (StrokeLineCap == PenLineCap.Round)
        {
            context.DrawPilledRect(brush, null, rect, Orientation);
        }
        else
        {
            context.FillRectangle(brush, rect);
        }
    }

    /// <inheritdoc />
    protected override void CalculateStrokeThickness()
    {
        var thickness = double.IsNaN(StrokeThickness) ? QueryLineStrokeThickness(EffectiveSizeType) : StrokeThickness;
        if (IsProgressInfoPresented && PercentPosition.IsInner)
        {
            thickness = Math.Max(thickness, Orientation == Orientation.Horizontal ? MinHeight : MinWidth);
        }
        EffectiveStrokeThickness = thickness;
    }

    /// <summary>
    /// Applies the template, then takes the <c>LineProgressPanel</c> named <c>PART_ProgressBody</c>, when the
    /// template has one, and invalidates its arrangement so that it uses the current geometry.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _progressBody = e.NameScope.Find<LineProgressPanel>(ProgressBodyPart);
        _progressBody?.InvalidateArrange();
    }

    /// <inheritdoc />
    private protected override void ReleaseTemplateParts()
    {
        _progressBody = null;
        base.ReleaseTemplateParts();
    }

    /// <summary>
    /// Maps an explicit size across the bar to a size type: <see cref="SizeType.Small" /> up to the small
    /// threshold, <see cref="SizeType.Middle" /> up to the middle threshold and <see cref="SizeType.Large" />
    /// above it.
    /// </summary>
    /// <param name="size">
    /// The height of a horizontal control or the width of a vertical one.
    /// </param>
    /// <remarks>
    /// The thresholds come from <see cref="CalculateSizeTypeThresholdValue" />, which runs when they are not
    /// initialized yet; they are different for info placed inside the bar and outside it.
    /// </remarks>
    protected override SizeType CalculateEffectiveSizeType(double size)
    {
        if (!_sizeTypeThresholdValuesInitialized)
        {
            CalculateSizeTypeThresholdValue();
        }

        var middleThresholdValue = _middleSizeTypeThresholdValue;
        var smallThresholdValue  = _smallSizeTypeThresholdValue;
        var sizeType             = SizeType.Middle;
        if (PercentPosition.IsInner)
        {
            if (size < smallThresholdValue.InnerStateValue ||
                MathUtils.AreClose(size, smallThresholdValue.InnerStateValue))
            {
                sizeType = SizeType.Small;
            }
            else if (size > smallThresholdValue.InnerStateValue && (size < middleThresholdValue.InnerStateValue ||
                                                                    MathUtils.AreClose(size,
                                                                        middleThresholdValue.InnerStateValue)))
            {
                sizeType = SizeType.Middle;
            }
            else
            {
                sizeType = SizeType.Large;
            }
        }
        else
        {
            if (size < smallThresholdValue.NormalStateValue ||
                MathUtils.AreClose(size, smallThresholdValue.NormalStateValue))
            {
                sizeType = SizeType.Small;
            }
            else if (size > smallThresholdValue.NormalStateValue && (size < middleThresholdValue.NormalStateValue ||
                                                                     MathUtils.AreClose(size,
                                                                         middleThresholdValue.NormalStateValue)))
            {
                sizeType = SizeType.Middle;
            }
            else
            {
                sizeType = SizeType.Large;
            }
        }

        return sizeType;
    }

    /// <summary>
    /// Recomputes the thresholds used by <see cref="CalculateEffectiveSizeType" /> for the current orientation.
    /// </summary>
    /// <remarks>
    /// A threshold for info outside the bar is the larger of the line thickness preset and the extent of the
    /// built-in info across the bar; for info inside the bar it is that extent plus the info padding on both
    /// sides. Explicit dimensions request these thresholds on demand.
    /// </remarks>
    protected void CalculateSizeTypeThresholdValue()
    {
        // The preset font sizes come from the control's effective Tokens through the token-query contract; a host
        // without a theme falls back to the control's own FontSize inside the query itself.
        var fontSize   = QueryPresetFontSize(small: false);
        var fontSizeSM = QueryPresetFontSize(small: true);
        var defaultExtraInfoSize = CalculateExtraInfoSize(fontSize);
        var smallExtraInfoSize   = CalculateExtraInfoSize(fontSizeSM);
        if (Orientation == Orientation.Horizontal)
        {
            _largeSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Large), defaultExtraInfoSize.Height),
                defaultExtraInfoSize.Height + LineProgressPadding * 2);
            _middleSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Middle), defaultExtraInfoSize.Height),
                defaultExtraInfoSize.Height + LineProgressPadding * 2);
            _smallSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Small), smallExtraInfoSize.Height),
                smallExtraInfoSize.Height + LineProgressPadding * 2);
        }
        else
        {
            _largeSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Large), defaultExtraInfoSize.Width),
                defaultExtraInfoSize.Width + LineProgressPadding * 2);
            _middleSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Middle), defaultExtraInfoSize.Width),
                defaultExtraInfoSize.Width + LineProgressPadding * 2);
            _smallSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Small), smallExtraInfoSize.Width),
                smallExtraInfoSize.Width + LineProgressPadding * 2);
        }

        _sizeTypeThresholdValuesInitialized = true;
    }

    /// <inheritdoc />
    protected override Rect GetProgressBarRect(Rect controlRect) => GetTrackBounds(controlRect, PercentPosition.Alignment);

    /// <inheritdoc />
    protected override Rect GetExtraInfoRect(Rect controlRect)
    {
        var alignment = PercentPosition.Alignment;
        if (!PercentPosition.IsInner)
        {
            return GetOuterInfoBounds(controlRect, alignment);
        }

        var horizontal = Orientation == Orientation.Horizontal;
        var track = GetProgressBarRect(controlRect);
        var extent = horizontal ? track.Width : track.Height;
        var length = horizontal ? _extraInfoSize.Width : _extraInfoSize.Height;
        var inset = horizontal ? LineProgressPadding * 2 : LineExtraInfoMargin;
        var remaining = extent * Percentage / 100d - length;
        var offset = alignment switch
        {
            LinePercentAlignment.Start => inset,
            LinePercentAlignment.Center => remaining / 2,
            _ => remaining - inset
        };
        offset = Math.Clamp(offset, 0, Math.Max(0, extent - length));
        var origin = horizontal
            ? new Point(track.X + offset, track.Center.Y - _extraInfoSize.Height / 2)
            : new Point(track.Center.X - _extraInfoSize.Width / 2, track.Y + offset);
        return new Rect(origin, _extraInfoSize);
    }

    /// <summary>
    /// Recomputes the minimum bar thickness after the base member recomputed the stroke thickness for the new
    /// effective size type.
    /// </summary>
    /// <remarks>
    /// The base class calls it after the template is applied, and whenever the effective size type changes
    /// while the control is attached. Call the base member to keep the stroke thickness in step.
    /// </remarks>
    protected override void NotifyEffectSizeTypeChanged()
    {
        base.NotifyEffectSizeTypeChanged();
        CalculateMinBarThickness();
    }

    /// <summary>
    /// Recomputes the minimum bar thickness for the new orientation, after the base member updated the
    /// pseudo-classes.
    /// </summary>
    /// <remarks>
    /// The base class calls it after the template is applied and whenever the orientation changes.
    /// </remarks>
    protected override void NotifyOrientationChanged()
    {
        base.NotifyOrientationChanged();
        CalculateMinBarThickness();
    }

    /// <summary>
    /// Calls the base member, then invalidates the size type thresholds and updates the minimum bar thickness and the
    /// stroke thickness, and arranges the progress body panel again.
    /// </summary>
    /// <remarks>
    /// Call the base member first: it recalculates the size of the info area before the derived values are
    /// computed. <see cref="AbstractLineProgress.NotifyLineMetricsChanged" /> lists when the base class calls
    /// this member.
    /// </remarks>
    private protected override void NotifyLineMetricsChanged()
    {
        base.NotifyLineMetricsChanged();
        _sizeTypeThresholdValuesInitialized = false;
        CalculateMinBarThickness();
        CalculateStrokeThickness();
        _progressBody?.InvalidateArrange();
    }

    /// <summary>
    /// Updates the geometry that depends on changed properties after the base member handled the change: the
    /// stroke thickness, the minimum bar thickness, the info size, the percent label color and the arrangement
    /// of the progress panel.
    /// </summary>
    protected override void NotifyPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.NotifyPropertyChanged(change);
        if (change.Property == DefaultLabelBrushProperty)
        {
            UpdatePercentageLabelBrush();
        }
        if (change.Property == StrokeBrushProperty ||
            change.Property == RailBrushProperty ||
            change.Property == ThemeStrokeBrushProperty ||
            change.Property == ThemeRailBrushProperty ||
            change.Property == PercentageProperty && PercentPosition.IsInner ||
            change.Property == ForegroundProperty ||
            change.Property == PercentPositionProperty)
        {
            SetupPercentLabelColor();
        }
        if (change.Property == PercentPositionProperty)
        {
            UpdatePseudoClasses();
            UpdateProgressInfo();
            NotifyLineMetricsChanged();
        }

        // An explicit indicator thickness (a host Token such as Upload.TextListProgressLineHeight) replaces the
        // size preset; a later change must recompute the stroke, not wait for the next size or metrics change.
        if (change.Property == StrokeThicknessProperty)
        {
            CalculateStrokeThickness();
        }

        if ((change.Property == PercentageProperty && !IsDrawingIndeterminate) ||
            change.Property == IsDrawingIndeterminateProperty ||
            change.Property == SuccessThresholdProperty ||
            change.Property == MinimumProperty ||
            change.Property == MaximumProperty ||
            change.Property == OrientationProperty ||
            change.Property == EffectiveStrokeThicknessProperty ||
            change.Property == StrokeLineCapProperty ||
            change.Property == ProgressInfoContentProperty ||
            change.Property == PercentPositionProperty)
        {
            _progressBody?.InvalidateArrange();
        }
    }

    /// <inheritdoc />
    private protected override void RefreshIndeterminateVisual()
    {
        base.RefreshIndeterminateVisual();
        _progressBody?.SyncTrackToIndicatorRatio();
    }

    /// <summary>
    /// Calls the base member, then recomputes the minimum bar thickness and arranges the progress body panel
    /// again when the size of the info area changed.
    /// </summary>
    /// <remarks>
    /// Custom info content can change its size after it was set. The panel arranges by the cached info area, so
    /// it has to be arranged again once that size changed.
    /// </remarks>
    private protected override void RefreshProgressInfoContentSize()
    {
        var previous = _extraInfoSize;
        base.RefreshProgressInfoContentSize();
        if (previous != _extraInfoSize)
        {
            CalculateMinBarThickness();
            CalculateStrokeThickness();
            InvalidateMeasure();
            _progressBody?.InvalidateArrange();
        }
    }

    // Runtime text geometry is a theme-level fallback (projected to MinWidth / MinHeight by the control theme), not a
    // replacement for the caller's constraints.
    private void CalculateMinBarThickness()
    {
        var thickness     = LineProgressPadding * 2;
        var extraInfoSize = _extraInfoSize;
        if (Orientation == Orientation.Horizontal)
        {
            thickness += CalculateInfoLineHeight(extraInfoSize, FontSize, PercentPosition.IsInner);
            FallbackMinHeight = thickness;
            FallbackMinWidth  = extraInfoSize.Width;
        }
        else
        {
            thickness += extraInfoSize.Width;
            FallbackMinWidth  = thickness;
            FallbackMinHeight = extraInfoSize.Height;
        }
    }

    private protected void SetInnerLabelColorCandidates(SurfaceColor? label, SurfaceColor? solid)
    {
        if (_innerLabelColors != (label, solid))
        {
            _innerLabelColors = (label, solid);
            SetupPercentLabelColor();
        }
    }

    private void SetupPercentLabelColor()
    {
        if (!PercentPosition.IsInner || _innerLabelColors is not ({ } label, { } solid))
        {
            ObserveApplicationLabelFill(null);
            SetAndRaise(DefaultLabelBrushProperty, ref _defaultLabelBrush, Foreground);
            return;
        }
        // The label sits on the groove at zero progress and on the indicator otherwise. The base value is the brush the
        // bar settles on, not a frame of its color transition. Only solid brushes are supported; with a gradient brush
        // the label follows the foreground.
        var onGroove = MathUtils.AreClose(Percentage, 0);
        var (fillProperty, themeFill) = onGroove
            ? (RailBrushProperty, ThemeRailBrush)
            : (StrokeBrushProperty, ThemeStrokeBrush);
        var fill = this.GetBaseValue(fillProperty);
        if ((fill.HasValue ? fill.Value ?? themeFill : themeFill) is not ISolidColorBrush brush)
        {
            ObserveApplicationLabelFill(null);
            SetAndRaise(DefaultLabelBrushProperty, ref _defaultLabelBrush, Foreground);
            return;
        }
        var (preferred, other) = onGroove ? (label, solid) : (solid, label);
        var color = brush.Color.SetAlphaF(brush.Color.GetAlphaF() * brush.Opacity);
        var themeOwned = ReferenceEquals(brush, themeFill);
        ObserveApplicationLabelFill(themeOwned ? null : brush);
        var ink = themeOwned
            ? ThemeLabel(color, preferred.Color, other.Color)
            : ReadableLabel(color, preferred, label.Color, solid.Color);
        if (DefaultLabelBrush is not ISolidColorBrush current || current.Color != ink || current.Opacity != 1)
        {
            SetAndRaise(DefaultLabelBrushProperty, ref _defaultLabelBrush, new SolidColorBrush(ink));
        }
    }

    // A label fitted on an application bar follows the theme (inks and backdrop) and a mutable brush's color; a theme
    // bar changes through its own properties and needs neither.
    private void ObserveApplicationLabelFill(IBrush? fill)
    {
        var observed = this.IsAttachedToVisualTree() ? fill : null;
        if (!ReferenceEquals(_observedLabelFill, observed))
        {
            _labelFillSubscription?.Dispose();
            _observedLabelFill     = observed;
            _labelFillSubscription = observed is null ? null : SolidFillObserver.OnChanged([observed], SetupPercentLabelColor);
        }
        // Starting re-enters SetupPercentLabelColor once; the fill is already recorded, so that pass changes nothing.
        if (observed is not null)
        {
            _labelTracker ??= new InstanceSurfaceTracker(this, SetupPercentLabelColor);
        }
        _labelTracker?.Track(observed is not null);
    }

    // The theme's own bar keeps the pairing the tokens declare: the label candidate for the bar while it reads,
    // otherwise the more readable of the two candidates. Nothing outside the two candidates is used.
    private Color ThemeLabel(Color fill, Color preferred, Color other)
    {
        if (fill.A < byte.MaxValue && ThemeScope.ResolveContext(this)?.Snapshot is { } snapshot)
        {
            fill = ColorUtils.OnBackground(fill, SurfaceInks.Read(LabelResolver, snapshot, this).Backdrop);
        }
        return SurfaceSolvers.ThemeCandidate(fill, preferred, other);
    }

    // A bar the application supplies is kept: the label stays where it reads, otherwise takes the language's light or
    // dark ink, composited over the container for a translucent groove. A candidate set explicitly is kept as given.
    private Color ReadableLabel(Color fill, SurfaceColor preferred, Color label, Color solid)
    {
        var snapshot = ThemeScope.ResolveContext(this)?.Snapshot;
        var inks = snapshot is not null
            ? SurfaceInks.Read(LabelResolver, snapshot, this, preferred)
            : new SurfaceInks(preferred, solid, label, Colors.Transparent);
        return InstanceSurface.Resolve(snapshot, SurfaceUsage.SolidLabel, inks, new SurfaceColor(fill, true), []).Foreground;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(ProgressBarPseudoClass.PercentLabelInner, PercentPosition.IsInner);
        PseudoClasses.Set(ProgressBarPseudoClass.PercentLabelInnerStart, PercentPosition.IsInner && PercentPosition.Alignment == LinePercentAlignment.Start);
        PseudoClasses.Set(ProgressBarPseudoClass.PercentLabelInnerCenter, PercentPosition.IsInner && PercentPosition.Alignment == LinePercentAlignment.Center);
        PseudoClasses.Set(ProgressBarPseudoClass.PercentLabelInnerEnd, PercentPosition.IsInner && PercentPosition.Alignment == LinePercentAlignment.End);
    }

    /// <summary>
    /// Refreshes the pseudo-classes that reflect <see cref="PercentPosition" /> after attaching.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdatePseudoClasses();
        SetupPercentLabelColor();
    }

    /// <summary>
    /// Releases the theme tracking and the brush subscription of a label on an application bar.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _labelTracker?.Dispose();
        _labelTracker = null;
        _labelFillSubscription?.Dispose();
        _labelFillSubscription = null;
        _observedLabelFill = null;
        base.OnDetachedFromVisualTree(e);
    }
}
