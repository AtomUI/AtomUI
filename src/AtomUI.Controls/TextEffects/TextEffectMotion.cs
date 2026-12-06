using Avalonia;
using Avalonia.Animation.Easings;

namespace AtomUI.Controls;

/// <summary>
/// Controls whether text effects in a visual subtree may animate.
/// </summary>
public sealed class TextEffectMotion
{
    private TextEffectMotion()
    {
    }

    /// <summary>
    /// Identifies the inherited permission for text effects. Individual controls and themes can also disable motion.
    /// </summary>
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<TextEffectMotion, Visual, bool>("IsEnabled", true, inherits: true);

    /// <summary>
    /// Reads the inherited motion permission for <paramref name="visual" />.
    /// </summary>
    /// <param name="visual">
    /// The element whose permission is read.
    /// </param>
    /// <returns>
    /// Whether the subtree permits text effects.
    /// </returns>
    public static bool GetIsEnabled(Visual visual) => visual.GetValue(IsEnabledProperty);

    /// <summary>
    /// Sets the inherited motion permission for <paramref name="visual" />.
    /// </summary>
    /// <param name="visual">
    /// The root of the affected subtree.
    /// </param>
    /// <param name="value">
    /// Whether the subtree permits text effects.
    /// </param>
    public static void SetIsEnabled(Visual visual, bool value) => visual.SetValue(IsEnabledProperty, value);

    /// <summary>
    /// Identifies the optional easing override for the text effect on this visual.
    /// </summary>
    public static readonly AttachedProperty<Easing?> EasingProperty =
        AvaloniaProperty.RegisterAttached<TextEffectMotion, Visual, Easing?>("Easing");

    /// <summary>
    /// Reads the easing override on a text effect.
    /// </summary>
    public static Easing? GetEasing(Visual visual) => visual.GetValue(EasingProperty);

    /// <summary>
    /// Sets the easing override on a text effect.
    /// </summary>
    public static void SetEasing(Visual visual, Easing? value) => visual.SetValue(EasingProperty, value);

    internal static double Ease(Visual visual, double progress)
    {
        var value = GetEasing(visual)?.Ease(progress) ?? (1 - Math.Pow(1 - progress, 3));
        return double.IsFinite(value) ? Math.Clamp(value, 0, 1) : progress;
    }
}
