using AtomUI.Theme;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Compilation;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// The colors antd's <c>genPresetColor</c> takes from one palette: steps 1 (<c>lightColor</c>), 3
/// (<c>lightBorderColor</c>), 6 (<c>darkColor</c>) and 7 (<c>textColor</c>).
/// </summary>
internal readonly record struct PresetColorSet(Color LightColor, Color LightBorderColor, Color DarkColor, Color TextColor, Color NextShade)
{
    internal static PresetColorSet From(IReadOnlyList<Color> palette) =>
        new(palette[0], palette[2], palette[5], palette[6], palette[7]);
}

/// <summary>
/// Preset colors of the controls that accept a preset color name (Tag, Badge, RibbonBadge, ToolTip). The colors come
/// from the theme snapshot's preset palettes, which the theme compiler builds once per snapshot with the snapshot's
/// algorithm (dark palettes under a dark theme), so a lookup never rebuilds a palette per control instance and preset
/// colors follow the theme. Controls re-resolve when their theme snapshot changes
/// (<c>ThemeTokenResolver.Subscribe</c>). Custom colors derive the same steps with the palette algorithm of the
/// snapshot's appearance.
/// </summary>
internal static class PresetColorPalette
{
    private static readonly PaletteGenerateOption s_darkPaletteOption = new() { ThemeVariant = ThemeVariant.Dark };

    /// <summary>
    /// Matches a preset color name (<c>red</c>, <c>geekblue</c>, ...) case-insensitively, ignoring leading and
    /// trailing whitespace.
    /// </summary>
    /// <returns>
    /// <c>true</c> with the matched preset in <paramref name="color" />, or <c>false</c> with
    /// <paramref name="color" /> set to <c>null</c>.
    /// </returns>
    internal static bool TryParse(ReadOnlySpan<char> name, out PresetPrimaryColor color)
    {
        var trimmed = name.Trim();
        foreach (var candidate in PresetPrimaryColor.AllColorTypes())
        {
            if (candidate.Name().AsSpan().Equals(trimmed, StringComparison.OrdinalIgnoreCase))
            {
                color = candidate;
                return true;
            }
        }

        color = null!;
        return false;
    }

    /// <summary>
    /// The genPresetColor colors of a preset in the snapshot's palettes.
    /// </summary>
    /// <returns>
    /// <c>true</c> with the preset's colors in <paramref name="colors" /> when the snapshot's palettes contain
    /// the preset, or <c>false</c> with <paramref name="colors" /> set to <c>default</c>.
    /// </returns>
    internal static bool TryResolve(ThemeSnapshot snapshot, PresetPrimaryColor color, out PresetColorSet colors)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.PresetColorPalettes.TryGetValue(color, out var palette))
        {
            colors = PresetColorSet.From(palette.ColorSequence);
            return true;
        }

        colors = default;
        return false;
    }

    /// <summary>
    /// The full palette of a preset in the snapshot, ten steps from step 1.
    /// </summary>
    internal static bool TryResolveSequence(ThemeSnapshot snapshot, PresetPrimaryColor color,
        out IReadOnlyList<Color> sequence) => TryResolveSequence(snapshot, color, snapshot.Appearance, out sequence);

    /// <summary>
    /// The full palette of a preset for <paramref name="appearance" />: the snapshot's palette when the appearance is
    /// the snapshot's, otherwise the framework palette of that appearance, for a control whose appearance is fixed apart
    /// from its scope.
    /// </summary>
    internal static bool TryResolveSequence(ThemeSnapshot snapshot, PresetPrimaryColor color, ThemeAppearance appearance,
        out IReadOnlyList<Color> sequence)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (appearance != snapshot.Appearance)
        {
            sequence = PresetPalettes.GetPresetPalette(color, appearance == ThemeAppearance.Dark).ColorSequence;
            return true;
        }
        if (snapshot.PresetColorPalettes.TryGetValue(color, out var palette))
        {
            sequence = palette.ColorSequence;
            return true;
        }

        sequence = [];
        return false;
    }

    /// <summary>
    /// The full palette of a custom seed color, generated for the snapshot's appearance; step 6 is the seed.
    /// </summary>
    internal static IReadOnlyList<Color> ResolveCustomSequence(ThemeSnapshot snapshot, Color seed) =>
        ResolveCustomSequence(seed, snapshot.Appearance);

    /// <summary>
    /// The full palette of a custom seed color generated for <paramref name="appearance" />; step 6 is the seed.
    /// </summary>
    internal static IReadOnlyList<Color> ResolveCustomSequence(Color seed, ThemeAppearance appearance) =>
        PaletteGenerator.GeneratePalette(seed, appearance == ThemeAppearance.Dark ? s_darkPaletteOption : null);

    /// <summary>
    /// The genPresetColor colors of a custom seed color, generated for the snapshot's appearance.
    /// </summary>
    internal static PresetColorSet ResolveCustom(Color seed, ThemeAppearance appearance) =>
        PresetColorSet.From(ResolveCustomSequence(seed, appearance));

    internal static PresetColorSet ResolveCustom(ThemeSnapshot snapshot, Color seed)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var option = snapshot.Appearance == ThemeAppearance.Dark ? s_darkPaletteOption : null;
        return PresetColorSet.From(PaletteGenerator.GeneratePalette(seed, option));
    }
}
