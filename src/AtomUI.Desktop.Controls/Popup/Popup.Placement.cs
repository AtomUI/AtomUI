using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Media;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input.TextInput;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class Popup
{
    private bool IsEnhancedPlacementEnabled =>
        PlacementStrategy == PopupPlacementStrategy.Enhanced && Placement != PlacementMode.Custom;

    private bool IsNativeOverlayPlacementEnabled =>
        PlacementStrategy == PopupPlacementStrategy.Native && _hasRaisedOpened && IsUsingOverlayLayer &&
        (_openTopLevel is Window { IsCsdEnabled: true } || IsOverlayHeightConstrainedToAnchor) &&
        (Placement is PlacementMode.AnchorAndGravity or PlacementMode.Center ||
         PopupUtils.IsCanonicalAnchorPlacementMode(Placement));

    private PlacementMode HostPlacement =>
        IsEnhancedPlacementEnabled || IsNativeOverlayPlacementEnabled ? PlacementMode.Custom : Placement;

    private void UpdateHostPlacement()
    {
        _pointerPlacementAnchor = null;
        var previous = base.Placement;
        var previousCallback = CustomPopupPlacementCallback;
        CoerceValue(CustomPopupPlacementCallbackProperty);
        CoerceValue(Avalonia.Controls.Primitives.Popup.PlacementProperty);
        // Internally positioned directions share the same host mode. Restoring a caller's Custom callback
        // already requests a position update through its own property change.
        if (_hasRaisedOpened && previous == base.Placement &&
            (Placement != PlacementMode.Custom || previousCallback == CustomPopupPlacementCallback))
        {
            this.HandlePositionChange();
        }
        if (!IsEnhancedPlacementEnabled && !IsNativeOverlayPlacementEnabled)
        {
            (_motionTarget as PopupSurface)?.SetOverlayHeightConstraint(false);
        }
        if (!IsEnhancedPlacementEnabled)
        {
            HorizontalSlide = 0;
            IsHorizontalFlipped = false;
            IsVerticalFlipped = false;
        }
    }

    private void HandleNativeOverlayPlacement(CustomPopupPlacement placement)
    {
        // Keep native offsets and constraints when sizing an overlay against its anchor.
        var (anchor, gravity) = Placement switch
        {
            PlacementMode.AnchorAndGravity => (PlacementAnchor, PlacementGravity),
            PlacementMode.Center => (PopupAnchor.None, PopupGravity.None),
            _ => PlacementGeometry.GetAnchorAndGravity(Placement)
        };
        var mirror = (_popupHost?.FlowDirection ?? FlowDirection) == FlowDirection.RightToLeft;
        placement.Anchor = mirror ? PlacementGeometry.FlipX(anchor) : anchor;
        placement.Gravity = mirror ? PlacementGeometry.FlipX(gravity) : gravity;
        var edge = PopupUtils.CalculateArrowPosition(Placement, anchor, gravity);
        var vertical = edge is { } side && AbstractArrowDecoratedBox.GetDirection(side) is Direction.Top or Direction.Bottom;
        UpdateOverlayHeightConstraint(edge.HasValue, vertical ? PopupUtils.GetVerticalAnchor(placement) : null);
        PopupUtils.CalculateOverlayAdjustment(placement, applyFrameConstraint: true);
        if (mirror)
        {
            placement.Anchor = PlacementGeometry.FlipX(placement.Anchor);
            placement.Gravity = PlacementGeometry.FlipX(placement.Gravity);
        }
    }

    private void HandleCustomPlacement(CustomPopupPlacement placement)
    {
        var requestedPlacement = Placement;
        var isUseOverlayHost   = _hasRaisedOpened
            ? IsUsingOverlayLayer
            : ShouldUseOverlayLayer || !RuntimePlatform.Features.SupportsNativeWindow;
        var          shadowThickness    = GetPositioningShadowThickness(isUseOverlayHost);
        var          hostDirection      = _popupHost?.FlowDirection ?? FlowDirection;
        var          mirrorHorizontally = hostDirection == FlowDirection.RightToLeft;
        var          physicalPlacement  = mirrorHorizontally
            ? PlacementGeometry.MirrorPlacement(requestedPlacement)
            : requestedPlacement;
        var          physicalShadow     = mirrorHorizontally
            ? new Thickness(shadowThickness.Right, shadowThickness.Top, shadowThickness.Left, shadowThickness.Bottom)
            : shadowThickness;
        var          hOffset            = HorizontalOffset;
        var          vOffset            = VerticalOffset;
        var          marginToAnchor     = MarginToAnchor;
        PopupAnchor  anchor;
        PopupGravity gravity;
        var          target             = ResolvePlacementTarget();
        var          topLevel           = TopLevel.GetTopLevel(target);
        if (requestedPlacement == PlacementMode.Center)
        {
            if (topLevel == null)
            {
                return;
            }

            // Both hosts accept the owning window's client rectangle in logical coordinates.
            placement.AnchorRectangle = new Rect(default, topLevel.ClientSize);
            anchor  = PopupAnchor.None;
            gravity = PopupGravity.None;
        }
        else
        {
            if (target is null)
            {
                return;
            }

            if (requestedPlacement == PlacementMode.Pointer)
            {
                if (topLevel == null)
                {
                    return;
                }

                var position = _pointerPlacementAnchor ??= topLevel.PointToClient(topLevel.GetLastPointerPosition() ?? default);
                placement.AnchorRectangle = new Rect(position, new Size(1, 1));
                anchor                    = PopupAnchor.TopLeft;
                gravity                   = PopupGravity.BottomRight;
                if (mirrorHorizontally)
                {
                    anchor = PlacementGeometry.FlipX(anchor);
                    gravity = PlacementGeometry.FlipX(gravity);
                }
            }
            else
            {
                if (requestedPlacement == PlacementMode.AnchorAndGravity)
                {
                    anchor = mirrorHorizontally ? PlacementGeometry.FlipX(PlacementAnchor) : PlacementAnchor;
                    gravity = mirrorHorizontally ? PlacementGeometry.FlipX(PlacementGravity) : PlacementGravity;
                }
                else
                {
                    (anchor, gravity) = PlacementGeometry.GetAnchorAndGravity(physicalPlacement);
                }
                if (VerticalPlacementFrame is { } frame &&
                    target.GetPresentationSource()?.RootVisual is { } root &&
                    frame.TransformToVisual(root) is { } transform)
                {
                    // The active input supplies the horizontal anchor. Use the frame's
                    // top and bottom edges before constraint handling chooses a side.
                    var frameBounds = new Rect(frame.Bounds.Size).TransformToAABB(transform);
                    placement.AnchorRectangle = placement.AnchorRectangle.WithY(frameBounds.Y).WithHeight(frameBounds.Height);
                }
            }

            // Keep empty bounds while the arrow is hidden or the part is unavailable: a popup in its own window
            // keeps the full shadow on the side that faces the anchor, and ApplyCustomPlacement falls back to the
            // full shadow thickness (see PopupUtils.GetAnchorSideResidualShadow).
            var arrowIndicatorLayoutBounds = default(Rect);
            if (Child is IArrowAwareShadowMaskInfoProvider provider &&
                PopupUtils.CanEnabledArrow(requestedPlacement, anchor, gravity))
            {
                // The first placement can precede the presenter's template. Keep a valid constrained layout
                // intact on subsequent requests, including the position assigned by the shadow frame.
                if (Child is TemplatedControl presenter && provider.GetArrowDecoratedBox() is null)
                {
                    presenter.ApplyTemplate();
                }

                if (provider.GetArrowDecoratedBox() is { IsArrowVisible: true } box)
                {
                    if (!Child.IsMeasureValid)
                    {
                        Child.Measure(Size.Infinity);
                    }
                    if (!Child.IsArrangeValid)
                    {
                        Child.Arrange(new Rect(Child.Bounds.Position, Child.DesiredSize));
                    }

                    arrowIndicatorLayoutBounds = box.ArrowIndicatorLayoutBounds;
                    if (IsPointAtCenter && arrowIndicatorLayoutBounds != default)
                    {
                        var delta = PopupUtils.CalculatePointAtCenterDelta(
                            _decorationAnchor?.Anchor ?? target, box, requestedPlacement, anchor, gravity);
                        hOffset += mirrorHorizontally ? -delta.X : delta.X;
                        vOffset += delta.Y;
                    }
                }
            }
            var (flipX, flipY, slideX) = PopupUtils.ApplyCustomPlacement(
                placement,
                physicalPlacement,
                isUseOverlayHost,
                hOffset,
                vOffset,
                marginToAnchor,
                physicalShadow,
                anchor,
                gravity,
                arrowIndicatorLayoutBounds,
                PlacementTargetGap,
                out var verticalAnchor);

            // Avalonia mirrors anchor and gravity after this callback. Offsets and rectangles are already physical.
            if (mirrorHorizontally)
            {
                placement.Anchor = PlacementGeometry.FlipX(placement.Anchor);
                placement.Gravity = PlacementGeometry.FlipX(placement.Gravity);
            }
            UpdateOverlayHeightConstraint(isUseOverlayHost, verticalAnchor);
            HorizontalSlide = slideX;
            NotifyFlipped(flipX, flipY);
            CustomPlacementCallback?.Invoke(placement, shadowThickness, marginToAnchor, isUseOverlayHost, flipX, flipY);
            return;
        }

        // Center reaches this point: AnchorRectangle is already the whole window client area, and the positioner
        // with Anchor/Gravity=None centers the popup automatically.
        // Centering never flips, so only the Offset is set and the flip result is reported as (false, false).
        placement.Anchor  = anchor;
        placement.Gravity = gravity;
        placement.Offset  = new Point(hOffset, vOffset);
        (_motionTarget as PopupSurface)?.SetOverlayHeightConstraint(false);
        HorizontalSlide = 0;
        NotifyFlipped(false, false);
        CustomPlacementCallback?.Invoke(placement, shadowThickness, marginToAnchor, isUseOverlayHost, false, false);
    }

    private void UpdateOverlayHeightConstraint(bool isOverlay, (double Top, double Bottom)? verticalAnchor)
    {
        var enabled = isOverlay && IsOverlayHeightConstrainedToAnchor &&
                      (PlacementConstraintAdjustment & PopupPositionerConstraintAdjustment.ResizeY) != 0;
        (_motionTarget as PopupSurface)?.SetOverlayHeightConstraint(enabled, enabled ? verticalAnchor : null);
    }

    private void NotifyFlipped(bool horizontalFlipped, bool verticalFlipped)
    {
        IsHorizontalFlipped = horizontalFlipped;
        IsVerticalFlipped   = verticalFlipped;
        PositionFlipped?.Invoke(this, new PopupFlippedEventArgs(horizontalFlipped, verticalFlipped));
    }

    private Thickness GetPositioningShadowThickness(bool isUseOverlayHost)
    {
        return (isUseOverlayHost ? OverlayHostShadow : PopupRootShadow).Thickness();
    }

    // The target Avalonia resolves the host from. During a decoration redirect this is the owning TopLevel.
    private Control? ResolvePlacementTarget()
    {
        return PlacementTarget ?? this.FindLogicalAncestorOfType<Control>();
    }

    // The control the popup is actually placed against, also while a decoration redirect is active.
    private Control? ResolvePlacementAnchor()
    {
        return _decorationAnchor?.Anchor ?? ResolvePlacementTarget();
    }

    private void RedirectDecorationAnchor()
    {
        if (_decorationAnchor is not null ||
            DetachedTitleBarPopupSupport.AnchorRedirect.TryCreate(this, ResolvePlacementTarget()) is not { } redirect)
        {
            return;
        }

        // Publish the anchor before PlacementTarget changes, so the placement and pinned-open trackers keep
        // following the anchor instead of switching to the TopLevel.
        _decorationAnchor = redirect;
        redirect.Apply();
    }

    private void ReleaseDecorationAnchor()
    {
        var redirect = _decorationAnchor;
        _decorationAnchor = null;
        redirect?.Dispose();
    }

    private void CancelPendingDirectionPlacement()
    {
        _pendingDirectionPlacement?.Abort();
        _pendingDirectionPlacement = null;
    }

    private void HandlePlacementHostDirectionChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != FlowDirectionProperty || _pendingDirectionPlacement is not null)
        {
            return;
        }

        // Wait for inherited direction changes and the anchor's mirrored layout to settle.
        _pendingDirectionPlacement = Dispatcher.InvokeAsync(() =>
        {
            _pendingDirectionPlacement = null;
            if (IsOpen && _hasRaisedOpened)
            {
                this.HandlePositionChange();
            }
        }, DispatcherPriority.Loaded);
    }

    private void UpdatePlacementTransformTracker()
    {
        var target = ShouldTrackPlacementTransform()
            ? ResolvePlacementAnchor()
            : null;
        if (ReferenceEquals(_placementTransformTrackingTarget, target))
        {
            return;
        }

        ClearPlacementTransformTracker();
        if (target is null)
        {
            return;
        }

        _placementTransformTrackingTarget = target;
        _placementTransformTracker = TransformTrackingHelper.Track(
            target,
            true,
            HandlePlacementTransformChanged);
    }

    private bool ShouldTrackPlacementTransform()
    {
        if (!IsOpen)
        {
            return false;
        }

        return Placement is not PlacementMode.Pointer and not PlacementMode.Center;
    }

    private void ClearPlacementTransformTracker()
    {
        _placementTransformTracker?.Dispose();
        _placementTransformTracker       = null;
        _placementTransformTrackingTarget = null;
    }

    private void HandlePlacementTransformChanged(Visual target, Matrix? matrix)
    {
        if (IsOpen && ReferenceEquals(_placementTransformTrackingTarget, target))
        {
            if (!IsPlacementTargetVisibleInTopLevel(target, matrix))
            {
                if (IsPopupPinnedOpen)
                {
                    CloseForLifecycle();
                }
                else
                {
                    Close();
                }
                return;
            }

            // A redirected session is placed by PlacementRect; moving it repositions the open popup.
            _decorationAnchor?.Update();
            this.HandlePositionChange();
        }
    }

    private static bool IsPlacementTargetVisibleInTopLevel(Visual target, Matrix? matrix)
    {
        if (matrix is null ||
            target.GetOwningTopLevel() is not { } topLevel)
        {
            return false;
        }

        var targetBounds  = new Rect(default, target.Bounds.Size).TransformToAABB(matrix.Value);
        var visibleBounds = new Rect(default, topLevel.ClientSize);
        if (targetBounds.Width <= 0 || targetBounds.Height <= 0)
        {
            return visibleBounds.Contains(targetBounds.Position);
        }

        return visibleBounds.Intersects(targetBounds);
    }
}
