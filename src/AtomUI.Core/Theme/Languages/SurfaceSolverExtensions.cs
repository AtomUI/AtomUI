using AtomUI.Media;
using Avalonia.Media;

namespace AtomUI.Theme.Languages;

/// <summary>
/// Shorthands for control rules that pair a foreground with a fill through the rule of a usage
/// (<see cref="TokenEvaluationContext{TLanguageToken}.SurfaceSolver" />).
/// </summary>
public static class SurfaceSolverExtensions
{
    /// <summary>
    /// The foreground the rule gives <paramref name="foreground" /> on <paramref name="fill" />, which stays as given.
    /// A translucent fill is composited over <paramref name="backdrop" />.
    /// </summary>
    /// <param name="solver">
    /// The rule of the usage.
    /// </param>
    /// <param name="foreground">
    /// The preferred foreground; a fixed one is kept.
    /// </param>
    /// <param name="fill">
    /// The fill the foreground is drawn on.
    /// </param>
    /// <param name="backdrop">
    /// The opaque surface under a translucent fill.
    /// </param>
    /// <param name="light">
    /// The light ink of the language; white when omitted.
    /// </param>
    /// <param name="dark">
    /// The dark ink of the language; black when omitted.
    /// </param>
    public static Color OnFixedFill(this SurfaceSolver solver, SurfaceColor foreground, Color fill, Color backdrop,
        Color? light = null, Color? dark = null)
    {
        var palette = new SurfacePalette(light ?? Colors.White, dark ?? Colors.Black, backdrop, fill, fill, fill);
        return solver(palette, new SurfaceStateInputs(foreground, new SurfaceColor(fill, true)), []).Foreground;
    }

    /// <summary>
    /// The foreground the rule gives <paramref name="foreground" /> shared by the rest, hover and pressed fills, which
    /// stay as given; the least readable fill counts. Translucent fills are composited over <paramref name="backdrop" />.
    /// </summary>
    public static Color OnFixedFills(this SurfaceSolver solver, SurfaceColor foreground, Color rest, Color hover,
        Color pressed, Color backdrop, Color? light = null, Color? dark = null)
    {
        var palette = new SurfacePalette(light ?? Colors.White, dark ?? Colors.Black, backdrop, rest, hover, pressed);
        return solver(palette, new SurfaceStateInputs(foreground, new SurfaceColor(rest, true),
            new SurfaceColor(hover, true), new SurfaceColor(pressed, true)), []).Foreground;
    }
}
