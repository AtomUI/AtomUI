using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia.Media;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Media;

/// <summary>
/// Covers the framework rules of each <see cref="SurfaceUsage" /> for colors a control instance brings at run time.
/// </summary>
public class SurfaceSolverTests
{
    private static readonly Color White = Colors.White;
    private static readonly Color Black = Colors.Black;
    private static readonly Color Container = Colors.White;

    // antd green: step 6 #52c41a, step 7 #389e0d, step 8 #237804.
    private static readonly Color Green6 = Color.Parse("#52c41a");
    private static readonly Color[] GreenShades = [Color.Parse("#389e0d"), Color.Parse("#237804")];

    private static BrandSurfaceColors Solve(SurfaceUsage usage, SurfaceColor foreground, SurfaceColor fill,
        params Color[] shades)
    {
        var palette = new SurfacePalette(White, Black, Container, fill.Color, fill.Color, fill.Color);
        return SurfaceContrastSelection.Resolve(null, null, usage)(palette, new SurfaceStateInputs(foreground, fill), shades);
    }

    /// <summary>
    /// A named color whose scale has a darker shade that keeps white readable moves to that shade.
    /// </summary>
    [Fact]
    public void A_Solid_Label_Moves_The_Fill_Along_Its_Scale_For_White_Ink()
    {
        var result = Solve(SurfaceUsage.SolidLabel, White, Green6, GreenShades);

        // The fill stops at the lightest tone toward the readable shade that reaches the target.
        result.Foreground.ShouldBe(White);
        ColorContrast.Readability(White, result.Rest).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        result.Rest.GetLuminance().ShouldBeLessThan(GreenShades[0].GetLuminance());
        result.Rest.GetLuminance().ShouldBeGreaterThanOrEqualTo(GreenShades[1].GetLuminance());
    }

    /// <summary>
    /// A fill that already reads under white is kept.
    /// </summary>
    [Fact]
    public void A_Readable_Solid_Fill_Is_Kept()
    {
        var purple = Color.Parse("#722ed1");

        var result = Solve(SurfaceUsage.SolidLabel, White, purple, Color.Parse("#531dab"), Color.Parse("#391085"));

        result.Rest.ShouldBe(purple);
        result.Foreground.ShouldBe(White);
    }

    /// <summary>
    /// A scale without a shade that keeps white readable takes dark ink on the unchanged fill.
    /// </summary>
    [Fact]
    public void A_Scale_Without_A_Readable_Shade_Takes_Dark_Ink()
    {
        var gold = Color.Parse("#faad14");

        var result = Solve(SurfaceUsage.SolidLabel, White, gold, Color.Parse("#d48806"), Color.Parse("#ad6800"));

        result.Rest.ShouldBe(gold);
        result.Foreground.ShouldBe(Black);
    }

    /// <summary>
    /// A fixed fill, such as an application brush, is never moved; a readable authored ink on it is kept.
    /// </summary>
    [Fact]
    public void A_Fixed_Fill_Keeps_A_Readable_Authored_Ink()
    {
        var darkInk = Color.Parse("#1f1f1f");

        var result = Solve(SurfaceUsage.SolidLabel, darkInk, new SurfaceColor(Green6, true), GreenShades);

        result.Rest.ShouldBe(Green6);
        result.Foreground.ShouldBe(darkInk);
    }

    /// <summary>
    /// A fixed fill that the authored ink cannot read on takes the language ink that reads better.
    /// </summary>
    [Fact]
    public void A_Fixed_Fill_Takes_The_Better_Language_Ink()
    {
        var result = Solve(SurfaceUsage.SolidLabel, White, new SurfaceColor(Green6, true), GreenShades);

        result.Rest.ShouldBe(Green6);
        result.Foreground.ShouldBe(Black);
    }

    /// <summary>
    /// An explicit foreground is kept even when it does not read.
    /// </summary>
    [Fact]
    public void An_Explicit_Foreground_Is_Kept()
    {
        var result = Solve(SurfaceUsage.SolidLabel, new SurfaceColor(White, true), new SurfaceColor(Green6, true));

        result.Foreground.ShouldBe(White);
    }

    /// <summary>
    /// Text on a kept fill changes the text only.
    /// </summary>
    [Fact]
    public void A_Label_On_A_Fill_Changes_Only_The_Text()
    {
        var tint = Color.Parse("#f6ffed");
        var green = Color.Parse("#95de64");

        var result = Solve(SurfaceUsage.LabelOnFill, green, tint);

        result.Rest.ShouldBe(tint);
        ColorContrast.Readability(result.Foreground, tint).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
    }

    /// <summary>
    /// A translucent fill keeps the margin for the rounding of the renderer on top of the text target.
    /// </summary>
    [Fact]
    public void A_Translucent_Fill_Adds_The_Rendering_Margin()
    {
        var tint = Color.Parse("#2052c41a");
        var palette = new SurfacePalette(White, Black, Container, tint, tint, tint);

        var result = SurfaceSolvers.TextOnFixedFills(palette, new SurfaceStateInputs(Green6, tint), []);

        var effective = ColorContrast.EffectiveFill(tint, Container);
        ColorContrast.Readability(result.Foreground, effective)
                     .ShouldBeGreaterThanOrEqualTo(ColorContrast.Text + SurfaceSolvers.TranslucentTextMargin);
    }

    /// <summary>
    /// A mark on a kept fill reaches the graphic target.
    /// </summary>
    [Fact]
    public void An_Indicator_Reaches_The_Graphic_Target()
    {
        var fill = Color.Parse("#e6f4ff");
        var mark = Color.Parse("#91caff");

        var result = Solve(SurfaceUsage.IndicatorOnFill, mark, fill);

        var contrast = ColorContrast.Readability(result.Foreground, fill);
        contrast.ShouldBeGreaterThanOrEqualTo(ColorContrast.Indicator);
        contrast.ShouldBeLessThan(ColorContrast.Text);
    }

    /// <summary>
    /// Without a language the framework rule of each usage applies.
    /// </summary>
    [Theory]
    [InlineData(SurfaceUsage.SolidLabel)]
    [InlineData(SurfaceUsage.SolidLabelStates)]
    [InlineData(SurfaceUsage.LabelOnFill)]
    [InlineData(SurfaceUsage.IndicatorOnFill)]
    public void Without_A_Language_The_Framework_Rule_Applies(SurfaceUsage usage)
    {
        SurfaceContrastSelection.Resolve(null, null, usage).ShouldBe(SurfaceSolvers.For(usage));
    }

    /// <summary>
    /// A theme pair declared as two candidates keeps the preferred one where it reads and otherwise takes the more
    /// readable of the two, never a color outside them.
    /// </summary>
    [Fact]
    public void A_Theme_Candidate_Is_Always_One_Of_The_Two()
    {
        var label = Color.Parse("#595959");
        SurfaceSolvers.ThemeCandidate(Green6, White, label).ShouldBe(label, "white fails on green 6, the grey reads better");
        SurfaceSolvers.ThemeCandidate(GreenShades[1], White, label).ShouldBe(White, "white reads on green 8");
        // Neither reads: the more readable candidate, not a pure ink.
        var mid = Color.Parse("#808080");
        var picked = SurfaceSolvers.ThemeCandidate(mid, Color.Parse("#9a9a9a"), Color.Parse("#606060"));
        new[] { Color.Parse("#9a9a9a"), Color.Parse("#606060") }.ShouldContain(picked);
    }

    /// <summary>
    /// On a kept translucent fill the solid label keeps the same margin as text on fixed fills: an ink that reaches
    /// exactly the text target on the composite is replaced.
    /// </summary>
    [Fact]
    public void A_Solid_Label_On_A_Kept_Translucent_Fill_Keeps_The_Translucent_Margin()
    {
        // A translucent black over white whose composite gives white text just above 4.5:1 but below 4.56:1.
        Color? fill = null;
        for (byte alpha = 100; alpha < 255; alpha++)
        {
            var candidate = Color.FromArgb(alpha, 0, 0, 0);
            var composite = ColorUtils.OnBackground(candidate, Container);
            var readability = ColorContrast.Readability(White, composite);
            if (readability >= ColorContrast.Text && readability < ColorContrast.Text + SurfaceSolvers.TranslucentTextMargin)
            {
                fill = candidate;
                break;
            }
        }
        fill.ShouldNotBeNull("a translucent fill in the margin band exists");

        var result = Solve(SurfaceUsage.SolidLabel, White, new SurfaceColor(fill!.Value, true));

        result.Foreground.ShouldNotBe(White, "white sits inside the margin on the composited fill");
        result.Rest.ShouldBe(fill.Value);
    }
}
