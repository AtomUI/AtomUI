using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="DrawerToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class DrawerTokenRule : IControlTokenRule<ShadcnToken, DrawerToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<DrawerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.SmallSize         = new Dimension(378);
        token.MiddleSize        = new Dimension(520);
        token.LargeSize         = new Dimension(736);
        token.HeaderMargin      = new Thickness(global.UniformlyMarginLG, global.UniformlyMargin);
        token.FooterPadding     = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXS);
        token.CloseIconPadding  = global.PaddingXXS;
        token.CloseIconMargin   = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.ContentPadding    = global.PaddingLG;
        token.PushDistance = new Dimension(40, DimensionUnitType.Percentage);
        var drawerShadows = context.Language.DrawerShadow;
        token.BoxShadowDrawerLeft  = drawerShadows;
        token.BoxShadowDrawerRight = drawerShadows;
        token.BoxShadowDrawerUp    = drawerShadows;
        token.BoxShadowDrawerDown  = drawerShadows;
        var isVega = context.Variant.Style == ShadcnStyles.Vega;
        token.EdgeBorderColor = isVega ? context.Language.OutlineRing : Colors.Transparent;
        token.EdgeBorderThickness = isVega ? 1 : 0;
    }
}
