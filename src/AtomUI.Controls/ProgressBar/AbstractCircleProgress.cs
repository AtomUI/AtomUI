using System.Globalization;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;
using ProgressPath = Avalonia.Controls.Shapes.Path;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of the circular progress controls. It lays out the circle, derives the stroke thickness and the
/// sizes of the centered information, and shares track geometry between templates and direct drawing.
/// </summary>
public abstract class AbstractCircleProgress : AbstractProgressBar
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="StepCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> StepCountProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, int>(nameof(StepCount), coerce: (o, v) => Math.Max(v, 0));

    /// <summary>
    /// Identifies the <see cref="StepGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> StepGapProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, double>(nameof(StepGap), 2, validate: double.IsFinite, coerce: (o, v) => Math.Max(v, 0));

    /// <summary>
    /// Identifies the <see cref="ShapeStrokeLineCap" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractCircleProgress, PenLineCap> ShapeStrokeLineCapProperty =
        AvaloniaProperty.RegisterDirect<AbstractCircleProgress, PenLineCap>(
            nameof(ShapeStrokeLineCap),
            owner => owner.ShapeStrokeLineCap);

    /// <summary>
    /// Number of equal steps the circle is divided into. Steps are drawn only while this value and
    /// <see cref="StepGap" /> are both greater than zero; the indicator then fills the <see cref="AbstractProgressBar.Percentage" />
    /// share of the steps, rounded to the nearest step.
    /// </summary>
    /// <remarks>
    /// Step mode draws flat line ends and ignores <see cref="AbstractProgressBar.StrokeLineCap" />. Negative values are
    /// coerced to zero.
    /// </remarks>
    public int StepCount
    {
        get => GetValue(StepCountProperty);
        set => SetValue(StepCountProperty, value);
    }

    /// <summary>
    /// Finite gap between adjacent steps in degrees, defaulting to 2. A nonpositive gap or zero
    /// <see cref="StepCount" /> draws a continuous arc.
    /// </summary>
    public double StepGap
    {
        get => GetValue(StepGapProperty);
        set => SetValue(StepGapProperty, value);
    }

    private PenLineCap _shapeStrokeLineCap;

    /// <summary>
    /// The effective cap is <see cref="PenLineCap.Flat" /> for steps and
    /// <see cref="AbstractProgressBar.StrokeLineCap" /> for a continuous arc.
    /// </summary>
    public PenLineCap ShapeStrokeLineCap
    {
        get => _shapeStrokeLineCap;
        private set => SetAndRaise(ShapeStrokeLineCapProperty, ref _shapeStrokeLineCap, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> CircleMinimumTextFontSizeProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, double>(
            nameof(CircleMinimumTextFontSize));

    internal static readonly StyledProperty<double> CircleMinimumIconSizeProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, double>(
            nameof(CircleMinimumIconSize));

    internal static readonly StyledProperty<bool> UseExtraInfoSizeTokenResourcesProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, bool>(nameof(UseExtraInfoSizeTokenResources));

    // Percentage font size and status icon size computed from the circle size (bounded below by the Tokens).
    // The control theme projects them to FontSize and to the icon presenters, so a local FontSize or an
    // application Style still wins.
    internal static readonly StyledProperty<double> ExtraInfoFontSizeProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, double>(nameof(ExtraInfoFontSize),
            FontSizeProperty.GetDefaultValue(typeof(AbstractCircleProgress)));

    internal static readonly StyledProperty<double> ExtraInfoIconSizeProperty =
        AvaloniaProperty.Register<AbstractCircleProgress, double>(nameof(ExtraInfoIconSize));

    /// <summary>
    /// Identifies the <see cref="IndeterminateDashArray" /> property consumed by the track theme.
    /// </summary>
    internal static readonly DirectProperty<AbstractCircleProgress, AvaloniaList<double>?> IndeterminateDashArrayProperty =
        AvaloniaProperty.RegisterDirect<AbstractCircleProgress, AvaloniaList<double>?>(nameof(IndeterminateDashArray),
            owner => owner.IndeterminateDashArray);

    /// <summary>
    /// Identifies the <see cref="IndeterminateDashOffset" /> property consumed by the track theme.
    /// </summary>
    internal static readonly DirectProperty<AbstractCircleProgress, double> IndeterminateDashOffsetProperty =
        AvaloniaProperty.RegisterDirect<AbstractCircleProgress, double>(nameof(IndeterminateDashOffset),
            owner => owner.IndeterminateDashOffset);

    /// <summary>
    /// Identifies the <see cref="IndeterminateArcOpacity" /> property consumed by the track theme.
    /// </summary>
    internal static readonly DirectProperty<AbstractCircleProgress, double> IndeterminateArcOpacityProperty =
        AvaloniaProperty.RegisterDirect<AbstractCircleProgress, double>(nameof(IndeterminateArcOpacity),
            owner => owner.IndeterminateArcOpacity);

    internal double CircleMinimumTextFontSize
    {
        get => GetValue(CircleMinimumTextFontSizeProperty);
        set => SetValue(CircleMinimumTextFontSizeProperty, value);
    }

    internal double CircleMinimumIconSize
    {
        get => GetValue(CircleMinimumIconSizeProperty);
        set => SetValue(CircleMinimumIconSizeProperty, value);
    }

    /// <summary>
    /// Lets Tokens bound the sizes of the centered info text and status icon from below. While it is
    /// <see langword="true" /> and the derived type supplies <see cref="ExtraInfoSizeTokenResourceKeys" />, the
    /// control subscribes to those Tokens once it is in a logical tree and raises
    /// <see cref="ExtraInfoFontSize" /> and <see cref="ExtraInfoIconSize" /> to at least the Token values; a set
    /// <see cref="CircleMinimumTextFontSize" /> or <see cref="CircleMinimumIconSize" /> is used as the minimum
    /// instead. The base class supplies no keys, so the value has no effect there. With <see langword="false" />,
    /// the default, the sizes come from the circle size alone.
    /// </summary>
    internal bool UseExtraInfoSizeTokenResources
    {
        get => GetValue(UseExtraInfoSizeTokenResourcesProperty);
        set => SetValue(UseExtraInfoSizeTokenResourcesProperty, value);
    }

    /// <summary>
    /// The font size of the centered info text, in DIPs. The control calculates it from the circle size as 15
    /// percent of the diameter plus 6, raised to the minimum described at
    /// <see cref="UseExtraInfoSizeTokenResources" />, and recalculates it while the control is attached to a visual
    /// tree, after the template is applied and whenever the circle size or that minimum changes. The theme projects
    /// it to the font size of the info text through a Setter, so a local <c>FontSize</c> or an application Style
    /// still wins. Until the first calculation it holds the default font size of the control.
    /// </summary>
    internal double ExtraInfoFontSize
    {
        get => GetValue(ExtraInfoFontSizeProperty);
        set => SetValue(ExtraInfoFontSizeProperty, value);
    }

    /// <summary>
    /// The side length of the centered status icon, in DIPs. The control calculates it from the circle size as the
    /// diameter divided by 4.5, raised to the minimum described at <see cref="UseExtraInfoSizeTokenResources" />,
    /// at the same times as <see cref="ExtraInfoFontSize" />. The template binds both icon dimensions
    /// to this value. The icon is hidden when it would exceed the inner diameter.
    /// </summary>
    internal double ExtraInfoIconSize
    {
        get => GetValue(ExtraInfoIconSizeProperty);
        set => SetValue(ExtraInfoIconSizeProperty, value);
    }

    private AvaloniaList<double>? _indeterminateDashArray;

    /// <summary>
    /// Gets the segment and gap lengths in stroke-width units for the continuous indicator, or
    /// <see langword="null" /> when the track draws discrete steps.
    /// </summary>
    internal AvaloniaList<double>? IndeterminateDashArray => _indeterminateDashArray;

    private double _indeterminateDashOffset;
    /// <summary>
    /// Gets the position of the continuous indicator along the centerline in stroke-width units.
    /// </summary>
    internal double IndeterminateDashOffset => _indeterminateDashOffset;

    private double _indeterminateArcOpacity = 1d;
    /// <summary>
    /// Gets the pulse opacity for a single-step indeterminate arc.
    /// </summary>
    internal double IndeterminateArcOpacity => _indeterminateArcOpacity;

    #endregion

    #region 内部协作 API

    internal Rect GetCircleProgressPathRect(Size size)
    {
        var strokeThickness = double.IsFinite(EffectiveStrokeThickness)
            ? Math.Max(0, EffectiveStrokeThickness)
            : 0;
        // Keep both radii equal when the parent arranges the control into a rectangular slot.
        var diameter = Math.Floor(Math.Max(0, Math.Min(size.Width, size.Height) - strokeThickness));
        return new Rect(size).CenterRect(new Rect(new Size(diameter, diameter)));
    }

    #endregion

    /// <summary>
    /// Circle diameter, in DIPs, used when <see cref="SizeType" /> is Large and neither <see cref="Layoutable.Width" />
    /// nor <see cref="Layoutable.Height" /> is set.
    /// </summary>
    protected const double LARGE_CIRCLE_SIZE = 120;
    /// <summary>
    /// Circle diameter, in DIPs, used when <see cref="SizeType" /> is Middle and neither <see cref="Layoutable.Width"
    /// /> nor <see cref="Layoutable.Height" /> is set. A circle of this size is drawn with <see
    /// cref="AbstractProgressBar.MIDDLE_STROKE_THICKNESS" />, and other sizes scale that thickness in proportion to
    /// their diameter.
    /// </summary>
    protected const double MIDDLE_CIRCLE_SIZE = 90;
    /// <summary>
    /// Circle diameter, in DIPs, used when <see cref="SizeType" /> is Small and neither <see cref="Layoutable.Width" />
    /// nor <see cref="Layoutable.Height" /> is set.
    /// </summary>
    protected const double SMALL_CIRCLE_SIZE = 60;
    /// <summary>
    /// Smallest stroke thickness, in DIPs, the circle is drawn with. An <see
    /// cref="AbstractProgressBar.StrokeThickness" /> below this value is raised to it.
    /// </summary>
    protected const double CIRCLE_MIN_STROKE_THICKNESS = 3;

    /// <summary>
    /// Keeps explicit arc angles and the clockwise sweep in physical coordinates.
    /// </summary>
    protected override bool BypassFlowDirectionPolicies => true;

    private OwnerTokenSet? _circleMinimumTokens;
    private (double Text, double Icon) _circleMinimums;

    /// <summary>
    /// Resource keys of the Tokens that give the minimum size of the extra info text and of the extra info icon.
    /// </summary>
    /// <remarks>
    /// The keys are subscribed only while <see cref="UseExtraInfoSizeTokenResources" /> is
    /// <see langword="true" />. The base class returns <see langword="null" />, which leaves both minimum sizes
    /// at zero; <c>CircleProgress</c> in AtomUI.Desktop.Controls returns the keys of its Tokens.
    /// </remarks>
    private protected virtual (object Text, object Icon)? ExtraInfoSizeTokenResourceKeys => null;

    /// <inheritdoc />
    private protected override TimeSpan IndeterminateCycleDuration => TimeSpan.FromMilliseconds(1600);

    /// <summary>
    /// The physical start angle of the track in degrees.
    /// </summary>
    private protected abstract double ArcStart { get; }
    /// <summary>
    /// The available clockwise sweep, in degrees, excluding any gap.
    /// </summary>
    private protected abstract double ArcSpan { get; }
    /// <summary>
    /// Whether the moving indicator wraps across the start of the track.
    /// </summary>
    private protected abstract bool WrapsIndeterminateTrack { get; }
    /// <summary>
    /// The fraction of the arc used when the segment length is unset.
    /// </summary>
    private protected abstract double DefaultIndeterminateArcRatio { get; }

    private IPen? _groovePen;
    private IPen? _indicatorPen;
    private IPen? _successPen;

    private (Rect Rect, double Start, double Span)? _indeterminateCenterlineKey;
    private Geometry? _indeterminateCenterline;
    private (RailGeometryKey Rail, int Start, int Count)? _indeterminateStepsKey;
    private Geometry? _indeterminateSteps;

    private ProgressPath? _progressRail;
    private ProgressPath? _progressTrack;
    private ProgressPath? _progressSuccess;
    private RailGeometryKey? _railGeometryKey;
    private Geometry? _railGeometry;
    private (RailGeometryKey Rail, double End)? _successGeometryKey;
    private Geometry? _successGeometry;
    private (RailGeometryKey Rail, double End)? _trackGeometryKey;
    private Geometry? _trackGeometry;
    private FullTextSizeKey? _fullTextSizeKey;
    private Size _fullTextSize;

    private readonly record struct RailGeometryKey(Rect Bounds, double Start, double Span, int Steps, double Gap);

    private readonly record struct FullTextSizeKey(string Format, double FontSize, FontFamily FontFamily);

    /// <summary>
    /// Whether the applied template supplied all three path parts <c>PART_ProgressRail</c>,
    /// <c>PART_ProgressTrack</c> and <c>PART_ProgressSuccess</c>, which then render the geometries in place of
    /// <see cref="AbstractProgressBar.RenderGroove" /> and
    /// <see cref="AbstractProgressBar.RenderIndicatorBar" />.
    /// </summary>
    private protected override bool HasTemplateProgressVisuals =>
        _progressRail is not null && _progressTrack is not null && _progressSuccess is not null;

    private protected AbstractCircleProgress()
    {
    }

    static AbstractCircleProgress()
    {
        AffectsRender<AbstractCircleProgress>(StepCountProperty, StepGapProperty);
    }

    /// <summary>
    /// Maps a circle diameter to its size type: Large from <see cref="LARGE_CIRCLE_SIZE" /> up, Middle from
    /// <see cref="MIDDLE_CIRCLE_SIZE" /> up, and Small below that.
    /// </summary>
    /// <remarks>
    /// Nothing calls this implementation: a circle progress takes its effective size type from the
    /// <see cref="SizeType" /> property, so it only satisfies the abstract member of the base class.
    /// </remarks>
    protected override SizeType CalculateEffectiveSizeType(double size)
    {
        var sizeType             = SizeType.Large;
        if (MathUtils.GreaterThanOrClose(size, LARGE_CIRCLE_SIZE))
        {
            sizeType = SizeType.Large;
        }
        else if (MathUtils.GreaterThanOrClose(size, MIDDLE_CIRCLE_SIZE))
        {
            sizeType = SizeType.Middle;
        }
        else
        {
            sizeType = SizeType.Small;
        }

        return sizeType;
    }

    private static double GetSizeTypeDefaultValue(SizeType sizeType)
    {
        return sizeType switch
        {
            SizeType.Large => LARGE_CIRCLE_SIZE,
            SizeType.Middle => MIDDLE_CIRCLE_SIZE,
            _ => SMALL_CIRCLE_SIZE
        };
    }

    /// <summary>
    /// Requests a square whose side is the circle size: <see cref="Layoutable.Width" /> or <see
    /// cref="Layoutable.Height" />, the smaller of the two when both are set, and otherwise the default diameter of the
    /// size type. The side never exceeds the smaller available dimension, and with stretch alignment it takes that
    /// dimension even when the circle would be smaller.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var diameter = Math.Min(availableSize.Width, availableSize.Height);
        var requested = CalculateCircleSize();
        var size = IsStretchAlignment() && double.IsFinite(diameter) ? diameter : Math.Min(requested, diameter);
        base.MeasureOverride(availableSize);
        return new Size(size, size);
    }

    private bool IsStretchAlignment()
    {
        return HorizontalAlignment == HorizontalAlignment.Stretch || VerticalAlignment == VerticalAlignment.Stretch;
    }

    private double CalculateCircleSize()
    {
        var width = double.IsNaN(Width) ? double.PositiveInfinity : Width;
        var height = double.IsNaN(Height) ? double.PositiveInfinity : Height;
        var diameter = Math.Min(width, height);
        return double.IsFinite(diameter) ? diameter : GetSizeTypeDefaultValue(EffectiveSizeType);
    }

    /// <inheritdoc />
    protected override bool CanPresentProgressInfo(ProgressInfoKind kind)
    {
        var diameter = CalculateCircleSize();
        if (Bounds.Width > 0 && Bounds.Height > 0)
        {
            diameter = Math.Min(diameter, Math.Min(Bounds.Width, Bounds.Height));
        }

        var innerSize = diameter - 2 * EffectiveStrokeThickness;
        if (kind != ProgressInfoKind.Percent)
        {
            return ExtraInfoIconSize <= innerSize;
        }

        var text = GetFullTextSize();
        return text.Width <= innerSize && text.Height <= innerSize;
    }

    // Every progress update checks whether the full text fits into the circle, so its size is cached by format
    // and font
    private Size GetFullTextSize()
    {
        var key = new FullTextSizeKey(ProgressTextFormat, FontSize, FontFamily);
        if (_fullTextSizeKey != key)
        {
            _fullTextSize    = TextUtils.CalculateTextSize(string.Format(ProgressTextFormat, 100), FontSize, FontFamily);
            _fullTextSizeKey = key;
        }

        return _fullTextSize;
    }

    /// <inheritdoc />
    protected override void NotifyPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.NotifyPropertyChanged(change);

        if (change.Property == UseExtraInfoSizeTokenResourcesProperty && ((ILogical)this).IsAttachedToLogicalTree)
        {
            UpdateExtraInfoSizeTokenSubscription();
        }

        if (this.IsAttachedToVisualTree())
        {
            if (change.Property == StrokeThicknessProperty ||
                change.Property == WidthProperty || change.Property == HeightProperty ||
                change.Property == CircleMinimumTextFontSizeProperty ||
                change.Property == CircleMinimumIconSizeProperty)
            {
                UpdateCircleMetrics();
            }
            else if (change.Property == FontSizeProperty || change.Property == FontFamilyProperty ||
                     change.Property == ExtraInfoIconSizeProperty || change.Property == BoundsProperty)
            {
                UpdateProgressInfo();
            }
        }

        if (change.Property == IsDrawingIndeterminateProperty && !IsDrawingIndeterminate)
        {
            SetAndRaise(IndeterminateDashArrayProperty, ref _indeterminateDashArray, null);
            SetAndRaise(IndeterminateDashOffsetProperty, ref _indeterminateDashOffset, 0d);
            SetAndRaise(IndeterminateArcOpacityProperty, ref _indeterminateArcOpacity, 1d);
        }

        if (change.Property == StepCountProperty || change.Property == StepGapProperty ||
            change.Property == StrokeLineCapProperty)
        {
            ShapeStrokeLineCap = IsStepMode ? PenLineCap.Flat : StrokeLineCap;
            RefreshTemplateProgressVisuals();
        }
        else if (change.Property == IsDrawingIndeterminateProperty || change.Property == EffectiveStrokeThicknessProperty ||
                 !IsDrawingIndeterminate && (change.Property == ValueProperty || change.Property == MinimumProperty ||
                                            change.Property == MaximumProperty || change.Property == SuccessThresholdProperty))
        {
            RefreshTemplateProgressVisuals();
        }
    }

    /// <summary>
    /// Calls the base implementation, then subscribes to the Tokens that bound the info sizes from below when
    /// <see cref="UseExtraInfoSizeTokenResources" /> is set and the derived type supplies
    /// <see cref="ExtraInfoSizeTokenResourceKeys" />.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        UpdateExtraInfoSizeTokenSubscription();
    }

    /// <summary>
    /// Disposes the Token subscription of the info sizes and resets the minimum sizes to zero, then calls the
    /// base implementation.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _circleMinimumTokens?.Dispose();
        _circleMinimumTokens = null;
        _circleMinimums = default;
        base.OnDetachedFromLogicalTree(e);
    }

    /// <summary>
    /// Calls the base implementation, then recalculates the info sizes from the subscribed Tokens when the Token
    /// subscription exists.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateCircleMetrics();
    }

    private void UpdateExtraInfoSizeTokenSubscription()
    {
        if (UseExtraInfoSizeTokenResources && ExtraInfoSizeTokenResourceKeys is { } keys)
        {
            if (_circleMinimumTokens is not null)
            {
                return;
            }

            _circleMinimumTokens = new OwnerTokenSet(this, 2, RefreshCircleMinimums);
            try
            {
                _circleMinimumTokens.SetResourceKey(0, keys.Text);
                _circleMinimumTokens.SetResourceKey(1, keys.Icon);
                RefreshCircleMinimums();
            }
            catch
            {
                _circleMinimumTokens.Dispose();
                _circleMinimumTokens = null;
                _circleMinimums = default;
                throw;
            }
        }
        else if (_circleMinimumTokens is not null)
        {
            _circleMinimumTokens.Dispose();
            _circleMinimumTokens = null;
            RefreshCircleMinimums();
        }
    }

    private void RefreshCircleMinimums()
    {
        var next = (ReadMinimum(_circleMinimumTokens?.GetValue(0), _circleMinimums.Text),
                    ReadMinimum(_circleMinimumTokens?.GetValue(1), _circleMinimums.Icon));
        if (_circleMinimums.Equals(next))
        {
            return;
        }

        _circleMinimums = next;
        if (this.IsAttachedToVisualTree())
        {
            SetupExtraInfoSize(CalculateCircleSize());
        }
    }

    private static double ReadMinimum(object? value, double previous)
    {
        if (value is double size)
        {
            return size;
        }
        if (ReferenceEquals(value, BindingOperations.DoNothing))
        {
            return previous;
        }

        // Match the original typed theme setters for numeric resources and invalid values.
        try
        {
            return value is IConvertible convertible ? convertible.ToDouble(CultureInfo.CurrentCulture) : 0;
        }
        catch (Exception error) when (error is FormatException or InvalidCastException or OverflowException)
        {
            return 0;
        }
    }

    private void SetupExtraInfoSize(double circleSize)
    {
        var textMinimum = IsSet(CircleMinimumTextFontSizeProperty) ? CircleMinimumTextFontSize : _circleMinimums.Text;
        var iconMinimum = IsSet(CircleMinimumIconSizeProperty) ? CircleMinimumIconSize : _circleMinimums.Icon;
        var fontSize = circleSize * 0.15 + 6;
        if (fontSize < textMinimum)
        {
            fontSize = textMinimum;
        }

        ExtraInfoFontSize = fontSize;
        ExtraInfoIconSize = Math.Max(circleSize / 4.5, iconMinimum);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        UpdateTemplateProgressVisuals(finalSize);
        return size;
    }

    /// <summary>
    /// Returns the largest square centered in <paramref name="controlRect" />. It bounds the circle.
    /// </summary>
    /// <param name="controlRect">
    /// The layout rectangle of the control.
    /// </param>
    protected override Rect GetProgressBarRect(Rect controlRect)
    {
        var size = controlRect.Size;
        var diameter = Math.Min(size.Width, size.Height);
        return new Rect(size).CenterRect(new Rect(new Size(diameter, diameter)));
    }

    /// <summary>
    /// Returns the square for the info elements in the center of the circle: the circle rectangle shrunk by the
    /// effective stroke thickness on each side.
    /// </summary>
    /// <param name="controlRect">
    /// The layout rectangle of the control.
    /// </param>
    protected override Rect GetExtraInfoRect(Rect controlRect)
    {
        return GetProgressBarRect(controlRect).Deflate(EffectiveStrokeThickness);
    }

    /// <summary>
    /// Sets <see cref="AbstractProgressBar.EffectiveStrokeThickness" /> for the current circle size. An
    /// <see cref="AbstractProgressBar.StrokeThickness" /> that is not <see langword="NaN" /> is used, raised to at least
    /// <see cref="CIRCLE_MIN_STROKE_THICKNESS" />; otherwise the default thickness is scaled in proportion to the
    /// circle size, with the same minimum.
    /// </summary>
    protected override void CalculateStrokeThickness()
    {
        CalculateStrokeThickness(CalculateCircleSize());
    }

    private void CalculateStrokeThickness(double circleSize)
    {
        var calculatedValue = MIDDLE_STROKE_THICKNESS / MIDDLE_CIRCLE_SIZE * circleSize;
        calculatedValue = Math.Max(calculatedValue, CIRCLE_MIN_STROKE_THICKNESS);
        if (!double.IsNaN(StrokeThickness))
        {
            calculatedValue = Math.Max(StrokeThickness, CIRCLE_MIN_STROKE_THICKNESS);
        }

        EffectiveStrokeThickness = calculatedValue;
    }

    /// <summary>
    /// Recalculates the stroke thickness and the sizes of the info text and icon for the current circle size. It
    /// replaces the base implementation, which only recalculates the stroke thickness.
    /// </summary>
    /// <remarks>
    /// The base class calls it when <see cref="AbstractProgressBar.EffectiveSizeType" /> changes while the control is
    /// attached to the visual tree, and once after the template is applied.
    /// </remarks>
    protected override void NotifyEffectSizeTypeChanged()
    {
        UpdateCircleMetrics();
    }

    private void UpdateCircleMetrics()
    {
        var circleSize = CalculateCircleSize();
        CalculateStrokeThickness(circleSize);
        SetupExtraInfoSize(circleSize);
        UpdateProgressInfo();
    }

    /// <inheritdoc />
    private protected override void ReleaseTemplateParts()
    {
        _progressRail = null;
        _progressTrack = null;
        _progressSuccess = null;
        base.ReleaseTemplateParts();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _progressRail = e.NameScope.Find<ProgressPath>(ProgressRailPart);
        _progressTrack = e.NameScope.Find<ProgressPath>(ProgressTrackPart);
        _progressSuccess = e.NameScope.Find<ProgressPath>(ProgressSuccessPart);
        ShapeStrokeLineCap = StepCount > 0 && StepGap > 0
            ? PenLineCap.Flat
            : StrokeLineCap;
        RefreshTemplateProgressVisuals();
    }

    /// <inheritdoc />
    protected override void RenderGroove(DrawingContext context)
    {
        PenUtils.TryModifyOrCreate(ref _groovePen, EffectiveRailBrush, EffectiveStrokeThickness, lineCap: ShapeStrokeLineCap);
        context.DrawGeometry(null, _groovePen, GetRailGeometry(GetCircleProgressPathRect(Bounds.Size)));
    }

    /// <inheritdoc />
    protected override void RenderIndicatorBar(DrawingContext context)
    {
        var bounds = GetCircleProgressPathRect(Bounds.Size);
        PenUtils.TryModifyOrCreate(ref _indicatorPen, EffectiveStrokeBrush, EffectiveStrokeThickness, lineCap: ShapeStrokeLineCap);
        if (IsDrawingIndeterminate)
        {
            DrawIndeterminateArc(context, _indicatorPen, bounds);
            return;
        }

        context.DrawGeometry(null, _indicatorPen, GetTrackGeometry(bounds));
        if (!double.IsNaN(SuccessThreshold))
        {
            PenUtils.TryModifyOrCreate(ref _successPen, EffectiveSuccessStrokeBrush, EffectiveStrokeThickness, lineCap: ShapeStrokeLineCap);
            context.DrawGeometry(null, _successPen, GetSuccessGeometry(bounds));
        }
    }

    private protected void RefreshTemplateProgressVisuals()
    {
        UpdateTemplateProgressVisuals(Bounds.Size);
    }

    private bool IsStepMode => StepCount > 0 && StepGap > 0;

    private RailGeometryKey CreateRailGeometryKey(Rect bounds) => new(bounds, ArcStart, ArcSpan, StepCount, StepGap);

    private Geometry GetRailGeometry(Rect bounds)
    {
        var key = CreateRailGeometryKey(bounds);
        if (_railGeometry is null || _railGeometryKey != key)
        {
            _railGeometry = BuildGeometry(bounds, IsStepMode ? StepCount : 1d);
            _railGeometryKey = key;
        }
        return _railGeometry;
    }

    // In step mode two consecutive values may occupy exactly the same steps.
    private double GetEnd(double ratio) => IsStepMode ? Math.Round(StepCount * ratio) : ratio;

    private Geometry GetSuccessGeometry(Rect bounds)
    {
        var end = GetEnd(SuccessRatio);
        var key = (CreateRailGeometryKey(bounds), end);
        if (_successGeometry is null || _successGeometryKey != key)
        {
            _successGeometry = BuildGeometry(bounds, end);
            _successGeometryKey = key;
        }
        return _successGeometry;
    }

    private Geometry GetTrackGeometry(Rect bounds)
    {
        var end = GetEnd(Percentage / 100d);
        var key = (CreateRailGeometryKey(bounds), end);
        if (_trackGeometry is null || _trackGeometryKey != key)
        {
            _trackGeometry = BuildGeometry(bounds, end);
            _trackGeometryKey = key;
        }
        return _trackGeometry;
    }

    private Geometry BuildGeometry(Rect bounds, double end) => IsStepMode
        ? BuildStepGeometry(bounds, 0, (int)end)
        : CommonShapeBuilder.BuildArc(bounds, ArcStart, ArcSpan * end);

    /// <inheritdoc />
    private protected override void RefreshIndeterminateVisual()
    {
        base.RefreshIndeterminateVisual();
        if (IsDrawingIndeterminate)
        {
            RefreshTemplateTrackVisual();
        }
    }

    /// <summary>
    /// Draws the active indeterminate arc when the template does not supply its drawing parts.
    /// </summary>
    /// <param name="context">
    /// The drawing context receiving the arc.
    /// </param>
    /// <param name="pen">
    /// The stroke used for the indicator.
    /// </param>
    /// <param name="grooveRect">
    /// The bounds of the arc's centerline.
    /// </param>
    private void DrawIndeterminateArc(DrawingContext context, IPen? pen, Rect grooveRect)
    {
        if (IsStepMode)
        {
            var geometry = GetIndeterminateStepGeometry(grooveRect);
            if (StepCount == 1)
            {
                using (context.PushOpacity(GetIndeterminatePulseOpacity()))
                {
                    context.DrawGeometry(null, pen, geometry);
                }
            }
            else
            {
                context.DrawGeometry(null, pen, geometry);
            }
            return;
        }

        if (GetIndeterminateArcGeometry(grooveRect) is { } arc)
        {
            context.DrawGeometry(null, pen, arc);
        }
    }

    private Geometry? GetIndeterminateArcGeometry(Rect grooveRect)
    {
        var ratio = ResolveIndeterminateSegmentRatio(DefaultIndeterminateArcRatio);
        var position = GetIndeterminatePosition(WrapsIndeterminateTrack);
        var start = WrapsIndeterminateTrack ? position : (1d + ratio) * position - ratio;
        var end = start + ratio;
        if (!WrapsIndeterminateTrack)
        {
            start = Math.Clamp(start, 0d, 1d);
            end = Math.Clamp(end, 0d, 1d);
        }
        return end > start && grooveRect.Width > 0d
            ? CommonShapeBuilder.BuildArc(grooveRect, ArcStart + ArcSpan * start,
                ArcSpan * (end - start))
            : null;
    }

    private Geometry GetIndeterminateStepGeometry(Rect grooveRect)
    {
        var (start, count) = GetIndeterminateStepRange(StepCount, DefaultIndeterminateArcRatio, WrapsIndeterminateTrack);
        var key = (CreateRailGeometryKey(grooveRect), start, count);
        if (_indeterminateSteps is not null && _indeterminateStepsKey == key)
        {
            return _indeterminateSteps;
        }

        _indeterminateSteps = BuildStepGeometry(grooveRect, start, count);
        _indeterminateStepsKey = key;
        return _indeterminateSteps;
    }

    private Geometry BuildStepGeometry(Rect grooveRect, int start, int count)
    {
        var geometry = new GeometryGroup();
        var stride = ArcSpan / StepCount;
        var sweep = stride - StepGap;
        if (sweep > 0d)
        {
            for (var offset = 0; offset < count; offset++)
            {
                var index = ((long)start + offset) % StepCount;
                geometry.Children.Add(CommonShapeBuilder.BuildArc(grooveRect, ArcStart + index * stride, sweep));
            }
        }
        return geometry;
    }

    private void UpdateIndeterminateTemplateTrack(ProgressPath track, Rect grooveRect)
    {
        if (IsStepMode)
        {
            SetAndRaise(IndeterminateDashArrayProperty, ref _indeterminateDashArray, null);
            SetAndRaise(IndeterminateDashOffsetProperty, ref _indeterminateDashOffset, 0d);
            SetAndRaise(IndeterminateArcOpacityProperty, ref _indeterminateArcOpacity,
                StepCount == 1 ? GetIndeterminatePulseOpacity() : 1d);
            var stepGeometry = GetIndeterminateStepGeometry(grooveRect);
            if (!ReferenceEquals(track.Data, stepGeometry))
            {
                track.Data = stepGeometry;
            }
            return;
        }

        SetAndRaise(IndeterminateArcOpacityProperty, ref _indeterminateArcOpacity, 1d);
        var strokeThickness = track.StrokeThickness;
        if (!(strokeThickness > 0d) || !(grooveRect.Width > 0d))
        {
            track.Data = null;
            return;
        }

        // A stable path with a moving dash window lets Shape invalidate rendering without measuring the arc on every tick.
        var ratio = ResolveIndeterminateSegmentRatio(DefaultIndeterminateArcRatio);
        var length = Math.PI * grooveRect.Width * ArcSpan / 360d / strokeThickness;
        var segment = ratio * length;
        var gap = WrapsIndeterminateTrack ? length - segment : length;
        if (_indeterminateDashArray is not { } current || current[0] != segment || current[1] != gap)
        {
            SetAndRaise(IndeterminateDashArrayProperty, ref _indeterminateDashArray, new AvaloniaList<double> { segment, gap });
        }
        var position = GetIndeterminatePosition(WrapsIndeterminateTrack);
        SetAndRaise(IndeterminateDashOffsetProperty, ref _indeterminateDashOffset,
            WrapsIndeterminateTrack ? -length * position : segment - (segment + gap) * position);
        // Templates that do not use the default dash bindings still get a moving arc through Path.Data.
        var geometry = ReferenceEquals(track.StrokeDashArray, _indeterminateDashArray) &&
                       track.StrokeDashOffset == _indeterminateDashOffset
            ? GetIndeterminateCenterline(grooveRect)
            : GetIndeterminateArcGeometry(grooveRect);
        if (!ReferenceEquals(track.Data, geometry))
        {
            track.Data = geometry;
        }
    }

    private Geometry GetIndeterminateCenterline(Rect grooveRect)
    {
        var key = (grooveRect, ArcStart, ArcSpan);
        if (_indeterminateCenterline is not null && _indeterminateCenterlineKey == key)
        {
            return _indeterminateCenterline;
        }

        var arc = new StreamGeometry();
        var radius = grooveRect.Width / 2d;
        var radiusSize = new Size(radius, radius);
        var center = grooveRect.Center;
        var start = ArcStart;
        var half = ArcSpan / 2d;
        // Two arcs also give a full circle an explicit start at the top.
        using (var path = arc.Open())
        {
            path.BeginFigure(GetArcPoint(center, radius, start), false);
            path.ArcTo(GetArcPoint(center, radius, start + half), radiusSize, 0d, false, SweepDirection.Clockwise);
            path.ArcTo(GetArcPoint(center, radius, start + 2d * half), radiusSize, 0d, false, SweepDirection.Clockwise);
            path.EndFigure(WrapsIndeterminateTrack);
        }
        _indeterminateCenterlineKey = key;
        _indeterminateCenterline = arc;
        return arc;
    }

    private static Point GetArcPoint(Point center, double radius, double degrees)
    {
        var radians = degrees * Math.PI / 180d;
        return new Point(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians));
    }

    private void RefreshTemplateTrackVisual()
    {
        var size = Bounds.Size;
        if (!HasTemplateProgressVisuals || size.Width <= 0 || size.Height <= 0)
        {
            return;
        }

        UpdateTemplateTrack(new Rect(default, GetCircleProgressPathRect(size).Size));
    }

    private void UpdateTemplateProgressVisuals(Size size)
    {
        if (!HasTemplateProgressVisuals || size.Width <= 0 || size.Height <= 0)
        {
            return;
        }

        var grooveRect = new Rect(default, GetCircleProgressPathRect(size).Size);
        _progressRail!.Data = GetRailGeometry(grooveRect);
        UpdateTemplateTrack(grooveRect);
        _progressSuccess!.IsVisible = !IsDrawingIndeterminate && !double.IsNaN(SuccessThreshold);
        _progressSuccess.Data = _progressSuccess.IsVisible
            ? GetSuccessGeometry(grooveRect)
            : null;
    }

    private void UpdateTemplateTrack(Rect grooveRect)
    {
        if (IsDrawingIndeterminate)
        {
            UpdateIndeterminateTemplateTrack(_progressTrack!, grooveRect);
        }
        else
        {
            _progressTrack!.Data = GetTrackGeometry(grooveRect);
        }
    }

}
