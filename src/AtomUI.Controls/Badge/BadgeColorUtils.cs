using Avalonia.Media.Immutable;
using AtomUI.Media;
using AtomUI.Controls.Primitives;
using AtomUI.Theme;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal static class BadgeColorUtils
{
    private static readonly ThemeTokenResolver s_themeTokenResolver = new();

    /// <summary>
    /// The color a badge names, as named, for a part that carries no label (a dot): a preset is step 6 of its scale for
    /// the owner's appearance, a status is the status color of the owner's control view, a value is itself.
    /// </summary>
    /// <returns>
    /// A solid brush, or <see langword="null" /> when <paramref name="colorStr" /> is empty or unknown, or when it is
    /// a status name and no theme snapshot applies to <paramref name="owner" />.
    /// </returns>
    internal static IBrush? CalculateColor(StyledElement owner, string? colorStr)
    {
        if (string.IsNullOrEmpty(colorStr) || !InstanceColor.TryParse(colorStr, out var color))
        {
            return null;
        }
        if (ThemeScope.ResolveContext(owner)?.Snapshot is not { } snapshot)
        {
            // Without a theme a preset takes the framework's light palette; a status has no value.
            return color.Preset is { } preset
                ? new ImmutableSolidColorBrush(PresetPalettes.GetPresetPalette(preset).ColorSequence[5])
                : color.Status is null ? new ImmutableSolidColorBrush(color.Value) : null;
        }
        var scale = SurfaceScale.Resolve(s_themeTokenResolver, snapshot, SurfaceInks.ControlSlot(snapshot, owner),
            color);
        return new ImmutableSolidColorBrush(scale.Base);
    }

    /// <summary>
    /// Resolves the fill of a colored solid surface that carries a label, a count badge or a ribbon, with the
    /// <see cref="SurfaceUsage.SolidLabel" /> rule of the language (<see cref="InstanceSurface" />): the fill may move to
    /// the darker neighbors of its scale (for a status, the scale generated from the status color) until the label
    /// reads on it, and the label comes from the same decision. The label starts from <paramref name="labelTokenKey" />
    /// read from <paramref name="labelScope" />, then the owner, and is kept as given when that token is set explicitly.
    /// </summary>
    /// <returns>
    /// The fill and its label, or <see langword="null" /> for both when <paramref name="colorStr" /> is empty or
    /// unknown. Without a snapshot the fill is the color as named, a status name gives no fill, and the label is
    /// <see langword="null" />.
    /// </returns>
    internal static (IBrush? Fill, IBrush? Label) CalculateSolidLabel(StyledElement owner, string? colorStr,
        object? labelTokenKey = null, StyledElement? labelScope = null)
    {
        if (string.IsNullOrEmpty(colorStr) || !InstanceColor.TryParse(colorStr, out var color))
        {
            return (null, null);
        }
        // The fill and the label come from one decision: the label starts from the foreground token of the part that
        // draws it, kept as given when the token is set explicitly, and is handed to the indicator with the fill.
        var preferred = SurfaceInks.ReadPreferred(labelTokenKey, labelScope, owner);
        return InstanceSurface.TryResolveSolidLabel(owner, color, preferred, out var paint)
            ? (new ImmutableSolidColorBrush(paint.Rest), new ImmutableSolidColorBrush(paint.Foreground))
            : (CalculateColor(owner, colorStr), null);
    }

    /// <summary>
    /// Writes a solid brush of <paramref name="value" />'s color, clears the property for <see langword="null" />, and
    /// leaves an equal opaque color in place, so that a theme publication that changes nothing raises no change.
    /// </summary>
    internal static void SetSolidIfChanged(AvaloniaObject target, StyledProperty<IBrush?> property, IBrush? value)
    {
        if (value is not ISolidColorBrush solid)
        {
            if (value is null)
            {
                target.ClearValue(property);
            }
            else
            {
                target.SetValue(property, value);
            }
            return;
        }
        if (target.GetValue(property) is ISolidColorBrush { Opacity: 1.0 } current && solid.Opacity == 1.0 &&
            current.Color == solid.Color && target.IsSet(property))
        {
            return;
        }
        target.SetValue(property, value);
    }

    /// <summary>
    /// Whether <paramref name="colorStr" /> names a preset or a status, which take their value from the theme.
    /// </summary>
    /// <summary>
    /// Whether <paramref name="colorStr" /> names an instance color; an empty or unparsable value falls back to the theme
    /// default and needs no theme tracking.
    /// </summary>
    internal static bool IsInstanceColor(string? colorStr) =>
        !string.IsNullOrWhiteSpace(colorStr) && InstanceColor.TryParse(colorStr, out _);

    internal static bool IsThemeDependent(string? colorStr) =>
        !string.IsNullOrEmpty(colorStr) && InstanceColor.TryParse(colorStr, out var color) && color.IsNamed;
}
