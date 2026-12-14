using System.Diagnostics;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Tracks the nearest eligible tooltip host under the pointer. Pointer presses, leaving the window,
/// or moving outside the host and its tooltip end the hover. Hosts with manual visibility manage
/// their own open state.
/// </summary>
public sealed class ToolTipService : IDisposable
{
    private readonly IDisposable _subscription;
    private Control? _tipControl;
    private DispatcherTimer? _timer;
    private long? _lastTipCloseTime;
    private ulong? _lastTipEventTime;
    private ulong? _lastWindowEventTime;

    /// <summary>
    /// Starts handling raw pointer input from <paramref name="inputManager" />.
    /// </summary>
    public ToolTipService(IInputManager inputManager)
    {
        _subscription = inputManager.Process.Subscribe(HandleInput);
    }

    /// <summary>
    /// Stops tracking the current host and cancels any pending show. An open tooltip stays open.
    /// </summary>
    public void Dispose()
    {
        _subscription.Dispose();
        SetTipControl(null);
        if (_timer is not null)
        {
            _timer.Tick -= HandleShowTimerTick;
            _timer = null;
        }
    }

    /// <summary>
    /// Selects a host from the hit visual and its ancestors in <paramref name="root" />.
    /// A disabled service or manual host ends the previous hover. Moving over the current
    /// tooltip keeps it open. A hit from another root or a detached subtree is discarded.
    /// </summary>
    /// <param name="root">
    /// The input root reporting the hit.
    /// </param>
    /// <param name="candidateToolTipHost">
    /// The hit visual, or <see langword="null" /> when nothing was hit.
    /// </param>
    public void Update(IInputRoot root, Visual? candidateToolTipHost)
    {
        var current = _tipControl?.GetValue(ToolTip.ToolTipProperty);
        if (current is not null && GetInputRoot(current) == root && GetInputRoot(_tipControl) != root)
        {
            return;
        }

        Control? next = null;
        for (var visual = candidateToolTipHost; visual is not null; visual = visual.GetVisualParent())
        {
            // Overlay tips share the owner's root, so only the tooltip subtree keeps the hover alive.
            if (visual == current)
            {
                return;
            }
            if (visual is not Control control)
            {
                continue;
            }
            if (!ToolTip.GetIsServiceEnabled(control) || ToolTip.GetIsCustomShowAndHide(control))
            {
                break;
            }
            if (ToolTip.GetTip(control) is not null && CanShow(control))
            {
                if (GetInputRoot(control) == root)
                {
                    next = control;
                }
                break;
            }
        }

        if (next == _tipControl)
        {
            return;
        }

        var switching = _tipControl is { } previous && ToolTip.GetIsOpen(previous);
        Dismiss();
        if (next is null || GetInputRoot(next) != root)
        {
            return;
        }

        SetTipControl(next);
        if (ToolTip.GetIsOpen(next))
        {
            return;
        }

        var between = ToolTip.GetBetweenShowDelay(next);
        var delay = ToolTip.GetShowDelay(next);
        var justClosed = _lastTipCloseTime is { } closed &&
                         Stopwatch.GetElapsedTime(closed) <= TimeSpan.FromMilliseconds(between);
        if (delay == 0 || (between >= 0 && (switching || justClosed)))
        {
            Open(next);
            return;
        }

        if (_timer is null)
        {
            _timer = new DispatcherTimer();
            _timer.Tick += HandleShowTimerTick;
        }
        _timer.Interval = TimeSpan.FromMilliseconds(delay);
        _timer.Start();
    }

    private void HandleInput(RawInputEventArgs e)
    {
        if (e is not RawPointerEventArgs pointer)
        {
            return;
        }

        // Routed input can synchronously destroy a window. Its root identity is still safe to compare.
        var ownerRoot = GetInputRoot(_tipControl);
        var tipRoot = GetInputRoot(_tipControl?.GetValue(ToolTip.ToolTipProperty));
        var isOwnerEvent = ownerRoot is not null && e.Root == ownerRoot;
        var isTooltipEvent = tipRoot is not null && tipRoot != ownerRoot && e.Root == tipRoot;
        if (isTooltipEvent)
        {
            _lastTipEventTime = pointer.Timestamp;
        }
        else if (isOwnerEvent)
        {
            _lastWindowEventTime = pointer.Timestamp;
        }

        switch (pointer.Type)
        {
            case RawPointerEventType.Move:
                Update(pointer.Root, pointer.GetInputHitTestResult().element as Visual);
                break;
            case RawPointerEventType.LeaveWindow
                when isOwnerEvent && _lastTipEventTime != e.Timestamp ||
                     isTooltipEvent && _lastWindowEventTime != e.Timestamp:
                Dismiss();
                break;
            case RawPointerEventType.LeftButtonDown:
            case RawPointerEventType.RightButtonDown:
            case RawPointerEventType.MiddleButtonDown:
            case RawPointerEventType.XButton1Down:
            case RawPointerEventType.XButton2Down:
                _timer?.Stop();
                CloseCurrent();
                break;
        }
    }

    private static IInputRoot? GetInputRoot(Visual? visual) =>
        visual?.GetPresentationSource() as IInputRoot;

    private static bool CanShow(Control host) =>
        host.IsEffectivelyVisible && (host.IsEffectivelyEnabled || ToolTip.GetIsShowOnDisabled(host));

    private void SetTipControl(Control? control)
    {
        _timer?.Stop();
        if (_tipControl is { } old)
        {
            old.DetachedFromVisualTree -= HandleHostDetached;
            old.PropertyChanged -= HandleHostPropertyChanged;
        }
        _tipControl = control;
        _lastTipEventTime = null;
        _lastWindowEventTime = null;
        if (control is not null)
        {
            control.DetachedFromVisualTree += HandleHostDetached;
            control.PropertyChanged += HandleHostPropertyChanged;
        }
    }

    private void HandleHostDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender == _tipControl)
        {
            // ToolTip owns lifecycle closure and the request to reopen on attachment.
            SetTipControl(null);
        }
    }

    private void HandleHostPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_tipControl is not { } host || sender != host)
        {
            return;
        }
        if (e.Property == ToolTip.IsOpenProperty)
        {
            _timer?.Stop();
            if (!ToolTip.GetIsOpen(host))
            {
                _lastTipCloseTime = Stopwatch.GetTimestamp();
            }
        }
        else if (e.Property == ToolTip.IsCustomShowAndHideProperty && ToolTip.GetIsCustomShowAndHide(host))
        {
            SetTipControl(null);
        }
        else if (e.Property == ToolTip.IsServiceEnabledProperty || e.Property == InputElement.IsEffectivelyEnabledProperty ||
                 e.Property == Visual.IsVisibleProperty || e.Property == ToolTip.IsShowOnDisabledProperty)
        {
            if (!ToolTip.GetIsServiceEnabled(host) || !CanShow(host))
            {
                Dismiss();
            }
        }
        else if (e.Property == ToolTip.TipProperty && ToolTip.GetTip(host) is null && _timer?.IsEnabled == true)
        {
            SetTipControl(null);
        }
    }

    private void HandleShowTimerTick(object? sender, EventArgs e)
    {
        _timer?.Stop();
        if (_tipControl is { } host)
        {
            Open(host);
        }
    }

    private static void Open(Control host)
    {
        if (host.IsAttachedToVisualTree() && CanShow(host) && ToolTip.GetIsServiceEnabled(host) &&
            !ToolTip.GetIsCustomShowAndHide(host) && ToolTip.GetTip(host) is not null)
        {
            host.SetCurrentValue(ToolTip.IsOpenProperty, true);
        }
    }

    private void Dismiss()
    {
        CloseCurrent();
        SetTipControl(null);
    }

    private void CloseCurrent()
    {
        if (_tipControl is { } host && !ToolTip.GetIsCustomShowAndHide(host) && ToolTip.GetIsOpen(host))
        {
            host.SetCurrentValue(ToolTip.IsOpenProperty, false);
        }
    }
}
