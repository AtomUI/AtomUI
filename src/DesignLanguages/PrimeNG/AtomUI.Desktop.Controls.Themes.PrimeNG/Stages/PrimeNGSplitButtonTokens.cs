using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using AtomUI.Theme.DesignTokens;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The solid menu trigger uses the same danger ramp as the buttons of the active preset.
/// </summary>
internal static class PrimeNGSplitButtonTokens
{
    internal static Color EvaluateGlobal(in TokenEvaluationContext<PrimeNGToken> context, DesignToken controlGlobal)
    {
        var danger = PrimeNGButtonFamilyTokens<ButtonToken>.DangerFills(context, controlGlobal);
        controlGlobal.ColorErrorHover = danger.Hover;
        return danger.Base;
    }
}
