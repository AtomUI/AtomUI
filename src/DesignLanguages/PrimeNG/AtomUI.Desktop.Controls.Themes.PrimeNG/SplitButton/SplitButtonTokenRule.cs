using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="SplitButtonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SplitButtonTokenRule : IControlTokenRule<PrimeNGToken, SplitButtonToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<SplitButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var danger = PrimeNGSplitButtonTokens.EvaluateGlobal(in context, global);
        token.InsetSeparator = false;
        token.GutterToFlyout = global.UniformlyMarginXXS;
        // The dropdown's leading edge takes the filled button color of the preset.
        token.SolidSeparatorColor  = global.ColorPrimary;
        token.DangerSeparatorColor = danger;
    }
}
