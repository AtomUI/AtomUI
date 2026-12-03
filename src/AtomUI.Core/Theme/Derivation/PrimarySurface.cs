using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using Avalonia.Media;

namespace AtomUI.Theme.Derivation;

/// <summary>
/// Writes the four shared primary roles during a language's global evaluation.
/// </summary>
public static class PrimarySurface
{
    /// <summary>
    /// Fits the language's primary ramp, respecting configured foreground and interaction fills.
    /// </summary>
    public static void Fit(DesignToken token, Color preferredForeground, ReadOnlySpan<Color> adjacentShades)
    {
        var foreground = token.ColorSource(nameof(token.ColorTextLightSolid), token.ColorTextLightSolid);
        Write(token, foreground.OrDefault(preferredForeground), adjacentShades);
    }

    /// <summary>
    /// Retains a language-authored ramp and fits its remaining defaults when a member is configured.
    /// </summary>
    public static void ApplyOverrides(DesignToken token)
    {
        var foreground = token.ColorSource(nameof(token.ColorTextLightSolid), token.ColorTextLightSolid);
        if (foreground.IsFixed || token.IsFrozenName(nameof(token.ColorPrimaryHover)) ||
            token.IsFrozenName(nameof(token.ColorPrimaryActive)))
        {
            Write(token, foreground, []);
        }
    }

    /// <summary>
    /// Fits a checkmark against the normal and hover fills of the effective control view.
    /// </summary>
    public static void FitIndicatorForeground(DesignToken token)
    {
        var ink = token.ColorSource(nameof(token.ColorTextLightSolid), token.ColorTextLightSolid);
        if (ink.IsFixed || (token.ColorPrimary.A == byte.MaxValue && token.ColorPrimaryHover.A == byte.MaxValue &&
            ColorContrast.Readability(ink.Color, token.ColorPrimary) >= ColorContrast.Indicator &&
            ColorContrast.Readability(ink.Color, token.ColorPrimaryHover) >= ColorContrast.Indicator))
        {
            return;
        }

        var palette = new SurfacePalette(token.ColorWhite, token.ColorBlack, token.ColorBgContainer,
            token.ColorPrimary, token.ColorPrimaryHover, token.ColorPrimaryActive);
        var fitted = palette.OnFills(ink, token.ColorPrimary, token.ColorPrimaryHover, token.ColorPrimaryHover, ColorContrast.Indicator);
        if (fitted != ink.Color)
        {
            token.ColorTextLightSolid = fitted;
        }
    }

    private static void Write(DesignToken token, SurfaceColor foreground, ReadOnlySpan<Color> shades)
    {
        var palette = new SurfacePalette(token.ColorWhite, token.ColorBlack, token.ColorBgContainer,
            token.ColorPrimary, token.ColorPrimaryHover, token.ColorPrimaryActive);
        var inputs = new SurfaceStateInputs(foreground, token.ColorPrimary,
            token.ColorSource(nameof(token.ColorPrimaryHover), token.ColorPrimaryHover),
            token.ColorSource(nameof(token.ColorPrimaryActive), token.ColorPrimaryActive));
        var result = palette.FitBrand(inputs, ColorContrast.Text, shades);
        token.ColorPrimary = result.Rest;
        token.ColorPrimaryHover = result.Hover;
        token.ColorPrimaryActive = result.Pressed;
        token.ColorTextLightSolid = result.Foreground;
    }
}
