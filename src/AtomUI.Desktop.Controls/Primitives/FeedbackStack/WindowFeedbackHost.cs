using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Installs a feedback manager in its window and owns the subscriptions that outlive the manager's template.
/// Inline managers do not need a window host.
/// </summary>
internal sealed class WindowFeedbackHost : IDisposable
{
    private const int MaxRetries = 30;
    private readonly Control _manager;
    private TopLevel? _window;
    private Panel? _layer;
    private IDisposable? _marginSubscription;
    private IDisposable? _retry;
    private int _retryCount;

    internal WindowFeedbackHost(Control manager, TopLevel window)
    {
        _manager = manager;
        _window = window;
        window.TemplateApplied += OnTemplateApplied;
        Install(window);
    }

    internal void Activate() => WindowFeedbackLayer.Activate(_layer, _manager);

    private void OnTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        Uninstall();
        if (_window is { } window)
        {
            Install(window);
        }
    }

    private void Install(TopLevel window)
    {
        TryInstallLayer();
        // The external window owns the safe area, outside the manager's ControlTheme.
        _marginSubscription = TopLevelMarginBinder.BindHostMargin(window,
            margin => _manager.SetCurrentValue(Control.MarginProperty, margin));
    }

    private void TryInstallLayer()
    {
        if (_window is null || _layer is not null)
        {
            return;
        }

        _layer = WindowFeedbackLayer.GetLayer(_window) ?? AdornerLayer.GetAdornerLayer(_window);
        if (_layer is null)
        {
            // A manager can be requested before the window has built its visual layers.
            if (_retryCount == 0)
            {
                _retryCount++;
                Dispatcher.UIThread.Post(TryInstallLayer, DispatcherPriority.Loaded);
            }
            else if (_retryCount < MaxRetries)
            {
                _retryCount++;
                _retry?.Dispose();
                _retry = DispatcherTimer.RunOnce(TryInstallLayer, TimeSpan.FromMilliseconds(16));
            }
            return;
        }

        if (!_layer.Children.Contains(_manager))
        {
            _layer.Children.Add(_manager);
        }
        AdornerLayer.SetAdornedElement(_manager, _layer is AdornerLayer ? _layer : null);
    }

    private void Uninstall()
    {
        _retry?.Dispose();
        _retry = null;
        _retryCount = 0;
        _marginSubscription?.Dispose();
        _marginSubscription = null;
        if (_layer is not null)
        {
            _layer.Children.Remove(_manager);
            if (_layer is AdornerLayer)
            {
                AdornerLayer.SetAdornedElement(_manager, null);
            }
            _layer = null;
        }
    }

    public void Dispose()
    {
        if (_window is not null)
        {
            _window.TemplateApplied -= OnTemplateApplied;
            _window = null;
            Uninstall();
        }
    }
}
