using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Media;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="TourToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class TourTokenRule : IControlTokenRule<ShadcnToken, TourToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<TourToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // Ant Design formula kept as is: shadcn has no Tour, so the language has no values of its own.
        token.CloseBtnSize          = global.FontSize * global.RelativeLineHeight;
        token.PrimaryPrevBtnBg      = global.ColorTextLightSolid.SetAlphaF(0.15);
        // The close icon is a mark on the caption button's hover and pressed fills over the primary panel.
        token.PrimaryCloseIconHoverColor = context.SurfaceSolver(SurfaceUsage.IndicatorOnFill).OnFixedFills(
            global.ColorTextLightSolid, global.ColorBgTextHover, global.ColorBgTextHover, global.ColorBgTextActive,
            global.ColorPrimary, global.ColorWhite, global.ColorBlack);
        global.ColorWhite           = context.SurfaceSolver(SurfaceUsage.SolidLabel).OnFixedFill(global.ColorWhite,
            global.ColorPrimary, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
        token.PrimaryNextBtnHoverBg = ColorUtils.OnBackground(global.ColorBgTextHover, global.ColorWhite);
        token.IndicatorSize         = 6;
        token.TourBorderRadius      = global.BorderRadiusLG;
        token.TourViewMinWidth      = 200;
        token.TourViewMinHeight     = 120;
        token.HeaderColor           = global.ColorTextHeading;
        token.PopupMarginToAnchor   = global.SpacingXXS;
    }
}
