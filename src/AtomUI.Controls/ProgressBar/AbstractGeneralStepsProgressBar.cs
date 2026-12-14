using System.Collections.Specialized;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class for line progress bars that divide the bar into a fixed number of equal steps and fill whole
/// steps according to the value.
/// </summary>
/// <remarks>
/// A template that has a <c>StepsProgressPanel</c> named <c>ProgressBodyPart</c> owns the step visuals; then
/// <see cref="RenderGroove" /> and <see cref="RenderIndicatorBar" /> are not called. Without such a panel the
/// control draws the steps itself.
/// </remarks>
public abstract class AbstractGeneralStepsProgressBar : AbstractLineProgress
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="PercentPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<LinePercentAlignment> PercentPositionProperty =
        AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, LinePercentAlignment>(nameof(PercentPosition),
            LinePercentAlignment.End);

    /// <summary>
    /// Identifies the <see cref="StepsStrokeBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<IBrush>?> StepsStrokeBrushProperty =
        AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, IReadOnlyList<IBrush>?>(nameof(StepsStrokeBrush));

    /// <summary>
    /// Identifies the <see cref="Steps" /> property.
    /// </summary>
    public static readonly StyledProperty<int> StepsProperty =
        AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, int>(nameof(Steps), 1, coerce: (o, v) => Math.Max(v, 1));

    /// <summary>
    /// Identifies the <see cref="ChunkWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ChunkWidthProperty =
        AvaloniaProperty.Register<AbstractGeneralStepsProgressBar, double>(nameof(ChunkWidth), double.NaN,
            coerce: (o, v) => Math.Max(v, 1));

    /// <summary>
    /// Where the progress info sits relative to the step row: before it, after it, or centered below a horizontal
    /// row and beside a vertical one.
    /// </summary>
    /// <remarks>
    /// Takes effect only while progress info is presented. It is read when the control measures, when it computes
    /// the rectangles of the step row and of the info area, and when the panel arranges its children.
    /// The property of the same name on <see cref="AbstractGeneralProgressBar" /> has another type: this one
    /// takes a <see cref="LinePercentAlignment" />.
    /// </remarks>
    public LinePercentAlignment PercentPosition
    {
        get => GetValue(PercentPositionProperty);
        set => SetValue(PercentPositionProperty, value);
    }

    /// <summary>
    /// Brushes of the filled steps, one per step counted from the start of the bar.
    /// </summary>
    /// <remarks>
    /// Collections implementing <see cref="INotifyCollectionChanged" /> also update in place.
    /// A success brush takes precedence within the completed success segment.
    /// A filled step whose index is outside the list, and every filled step while the list is
    /// <see langword="null" />, uses <see cref="AbstractProgressBar.StrokeBrush" />.
    /// </remarks>
    public IReadOnlyList<IBrush>? StepsStrokeBrush
    {
        get => GetValue(StepsStrokeBrushProperty);
        set => SetValue(StepsStrokeBrushProperty, value);
    }

    /// <summary>
    /// Number of equal steps the bar is divided into. Values below 1 are coerced to 1.
    /// </summary>
    /// <remarks>
    /// The filled step count is this value times <see cref="AbstractProgressBar.Percentage" /> divided by 100, rounded.
    /// </remarks>
    public int Steps
    {
        get => GetValue(StepsProperty);
        set => SetValue(StepsProperty, value);
    }

    /// <summary>
    /// Length of one step along the bar, in DIPs.
    /// </summary>
    /// <remarks>
    /// <see cref="double.NaN" /> (the default) selects the preset of the effective size type: 14, 6 or 2 for the
    /// large, middle or small size type. Values below 1 are coerced to 1.
    /// The result is never smaller than the minimum step length a derived control supplies through
    /// <see cref="SetResourceStepSize" />.
    /// </remarks>
    public double ChunkWidth
    {
        get => GetValue(ChunkWidthProperty);
        set => SetValue(ChunkWidthProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal double ChunkSpace => _resourceStepSize.Gap;

    private protected bool SetResourceStepSize(double gap, double minimumWidth)
    {
        var previous = _resourceStepSize;
        _resourceStepSize = (gap, minimumWidth);
        return _resourceStepSize != previous;
    }

    internal (int Start, int Count) GetDisplayedStepRange()
    {
        return IsDrawingIndeterminate
            ? GetIndeterminateStepRange(Steps, DefaultIndeterminateSegmentRatio)
            : (0, (int)Math.Round(Steps * Percentage / 100));
    }

    internal double GetChunkWidth()
    {
        var length = double.IsNaN(ChunkWidth) ? EffectiveSizeType switch
        {
            SizeType.Large => LARGE_CHUNK_WIDTH,
            SizeType.Middle => MIDDLE_CHUNK_WIDTH,
            _ => SMALL_CHUNK_WIDTH
        } : ChunkWidth;
        return Math.Max(length, _resourceStepSize.MinimumWidth);
    }

    internal Rect GetStepsProgressBarRect(Size size)
    {
        return GetProgressBarRect(new Rect(default, size));
    }

    internal Rect GetStepsProgressIndicatorRect(Size size)
    {
        return GetExtraInfoRect(new Rect(default, size));
    }

    internal IBrush? GetStepBrush(int index)
    {
        if (!IsDrawingIndeterminate && !double.IsNaN(SuccessThreshold) &&
            index < Math.Round(Steps * SuccessRatio) && SuccessStrokeBrush is { } success)
        {
            return success;
        }

        if (StepsStrokeBrush is not null && index >= 0 && index < StepsStrokeBrush.Count)
        {
            return StepsStrokeBrush[index];
        }

        return StrokeBrush;
    }

    #endregion

    private const double DefaultIndeterminateSegmentRatio = 0.20d;

    /// <inheritdoc />
    private protected override TimeSpan IndeterminateCycleDuration => TimeSpan.FromMilliseconds(1800);

    /// <summary>
    /// Length of one step, in DIPs, when <see cref="ChunkWidth" /> is <see cref="double.NaN" /> and the effective
    /// size type is <see cref="SizeType.Large" />.
    /// </summary>
    protected const double LARGE_CHUNK_WIDTH = 14;
    /// <summary>
    /// Length of one step, in DIPs, when <see cref="ChunkWidth" /> is <see cref="double.NaN" /> and the effective
    /// size type is <see cref="SizeType.Middle" />.
    /// </summary>
    protected const double MIDDLE_CHUNK_WIDTH = 6;
    /// <summary>
    /// Length of one step, in DIPs, when <see cref="ChunkWidth" /> is <see cref="double.NaN" /> and the effective
    /// size type is <see cref="SizeType.Small" />.
    /// </summary>
    protected const double SMALL_CHUNK_WIDTH = 2;
    /// <summary>
    /// Gap between adjacent steps, in DIPs, used until a derived control supplies another gap through
    /// <see cref="SetResourceStepSize" />.
    /// </summary>
    protected const double DEFAULT_CHUNK_SPACE = 2;

    private (double Gap, double MinimumWidth) _resourceStepSize = (DEFAULT_CHUNK_SPACE, 0);

    private StepsProgressPanel? _progressBody;

    /// <summary>
    /// Whether the applied template supplied the <c>PART_ProgressBody</c> panel, which then draws the steps
    /// of the bar itself.
    /// </summary>
    private protected override bool HasTemplateProgressVisuals => _progressBody is not null;

    static AbstractGeneralStepsProgressBar()
    {
        AffectsMeasure<AbstractGeneralStepsProgressBar>(StepsProperty, ChunkWidthProperty, EffectiveStrokeThicknessProperty, PercentPositionProperty);
        AffectsRender<AbstractGeneralStepsProgressBar>(StepsStrokeBrushProperty, StepsProperty, ChunkWidthProperty);
    }

    /// <inheritdoc />
    private protected override void ReleaseTemplateParts()
    {
        _progressBody = null;
        base.ReleaseTemplateParts();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (StepsStrokeBrush is INotifyCollectionChanged brushes)
        {
            brushes.CollectionChanged += HandleBrushesChanged;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (StepsStrokeBrush is INotifyCollectionChanged brushes)
        {
            brushes.CollectionChanged -= HandleBrushesChanged;
        }
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleBrushesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_progressBody is not null)
        {
            _progressBody.UpdateTrackBrushes();
        }
        else
        {
            InvalidateVisual();
        }
    }

    /// <summary>
    /// Stores the step row rectangle computed from the control bounds as the groove for
    /// <see cref="RenderIndicatorBar" />, and fills one rectangle per step with <c>GrooveBrush</c>.
    /// </summary>
    /// <remarks>
    /// The base class calls it from <c>Render</c> only when the template has no step panel.
    /// </remarks>
    protected override void RenderGroove(DrawingContext context)
    {
        _grooveRect = GetProgressBarRect(new Rect(new Point(0, 0), Bounds.Size));

        if (Orientation == Orientation.Horizontal)
        {
            var chunkWidth  = GetChunkWidth();
            var chunkHeight = EffectiveStrokeThickness;
            var offsetX     = _grooveRect.X;
            var offsetY     = _grooveRect.Y;
            for (var i = 0; i < Steps; ++i)
            {
                var chunkRect = new Rect(offsetX, offsetY, chunkWidth, chunkHeight);
                context.FillRectangle(GrooveBrush!, chunkRect);
                offsetX += chunkWidth + ChunkSpace;
            }
        }
        else
        {
            var chunkWidth  = EffectiveStrokeThickness;
            var chunkHeight = GetChunkWidth();
            var offsetX     = _grooveRect.X;
            var offsetY     = _grooveRect.Y;
            for (var i = 0; i < Steps; ++i)
            {
                var chunkRect = new Rect(offsetX, offsetY, chunkWidth, chunkHeight);
                context.FillRectangle(GrooveBrush!, chunkRect);
                offsetY += chunkHeight + ChunkSpace;
            }
        }
    }

    /// <summary>
    /// Paints the steps selected by the current progress value or indeterminate phase on the row stored by
    /// <see cref="RenderGroove" />. Each step takes its brush from <see cref="StepsStrokeBrush" /> or falls back to
    /// <see cref="AbstractProgressBar.StrokeBrush" />.
    /// </summary>
    /// <remarks>
    /// The base class calls it from <c>Render</c> only when the template has no step panel.
    /// </remarks>
    protected override void RenderIndicatorBar(DrawingContext context)
    {
        var (start, count) = GetDisplayedStepRange();
        if (IsDrawingIndeterminate && Steps == 1)
        {
            using (context.PushOpacity(GetIndeterminatePulseOpacity()))
            {
                RenderStepRange(context, start, count);
            }
        }
        else
        {
            RenderStepRange(context, start, count);
        }
    }

    private void RenderStepRange(DrawingContext context, int start, int count)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        var chunkWidth = GetChunkWidth();
        var chunkHeight = EffectiveStrokeThickness;
        var stride = chunkWidth + ChunkSpace;
        var end = start + count;
        for (var index = start; index < end; index++)
        {
            var offset = index * stride;
            var rect = horizontal
                ? new Rect(_grooveRect.X + offset, _grooveRect.Y, chunkWidth, chunkHeight)
                : new Rect(_grooveRect.X, _grooveRect.Y + offset, chunkHeight, chunkWidth);
            if (GetStepBrush(index) is { } brush)
            {
                context.FillRectangle(brush, rect);
            }
        }
    }

    /// <inheritdoc />
    private protected override void RefreshIndeterminateVisual()
    {
        base.RefreshIndeterminateVisual();
        _progressBody?.RefreshTrackRange();
    }

    /// <inheritdoc />
    protected override void CalculateStrokeThickness()
    {
        EffectiveStrokeThickness = double.IsNaN(IndicatorThickness)
            ? QueryLineStrokeThickness(SizeType.Large)
            : Math.Max(1, IndicatorThickness);
    }

    /// <summary>
    /// Applies the template, then takes the <c>StepsProgressPanel</c> named <c>ProgressBodyPart</c>, when the
    /// template has one, and makes its tracks match <see cref="Steps" />.
    /// </summary>
    /// <remarks>
    /// Call the base member from an override; it resolves the panel.
    /// </remarks>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _progressBody = e.NameScope.Find<StepsProgressPanel>(ProgressBodyPart);
        _progressBody?.SynchronizeTracks();
    }

    /// <summary>
    /// Recomputes the fallback minimum bar extent after the base member handled a change of the custom progress
    /// info content.
    /// </summary>
    /// <remarks>
    /// The base class calls it when custom progress info content is set or cleared. Call the base member first.
    /// </remarks>
    protected override void NotifyProgressInfoContentChanged()
    {
        base.NotifyProgressInfoContentChanged();
        CalculateMinBarThickness();
    }

    /// <summary>
    /// Calls the base member, then recomputes the fallback minimum bar extent when the size of the info area
    /// changed.
    /// </summary>
    private protected override void RefreshProgressInfoContentSize()
    {
        var previous = _extraInfoSize;
        base.RefreshProgressInfoContentSize();
        if (previous != _extraInfoSize)
        {
            CalculateMinBarThickness();
            InvalidateMeasure();
            _progressBody?.InvalidateArrange();
        }
    }

    // Runtime text geometry is a theme-level fallback (projected to MinWidth / MinHeight by the control theme), not a
    // replacement for the caller's constraints.
    private void CalculateMinBarThickness()
    {
        var thickness     = 0d;
        var extraInfoSize = CalculateExtraInfoSize(FontSize);
        if (Orientation == Orientation.Horizontal)
        {
            thickness += CalculateInfoLineHeight(extraInfoSize, FontSize, false);
            FallbackMinHeight = thickness;
            FallbackMinWidth  = 0d;
        }
        else
        {
            thickness += extraInfoSize.Width;
            FallbackMinWidth  = thickness;
            FallbackMinHeight = 0d;
        }
    }

    /// <summary>
    /// Recomputes, for the current orientation, the thresholds that <see cref="CalculateEffectiveSizeType" />
    /// compares the bar extent against: for each size type the larger of its line stroke thickness preset and the
    /// extent the progress info needs across the bar.
    /// </summary>
    /// <remarks>
    /// Explicit dimensions request these thresholds on demand.
    /// </remarks>
    protected void CalculateSizeTypeThresholdValue()
    {
        // The preset font sizes come from the control's effective Tokens through the token-query contract.
        var fontSize   = QueryPresetFontSize(small: false);
        var fontSizeSM = QueryPresetFontSize(small: true);
        var defaultExtraInfoSize = CalculateExtraInfoSize(fontSize);
        var smallExtraInfoSize   = CalculateExtraInfoSize(fontSizeSM);
        if (Orientation == Orientation.Horizontal)
        {
            _largeSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Large), defaultExtraInfoSize.Height));
            _middleSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Middle), defaultExtraInfoSize.Height));
            _smallSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Small), smallExtraInfoSize.Height));
        }
        else
        {
            _largeSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Large), defaultExtraInfoSize.Width));
            _middleSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Middle), defaultExtraInfoSize.Width));
            _smallSizeTypeThresholdValue = new SizeTypeThresholdValue(
                Math.Max(QueryLineStrokeThickness(SizeType.Small), smallExtraInfoSize.Width));
        }

        _sizeTypeThresholdValuesInitialized = true;
    }

    /// <summary>
    /// Maps the extent of the control across the bar to a size type.
    /// </summary>
    /// <param name="size">
    /// The height of a horizontal control or the width of a vertical one.
    /// </param>
    /// <returns>
    /// <see cref="SizeType.Large" /> from the large threshold upward, <see cref="SizeType.Middle" /> from the middle
    /// threshold upward, otherwise <see cref="SizeType.Small" />.
    /// </returns>
    /// <remarks>
    /// The thresholds come from <see cref="CalculateSizeTypeThresholdValue" />.
    /// </remarks>
    protected override SizeType CalculateEffectiveSizeType(double size)
    {
        if (!_sizeTypeThresholdValuesInitialized)
        {
            CalculateSizeTypeThresholdValue();
        }

        var largeThresholdValue  = _largeSizeTypeThresholdValue;
        var middleThresholdValue = _middleSizeTypeThresholdValue;
        var sizeType             = SizeType.Middle;
        if (MathUtils.GreaterThanOrClose(size, largeThresholdValue.NormalStateValue))
        {
            sizeType = SizeType.Large;
        }
        else if (MathUtils.GreaterThanOrClose(size, middleThresholdValue.NormalStateValue))
        {
            sizeType = SizeType.Middle;
        }
        else
        {
            sizeType = SizeType.Small;
        }

        return sizeType;
    }

    /// <summary>
    /// Recomputes the fallback minimum bar extent and invalidates the layout of the step panel after the base member
    /// handled the size type change, because the preset step length depends on the size type.
    /// </summary>
    /// <remarks>
    /// The base class calls it after the template is applied and whenever the effective size type changes while the
    /// control is attached. Call the base member from an override.
    /// </remarks>
    protected override void NotifyEffectSizeTypeChanged()
    {
        base.NotifyEffectSizeTypeChanged();
        CalculateMinBarThickness();
        _progressBody?.InvalidateMeasure();
        _progressBody?.InvalidateArrange();
    }

    /// <summary>
    /// Recomputes the fallback minimum bar extent for the new orientation after the base member handled the change.
    /// </summary>
    /// <remarks>
    /// The base class calls it after the template is applied and whenever the orientation changes. Call the base
    /// member from an override.
    /// </remarks>
    protected override void NotifyOrientationChanged()
    {
        base.NotifyOrientationChanged();
        CalculateMinBarThickness();
    }

    /// <summary>
    /// Invalidates the cached size thresholds, updates the minimum bar size and requests step panel layout.
    /// </summary>
    private protected override void NotifyLineMetricsChanged()
    {
        base.NotifyLineMetricsChanged();
        _sizeTypeThresholdValuesInitialized = false;
        CalculateMinBarThickness();
        _progressBody?.InvalidateMeasure();
        _progressBody?.InvalidateArrange();
    }

    /// <inheritdoc />
    protected override void NotifyPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.NotifyPropertyChanged(change);
        if (change.Property == IndicatorThicknessProperty)
        {
            CalculateStrokeThickness();
        }
        else if (change.Property == StepsStrokeBrushProperty && this.IsAttachedToVisualTree())
        {
            if (change.OldValue is INotifyCollectionChanged oldBrushes)
            {
                oldBrushes.CollectionChanged -= HandleBrushesChanged;
            }
            if (StepsStrokeBrush is INotifyCollectionChanged newBrushes)
            {
                newBrushes.CollectionChanged += HandleBrushesChanged;
            }
        }
    }

    /// <summary>
    /// Returns the size the step row needs along the bar (<see cref="Steps" /> step lengths and the gaps between
    /// them), enlarged by the progress info when it is visible.
    /// </summary>
    /// <remarks>
    /// The extent across the bar is raised to <c>MinHeight</c> for a horizontal control and to <c>MinWidth</c> for a
    /// vertical one. The row is not stretched to the available size.
    /// </remarks>
    protected override Size MeasureOverride(Size availableSize)
    {
        base.MeasureOverride(availableSize);
        double targetWidth  = 0;
        double targetHeight = 0;

        if (Orientation == Orientation.Horizontal)
        {
            var chunkWidth  = GetChunkWidth();
            var chunkHeight = EffectiveStrokeThickness;
            targetWidth = chunkWidth * Steps + ChunkSpace * (Steps - 1);
            if (IsProgressInfoPresented)
            {
                if (PercentPosition == LinePercentAlignment.Center)
                {
                    chunkHeight += _extraInfoSize.Height + LineExtraInfoMargin;
                }
                else
                {
                    targetWidth += _extraInfoSize.Width + LineExtraInfoMargin;
                }
            }

            targetHeight = Math.Max(chunkHeight, MinHeight);
        }
        else
        {
            var chunkWidth  = EffectiveStrokeThickness;
            var chunkHeight = GetChunkWidth();
            targetHeight = chunkHeight * Steps + ChunkSpace * (Steps - 1);
            if (IsProgressInfoPresented)
            {
                if (PercentPosition == LinePercentAlignment.Center)
                {
                    chunkWidth += _extraInfoSize.Width + LineExtraInfoMargin;
                }
                else
                {
                    targetHeight += _extraInfoSize.Height + LineExtraInfoMargin;
                }
            }

            targetWidth = Math.Max(chunkWidth, MinWidth);
        }

        return new Size(targetWidth, targetHeight);
    }

    /// <inheritdoc />
    protected override Rect GetProgressBarRect(Rect controlRect) => GetTrackBounds(controlRect, PercentPosition);

    /// <inheritdoc />
    protected override Rect GetExtraInfoRect(Rect controlRect) => GetOuterInfoBounds(controlRect, PercentPosition);
}
