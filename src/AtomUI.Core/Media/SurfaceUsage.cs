using Avalonia.Media;

namespace AtomUI.Media;

/// <summary>
/// What a foreground draws on a fill, which decides the contrast target and which of the two may change.
/// </summary>
public enum SurfaceUsage
{
    /// <summary>
    /// A label on a colored solid fill that the color names, such as a solid tag, a count badge, a ribbon or a colored
    /// tooltip: the fill may move along its color scale so that the light ink reads, at the text target.
    /// </summary>
    SolidLabel,

    /// <summary>
    /// A label shared by the rest, hover and pressed fills of a colored solid surface, such as a preset button: the
    /// fills may move along their scale, the lowest contrast of the states counts, at the text target.
    /// </summary>
    SolidLabelStates,

    /// <summary>
    /// Text on a fill that stays as given, such as a tinted tag, a selected row or an avatar: only the text changes, at
    /// the text target.
    /// </summary>
    LabelOnFill,

    /// <summary>
    /// A mark that carries a state on its own, such as a check mark or an icon on a fill that stays as given: only the
    /// mark changes, at the graphic target.
    /// </summary>
    IndicatorOnFill
}

/// <summary>
/// Fits a foreground and its fills for one <see cref="SurfaceUsage" />.
/// </summary>
/// <param name="palette">
/// The inks and the backdrop; <see cref="SurfacePalette.Brand" />, <see cref="SurfacePalette.Hover" /> and
/// <see cref="SurfacePalette.Active" /> carry the fills of the surface.
/// </param>
/// <param name="inputs">
/// The preferred foreground and the fills, with the members that must be kept.
/// </param>
/// <param name="shades">
/// The shades of the color scale that a fill may move to, from the scale of the color the instance names.
/// </param>
public delegate BrandSurfaceColors SurfaceSolver(SurfacePalette palette, SurfaceStateInputs inputs,
    ReadOnlySpan<Color> shades);

/// <summary>
/// The framework rules for each <see cref="SurfaceUsage" />. A design language replaces them through its
/// <c>SurfaceContrastScheme</c>.
/// </summary>
public static class SurfaceSolvers
{
    /// <summary>
    /// The contrast added to the text target on a translucent fill, which the renderer composites and rounds.
    /// </summary>
    public const double TranslucentTextMargin = 0.06;

    /// <summary>
    /// Light ink first: the fill, or a nearby darker shade of its scale, that keeps the light ink readable; dark ink on
    /// the unchanged fill when the scale has no such shade. Fills that must be kept, such as a brush the application
    /// supplies, stay as given: the preferred ink is kept where it reads on all of them, otherwise the light or the
    /// dark ink of the language that reads better.
    /// </summary>
    public static BrandSurfaceColors WhiteFirst(SurfacePalette palette, SurfaceStateInputs inputs,
        ReadOnlySpan<Color> shades)
    {
        if (!AllFixed(inputs))
        {
            return palette.FitBrand(inputs, ColorContrast.Text, shades);
        }
        var rest = inputs.Rest.Color;
        var hover = inputs.Hover?.Color ?? rest;
        var pressed = inputs.Pressed?.Color ?? hover;
        if (inputs.Foreground.IsFixed)
        {
            return new BrandSurfaceColors(inputs.Foreground.Color, rest, hover, pressed);
        }
        var ink = inputs.Foreground.Color;
        var fills = new[] { Opaque(palette, rest), Opaque(palette, hover), Opaque(palette, pressed) };
        // A translucent fill is composited over the backdrop; the renderer rounds that blend, so the text keeps the same
        // margin TextOnFixedFills keeps.
        var minimum = IsTranslucent(inputs) ? ColorContrast.Text + TranslucentTextMargin : ColorContrast.Text;
        if (ink.A == 0 || fills.Any(fill => fill.A != byte.MaxValue) || Lowest(ink, fills) >= minimum)
        {
            return new BrandSurfaceColors(ink, rest, hover, pressed);
        }
        var neutral = Lowest(palette.Light, fills) >= Lowest(palette.Dark, fills) ? palette.Light : palette.Dark;
        if (Lowest(neutral, fills) < minimum)
        {
            var white = Lowest(Colors.White, fills);
            var black = Lowest(Colors.Black, fills);
            neutral = Math.Max(white, black) > Lowest(neutral, fills) ? white >= black ? Colors.White : Colors.Black
                : neutral;
        }
        // An ink is replaced only by one that reads better across the states.
        return new BrandSurfaceColors(Lowest(neutral, fills) > Lowest(ink, fills) ? neutral : ink, rest, hover, pressed);
    }

    /// <summary>
    /// Keeps the fills and fits the text on the least readable of them, with <see cref="TranslucentTextMargin" /> on a
    /// translucent fill.
    /// </summary>
    public static BrandSurfaceColors TextOnFixedFills(SurfacePalette palette, SurfaceStateInputs inputs,
        ReadOnlySpan<Color> shades) =>
        palette.FitOnFixedFills(inputs, IsTranslucent(inputs)
            ? ColorContrast.Text + TranslucentTextMargin
            : ColorContrast.Text);

    /// <summary>
    /// Keeps the fills and fits a mark on the least readable of them.
    /// </summary>
    public static BrandSurfaceColors IndicatorOnFixedFills(SurfacePalette palette, SurfaceStateInputs inputs,
        ReadOnlySpan<Color> shades) =>
        palette.FitOnFixedFills(inputs, ColorContrast.Indicator);

    /// <summary>
    /// The label of a theme pair that the language declares as two candidate tokens rather than one, such as the inner
    /// label of a progress bar: <paramref name="preferred" /> where it reaches the text target on the opaque
    /// <paramref name="fill" />, otherwise the more readable of the two. It never returns a color outside the candidates,
    /// so the theme pair is not rewritten.
    /// </summary>
    public static Color ThemeCandidate(Color fill, Color preferred, Color other)
    {
        var readability = ColorContrast.Readability(preferred, fill);
        return readability >= ColorContrast.Text || readability >= ColorContrast.Readability(other, fill)
            ? preferred
            : other;
    }

    /// <summary>
    /// The framework rule of <paramref name="usage" />.
    /// </summary>
    public static SurfaceSolver For(SurfaceUsage usage) => usage switch
    {
        SurfaceUsage.SolidLabel or SurfaceUsage.SolidLabelStates => WhiteFirst,
        SurfaceUsage.LabelOnFill => TextOnFixedFills,
        SurfaceUsage.IndicatorOnFill => IndicatorOnFixedFills,
        _ => throw new ArgumentOutOfRangeException(nameof(usage), usage, null)
    };

    private static bool AllFixed(SurfaceStateInputs inputs) =>
        inputs.Rest.IsFixed && (inputs.Hover?.IsFixed ?? true) && (inputs.Pressed?.IsFixed ?? true);

    private static bool IsTranslucent(SurfaceStateInputs inputs) =>
        inputs.Rest.Color.A is > 0 and < byte.MaxValue ||
        inputs.Hover?.Color.A is > 0 and < byte.MaxValue ||
        inputs.Pressed?.Color.A is > 0 and < byte.MaxValue;

    private static Color Opaque(SurfacePalette palette, Color fill) => ColorContrast.EffectiveFill(fill, palette.Backdrop);

    private static double Lowest(Color ink, Color[] fills)
    {
        var lowest = double.PositiveInfinity;
        foreach (var fill in fills)
        {
            lowest = Math.Min(lowest, ColorContrast.Readability(ink, fill));
        }
        return lowest;
    }
}
