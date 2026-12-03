using AtomUI.Media;
using AtomUI.Theme.Derivation;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="CheckBoxToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class CheckBoxTokenRule : IControlTokenRule<ShadcnToken, CheckBoxToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<CheckBoxToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // The indicator is a 16px square with the style's own small radius (rounded-[4px] Vega/Nova/Mira, [5px] Luma/Rhea,
        // [6px] Maia, none Lyra/Sera); the template binds it to the control-scope BorderRadiusSM. The button radius ladder
        // would collapse a 26px radius into a circle.
        global.BorderRadiusSM = new CornerRadius(context.Language.CheckBoxRadius);
        if (context.Variant.IsDark)
        {
            // The indicator uses this control-scoped token for the check mark.
            global.ColorWhite = global.ColorTextLightSolid;
        }
        token.CheckIndicatorSize        = global.ControlInteractiveSize;

        // Ant Design formula kept as is: the registry `checkbox` values are merged into the control's globals only.
        token.CheckedMarkSize           = token.CheckIndicatorSize * 0.6;
        token.IndicatorTristateMarkSize = global.FontSizeLG / 2;
        token.IndicatorTristateMarkHeight = null;
        token.IndicatorHoverBorderColor = global.ColorPrimaryHover;
        token.TextMargin                = new Thickness(global.UniformlyMarginXS, 0, global.UniformlyMarginXS, 0);
        token.IndicatorTristateMarkColor = ColorContrast.OnSurface(global.ColorPrimary, global.ColorBgContainer,
            global.ColorBgContainer, ColorContrast.Indicator);
        PrimarySurface.FitIndicatorForeground(global);
    }
}
