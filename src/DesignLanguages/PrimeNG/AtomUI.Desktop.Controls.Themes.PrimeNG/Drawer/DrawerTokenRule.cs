using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="DrawerToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class DrawerTokenRule : IControlTokenRule<PrimeNGToken, DrawerToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<DrawerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        PrimeNGDrawerTokens.EvaluateGlobal(in context, global);
        PrimeNGDrawerTokens.EvaluateOwn(in context, global, token);
        token.SmallSize         = new Dimension(378);
        token.MiddleSize        = new Dimension(520);
        token.LargeSize         = new Dimension(736);
        token.CloseIconPadding  = global.PaddingXXS;
        token.CloseIconMargin   = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.PushDistance = new Dimension(40, DimensionUnitType.Percentage);
    }
}
