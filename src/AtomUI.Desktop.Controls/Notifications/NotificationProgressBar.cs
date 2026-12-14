using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class NotificationProgressBar : TemplatedControl
{
    #region 内部协作 API

    internal void UpdateProgress(TimeSpan remaining, TimeSpan duration)
    {
        var fraction = duration > TimeSpan.Zero
            ? Math.Clamp((double)remaining.Ticks / duration.Ticks, 0, 1)
            : 0;
        if (_fraction != fraction)
        {
            _fraction = fraction;
            InvalidateVisual();
        }
    }

    #endregion

    private double _fraction = 1;

    static NotificationProgressBar()
    {
        AffectsRender<NotificationProgressBar>(BackgroundProperty, ForegroundProperty);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(Bounds.Size);
        if (Background is { } track)
        {
            context.FillRectangle(track, bounds);
        }
        if (_fraction > 0 && Foreground is { } indicator)
        {
            context.FillRectangle(indicator, bounds.WithWidth(bounds.Width * _fraction));
        }
    }
}
