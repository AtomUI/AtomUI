using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="TopNavToken" />. The values are the horizontal top-level values of the NavMenu
/// rule.
/// </summary>
[ControlTokenRule]
internal sealed class TopNavTokenRule : IControlTokenRule<AntDesignToken, TopNavToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<TopNavToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var lightText = global.ColorWhite;
        token.ActiveBarScaleX = 1.0d;
        token.ActiveBarHeight = global.LineWidthBold;

        token.MenuHorizontalHeight = global.ControlHeightLG * 1.15;
        token.ItemBg               = global.ColorBgContainer;
        token.DarkMenuBg           = Color.Parse("#001529");

        token.ItemColor                = global.ColorText;
        token.ItemHoverColor           = global.ColorText;
        token.HorizontalItemHoverColor = ColorContrast.FitForeground(global.ColorPrimary, global.ColorBgContainer);
        token.ItemDisabledColor        = global.ColorTextDisabled;
        token.DangerItemColor          = global.ColorError;
        token.DangerItemHoverColor     = global.ColorError;

        var pathColor = ColorContrast.FitForeground(global.ColorPrimary, global.ColorBgContainer);
        token.HorizontalItemSelectedBg    = Colors.Transparent;
        token.HorizontalItemSelectedColor = ColorContrast.OnSurface(pathColor,
            token.HorizontalItemSelectedBg, global.ColorBgContainer);
        token.HorizontalItemHoverBg      = Colors.Transparent;
        token.HorizontalItemBorderRadius = new CornerRadius(0);
        token.HorizontalItemMargin       = new Thickness(global.UniformlyPadding, 0);
        token.HorizontalLineHeight       = global.ControlHeightLG * 1.15;
        token.IconMargin                 = new Thickness(0, 0, global.ControlHeightSM - global.FontSize, 0);
        token.ItemIconSize               = global.IconSize;

        // Dark
        token.DarkItemColor = ColorUtils.FromRgbF(0.65d,
            lightText.GetRedF(),
            lightText.GetGreenF(),
            lightText.GetBlueF());
        token.DarkItemDisabledColor = ColorUtils.FromRgbF(0.25d,
            lightText.GetRedF(),
            lightText.GetGreenF(),
            lightText.GetBlueF());
        token.DarkItemHoverColor       = lightText;
        token.DarkDangerItemColor      = global.ColorError;
        token.DarkDangerItemHoverColor = global.ColorErrorHover;
        token.DarkItemSelectedBg       = global.ColorPrimary;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(ColorContrast.OnSolid(lightText, token.DarkItemSelectedBg),
            token.DarkItemSelectedBg, token.DarkMenuBg);

        token.HorizontalActiveBarColor = token.HorizontalItemSelectedColor;
    }
}
