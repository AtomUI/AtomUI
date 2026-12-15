using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="MessageCardToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class MessageCardTokenRule : IControlTokenRule<PrimeNGToken, MessageCardToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<MessageCardToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var statuses = PrimeNGMessageCardTokens.EvaluateGlobal(in context, global);
        token.ContentBg = global.ColorBgElevated;
        token.LoadingIconColor = statuses.Primary;
        token.ContentPadding = new Thickness(
            (global.ControlHeightLG -
             global.FontSize * global.RelativeLineHeight) / 2,
            global.UniformlyPaddingXS);
        token.MessageIconMargin = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.MessageTopMargin  = new Thickness(global.UniformlyMarginXS);
        PrimeNGMessageCardTokens.EvaluateOwn(in context, target);
    }
}
