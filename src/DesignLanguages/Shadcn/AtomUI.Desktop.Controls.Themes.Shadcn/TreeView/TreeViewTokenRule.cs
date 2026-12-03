using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="TreeViewToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class TreeViewTokenRule : IControlTokenRule<ShadcnToken, TreeViewToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<TreeViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var background = global.ControlItemBgActive;
        if (context.Variant.IsDark)
        {
            background = ShadcnRecipes.CompositeOver(global.ColorText, 0.14, background);
        }
        TreeViewTokenCalculator.Calculate(global, token, background);
        token.DirectoryNodeSelectedBg = global.ColorPrimary;
        token.DirectoryNodeSelectedColor = global.ColorTextLightSolid;
    }
}
