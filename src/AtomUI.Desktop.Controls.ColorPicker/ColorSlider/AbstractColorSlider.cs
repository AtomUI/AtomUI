using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using Thumb = AtomUI.Controls.Primitives.Thumb;

namespace AtomUI.Desktop.Controls;

internal abstract class AbstractColorSlider : RangeBase
{
    #region 公共属性定义

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> TransparentBgIntervalColorProperty =
        AvaloniaProperty.Register<AbstractColorSlider, IBrush?>(nameof(TransparentBgIntervalColor));

    internal static readonly DirectProperty<AbstractColorSlider, IBrush?> TransparentBgBrushProperty =
        AvaloniaProperty.RegisterDirect<AbstractColorSlider, IBrush?>(
            nameof(TransparentBgBrush),
            o => o.TransparentBgBrush,
            (o, v) => o.TransparentBgBrush = v);

    internal static readonly DirectProperty<AbstractColorSlider, double> ThumbSizeProperty =
        AvaloniaProperty.RegisterDirect<AbstractColorSlider, double>(
            nameof(ThumbSize),
            o => o.ThumbSize,
            (o, v) => o.ThumbSize = v);

    internal IBrush? TransparentBgIntervalColor
    {
        get => GetValue(TransparentBgIntervalColorProperty);
        set => SetValue(TransparentBgIntervalColorProperty, value);
    }

    private IBrush? _transparentBgBrush;

    internal IBrush? TransparentBgBrush
    {
        get => _transparentBgBrush;
        set => SetAndRaise(TransparentBgBrushProperty, ref _transparentBgBrush, value);
    }

    private double _thumbSize = 0.0d;

    internal double ThumbSize
    {
        get => _thumbSize;
        set => SetAndRaise(ThumbSizeProperty, ref _thumbSize, value);
    }

    #endregion

    protected internal bool IsDragging;
    protected bool IgnorePropertyChanged = false;
    internal const double Tolerance = 0.0001;
    private IDisposable? _pointerMovedDispose;

    // Slider required parts
    protected internal AbstractColorPickerSliderTrack? Track;

    static AbstractColorSlider()
    {
        PressedMixin.Attach<AbstractColorSlider>();
        FocusableProperty.OverrideDefaultValue<AbstractColorSlider>(true);
        Thumb.DragStartedEvent.AddClassHandler<ColorSlider>((x, e) => x.NotifyThumbDragStarted(e), RoutingStrategies.Bubble);
        Thumb.DragCompletedEvent.AddClassHandler<ColorSlider>((x, e) => x.NotifyThumbDragCompleted(e),
            RoutingStrategies.Bubble);
    }

    protected void ConfigureCornerRadius(Size size)
    {
        // Runtime measured radius cannot be expressed by a static ControlTheme setter.
        SetCurrentValue(CornerRadiusProperty, new CornerRadius(size.Height / 2));
    }

    protected override void UpdateDataValidation(
        AvaloniaProperty property,
        BindingValueType state,
        Exception? error)
    {
        if (property == ValueProperty)
        {
            DataValidationErrors.SetError(this, error);
        }
    }

    protected virtual void NotifyThumbDragStarted(VectorEventArgs e)
    {
        IsDragging = true;
    }

    protected virtual void NotifyThumbDragCompleted(VectorEventArgs e)
    {
        IsDragging = false;
    }

    protected void TrackReleased(object? sender, PointerReleasedEventArgs e)
    {
        IsDragging = false;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        IsDragging = false;
        base.OnPointerCaptureLost(e);
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        ConfigureCornerRadius(e.NewSize);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (this.IsAttachedToVisualTree() &&
            (change.Property == TransparentBgIntervalColorProperty ||
             change.Property == ColorPickerAttachedProperties.CheckerboardTileSizeProperty))
        {
            UpdateTransparentBgBrush();
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _pointerMovedDispose?.Dispose();
        _pointerMovedDispose = this.AddDisposableHandler(PointerMovedEvent, TrackMoved, RoutingStrategies.Tunnel);
        UpdateTransparentBgBrush();
    }

    private void UpdateTransparentBgBrush()
    {
        if (TransparentBgIntervalColor is ISolidColorBrush interval)
        {
            TransparentBgBrush = TransparentBgBrushUtils.Build(
                ColorPickerAttachedProperties.GetCheckerboardTileSize(this), interval.Color);
        }
    }

    protected virtual void TrackMoved(object? sender, PointerEventArgs e)
    {
        if (!IsEnabled)
        {
            IsDragging = false;
            return;
        }
        if (IsDragging)
        {
            MoveToPoint(e.GetCurrentPoint(Track));
        }
    }

    protected virtual void MoveToPoint(PointerPoint posOnTrack)
    {
        if (Track is null)
        {
            return;
        }

        var thumbLength = Track is GradientColorPickerTrack ? 0 : ThumbSize;
        var trackLength = Track.Bounds.Width - thumbLength;
        if (trackLength <= 0)
        {
            return;
        }
        var trackPos = posOnTrack.Position.X;
        var logicalPos = Math.Clamp((trackPos - thumbLength * 0.5) / trackLength, 0.0d, 1.0d);
        var range = Maximum - Minimum;
        var finalValue = logicalPos * range + Minimum;

        SetCurrentValue(ValueProperty, finalValue);
    }

    protected virtual void TrackPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            MoveToPoint(e.GetCurrentPoint(Track));
            IsDragging = true;
        }
    }
}
