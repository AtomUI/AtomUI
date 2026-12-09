using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="CheckableTagToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class CheckableTagTokenRule : IControlTokenRule<AntDesignToken, CheckableTagToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<CheckableTagToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        TagTokenCalculator.Calculate(in context, global, token);
        // The checked text is shared by the checked, hover and pressed fills; the unchecked hover text sits on the
        // secondary fill. Both are paired by the language's rules in this control view.
        global.ColorTextLightSolid = context.SurfaceSolver(SurfaceUsage.SolidLabelStates).OnFixedFills(
            target.FromGlobal(nameof(global.ColorTextLightSolid), global.ColorTextLightSolid), global.ColorPrimary, global.ColorPrimaryHover, global.ColorPrimaryActive,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
        global.ColorPrimaryText = context.SurfaceSolver(SurfaceUsage.LabelOnFill).OnFixedFill(
            target.FromGlobal(nameof(global.ColorPrimaryText), global.ColorPrimaryText),
            global.ColorFillSecondary, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
    }
}
