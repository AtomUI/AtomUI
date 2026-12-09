using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="RibbonBadgeToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class RibbonBadgeTokenRule : IControlTokenRule<AntDesignToken, RibbonBadgeToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<RibbonBadgeToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var foreground = target.PrimarySurface.Foreground;
        var text = context.SurfaceSolver(SurfaceUsage.SolidLabel).OnFixedFill(foreground, global.ColorPrimary,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
        if (text != foreground.Color)
        {
            global.ColorTextLightSolid = text;
        }

        token.Offset             = new Point(global.UniformlyMarginXS, global.UniformlyMarginXS);
        token.CornerTransform    = new ScaleTransform(1, 0.75).ToImmutable();
        token.CornerDarkenAmount = 15;
        token.TextPadding        = new Thickness(global.UniformlyPaddingXS, 0);
    }
}
