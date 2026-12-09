using AtomUI.Media;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="RibbonBadgeToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class RibbonBadgeTokenRule : IControlTokenRule<ShadcnToken, RibbonBadgeToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<RibbonBadgeToken> target)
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

        // Ant Design formula kept as is: shadcn has no ribbon badge, so the language has no values of its own.
        token.Offset             = new Point(global.UniformlyMarginXS, global.UniformlyMarginXS);
        token.CornerTransform    = new ScaleTransform(1, 0.75).ToImmutable();
        token.CornerDarkenAmount = 15;
        token.TextPadding        = new Thickness(global.UniformlyPaddingXS, 0);
    }
}
