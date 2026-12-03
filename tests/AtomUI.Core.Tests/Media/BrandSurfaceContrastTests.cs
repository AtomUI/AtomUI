using AtomUI.Media;
using AtomUI.Theme.Derivation;
using Avalonia.Media;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Media;

/// <summary>
/// Covers contrast fitting and explicit color constraints on branded surfaces.
/// </summary>
public class BrandSurfaceContrastTests
{
    /// <summary>
    /// Checks the alpha composite of fixed ink on each fitted interaction fill.
    /// </summary>
    [Fact]
    public void A_Fixed_Translucent_Foreground_Is_Measured_Against_Each_Effective_Fill()
    {
        var ink = Color.Parse("#ccffffff");
        var token = new AtomUI.Theme.DesignTokens.DesignToken
        {
            ColorWhite = Colors.White, ColorBlack = Colors.Black, ColorBgContainer = Colors.White,
            ColorTextLightSolid = ink, ColorPrimary = Color.Parse("#4cc8bc"),
            ColorPrimaryHover = Color.Parse("#ec203c32"), ColorPrimaryActive = Color.Parse("#37695e")
        };
        token.Freeze(nameof(token.ColorTextLightSolid));
        token.Freeze(nameof(token.ColorPrimaryHover));

        PrimarySurface.Fit(token, Colors.White, []);
        token.ColorTextLightSolid.ShouldBe(ink);
        token.ColorPrimaryHover.ShouldBe(Color.Parse("#ec203c32"));
        foreach (var fill in new[] { token.ColorPrimary, ColorUtils.OnBackground(token.ColorPrimaryHover, token.ColorBgContainer), token.ColorPrimaryActive })
        {
            ColorContrast.Readability(ink, fill).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        }
    }

    /// <summary>
    /// Checks that a readable authored ramp is returned without recomputing its states.
    /// </summary>
    [Fact]
    public void A_Readable_Authored_Palette_Retains_Its_Dark_Ink_And_All_Three_Fills()
    {
        var fill = Color.Parse("#80e0b8");
        var ink = Color.Parse("#183428");
        var palette = new SurfacePalette(Colors.White, Colors.Black, Colors.White, fill, fill, fill);
        var inputs = new SurfaceStateInputs(ink, fill, Colors.White, Color.Parse("#a8f0ce"));
        var actual = ColorContrast.UseBrandSurface(palette, inputs);

        actual.ShouldBe(new BrandSurfaceColors(ink, fill, Colors.White, Color.Parse("#a8f0ce")));
    }

    /// <summary>
    /// Checks that a frozen hover fill participates in the foreground decision for the global ramp.
    /// </summary>
    [Fact]
    public void The_Global_Primary_Ramp_Considers_A_Frozen_Hover_Before_Publishing_Its_Foreground()
    {
        var token = new AtomUI.Theme.DesignTokens.DesignToken
        {
            ColorWhite = Colors.White, ColorBlack = Colors.Black, ColorTextLightSolid = Colors.White,
            ColorPrimary = Color.Parse("#147f73"), ColorPrimaryHover = Colors.White,
            ColorPrimaryActive = Color.Parse("#147267")
        };
        token.Freeze(nameof(token.ColorPrimaryHover));
        PrimarySurface.Fit(token, Colors.White, []);
        token.ColorPrimaryHover.ShouldBe(Colors.White);
        foreach (var fill in new[] { token.ColorPrimary, token.ColorPrimaryHover, token.ColorPrimaryActive })
        {
            ColorContrast.Readability(token.ColorTextLightSolid, fill).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        }
    }

    /// <summary>
    /// Checks that the blue ramp can share light ink across rest, hover and press.
    /// </summary>
    [Fact]
    public void SaturatedBlueKeepsOneLightForegroundAcrossInteractionStates()
    {
        var rest = Color.Parse("#3B82F6");
        var hover = Color.Parse("#66A6FF");
        var pressed = Color.Parse("#2862C4");

        var surface = ColorContrast.FitBrandSurface(Colors.Black, Colors.White, Colors.Black, rest, hover, pressed);

        surface.Foreground.ShouldBe(Colors.White);
        ColorContrast.Readability(surface.Foreground, surface.Rest).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(surface.Foreground, surface.Hover).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(surface.Foreground, surface.Pressed).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        surface.Hover.GetLuminance().ShouldBeGreaterThan(surface.Rest.GetLuminance());
        surface.Pressed.GetLuminance().ShouldBeLessThan(surface.Rest.GetLuminance());
        surface.Rest.B.ShouldBeGreaterThan(surface.Rest.G);
        surface.Rest.G.ShouldBeGreaterThan(surface.Rest.R);
    }

    /// <summary>
    /// Checks that a darker authored state can supply a candidate surface for white ink.
    /// </summary>
    [Theory]
    [InlineData("#14B8A6", "#2DD4BF", "#0F766E")]
    [InlineData("#06B6D4", "#22D3EE", "#0E7490")]
    [InlineData("#22C55E", "#4ADE80", "#15803D")]
    public void AuthoredDarkerStateMakesWhiteAvailable(string restingColor, string hoveringColor, string pressedColor)
    {
        var rest = Color.Parse(restingColor);
        var hover = Color.Parse(hoveringColor);
        var pressed = Color.Parse(pressedColor);

        var surface = ColorContrast.FitBrandSurface(Colors.Black, Colors.White, Colors.Black, rest, hover, pressed);

        surface.Foreground.ShouldBe(Colors.White);
        surface.Pressed.GetLuminance().ShouldBeLessThan(surface.Rest.GetLuminance());
        ColorContrast.Readability(surface.Foreground, surface.Pressed).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(surface.Foreground, surface.Rest).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(surface.Foreground, surface.Hover).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
    }

    /// <summary>
    /// Checks that adjacent authored shades can preserve both the brand hue and white ink.
    /// </summary>
    [Fact]
    public void AuthoredDarkerPaletteTonesKeepTheBrandAndWhiteForeground()
    {
        var rest = Color.Parse("#2DD4BF");
        var hover = Color.Parse("#5EEAD4");
        var pressed = Color.Parse("#99F6E4");
        var darkerShade = Color.Parse("#0F766E");
        var adjacentShade = Color.Parse("#0D9488");

        var surface = ColorContrast.FitBrandSurface(Colors.Black, Colors.White, Colors.Black, rest, hover, pressed,
            adjacentShades: [adjacentShade, darkerShade]);

        surface.Foreground.ShouldBe(Colors.White);
        ColorContrast.Readability(surface.Foreground, surface.Rest).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(surface.Foreground, surface.Hover).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(surface.Foreground, surface.Pressed).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
    }

    /// <summary>
    /// Checks that fitting a bright green ramp preserves its interaction-state luminance order.
    /// </summary>
    [Fact]
    public void FittingBrightGreenDoesNotMergeTheRestAndPressPaints()
    {
        var surface = ColorContrast.FitBrandSurface(Colors.Black, Colors.White, Colors.Black,
            Color.Parse("#22C55E"), Color.Parse("#45D174"), Color.Parse("#139E4B"),
            adjacentShades: [Color.Parse("#087534")]);

        surface.Foreground.ShouldBe(Colors.White);
        surface.Pressed.GetLuminance().ShouldBeLessThan(surface.Rest.GetLuminance());
        surface.Rest.GetLuminance().ShouldBeLessThan(surface.Hover.GetLuminance());
    }

    /// <summary>
    /// Checks that readable dark ink leaves the bright green ramp intact.
    /// </summary>
    [Fact]
    public void BrightGreenKeepsItsAuthoredSurfacesAndReadableDarkForeground()
    {
        var ink = Color.Parse("#09090B");
        var rest = Color.Parse("#22C55E");
        var hover = Color.Parse("#4ADE80");
        var pressed = Color.Parse("#86EFAC");

        ColorContrast.FitBrandSurface(ink, Colors.White, ink, rest, hover, pressed)
            .ShouldBe(new BrandSurfaceColors(ink, rest, hover, pressed));
    }

    /// <summary>
    /// Checks that a readable theme-specific white and its three authored fills are preserved.
    /// </summary>
    [Fact]
    public void ReadableThemeWhiteKeepsItsAuthoredSurfaces()
    {
        var ink = Color.Parse("#F0FDFA");
        var rest = Color.Parse("#00786F");
        var hover = Color.Parse("#006E67");
        var pressed = Color.Parse("#005B55");

        ColorContrast.FitBrandSurface(ink, Colors.White, Colors.Black, rest, hover, pressed)
            .ShouldBe(new BrandSurfaceColors(ink, rest, hover, pressed));
    }

    /// <summary>
    /// Checks that a fixed white hover fill can select dark ink for all states.
    /// </summary>
    [Fact]
    public void ExplicitHoverFillConstrainsTheSharedForeground()
    {
        var teal = new SurfaceColor(Color.Parse("#147F73"));
        var hover = new SurfaceColor(Colors.White, IsFixed: true);
        var pressed = new SurfaceColor(Color.Parse("#147267"));

        var colors = ColorContrast.FitBrandStates(new SurfaceColor(Colors.White), teal, hover, pressed,
            Colors.White, Colors.Black, ColorContrast.Text, []);

        colors.Hover.ShouldBe(hover.Color);
        colors.Foreground.ShouldBe(Colors.Black);
        ColorContrast.Readability(colors.Foreground, colors.Rest).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.Readability(colors.Foreground, colors.Pressed).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
    }

    /// <summary>
    /// Checks that both sides of an explicitly configured conflict are published as supplied.
    /// </summary>
    [Fact]
    public void ConflictingExplicitColorsRemainInThePublishedPair()
    {
        var foreground = new SurfaceColor(Colors.White, IsFixed: true);
        var rest = new SurfaceColor(Colors.White, IsFixed: true);
        var hover = new SurfaceColor(Color.Parse("#14786D"));
        var pressed = new SurfaceColor(Color.Parse("#147267"));

        var colors = ColorContrast.FitBrandStates(foreground, rest, hover, pressed, Colors.White, Colors.Black,
            ColorContrast.Text, []);

        colors.ShouldBe(new BrandSurfaceColors(foreground.Color, rest.Color, hover.Color, pressed.Color));
    }

    /// <summary>
    /// Checks a gray that meets the indicator target and requires fitting for text.
    /// </summary>
    [Fact]
    public void SelectedTextAndIndicatorsUseTheirOwnContrastTargets()
    {
        var palette = new SurfacePalette(Colors.White, Colors.Black, Colors.White, Colors.Teal, Colors.Cyan, Colors.DarkCyan);
        var background = new SurfaceColor(Colors.White);
        var gray = new SurfaceColor(Color.Parse("#888888"));
        var text = ColorContrast.OnSurface(gray, background.Color, palette.Backdrop);
        ColorContrast.Readability(text, background.Color).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
        ColorContrast.OnSurface(gray, background.Color, palette.Backdrop, ColorContrast.Indicator).ShouldBe(gray.Color);
        ColorContrast.OnSurface(gray with { IsFixed = true }, background.Color, palette.Backdrop).ShouldBe(gray.Color);
    }
}
