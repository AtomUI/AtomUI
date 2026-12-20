using System.Runtime.CompilerServices;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal enum FeedbackStackMode
{
    Message,
    Notification
}

/// <summary>
/// Steady-state allocation-free layout primitive shared by transient feedback hosts.
/// Children are ordered from oldest to newest.
/// </summary>
internal sealed class FeedbackStackPanel : Panel
{
    #region 公共属性定义

    public static readonly AttachedProperty<double> StackClipProgressProperty =
        AvaloniaProperty.RegisterAttached<FeedbackStackPanel, Control, double>("StackClipProgress");

    #endregion

    #region 内部协作 API

    internal const double ExpandedGap = 16;

    internal static double ResolveX(NotificationPosition position, FlowDirection direction, double remainingWidth)
    {
        var isRtl = direction == FlowDirection.RightToLeft;
        return position switch
        {
            NotificationPosition.TopRight or NotificationPosition.BottomRight => isRtl ? 0 : remainingWidth,
            NotificationPosition.TopCenter or NotificationPosition.BottomCenter => remainingWidth / 2,
            _ => isRtl ? remainingWidth : 0
        };
    }

    internal static bool IsBottomPosition(NotificationPosition position)
    {
        return position is NotificationPosition.BottomLeft or
            NotificationPosition.BottomCenter or
            NotificationPosition.BottomRight;
    }

    #endregion

    private const double CollapsedOffset = 8;
    private const double CollapsedClipOverflow = 48;
    private static readonly ITransform FullTransform = BuildTransform(1, 0);

    private static readonly AttachedProperty<bool> StackClipIsBottomProperty =
        AvaloniaProperty.RegisterAttached<FeedbackStackPanel, Control, bool>("StackClipIsBottom");

    private readonly ConditionalWeakTable<Control, CachedProjection> _projections = new();
    private FeedbackStackPresenter? _owner;
    private int _activeCount;
    private int _collapsedLayers;
    private bool? _lastArrangedCollapsed;
    private bool _hasActiveTransitionSnapshots;

    static FeedbackStackPanel()
    {
        // A transition can publish its animated value inside the base-value notification.
        // Read the effective value so the outer notification cannot overwrite that frame.
        StackClipProgressProperty.Changed.AddClassHandler<Control>(static (control, _) =>
            UpdateStackClipGeometry(control, control.GetValue(StackClipProgressProperty)));
        StackClipIsBottomProperty.Changed.AddClassHandler<Control>(static (control, _) =>
            UpdateStackClipGeometry(control, control.GetValue(StackClipProgressProperty)));

        AffectsArrange<FeedbackStackPanel>(FlowDirectionProperty);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _owner = this.FindAncestorOfType<FeedbackStackPresenter>();
        InvalidateMeasure();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseAllTransitionSnapshots();
        _lastArrangedCollapsed = null;
        _owner = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = 0d;
        var height = 0d;
        var latest = default(Size);
        var count = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            child.Measure(availableSize);
            if (IsActive(child))
            {
                count++;
                latest = child.DesiredSize;
                width = Math.Max(width, latest.Width);
                height += latest.Height;
            }
        }

        // Closing a card invalidates its parent measure even if the total extent stays the same.
        // Arrange consumes this measurement, including the same threshold decision.
        _activeCount = count;
        var threshold = Math.Max(1, _owner?.StackThreshold ?? 3);
        var collapsed = _owner is { IsStackEnabled: true, IsStackInteraction: false } && count > threshold;
        var isMessage = _owner?.StackMode == FeedbackStackMode.Message;
        _collapsedLayers = collapsed ? (isMessage ? 1 : Math.Min(3, threshold)) : 0;
        if (isMessage)
        {
            _owner!.UpdateBackplates(collapsed, latest, count);
        }

        if (!collapsed)
        {
            return new Size(width, height + ExpandedGap * Math.Max(0, count - 1));
        }
        if (isMessage)
        {
            return new Size(latest.Width, latest.Height + 2 * CollapsedOffset);
        }

        // Only visible layers contribute width. The far edge advances once per threshold layer,
        // including layers beyond the three painted cards.
        width = 0;
        for (int i = Children.Count - 1, depth = 0; i >= 0 && depth < _collapsedLayers; i--)
        {
            var child = Children[i];
            if (IsActive(child))
            {
                width = Math.Max(width, child.DesiredSize.Width);
                depth++;
            }
        }
        return new Size(width, latest.Height + (threshold - 1) * CollapsedOffset);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var position = _owner?.Position ?? NotificationPosition.TopCenter;
        var isBottom = IsBottomPosition(position);
        var motion = _owner?.IsMotionEnabled ?? true;
        var useClip = _owner is { StackMode: FeedbackStackMode.Notification, IsStackEnabled: true };
        var collapsed = _collapsedLayers > 0;
        var collapseNotifications = collapsed && useClip;
        var capture = collapseNotifications && motion && _lastArrangedCollapsed == false;
        if (!collapseNotifications || !motion)
        {
            ReleaseAllTransitionSnapshots();
        }

        var progressVisibilityChanged = false;
        var edge = 0d;
        var depth = 0;
        for (var i = Children.Count - 1; i >= 0; i--)
        {
            var child = Children[i];
            if (!IsActive(child))
            {
                ArrangeInactive(child, finalSize, isBottom);
                continue;
            }

            var size = child.DesiredSize;
            var visible = !collapsed || depth < _collapsedLayers;
            var scale = collapseNotifications ? 1 - Math.Min(depth, 2) * 0.06 : 1;
            var offset = edge;
            if (collapseNotifications)
            {
                // Back layers align their far edges even for cards of different heights.
                offset = depth == 0 ? 0 : edge + CollapsedOffset - size.Height;
                edge = offset + size.Height;
            }
            else if (!collapsed || !motion)
            {
                // Hidden messages still need a valid expanded slot when motion is off.
                edge += size.Height + ExpandedGap;
            }

            var projection = GetProjection(child);
            var moved = projection.HasLayout &&
                        (!MathUtils.AreClose(projection.Scale, scale, 0.0001) ||
                         !MathUtils.AreClose(projection.EdgeOffset, offset, 0.0001));
            if (_hasActiveTransitionSnapshots && (moved || !visible))
            {
                // An insertion or removal can replace the target before the previous matrix is reached.
                ReleaseTransitionSnapshot(child);
            }
            var snapshot = capture && moved && visible ? child as IFeedbackStackTransitionSnapshotItem : null;
            var started = snapshot?.TryBeginStackCollapseSnapshot() == true;

            projection.HasLayout = true;
            projection.Scale = scale;
            projection.EdgeOffset = offset;
            projection.IsVisible = visible;
            projection.ZIndex = Math.Max(0, (collapsed ? _collapsedLayers : _activeCount) - depth);

            var transform = ArrangeCard(child, finalSize, isBottom, projection);
            if (child is IFeedbackStackItem { IsProgressVisible: true } item && item.IsStackVisible != visible)
            {
                progressVisibilityChanged = true;
            }
            SetVisibility(child, visible);
            SetClip(child, projection, useClip, collapseNotifications && depth > 0, isBottom, size, motion);
            if (started)
            {
                _hasActiveTransitionSnapshots = true;
                snapshot!.ArmStackCollapseSnapshot(transform);
            }
            depth++;
        }
        _lastArrangedCollapsed = collapsed;
        if (progressVisibilityChanged)
        {
            // The scheduler may be asleep until the next deadline. Recheck once for the entire layout.
            _owner?.NotifyProgressVisibilityChanged();
        }
        return finalSize;
    }

    private static bool IsActive(Control child)
    {
        return child is not IFeedbackStackItem item || (!item.IsClosing && !item.IsClosed);
    }

    private void ArrangeInactive(Control child, Size finalSize, bool isBottom)
    {
        ReleaseTransitionSnapshot(child);
        if (child is IFeedbackStackItem { IsClosing: true, IsClosed: false } &&
            _projections.TryGetValue(child, out var projection) &&
            projection.HasLayout)
        {
            ArrangeCard(child, finalSize, isBottom, projection);
            SetVisibility(child, projection.IsVisible, isHitTestVisible: false);
            return;
        }

        SetVisibility(child, false);
        child.Clip = null;
        SetTransform(child, FullTransform, isBottom);
    }

    private ITransform ArrangeCard(Control child, Size finalSize, bool isBottom, CachedProjection projection)
    {
        var size = child.DesiredSize;
        var motion = _owner?.IsMotionEnabled ?? true;
        var offset = isBottom ? -projection.EdgeOffset : projection.EdgeOffset;
        var anchor = isBottom ? finalSize.Height - size.Height : 0;
        var transform = ResolveTransform(projection.Scale, motion ? offset : 0, projection);
        var x = ResolveX(_owner?.Position ?? NotificationPosition.TopCenter, FlowDirection, finalSize.Width - size.Width);
        child.Arrange(new Rect(x,
            motion ? anchor : anchor + offset, size.Width, size.Height));
        SetTransform(child, transform, isBottom);
        if (child.ZIndex != projection.ZIndex)
        {
            child.ZIndex = projection.ZIndex;
        }
        return transform;
    }

    private static void SetVisibility(Control child, bool isVisible, bool? isHitTestVisible = null)
    {
        if (child is IFeedbackStackItem item)
        {
            item.IsStackVisible = isVisible;
        }
        var hitTest = isHitTestVisible ?? isVisible;
        if (child.IsHitTestVisible != hitTest)
        {
            child.IsHitTestVisible = hitTest;
        }
    }

    private CachedProjection GetProjection(Control child)
    {
        return _projections.GetValue(child, static _ => new CachedProjection());
    }

    private static void SetClip(
        Control child,
        CachedProjection projection,
        bool useStackClip,
        bool clipBackLayer,
        bool isBottom,
        Size size,
        bool isMotionEnabled)
    {
        if (!useStackClip)
        {
            projection.HasClipGeometryState = false;
            if (isMotionEnabled)
            {
                projection.IsClipMotionEnabled = true;
                SetStackClipProgress(child, projection, 0);
                // A tall back card can start above the front card. Keep its crop until the
                // expansion has moved it out from behind the stack.
                if (projection.ClipGeometry is not null && child.GetValue(StackClipProgressProperty) > 0)
                {
                    return;
                }
            }
            else
            {
                projection.IsClipMotionEnabled = false;
                projection.ClipProgress = 0;
                if (child.GetValue(StackClipProgressProperty) != 0)
                {
                    child.SetValue(StackClipProgressProperty, 0);
                }
            }
            if (child.Clip is not null && ReferenceEquals(child.Clip, projection.ClipGeometry))
            {
                child.Clip = null;
            }
            return;
        }

        var targetProgress = clipBackLayer ? 0.5 : 0;
        if (projection.ClipGeometry is null)
        {
            var initialProgress = isMotionEnabled
                ? child.GetValue(StackClipProgressProperty)
                : targetProgress;
            projection.ClipGeometry = new RectangleGeometry(
                CreateStackClipRect(size, isBottom, initialProgress));
            if (!isMotionEnabled)
            {
                projection.ClipProgress = targetProgress;
            }
            projection.ClipSize = size;
            projection.ClipIsBottom = isBottom;
            projection.HasClipGeometryState = true;
        }
        if (!ReferenceEquals(child.Clip, projection.ClipGeometry))
        {
            child.Clip = projection.ClipGeometry;
        }

        if (child.GetValue(StackClipIsBottomProperty) != isBottom)
        {
            child.SetCurrentValue(StackClipIsBottomProperty, isBottom);
        }

        if (!isMotionEnabled)
        {
            projection.IsClipMotionEnabled = false;
            if (!projection.HasClipGeometryState ||
                projection.ClipSize != size ||
                projection.ClipIsBottom != isBottom ||
                Math.Abs(projection.ClipProgress - targetProgress) >= 0.0001)
            {
                projection.ClipGeometry.Rect = CreateStackClipRect(size, isBottom, targetProgress);
            }
            projection.ClipProgress = targetProgress;
            projection.ClipSize = size;
            projection.ClipIsBottom = isBottom;
            projection.HasClipGeometryState = true;
            // Keep the future animation base aligned with the immediate geometry. Otherwise
            // re-enabling motion can replay an old collapsed clip over an expanded card.
            if (child.GetValue(StackClipProgressProperty) != targetProgress)
            {
                child.SetValue(StackClipProgressProperty, targetProgress);
            }
            return;
        }

        if (!projection.IsClipMotionEnabled)
        {
            projection.IsClipMotionEnabled = true;
            projection.ClipProgress = -1;
        }
        if (!projection.HasClipGeometryState ||
            projection.ClipSize != size ||
            projection.ClipIsBottom != isBottom)
        {
            projection.ClipGeometry.Rect = CreateStackClipRect(
                size,
                isBottom,
                child.GetValue(StackClipProgressProperty));
        }
        projection.ClipSize = size;
        projection.ClipIsBottom = isBottom;
        projection.HasClipGeometryState = true;
        SetStackClipProgress(child, projection, targetProgress);
    }

    private static void SetStackClipProgress(Control child, CachedProjection projection, double progress)
    {
        if (Math.Abs(projection.ClipProgress - progress) < 0.0001)
        {
            return;
        }

        projection.ClipProgress = progress;
        // The panel owns this internal target. SetCurrentValue only overrides the current
        // value entry; replacing that entry with a transition can restore the old default.
        child.SetValue(StackClipProgressProperty, progress);
    }

    private static void UpdateStackClipGeometry(Control control, double progress)
    {
        if (control.Clip is not RectangleGeometry geometry)
        {
            return;
        }

        if (progress == 0 && control.Parent is FeedbackStackPresenter { IsStackEnabled: false })
        {
            control.Clip = null;
            return;
        }
        geometry.Rect = CreateStackClipRect(
            control.Bounds.Size,
            control.GetValue(StackClipIsBottomProperty),
            progress);
    }

    private static Rect CreateStackClipRect(Size size, bool isBottom, double progress)
    {
        var interpolation = Math.Clamp(progress, 0, 0.5) * 2;
        // Reveal the covered half of the card first, then its shadow. Interpolating the fixed
        // shadow allowance together with the content makes the crop outrun short cards.
        var inset = interpolation >= 0.5
            ? size.Height * (interpolation - 0.5)
            : CollapsedClipOverflow * (2 * interpolation - 1);
        var top = isBottom ? -CollapsedClipOverflow : inset;
        var bottom = size.Height - (isBottom ? inset : -CollapsedClipOverflow);
        return new Rect(
            -CollapsedClipOverflow,
            top,
            size.Width + 2 * CollapsedClipOverflow,
            bottom - top);
    }

    private static void SetTransform(Control child, ITransform transform, bool isBottom)
    {
        if (!ReferenceEquals(child.RenderTransform, transform))
        {
            child.RenderTransform = transform;
        }
        var origin = new RelativePoint(0.5, isBottom ? 0 : 1, RelativeUnit.Relative);
        if (child.RenderTransformOrigin != origin)
        {
            child.RenderTransformOrigin = origin;
        }
    }

    private static ITransform ResolveTransform(double scale, double translateY, CachedProjection projection)
    {
        return Math.Abs(scale - 1) < 0.0001 && Math.Abs(translateY) < 0.0001
            ? FullTransform
            : projection.GetOrCreateTransform(scale, translateY);
    }

    private void ReleaseAllTransitionSnapshots()
    {
        if (!_hasActiveTransitionSnapshots)
        {
            return;
        }

        for (var i = 0; i < Children.Count; i++)
        {
            ReleaseTransitionSnapshot(Children[i]);
        }
        _hasActiveTransitionSnapshots = false;
    }

    private static void ReleaseTransitionSnapshot(Control child)
    {
        (child as IFeedbackStackTransitionSnapshotItem)?.ReleaseStackTransitionSnapshot();
    }

    private static ITransform BuildTransform(double scale, double translateY)
    {
        var builder = new TransformOperations.Builder(2);
        builder.AppendScale(scale, scale);
        builder.AppendTranslate(0, translateY);
        return builder.Build();
    }

    private sealed class CachedProjection
    {
        private double _primaryScale;
        private double _primaryTranslateY;
        private ITransform? _primaryTransform;
        private double _secondaryScale;
        private double _secondaryTranslateY;
        private ITransform? _secondaryTransform;

        internal bool HasLayout { get; set; }
        internal double Scale { get; set; }
        internal double EdgeOffset { get; set; }
        internal bool IsVisible { get; set; }
        internal int ZIndex { get; set; }
        internal double ClipProgress { get; set; } = -1;
        internal bool IsClipMotionEnabled { get; set; }
        internal RectangleGeometry? ClipGeometry { get; set; }
        internal Size ClipSize { get; set; }
        internal bool ClipIsBottom { get; set; }
        internal bool HasClipGeometryState { get; set; }

        internal ITransform GetOrCreateTransform(double scale, double translateY)
        {
            if (_primaryTransform is not null && Matches(_primaryScale, _primaryTranslateY, scale, translateY))
            {
                return _primaryTransform;
            }

            if (_secondaryTransform is not null &&
                Matches(_secondaryScale, _secondaryTranslateY, scale, translateY))
            {
                return _secondaryTransform;
            }

            var next = BuildTransform(scale, translateY);
            if (_secondaryTransform is not null)
            {
                _primaryScale = _secondaryScale;
                _primaryTranslateY = _secondaryTranslateY;
                _primaryTransform = _secondaryTransform;
            }
            _secondaryScale = scale;
            _secondaryTranslateY = translateY;
            _secondaryTransform = next;
            return next;
        }

        private static bool Matches(double cachedScale, double cachedTranslateY, double scale, double translateY)
        {
            return Math.Abs(cachedScale - scale) < 0.0001 &&
                   Math.Abs(cachedTranslateY - translateY) < 0.0001;
        }
    }
}
