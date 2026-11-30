using Avalonia.Media;

namespace AtomUI.Media;

/// <summary>
/// Fits foreground and background colors to a contrast target.
/// </summary>
public static class ColorContrast
{
    /// <summary>
    /// Fits interaction fills and a shared foreground using the language's effective palette.
    /// </summary>
    public static BrandSurfaceColors FitBrandStates(SurfacePalette palette, SurfaceStateInputs inputs) =>
        palette.FitBrand(inputs);

    /// <summary>
    /// Uses an already authored brand ramp as supplied when its foreground reads on every fill.
    /// </summary>
    public static BrandSurfaceColors UseBrandSurface(SurfacePalette palette, SurfaceStateInputs inputs)
    {
        var ink = inputs.Foreground.Color;
        var rest = inputs.Rest.Color;
        var hover = inputs.Hover?.Color ?? rest;
        var pressed = inputs.Pressed?.Color ?? hover;
        if (rest.A == byte.MaxValue && hover.A == byte.MaxValue && pressed.A == byte.MaxValue &&
            Readability(ink, rest) >= Text && Readability(ink, hover) >= Text && Readability(ink, pressed) >= Text)
        {
            return new BrandSurfaceColors(ink, rest, hover, pressed);
        }
        return palette.FitBrand(inputs);
    }

    /// <summary>
    /// Fits an indicator and its brand fill to the graphical contrast target.
    /// </summary>
    public static BrandSurfaceColors FitIndicatorSurface(SurfacePalette palette, SurfaceStateInputs inputs) =>
        palette.FitBrand(inputs, Indicator);

    /// <summary>
    /// Fits only the indicator on language-defined field fills.
    /// </summary>
    public static BrandSurfaceColors FitIndicatorOnFixedFill(SurfacePalette palette, SurfaceStateInputs inputs) =>
        palette.FitOnFixedFills(inputs, Indicator);

    /// <summary>
    /// Fits one text color on the selected row and its interaction fills.
    /// </summary>
    public static BrandSurfaceColors FitTextOnFixedFills(SurfacePalette palette, SurfaceStateInputs inputs) =>
        palette.FitOnFixedFills(inputs, Text);

    /// <summary>
    /// The default contrast target for ordinary text.
    /// </summary>
    public const double Text = 4.5;
    /// <summary>
    /// The default contrast target for indicators.
    /// </summary>
    public const double Indicator = 3.0;

    /// <summary>
    /// Keeps a readable foreground on a fixed solid background, otherwise selects a neutral foreground.
    /// A translucent background must be composited over its backing surface first.
    /// </summary>
    public static Color OnSolid(Color preferred, Color background, double minimum = Text)
    {
        if (background.A != byte.MaxValue || Readability(preferred, background) >= minimum)
        {
            return preferred;
        }

        return ContrastingNeutral(background);
    }

    /// <summary>
    /// Chooses readable ink on a solid or translucent fill over the supplied backing surface.
    /// </summary>
    public static Color OnSolid(Color preferred, Color fill, Color backdrop, double minimum = Text) =>
        OnSolid(preferred, EffectiveFill(fill, backdrop), minimum);

    internal static Color EffectiveFill(Color fill, Color backdrop) =>
        fill.A < byte.MaxValue && backdrop.A == byte.MaxValue ? ColorUtils.OnBackground(fill, backdrop) : fill;

    internal static Color ContrastingNeutral(Color background) =>
        ColorUtils.Readability(Colors.Black, background) >= ColorUtils.Readability(Colors.White, background)
            ? Colors.Black
            : Colors.White;

    /// <summary>
    /// Resolves one foreground for a group of opaque brand surfaces, trying nearby authored shades for light ink
    /// before selecting dark ink. Pass the same background for states that share a fill.
    /// </summary>
    public static BrandSurfaceColors FitBrandSurface(Color preferred, Color light, Color dark, Color rest,
        Color hover, Color pressed, double minimum = Text, bool preserveForeground = false,
        ReadOnlySpan<Color> adjacentShades = default)
    {
        if (preserveForeground)
        {
            return FitSurfaceStates(preferred, rest, hover, pressed, minimum);
        }

        var length = checked(adjacentShades.Length + 2);
        Span<Color> shades = length <= 32 ? stackalloc Color[length] : new Color[length];
        shades[0] = hover;
        shades[1] = pressed;
        adjacentShades.CopyTo(shades[2..]);
        var white = IsLightInk(preferred) ? preferred : IsLightInk(light) ? light : Colors.White;

        if (FindLightInkSurface(white, rest, shades, minimum) is { } lightSurface)
        {
            return FitSurfaceStates(white, rest, hover, pressed, minimum, lightSurface);
        }
        if (white != Colors.White && FindLightInkSurface(Colors.White, rest, shades, minimum) is { } whiteSurface)
        {
            return FitSurfaceStates(Colors.White, rest, hover, pressed, minimum, whiteSurface);
        }

        var ink = OnSolid(IsLightInk(preferred) ? dark : preferred, rest, minimum);
        return FitSurfaceStates(ink, rest, hover, pressed, minimum);
    }

    internal static BrandSurfaceColors FitBrandStates(SurfaceColor foreground, SurfaceColor rest, SurfaceColor hover,
        SurfaceColor pressed, Color light, Color dark, double minimum, ReadOnlySpan<Color> shades)
    {
        if (!foreground.IsFixed && !rest.IsFixed && !hover.IsFixed && !pressed.IsFixed)
        {
            return FitBrandSurface(foreground.Color, light, dark, rest.Color, hover.Color, pressed.Color,
                minimum, adjacentShades: shades);
        }

        var fitted = FitBrandSurface(foreground.Color, light, dark, rest.Color, hover.Color, pressed.Color,
            minimum, preserveForeground: foreground.IsFixed, adjacentShades: shades);
        var fittedForeground = fitted.Foreground;
        var contrast = foreground.IsFixed ? double.PositiveInfinity : LowestContrastOnFixedFills(fittedForeground, rest, hover, pressed);
        if (contrast < minimum)
        {
            ReadOnlySpan<Color> candidates = [light, Colors.White, foreground.Color, dark, Colors.Black];
            foreach (var candidate in candidates)
            {
                if (candidate.A != byte.MaxValue)
                {
                    continue;
                }
                var candidateContrast = LowestContrastOnFixedFills(candidate, rest, hover, pressed);
                if (candidateContrast >= minimum)
                {
                    fittedForeground = candidate;
                    break;
                }
                if (candidateContrast > contrast)
                {
                    fittedForeground = candidate;
                    contrast = candidateContrast;
                }
            }
        }

        // Fixed foregrounds and backgrounds retain their configured values even when they conflict.
        var states = fittedForeground == fitted.Foreground
            ? fitted
            : FitSurfaceStates(fittedForeground, rest.Color, hover.Color, pressed.Color, minimum);
        return new BrandSurfaceColors(fittedForeground, rest.IsFixed ? rest.Color : states.Rest,
            hover.IsFixed ? hover.Color : states.Hover, pressed.IsFixed ? pressed.Color : states.Pressed);
    }

    private static double LowestContrastOnFixedFills(Color foreground, SurfaceColor rest, SurfaceColor hover, SurfaceColor pressed) =>
        Math.Min(
            rest.IsFixed ? Readability(foreground, rest.Color) : double.PositiveInfinity,
            Math.Min(hover.IsFixed ? Readability(foreground, hover.Color) : double.PositiveInfinity,
                pressed.IsFixed ? Readability(foreground, pressed.Color) : double.PositiveInfinity));

    /// <summary>
    /// Fits a foreground on a fixed surface, compositing the fill over its backdrop when needed.
    /// </summary>
    public static Color OnSurface(SurfaceColor foreground, Color fill, Color backdrop, double minimum = Text)
    {
        if (foreground.IsFixed || foreground.Color.A == 0)
        {
            return foreground.Color;
        }
        return FitForeground(foreground.Color, EffectiveFill(fill, backdrop), minimum);
    }

    internal static BrandSurfaceColors FitSurfaceStates(Color foreground, Color rest, Color hover, Color pressed,
        double minimum = Text, Color? contrastSurface = null)
    {
        Span<SurfaceState> states =
        [
            new(0, rest, FitSurface(rest, foreground, minimum, contrastSurface)),
            new(1, hover, FitSurface(hover, foreground, minimum, contrastSurface)),
            new(2, pressed, FitSurface(pressed, foreground, minimum, contrastSurface))
        ];
        if (states[0].Authored == states[0].Fitted && states[1].Authored == states[1].Fitted &&
            states[2].Authored == states[2].Fitted)
        {
            return new BrandSurfaceColors(foreground, rest, hover, pressed);
        }

        SeparateAdjustedStates(states, foreground);
        Span<Color> fills = stackalloc Color[3];
        foreach (var state in states)
        {
            fills[state.Index] = state.Fitted;
        }
        return new BrandSurfaceColors(foreground, fills[0], fills[1], fills[2]);
    }

    private static bool IsLightInk(Color color) => color.A == byte.MaxValue && color.GetLuminance() >= 0.7;

    private static Color? FindLightInkSurface(Color ink, Color rest, ReadOnlySpan<Color> shades, double minimum)
    {
        if (Readability(ink, rest) >= minimum)
        {
            return rest;
        }

        // Try the next darker surface tone and the shade immediately after it. A near-black end of a
        // long palette is not a suitable substitute for a bright brand surface.
        var brighter = rest.GetLuminance();
        var originalHue = rest.ToHsv();
        for (var step = 0; step < 2; step++)
        {
            Color? next = null;
            var nearest = double.NegativeInfinity;
            foreach (var shade in shades)
            {
                if (shade.A != byte.MaxValue)
                {
                    continue;
                }

                var luminance = shade.GetLuminance();
                if (luminance >= brighter || luminance <= nearest || !BelongsToBrand(originalHue, shade.ToHsv()))
                {
                    continue;
                }

                next = shade;
                nearest = luminance;
            }

            if (next is not { } candidate)
            {
                break;
            }
            if (Readability(ink, candidate) >= minimum)
            {
                return candidate;
            }
            brighter = nearest;
        }

        return null;
    }

    private static bool BelongsToBrand(HsvColor brand, HsvColor shade)
    {
        if (brand.S == 0)
        {
            return shade.S == 0;
        }

        // Light-neutral ink Tokens can also contain a darker neutral, so keep the actual hue family.
        var difference = Math.Abs(brand.H - shade.H);
        return shade.S > 0 && Math.Min(difference, 360 - difference) <= 45;
    }

    private static Color FitSurface(Color surface, Color foreground, double minimum, Color? contrastSurface)
    {
        if (foreground.A == 0 || Readability(foreground, surface) >= minimum)
        {
            return surface;
        }

        return contrastSurface is { } shade
            ? Toward(surface, foreground, shade, minimum).Color
            : FitTowardNeutral(surface, foreground, minimum);
    }

    private static void SeparateAdjustedStates(Span<SurfaceState> states, Color foreground)
    {
        var neutral = ContrastingNeutral(foreground);
        var direction = neutral == Colors.Black ? -1 : 1;
        states.Sort((left, right) => direction * left.Authored.GetLuminance().CompareTo(right.Authored.GetLuminance()));
        for (var i = 1; i < states.Length; i++)
        {
            var previous = states[i - 1];
            var current = states[i];
            if (current.Authored == previous.Authored)
            {
                states[i] = current with { Fitted = previous.Fitted };
                continue;
            }

            var difference = current.Authored.GetLuminance() - previous.Authored.GetLuminance();
            if (difference == 0)
            {
                continue;
            }

            // Retain the authored distinction when fitting compresses a set of states onto the contrast boundary.
            var separation = Math.Min(1.06, ColorUtils.Readability(previous.Authored, current.Authored));
            var fittedDifference = current.Fitted.GetLuminance() - previous.Fitted.GetLuminance();
            if (fittedDifference * direction <= 0 || ColorUtils.Readability(current.Fitted, previous.Fitted) < separation)
            {
                var fit = Toward(current.Fitted, previous.Fitted, neutral, separation, direction).Color;
                states[i] = current with { Fitted = fit };
            }
        }
    }

    private readonly record struct SurfaceState(int Index, Color Authored, Color Fitted);

    /// <summary>
    /// Adjusts the foreground toward a neutral endpoint until it reads on the supplied opaque background.
    /// </summary>
    public static Color FitForeground(Color preferred, Color background, double minimum = Text)
    {
        if (background.A != byte.MaxValue || Readability(preferred, background) >= minimum)
        {
            return preferred;
        }

        return FitTowardNeutral(preferred, background, minimum);
    }

    private static Color FitTowardNeutral(Color preferred, Color background, double minimum)
    {
        var darker  = Toward(preferred, background, Colors.Black, minimum);
        var lighter = Toward(preferred, background, Colors.White, minimum);
        if (double.IsPositiveInfinity(darker.Amount) && double.IsPositiveInfinity(lighter.Amount))
        {
            return PairContrast(darker.Color, background) >= PairContrast(lighter.Color, background)
                ? darker.Color : lighter.Color;
        }
        return darker.Amount <= lighter.Amount ? darker.Color : lighter.Color;
    }

    internal static double Readability(Color foreground, Color background)
    {
        var visible = foreground.A == byte.MaxValue ? foreground : ColorUtils.OnBackground(foreground, background);
        return ColorUtils.Readability(visible, background);
    }

    // Fitting a fill leaves the overlay fixed. Measure the visible ink over each candidate fill.
    private static double PairContrast(Color candidate, Color fixedColor) =>
        fixedColor.A == byte.MaxValue ? Readability(candidate, fixedColor) : Readability(fixedColor, candidate);

    private static (Color Color, double Amount) Toward(Color preferred, Color background, Color neutral, double minimum,
        int direction = 0)
    {
        var backgroundLuminance = background.GetLuminance();
        bool MeetsTarget(Color color) =>
            (direction == 0 || direction * (color.GetLuminance() - backgroundLuminance) > 0) &&
            PairContrast(color, background) >= minimum;

        if (!MeetsTarget(neutral))
        {
            return (neutral, double.PositiveInfinity);
        }

        var low    = 0.0;
        var high   = 1.0;
        var result = neutral;
        for (var i = 0; i < 10; ++i)
        {
            var amount    = (low + high) * 0.5;
            var candidate = Color.FromArgb(
                Mix(preferred.A, byte.MaxValue, amount),
                Mix(preferred.R, neutral.R, amount),
                Mix(preferred.G, neutral.G, amount),
                Mix(preferred.B, neutral.B, amount));
            if (MeetsTarget(candidate))
            {
                high   = amount;
                result = candidate;
            }
            else
            {
                low = amount;
            }
        }

        return (result, high);
    }

    private static byte Mix(byte from, byte to, double amount) => (byte)Math.Round(from + (to - from) * amount);
}

/// <summary>
/// The resolved foreground and solid fills of an interactive brand surface.
/// </summary>
/// <param name="Foreground">
/// The foreground shared by the three states.
/// </param>
/// <param name="Rest">
/// The normal or selected fill.
/// </param>
/// <param name="Hover">
/// The pointer-over fill.
/// </param>
/// <param name="Pressed">
/// The pressed fill.
/// </param>
public readonly record struct BrandSurfaceColors(Color Foreground, Color Rest, Color Hover, Color Pressed);

/// <summary>
/// A candidate color and whether its source requires the value to be preserved.
/// </summary>
/// <param name="Color">
/// The effective color.
/// </param>
/// <param name="IsFixed">
/// Whether fitting must preserve this color.
/// </param>
public readonly record struct SurfaceColor(Color Color, bool IsFixed = false)
{
    /// <summary>
    /// Resolves the candidate of a named output, preserving an explicit output override.
    /// </summary>
    public SurfaceColor OrDefault(SurfaceColor candidate) => IsFixed ? this : candidate;

    /// <summary>
    /// Uses a language-authored value as an adjustable candidate.
    /// </summary>
    public static implicit operator SurfaceColor(Color color) => new(color);
}

/// <summary>
/// Color candidates for a shared foreground and its interaction states.
/// </summary>
/// <param name="Foreground">
/// Preferred foreground.
/// </param>
/// <param name="Rest">
/// Normal fill.
/// </param>
/// <param name="Hover">
/// Pointer-over fill, defaulting to the normal fill.
/// </param>
/// <param name="Pressed">
/// Pressed fill, defaulting to the pointer-over fill.
/// </param>
public readonly record struct SurfaceStateInputs(SurfaceColor Foreground, SurfaceColor Rest,
    SurfaceColor? Hover = null, SurfaceColor? Pressed = null);

/// <summary>
/// Fits the effective inputs of a grouped write according to the selected value package.
/// </summary>
public delegate BrandSurfaceColors SurfaceStateSolver(SurfacePalette palette, SurfaceStateInputs inputs);

/// <summary>
/// Context for fitting colors on an opaque backing surface.
/// </summary>
/// <param name="Light">
/// Light ink.
/// </param>
/// <param name="Dark">
/// Dark ink.
/// </param>
/// <param name="Backdrop">
/// Backing surface.
/// </param>
/// <param name="Brand">
/// Normal brand fill.
/// </param>
/// <param name="Hover">
/// Hover brand fill.
/// </param>
/// <param name="Active">
/// Pressed brand fill.
/// </param>
public readonly record struct SurfacePalette(Color Light, Color Dark, Color Backdrop, Color Brand,
    Color Hover, Color Active)
{
    /// <summary>
    /// Fits a language's brand fills while keeping explicitly configured members.
    /// </summary>
    public BrandSurfaceColors FitBrand(SurfaceStateInputs inputs, double minimum = ColorContrast.Text) =>
        FitBrand(inputs, minimum, [Brand, Hover, Active]);

    /// <summary>
    /// Fits the effective inputs using the adjacent shades supplied by the design language.
    /// </summary>
    public BrandSurfaceColors FitBrand(SurfaceStateInputs inputs, double minimum, ReadOnlySpan<Color> shades)
    {
        var foreground = inputs.Foreground;
        var background = inputs.Rest;
        var over = inputs.Hover ?? background;
        var down = inputs.Pressed ?? over;
        var rest = Opaque(background);
        var effectiveOver = Opaque(over);
        var effectiveDown = Opaque(down);
        if (foreground.Color.A == 0 || !HasOpaqueBackgrounds(rest, effectiveOver, effectiveDown))
        {
            return new BrandSurfaceColors(foreground.Color, background.Color, over.Color, down.Color);
        }

        var visible = foreground.IsFixed || foreground.Color.A == byte.MaxValue
            ? foreground.Color : ColorUtils.OnBackground(foreground.Color, rest.Color);
        var result = ColorContrast.FitBrandStates(foreground with { Color = visible }, rest, effectiveOver, effectiveDown,
            Light, Dark, minimum, shades);
        return new BrandSurfaceColors(foreground.IsFixed ? foreground.Color : result.Foreground,
            OriginalColor(background, rest, result.Rest), OriginalColor(over, effectiveOver, result.Hover),
            OriginalColor(down, effectiveDown, result.Pressed));
    }

    private static bool HasOpaqueBackgrounds(SurfaceColor rest, SurfaceColor hover, SurfaceColor pressed) =>
        rest.Color.A == byte.MaxValue && hover.Color.A == byte.MaxValue && pressed.Color.A == byte.MaxValue;

    private SurfaceColor Opaque(SurfaceColor input) =>
        input with { Color = ColorContrast.EffectiveFill(input.Color, Backdrop) };

    private static Color OriginalColor(SurfaceColor authored, SurfaceColor effective, Color resolved) =>
        authored.IsFixed || effective.Color == resolved ? authored.Color : resolved;

    /// <summary>
    /// Preserves the authored foreground on one state, choosing readable language ink for a new fill.
    /// </summary>
    public Color OnFill(SurfaceColor preferred, Color fill, double minimum = ColorContrast.Text)
    {
        var background = ColorContrast.EffectiveFill(fill, Backdrop);
        if (preferred.IsFixed || preferred.Color.A == 0 || background.A != byte.MaxValue ||
            ColorContrast.Readability(preferred.Color, background) >= minimum)
        {
            return preferred.Color;
        }
        var neutral = ColorContrast.Readability(Light, background) > ColorContrast.Readability(Dark, background)
            ? Light : Dark;
        return ColorContrast.OnSolid(neutral, background, minimum);
    }

    /// <summary>
    /// Fits only the foreground, measuring it against the least readable of the supplied fills.
    /// </summary>
    public BrandSurfaceColors FitOnFixedFills(SurfaceStateInputs inputs, double minimum = ColorContrast.Text)
    {
        var rest = inputs.Rest.Color;
        var hover = inputs.Hover?.Color ?? rest;
        var pressed = inputs.Pressed?.Color ?? hover;
        var ink = OnFills(inputs.Foreground, rest, hover, pressed, minimum);
        return new BrandSurfaceColors(ink, rest, hover, pressed);
    }

    internal Color OnFills(SurfaceColor foreground, Color rest, Color hover, Color pressed, double minimum)
    {
        if (foreground.IsFixed || foreground.Color.A == 0)
        {
            return foreground.Color;
        }
        rest = Opaque(rest).Color;
        hover = Opaque(hover).Color;
        pressed = Opaque(pressed).Color;
        if (rest.A != byte.MaxValue || hover.A != byte.MaxValue || pressed.A != byte.MaxValue)
        {
            return foreground.Color;
        }
        var hardest = ColorContrast.Readability(foreground.Color, rest) <= ColorContrast.Readability(foreground.Color, hover)
            ? rest : hover;
        if (ColorContrast.Readability(foreground.Color, pressed) < ColorContrast.Readability(foreground.Color, hardest))
        {
            hardest = pressed;
        }
        var fitted = ColorContrast.FitForeground(foreground.Color, hardest, minimum);
        double Lowest(Color ink) => Math.Min(ColorContrast.Readability(ink, rest),
            Math.Min(ColorContrast.Readability(ink, hover), ColorContrast.Readability(ink, pressed)));
        if (Lowest(fitted) >= minimum)
        {
            return fitted;
        }
        var neutral = Lowest(Light) > Lowest(Dark) ? Light : Dark;
        return Lowest(neutral) > Lowest(fitted) ? neutral : fitted;
    }
}
