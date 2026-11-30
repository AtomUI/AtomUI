using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="PaginationToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class PaginationTokenRule : IControlTokenRule<AntDesignToken, PaginationToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<PaginationToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        PaginationTokenCalculator.Calculate(in context, global, token);
        token.PaginationItemPaddingInline = new Thickness(global.UniformlyMarginXXS * 1.5, 0);
        token.ItemBg                    = global.ColorBgContainer;
        token.ItemActiveBg              = global.ColorBgContainer;
        token.ItemLinkBg                = global.ColorBgContainer;
        token.ItemActiveBgDisabled      = global.ControlItemBgActiveDisabled;
        token.ItemActiveColor            = ColorContrast.FitForeground(global.ColorPrimary, token.ItemActiveBg);
        token.ItemActiveBorderColor      = global.ColorPrimary;
        token.ItemActiveHoverColor       = ColorContrast.FitForeground(global.ColorPrimaryHover, token.ItemActiveBg);
        token.ItemActiveHoverBorderColor = global.ColorPrimaryHover;
        token.ItemActiveFontWeight       = global.FontWeightStrong;

        token.InputOutlineOffset                  = new Thickness(0);
    }
}
