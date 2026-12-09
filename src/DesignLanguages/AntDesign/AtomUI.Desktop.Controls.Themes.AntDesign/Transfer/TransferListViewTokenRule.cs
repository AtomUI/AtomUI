using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="TransferListViewToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class TransferListViewTokenRule : IControlTokenRule<AntDesignToken, TransferListViewToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<TransferListViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        ListViewTokenCalculator.Calculate(in context, global, token);

        token.PaginationMargin = new Thickness(0, global.UniformlyMarginXXS);
        // The hovered text is paired with the hover fill by the language's LabelOnFill rule, after every stage.
        token.ItemHoverColor = context.SurfaceSolver(SurfaceUsage.LabelOnFill).OnFixedFill(
            target.FromOwn(nameof(token.ItemHoverColor), token.ItemHoverColor), token.ItemHoverBgColor,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
    }
}
