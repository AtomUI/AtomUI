using System.Reactive.Disposables;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Input;

internal abstract class PointerGesture(InputElement target, RoutingStrategies route)
{
    private static readonly ConditionalWeakTable<InputElement, PointerGesture> s_attachments = new();
    private static readonly HashSet<Pointer> s_pendingCaptures = new();
    private Round? _round;
    private Round? _captureRequest;
    private bool _disposed;

    protected InputElement Target { get; } = target;
    protected Round? CurrentRound => _round;

    internal GestureAttachment Attach()
    {
        VerifyAccess();
        if (s_attachments.TryGetValue(Target, out _))
        {
            throw new InvalidOperationException("The input surface already has a gesture attachment.");
        }

        s_attachments.Add(Target, this);
        Target.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, route, handledEventsToo: true);
        Target.AddHandler(InputElement.PointerMovedEvent, OnPointerMoved, route, handledEventsToo: true);
        Target.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased, route, handledEventsToo: true);
        Target.AddHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost, handledEventsToo: true);
        Target.DetachedFromVisualTree += OnDetached;
        return new GestureAttachment(this);
    }

    internal void VerifyAccess() => Dispatcher.UIThread.VerifyAccess();

    internal void Cancel()
    {
        VerifyAccess();
        CancelCurrent(GestureCancellationReason.ExplicitlyCanceled);
    }

    internal void Dispose()
    {
        _disposed = true;
        try
        {
            if (_round is { } round)
            {
                CloseRound(round);
            }
        }
        finally
        {
            Target.RemoveHandler(InputElement.PointerPressedEvent, OnPointerPressed);
            Target.RemoveHandler(InputElement.PointerMovedEvent, OnPointerMoved);
            Target.RemoveHandler(InputElement.PointerReleasedEvent, OnPointerReleased);
            Target.RemoveHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost);
            Target.DetachedFromVisualTree -= OnDetached;
            if (_captureRequest is null)
            {
                s_attachments.Remove(Target);
            }
        }
    }

    protected abstract void Press(PointerPressedEventArgs args);
    protected abstract void Move(Round round, PointerEventArgs args);

    protected virtual void Release(PointerReleasedEventArgs args)
    {
        if (_round is { } round && ReferenceEquals(round.Pointer, args.Pointer) &&
            DesktopMouse.IsRelease(args) && CheckActiveInput(round))
        {
            Release(round, args);
        }
    }

    protected abstract void Release(Round round, PointerReleasedEventArgs args);
    protected abstract void ReportCancellation(Round round, GestureCancellationReason reason);
    protected virtual void RoundClosed(Round round)
    {
    }

    protected virtual void OnTargetPropertyChanged(Round round, AvaloniaPropertyChangedEventArgs args)
    {
    }

    protected bool IsCurrent(Round round) => ReferenceEquals(_round, round);

    protected bool Begin(Round round)
    {
        if (_disposed || _round is not null || _captureRequest is not null ||
            !IsHostValid(round) || !ReferenceEquals(round.Pointer.Captured, Target))
        {
            return false;
        }

        _round = round;
        Target.PropertyChanged += TargetPropertyChanged;
        if (round.Window is { } window)
        {
            window.Deactivated += OnWindowDeactivated;
        }

        Target.TrackEffectiveVisibility(VisibleChanged, round.Visibility);
        return IsCurrent(round);

        void VisibleChanged(bool isVisible)
        {
            if (!isVisible && IsCurrent(round))
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
            }
        }
    }

    protected bool Recognize(Round round)
    {
        var checkpoint = round.Window ?? round.Root as InputElement;
        if (checkpoint is null || ReferenceEquals(checkpoint, Target) ||
            !IsCurrent(round) || _captureRequest is not null ||
            !IsHostValid(round) || !ReferenceEquals(round.Pointer.Captured, Target) ||
            round.Pointer.IsGestureRecognitionSkipped || !s_pendingCaptures.Add(round.Pointer))
        {
            CloseRound(round);
            return false;
        }

        _captureRequest = round;
        round.CaptureCheckpoint = checkpoint;
        var notifications = new CaptureNotifications(round);
        IDisposable? observation = null;
        var requestedTarget = false;
        try
        {
            checkpoint.AddHandler(InputElement.PointerPressedEvent, OnCheckpointPress,
                RoutingStrategies.Tunnel, handledEventsToo: true);
            checkpoint.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased,
                RoutingStrategies.Tunnel, handledEventsToo: true);
            observation = InputElement.PointerCaptureLostEvent.Raised.Subscribe(notifications.Observe);
            // Compare distinct destinations and observe their loss notifications. The same
            // checkpoint may be captured again by a reentrant handler before Capture returns.
            notifications.Expect(Target, checkpoint);
            round.Pointer.Capture(checkpoint);
            if (!notifications.Confirm(checkpoint) ||
                !IsCurrent(round) || !IsHostValid(round))
            {
                return false;
            }

            round.CaptureCheckpoint = null;
            requestedTarget = true;
            notifications.Expect(checkpoint, Target);
            round.Pointer.Capture(Target);
            round.OwnsCapture = notifications.Confirm(Target) &&
                                IsCurrent(round) && IsHostValid(round);
            return round.OwnsCapture;
        }
        finally
        {
            try
            {
                observation?.Dispose();
                checkpoint.RemoveHandler(InputElement.PointerPressedEvent, OnCheckpointPress);
                checkpoint.RemoveHandler(InputElement.PointerReleasedEvent, OnPointerReleased);
                if (!round.OwnsCapture)
                {
                    CloseRound(round);
                    if (!round.LostCapture &&
                        (ReferenceEquals(round.Pointer.Captured, checkpoint) ||
                         (requestedTarget && ReferenceEquals(round.Pointer.Captured, Target))))
                    {
                        round.Pointer.Capture(null);
                    }
                }
            }
            finally
            {
                round.CaptureCheckpoint = null;
                _captureRequest = null;
                s_pendingCaptures.Remove(round.Pointer);
                if (_disposed)
                {
                    s_attachments.Remove(Target);
                }
            }
        }
    }

    protected bool CloseRound(Round round)
    {
        if (!IsCurrent(round))
        {
            return false;
        }

        _round = null;
        RoundClosed(round);
        Target.PropertyChanged -= TargetPropertyChanged;
        if (round.Window is { } window)
        {
            window.Deactivated -= OnWindowDeactivated;
        }

        round.Visibility.Dispose();
        ReleaseCapture(round);
        return !_disposed;
    }

    protected void CancelCurrent(GestureCancellationReason reason, bool captureReplaced = false)
    {
        if (_round is { } round)
        {
            var owned = round.OwnsCapture;
            if (captureReplaced)
            {
                round.OwnsCapture = false;
            }

            if (CloseRound(round) && owned)
            {
                ReportCancellation(round, reason);
            }
        }
    }

    protected bool CheckActiveInput(Round round)
    {
        if (!IsHostValid(round))
        {
            CancelCurrent(GestureCancellationReason.Invalidated);
            return false;
        }

        if (!ReferenceEquals(round.Pointer.Captured, Target))
        {
            CancelCurrent(GestureCancellationReason.CaptureLost);
            return false;
        }

        return true;
    }

    private bool IsHostValid(Round round) =>
        Target.IsEffectivelyEnabled &&
        Target.IsEffectivelyVisible &&
        ReferenceEquals(Target.GetPresentationSource()?.RootVisual, round.Root);

    private void ReleaseCapture(Round round)
    {
        if (round.OwnsCapture)
        {
            round.OwnsCapture = false;
            if (ReferenceEquals(round.Pointer.Captured, Target))
            {
                round.Pointer.Capture(null);
            }
        }
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs args)
    {
        if (_round is { } round && ReferenceEquals(args.Pointer, round.Pointer))
        {
            // MouseDevice installs an implicit capture for every new press before routing it.
            if (round.OwnsCapture && ReferenceEquals(round.Pointer.Captured, Target))
            {
                round.Pointer.IsGestureRecognitionSkipped = false;
            }

            round.LostCapture = true;
            CancelCurrent(GestureCancellationReason.CaptureLost, captureReplaced: true);
        }

        if (!_disposed && _captureRequest is null)
        {
            Press(args);
        }
    }

    private void OnCheckpointPress(object? sender, PointerPressedEventArgs args)
    {
        if (_captureRequest is { } round && ReferenceEquals(args.Pointer, round.Pointer))
        {
            round.LostCapture = true;
            CancelCurrent(GestureCancellationReason.CaptureLost, captureReplaced: true);
        }
    }

    private void OnPointerMoved(object? sender, PointerEventArgs args)
    {
        if (_round is { } round && ReferenceEquals(round.Pointer, args.Pointer) && CheckActiveInput(round))
        {
            if (args.Properties.IsLeftButtonPressed)
            {
                Move(round, args);
            }
            else
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
            }
        }
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs args)
    {
        if (_captureRequest is { } request && ReferenceEquals(args.Pointer, request.Pointer) &&
            DesktopMouse.IsRelease(args))
        {
            CancelCurrent(GestureCancellationReason.Invalidated);
        }

        if (!_disposed)
        {
            Release(args);
        }
    }

    private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs args)
    {
        if (_captureRequest is { } request && ReferenceEquals(args.Pointer, request.Pointer))
        {
            if (request.CaptureCheckpoint is { } checkpoint && ReferenceEquals(args.Pointer.Captured, checkpoint))
            {
                return;
            }

            request.LostCapture = true;
        }

        if (_round is { } round && ReferenceEquals(args.Pointer, round.Pointer))
        {
            round.LostCapture = true;
            CancelCurrent(GestureCancellationReason.CaptureLost);
        }
    }

    private void TargetPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
    {
        if (_round is { } round)
        {
            if (args.Property == InputElement.IsEffectivelyEnabledProperty && !Target.IsEffectivelyEnabled)
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
            }
            else
            {
                OnTargetPropertyChanged(round, args);
            }
        }
    }

    protected virtual void OnDetached(object? sender, VisualTreeAttachmentEventArgs args)
    {
        CancelCurrent(GestureCancellationReason.Invalidated);
    }

    private void OnWindowDeactivated(object? sender, EventArgs args)
    {
        if (ReferenceEquals(_round?.Window, sender))
        {
            CancelCurrent(GestureCancellationReason.Invalidated);
        }
    }

    private sealed class CaptureNotifications(Round round)
    {
        private Visual? _boundary;
        private Visual? _nextSource;

        internal void Expect(InputElement source, InputElement destination)
        {
            _boundary = source.FindCommonVisualAncestor(destination);
            while (_boundary is not null && _boundary is not InputElement)
            {
                _boundary = _boundary.GetVisualParent();
            }

            _nextSource = NextSource(source);
        }

        internal void Observe((object Sender, RoutedEventArgs Args) notification)
        {
            if (notification.Args is PointerCaptureLostEventArgs args && ReferenceEquals(args.Pointer, round.Pointer))
            {
                // Avalonia reports loss on the old capture path, stopping before the common input
                // ancestor. A repeated or different source means a handler changed that capture.
                if (_nextSource is { } source && ReferenceEquals(notification.Sender, source))
                {
                    _nextSource = NextSource(source.GetVisualParent());
                }
                else
                {
                    round.LostCapture = true;
                }
            }
        }

        internal bool Confirm(InputElement destination)
        {
            if (!ReferenceEquals(round.Pointer.Captured, destination))
            {
                return false;
            }

            round.LostCapture |= _nextSource is not null;
            return !round.LostCapture;
        }

        private Visual? NextSource(Visual? visual)
        {
            while (visual is not null && !ReferenceEquals(visual, _boundary))
            {
                if (visual is InputElement)
                {
                    return visual;
                }

                visual = visual.GetVisualParent();
            }

            return null;
        }
    }

    protected class Round(Pointer pointer, Visual root, WindowBase? window)
    {
        internal Pointer Pointer { get; } = pointer;
        internal Visual Root { get; } = root;
        internal WindowBase? Window { get; } = window;
        internal CompositeDisposable Visibility { get; } = new();
        internal InputElement? CaptureCheckpoint { get; set; }
        internal bool OwnsCapture { get; set; }
        internal bool LostCapture { get; set; }
    }
}
