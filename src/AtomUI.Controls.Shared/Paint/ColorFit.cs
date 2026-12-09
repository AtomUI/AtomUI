using Avalonia;

namespace AtomUI.Controls;

/// <summary>
/// How a color a control instance names is drawn.
/// </summary>
public enum ColorFitMode
{
    /// <summary>
    /// The fill may move along the color scale so that the label reads, by the contrast rule of the design language.
    /// </summary>
    Fit,

    /// <summary>
    /// The fill is drawn exactly as named; only the label is chosen, the preferred one where it reads, otherwise the
    /// light or the dark ink of the design language.
    /// </summary>
    Preserve
}

/// <summary>
/// Chooses whether instance colors, such as <c>Tag.TagColor</c>, <c>CountBadge.BadgeColor</c>,
/// <c>RibbonBadge.RibbonColor</c>, the tooltip colors or a button preset color, are fitted for contrast or drawn exactly.
/// The value is inherited, so setting it on a container applies to every control inside.
/// </summary>
public static class ColorFit
{
    /// <summary>
    /// Identifies the <c>Mode</c> attached property. The default is <see cref="ColorFitMode.Fit" />.
    /// </summary>
    public static readonly AttachedProperty<ColorFitMode> ModeProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, ColorFitMode>("Mode", typeof(ColorFit), ColorFitMode.Fit,
            inherits: true);

    /// <summary>
    /// Reads <see cref="ModeProperty" /> of <paramref name="element" />.
    /// </summary>
    public static ColorFitMode GetMode(StyledElement element) => element.GetValue(ModeProperty);

    /// <summary>
    /// Writes <see cref="ModeProperty" /> of <paramref name="element" />.
    /// </summary>
    public static void SetMode(StyledElement element, ColorFitMode value) => element.SetValue(ModeProperty, value);

    /// <summary>
    /// Whether instance colors of <paramref name="element" /> are drawn exactly.
    /// </summary>
    internal static bool Preserves(StyledElement element) => GetMode(element) == ColorFitMode.Preserve;
}
