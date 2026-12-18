using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Input;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal partial class DrawerContainer
{
    private Control? _dragHandle;
    private DragGesture? _dragGesture;
    private WeakReference<IInputElement>? _focusBeforeOpen;

    private void HandleInfoTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        if (ReferenceEquals(sender, _infoContainer))
        {
            ObserveDragHandle(_infoContainer?.DragHandle);
        }
    }

    private void ObserveDragHandle(Control? handle)
    {
        if (ReferenceEquals(handle, _dragHandle))
        {
            return;
        }

        ResetDrag();
        if (_dragHandle is { } oldHandle)
        {
            oldHandle.PointerPressed -= HandleDragPressed;
            oldHandle.PointerMoved -= HandleDragMoved;
            oldHandle.PointerReleased -= HandleDragReleased;
            oldHandle.PointerCaptureLost -= HandleDragCaptureLost;
        }

        _dragHandle = handle;
        if (handle is not null)
        {
            handle.PointerPressed += HandleDragPressed;
            handle.PointerMoved += HandleDragMoved;
            handle.PointerReleased += HandleDragReleased;
            handle.PointerCaptureLost += HandleDragCaptureLost;
        }
    }

    private bool IsDragAllowed =>
        IsDragToCloseEnabled && Placement == DrawerPlacement.Bottom && IsEffectivelyEnabled &&
        _presentation == Presentation.Settled && Owner is { IsOpen: true, IsEffectivelyEnabled: true, IsPinnedOpen: false, IsOnActiveBranch: true } &&
        ActiveChild is null;

    private void HandleDragPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Handled || _dragGesture is not null || DragOffset != 0 || !IsDragAllowed || !e.Pointer.IsPrimary ||
            e.Pointer.Type is not (PointerType.Mouse or PointerType.Touch) ||
            _dragHandle is not { IsEffectivelyVisible: true } handle ||
            !e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed ||
            _surface is not { Bounds.Height: > 0 } surface ||
            TopLevel.GetTopLevel(this) is not { } root)
        {
            return;
        }

        var gesture = new DragGesture(e.Pointer, handle, root, e.GetPosition(root), surface.Bounds.Height);
        _dragGesture = gesture;
        gesture.Deactivation = TopLevelDeactivation.Subscribe(root, (_, _) => CancelDrag(gesture));
    }

    private void HandleDragMoved(object? sender, PointerEventArgs e)
    {
        if (_dragGesture is not { } gesture || !ReferenceEquals(gesture.Pointer, e.Pointer))
        {
            return;
        }

        if (!IsDragAllowed || !ReferenceEquals(gesture.Root, TopLevel.GetTopLevel(this)) ||
            gesture.Height != _surface?.Bounds.Height)
        {
            CancelDrag(gesture);
            return;
        }

        var delta = e.GetPosition(gesture.Root) - gesture.Origin;
        if (!gesture.IsCaptured)
        {
            var startDistance = e.Pointer.Type == PointerType.Touch ? 8 : 4;
            if (Math.Max(Math.Abs(delta.X), Math.Abs(delta.Y)) < startDistance)
            {
                return;
            }

            if (delta.Y <= Math.Abs(delta.X))
            {
                EndDragPointer();
                return;
            }

            gesture.IsCaptured = true;
            e.Pointer.Capture(gesture.Handle);
            if (!ReferenceEquals(_dragGesture, gesture) || !ReferenceEquals(e.Pointer.Captured, gesture.Handle))
            {
                CancelDrag(gesture);
                return;
            }
        }

        e.Handled = true;
        DragOffset = Math.Clamp(delta.Y, 0, gesture.Height);
    }

    private void HandleDragReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_dragGesture is not { } gesture || !ReferenceEquals(gesture.Pointer, e.Pointer))
        {
            return;
        }

        if (!gesture.IsCaptured)
        {
            EndDragPointer();
            return;
        }

        e.Handled = true;
        var canClose = IsDragAllowed && ReferenceEquals(gesture.Root, TopLevel.GetTopLevel(this)) &&
                       gesture.Height == _surface?.Bounds.Height;
        if (canClose)
        {
            DragOffset = Math.Clamp(e.GetPosition(gesture.Root).Y - gesture.Origin.Y, 0, gesture.Height);
        }

        var threshold = Math.Min(gesture.Height, Math.Clamp(gesture.Height * 0.30, 48, 112));
        EndDragPointer();
        if (canClose && DragOffset >= threshold && Owner is { } drawer)
        {
            drawer.RequestUserClose();
            if (!drawer.IsOpen)
            {
                return;
            }
        }

        ReturnFromDrag();
    }

    private void HandleDragCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (_dragGesture is { } gesture && ReferenceEquals(gesture.Pointer, e.Pointer))
        {
            CancelDrag(gesture);
        }
    }

    private void CancelDrag(DragGesture gesture)
    {
        if (!ReferenceEquals(_dragGesture, gesture))
        {
            return;
        }

        EndDragPointer();
        ReturnFromDrag();
    }

    private void EndDragPointer()
    {
        var gesture = _dragGesture;
        _dragGesture = null;
        if (gesture is null)
        {
            return;
        }

        gesture.Deactivation?.Dispose();
        if (gesture.IsCaptured && ReferenceEquals(gesture.Pointer.Captured, gesture.Handle))
        {
            // Capture loss can be reported synchronously during release.
            gesture.Pointer.Capture(null);
        }
    }

    #region 内部协作 API

    internal void ResetDrag()
    {
        StopDrag();
        DragOffset = 0;
    }

    #endregion

    private void StopDrag()
    {
        EndDragPointer();
        if (MotionPlayback.HasPresentation(this))
        {
            MotionPlayback.CancelAndReset(this);
        }
    }

    private void ApplyDragOffset()
    {
        var offset = DragOffset;
        if (DragTransform is { } transform)
        {
            transform.Y = offset;
        }
        else if (offset != 0)
        {
            DragTransform = new TranslateTransform(0, offset);
        }
    }

    private void ReturnFromDrag()
    {
        var offset = DragOffset;
        DragOffset = 0;
        if (offset > 0 && IsMotionEnabled && Motion.IsAnimationEnabled(this) && this.IsAttachedToVisualTree())
        {
            _ = PlayDragReturnAsync(offset);
        }
    }

    private async Task PlayDragReturnAsync(double offset)
    {
        try
        {
            var motion = new DragReturnMotion(offset)
            {
                DurationToken = SharedTokenKey.MotionDurationFast,
                FillMode = FillMode.None
            };
            await motion.PlayWithFallbackAsync(this, MotionDuration, default);
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?.Log(
                this, "Drawer drag return motion failed: {Exception}", exception);
        }
    }

    private Task<MotionResult>? PlaySurfaceMotion(AbstractMotion? definition, Border surface,
        in PlacementMotionContext geometry, bool opening)
    {
        var offset = DragOffset;
        if (offset == 0)
        {
            return ComponentMotionSelection.Play(definition, surface, geometry, MotionDuration);
        }

        var endpoint = opening ? 0 : surface.Bounds.Height;
        if (definition is null)
        {
            DragOffset = endpoint;
            return null;
        }

        var resolved = definition is IPlacementAwareMotion placed ? placed.Resolve(geometry, null) : definition;
        var motion = ComponentMotionSelection.CopyOptions(resolved, new DragSurfaceMotion(offset, endpoint));
        motion.Delay = TimeSpan.Zero;
        motion.FillMode = FillMode.Both;

        // The follow transform and Motion use separate transform channels. Transfer the offset in one UI turn.
        DragOffset = 0;
        return motion.PlayWithFallbackAsync(surface, MotionDuration, default);
    }

    private void RememberFocusBeforeOpen(Drawer drawer)
    {
        _focusBeforeOpen = TopLevel.GetTopLevel(drawer.EffectiveHost ?? drawer)?.FocusManager.GetFocusedElement() is { } focus
            ? new WeakReference<IInputElement>(focus)
            : null;
    }

    private (TopLevel? Root, IInputElement? Target) GetFocusToRestore()
    {
        if (IsDragToCloseEnabled && Placement == DrawerPlacement.Bottom &&
            _focusBeforeOpen is { } previous && previous.TryGetTarget(out var target) &&
            TopLevel.GetTopLevel(this) is { } root &&
            root.FocusManager.GetFocusedElement() is var focus &&
            (focus is null || LogicalFocusWithin.IsElementWithinScope(this, focus)))
        {
            return (root, target);
        }

        return default;
    }

    private static void RestoreOpenFocus((TopLevel? Root, IInputElement? Target) focus)
    {
        if (focus.Target is Visual visual && visual.IsAttachedToVisualTree() &&
            ReferenceEquals(TopLevel.GetTopLevel(visual), focus.Root) &&
            focus.Target is { } target &&
            target is { Focusable: true, IsEffectivelyEnabled: true, IsEffectivelyVisible: true })
        {
            target.Focus(NavigationMethod.Tab);
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveDragHandle(_infoContainer?.DragHandle);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveDragHandle(null);
        _maskPress = null;
        _focusBeforeOpen = null;
        base.OnDetachedFromVisualTree(e);
    }

    private sealed class DragGesture(IPointer pointer, Control handle, TopLevel root, Point origin, double height)
    {
        internal IPointer Pointer { get; } = pointer;
        internal Control Handle { get; } = handle;
        internal TopLevel Root { get; } = root;
        internal Point Origin { get; } = origin;
        internal double Height { get; } = height;
        internal bool IsCaptured { get; set; }
        internal IDisposable? Deactivation { get; set; }
    }

    private sealed class DragReturnMotion(double offset) : AbstractMotion
    {
        protected override Avalonia.Animation.Easings.Easing DefaultEasing => MotionCurves.Ease;

        protected override void Build(MotionBuilder builder, in MotionContext context)
        {
            builder.Property(DragOffsetProperty, static (from, to, progress) => from + (to - from) * progress)
                   .From(offset).To(0);
        }
    }

    private sealed class DragSurfaceMotion(double offset, double endpoint) : AbstractMotion
    {
        protected override Avalonia.Animation.Easings.Easing DefaultEasing => MotionCurves.Ease;

        protected override void Build(MotionBuilder builder, in MotionContext context)
        {
            builder.TranslateY.From(offset).To(endpoint);
        }
    }
}
