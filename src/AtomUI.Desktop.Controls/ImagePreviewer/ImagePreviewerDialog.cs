using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

internal sealed class ImagePreviewerDialog : Window
{
    private readonly ImagePreviewSession _session;
    private readonly ImageViewer _viewer;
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

    internal void PrepareStartupBounds(TopLevel owner)
    {
        // Avalonia assigns Owner after the first layout, so size the preview from the source top level.
        var screen = owner.Screens?.ScreenFromTopLevel(owner)
                     ?? Screens.ScreenFromWindow(this)
                     ?? Screens.Primary;
        if (screen is null)
        {
            return;
        }

        // Without a window owner, CenterOwner centers on the screen containing the initial Position.
        var area = screen.WorkingArea;
        Position = area.Position;
        var scale = screen.Scaling > 0 ? screen.Scaling : DesktopScaling;
        ClientSize = area.Size.ToSize(scale) * 0.70;
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // An owner close can still be canceled. The session ends when the parent actually closes.
        if (e.CloseReason != WindowCloseReason.OwnerWindowClosing &&
            (!e.IsProgrammatic || CloseByClickCloseCaptionButton))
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
