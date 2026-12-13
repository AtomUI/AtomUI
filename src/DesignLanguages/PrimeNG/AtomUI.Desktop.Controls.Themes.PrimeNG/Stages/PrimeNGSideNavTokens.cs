using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// SideNav under the PrimeNG presets: the selected, hovered and keyboard-active items follow PrimeUIX 3.1.1
/// <c>navigation.item</c> (panelmenu), which never uses the
/// highlight. An active item has the neutral <c>navigation.item.active.background</c> with
/// <c>navigation.item.active.color</c>, and the selected item takes that active pair, so a SideNav looks like
/// PrimeNG's own navigation in every preset and under any primary (noir included).
/// </summary>
internal static class PrimeNGSideNavTokens
{
    // A light primary can be the selected fill even on the navy navigation surface. Resolve the
    // disabled tint on the base surface first so the same ink stays visible on both backgrounds.
    internal static Color DarkDisabledForeground(Color surface, Color selectedFill)
    {
        var tint = Color.FromArgb(0x40, 255, 255, 255);
        return ColorUtils.IsBright(selectedFill, surface) ? ColorUtils.OnBackground(tint, surface) : tint;
    }

    internal static void EvaluateGlobal(in TokenEvaluationContext<PrimeNGToken> context, DesignToken controlGlobal)
    {
        controlGlobal.MotionDurationMid = PrimeNGMotion.Collapsible;
    }

    internal static void EvaluateOwn(in TokenEvaluationContext<PrimeNGToken> context, DesignToken effectiveGlobal, SideNavToken token)
    {
        // The dark style keeps AtomUI's fixed navy surface; its text is white-based in both appearances (under noir
        // dark the contrast color ColorTextLightSolid is near-black and would vanish on it).
        var white = Colors.White;
        token.DarkItemColor         = Color.FromArgb(0xA6, 255, 255, 255);
        token.DarkGroupTitleColor   = Color.FromArgb(0xA6, 255, 255, 255);
        token.DarkItemHoverColor    = white;
        token.DarkItemDisabledColor = DarkDisabledForeground(token.DarkMenuBg, token.DarkItemSelectedBg);
        var (background, color) = context.Language.GetVisualRecipes(effectiveGlobal, context.Variant).NavigationItemActive;

        // The selected item takes the active pair of navigation.item.active (menus have no persistent selection).
        token.ItemSelectedBg    = background;
        token.ItemSelectedColor = ColorContrast.OnSurface(color, token.ItemSelectedBg, effectiveGlobal.ColorBgContainer);
        token.ItemHoverBg       = background;
        token.ItemHoverColor    = color;
        token.ItemActiveBg      = background;

        // PrimeUIX panelmenu: item.padding 4px 10px (Lara 8px 14px) around the 1.5 line box, item.border.radius the
        // md step of border.radius, panel.background content.background for the items and the submenus alike,
        // submenu.indent 16 (Lara 14); submenu.label.color text.muted in Aura, text.color in Lara and Nora.
        var kind    = context.Variant.Style;
        var padding = kind == PrimeNGLanguage.Lara ? new Avalonia.Thickness(14, 8) : new Avalonia.Thickness(10, 4);
        token.ItemContentPadding   = padding;
        token.ItemHeight           = effectiveGlobal.FontSize * 1.5 + padding.Top + padding.Bottom;
        token.ItemBorderRadius     = effectiveGlobal.BorderRadius;
        token.ItemBg               = effectiveGlobal.ColorBgElevated;
        token.SubMenuItemBg        = effectiveGlobal.ColorBgElevated;
        token.InlineItemIndentUnit = kind == PrimeNGLanguage.Lara ? 14 : 16;
        token.GroupTitleColor = kind == PrimeNGLanguage.Aura ? effectiveGlobal.ColorTextSecondary : effectiveGlobal.ColorText;
    }
}
