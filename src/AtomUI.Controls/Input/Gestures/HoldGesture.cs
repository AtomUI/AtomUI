using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Input;

/// <summary>
/// Recognizes a main-mouse-button hold that completes only after a verified release.
/// </summary>
public static class HoldGesture
{
    /// <summary>
    /// Attaches a hold to a dedicated input surface on the UI dispatcher.
    /// </summary>
    /// <param name="target">
    /// The dedicated hold surface.
    /// </param>
    /// <param name="options">
    /// The hold duration, area and optional start policy.
    /// </param>
    /// <param name="onEnded">
    /// The callback for verified completion or cancellation of a started hold.
    /// </param>
    /// <param name="onProgress">
    /// An optional progress callback. Without it, the hold schedules no progress updates.
    /// </param>
    /// <returns>
    /// A handle that cancels or detaches the hold.
    /// </returns>
    /// <remarks>
    /// The surface itself must receive the press and must keep native mouse holding disabled.
    /// The attachment handles native button clicks for the owned input. The host keeps
    /// tapped and double-tapped events independent of the confirmation action.
    /// Completion uses device timestamps from the native macOS, Win32, X11, Wayland, Linux framebuffer,
    /// browser and Headless backends. Other backends end holds as
    /// <see cref="GestureCancellationReason.Invalidated" />.
    /// </remarks>
    public static GestureAttachment Attach(
        InputElement target, HoldGestureOptions options, Action<HoldGestureResult> onEnded,
        Action<double>? onProgress = null)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(onEnded);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(options.Duration, TimeSpan.Zero);
        if (!IsOutset(options.HitOutsets.Left) || !IsOutset(options.HitOutsets.Top) ||
            !IsOutset(options.HitOutsets.Right) || !IsOutset(options.HitOutsets.Bottom))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Hold outsets must be finite and nonnegative.");
        }

        Dispatcher.UIThread.VerifyAccess();
        if (InputElement.GetIsHoldWithMouseEnabled(target))
        {
            throw new InvalidOperationException("The hold surface must have native mouse holding disabled.");
        }

        return new Attachment(target, options, onEnded, onProgress).Attach();
    }

    private static bool IsOutset(double value) => double.IsFinite(value) && value >= 0;

    private sealed class Attachment(
        InputElement target, HoldGestureOptions options, Action<HoldGestureResult> onEnded, Action<double>? onProgress)
        : PointerGesture(target, RoutingStrategies.Tunnel)
    {
        private DispatcherTimer? _timer;
        private IPointer? _intercepted;

        protected override void Press(PointerPressedEventArgs args)
        {
            if (ReferenceEquals(_intercepted, args.Pointer) && DesktopMouse.IsPrimaryPress(args))
            {
                _intercepted = null;
            }

            if (!DesktopMouse.IsPress(Target, args))
            {
                return;
            }

            args.Handled = true;
            _intercepted = args.Pointer;
            if (CurrentRound is not null || !ReferenceEquals(args.Pointer.Captured, Target) ||
                Target.GetPresentationSource()?.RootVisual is not { } root)
            {
                return;
            }

            var start = options.Start is { } policy ? policy() : 0;
            if (start is not { } progress || !double.IsFinite(progress) || progress < 0 || progress >= 1)
            {
                return;
            }

            var topLevel = Target.GetOwningTopLevel();
            var round = new HoldRound((Pointer)args.Pointer, root, topLevel, args.Timestamp, progress, options.Duration,
                                      Target.IsKeyboardFocusWithin);
            if (CheckPosition(round, args) != GestureCancellationReason.None || !Begin(round) || !Recognize(round))
            {
                return;
            }

            args.PreventGestureRecognition();
            if (onProgress is not null)
            {
                PublishProgress(round, progress);
                if (IsCurrent(round))
                {
                    _timer ??= CreateTimer();
                    _timer.Start();
                }
            }
        }

        protected override void Move(Round round, PointerEventArgs args)
        {
            var reason = CheckPosition(round, args);
            if (reason != GestureCancellationReason.None)
            {
                CancelCurrent(reason);
            }
        }

        protected override void Release(PointerReleasedEventArgs args)
        {
            if (!ReferenceEquals(_intercepted, args.Pointer) || !DesktopMouse.IsRelease(args))
            {
                return;
            }

            _intercepted = null;
            args.Handled = true;
            base.Release(args);
        }

        protected override void Release(Round round, PointerReleasedEventArgs args)
        {
            var reason = CheckPosition(round, args);
            if (reason != GestureCancellationReason.None)
            {
                CancelCurrent(reason);
                return;
            }

            var hold = (HoldRound)round;
            reason = hold.Progress.CheckRelease(hold.PressedAt, args.Timestamp, hold.Clock);
            if (CloseRound(hold))
            {
                onEnded(new HoldGestureResult(reason == GestureCancellationReason.None ? 1 : hold.Progress.Value, reason));
            }
        }

        protected override void ReportCancellation(Round round, GestureCancellationReason reason)
        {
            onEnded(new HoldGestureResult(((HoldRound)round).Progress.Value, reason));
        }

        protected override void RoundClosed(Round round)
        {
            _timer?.Stop();
        }

        protected override void OnTargetPropertyChanged(Round round, AvaloniaPropertyChangedEventArgs args)
        {
            if ((args.Property == InputElement.IsKeyboardFocusWithinProperty &&
                 ((HoldRound)round).StartedFocused && !Target.IsKeyboardFocusWithin) ||
                (args.Property == InputElement.IsHoldWithMouseEnabledProperty && InputElement.GetIsHoldWithMouseEnabled(Target)))
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
            }
        }

        protected override void OnDetached(object? sender, VisualTreeAttachmentEventArgs args)
        {
            _intercepted = null;
            base.OnDetached(sender, args);
        }

        private GestureCancellationReason CheckPosition(Round round, PointerEventArgs args)
        {
            if (!DesktopMouse.TryGetPosition(args, round.Root, Target, out var position) ||
                round.Root.TransformToVisual(Target) is not { } transform)
            {
                return GestureCancellationReason.Invalidated;
            }

            return new Rect(Target.Bounds.Size).Inflate(options.HitOutsets).Contains(position.Transform(transform))
                ? GestureCancellationReason.None
                : GestureCancellationReason.OutsideArea;
        }

        private DispatcherTimer CreateTimer()
        {
            var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(17), DispatcherPriority.Background, Dispatcher.UIThread);
            timer.Tick += OnTick;
            return timer;
        }

        private void OnTick(object? sender, EventArgs args)
        {
            if (CurrentRound is not HoldRound hold || !CheckActiveInput(hold))
            {
                return;
            }

            if (!hold.Progress.Advance(Stopwatch.GetElapsedTime(hold.StartedAt)))
            {
                return;
            }

            if (hold.Progress.Value >= 1d)
            {
                _timer!.Stop();
            }

            PublishProgress(hold, hold.Progress.Value);
        }

        private void PublishProgress(HoldRound round, double progress)
        {
            try
            {
                onProgress!(progress);
            }
            catch
            {
                CloseRound(round);
                throw;
            }
        }

        private sealed class HoldRound(
            Pointer pointer, Visual root, TopLevel? topLevel, ulong pressedAt, double initialProgress, TimeSpan duration,
            bool startedFocused) : Round(pointer, root, topLevel as WindowBase)
        {
            internal ulong PressedAt { get; } = pressedAt;
            internal long StartedAt { get; } = Stopwatch.GetTimestamp();
            internal DeviceClock? Clock { get; } = DesktopMouse.GetDeviceClock(topLevel);
            internal bool StartedFocused { get; } = startedFocused;
            internal HoldProgress Progress = new(initialProgress, duration);
        }
    }
}
