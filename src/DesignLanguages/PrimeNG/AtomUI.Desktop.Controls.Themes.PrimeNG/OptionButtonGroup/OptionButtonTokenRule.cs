using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="OptionButtonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class OptionButtonTokenRule : IControlTokenRule<PrimeNGToken, OptionButtonToken>
{
    private const string GroupDrawnFrame =
        "OptionButtonGroup draws its separators and the selection border behind the options, so an opaque option " +
        "background would cover them; options stay transparent until the group draws the frame above its options.";
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<OptionButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: no control-global overrides; EvaluateGlobal writes nothing.
        PrimeNGOptionButtonTokens.EvaluateGlobal(in context, global);
        // Ant Design formula kept as is; the PrimeNG stage, at the end of the method, replaces the outline checked
        // values (ButtonOutlineChecked*) under Nora only.
        target.SetSolidChecked(target.PrimarySurface, ColorContrast.UseBrandSurface);
        token.ButtonBackground                   = global.ColorBgContainer;
        token.ButtonOutlineCheckedBackground     = Colors.Transparent;
        token.ButtonOutlineCheckedColor          = ColorContrast.FitForeground(global.ColorPrimary, global.ColorBgContainer);
        token.ButtonOutlineCheckedHoverColor     = ColorContrast.FitForeground(global.ColorPrimaryHover, global.ColorBgContainer);
        token.ButtonOutlineCheckedActiveColor    = ColorContrast.FitForeground(global.ColorPrimaryActive, global.ColorBgContainer);
        token.ButtonCheckedBackground            = global.ColorBgContainer;
        token.ButtonColor                        = global.ColorText;
        token.ButtonCheckedBgDisabled            = global.ControlItemBgActiveDisabled;
        token.ButtonCheckedColorDisabled         = global.ColorTextDisabled;

        var fontSize   = global.FontSize;
        var fontSizeLG = global.FontSizeLG;
        token.ContentFontSize = fontSize;
        token.ContentFontSizeSM = fontSize;
        token.ContentFontSizeLG = fontSizeLG;
        token.ContentLineHeight = CalculatorUtils.CalculateLineHeight(token.ContentFontSize);
        token.ContentLineHeightSM = CalculatorUtils.CalculateLineHeight(token.ContentFontSizeSM);
        token.ContentLineHeightLG = CalculatorUtils.CalculateLineHeight(token.ContentFontSizeLG);

        var controlHeight   = global.ControlHeight;
        var controlHeightSM = global.ControlHeightSM;
        var controlHeightLG = global.ControlHeightLG;
        var lineWidth       = global.LineWidth;
        token.ButtonPadding = new Thickness(global.PaddingContentHorizontal - lineWidth, 0);

        // Kept as direct reads in the assignments: the Own Token reference analysis follows derivations, not locals.
        token.ContentPadding = new Thickness(
            token.ButtonPadding.Left,
            Math.Max((controlHeight - token.ContentFontSize * token.ContentLineHeight) / 2 - lineWidth, 0),
            token.ButtonPadding.Right,
            Math.Max((controlHeight - token.ContentFontSize * token.ContentLineHeight) / 2 - lineWidth, 0));
        token.ContentPaddingLG = new Thickness(
            token.ButtonPadding.Left,
            Math.Max((controlHeightLG - token.ContentFontSizeLG * token.ContentLineHeightLG) / 2 - lineWidth, 0),
            token.ButtonPadding.Right,
            Math.Max((controlHeightLG - token.ContentFontSizeLG * token.ContentLineHeightLG) / 2 - lineWidth, 0));
        token.ContentPaddingSM = new Thickness(8 - lineWidth,
            Math.Max((controlHeightSM - token.ContentFontSizeSM * token.ContentLineHeightSM) / 2 - lineWidth, 0));
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGOptionButtonTokens.EvaluateOwn(in context, global, token);
    }
}
