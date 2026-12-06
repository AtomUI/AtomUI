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
    private Round? _round;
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
            s_attachments.Remove(Target);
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
        if (_disposed || _round is not null || !IsHostValid(round) || !ReferenceEquals(round.Pointer.Captured, Target))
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

    /// <summary>
    /// Takes ownership of the press capture the surface already holds.
    /// </summary>
    protected bool Recognize(Round round)
    {
        if (!IsCurrent(round) || !IsHostValid(round) || !ReferenceEquals(round.Pointer.Captured, Target) ||
            round.Pointer.IsGestureRecognitionSkipped)
        {
            CloseRound(round);
            return false;
        }

        // Avalonia 12 records the capture a press installs as implicit. Capturing the same element explicitly
        // upgrades that capture in place: no element loses it, so neither the surface nor any ancestor receives
        // PointerCaptureLost, and the platform capture stays as it is. Only Avalonia's internal
        // PointerCaptureChanging event can refuse the upgrade; nothing in Avalonia 12.2.1 or AtomUI handles it.
        // If a later version treats the call as a no-op, the surface still holds the press capture, which this
        // round then releases with its own capture.
        round.Pointer.Capture(Target);
        if (!IsCurrent(round) || !IsHostValid(round) || !ReferenceEquals(round.Pointer.Captured, Target))
        {
            CloseRound(round);
            return false;
        }

        round.OwnsCapture = true;
        return true;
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

            CancelCurrent(GestureCancellationReason.CaptureLost, captureReplaced: true);
        }

        if (!_disposed)
        {
            Press(args);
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
        if (!_disposed)
        {
            Release(args);
        }
    }

    private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs args)
    {
        if (_round is { } round && ReferenceEquals(args.Pointer, round.Pointer))
        {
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

    protected class Round(Pointer pointer, Visual root, WindowBase? window)
    {
        internal Pointer Pointer { get; } = pointer;
        internal Visual Root { get; } = root;
        internal WindowBase? Window { get; } = window;
        internal CompositeDisposable Visibility { get; } = new();
        internal bool OwnsCapture { get; set; }
    }
}
