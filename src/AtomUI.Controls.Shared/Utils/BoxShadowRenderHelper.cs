using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Controls.Utils;

/// <summary>
/// Draws rectangles and box shadows with scale-independent offsets, arbitrary per-corner radii, and seamless
/// unblurred outer rings.
/// </summary>
/// <remarks>
/// Avalonia's Skia backend translates a box shadow by its offset after the current transform has been
/// applied, so offsets are interpreted in device pixels while the rectangle, spread and blur follow the
/// render scaling and any render transform. At 200% scaling an offset shadow therefore moves half as far
/// as intended, and an inset shadow whose offset is canceled by a negative spread disappears.
/// In addition, Avalonia's unblurred outer box shadow clips the inner box with <c>SKClipOperation.Difference</c>
/// and anti-aliasing enabled, which leaves a Porter-Duff conflation seam along curved corners when an opaque
/// border or background is painted over the same curve.
/// Shadows whose result is affected are drawn in an equivalent form:
/// <list type="bullet">
/// <item>inset shadows with offsets become a zero-offset inset shadow on a larger rectangle, clipped back to the box;</item>
/// <item>outer shadows without blur become a filled geometry (shifted and spread shape minus an optional inner cutout)
/// supporting uniform, non-uniform and elliptical per-corner radii while keeping zero-radius corners square.</item>
/// </list>
/// Blurred outer shadows are passed to Avalonia with the caller's exact rounded rectangle.
/// </remarks>
internal static class BoxShadowRenderHelper
{
    /// <summary>
    /// Equivalent of <see cref="DrawingContext.DrawRectangle(IBrush?, IPen?, RoundedRect, BoxShadows)" />
    /// with scale-independent shadow offsets. When a shadow has an offset, the stroke is the one other
    /// difference: Avalonia paints it after the inset shadows, this method with the background.
    /// </summary>
    public static void DrawRectangle(DrawingContext context, IBrush? brush, IPen? pen, RoundedRect rect,
                                     BoxShadows boxShadows)
    {
        if (!NeedsWorkaround(boxShadows))
        {
            context.DrawRectangle(brush, pen, rect, boxShadows);
            return;
        }

        // Same order as Avalonia's rectangle drawing: outer shadows, background, inset shadows.
        // Only the stroke differs: Avalonia paints it after the inset shadows, here it comes with the background.
        DrawOuterShadows(context, rect, boxShadows);

        if (brush != null || pen != null)
        {
            context.DrawRectangle(brush, pen, rect);
        }

        DrawInsetShadows(context, rect, boxShadows);
    }

    /// <summary>
    /// Draws only the outer (non-inset) entries of <paramref name="boxShadows" /> around <paramref name="outerRect" />.
    /// Unblurred outer shadows are rendered as exact filled geometries so their corners stay concentric with
    /// <paramref name="outerRect" />, respect render scaling on offsets, and avoid anti-aliasing conflation seams
    /// when <paramref name="cutoutGeometry" /> is inset under an opaque border or omitted via <paramref name="skipCutout" />.
    /// </summary>
    public static void DrawOuterShadows(
        DrawingContext context,
        RoundedRect outerRect,
        BoxShadows boxShadows,
        Geometry? cutoutGeometry = null,
        bool skipCutout = false)
    {
        if (boxShadows.Count == 0 || outerRect.Rect.Width <= 0 || outerRect.Rect.Height <= 0)
        {
            return;
        }

        Geometry? lazyOuterCutout = null;

        foreach (var shadow in boxShadows)
        {
            if (shadow == default || shadow.IsInset || shadow.Color.A == 0)
            {
                continue;
            }

            if (shadow.Blur <= 0)
            {
                if (!HasOffset(shadow) && shadow.Spread <= 0)
                {
                    continue;
                }

                var shadowRect = Translate(Inflate(outerRect, shadow.Spread), shadow.OffsetX, shadow.OffsetY);
                if (shadowRect.Rect.Width <= 0 || shadowRect.Rect.Height <= 0)
                {
                    continue;
                }

                var shadowGeometry = CreateGeometry(shadowRect);
                var brush = new ImmutableSolidColorBrush(shadow.Color);
                if (skipCutout)
                {
                    context.DrawGeometry(brush, null, shadowGeometry);
                }
                else
                {
                    var cutout = cutoutGeometry ?? (lazyOuterCutout ??= CreateGeometry(outerRect));
                    context.DrawGeometry(brush, null,
                        new CombinedGeometry(GeometryCombineMode.Exclude, shadowGeometry, cutout));
                }
            }
            else
            {
                context.DrawRectangle(null, null, outerRect, new BoxShadows(shadow));
            }
        }
    }

    /// <summary>
    /// Draws only the inset entries of <paramref name="boxShadows" /> inside <paramref name="innerRect" />.
    /// </summary>
    public static void DrawInsetShadows(DrawingContext context, RoundedRect innerRect, BoxShadows boxShadows)
    {
        if (boxShadows.Count == 0 || innerRect.Rect.Width <= 0 || innerRect.Rect.Height <= 0)
        {
            return;
        }

        foreach (var shadow in boxShadows)
        {
            if (shadow != default && shadow.IsInset && shadow.Color.A != 0)
            {
                DrawInsetShadow(context, innerRect, shadow);
            }
        }
    }

    /// <summary>
    /// Inflates (or deflates when <paramref name="spread" /> is negative) a <see cref="RoundedRect" /> while
    /// keeping zero-radius corners square and preserving concentricity on rounded corners.
    /// </summary>
    internal static RoundedRect Inflate(RoundedRect rect, double spread)
    {
        if (spread == 0)
        {
            return rect;
        }

        var inflatedRect = rect.Rect.Inflate(spread);
        if (inflatedRect.Width <= 0 || inflatedRect.Height <= 0)
        {
            var cx = rect.Rect.X + rect.Rect.Width * 0.5;
            var cy = rect.Rect.Y + rect.Rect.Height * 0.5;
            return new RoundedRect(new Rect(cx, cy, Math.Max(0, inflatedRect.Width), Math.Max(0, inflatedRect.Height)));
        }

        if (!rect.IsRounded)
        {
            return new RoundedRect(inflatedRect);
        }

        var topLeft = InflateCorner(rect.RadiiTopLeft, spread);
        var topRight = InflateCorner(rect.RadiiTopRight, spread);
        var bottomRight = InflateCorner(rect.RadiiBottomRight, spread);
        var bottomLeft = InflateCorner(rect.RadiiBottomLeft, spread);

        // Apply CSS uniform radius scaling if a negative spread shrinks the rectangle below adjacent radii.
        var factor = 1.0;
        var topSum = topLeft.X + topRight.X;
        if (topSum > inflatedRect.Width)
        {
            factor = Math.Min(factor, inflatedRect.Width / topSum);
        }
        var bottomSum = bottomLeft.X + bottomRight.X;
        if (bottomSum > inflatedRect.Width)
        {
            factor = Math.Min(factor, inflatedRect.Width / bottomSum);
        }
        var leftSum = topLeft.Y + bottomLeft.Y;
        if (leftSum > inflatedRect.Height)
        {
            factor = Math.Min(factor, inflatedRect.Height / leftSum);
        }
        var rightSum = topRight.Y + bottomRight.Y;
        if (rightSum > inflatedRect.Height)
        {
            factor = Math.Min(factor, inflatedRect.Height / rightSum);
        }

        if (factor < 1.0)
        {
            topLeft *= factor;
            topRight *= factor;
            bottomRight *= factor;
            bottomLeft *= factor;
        }

        return new RoundedRect(inflatedRect, topLeft, topRight, bottomRight, bottomLeft);
    }

    internal static Geometry CreateGeometry(RoundedRect rect)
    {
        if (!rect.IsRounded)
        {
            return new RectangleGeometry(rect.Rect);
        }

        if (rect.IsUniform)
        {
            var radius = rect.RadiiTopLeft;
            return new RectangleGeometry(rect.Rect, radius.X, radius.Y);
        }

        var keypoints = new RoundRectGeometryBuilder.RoundedRectKeypoints(rect);
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            RoundRectGeometryBuilder.DrawRoundedCornersRectangle(ctx, ref keypoints);
        }

        return geometry;
    }

    private static Vector InflateCorner(Vector radius, double spread)
    {
        if (radius.X <= 0 || radius.Y <= 0)
        {
            return default;
        }

        var rx = Math.Max(0, radius.X + spread);
        var ry = Math.Max(0, radius.Y + spread);
        return rx <= 0 || ry <= 0 ? default : new Vector(rx, ry);
    }

    private static bool NeedsWorkaround(BoxShadows boxShadows)
    {
        foreach (var shadow in boxShadows)
        {
            if (shadow != default && HasOffset(shadow))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasOffset(BoxShadow shadow) => shadow.OffsetX != 0 || shadow.OffsetY != 0;

    private static void DrawInsetShadow(DrawingContext context, RoundedRect rect, BoxShadow shadow)
    {
        if (!HasOffset(shadow))
        {
            context.DrawRectangle(null, null, rect, new BoxShadows(shadow));
            return;
        }

        // In CSS semantics the hole of an inset shadow is the box deflated by the spread and then translated by the
        // offset; the blurred area outside the hole is painted inside the box only.
        // A zero-offset inset shadow on a rectangle that covers the whole box cuts out the same hole. Clipped back to
        // the box, it is equivalent to the original shadow.
        var box      = rect.Rect;
        var holeRect = Translate(Inflate(rect, -shadow.Spread), shadow.OffsetX, shadow.OffsetY);
        var hole     = holeRect.Rect;
        var spread = Math.Max(0, Math.Max(Math.Max(hole.Left - box.Left, box.Right - hole.Right),
            Math.Max(hole.Top - box.Top, box.Bottom - hole.Bottom)));
        var equivalent = new BoxShadow
        {
            Blur    = shadow.Blur,
            Spread  = spread,
            IsInset = true,
            Color   = shadow.Color
        };
        using (context.PushClip(rect))
        {
            context.DrawRectangle(null, null, Inflate(holeRect, spread), new BoxShadows(equivalent));
        }
    }

    private static RoundedRect Translate(RoundedRect rect, double offsetX, double offsetY) =>
        new(rect.Rect.Translate(new Vector(offsetX, offsetY)),
            rect.RadiiTopLeft, rect.RadiiTopRight, rect.RadiiBottomRight, rect.RadiiBottomLeft);
}
