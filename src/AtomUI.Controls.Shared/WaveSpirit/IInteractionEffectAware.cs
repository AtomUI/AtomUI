using AtomUI.Animations;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Controls;

/// <summary>
/// Implemented by controls that can play transient interaction feedback when activated.
/// </summary>
public interface IInteractionEffectAwareControl : IMotionAwareControl
{
    /// <summary>
    /// Gets whether interaction feedback is enabled on this control.
    /// </summary>
    /// <remarks>
    /// Only extra visual effects are affected. Hover and focus cues remain available.
    /// </remarks>
    bool IsVisualFeedbackEnabled { get; }
}

/// <summary>
/// Defines the shared <see cref="IsVisualFeedbackEnabledProperty" /> owned by interaction-effect-aware controls.
/// </summary>
public abstract class InteractionEffectAwareControlProperty : MotionAwareControlProperty
{
    /// <summary>
    /// Name of the <see cref="IsVisualFeedbackEnabledProperty" /> styled property.
    /// </summary>
    public const string IsVisualFeedbackEnabledPropertyName = "IsVisualFeedbackEnabled";

    /// <summary>
    /// Identifies the shared <see cref="IInteractionEffectAwareControl.IsVisualFeedbackEnabled" /> styled property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        AvaloniaProperty.Register<StyledElement, bool>(IsVisualFeedbackEnabledPropertyName);

    internal static bool IsEnabled(Control target) => target.IsSet(IsVisualFeedbackEnabledProperty)
        ? target.GetValue(IsVisualFeedbackEnabledProperty)
        : MotionPreparation.ReadToken(target, SharedTokenKey.EnableInteractionEffect) is true;
}
