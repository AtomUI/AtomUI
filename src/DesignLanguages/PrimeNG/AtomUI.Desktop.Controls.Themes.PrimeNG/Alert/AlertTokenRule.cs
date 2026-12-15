using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="AlertToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class AlertTokenRule : IControlTokenRule<PrimeNGToken, AlertToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<AlertToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var statuses = PrimeNGAlertTokens.EvaluateGlobal(in context, global);

        token.WithDescriptionIconSize   = global.FontSizeHeading3;
        token.WithDescriptionPadding    = new Thickness(global.PaddingContentHorizontalLG, global.UniformlyPaddingMD);
        token.IconDefaultMargin         = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.IconWithDescriptionMargin = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.ExtraElementMargin        = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.DescriptionLabelMargin    = new Thickness(0, global.UniformlyMarginXS, 0, 0);

        PrimeNGAlertTokens.EvaluateOwn(in context, global, token, statuses);
    }
}
