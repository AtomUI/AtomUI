using System.Runtime.Versioning;
using AtomUI.Media;
using AtomUI.Native;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

using AvaloniaWindow = Avalonia.Controls.Window;

[SupportedOSPlatform("macos")]
internal sealed class MacOSWindowChromeManager : IWindowChromeManager
{
    private readonly Window _window;
    private bool _initialShowStatePrepared;
    private WindowUtilsMacOS.MacOSWindowResizeHook? _resizeHook;
    private DispatcherTimer? _restorePlacementTimer;

    private MacOSWindowChromeManager(Window window)
    {
        _window = window;
        _window.Opened += HandleOpened;
        _window.Closed += HandleClosed;
        _window.Resized += HandleResized;
        _window.ScalingChanged += HandleScalingChanged;
    }

    internal static MacOSWindowChromeManager Attach(Window window)
    {
        return new MacOSWindowChromeManager(window);
    }

    private void HandleOpened(object? sender, EventArgs e)
    {
        _resizeHook ??= WindowUtilsMacOS.MacOSWindowResizeHook.TryAttach(
            _window, _window.FlushMacOsWindowButtonLayout, MacOSLiveResizeTimer.Begin);
    }

    private void HandleClosed(object? sender, EventArgs e)
    {
        _window.Opened -= HandleOpened;
        _window.Closed -= HandleClosed;
        _window.Resized -= HandleResized;
        _window.ScalingChanged -= HandleScalingChanged;
        if (_restorePlacementTimer is not null)
        {
            _restorePlacementTimer.Stop();
            _restorePlacementTimer.Tick -= HandleRestorePlacement;
            _restorePlacementTimer = null;
        }

        _resizeHook?.Dispose();
        _resizeHook = null;
    }

    private void HandleScalingChanged(object? sender, EventArgs e)
    {
        _resizeHook?.UpdateScale();
    }

    private void HandleResized(object? sender, WindowResizedEventArgs e)
    {
        if (_resizeHook is null)
        {
            _window.FlushMacOsWindowButtonLayout();
            return;
        }
        if (!_window.IsVisible || _window.WindowState == WindowState.FullScreen ||
            !_resizeHook.PrepareFrame())
        {
            return;
        }

        // AX and programmatic resizes have no end notification. A render callback may precede Metal
        // presentation. Only defer releasing the layer placement, never layout or drawing.
        if (_restorePlacementTimer is null)
        {
            _restorePlacementTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _restorePlacementTimer.Tick += HandleRestorePlacement;
        }

        _restorePlacementTimer.Stop();
        _restorePlacementTimer.Start();
    }

    private void HandleRestorePlacement(object? sender, EventArgs e)
    {
        _restorePlacementTimer?.Stop();
        _resizeHook?.FinishFrame();
    }

    public bool UsesCustomResizer => false;

    public bool SupportsPinCaptionButton => true;

    // AppKit marks an owned window as a full-screen auxiliary window and never takes it into native full screen.
    public bool SupportsFullScreen => _window.Owner is null;

    // AppKit slides the menu bar and the window's title strip in over a full-screen window.
    public IFullScreenNativeChrome? AttachFullScreenNativeChrome(Action metricsChanged)
    {
        return _window.AttachFullScreenNativeChrome(metricsChanged);
    }

    public Action? PrepareInitialShowState()
    {
        if (_initialShowStatePrepared || _window.IsVisible)
        {
            return null;
        }

        _initialShowStatePrepared = true;
        _window.PreparePlatformChromeInitialShowLayout();
        UpdateFrameGeometry();
        return null;
    }

    public void HandleFrameShadowChanged(BoxShadows frameShadow)
    {
        _window.FrameShadowThickness = frameShadow.Thickness();
    }

    public void ConfigureTitleBarHeightHint(double height)
    {
        _window.SetCurrentValue(AvaloniaWindow.ExtendClientAreaTitleBarHeightHintProperty, height);
    }

    public void HandlePropertyChanged(AvaloniaProperty property)
    {
        // Avalonia has finished forwarding the value to AppKit, including changes made during layout.
        _window.FlushMacOsWindowButtonLayout();
        if ((property == AvaloniaWindow.WindowStateProperty && _window.WindowState == WindowState.FullScreen) ||
            (property == AvaloniaWindow.IsVisibleProperty && !_window.IsVisible))
        {
            _restorePlacementTimer?.Stop();
            _resizeHook?.CancelResize();
        }

        if (property == AvaloniaWindow.WindowStateProperty ||
            property == AvaloniaWindow.CanResizeProperty ||
            property == AvaloniaWindow.WindowDecorationMarginProperty ||
            property == Window.FrameShadowThicknessProperty ||
            property == Window.IsCsdEnabledProperty)
        {
            UpdateFrameGeometry();
        }
    }

    public void UpdateFrameGeometry()
    {
        _window.SetMacOsResizeIndicatorVisible(_window.IsCsdEnabled);
    }
}
