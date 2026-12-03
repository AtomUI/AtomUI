using AtomUI.Controls.Utils;
using Avalonia;
using Avalonia.Media;
using Shouldly;
using Xunit;

namespace AtomUI.Controls.Shared.Tests.Utils;

/// <summary>
/// Verifies the rounded-rectangle, outer focus-outline, and box-shadow geometry contracts shared by
/// <see cref="BorderRenderHelper" />, <see cref="BoxShadowRenderHelper" />, and
/// <see cref="RoundRectGeometryBuilder" />.
/// </summary>
public sealed class BorderRenderHelperGeometryTests
{
    /// <summary>
    /// Verifies that inflating a rounded rectangle expands every rounded corner concentrically while preserving
    /// zero-radius square corners.
    /// </summary>
    [Fact]
    public void Inflate_PreservesSquareCornersAndKeepsRoundedCornersConcentric()
    {
        var source = new RoundedRect(
            new Rect(0, 0, 100, 28),
            new Vector(4.5, 4.5),
            default,
            default,
            new Vector(4.5, 4.5));

        var inflated = BoxShadowRenderHelper.Inflate(source, 1.0);

        inflated.Rect.ShouldBe(new Rect(-1, -1, 102, 30));
        inflated.RadiiTopLeft.ShouldBe(new Vector(5.5, 5.5));
        inflated.RadiiTopRight.ShouldBe(default(Vector));
        inflated.RadiiBottomRight.ShouldBe(default(Vector));
        inflated.RadiiBottomLeft.ShouldBe(new Vector(5.5, 5.5));
    }

    /// <summary>
    /// Verifies that negative spread clamps shrunk radii to zero and applies uniform CSS scaling when adjacent
    /// corners would otherwise overlap on the deflated rectangle.
    /// </summary>
    [Fact]
    public void Inflate_NegativeSpreadClampsAndScalesOverlappingRadii()
    {
        var source = new RoundedRect(new Rect(0, 0, 40, 20), 8.0, 2.0, 8.0, 2.0);

        var deflated = BoxShadowRenderHelper.Inflate(source, -3.0);

        deflated.Rect.ShouldBe(new Rect(3, 3, 34, 14));
        deflated.RadiiTopLeft.ShouldBe(new Vector(5.0, 5.0));
        deflated.RadiiTopRight.ShouldBe(default(Vector));
        deflated.RadiiBottomRight.ShouldBe(new Vector(5.0, 5.0));
        deflated.RadiiBottomLeft.ShouldBe(default(Vector));

        var capsule = new RoundedRect(new Rect(0, 0, 60, 20), 12.0, 0.0, 0.0, 12.0);
        var squeezed = BoxShadowRenderHelper.Inflate(capsule, -2.0);
        squeezed.Rect.ShouldBe(new Rect(2, 2, 56, 16));
        squeezed.RadiiTopLeft.ShouldBe(new Vector(8.0, 8.0));
        squeezed.RadiiBottomLeft.ShouldBe(new Vector(8.0, 8.0));
        squeezed.RadiiTopRight.ShouldBe(default(Vector));
        squeezed.RadiiBottomRight.ShouldBe(default(Vector));
    }

    /// <summary>
    /// Verifies that the outer border keypoints match WinUI stroke-center semantics by adding half the border
    /// thickness to non-zero corners while keeping zero-radius corners square, and that stroke-center scaling keeps
    /// oversized capsule radii truly circular across outer, center, and inner edges.
    /// </summary>
    [Fact]
    public void OuterBorderKeypoints_AddHalfBorderThicknessAndKeepCapsulesCircular()
    {
        var outer = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            new Rect(0, 0, 100, 28),
            new Thickness(1, 1, 0, 1),
            new CornerRadius(4, 0, 0, 4),
            BackgroundSizing.OuterBorderEdge).ToRoundedRect();

        outer.Rect.ShouldBe(new Rect(0, 0, 100, 28));
        outer.RadiiTopLeft.ShouldBe(new Vector(4.5, 4.5));
        outer.RadiiTopRight.ShouldBe(default(Vector));
        outer.RadiiBottomRight.ShouldBe(default(Vector));
        outer.RadiiBottomLeft.ShouldBe(new Vector(4.5, 4.5));

        // Oversized capsule radius (22 on 300x32 with t=1): stroke-center scales to 15.5, producing true
        // circular outer (16, 16) and inner (15, 15) semicircles rather than elliptical (16.5, 16).
        var scaledCapsule = RoundRectGeometryBuilder.ScaleCornerRadiusToStrokeCenter(
            new CornerRadius(22), new Size(300, 32), new Thickness(1));
        scaledCapsule.ShouldBe(new CornerRadius(15.5));

        var capsuleOuter = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            new Rect(0, 0, 300, 32), new Thickness(1), scaledCapsule, BackgroundSizing.OuterBorderEdge).ToRoundedRect();
        var capsuleInner = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            new Rect(0, 0, 300, 32), new Thickness(1), scaledCapsule, BackgroundSizing.InnerBorderEdge).ToRoundedRect();
        capsuleOuter.RadiiTopLeft.ShouldBe(new Vector(16.0, 16.0));
        capsuleInner.RadiiTopLeft.ShouldBe(new Vector(15.0, 15.0));
    }

    /// <summary>
    /// Verifies that the border midpoint cutout lies halfway between outer and inner border edges on bordered sides
    /// and applies zero inset on zero-thickness sides.
    /// </summary>
    [Fact]
    public void MidpointRoundedRect_SitsHalfwayInsideBorderAndSkipsZeroThicknessSides()
    {
        var bounds = new Rect(0, 0, 100, 28);
        var thickness = new Thickness(1, 1, 0, 1);
        var radius = new CornerRadius(4, 0, 0, 4);

        var outer = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            bounds, thickness, radius, BackgroundSizing.OuterBorderEdge).ToRoundedRect();
        var inner = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            bounds, thickness, radius, BackgroundSizing.InnerBorderEdge).ToRoundedRect();

        var midpoint = BorderRenderHelper.ComputeMidpointRoundedRect(outer, inner);

        midpoint.Rect.ShouldBe(new Rect(0.5, 0.5, 99.5, 27.0));
        midpoint.RadiiTopLeft.ShouldBe(new Vector(4.0, 4.0));
        midpoint.RadiiTopRight.ShouldBe(default(Vector));
        midpoint.RadiiBottomRight.ShouldBe(default(Vector));
        midpoint.RadiiBottomLeft.ShouldBe(new Vector(4.0, 4.0));
    }

    /// <summary>
    /// Verifies that <see cref="RoundRectGeometryBuilder.BuildOuterRoundedRect" /> produces exact outer corner radii
    /// for bordered buttons, borderless controls, capsules, circles, and asymmetric compact-space shapes so focus
    /// outlines stay concentric.
    /// </summary>
    [Fact]
    public void BuildOuterRoundedRect_MatchesBorderedAndCapsuleOuterEdges()
    {
        var bordered = RoundRectGeometryBuilder.BuildOuterRoundedRect(
            new Rect(0, 0, 64, 28), new CornerRadius(4), new Thickness(1));
        bordered.RadiiTopLeft.ShouldBe(new Vector(4.5, 4.5));
        BoxShadowRenderHelper.Inflate(bordered, -0.5).RadiiTopLeft.ShouldBe(new Vector(4.0, 4.0));
        BoxShadowRenderHelper.Inflate(bordered, 2.0).RadiiTopLeft.ShouldBe(new Vector(6.5, 6.5));

        var borderless = RoundRectGeometryBuilder.BuildOuterRoundedRect(
            new Rect(0, 0, 64, 28), new CornerRadius(4), default);
        borderless.RadiiTopLeft.ShouldBe(new Vector(4.0, 4.0));

        var capsule = RoundRectGeometryBuilder.BuildOuterRoundedRect(
            new Rect(0, 0, 100, 32), new CornerRadius(22), new Thickness(1));
        capsule.RadiiTopLeft.ShouldBe(new Vector(16.0, 16.0));
        capsule.RadiiBottomRight.ShouldBe(new Vector(16.0, 16.0));

        var leftCapsule = RoundRectGeometryBuilder.BuildOuterRoundedRect(
            new Rect(0, 0, 60, 28), new CornerRadius(26, 0, 0, 26), new Thickness(1, 1, 0, 1));
        leftCapsule.RadiiTopLeft.ShouldBe(new Vector(14.0, 14.0));
        leftCapsule.RadiiBottomLeft.ShouldBe(new Vector(14.0, 14.0));
        leftCapsule.RadiiTopRight.ShouldBe(default(Vector));
        leftCapsule.RadiiBottomRight.ShouldBe(default(Vector));
    }

    /// <summary>
    /// Verifies that the outer shadow cutout policy is determined purely by layer opacity: opaque background plus
    /// opaque border seals the box with no cutout regardless of shadow color, opaque border with transparent
    /// background cuts out at the border midpoint, and translucent or dashed borders cut out at the outer edge.
    /// </summary>
    [Fact]
    public void ResolveOuterShadowCutoutMode_DependsPurelyOnLayerOpacity()
    {
        var opaqueRed = new SolidColorBrush(Color.Parse("#DB3B4B"));
        var translucentRed = new SolidColorBrush(Color.FromArgb(128, 219, 59, 75));

        BorderRenderHelper.ResolveOuterShadowCutoutMode(
            new Thickness(1), BackgroundSizing.InnerBorderEdge, false, Brushes.White, opaqueRed)
            .ShouldBe(BorderRenderHelper.OuterShadowCutoutMode.None);

        BorderRenderHelper.ResolveOuterShadowCutoutMode(
            new Thickness(1), BackgroundSizing.InnerBorderEdge, false, Brushes.Transparent, opaqueRed)
            .ShouldBe(BorderRenderHelper.OuterShadowCutoutMode.Midpoint);

        BorderRenderHelper.ResolveOuterShadowCutoutMode(
            new Thickness(1), BackgroundSizing.InnerBorderEdge, true, Brushes.White, opaqueRed)
            .ShouldBe(BorderRenderHelper.OuterShadowCutoutMode.OuterEdge);

        BorderRenderHelper.ResolveOuterShadowCutoutMode(
            new Thickness(1), BackgroundSizing.InnerBorderEdge, false, Brushes.White, translucentRed)
            .ShouldBe(BorderRenderHelper.OuterShadowCutoutMode.OuterEdge);

        BorderRenderHelper.ResolveOuterShadowCutoutMode(
            new Thickness(1), BackgroundSizing.OuterBorderEdge, false, Brushes.White, null)
            .ShouldBe(BorderRenderHelper.OuterShadowCutoutMode.None);
    }
}
