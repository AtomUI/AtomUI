using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="CountBadgeToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class CountBadgeTokenRule : IControlTokenRule<AntDesignToken, CountBadgeToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<CountBadgeToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var error  = global.ColorError;

        var lineWidth = global.LineWidth;
        token.IndicatorHeight = Math.Round(global.FontSize * global.RelativeLineHeight) -
                              2 * lineWidth;
        token.IndicatorHeightSM = global.FontSize;

        token.TextFontSize       = global.FontSizeSM;
        token.TextFontSizeSM     = global.FontSizeSM - 2;
        token.TextFontWeight     = FontWeight.Normal;
        var input = new SurfaceStateInputs(target.FromGlobal(nameof(global.ColorWhite), global.ColorWhite), error);
        var hover = global.ColorErrorHover;
        var active = global.ColorErrorActive;
        var solve = context.SurfaceSolver(SurfaceUsage.SolidLabel);
        target.SetIndicatorSurface(input, (palette, colors) => solve(palette, colors, [hover, active]));
        token.ShadowSize         = lineWidth;
        token.ShadowColor        = global.ColorBorderBg;
        token.TextPadding        = new Thickness(global.UniformlyPaddingXXS, 0);
        token.CornerRadius       = new CornerRadius(token.IndicatorHeight);
        token.CornerRadiusSM     = new CornerRadius(token.IndicatorHeightSM);
    }
}
