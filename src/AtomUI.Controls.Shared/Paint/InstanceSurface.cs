using AtomUI.Media;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// A status a control instance can name for its color.
/// </summary>
internal enum InstanceStatusColor
{
    Primary,
    Success,
    Info,
    Warning,
    Error
}

/// <summary>
/// A color a control instance names at run time: a preset name (<c>green</c>), a status name (<c>success</c>) or a
/// color value (<c>#52c41a</c>, <c>Red</c> when no preset matches).
/// </summary>
internal readonly record struct InstanceColor
{
    private InstanceColor(PresetPrimaryColor? preset, InstanceStatusColor? status, Color value)
    {
        Preset = preset;
        Status = status;
        Value  = value;
    }

    /// <summary>
    /// The named preset, or <see langword="null" />.
    /// </summary>
    public PresetPrimaryColor? Preset { get; }

    /// <summary>
    /// The named status, or <see langword="null" />.
    /// </summary>
    public InstanceStatusColor? Status { get; }

    /// <summary>
    /// The color of a value; unused for a preset or a status.
    /// </summary>
    public Color Value { get; }

    public static InstanceColor FromPreset(PresetPrimaryColor preset) => new(preset, null, default);

    public static InstanceColor FromStatus(InstanceStatusColor status) => new(null, status, default);

    public static InstanceColor FromValue(Color value) => new(null, null, value);

    /// <summary>
    /// Parses a preset name, a status name or a color value, ignoring case and surrounding whitespace. <c>danger</c>
    /// is an alias of <c>error</c> and <c>processing</c> of <c>info</c>.
    /// </summary>
    public static bool TryParse(ReadOnlySpan<char> text, out InstanceColor color)
    {
        var trimmed = text.Trim();
        if (trimmed.IsEmpty)
        {
            color = default;
            return false;
        }
        if (PresetColorPalette.TryParse(trimmed, out var preset))
        {
            color = FromPreset(preset);
            return true;
        }
        if (TryParseStatus(trimmed, out var status))
        {
            color = FromStatus(status);
            return true;
        }
        if (Color.TryParse(trimmed, out var value))
        {
            color = FromValue(value);
            return true;
        }
        color = default;
        return false;
    }

    /// <summary>
    /// Whether the color takes its value from the theme: a preset or a status.
    /// </summary>
    public bool IsNamed => Preset is not null || Status is not null;

    internal static bool TryParseStatus(ReadOnlySpan<char> text, out InstanceStatusColor status)
    {
        status = default;
        if (text.Equals("primary", StringComparison.OrdinalIgnoreCase))
        {
            status = InstanceStatusColor.Primary;
        }
        else if (text.Equals("success", StringComparison.OrdinalIgnoreCase))
        {
            status = InstanceStatusColor.Success;
        }
        else if (text.Equals("info", StringComparison.OrdinalIgnoreCase) ||
                 text.Equals("processing", StringComparison.OrdinalIgnoreCase))
        {
            status = InstanceStatusColor.Info;
        }
        else if (text.Equals("warning", StringComparison.OrdinalIgnoreCase))
        {
            status = InstanceStatusColor.Warning;
        }
        else if (text.Equals("error", StringComparison.OrdinalIgnoreCase) ||
                 text.Equals("danger", StringComparison.OrdinalIgnoreCase))
        {
            status = InstanceStatusColor.Error;
        }
        else
        {
            return false;
        }
        return true;
    }
}

/// <summary>
/// A color with the two shades of its scale that a solid fill may move to.
/// </summary>
/// <param name="Base">
/// The color as named: step 6 of a preset scale, the status color, or the value.
/// </param>
/// <param name="NextShade">
/// The next darker shade: the neighbor of step 6 on the darker side of the scale (step 7 in a light palette, step 5 in a
/// dark one). A status color uses the scale generated from it for the appearance.
/// </param>
/// <param name="FarShade">
/// The shade after it in the same direction.
/// </param>
/// <param name="HasShades">
/// Whether the shades are known.
/// </param>
internal readonly record struct SurfaceScale(Color Base, Color NextShade, Color FarShade, bool HasShades)
{
    /// <summary>
    /// A fill without a scale, such as a brush the application supplies.
    /// </summary>
    public static SurfaceScale Fixed(Color color) => new(color, default, default, false);

    /// <summary>
    /// The scale of <paramref name="color" /> in <paramref name="snapshot" />, with the status colors of the control
    /// view <paramref name="controlSlot" /> when one is given.
    /// </summary>
    public static SurfaceScale Resolve(ThemeTokenResolver resolver, ThemeSnapshot snapshot, int? controlSlot,
        InstanceColor color)
    {
        // A control whose appearance is fixed apart from its scope reads the scales of its own appearance.
        var appearance = controlSlot is { } own ? snapshot.Controls[own].Appearance : snapshot.Appearance;
        if (color.Preset is { } preset)
        {
            return PresetColorPalette.TryResolveSequence(snapshot, preset, appearance, out var sequence) &&
                   sequence.Count > 7
                ? FromSequence(sequence, sequence[BaseStep])
                : Fixed(default);
        }
        if (color.Status is { } status)
        {
            // A status color moves along the darker side of its own scale, generated for the appearance as a custom
            // color is, so "success" behaves as "green" does.
            var main = StatusToken(status);
            var statusColor = controlSlot is { } slot
                ? resolver.GetEffectiveGlobal<Color>(snapshot, slot, (int)main)
                : resolver.GetGlobal<Color>(snapshot, (int)main);
            var statusScale = PresetColorPalette.ResolveCustomSequence(statusColor, appearance);
            return statusScale.Count > 7 ? FromSequence(statusScale, statusColor) : Fixed(statusColor);
        }
        // A custom color is scaled by the palette algorithm of the appearance, as preset scales are.
        var custom = PresetColorPalette.ResolveCustomSequence(color.Value, appearance);
        return custom.Count > 7 ? FromSequence(custom, color.Value) : Fixed(color.Value);
    }

    // Step 6 is the base of a ten-step palette (antd genPresetColor darkColor).
    private const int BaseStep = 5;

    // A light palette darkens toward step 10, a dark palette toward step 1: take the two neighbors on the darker side.
    internal static SurfaceScale FromSequence(IReadOnlyList<Color> sequence, Color baseColor)
    {
        var direction = sequence[BaseStep - 1].GetLuminance() < sequence[BaseStep + 1].GetLuminance() ? -1 : 1;
        return new SurfaceScale(baseColor, sequence[BaseStep + direction], sequence[BaseStep + 2 * direction], true);
    }

    /// <summary>
    /// The shades in order, or none.
    /// </summary>
    public Color[] Shades => HasShades ? [NextShade, FarShade] : [];

    internal static SharedTokenKind StatusToken(InstanceStatusColor status) => status switch
    {
        InstanceStatusColor.Primary => SharedTokenKind.ColorPrimary,
        InstanceStatusColor.Success => SharedTokenKind.ColorSuccess,
        InstanceStatusColor.Info => SharedTokenKind.ColorInfo,
        InstanceStatusColor.Warning => SharedTokenKind.ColorWarning,
        _ => SharedTokenKind.ColorError
    };
}

/// <summary>
/// The inks of a foreground and the backdrop under a fill, as they apply to one control view.
/// </summary>
/// <param name="Preferred">
/// The foreground the theme gives the part, and whether it must be kept.
/// </param>
/// <param name="Light">
/// The light ink of the language.
/// </param>
/// <param name="Dark">
/// The dark ink of the language.
/// </param>
/// <param name="Backdrop">
/// The opaque surface a translucent fill is composited over.
/// </param>
/// <param name="ViewSlot">
/// The control view the inks were read for; its variant selects the rule of the language, as at compile time.
/// <see langword="null" /> uses the variant of the scope.
/// </param>
internal readonly record struct SurfaceInks(SurfaceColor Preferred, Color Light, Color Dark, Color Backdrop,
    int? ViewSlot = null)
{
    /// <summary>
    /// Reads <c>ColorWhite</c>, <c>ColorBlack</c> and <c>ColorBgContainer</c> as they apply to
    /// <paramref name="owner" />: the effective globals of its control view (<see cref="ControlSlot(ThemeSnapshot, StyledElement)" />),
    /// so <c>Controls[...]</c> and scoped overrides reach them, or the globals of the snapshot without one. The preferred
    /// foreground is <paramref name="preferred" /> when given, otherwise <c>ColorTextLightSolid</c>.
    /// </summary>
    public static SurfaceInks Read(ThemeTokenResolver resolver, ThemeSnapshot snapshot, StyledElement owner,
        SurfaceColor? preferred = null) =>
        Read(resolver, snapshot, ControlSlot(snapshot, owner), preferred);

    /// <summary>
    /// Reads the inks of the control view <paramref name="slot" />, or of the snapshot for <see langword="null" />.
    /// </summary>
    public static SurfaceInks Read(ThemeTokenResolver resolver, ThemeSnapshot snapshot, int? slot,
        SurfaceColor? preferred = null)
    {
        Color Global(SharedTokenKind kind) => slot is { } own
            ? resolver.GetEffectiveGlobal<Color>(snapshot, own, (int)kind)
            : resolver.GetGlobal<Color>(snapshot, (int)kind);

        return new SurfaceInks(preferred ?? Global(SharedTokenKind.ColorTextLightSolid),
            Global(SharedTokenKind.ColorWhite), Global(SharedTokenKind.ColorBlack),
            Global(SharedTokenKind.ColorBgContainer), slot);
    }

    /// <summary>
    /// The value of the foreground token <paramref name="tokenKey" /> and whether it is set explicitly, looked up from
    /// the part that draws the foreground, then from the owner when the part does not resolve it. Returns
    /// <see langword="null" /> without a key or a solid value.
    /// </summary>
    public static SurfaceColor? ReadPreferred(object? tokenKey, StyledElement? part, StyledElement owner)
    {
        if (tokenKey is null)
        {
            return null;
        }
        foreach (var scope in new[] { part, owner })
        {
            if (scope is null)
            {
                continue;
            }
            var source = ThemeTokenResourceProvider.FindSource(scope, tokenKey);
            if (source.Value is ISolidColorBrush brush)
            {
                return new SurfaceColor(brush.Color.SetAlphaF(brush.Color.GetAlphaF() * brush.Opacity), source.IsFixed);
            }
        }
        return null;
    }

    /// <summary>
    /// The control view that applies to <paramref name="owner" />, the one both delivery paths read: the token owner the
    /// element's theme or its host gives it, which is the view its token resources and backdrop resolve against (a
    /// registered control is its own owner; a chip, a list item or a text block in a host's template is owned by the
    /// host); without one, the nearest registered type of its type hierarchy. <see langword="null" /> reads the globals
    /// of the snapshot.
    /// </summary>
    public static int? ControlSlot(ThemeSnapshot snapshot, StyledElement owner)
    {
        if (ThemeScope.GetTokenOwner(owner) is { } identity && snapshot.Registry.TryGetControl(identity, out var owned))
        {
            return owned.Slot;
        }
        for (var type = owner.GetType(); type is not null && type != typeof(object); type = type.BaseType)
        {
            if (snapshot.Registry.TryGetControl(type, out var descriptor))
            {
                return descriptor.Slot;
            }
        }
        return null;
    }
}

/// <summary>
/// Fits the foreground and the fills of a surface whose colors a control instance brings at run time, with the rule
/// that the design language of the snapshot gives the usage (<see cref="SurfaceContrastScheme" />), or the framework
/// rule.
/// </summary>
internal static class InstanceSurface
{
    /// <summary>
    /// Fits one fill and its foreground.
    /// </summary>
    /// <param name="snapshot">
    /// The snapshot whose language supplies the rule; <see langword="null" /> uses the framework rule.
    /// </param>
    /// <param name="usage">
    /// What the foreground draws.
    /// </param>
    /// <param name="inks">
    /// The inks and the backdrop.
    /// </param>
    /// <param name="fill">
    /// The fill; a fixed fill is kept.
    /// </param>
    /// <param name="shades">
    /// The shades a fill that is not fixed may move to.
    /// </param>
    public static BrandSurfaceColors Resolve(ThemeSnapshot? snapshot, SurfaceUsage usage, in SurfaceInks inks,
        SurfaceColor fill, ReadOnlySpan<Color> shades) =>
        Resolve(snapshot, usage, inks, new SurfaceStateInputs(inks.Preferred, fill), shades);

    /// <summary>
    /// Fits the fills of several states and their shared foreground. <see cref="SurfaceStateInputs.Foreground" />
    /// replaces the preferred ink of <paramref name="inks" />.
    /// </summary>
    public static BrandSurfaceColors Resolve(ThemeSnapshot? snapshot, SurfaceUsage usage, in SurfaceInks inks,
        SurfaceStateInputs inputs, ReadOnlySpan<Color> shades)
    {
        var rest = inputs.Rest.Color;
        var hover = inputs.Hover?.Color ?? rest;
        var pressed = inputs.Pressed?.Color ?? hover;
        var palette = new SurfacePalette(inks.Light, inks.Dark, inks.Backdrop, rest, hover, pressed);
        return SurfaceContrastSelection.Resolve(snapshot, inks.ViewSlot, usage)(palette, inputs, shades);
    }

    private static readonly ThemeTokenResolver s_resolver = new();

    /// <summary>
    /// Fits a solid fill of <paramref name="color" /> and its label for <paramref name="owner" />, by the
    /// <see cref="SurfaceUsage.SolidLabel" /> rule of its language. Returns <see langword="false" /> when no theme
    /// snapshot applies to the owner.
    /// </summary>
    /// <param name="owner">
    /// The control whose theme scope and control view apply.
    /// </param>
    /// <param name="color">
    /// The named color.
    /// </param>
    /// <param name="preferred">
    /// The foreground the theme gives the label; <see langword="null" /> uses <c>ColorTextLightSolid</c>.
    /// </param>
    /// <param name="paint">
    /// The fitted fill in <see cref="BrandSurfaceColors.Rest" /> and the label in
    /// <see cref="BrandSurfaceColors.Foreground" />.
    /// </param>
    /// <param name="fitScope">
    /// The element whose <see cref="ColorFit.ModeProperty" /> applies; the owner when omitted.
    /// </param>
    public static bool TryResolveSolidLabel(StyledElement owner, InstanceColor color,
        SurfaceColor? preferred, out BrandSurfaceColors paint, StyledElement? fitScope = null)
    {
        if (ThemeScope.ResolveContext(owner)?.Snapshot is not { } snapshot)
        {
            paint = default;
            return false;
        }
        var scale = SurfaceScale.Resolve(s_resolver, snapshot, SurfaceInks.ControlSlot(snapshot, owner), color);
        var inks = SurfaceInks.Read(s_resolver, snapshot, owner, preferred);
        // ColorFit.Mode = Preserve draws the color as named: the fill is fixed and only the label is chosen.
        var fill = new SurfaceColor(scale.Base, ColorFit.Preserves(fitScope ?? owner));
        paint = Resolve(snapshot, SurfaceUsage.SolidLabel, inks, fill, scale.Shades);
        return true;
    }
}

/// <summary>
/// Keeps the instance colors of a control current with its theme: while tracking, every theme publication and every
/// change of the theme scope calls the refresh of the owner. The owner refreshes itself when its color changes and
/// when it starts tracking.
/// </summary>
internal sealed class InstanceSurfaceTracker : IDisposable
{
    private static readonly ThemeTokenResolver s_resolver = new();
    private readonly StyledElement _owner;
    private readonly Action _refresh;
    private IDisposable? _subscription;

    public InstanceSurfaceTracker(StyledElement owner, Action refresh)
    {
        _owner   = owner;
        _refresh = refresh;
    }

    /// <summary>
    /// Whether the owner is subscribed.
    /// </summary>
    public bool IsTracking => _subscription is not null;

    /// <summary>
    /// Starts or stops tracking. Starting refreshes once, because the subscription does not report the current
    /// snapshot and a theme change while detached was missed.
    /// </summary>
    public void Track(bool track)
    {
        if (track)
        {
            if (_subscription is null)
            {
                _subscription = s_resolver.Subscribe(_owner, _ => _refresh());
                _refresh();
            }
        }
        else
        {
            Dispose();
        }
    }

    public void Dispose()
    {
        _subscription?.Dispose();
        _subscription = null;
    }
}
