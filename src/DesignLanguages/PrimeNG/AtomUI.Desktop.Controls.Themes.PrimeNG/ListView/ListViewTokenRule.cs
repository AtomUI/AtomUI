using AtomUI.Media;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="ListViewToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class ListViewTokenRule : IControlTokenRule<PrimeNGToken, ListViewToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<ListViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: no control-global overrides; EvaluateGlobal writes nothing.
        PrimeNGListViewTokens.EvaluateGlobal(in context, global);
        ListViewTokenCalculator.Calculate(in context, global, token);
        token.GroupHeaderPadding = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.SelectedIndicatorMargin = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
        token.PaginationMargin = new Thickness(0, global.UniformlyMarginXS);
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGListViewTokens.EvaluateOwn(in context, global, token);
        // The hovered text is paired with the hover fill by the language's LabelOnFill rule, after every stage.
        token.ItemHoverColor = context.SurfaceSolver(SurfaceUsage.LabelOnFill).OnFixedFill(
            target.FromOwn(nameof(token.ItemHoverColor), token.ItemHoverColor), token.ItemHoverBgColor,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
    }
}
