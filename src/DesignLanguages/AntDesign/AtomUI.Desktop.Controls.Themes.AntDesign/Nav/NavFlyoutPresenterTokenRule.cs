using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="NavFlyoutPresenterToken" />: the antd menu popup values.
/// </summary>
[ControlTokenRule]
internal sealed class NavFlyoutPresenterTokenRule : IControlTokenRule<AntDesignToken, NavFlyoutPresenterToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<NavFlyoutPresenterToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var lightText = global.ColorWhite;
        // The surface of the dark navigation, the base of the dark contrast checks.
        var darkMenuBg = Color.Parse("#001529");
        token.ItemContentMargin = new Thickness(
                global.UniformlyMarginXXS,
                0,
                global.UniformlyMarginXXS,
                global.UniformlyMarginXXS);

        var colorTextDark = ColorUtils.FromRgbF(
            0.65d,
            lightText.GetRedF(),
            lightText.GetGreenF(),
            lightText.GetBlueF());

        token.SubMenuItemBorderRadius = global.BorderRadiusSM;
        token.ItemColor               = global.ColorText;
        token.ItemHoverColor          = global.ColorText;
        token.GroupTitleColor         = global.ColorTextDescription;
        token.ItemHoverBg             = global.ColorBgTextHover;
        token.ItemSelectedBg          = global.ControlItemBgActive;
        var pathColor = ColorContrast.FitForeground(global.ColorPrimary, global.ColorBgContainer);

        // Disabled
        token.ItemDisabledColor = global.ColorTextDisabled;

        // Danger
        token.DangerItemColor         = global.ColorError;
        token.DangerItemHoverColor    = global.ColorError;
        token.DangerItemSelectedColor = global.ColorError;
        token.DangerItemActiveBg      = global.ColorErrorBg;
        token.DangerItemSelectedBg    = global.ColorErrorBg;

        token.ItemContentPadding = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXXS);
        token.ItemMargin         = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.ItemHeight         = global.ControlHeightLG;

        token.GroupTitleLineHeight = global.ControlHeight;
        token.GroupTitleFontSize   = global.FontSize;

        // Disabled
        token.DarkItemDisabledColor = ColorUtils.FromRgbF(0.25d,
            lightText.GetRedF(),
            lightText.GetGreenF(),
            lightText.GetBlueF());

        // Dark
        token.DarkItemColor       = colorTextDark;
        token.DarkDangerItemColor = global.ColorError;
        token.DarkItemBg          = Colors.Transparent;
        token.DarkMenuPopupBg     = darkMenuBg;

        token.DarkItemSelectedBg = global.ColorPrimary;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(ColorContrast.OnSolid(lightText, token.DarkItemSelectedBg),
            token.DarkItemSelectedBg, darkMenuBg);
        token.DarkDangerItemSelectedBg    = global.ColorError;
        token.DarkItemHoverBg             = Colors.Transparent;
        token.DarkGroupTitleColor         = colorTextDark;
        token.DarkItemHoverColor          = lightText;
        token.DarkDangerItemHoverColor    = global.ColorErrorHover;
        token.DarkDangerItemSelectedColor = ColorContrast.OnSolid(lightText, token.DarkDangerItemSelectedBg);
        token.DarkDangerItemActiveBg      = global.ColorError;

        token.MenuArrowSize = global.FontSize / 7 * 5;
        token.ItemIconSize  = global.IconSize;

        token.MenuPopupMinWidth               = 160d;
        token.MenuPopupMaxWidth               = 800d;
        token.MenuPopupMaxHeight              = token.ItemHeight * 8;
        token.TopLevelItemPopupMarginToAnchor = global.UniformlyMarginXXS;

        token.MenuPopupBg             = global.ColorBgElevated;
        token.MenuPopupShadows        = global.BoxShadowsSecondary;
        token.MenuPopupContentPadding = new Thickness(0, global.UniformlyMarginXXS, 0, 0);

        token.ItemSelectedColor = ColorContrast.OnSurface(pathColor, token.ItemSelectedBg, global.ColorBgContainer);
        token.ItemSelectedPathColor = target.FromOwn(nameof(token.ItemSelectedColor), token.ItemSelectedColor)
            .OrDefault(pathColor).Color;
        token.ItemPressedBg             = token.ItemSelectedBg;
        token.DarkItemSelectedPathColor = token.DarkItemSelectedColor;
        // antd sets itemActiveBg to transparent in the dark menu: a held item keeps its unpressed fill.
        token.DarkItemPressedBg         = Colors.Transparent;
    }
}
