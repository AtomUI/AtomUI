using Avalonia;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="SplitButtonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SplitButtonTokenRule : IControlTokenRule<ShadcnToken, SplitButtonToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<SplitButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // The style's button radius ladder.
        global.BorderRadiusMD   = new CornerRadius(context.Language.ButtonRadius);
        global.BorderRadiusLG   = new CornerRadius(context.Language.ButtonRadiusLG);
        global.BorderRadiusSM   = new CornerRadius(context.Language.ButtonRadiusSM);

        // The inset separator keeps its own tint while the trigger changes state.
        token.GutterToFlyout = global.UniformlyMarginXXS;
        token.InsetSeparator = true;
        token.SolidSeparatorColor  = ShadcnRecipes.WithAlpha(global.ColorTextLightSolid, 0x2E);
        token.DangerSeparatorColor = ShadcnRecipes.WithAlpha(global.ColorError, 0x38);
    }
}
