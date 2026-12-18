using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="NumericUpDownToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class NumericUpDownTokenRule : IControlTokenRule<ShadcnToken, NumericUpDownToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<NumericUpDownToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var frame = InputTokenCalculator.CalculateFieldGlobal(in context, global);
        token.OutlineEdges = frame.Bottom ? OutlineEdges.Bottom : OutlineEdges.All;
        token.OutlineVisibility = frame.Transparent ? OutlineVisibility.WhenActive : OutlineVisibility.Always;
        ButtonSpinnerTokenCalculator.Calculate(in context, global, token);
        token.InputFontSizeSM = global.FontSize;
        token.HandleBg = global.ColorBgContainer;
        token.FilledHandleBg = ButtonSpinnerTokenCalculator.CalculateFilledHandleBackground(token, global, token.HandleBg);
    }
}
