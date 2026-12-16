using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal class GradientColorPickerTrack : AbstractColorPickerSliderTrack
{
    #region 公共属性定义

    public static readonly StyledProperty<LinearGradientBrush?> GradientValueProperty =
        GradientColorSlider.GradientValueProperty.AddOwner<GradientColorPickerTrack>();

    public static readonly StyledProperty<GradientColorSliderThumb?> ActivatedThumbProperty =
        AvaloniaProperty.Register<GradientColorPickerTrack, GradientColorSliderThumb?>(nameof(ActivatedThumb));

    public LinearGradientBrush? GradientValue
    {
        get => GetValue(GradientValueProperty);
        set => SetValue(GradientValueProperty, value);
    }

    public GradientColorSliderThumb? ActivatedThumb
    {
        get => GetValue(ActivatedThumbProperty);
        set => SetValue(ActivatedThumbProperty, value);
    }


    #endregion

    #region 内部协作 API

    // An editor owns one horizontal strip. Its stops are separate from application brushes and exported snapshots.
    internal LinearGradientBrush Preview { get; } = new()
    {
        StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative)
    };

    internal List<GradientColorSliderThumb> Thumbs { get; } = new();

    internal void NotifyTrackPressed(PointerPressedEventArgs e)
    {
        var position = e.GetPosition(this);
        if (Bounds.Width <= 0)
        {
            return;
        }
        // Coincident stops are distinct. Respect the actual hit target, including the raised active thumb.
        var thumb = (e.Source as Visual)?.FindAncestorOfType<GradientColorSliderThumb>(includeSelf: true);
        if (thumb == null || !Thumbs.Contains(thumb))
        {
            var offset = Math.Clamp(position.X / Bounds.Width, 0, 1);
            var color = GetColorAtPosition(offset);
            thumb = AddThumb();
            thumb.Value = offset;
            thumb.Color = color;
            SyncGradientValueFromThumbs();
        }
        SetActiveThumb(Thumbs.IndexOf(thumb));
    }

    internal void RemoveActiveStop()
    {
        if (ActivatedThumb == null || Thumbs.Count < 2)
        {
            return;
        }
        var index = Thumbs.IndexOf(ActivatedThumb);
        RemoveThumb(ActivatedThumb);
        SetActiveThumb(Math.Min(index, Thumbs.Count - 1));
        SyncGradientValueFromThumbs();
    }

    internal void SetActiveThumb(int index)
    {
        if ((uint)index >= (uint)Thumbs.Count)
        {
            return;
        }
        var thumb = Thumbs[index];
        using (BeginIgnoringPropertyChanged())
        {
            SetCurrentValue(ValueProperty, thumb.Value);
        }
        SetCurrentValue(ActivatedThumbProperty, thumb);
    }

    internal void NotifyActivateStopColorChanged(HsvColor color)
    {
        if (ActivatedThumb != null && ActivatedThumb.Color != color.ToRgb())
        {
            ActivatedThumb.Color = color.ToRgb();
            SyncGradientValueFromThumbs();
        }
    }

    #endregion

    private bool _ignoringPropertyChanged;

    static GradientColorPickerTrack()
    {
        AffectsArrange<GradientColorPickerTrack>(GradientValueProperty, ActivatedThumbProperty);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_ignoringPropertyChanged)
        {
            return;
        }

        if (change.Property == GradientValueProperty)
        {
            ConfigureThumbs();
        }

        else if (change.Property == ValueProperty)
        {
            // The gradient preview is published before the next arrange pass.
            UpdateActivatedThumbOffset();
            SyncGradientValueFromThumbs();
        }
        else if (change.Property == ActivatedThumbProperty)
        {
            foreach (var thumb in Thumbs)
            {
                ConfigureActivatedThumb(thumb, ActivatedThumb == thumb);
            }
        }
    }

    private void ConfigureThumbs()
    {
        var stops = GradientValue?.GradientStops;
        Preview.Opacity = GradientValue?.Opacity ?? 1;
        var count = stops?.Count ?? 0;
        while (Thumbs.Count > count)
        {
            RemoveThumb(Thumbs[^1]);
        }
        for (var i = 0; i < count; i++)
        {
            var thumb = i < Thumbs.Count ? Thumbs[i] : AddThumb();
            thumb.Color = stops![i].Color;
            thumb.Value = stops[i].Offset;
            Preview.GradientStops[i].Color = thumb.Color;
            Preview.GradientStops[i].Offset = thumb.Value;
        }

        if (count == 0)
        {
            SetCurrentValue(ActivatedThumbProperty, null);
        }
        else
        {
            var index = ActivatedThumb == null ? 0 : Math.Max(0, Thumbs.IndexOf(ActivatedThumb));
            SetActiveThumb(index);
        }
        InvalidateArrange();
    }

    private GradientColorSliderThumb AddThumb()
    {
        var thumb = new GradientColorSliderThumb();
        Thumbs.Add(thumb);
        Preview.GradientStops.Add(new GradientStop());
        LogicalChildren.Add(thumb);
        VisualChildren.Add(thumb);
        return thumb;
    }

    private void RemoveThumb(GradientColorSliderThumb thumb)
    {
        Preview.GradientStops.RemoveAt(Thumbs.IndexOf(thumb));
        Thumbs.Remove(thumb);
        LogicalChildren.Remove(thumb);
        VisualChildren.Remove(thumb);
    }

    private void ConfigureActivatedThumb(GradientColorSliderThumb thumb, bool isActivated)
    {
        if (isActivated)
        {
            thumb.ZIndex = GradientColorSliderThumb.ActivatedZIndex;
            thumb.IsActivated = true;
        }
        else
        {
            thumb.ZIndex = GradientColorSliderThumb.NormalZIndex;
            thumb.IsActivated = false;
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        base.MeasureOverride(availableSize);
        var desiredSize = new Size(0.0, 0.0);
        foreach (var thumb in Thumbs)
        {
            thumb.Measure(availableSize);
            desiredSize = thumb.DesiredSize;
        }
        return desiredSize;
    }

    protected override Size ArrangeOverride(Size arrangeSize)
    {
        Density = arrangeSize.Width > 0 ? Math.Max(0, Maximum - Minimum) / arrangeSize.Width : 0;
        UpdateActivatedThumbOffset();

        foreach (var thumb in Thumbs)
        {
            var offsetX = thumb.Value * arrangeSize.Width - thumb.DesiredSize.Width / 2;
            var bounds = new Rect(new Point(offsetX, 0), new Size(thumb.DesiredSize.Width, arrangeSize.Height));
            thumb.Arrange(bounds);
        }
        return arrangeSize;
    }

    private Color GetColorAtPosition(double position)
    {
        position = Math.Max(0.0, Math.Min(1.0, position));
        if (GradientValue == null || GradientValue.GradientStops.Count == 0)
        {
#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
            return Colors.Black;
#pragma warning restore ATOMUIGEN044
        }

        var colorStops = CopyGradientStopsByOffset(GradientValue.GradientStops);

        if (colorStops.Count == 1)
        {
            return colorStops[0].Color;
        }

        int lowerIndex = 0;
        int upperIndex = colorStops.Count - 1;

        if (position <= colorStops[0].Offset)
        {
            return colorStops[0].Color;
        }

        if (position >= colorStops[upperIndex].Offset)
        {
            return colorStops[upperIndex].Color;
        }

        for (int i = 0; i < colorStops.Count - 1; i++)
        {
            if (position >= colorStops[i].Offset && position <= colorStops[i + 1].Offset)
            {
                lowerIndex = i;
                upperIndex = i + 1;
                break;
            }
        }

        double lowerPos = colorStops[lowerIndex].Offset;
        double upperPos = colorStops[upperIndex].Offset;
        double relativePosition = (position - lowerPos) / (upperPos - lowerPos);

        // Interpolates between the two colors.
        return InterpolateColor(
            colorStops[lowerIndex].Color,
            colorStops[upperIndex].Color,
            relativePosition);
    }

    private Color InterpolateColor(Color startColor, Color endColor, double ratio)
    {
        ratio = Math.Max(0.0, Math.Min(1.0, ratio));

        byte a = (byte)(startColor.A + (endColor.A - startColor.A) * ratio);
        byte r = (byte)(startColor.R + (endColor.R - startColor.R) * ratio);
        byte g = (byte)(startColor.G + (endColor.G - startColor.G) * ratio);
        byte b = (byte)(startColor.B + (endColor.B - startColor.B) * ratio);

        return Color.FromArgb(a, r, g, b);
    }

    private void UpdateActivatedThumbOffset()
    {
        if (ActivatedThumb is { } thumb)
        {
            thumb.Value = Math.Clamp(ThumbValue - Minimum, 0, Math.Max(0, Maximum - Minimum));
        }
    }

    private void SyncGradientValueFromThumbs()
    {
        StableSortThumbsByValue(Thumbs);
        var newLinearGradients = new LinearGradientBrush
        {
            Opacity = GradientValue?.Opacity ?? 1,
            SpreadMethod = GradientValue?.SpreadMethod ?? GradientSpreadMethod.Pad,
            StartPoint = GradientValue?.StartPoint ?? new RelativePoint(new Point(0, 0.5), RelativeUnit.Relative),
            EndPoint = GradientValue?.EndPoint ?? new RelativePoint(new Point(1, 0.5), RelativeUnit.Relative),
        };
        for (var i = 0; i < Thumbs.Count; i++)
        {
            var thumb = Thumbs[i];
            var stop = Preview.GradientStops[i];
            if (stop.Color != thumb.Color)
            {
                stop.Color = thumb.Color;
            }
            if (stop.Offset != thumb.Value)
            {
                stop.Offset = thumb.Value;
            }
            newLinearGradients.GradientStops.Add(new GradientStop(thumb.Color, thumb.Value));
        }

        using var scope = BeginIgnoringPropertyChanged();
        SetCurrentValue(GradientValueProperty, newLinearGradients);
    }

    private static List<GradientStop> CopyGradientStopsByOffset(IReadOnlyList<GradientStop> stops)
    {
        var colorStops = new List<GradientStop>(stops.Count);
        for (var i = 0; i < stops.Count; ++i)
        {
            colorStops.Add(stops[i]);
        }

        StableSortGradientStopsByOffset(colorStops);
        return colorStops;
    }

    private static void StableSortGradientStopsByOffset(List<GradientStop> stops)
    {
        for (var i = 1; i < stops.Count; ++i)
        {
            var item = stops[i];
            var j    = i - 1;
            while (j >= 0 && stops[j].Offset > item.Offset)
            {
                stops[j + 1] = stops[j];
                --j;
            }

            stops[j + 1] = item;
        }
    }

    private static void StableSortThumbsByValue(List<GradientColorSliderThumb> thumbs)
    {
        for (var i = 1; i < thumbs.Count; ++i)
        {
            var item = thumbs[i];
            var j    = i - 1;
            while (j >= 0 && thumbs[j].Value > item.Value)
            {
                thumbs[j + 1] = thumbs[j];
                --j;
            }

            thumbs[j + 1] = item;
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (GradientValue != null)
        {
            ConfigureThumbs();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        foreach (var thumb in Thumbs)
        {
            LogicalChildren.Remove(thumb);
            VisualChildren.Remove(thumb);
        }
        Thumbs.Clear();
        Preview.GradientStops.Clear();
        SetCurrentValue(ActivatedThumbProperty, null);
    }

    private IgnorePropertyChanged BeginIgnoringPropertyChanged() => new IgnorePropertyChanged(this);

    private readonly struct IgnorePropertyChanged : IDisposable
    {
        private readonly GradientColorPickerTrack _owner;

        public IgnorePropertyChanged(GradientColorPickerTrack owner)
        {
            _owner = owner;
            _owner._ignoringPropertyChanged = true;
        }

        public void Dispose() => _owner._ignoringPropertyChanged = false;
    }

}
