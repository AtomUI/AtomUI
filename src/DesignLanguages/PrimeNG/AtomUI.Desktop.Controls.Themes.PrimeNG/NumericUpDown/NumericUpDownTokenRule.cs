using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="NumericUpDownToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class NumericUpDownTokenRule : IControlTokenRule<PrimeNGToken, NumericUpDownToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<NumericUpDownToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: the control-global overrides of PrimeNGInputStage.Apply, written for the hosted input frame;
        // the formulas below read ColorFillAlter and ColorIcon only (the spinner calculator).
        PrimeNGNumericUpDownTokens.EvaluateGlobal(in context, global);
        ButtonSpinnerTokenCalculator.Calculate(in context, global, token);
        token.OutlineEdges = OutlineEdges.All;
        token.OutlineVisibility = OutlineVisibility.Always;
        token.InputFontSizeSM = global.FontSize;
        token.HandleBg = global.ColorBgContainer;
        token.FilledHandleBg = ButtonSpinnerTokenCalculator.CalculateFilledHandleBackground(token, global, token.HandleBg);
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGNumericUpDownTokens.EvaluateOwn(in context, global, token);
    }
}
