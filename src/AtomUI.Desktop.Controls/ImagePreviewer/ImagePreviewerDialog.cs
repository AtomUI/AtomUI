using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

internal sealed class ImagePreviewerDialog : Window
{
    private readonly ImagePreviewSession _session;
    private readonly ImageViewer _viewer;
    private bool _firstSizeCalculated;
    private int _windowResizeTransformSuppressionVersion;

    static ImagePreviewerDialog()
    {
        TitleAlignmentProperty.OverrideDefaultValue<ImagePreviewerDialog>(WindowTitleBarTitleAlignment.WindowCenter);
    }

    internal ImagePreviewerDialog(ImagePreviewSession session, ImageViewer viewer)
    {
        _session = session;
        _viewer = viewer;
    }

    protected override Type StyleKeyOverride => typeof(ImagePreviewerDialog);

    protected override Size MeasureOverride(Size availableSize)
    {
        var calculatedSize = CalculateWindowSize();
        base.MeasureOverride(calculatedSize);
        return calculatedSize;
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (!e.IsProgrammatic || CloseByClickCloseCaptionButton)
        {
            e.Cancel = true;
            // A native close callback must return before the session can close this window.
            Dispatcher.Post(() =>
            {
                CloseByClickCloseCaptionButton = false;
                _session.RequestClose();
            });
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == WindowStateProperty)
        {
            SuppressResizeMotion();
        }
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        SuppressResizeMotion();
    }

    protected override WindowTitleBar? NotifyCreateTitleBar(WindowTitleBar? oldTitleBar)
    {
        return new ImagePreviewerTitleBar { Name = "PART_TitleBar" };
    }

    protected override void NotifyConfigureTitleBar(WindowTitleBar titleBar)
    {
        base.NotifyConfigureTitleBar(titleBar);
        if (titleBar is ImagePreviewerTitleBar bar)
        {
            // Window chrome and the viewer are in separate template trees. The title bar reflects
            // the live viewer and does not own another copy of the transform.
            _session.BindTitleIcon(bar);
            bar[!ImagePreviewerTitleBar.CurrentIndexProperty] = _viewer[!ImageViewer.CurrentIndexProperty];
            bar[!ImagePreviewerTitleBar.CountProperty] = _viewer[!ImageViewer.CountProperty];
            bar[!ImagePreviewerTitleBar.IsScaleDownEnabledProperty] = _viewer[!ImageViewer.IsScaleDownEnabledProperty];
            bar[!ImagePreviewerTitleBar.IsScaleUpEnabledProperty] = _viewer[!ImageViewer.IsScaleUpEnabledProperty];
            bar[!ImagePreviewerTitleBar.IsFirstImageProperty] = _viewer[!ImageViewer.IsFirstImageProperty];
            bar[!ImagePreviewerTitleBar.IsLastImageProperty] = _viewer[!ImageViewer.IsLastImageProperty];
        }
    }

    private Size CalculateWindowSize()
    {
        if (!_firstSizeCalculated)
        {
            var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
            if (screen is null)
            {
                _firstSizeCalculated = true;
                return ClientSize;
            }

            const double ratio     = 0.70d;
            var workingArea        = screen.WorkingArea;
            var scale              = DesktopScaling;
            var logicalWorkingSize = new Size(workingArea.Width / scale, workingArea.Height / scale);
            var width              = logicalWorkingSize.Width * ratio;
            var height             = logicalWorkingSize.Height * ratio;
            ClientSize             = new Size(width, height);
            _firstSizeCalculated   = true;
            return new Size(width, height);
        }
        return ClientSize;
    }

    private void SuppressResizeMotion()
    {
        _viewer.IsTransformAnimationSuppressed = true;
        var version = ++_windowResizeTransformSuppressionVersion;
        Dispatcher.Post(() =>
        {
            if (version == _windowResizeTransformSuppressionVersion)
            {
                _viewer.IsTransformAnimationSuppressed = false;
            }
        }, DispatcherPriority.Background);
    }
}
