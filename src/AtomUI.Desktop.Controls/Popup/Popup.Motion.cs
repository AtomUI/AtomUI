using System.Diagnostics;
using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Native;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class Popup
{
    private bool CanPlayMotion => IsMotionEnabled && Motion.IsAnimationEnabled(_motionTarget ?? this);

    private void PrepareSurface(Control target)
    {
        // SetValue can synchronously replace the surface. Publish the lease before assigning its resource.
        var preparation = new SingleAssignmentDisposable();
        _entryPreparation = preparation;
        preparation.Disposable = target.SetValue(OpacityProperty, 0, Avalonia.Data.BindingPriority.Animation);
    }

    private void StartOpenMotion()
    {
        var version = ++_motionVersion;
        _isOpenMotionActive = false;
        if (_motionTarget is not { } target)
        {
            return;
        }
        if (!CanPlayMotion || OpenMotion is null)
        {
            MotionPlayback.CancelAndReset(target);
            ClearEntryPreparation();
            return;
        }

        // A single layout boundary prepares the physical host. Playback itself
        // always follows Avalonia's clock, with no periodic Dispatcher work.
        _isOpenMotionActive = true;
        _shadowHitTest?.Invalidate();
        Dispatcher.Post(() => PlayOpenMotionWhenPositioned(version, target, Stopwatch.GetTimestamp()), DispatcherPriority.Loaded);
    }

    private void PlayOpenMotionWhenPositioned(long version, Control target, long startedAt)
    {
        if (!IsCurrentMotion(version, target) || !IsOpen || _closeMotionState != PopupCloseState.Idle)
        {
            return;
        }

        if (!IsUsingOverlayLayer &&
            OpenMotion is { Origin: null } and IPlacementAwareMotion { RequiresPositionedAnchorForEntry: true } && CanPlayMotion &&
            PopupUtils.IsCanonicalAnchorPlacementMode(Placement) &&
            TopLevel.GetTopLevel(target) is PopupRoot root && root.IsWaylandPopupPositionPending())
        {
            // Wayland supplies the PopupRoot position asynchronously. Keep the
            // entry hidden while waiting, even when the final position is (0, 0).
            if (Stopwatch.GetElapsedTime(startedAt) < TimeSpan.FromSeconds(1))
            {
                root.RequestAnimationFrame(_ => PlayOpenMotionWhenPositioned(version, target, startedAt));
                return;
            }

            // A host without a configure cannot supply an aligned origin.
            _isOpenMotionActive = false;
            ClearEntryPreparation();
            if (IsCurrentMotion(version, target))
            {
                _shadowHitTest?.Invalidate();
            }
            return;
        }

        _ = PlayOpenMotionAsync(version, target);
    }

    private async Task PlayOpenMotionAsync(long version, Control target)
    {
        var preparation = _entryPreparation;
        _entryPreparation = null;
        try
        {
            Task<MotionResult>? playback;
            using (preparation)
            {
                playback = StartPlayback(version, target, PopupCloseState.Idle);
            }
            if (playback is null)
            {
                if (IsCurrentMotion(version, target) && IsOpen && _closeMotionState == PopupCloseState.Idle)
                {
                    MotionPlayback.CancelAndReset(target);
                }
                return;
            }
            var result = await playback;
            if (IsCurrentMotion(version, target) && result.Outcome == MotionOutcome.NotReady)
            {
                MotionPlayback.CancelAndReset(target);
            }
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?.Log(
                this, "Popup entry motion failed: {Exception}", exception);
            if (IsCurrentMotion(version, target))
            {
                MotionPlayback.CancelAndReset(target);
            }
        }
        finally
        {
            if (version == _motionVersion)
            {
                _isOpenMotionActive = false;
                _activeDefaultOrigin = null;
                _shadowHitTest?.Invalidate();
            }
        }
    }

    private async Task PlayCloseMotionAndCloseAsync(long version, Control target)
    {
        if (!IsCurrentMotion(version, target) || _closeMotionState != PopupCloseState.Pending)
        {
            return;
        }
        CloseMotionState = PopupCloseState.Playing;
        try
        {
            var playback = StartPlayback(version, target, PopupCloseState.Playing);
            if (playback is null)
            {
                if (IsCurrentMotion(version, target) && _closeMotionState == PopupCloseState.Playing)
                {
                    QueueFinalClose(version, target);
                }
                return;
            }
            var result = await playback;
            if (!IsCurrentMotion(version, target) || _closeMotionState != PopupCloseState.Playing)
            {
                return;
            }
            if (result.Outcome != MotionOutcome.NotReady && (!result.IsCompleted || !Motion.IsCurrent(target, result)))
            {
                CloseMotionState = PopupCloseState.Idle;
                _shadowHitTest?.Invalidate();
                return;
            }
        }
        catch (Exception exception)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, AtomUILogArea.Control)?.Log(
                this, "Popup exit motion failed: {Exception}", exception);
        }
        if (!IsCurrentMotion(version, target) || _closeMotionState != PopupCloseState.Playing)
        {
            return;
        }
        QueueFinalClose(version, target);
    }

    private void QueueFinalClose(long version, Control target)
    {
        CloseMotionState = PopupCloseState.Completing;
        Dispatcher.Post(() =>
        {
            if (IsCurrentMotion(version, target) && _closeMotionState == PopupCloseState.Completing)
            {
                Close();
            }
        });
    }

    private AbstractMotion ResolvePlaybackMotion(AbstractMotion motion)
    {
        if (motion is not IPlacementAwareMotion popupMotion)
        {
            _activeDefaultOrigin = null;
            return motion;
        }

        // Preparation consumes only a value snapshot. It neither mutates the
        // owner's definition nor creates a geometry subscription or back-binding.
        var resolved = popupMotion.Resolve(GetMotionGeometry(), _activeDefaultOrigin);
        _activeDefaultOrigin = resolved.Origin;
        return resolved;
    }

    private Task<MotionResult>? StartPlayback(long version, Control target, PopupCloseState phase)
    {
        // Either layout pass can re-enter the popup, replace the host or change its motion definition.
        AbstractMotion? CurrentDefinition()
        {
            if (!IsCurrentMotion(version, target) || _closeMotionState != phase || !CanPlayMotion)
            {
                return null;
            }
            return phase == PopupCloseState.Playing ? CloseMotion : IsOpen ? OpenMotion : null;
        }

        target.UpdateLayout();
        if (CurrentDefinition() is not { } definition)
        {
            return null;
        }

        var playback = ResolvePlaybackMotion(definition);
        PrepareMotionMargin(version, target, definition, playback);
        if (CurrentDefinition() is not { } latest)
        {
            return null;
        }
        if (!ReferenceEquals(definition, latest))
        {
            playback = ResolvePlaybackMotion(latest);
        }
        return playback.PlayWithFallbackAsync(target, MotionDuration, CancellationToken.None);
    }

    private void PrepareMotionMargin(long version, Control target, AbstractMotion definition, AbstractMotion playbackMotion)
    {
        if (definition is not IPlacementAwareMotion ||
            playbackMotion is not (ZoomBigInMotion or ZoomBigOutMotion) ||
            TopLevel.GetTopLevel(target) is not PopupRoot root)
        {
            return;
        }

        var required = PopupUtils.CalculateZoomMotionMargin(target.Bounds.Size,
            playbackMotion.Origin.GetValueOrDefault(RelativePoint.Center).ToPixels(target.Bounds.Size), root.RenderScaling);
        var current = MotionMargin;
        // Grow before a new action; do not shrink/release the physical buffer
        // until this host closes. Reversals use their retained playback origin.
        var margin = new Thickness(Math.Max(current.Left, required.Left), Math.Max(current.Top, required.Top),
            Math.Max(current.Right, required.Right), Math.Max(current.Bottom, required.Bottom));
        if (margin == current)
        {
            return;
        }
        MotionMargin = margin;
        if (!IsCurrentMotion(version, target))
        {
            return;
        }
        UpdateMotionHostSizing(root);
        target.UpdateLayout();
    }

    private void UpdateMotionHostSizing(PopupRoot root)
    {
        // Avalonia copies the Popup constraints to its host at LocalValue.
        // The runtime native allocation is therefore not expressible as a
        // theme default; add only the buffer while preserving inherited scale.
        var scale = root.Transform as ScaleTransform;
        var scaleX = scale?.ScaleX ?? 1;
        var scaleY = scale?.ScaleY ?? 1;
        var margin = MotionMargin;
        var horizontal = margin.Left + margin.Right;
        var vertical = margin.Top + margin.Bottom;
        root.SetCurrentValue(WidthProperty, Width * scaleX + horizontal);
        root.SetCurrentValue(MinWidthProperty, MinWidth * scaleX + horizontal);
        root.SetCurrentValue(MaxWidthProperty, MaxWidth * scaleX + horizontal);
        root.SetCurrentValue(HeightProperty, Height * scaleY + vertical);
        root.SetCurrentValue(MinHeightProperty, MinHeight * scaleY + vertical);
        root.SetCurrentValue(MaxHeightProperty, MaxHeight * scaleY + vertical);
    }

    private void FinishMotion(bool closeImmediately)
    {
        if (_motionTarget is not { } target)
        {
            return;
        }
        var closing = IsPlayingCloseMotion;
        var version = CancelMotion();
        if (version != _motionVersion)
        {
            return;
        }
        // Retire playback but keep this still-mounted surface as
        // the target of a later close/re-enable. Cleanup may have replaced it.
        _motionTarget = target;
        if (closing && IsPlayingCloseMotion)
        {
            if (closeImmediately)
            {
                CloseMotionState = PopupCloseState.Completing;
                Close();
            }
            else
            {
                QueueFinalClose(version, target);
            }
        }
        _shadowHitTest?.Invalidate();
    }

    private PlacementMotionContext GetMotionGeometry()
    {
        var placement = Placement;
        var bounds = default(Rect);
        var anchorBounds = default(Rect);
        var hasAlignment = false;
        var radius = 0d;
        if (_motionTarget is { } surface)
        {
            _motionFrame ??= surface.GetVisualDescendants().OfType<ShadowsAwareContainer>().FirstOrDefault();
            var shape = _motionFrame?.GetContentShape(surface);
            bounds = shape?.Body ?? new Rect(surface.Bounds.Size);
            // The origin inset follows the radius the frame actually draws, so Control-level corner overrides
            // (Controls[ToolTip].ToolTipCornerRadius, popover radii) are honoured instead of the scope-root
            // BorderRadius Tokens.
            radius = (shape?.CornerRadius ?? _motionFrame?.CornerRadius ?? default).TopLeft;
            if (PopupUtils.IsCanonicalAnchorPlacementMode(placement) &&
                ResolvePlacementAnchor() is { } anchor && anchor.IsAttachedToVisualTree() && surface.IsAttachedToVisualTree())
            {
                // Cross-root geometry is a value snapshot, never a retained anchor.
                var topLeft = surface.PointToClient(anchor.PointToScreen(default));
                var bottomRight = surface.PointToClient(anchor.PointToScreen(new Point(anchor.Bounds.Width, anchor.Bounds.Height)));
                anchorBounds = new Rect(topLeft, bottomRight);
                hasAlignment = true;
            }
        }
        return new PlacementMotionContext(placement, IsHorizontalFlipped, IsVerticalFlipped,
            FlowDirection, bounds, anchorBounds, hasAlignment, radius,
            TemplatedParent is MenuItem { SemanticLevel: MenuSemanticLevel.None },
            IsTopNavFlyout());
    }

    // The flyout of a TopNav row item slides down below the row. Its FlyoutHost anchors the flyout at the header
    // declared in the TopNavItem template, so the placement target is a template part of the item. The popup of a
    // nested NavFlyoutItem has no PlacementTarget, so the predicate is false for every cascading level.
    // The predicate is true for any popup placed at a TopNavItem template part; that is harmless because only the
    // navigation-menu motion reads IsHorizontalMenu.
    private bool IsTopNavFlyout()
    {
        return PlacementTarget is { TemplatedParent: TopNavItem };
    }

    private long CancelMotion()
    {
        var version = ++_motionVersion;
        var target = _motionTarget;
        var preparation = _entryPreparation;
        _motionTarget = null;
        _motionFrame = null;
        _entryPreparation = null;
        _isOpenMotionActive = false;
        _activeDefaultOrigin = null;
        Exception? failure = null;
        try
        {
            if (target is not null)
            {
                MotionPlayback.CancelAndReset(target);
            }
        }
        catch (Exception exception)
        {
            failure = exception;
        }
        try
        {
            preparation?.Dispose();
        }
        catch (Exception cleanup) when (failure is not null)
        {
            throw new AggregateException("Popup motion cleanup failed.", failure, cleanup);
        }
        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }
        return version;
    }

    private void ClearEntryPreparation()
    {
        var preparation = _entryPreparation;
        _entryPreparation = null;
        preparation?.Dispose();
    }

    private bool IsCurrentMotion(long version, Control target) =>
        version == _motionVersion && ReferenceEquals(target, _motionTarget);
}
