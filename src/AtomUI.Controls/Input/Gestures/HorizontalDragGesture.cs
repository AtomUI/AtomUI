using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Input;

/// <summary>
/// Recognizes a main-mouse-button horizontal drag after the horizontal axis wins.
/// </summary>
public static class HorizontalDragGesture
{
    /// <summary>
    /// Attaches a horizontal drag to a dedicated input surface on the UI dispatcher.
    /// </summary>
    /// <param name="surface">
    /// The dedicated drag surface.
    /// </param>
    /// <param name="onMoved">
    /// Receives cumulative horizontal DIP displacement. The first zero indicates recognition.
    /// </param>
    /// <param name="onEnded">
    /// Receives the normal release or cancellation of a recognized drag.
    /// </param>
    /// <param name="threshold">
    /// The positive finite DIP distance at which the first dominant axis is chosen.
    /// </param>
    /// <returns>
    /// A handle that cancels or detaches the drag.
    /// </returns>
    /// <remarks>
    /// The surface itself receives the press and retains the framework's capture until recognition
    /// or competition. Interactive descendants use their own surfaces and must not take capture of
    /// an input that originated on this surface. The drag's coordinate axes are fixed at press.
    /// </remarks>
    public static GestureAttachment Attach(
        InputElement surface, Action<double> onMoved, Action<HorizontalDragResult> onEnded, double threshold = 8)
    {
        ArgumentNullException.ThrowIfNull(surface);
        ArgumentNullException.ThrowIfNull(onMoved);
        ArgumentNullException.ThrowIfNull(onEnded);
        if (!double.IsFinite(threshold) || threshold <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), "The drag threshold must be positive and finite.");
        }

        return new Attachment(surface, onMoved, onEnded, threshold).Attach();
    }

    private sealed class Attachment(
        InputElement surface, Action<double> onMoved, Action<HorizontalDragResult> onEnded, double threshold)
        : PointerGesture(surface, RoutingStrategies.Bubble)
    {
        protected override void Press(PointerPressedEventArgs args)
        {
            if (!DesktopMouse.IsPress(Target, args) || !ReferenceEquals(args.Pointer.Captured, Target) ||
                Target.GetPresentationSource()?.RootVisual is not { } root ||
                root.TransformToVisual(Target) is not { } transform ||
                !DesktopMouse.TryGetPosition(args, root, Target, out var rootPosition))
            {
                return;
            }

            var point = rootPosition.Transform(transform);
            if (IsFinite(point))
            {
                Begin(new DragRound((Pointer)args.Pointer, root, Target.GetOwningTopLevel() as WindowBase, transform, point));
            }
        }

        protected override void Move(Round round, PointerEventArgs args)
        {
            var drag = (DragRound)round;
            if (!TryGetDragPosition(drag, args, out var position))
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
                return;
            }

            if (!drag.OwnsCapture)
            {
                if (args.Handled || drag.Pointer.IsGestureRecognitionSkipped)
                {
                    CloseRound(drag);
                    return;
                }

                var decision = drag.Displacement.Classify(position, threshold);
                if (decision == DragAxis.Undecided)
                {
                    return;
                }

                if (decision == DragAxis.Yield)
                {
                    CloseRound(drag);
                    return;
                }

                if (!Recognize(drag))
                {
                    return;
                }

                drag.Displacement.ResetOrigin(position);
                args.PreventGestureRecognition();
            }

            var offset = drag.Displacement.Update(position);
            args.Handled = true;
            try
            {
                onMoved(offset);
            }
            catch
            {
                CloseRound(drag);
                throw;
            }
        }

        protected override void Release(Round round, PointerReleasedEventArgs args)
        {
            var drag = (DragRound)round;
            if (!drag.OwnsCapture)
            {
                CloseRound(drag);
                return;
            }

            args.Handled = true;
            if (!TryGetDragPosition(drag, args, out var position))
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
                return;
            }

            var offset = drag.Displacement.Update(position);
            if (CloseRound(drag))
            {
                onEnded(new HorizontalDragResult(offset, GestureCancellationReason.None));
            }
        }

        protected override void ReportCancellation(Round round, GestureCancellationReason reason)
        {
            onEnded(new HorizontalDragResult(((DragRound)round).Displacement.Offset, reason));
        }

        protected override void OnTargetPropertyChanged(Round round, AvaloniaPropertyChangedEventArgs args)
        {
            if (args.Property == Visual.FlowDirectionProperty)
            {
                CancelCurrent(GestureCancellationReason.Invalidated);
            }
        }

        private static bool IsFinite(Point position) =>
            double.IsFinite(position.X) && double.IsFinite(position.Y);

        private bool TryGetDragPosition(DragRound round, PointerEventArgs args, out Point position)
        {
            if (DesktopMouse.TryGetPosition(args, round.Root, Target, out var rootPosition))
            {
                position = rootPosition.Transform(round.Transform);
                return IsFinite(position);
            }

            position = default;
            return false;
        }

        private sealed class DragRound(Pointer pointer, Visual root, WindowBase? window, Matrix transform, Point origin)
            : Round(pointer, root, window)
        {
            internal Matrix Transform { get; } = transform;
            internal HorizontalDisplacement Displacement = new(origin);
        }
    }
}
