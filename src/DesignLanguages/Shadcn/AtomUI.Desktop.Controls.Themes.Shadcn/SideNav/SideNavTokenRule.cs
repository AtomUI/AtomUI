using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="SideNavToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SideNavTokenRule : IControlTokenRule<ShadcnToken, SideNavToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<SideNavToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var lightText = global.ColorWhite;
        // The item values keep the Ant formula; the registry values are merged at the end of the method: submenu
        // background, selected and hover fills and dark rows.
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
        var navLanguage = context.Language;
        // Expanded inline submenus use the root surface. The accent and hover fills share a neutral stop.
        token.SubMenuItemBg     = Colors.Transparent;
        token.DarkSubMenuItemBg = Colors.Transparent;
        token.ItemSelectedBg    = ShadcnRecipes.CompositeOver(navLanguage.Foreground, 0.14, global.ControlItemBgActive);
        if (context.Variant.IsDark)
        {
            // IsDarkStyle keeps its own menu surface: the row tints over that surface and the dark foreground for row text,
            // since the primary button foreground is inverted.
            token.DarkItemColor         = navLanguage.MutedForeground;
            token.DarkGroupTitleColor   = navLanguage.MutedForeground;
            // Composite at draw time so a disabled label also picks up the lighter selected surface.
            token.DarkItemDisabledColor = navLanguage.MutedForeground.SetAlphaF(0.5);
            token.DarkItemHoverColor    = navLanguage.Foreground;
            token.DarkItemHoverBg       = ShadcnRecipes.CompositeOver(navLanguage.Foreground, 0.12, token.DarkMenuBg);
            token.DarkItemSelectedBg    = ShadcnRecipes.CompositeOver(navLanguage.Foreground, 0.25, token.DarkMenuBg);
            token.DarkItemSelectedColor = ColorContrast.OnSurface(navLanguage.Foreground,
                token.DarkItemSelectedBg, token.DarkMenuBg);
        }

        token.ItemSelectedColor = ColorContrast.OnSurface(pathColor, token.ItemSelectedBg, global.ColorBgContainer);
        token.ItemSelectedPathColor = target.FromOwn(nameof(token.ItemSelectedColor), token.ItemSelectedColor)
            .OrDefault(pathColor).Color;
        token.ItemPressedBg             = token.ItemSelectedBg;
        token.DarkItemSelectedPathColor = token.DarkItemSelectedColor;
        token.DarkItemPressedBg         = token.DarkItemSelectedBg;
    }
}
