using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// Uses the smaller gap between the title and description and a single message-to-actions gap.
/// </summary>
[ControlTokenRule]
internal sealed class PopupConfirmTokenRule : IControlTokenRule<AntDesignToken, PopupConfirmToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<PopupConfirmToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.ButtonSpacing          = global.UniformlyMarginXS;
        token.IconMargin             = new Thickness(0, global.UniformlyMarginXS / 2, global.UniformlyMarginXS, 0);
        token.ContentContainerMargin = default;
        token.TitleMargin            = new Thickness(0, 0, 0, global.UniformlyMarginXXS);
        token.ButtonContainerMargin  = new Thickness(0, global.UniformlyMarginXS, 0, 0);
    }
}
