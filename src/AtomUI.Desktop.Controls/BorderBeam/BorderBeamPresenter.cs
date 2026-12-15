using System.Collections.Specialized;
using AtomUI.Animations;
using AtomUI.Controls.Utils;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal sealed class BorderBeamPresenter : Control
{
    #region 内部属性定义

    internal static readonly StyledProperty<Color?> ColorProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, Color?>(nameof(Color));

    internal static readonly StyledProperty<AvaloniaList<BorderBeamColorStop>?> ColorStopsProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, AvaloniaList<BorderBeamColorStop>?>(nameof(ColorStops));

    internal static readonly StyledProperty<Thickness?> OutsetProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, Thickness?>(nameof(Outset));

    internal static readonly StyledProperty<BorderBeamGeometry> BorderBeamGeometryProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, BorderBeamGeometry>(nameof(BorderBeamGeometry));

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, bool>(nameof(IsMotionEnabled), true);

    internal static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, TimeSpan>(nameof(Duration), TimeSpan.FromSeconds(6));

    internal static readonly StyledProperty<double> BeamSizeProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, double>(nameof(BeamSize), 100d);

    internal static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, int>(nameof(Count), 1);

    internal static readonly StyledProperty<BorderBeamPaint> PaintProperty =
        AvaloniaProperty.Register<BorderBeamPresenter, BorderBeamPaint>(nameof(Paint), BorderBeamPaint.Default);

    internal static readonly DirectProperty<BorderBeamPresenter, double> ProgressProperty =
        AvaloniaProperty.RegisterDirect<BorderBeamPresenter, double>(
            nameof(Progress),
            o => o.Progress,
            (o, v) => o.Progress = v);

    internal Color? Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    internal AvaloniaList<BorderBeamColorStop>? ColorStops
    {
        get => GetValue(ColorStopsProperty);
        set => SetValue(ColorStopsProperty, value);
    }

    internal Thickness? Outset
    {
        get => GetValue(OutsetProperty);
        set => SetValue(OutsetProperty, value);
    }

    internal BorderBeamGeometry BorderBeamGeometry
    {
        get => GetValue(BorderBeamGeometryProperty);
        set => SetValue(BorderBeamGeometryProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    internal double BeamSize
    {
        get => GetValue(BeamSizeProperty);
        set => SetValue(BeamSizeProperty, value);
    }

    internal int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    internal BorderBeamPaint Paint
    {
        get => GetValue(PaintProperty);
        set => SetValue(PaintProperty, value);
    }

    private double _progress;

    internal double Progress
    {
        get => _progress;
        set => SetAndRaise(ProgressProperty, ref _progress, BorderBeamPathSampler.NormalizeProgress(value));
    }

    #endregion

    private Animation? _animation;
    private IDisposable? _animationSubscription;
    private Geometry? _borderGeometryCache;
    private (Rect Bounds, Thickness BorderThickness, CornerRadius Radius)? _geometryCacheKey;
    private BorderBeamPathMetrics _pathMetricsCache;
    private (Rect Bounds, double BeamSize)? _metricsCacheKey;
    private ImmutableLinearGradientBrush? _beamBrushCache;
    private Rect? _effectiveViewport;
    private AvaloniaList<BorderBeamColorStop>? _subscribedColorStops;
    private Dictionary<BorderBeamColorStop, (int Count, IDisposable Host)>? _stopAttachments;

    static BorderBeamPresenter()
    {
        AffectsRender<BorderBeamPresenter>(
            ColorProperty,
            ColorStopsProperty,
            OutsetProperty,
            BorderBeamGeometryProperty,
            IsMotionEnabledProperty,
            BeamSizeProperty,
            CountProperty,
            PaintProperty,
            ProgressProperty,
            UseLayoutRoundingProperty);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _effectiveViewport = null;
        EffectiveViewportChanged += HandleEffectiveViewportChanged;
        ConfigureColorStopsSubscription(ColorStops);
        _beamBrushCache = null;
        UpdateAnimationState();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EffectiveViewportChanged -= HandleEffectiveViewportChanged;
        _effectiveViewport = null;
        StopAnimation();
        ConfigureColorStopsSubscription(null);
        _beamBrushCache = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        InvalidateVisual();
        UpdateAnimationState();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ColorStopsProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                ConfigureColorStopsSubscription(ColorStops);
            }
            _beamBrushCache = null;
        }
        else if (change.Property == ColorProperty || change.Property == BeamSizeProperty)
        {
            _beamBrushCache = null;
        }
        else if (change.Property == PaintProperty)
        {
            var previous = change.GetOldValue<BorderBeamPaint>();
            var current  = change.GetNewValue<BorderBeamPaint>();
            if (!Equals(previous.StartColor, current.StartColor) ||
                !Equals(previous.EndColor, current.EndColor) ||
                !previous.MaxVisibleStopPercent.Equals(current.MaxVisibleStopPercent))
            {
                _beamBrushCache = null;
            }
        }
        else if (change.Property == DurationProperty)
        {
            // PlayLoop captures the duration. Other inputs can change without losing the current phase.
            StopAnimation();
        }
        else if (change.Property != IsMotionEnabledProperty &&
                 change.Property != IsVisibleProperty &&
                 change.Property != BorderBeamGeometryProperty &&
                 change.Property != OutsetProperty &&
                 change.Property != UseLayoutRoundingProperty)
        {
            return;
        }

        UpdateAnimationState();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (!TryGetRenderBounds(out var renderBounds, out var borderThickness))
        {
            return;
        }

        var radius = BorderBeamGeometry.CornerRadius;
        var geometryKey = (renderBounds, borderThickness, radius);
        if (_geometryCacheKey != geometryKey)
        {
            _borderGeometryCache = CreateBorderGeometry(renderBounds, borderThickness, radius);
            _geometryCacheKey    = geometryKey;
        }

        var beamSize = BeamSize;
        var metricsKey = (renderBounds, beamSize);
        if (_metricsCacheKey != metricsKey)
        {
            _pathMetricsCache = BorderBeamPathSampler.CreateMetrics(renderBounds, beamSize);
            _metricsCacheKey  = metricsKey;
        }

        var beamBrush = _beamBrushCache ??= CreateBeamBrush();
        var beamBounds = CreateBeamBounds(renderBounds, beamSize);
        var count = Math.Max(1, Count);
        var progress = Progress;
        using var opacityState = context.PushOpacity(Math.Min(Paint.Opacity, 1d));
        using var clipState    = context.PushGeometryClip(_borderGeometryCache!);
        for (var index = 0; index < count; ++index)
        {
            var phase = progress + index / (double)count;
            var point = BorderBeamPathSampler.GetPointAtProgress(_pathMetricsCache, phase);
            var transform = BorderBeamPathSampler.CreateBeamTransform(point, beamSize);
            using var transformState = context.PushTransform(transform);
            context.DrawRectangle(beamBrush, null, beamBounds);
        }
    }

    private void UpdateAnimationState()
    {
        if (!ShouldRunAnimation())
        {
            StopAnimation();
            return;
        }

        if (_animationSubscription is not null)
        {
            return;
        }

        _animation ??= new Animation
        {
            Duration = Duration,
            Easing   = new LinearEasing(),
            Children =
            {
                new KeyFrame
                {
                    Cue     = new Cue(0d),
                    Setters = { new Setter(ProgressProperty, 0d) }
                },
                new KeyFrame
                {
                    Cue     = new Cue(1d),
                    Setters = { new Setter(ProgressProperty, 1d) }
                }
            }
        };
        _animation.Duration = Duration;

        // Running depends on the actual visible viewport and a runtime duration
        // snapshot, which ControlTheme cannot express without duplicate state.
        var subscription = _animation.PlayLoop(this, ProgressProperty);
        if (ShouldRunAnimation() && _animationSubscription is null)
        {
            _animationSubscription = subscription;
        }
        else
        {
            subscription.Dispose();
        }
    }

    private void StopAnimation()
    {
        var subscription = _animationSubscription;
        _animationSubscription = null;
        subscription?.Dispose();
    }

    private void HandleEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
    {
        _effectiveViewport = e.EffectiveViewport;
        UpdateAnimationState();
    }

    private bool ShouldRunAnimation()
    {
        // PlayLoop already pauses for hidden visual ancestors. The viewport additionally excludes
        // controls that are still visible in the tree but have scrolled out of view.
        return IsVisible &&
               Duration > TimeSpan.Zero &&
               _effectiveViewport is { } viewport &&
               this.IsAttachedToVisualTree() &&
               TryGetRenderBounds(out var bounds, out _) &&
               viewport.Intersects(bounds) &&
               HasVisibleColor();
    }

    private bool HasVisibleColor()
    {
        if (ColorStops is { Count: > 0 } stops)
        {
            for (var index = 0; index < stops.Count; ++index)
            {
                if (stops[index].Color.A != 0)
                {
                    return true;
                }
            }
            return false;
        }

        if (Color is { } color)
        {
            return color.A != 0;
        }

        return ResolveDefaultColor(Paint.StartColor, Colors.Transparent).A != 0 ||
               ResolveDefaultColor(Paint.EndColor, Colors.Transparent).A != 0;
    }

    private bool TryGetRenderBounds(out Rect bounds, out Thickness thickness)
    {
        bounds = new Rect(Bounds.Size);
        thickness = BorderUtils.BuildRenderScaleAwareThickness(this, BorderBeamGeometry.BorderThickness);
        if (!IsMotionEnabled || !(BeamSize > 0) || !double.IsFinite(BeamSize) || !(Paint.Opacity > 0) ||
            bounds.Width <= 0 || bounds.Height <= 0 || !HasVisibleBorder(thickness))
        {
            return false;
        }

        if (Outset is { } outset)
        {
            bounds = bounds.Inflate(BorderUtils.BuildRenderScaleAwareThickness(this, outset));
        }
        return bounds.Width > 0 && bounds.Height > 0;
    }

    private static Geometry CreateBorderGeometry(Rect bounds, Thickness borderThickness, CornerRadius cornerRadius)
    {
        var outer = CreateRoundedRectGeometry(bounds, borderThickness, cornerRadius, BackgroundSizing.OuterBorderEdge);
        var innerBounds = bounds.Deflate(borderThickness);
        if (innerBounds.Width <= 0 || innerBounds.Height <= 0)
        {
            return outer;
        }

        var inner = CreateRoundedRectGeometry(bounds, borderThickness, cornerRadius, BackgroundSizing.InnerBorderEdge);
        return new CombinedGeometry(GeometryCombineMode.Exclude, outer, inner);
    }

    private static Geometry CreateRoundedRectGeometry(
        Rect bounds,
        Thickness borderThickness,
        CornerRadius cornerRadius,
        BackgroundSizing backgroundSizing)
    {
        var keypoints = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            bounds,
            borderThickness,
            cornerRadius,
            backgroundSizing);

        var geometry = new StreamGeometry();
        using var ctx = geometry.Open();
        RoundRectGeometryBuilder.DrawRoundedCornersRectangle(ctx, ref keypoints);
        return geometry;
    }

    private ImmutableLinearGradientBrush CreateBeamBrush()
    {
        var halfSize = BeamSize / 2d;
        var paint = Paint;
        var start = Color ?? ResolveDefaultColor(paint.StartColor, Colors.Transparent);
        var end   = Color ?? ResolveDefaultColor(paint.EndColor, start);
        return new ImmutableLinearGradientBrush(
            BorderBeamColorStops.Normalize(ColorStops, start, end, paint.MaxVisibleStopPercent),
            startPoint: new RelativePoint(BeamSize, halfSize, RelativeUnit.Absolute),
            endPoint: new RelativePoint(0d, halfSize, RelativeUnit.Absolute));
    }

    private static Rect CreateBeamBounds(Rect renderBounds, double beamSize)
    {
        // Limit the cross-axis footprint on compact hosts without shortening the gradient.
        var center = beamSize / 2d;
        var halfWidth = Math.Min(center, Math.Min(renderBounds.Width, renderBounds.Height) / Math.Sqrt(2d));
        return new Rect(0d, center - halfWidth, beamSize, halfWidth * 2d);
    }

    private static bool HasVisibleBorder(Thickness thickness)
    {
        return thickness.Left > 0 ||
               thickness.Top > 0 ||
               thickness.Right > 0 ||
               thickness.Bottom > 0;
    }

    private static Color ResolveDefaultColor(IBrush? brush, Color fallback)
    {
        return brush is ISolidColorBrush solidColorBrush
            ? solidColorBrush.Color
            : fallback;
    }

    private void ConfigureColorStopsSubscription(AvaloniaList<BorderBeamColorStop>? colorStops)
    {
        if (ReferenceEquals(_subscribedColorStops, colorStops))
        {
            return;
        }

        if (_subscribedColorStops is not null)
        {
            _subscribedColorStops.CollectionChanged -= HandleColorStopsChanged;
        }

        ReleaseColorStops();
        _subscribedColorStops = colorStops;
        if (colorStops is not null)
        {
            colorStops.CollectionChanged += HandleColorStopsChanged;
            foreach (var stop in colorStops)
            {
                AttachColorStop(stop);
            }
        }
    }

    private void AttachColorStop(BorderBeamColorStop stop)
    {
        _stopAttachments ??= new(ReferenceEqualityComparer.Instance);
        if (_stopAttachments.TryGetValue(stop, out var attachment))
        {
            _stopAttachments[stop] = (attachment.Count + 1, attachment.Host);
            return;
        }

        // The presenter owns the active list and its resource scope, including re-templating.
        _stopAttachments.Add(stop, (1, stop.AttachResourceHost(this)));
        stop.PropertyChanged += HandleColorStopPropertyChanged;
    }

    private void DetachColorStop(BorderBeamColorStop stop)
    {
        var attachment = _stopAttachments![stop];
        if (attachment.Count > 1)
        {
            _stopAttachments[stop] = (attachment.Count - 1, attachment.Host);
            return;
        }

        _stopAttachments.Remove(stop);
        stop.PropertyChanged -= HandleColorStopPropertyChanged;
        attachment.Host.Dispose();
    }

    private void ReleaseColorStops()
    {
        if (_stopAttachments is null)
        {
            return;
        }

        foreach (var (stop, attachment) in _stopAttachments)
        {
            stop.PropertyChanged -= HandleColorStopPropertyChanged;
            attachment.Host.Dispose();
        }
        _stopAttachments.Clear();
    }

    private void HandleColorStopsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            ReleaseColorStops();
            foreach (var stop in _subscribedColorStops!)
            {
                AttachColorStop(stop);
            }
        }
        else if (e.Action != NotifyCollectionChangedAction.Move)
        {
            if (e.OldItems is { } removed)
            {
                foreach (BorderBeamColorStop stop in removed)
                {
                    DetachColorStop(stop);
                }
            }
            if (e.NewItems is { } added)
            {
                foreach (BorderBeamColorStop stop in added)
                {
                    AttachColorStop(stop);
                }
            }
        }
        InvalidateGradient();
    }

    private void HandleColorStopPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BorderBeamColorStop.ColorProperty || e.Property == BorderBeamColorStop.PercentProperty)
        {
            InvalidateGradient();
        }
    }

    private void InvalidateGradient()
    {
        _beamBrushCache = null;
        InvalidateVisual();
        UpdateAnimationState();
    }
}

internal readonly record struct BorderBeamPathPoint(Point Point, Vector Tangent);

internal readonly record struct BorderBeamPathMetrics(
    Rect Bounds,
    double RadiusX,
    double RadiusY,
    double ArcLength,
    double[]? ArcDistances)
{
    internal double Horizontal => Bounds.Width - 2d * RadiusX;
    internal double Vertical => Bounds.Height - 2d * RadiusY;
    internal double Perimeter => 2d * (Horizontal + Vertical + 2d * ArcLength);
}

internal static class BorderBeamPathSampler
{
    private const double QuarterTurn = Math.PI / 2d;
    private const int ArcSegments = 64;

    internal static BorderBeamPathMetrics CreateMetrics(Rect bounds, double beamSize)
    {
        // The motion path has four equal corners. The clip alone follows the content's individual radii.
        var radiusX = Math.Min(beamSize, bounds.Width / 2d);
        var radiusY = Math.Min(beamSize, bounds.Height / 2d);
        if (radiusX == radiusY)
        {
            return new BorderBeamPathMetrics(bounds, radiusX, radiusY, QuarterTurn * radiusX, null);
        }

        // All four turns share one quarter ellipse. Integrate its speed only when the path changes.
        var distances = new double[ArcSegments + 1];
        const double step = QuarterTurn / ArcSegments;
        var previous = radiusX;
        for (var index = 1; index <= ArcSegments; ++index)
        {
            var middle = GetArcSpeed(radiusX, radiusY, (index - 0.5d) * step);
            var current = GetArcSpeed(radiusX, radiusY, index * step);
            distances[index] = distances[index - 1] + step * (previous + 4d * middle + current) / 6d;
            previous = current;
        }
        return new BorderBeamPathMetrics(bounds, radiusX, radiusY, distances[^1], distances);
    }

    internal static BorderBeamPathPoint GetPointAtProgress(BorderBeamPathMetrics path, double progress)
    {
        // A half turn maps the top and right edges onto the bottom and left edges.
        var phase = NormalizeProgress(progress);
        var secondHalf = phase >= 0.5d;
        var distance = (secondHalf ? phase - 0.5d : phase) * path.Perimeter;
        var bounds = path.Bounds;
        Point point;
        Vector tangent;
        if (distance <= path.Horizontal)
        {
            point = new Point(bounds.Left + path.RadiusX + distance, bounds.Top);
            tangent = new Vector(1, 0);
        }
        else
        {
            distance -= path.Horizontal;
            var sideDistance = distance - path.ArcLength;
            if (sideDistance >= 0d && sideDistance <= path.Vertical)
            {
                point = new Point(bounds.Right, bounds.Top + path.RadiusY + sideDistance);
                tangent = new Vector(0, 1);
            }
            else
            {
                // The lower corner traverses the same arc in reverse, reflected about the midline.
                var upper = sideDistance < 0d;
                var arcDistance = upper ? distance : path.ArcLength + path.Vertical - sideDistance;
                var angle = GetAngle(path, arcDistance);
                var (sin, cos) = Math.SinCos(angle);
                var offset = path.RadiusY * (1d - cos);
                point = new Point(bounds.Right - path.RadiusX * (1d - sin),
                    upper ? bounds.Top + offset : bounds.Bottom - offset);
                var direction = new Vector((upper ? 1d : -1d) * path.RadiusX * cos, path.RadiusY * sin);
                tangent = direction / direction.Length;
            }
        }

        if (secondHalf)
        {
            point = new Point(bounds.Left + bounds.Right - point.X, bounds.Top + bounds.Bottom - point.Y);
            tangent = -tangent;
        }
        return new BorderBeamPathPoint(point, tangent);
    }

    private static double GetArcSpeed(double radiusX, double radiusY, double angle)
    {
        var (sin, cos) = Math.SinCos(angle);
        return new Vector(radiusX * cos, radiusY * sin).Length;
    }

    private static double GetAngle(in BorderBeamPathMetrics path, double distance)
    {
        if (path.ArcDistances is not { } distances)
        {
            return distance / path.RadiusX;
        }

        var low = 0;
        var high = ArcSegments;
        while (high - low > 1)
        {
            var middle = (low + high) / 2;
            if (distances[middle] < distance)
            {
                low = middle;
            }
            else
            {
                high = middle;
            }
        }

        var fraction = (distance - distances[low]) / (distances[high] - distances[low]);
        return (low + fraction) * (QuarterTurn / ArcSegments);
    }

    internal static Matrix CreateBeamTransform(BorderBeamPathPoint pathPoint, double beamSize)
    {
        var tangent = pathPoint.Tangent;
        var normal  = new Vector(-tangent.Y, tangent.X);
        var anchorX = beamSize * 0.9d;
        var anchorY = beamSize * 0.5d;
        var origin  = pathPoint.Point - tangent * anchorX - normal * anchorY;
        return new Matrix(
            tangent.X,
            tangent.Y,
            normal.X,
            normal.Y,
            origin.X,
            origin.Y);
    }

    internal static double NormalizeProgress(double progress)
    {
        if (double.IsNaN(progress) || double.IsInfinity(progress))
        {
            return 0d;
        }

        progress %= 1d;
        return progress < 0d ? progress + 1d : progress;
    }
}
