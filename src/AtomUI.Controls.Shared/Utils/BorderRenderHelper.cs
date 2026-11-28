using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Controls.Utils;

/// <summary>
/// Contains helper methods for rendering a <see cref="Border" />'s background, box shadows, and border to a
/// given context with concentric rounded corners and zero Porter-Duff anti-aliasing seams.
/// </summary>
internal class BorderRenderHelper
{
    internal enum OuterShadowCutoutMode
    {
        OuterEdge,
        Midpoint,
        None
    }

    private bool _useComplexRendering;
    private Geometry? _backgroundGeometryCache;
    private Geometry? _borderGeometryCache;
    private Geometry? _borderOuterGeometryCache;
    private Geometry? _borderMidpointGeometryCache;
    private RoundedRect _borderOuterRoundedRect;
    private RoundedRect _borderInnerRoundedRect;
    private Size _size;
    private Thickness _borderThickness;
    private CornerRadius _sourceCornerRadius;
    private CornerRadius _cornerRadius;
    private BackgroundSizing _backgroundSizing;
    private bool _dashedEnabled;
    private bool _initialized;
    private IPen? _cachedPen;

    private void Update(Size finalSize, Thickness borderThickness, CornerRadius cornerRadius,
                        BackgroundSizing backgroundSizing,
                        bool dashedEnabled)
    {
        // CSS border-radius semantics on the stroke-center box: scaling oversized radii against the
        // stroke-center dimensions keeps outer, center, and inner edges true concentric semicircles
        // across both the simple path and the complex path (e.g. Luma/Maia capsule inputs).
        _sourceCornerRadius = cornerRadius;
        cornerRadius        = RoundRectGeometryBuilder.ScaleCornerRadiusToStrokeCenter(
            cornerRadius, finalSize, borderThickness);
        _size             = finalSize;
        _borderThickness  = borderThickness;
        _cornerRadius     = cornerRadius;
        _backgroundSizing = backgroundSizing;
        _dashedEnabled    = dashedEnabled;
        _initialized      = true;

        var boundRect = new Rect(finalSize);
        _borderMidpointGeometryCache = null;

        if (dashedEnabled ||
            (borderThickness.IsUniform &&
             cornerRadius.IsUniform &&
             backgroundSizing == BackgroundSizing.CenterBorder))
        {
            _backgroundGeometryCache  = null;
            _borderGeometryCache      = null;
            _borderOuterGeometryCache = null;
            _useComplexRendering      = false;

            if (boundRect.Width > 0 && boundRect.Height > 0)
            {
                var borderOuterKeypoints = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
                    boundRect,
                    borderThickness,
                    cornerRadius,
                    BackgroundSizing.OuterBorderEdge);
                var borderInnerKeypoints = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
                    boundRect,
                    borderThickness,
                    cornerRadius,
                    BackgroundSizing.InnerBorderEdge);
                _borderOuterRoundedRect = borderOuterKeypoints.ToRoundedRect();
                _borderInnerRoundedRect = borderInnerKeypoints.ToRoundedRect();
            }
            else
            {
                _borderOuterRoundedRect = default;
                _borderInnerRoundedRect = default;
            }
        }
        else
        {
            _useComplexRendering = true;

            var innerRect = boundRect.Deflate(borderThickness);

            if (innerRect.Width > 0 && innerRect.Height > 0)
            {
                var backgroundOuterKeypoints = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
                    boundRect,
                    borderThickness,
                    cornerRadius,
                    backgroundSizing);

                var backgroundGeometry = new StreamGeometry();
                using (var ctx = backgroundGeometry.Open())
                {
                    RoundRectGeometryBuilder.DrawRoundedCornersRectangle(ctx, ref backgroundOuterKeypoints);
                }

                _backgroundGeometryCache = backgroundGeometry;
            }
            else
            {
                _backgroundGeometryCache = null;
            }

            if (boundRect.Width > 0 && boundRect.Height > 0)
            {
                var borderInnerKeypoints = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
                    boundRect,
                    borderThickness,
                    cornerRadius,
                    BackgroundSizing.InnerBorderEdge);
                var borderOuterKeypoints = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
                    boundRect,
                    borderThickness,
                    cornerRadius,
                    BackgroundSizing.OuterBorderEdge);

                _borderOuterRoundedRect = borderOuterKeypoints.ToRoundedRect();
                _borderInnerRoundedRect = borderInnerKeypoints.ToRoundedRect();

                var borderInnerGeometry = new StreamGeometry();
                using (var ctx = borderInnerGeometry.Open())
                {
                    RoundRectGeometryBuilder.DrawRoundedCornersRectangle(ctx, ref borderInnerKeypoints);
                }

                var borderOuterGeometry = new StreamGeometry();
                using (var ctx = borderOuterGeometry.Open())
                {
                    RoundRectGeometryBuilder.DrawRoundedCornersRectangle(ctx, ref borderOuterKeypoints);
                }

                _borderOuterGeometryCache = borderOuterGeometry;
                _borderGeometryCache =
                    new CombinedGeometry(GeometryCombineMode.Exclude, borderOuterGeometry, borderInnerGeometry);
            }
            else
            {
                _borderOuterRoundedRect   = default;
                _borderInnerRoundedRect   = default;
                _borderOuterGeometryCache = null;
                _borderGeometryCache      = null;
            }
        }
    }

    public void Render(
        DrawingContext context,
        Size finalSize,
        Thickness borderThickness,
        CornerRadius cornerRadius,
        BackgroundSizing backgroundSizing,
        IBrush? background,
        IBrush? borderBrush,
        IReadOnlyList<double>? strokeDashArray = null,
        double strokeDaskOffset = 0.0,
        BoxShadows boxShadows = default)
    {
        if (_size != finalSize
            || _borderThickness != borderThickness
            || _sourceCornerRadius != cornerRadius
            || _backgroundSizing != backgroundSizing
            || _dashedEnabled != (strokeDashArray is { Count: > 0 })
            || !_initialized)
        {
            Update(finalSize, borderThickness, cornerRadius, backgroundSizing, strokeDashArray is { Count: > 0 });
        }

        if (_useComplexRendering)
        {
            var borderIsOpaque = !_dashedEnabled && IsOpaqueBrush(borderBrush);

            if (boxShadows.Count > 0)
            {
                DrawOuterBoxShadows(context, background, borderBrush, boxShadows);
            }

            if (_backgroundGeometryCache != null && background != null)
            {
                // When InnerBorderEdge meets an opaque border, extend the background to the border midpoint
                // (zero inset on zero-thickness sides) so the opaque border completely covers the background edge.
                // This eliminates the Porter-Duff AA seam between background and border, and ensures opaque
                // background + opaque border form a seamless seal over any outer shadow regardless of color.
                var backgroundGeometry =
                    _backgroundSizing == BackgroundSizing.InnerBorderEdge &&
                    borderIsOpaque &&
                    _borderThickness != default
                        ? GetOrCreateMidpointGeometry()
                        : _backgroundGeometryCache;
                context.DrawGeometry(background, null, backgroundGeometry);
            }

            if (boxShadows.HasInsetShadows)
            {
                BoxShadowRenderHelper.DrawInsetShadows(context, _borderInnerRoundedRect, boxShadows);
            }

            if (_borderGeometryCache != null)
            {
                context.DrawGeometry(borderBrush, null, _borderGeometryCache);
            }
        }
        else
        {
            var thickness = _borderThickness.Top;

            PenUtils.TryModifyOrCreate(ref _cachedPen, borderBrush, thickness, strokeDashArray, strokeDaskOffset);

            var rect = new Rect(_size);
            if (!MathUtils.IsZero(thickness))
            {
                rect = rect.Deflate(thickness * 0.5);
            }

            var rrect = new RoundedRect(rect, _cornerRadius.TopLeft, _cornerRadius.TopRight,
                _cornerRadius.BottomRight, _cornerRadius.BottomLeft);

            if (boxShadows.Count == 0)
            {
                context.DrawRectangle(background, _cachedPen, rrect);
                return;
            }

            DrawOuterBoxShadows(context, background, borderBrush, boxShadows);

            if (boxShadows.HasInsetShadows)
            {
                if (background != null)
                {
                    context.DrawRectangle(background, null, rrect);
                }

                BoxShadowRenderHelper.DrawInsetShadows(context, rrect, boxShadows);

                if (_cachedPen != null)
                {
                    context.DrawRectangle(null, _cachedPen, rrect);
                }
            }
            else
            {
                context.DrawRectangle(background, _cachedPen, rrect);
            }
        }
    }

    /// <summary>
    /// Determines the inner cutout policy for unblurred outer shadows solely from layer opacity:
    /// <list type="bullet">
    /// <item><see cref="OuterShadowCutoutMode.None" /> when opaque background and border seal the entire outer shape;</item>
    /// <item><see cref="OuterShadowCutoutMode.Midpoint" /> when only the border is opaque, tucking the shadow edge
    /// halfway under the border without leaking into a transparent interior;</item>
    /// <item><see cref="OuterShadowCutoutMode.OuterEdge" /> when the outer edge is not opaquely covered.</item>
    /// </list>
    /// </summary>
    internal static OuterShadowCutoutMode ResolveOuterShadowCutoutMode(
        Thickness borderThickness,
        BackgroundSizing backgroundSizing,
        bool dashedEnabled,
        IBrush? background,
        IBrush? borderBrush)
    {
        var borderIsOpaque = !dashedEnabled && IsOpaqueBrush(borderBrush);
        var backgroundIsOpaque = IsOpaqueBrush(background);
        var hasBorder = borderThickness != default;

        if (backgroundIsOpaque && (borderIsOpaque || !hasBorder || backgroundSizing == BackgroundSizing.OuterBorderEdge))
        {
            return OuterShadowCutoutMode.None;
        }

        if (borderIsOpaque && hasBorder)
        {
            return OuterShadowCutoutMode.Midpoint;
        }

        return OuterShadowCutoutMode.OuterEdge;
    }

    private void DrawOuterBoxShadows(
        DrawingContext context,
        IBrush? background,
        IBrush? borderBrush,
        BoxShadows boxShadows)
    {
        var cutoutMode = ResolveOuterShadowCutoutMode(
            _borderThickness, _backgroundSizing, _dashedEnabled, background, borderBrush);

        var skipCutout = cutoutMode == OuterShadowCutoutMode.None;
        Geometry? cutoutGeometry = cutoutMode switch
        {
            OuterShadowCutoutMode.None => null,
            OuterShadowCutoutMode.Midpoint => GetOrCreateMidpointGeometry(),
            _ => _borderOuterGeometryCache
        };

        BoxShadowRenderHelper.DrawOuterShadows(
            context,
            _borderOuterRoundedRect,
            boxShadows,
            cutoutGeometry: cutoutGeometry,
            skipCutout: skipCutout);
    }

    private Geometry GetOrCreateMidpointGeometry()
    {
        if (_borderMidpointGeometryCache != null)
        {
            return _borderMidpointGeometryCache;
        }

        var midpointRect = ComputeMidpointRoundedRect(_borderOuterRoundedRect, _borderInnerRoundedRect);
        _borderMidpointGeometryCache = BoxShadowRenderHelper.CreateGeometry(midpointRect);
        return _borderMidpointGeometryCache;
    }

    internal static RoundedRect ComputeMidpointRoundedRect(RoundedRect outer, RoundedRect inner)
    {
        var left = (outer.Rect.Left + inner.Rect.Left) * 0.5;
        var top = (outer.Rect.Top + inner.Rect.Top) * 0.5;
        var right = (outer.Rect.Right + inner.Rect.Right) * 0.5;
        var bottom = (outer.Rect.Bottom + inner.Rect.Bottom) * 0.5;
        var midRect = new Rect(left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));

        return new RoundedRect(
            midRect,
            MidpointRadius(outer.RadiiTopLeft, inner.RadiiTopLeft),
            MidpointRadius(outer.RadiiTopRight, inner.RadiiTopRight),
            MidpointRadius(outer.RadiiBottomRight, inner.RadiiBottomRight),
            MidpointRadius(outer.RadiiBottomLeft, inner.RadiiBottomLeft));
    }

    private static Vector MidpointRadius(Vector outer, Vector inner)
    {
        if (outer.X <= 0 || outer.Y <= 0)
        {
            return default;
        }

        return new Vector((outer.X + inner.X) * 0.5, (outer.Y + inner.Y) * 0.5);
    }

    private static bool IsOpaqueBrush(IBrush? brush) =>
        brush is ISolidColorBrush { Color.A: byte.MaxValue, Opacity: >= 1.0 };
}
