using AtomUI.Theme;
using AtomUI.Controls.Primitives;
using System.Runtime.CompilerServices;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Resources;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal struct TagCalcColor
{
    public Color LightColor { get; set; } // Palette color 1
    public Color LightBorderColor { get; set; } // Palette color 3
    public Color DarkColor { get; set; } // Palette color 6
    public Color TextColor { get; set; } // Palette color 7
    public Color NextShade { get; set; } // Palette color 8
}

internal struct TagStatusCalcColor
{
    public Color Color { get; set; }
    public Color Background { get; set; }
    public Color BorderColor { get; set; }
}

/// <summary>
/// The preset and status colors of one theme snapshot. A snapshot is immutable, so the table is built once
/// per snapshot and shared by every tag that resolves against it.
/// </summary>
internal sealed class TagColorTable
{
    private enum StatusSlot
    {
        Success,
        Info,
        Warning,
        Error,
        Primary
    }

    // One table per snapshot and appearance: a tag whose appearance is fixed apart from its scope reads the preset
    // palettes of its own appearance.
    private static readonly ConditionalWeakTable<ThemeSnapshot, TagColorTable?[]> s_tables = new();
    private static readonly ThemeTokenResolver s_themeTokenResolver = new();

    private static readonly (string Name, PresetPrimaryColor Color)[] PresetColorEntries =
    [
        (nameof(PresetColorType.Red), PresetPrimaryColor.Red),
        (nameof(PresetColorType.Volcano), PresetPrimaryColor.Volcano),
        (nameof(PresetColorType.Orange), PresetPrimaryColor.Orange),
        (nameof(PresetColorType.Gold), PresetPrimaryColor.Gold),
        (nameof(PresetColorType.Yellow), PresetPrimaryColor.Yellow),
        (nameof(PresetColorType.Lime), PresetPrimaryColor.Lime),
        (nameof(PresetColorType.Green), PresetPrimaryColor.Green),
        (nameof(PresetColorType.Cyan), PresetPrimaryColor.Cyan),
        (nameof(PresetColorType.Blue), PresetPrimaryColor.Blue),
        (nameof(PresetColorType.GeekBlue), PresetPrimaryColor.GeekBlue),
        (nameof(PresetColorType.Purple), PresetPrimaryColor.Purple),
        (nameof(PresetColorType.Pink), PresetPrimaryColor.Pink),
        (nameof(PresetColorType.Magenta), PresetPrimaryColor.Magenta),
        (nameof(PresetColorType.Grey), PresetPrimaryColor.Grey)
    ];

    private readonly TagCalcColor?[] _presets;
    private readonly TagStatusCalcColor[] _statuses;

    internal Color SolidTextColor { get; }

    private TagColorTable(ThemeSnapshot snapshot, ThemeAppearance appearance)
    {
        _presets = new TagCalcColor?[PresetColorEntries.Length];
        for (var i = 0; i < PresetColorEntries.Length; i++)
        {
            if (!PresetColorPalette.TryResolveSequence(snapshot, PresetColorEntries[i].Color, appearance,
                    out var sequence) || sequence.Count < 8)
            {
                continue;
            }

            _presets[i] = new TagCalcColor
            {
                LightColor       = sequence[0],
                LightBorderColor = sequence[2],
                DarkColor        = sequence[5],
                TextColor        = sequence[6],
                NextShade        = sequence[7]
            };
        }

        _statuses =
        [
            Status(snapshot, SharedTokenKind.ColorSuccess, SharedTokenKind.ColorSuccessBg, SharedTokenKind.ColorSuccessBorder),
            Status(snapshot, SharedTokenKind.ColorInfo, SharedTokenKind.ColorInfoBg, SharedTokenKind.ColorInfoBorder),
            Status(snapshot, SharedTokenKind.ColorWarning, SharedTokenKind.ColorWarningBg, SharedTokenKind.ColorWarningBorder),
            Status(snapshot, SharedTokenKind.ColorError, SharedTokenKind.ColorErrorBg, SharedTokenKind.ColorErrorBorder),
            Status(snapshot, SharedTokenKind.ColorPrimary, SharedTokenKind.ColorPrimaryBg, SharedTokenKind.ColorPrimaryBorder)
        ];
        SolidTextColor = Global(snapshot, SharedTokenKind.ColorTextLightSolid);
    }

    internal static TagColorTable For(ThemeSnapshot snapshot) => For(snapshot, snapshot.Appearance);

    internal static TagColorTable For(ThemeSnapshot snapshot, ThemeAppearance appearance)
    {
        var tables = s_tables.GetValue(snapshot, static _ => new TagColorTable?[2]);
        var index = appearance == ThemeAppearance.Dark ? 1 : 0;
        return tables[index] ??= new TagColorTable(snapshot, appearance);
    }

    /// <summary>
    /// The colors of <paramref name="preset" />, a name <see cref="InstanceColor" /> parsed; <see langword="false" /> for
    /// a preset the tag does not paint or the palettes of the snapshot do not contain.
    /// </summary>
    internal bool TryGetPreset(PresetPrimaryColor preset, out TagCalcColor color)
    {
        for (var i = 0; i < PresetColorEntries.Length; i++)
        {
            if (Equals(PresetColorEntries[i].Color, preset) && _presets[i] is { } value)
            {
                color = value;
                return true;
            }
        }

        color = default;
        return false;
    }

    /// <summary>
    /// The colors of <paramref name="status" />, a name <see cref="InstanceColor" /> parsed with its aliases.
    /// </summary>
    internal TagStatusCalcColor GetStatus(InstanceStatusColor status) => _statuses[(int)(status switch
    {
        InstanceStatusColor.Success => StatusSlot.Success,
        InstanceStatusColor.Info => StatusSlot.Info,
        InstanceStatusColor.Warning => StatusSlot.Warning,
        InstanceStatusColor.Error => StatusSlot.Error,
        _ => StatusSlot.Primary
    })];

    private static TagStatusCalcColor Status(
        ThemeSnapshot snapshot, SharedTokenKind color, SharedTokenKind background, SharedTokenKind border)
    {
        return new TagStatusCalcColor
        {
            Color       = Global(snapshot, color),
            Background  = Global(snapshot, background),
            BorderColor = Global(snapshot, border)
        };
    }

    private static Color Global(ThemeSnapshot snapshot, SharedTokenKind kind)
    {
        return s_themeTokenResolver.GetGlobal<Color>(snapshot, (int)kind);
    }
}
