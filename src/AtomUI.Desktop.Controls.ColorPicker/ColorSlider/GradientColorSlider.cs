using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Thumb = AtomUI.Controls.Primitives.Thumb;

namespace AtomUI.Desktop.Controls;

internal class GradientColorSlider : AbstractColorSlider
{
    #region 公共属性定义

    public static readonly StyledProperty<LinearGradientBrush?> GradientValueProperty =
        AvaloniaProperty.Register<GradientColorSlider, LinearGradientBrush?>(nameof(GradientValue));

    public LinearGradientBrush? GradientValue
    {
        get => GetValue(GradientValueProperty);
        set => SetValue(GradientValueProperty, value);
    }

    #endregion

    #region 内部属性定义

#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
    internal static readonly StyledProperty<HsvColor> ActivatedHsvValueProperty =
        AvaloniaProperty.Register<GradientColorSlider, HsvColor>(
            nameof(ActivatedHsvValue),
            Colors.White.ToHsv(),
            defaultBindingMode: BindingMode.TwoWay);
#pragma warning restore ATOMUIGEN044

    internal static readonly DirectProperty<GradientColorSlider, int?> ActivatedStopIndexProperty =
        AvaloniaProperty.RegisterDirect<GradientColorSlider, int?>(
            nameof(ActivatedStopIndex),
            o => o.ActivatedStopIndex,
            (o, v) => o.ActivatedStopIndex = v);

    internal HsvColor ActivatedHsvValue
    {
        get => GetValue(ActivatedHsvValueProperty);
        set => SetValue(ActivatedHsvValueProperty, value);
    }

    private int? _activatedStopIndex;

    internal int? ActivatedStopIndex
    {
        get => _activatedStopIndex;
        set => SetAndRaise(ActivatedStopIndexProperty, ref _activatedStopIndex, value);
    }

    #endregion

    private IDisposable? _pressDispose;
    private IDisposable? _releaseDispose;

    static GradientColorSlider()
    {
        Thumb.DragStartedEvent.AddClassHandler<GradientColorSlider>((x, e) => x.NotifyThumbDragStarted(e), RoutingStrategies.Bubble);
        Thumb.DragCompletedEvent.AddClassHandler<GradientColorSlider>((x, e) => x.NotifyThumbDragCompleted(e),
            RoutingStrategies.Bubble);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _pressDispose?.Dispose();
        _releaseDispose?.Dispose();
        if (Track != null)
        {
            Track.PropertyChanged -= HandleTrackChanged;
        }
        Track = e.NameScope.Find<GradientColorPickerTrack>("PART_Track");

        if (Track is GradientColorPickerTrack track)
        {
            track.IsThumbDragIgnored = true;
            _pressDispose = this.AddDisposableHandler(PointerPressedEvent, TrackPressed, RoutingStrategies.Tunnel);
            _releaseDispose = this.AddDisposableHandler(PointerReleasedEvent, TrackReleased, RoutingStrategies.Tunnel);
            track.PropertyChanged += HandleTrackChanged;
            UpdateActiveColor(track);
            if (ActivatedStopIndex != null)
            {
                track.SetActiveThumb(ActivatedStopIndex.Value);
            }
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (Track != null)
        {
            Track.PropertyChanged -= HandleTrackChanged;
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (Track is GradientColorPickerTrack track)
        {
            track.PropertyChanged -= HandleTrackChanged;
            track.PropertyChanged += HandleTrackChanged;
            UpdateActiveColor(track);
        }
    }

    protected override void TrackPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && Track is GradientColorPickerTrack track)
        {
            track.NotifyTrackPressed(e);
            if (track.ActivatedThumb != null)
            {
                IsDragging = true;
                SetCurrentValue(ActivatedStopIndexProperty, track.Thumbs.IndexOf(track.ActivatedThumb));
            }
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled && e.Key == Key.Delete && Track is GradientColorPickerTrack { ActivatedThumb: not null } track &&
            track.Thumbs.Count > 1)
        {
            track.RemoveActiveStop();
            SetCurrentValue(ActivatedStopIndexProperty, track.Thumbs.IndexOf(track.ActivatedThumb!));
            e.Handled = true;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ActivatedHsvValueProperty)
        {
            if (Track is GradientColorPickerTrack track)
            {
                track.NotifyActivateStopColorChanged(ActivatedHsvValue);
            }
        }
        else if (change.Property == ActivatedStopIndexProperty)
        {
            if (Track is GradientColorPickerTrack track && ActivatedStopIndex is { } index &&
                (track.ActivatedThumb == null || track.Thumbs.IndexOf(track.ActivatedThumb) != index))
            {
                track.SetActiveThumb(index);
            }
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        if (Track is GradientColorPickerTrack track)
        {
            if (track.Thumbs.Count > 0)
            {
                ThumbSize = track.Thumbs[0].DesiredSize.Width;
            }
        }
        return size;
    }

    protected override void TrackMoved(object? sender, PointerEventArgs e)
    {
        base.TrackMoved(sender, e);
        if (IsDragging && Track is GradientColorPickerTrack { ActivatedThumb: { } active } track)
        {
            SetCurrentValue(ActivatedStopIndexProperty, track.Thumbs.IndexOf(active));
        }
    }

    private void HandleTrackChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        // Replacing all stops can change the active color without replacing its thumb.
        if (sender is GradientColorPickerTrack track &&
            (change.Property == GradientColorPickerTrack.ActivatedThumbProperty ||
             change.Property == GradientColorPickerTrack.GradientValueProperty))
        {
            UpdateActiveColor(track);
        }
    }

    private void UpdateActiveColor(GradientColorPickerTrack track)
    {
        if (track.ActivatedThumb is { } thumb && ActivatedHsvValue.ToRgb() != thumb.Color)
        {
            SetCurrentValue(ActivatedHsvValueProperty, thumb.Color.ToHsv());
        }
    }
}
