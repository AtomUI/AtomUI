using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="SideNavToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SideNavTokenRule : IControlTokenRule<PrimeNGToken, SideNavToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<SideNavToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: the control-global overrides (MotionDurationMid), read by the SideNav item theme
        // (ExpandMotionDuration) and not by the formulas below.
        PrimeNGSideNavTokens.EvaluateGlobal(in context, global);

        var lightText = global.ColorWhite;
        // Ant Design formula kept as is: the PrimeNGSideNavTokens stage at the end of the method replaces the item
        // padding, height and colors and the dark rows.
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

        token.ItemBorderRadius = global.BorderRadiusLG;
        token.ItemColor        = global.ColorText;
        token.ItemHoverColor   = global.ColorText;
        token.GroupTitleColor  = global.ColorTextDescription;
        token.ItemBg           = global.ColorBgContainer;
        token.ItemHoverBg      = global.ColorBgTextHover;
        token.ItemActiveBg     = global.ColorFillContent;
        token.SubMenuItemBg    = global.ColorFillAlter;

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
        token.InlineCollapsedWidth = 48d;
        token.CollapsedIconSize    = global.IconSizeLG;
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
        token.DarkMenuBg          = Color.Parse("#001529");
        token.DarkSubMenuItemBg   = Color.Parse("#000c17");

        token.DarkItemSelectedBg = global.ColorPrimary;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(ColorContrast.OnSolid(lightText, token.DarkItemSelectedBg),
            token.DarkItemSelectedBg, token.DarkMenuBg);
        token.DarkDangerItemSelectedBg    = global.ColorError;
        token.DarkItemHoverBg             = Colors.Transparent;
        token.DarkGroupTitleColor         = colorTextDark;
        token.DarkItemHoverColor          = lightText;
        token.DarkDangerItemHoverColor    = global.ColorErrorHover;
        token.DarkDangerItemSelectedColor = ColorContrast.OnSolid(lightText, token.DarkDangerItemSelectedBg);
        token.DarkDangerItemActiveBg      = global.ColorError;

        token.MenuArrowSize = global.FontSize / 7 * 5;

        token.ItemIconSize = global.IconSize;

        token.VerticalItemsPanelSpacing = 0;
        token.VerticalChildItemsMargin  = new Thickness(0, 0, 0, global.UniformlyMarginXXS);

        token.InlineItemIndentUnit       = token.ItemHeight / 2;
        token.VerticalMenuContentPadding = new Thickness(0, global.UniformlyMarginXXS, 0, 0);
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGSideNavTokens.EvaluateOwn(in context, global, token);

        token.ItemSelectedPathColor     = token.ItemSelectedColor;
        token.ItemPressedBg             = token.ItemSelectedBg;
        // The dark selected fill is near white and only the selected item has it: a selected-path title sits on the
        // navy surface and a held item keeps its light text, so both take the colours of the dark hover state.
        token.DarkItemSelectedPathColor = token.DarkItemHoverColor;
        token.DarkItemPressedBg         = token.DarkItemHoverBg;
    }
}
