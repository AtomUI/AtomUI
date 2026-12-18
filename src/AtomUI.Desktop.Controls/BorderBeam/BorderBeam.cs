using System.Collections.Specialized;
using System.Globalization;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Draws a light beam that travels along a ring around its content, on top of it and without taking pointer
/// input. The default theme follows the geometry of direct content implementing
/// <see cref="IBorderBeamAwareControl" />, <see cref="Border" /> or <see cref="DashedBorder" />.
/// Set <see cref="BorderThickness" /> and <see cref="CornerRadius" /> independently to override either default.
/// </summary>
public class BorderBeam : ContentControl,
                          IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Color" /> property.
    /// </summary>
    public static readonly StyledProperty<Color?> ColorProperty =
        AvaloniaProperty.Register<BorderBeam, Color?>(nameof(Color));

    /// <summary>
    /// Identifies the <see cref="ColorStops" /> property.
    /// </summary>
    public static readonly DirectProperty<BorderBeam, AvaloniaList<BorderBeamColorStop>> ColorStopsProperty =
        AvaloniaProperty.RegisterDirect<BorderBeam, AvaloniaList<BorderBeamColorStop>>(
            nameof(ColorStops),
            o => o.ColorStops,
            (o, v) => o.ColorStops = v);

    /// <summary>
    /// Identifies the <see cref="Outset" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> OutsetProperty =
        AvaloniaProperty.Register<BorderBeam, Thickness?>(nameof(Outset));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<BorderBeam>(
            new StyledPropertyMetadata<bool>(true, BindingMode.OneWay));

    /// <summary>
    /// Identifies the <see cref="Duration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<BorderBeam, TimeSpan>(nameof(Duration), TimeSpan.FromSeconds(6));

    /// <summary>
    /// Identifies the <see cref="BeamSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> BeamSizeProperty =
        AvaloniaProperty.Register<BorderBeam, double>(nameof(BeamSize), 100d);

    /// <summary>
    /// Identifies the <see cref="Count" /> property.
    /// </summary>
    public static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<BorderBeam, int>(nameof(Count), 1);

    /// <summary>
    /// Solid color of the beam. It is ignored while <see cref="ColorStops" /> holds at least one stop.
    /// When it is <see langword="null" /> and <see cref="ColorStops" /> is empty, the beam takes the primary
    /// color of the active design language as start color and its hover variant as end color.
    /// </summary>
    public Color? Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    private AvaloniaList<BorderBeamColorStop> _colorStops = new();

    /// <summary>
    /// Gradient stops of the beam, each with a color and a position in percent. A list with at least one stop
    /// replaces <see cref="Color" />; an empty list falls back to it. Setting <see langword="null" /> stores an
    /// empty list. Adding, removing or replacing stops, or changing a stop that is in the list, repaints the beam.
    /// </summary>
    public AvaloniaList<BorderBeamColorStop> ColorStops
    {
        get => _colorStops;
        set => SetAndRaise(ColorStopsProperty, ref _colorStops, value ?? new AvaloniaList<BorderBeamColorStop>());
    }

    /// <summary>
    /// Moves the painted ring outward by this amount per side, in device-independent units. Only the paint is
    /// moved; the layout size of the control does not change. <see langword="null" /> or zero keeps the ring on the
    /// bounds of the control.
    /// </summary>
    public Thickness? Outset
    {
        get => GetValue(OutsetProperty);
        set => SetValue(OutsetProperty, value);
    }

    /// <summary>
    /// Controls whether the beam is shown. When <see langword="true" />, the beam is painted and, with a positive
    /// <see cref="Duration" />, travels around the border in an endless loop. When <see langword="false" />, nothing
    /// is painted, not even a motionless beam.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Time of one loop of the beam around the border; the loop repeats without a pause. A value of zero or less
    /// keeps the beam from travelling, and it is painted at a fixed position. The theme sets this property from
    /// <see cref="BorderBeamToken.MotionDuration" />.
    /// </summary>
    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    /// <summary>
    /// Length of one beam along the border path, in device-independent units. A value of zero or less draws no
    /// beam. The theme sets this property from <see cref="BorderBeamToken.BeamSize" />.
    /// </summary>
    public double BeamSize
    {
        get => GetValue(BeamSizeProperty);
        set => SetValue(BeamSizeProperty, value);
    }

    /// <summary>
    /// Number of beams that travel around the border at the same time, spaced evenly along it. A value below 1
    /// is treated as 1.
    /// </summary>
    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Thickness> ThemeBorderThicknessProperty =
        AvaloniaProperty.Register<BorderBeam, Thickness>(nameof(ThemeBorderThickness));

    internal static readonly StyledProperty<CornerRadius> ThemeCornerRadiusProperty =
        AvaloniaProperty.Register<BorderBeam, CornerRadius>(nameof(ThemeCornerRadius));

    internal static readonly DirectProperty<BorderBeam, BorderBeamGeometry> DefaultBeamGeometryProperty =
        AvaloniaProperty.RegisterDirect<BorderBeam, BorderBeamGeometry>(
            nameof(DefaultBeamGeometry), o => o.DefaultBeamGeometry);

    internal static readonly DirectProperty<BorderBeam, int> GradientVersionProperty =
        AvaloniaProperty.RegisterDirect<BorderBeam, int>(nameof(GradientVersion), o => o.GradientVersion);

    internal Thickness ThemeBorderThickness
    {
        get => GetValue(ThemeBorderThicknessProperty);
        set => SetValue(ThemeBorderThicknessProperty, value);
    }

    internal CornerRadius ThemeCornerRadius
    {
        get => GetValue(ThemeCornerRadiusProperty);
        set => SetValue(ThemeCornerRadiusProperty, value);
    }

    private BorderBeamGeometry _defaultBeamGeometry;
    internal BorderBeamGeometry DefaultBeamGeometry => _defaultBeamGeometry;

    private int _gradientVersion;
    internal int GradientVersion => _gradientVersion;

    internal static readonly DirectProperty<BorderBeam, BorderBeamGeometry> EffectiveBorderBeamGeometryProperty =
        AvaloniaProperty.RegisterDirect<BorderBeam, BorderBeamGeometry>(
            nameof(EffectiveBorderBeamGeometry),
            o => o.EffectiveBorderBeamGeometry);

    internal static readonly StyledProperty<bool> IsBeamPaintTokenEnabledProperty =
        AvaloniaProperty.Register<BorderBeam, bool>(nameof(IsBeamPaintTokenEnabled));

    internal static readonly DirectProperty<BorderBeam, BorderBeamPaint> EffectivePaintProperty =
        AvaloniaProperty.RegisterDirect<BorderBeam, BorderBeamPaint>(nameof(EffectivePaint), o => o.EffectivePaint);

    private BorderBeamGeometry _effectiveBorderBeamGeometry;

    internal BorderBeamGeometry EffectiveBorderBeamGeometry
    {
        get => _effectiveBorderBeamGeometry;
        private set => SetAndRaise(EffectiveBorderBeamGeometryProperty, ref _effectiveBorderBeamGeometry, value);
    }

    internal bool IsBeamPaintTokenEnabled
    {
        get => GetValue(IsBeamPaintTokenEnabledProperty);
        set => SetValue(IsBeamPaintTokenEnabledProperty, value);
    }

    private BorderBeamPaint _effectivePaint = BorderBeamPaint.Default;

    internal BorderBeamPaint EffectivePaint => _effectivePaint;

    #endregion

    private object? _geometrySource;
    private AvaloniaList<BorderBeamColorStop>? _observedStops;
    private HashSet<BorderBeamColorStop>? _activeStops;
    private bool _isSynchronizingStops;
    private bool _isStopSyncPending;
    private OwnerTokenSet? _paintTokens;

    private static readonly object[] PaintKeys =
    [
        ControlTokenResourceKey.Global(BorderBeamTokens.Identity, SharedTokenKey.ColorPrimary),
        ControlTokenResourceKey.Global(BorderBeamTokens.Identity, SharedTokenKey.ColorPrimaryHover),
        BorderBeamTokenKey.BeamOpacity,
        BorderBeamTokenKey.MaxVisibleStopPercent
    ];

    /// <summary>
    /// Resolves dynamic gradient resources in this control's scope while it belongs to a logical tree.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ObserveStops(ColorStops);
    }

    /// <summary>
    /// Releases the gradient subscriptions and passes shared stops to their next active owner.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        ObserveStops(null);
        base.OnDetachedFromLogicalTree(e);
    }

    /// <summary>
    /// Starts observing the direct content geometry and theme paint parameters.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveGeometry(Content);
        UpdateDefaultGeometry();
        UpdatePaintTokenSubscription();
    }

    /// <summary>
    /// Called when the control leaves a visual tree. It stops following the border geometry of the content and
    /// disposes the theme token subscription, and then calls the base implementation. An override in a derived
    /// class must call this implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveGeometry(null);
        _paintTokens?.Dispose();
        _paintTokens = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Updates the default and effective beam geometry, gradient subscriptions and theme paint inputs.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                ObserveGeometry(Content);
            }
            UpdateDefaultGeometry();
        }
        else if (change.Property == ThemeBorderThicknessProperty || change.Property == ThemeCornerRadiusProperty)
        {
            UpdateDefaultGeometry();
        }
        else if (change.Property == BorderThicknessProperty || change.Property == CornerRadiusProperty)
        {
            EffectiveBorderBeamGeometry = new BorderBeamGeometry(BorderThickness, CornerRadius);
        }
        else if (change.Property == ColorStopsProperty && _observedStops is not null)
        {
            ObserveStops(ColorStops);
        }
        else if (change.Property == IsBeamPaintTokenEnabledProperty && this.IsAttachedToVisualTree())
        {
            UpdatePaintTokenSubscription();
        }
    }

    private void UpdatePaintTokenSubscription()
    {
        if (IsBeamPaintTokenEnabled && _paintTokens is null)
        {
            // Independent theme setters cannot publish all four inputs as one snapshot. Observe them in
            // the owner's resource scope until the theme opts out or the control leaves the visual tree.
            _paintTokens = new OwnerTokenSet(this, PaintKeys.Length, RefreshPaint);
            for (var index = 0; index < PaintKeys.Length; ++index)
            {
                _paintTokens.SetResourceKey(index, PaintKeys[index]);
            }
        }
        else if (!IsBeamPaintTokenEnabled && _paintTokens is not null)
        {
            _paintTokens.Dispose();
            _paintTokens = null;
        }
        RefreshPaint();
    }

    private void RefreshPaint()
    {
        var paint = new BorderBeamPaint(
            ReadBrush(_paintTokens?.GetValue(0), EffectivePaint.StartColor),
            ReadBrush(_paintTokens?.GetValue(1), EffectivePaint.EndColor),
            ReadNumber(_paintTokens?.GetValue(2), EffectivePaint.Opacity, BorderBeamPaint.Default.Opacity),
            ReadNumber(_paintTokens?.GetValue(3), EffectivePaint.MaxVisibleStopPercent, BorderBeamPaint.Default.MaxVisibleStopPercent));
        SetAndRaise(EffectivePaintProperty, ref _effectivePaint, paint);
    }

    private static IBrush? ReadBrush(object? value, IBrush? previous) => value switch
    {
        IBrush brush => brush,
        Color color => new ImmutableSolidColorBrush(color),
        string text when Avalonia.Media.Color.TryParse(text, out var color) => new ImmutableSolidColorBrush(color),
        _ when ReferenceEquals(value, BindingOperations.DoNothing) => previous,
        _ => null
    };

    private static double ReadNumber(object? value, double previous, double fallback)
    {
        if (value is double number)
        {
            return number;
        }
        if (ReferenceEquals(value, BindingOperations.DoNothing))
        {
            return previous;
        }
        try
        {
            return value is IConvertible convertible ? convertible.ToDouble(CultureInfo.CurrentCulture) : fallback;
        }
        catch (Exception error) when (error is FormatException or InvalidCastException or OverflowException)
        {
            return fallback;
        }
    }

    private void ObserveGeometry(object? content)
    {
        if (_geometrySource is IBorderBeamAwareControl previous)
        {
            previous.BorderBeamGeometryChanged -= HandleGeometryChanged;
        }
        else if (_geometrySource is AvaloniaObject border)
        {
            border.PropertyChanged -= HandleBorderPropertyChanged;
        }

        _geometrySource = null;
        if (content is IBorderBeamAwareControl aware)
        {
            _geometrySource = aware;
            aware.BorderBeamGeometryChanged += HandleGeometryChanged;
        }
        else if (content is Border or DashedBorder)
        {
            _geometrySource = content;
            ((AvaloniaObject)content).PropertyChanged += HandleBorderPropertyChanged;
        }
    }

    private void HandleGeometryChanged(object? sender, EventArgs e)
    {
        UpdateDefaultGeometry();
    }

    private void HandleBorderPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Border.BorderThicknessProperty || e.Property == Border.CornerRadiusProperty ||
            e.Property == DashedBorder.BorderThicknessProperty || e.Property == DashedBorder.CornerRadiusProperty)
        {
            UpdateDefaultGeometry();
        }
    }

    private void UpdateDefaultGeometry()
    {
        var geometry = Content switch
        {
            IBorderBeamAwareControl aware => aware.GetBorderBeamGeometry(),
            Border border => GetBorderGeometry(border.BorderThickness, border.CornerRadius),
            DashedBorder dashed => GetBorderGeometry(dashed.BorderThickness, dashed.CornerRadius),
            _ => new BorderBeamGeometry(ThemeBorderThickness, ThemeCornerRadius)
        };
        SetAndRaise(DefaultBeamGeometryProperty, ref _defaultBeamGeometry, geometry);
    }

    private BorderBeamGeometry GetBorderGeometry(Thickness thickness, CornerRadius radius)
    {
        return new BorderBeamGeometry(thickness == default ? ThemeBorderThickness : thickness, radius);
    }

    private void ObserveStops(AvaloniaList<BorderBeamColorStop>? stops)
    {
        if (_observedStops is not null)
        {
            _observedStops.CollectionChanged -= HandleStopsChanged;
        }
        _observedStops = stops;
        if (stops is not null)
        {
            stops.CollectionChanged += HandleStopsChanged;
        }
        SynchronizeStops();
    }

    private void HandleStopsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Move)
        {
            SynchronizeStops();
        }
        InvalidateGradient();
    }

    private void SynchronizeStops()
    {
        // Resolving a dynamic color can synchronously replace the collection. Finish this snapshot first.
        if (_isSynchronizingStops)
        {
            _isStopSyncPending = true;
            return;
        }
        _isSynchronizingStops = true;
        try
        {
            do
            {
                _isStopSyncPending = false;
                var previous = _activeStops;
                var current = _observedStops is { Count: > 0 } stops
                    ? new HashSet<BorderBeamColorStop>(stops, ReferenceEqualityComparer.Instance)
                    : null;
                _activeStops = current;
                if (previous is not null)
                {
                    foreach (var stop in previous)
                    {
                        if (current?.Contains(stop) != true)
                        {
                            stop.PropertyChanged -= HandleStopPropertyChanged;
                            stop.DetachOwner(this);
                        }
                    }
                }
                if (current is not null)
                {
                    foreach (var stop in current)
                    {
                        if (previous?.Contains(stop) != true)
                        {
                            stop.PropertyChanged += HandleStopPropertyChanged;
                            stop.AttachOwner(this);
                        }
                    }
                }
            } while (_isStopSyncPending);
        }
        finally
        {
            _isSynchronizingStops = false;
        }
    }

    private void HandleStopPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BorderBeamColorStop.ColorProperty || e.Property == BorderBeamColorStop.PercentProperty)
        {
            InvalidateGradient();
        }
    }

    private void InvalidateGradient()
    {
        SetAndRaise(GradientVersionProperty, ref _gradientVersion, unchecked(_gradientVersion + 1));
    }
}
