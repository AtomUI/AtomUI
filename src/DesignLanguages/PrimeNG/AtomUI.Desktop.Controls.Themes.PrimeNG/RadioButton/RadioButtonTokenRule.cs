using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="RadioButtonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class RadioButtonTokenRule : IControlTokenRule<PrimeNGToken, RadioButtonToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<RadioButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: no control-global overrides; EvaluateGlobal writes nothing.
        PrimeNGRadioButtonTokens.EvaluateGlobal(in context, global);
        var lineWidth        = global.LineWidth;
        var fontSizeLG       = global.FontSizeLG;
        var colorPrimary     = global.ColorPrimary;
        var colorWhite       = global.ColorWhite;

        var dotPadding = 4; // Magic value; check whether there is a good way to remove it.
        var radioSize  = fontSizeLG;

        var radioDotSize = radioSize - (dotPadding + lineWidth) * 2;

        token.DotPadding       = dotPadding;
        token.RadioSize        = radioSize;
        token.DotSize          = radioDotSize;
        token.DotColorDisabled = global.ColorTextDisabled;

        // internal
        token.RadioColor   = colorWhite;
        token.IndicatorHoverBorderColor = colorPrimary;
        token.TextMargin   = new Thickness(global.UniformlyMarginXS, 0, global.UniformlyMarginXS, 0);
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGRadioButtonTokens.EvaluateOwn(in context, global, token);

        var fill = context.Variant.Style == PrimeNGLanguage.Nora ? global.ColorBgContainer : colorPrimary;
        var checkedFill = target.FromOwn(nameof(token.RadioBgColor), token.RadioBgColor).OrDefault(fill);
        token.RadioColor = ColorContrast.OnSolid(token.RadioColor, checkedFill.Color, ColorContrast.Indicator);
        var indicator = new SurfaceStateInputs(target.FromOwn(nameof(token.RadioColor), token.RadioColor), checkedFill);
        target.SetCheckedIndicator(indicator, context.Variant.Style == PrimeNGLanguage.Nora
            ? ColorContrast.FitIndicatorOnFixedFill : ColorContrast.FitIndicatorSurface);
    }
}
