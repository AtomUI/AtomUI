using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="NavFlyoutPresenterToken" />: the Ant formula of the navigation popup with the
/// PrimeNG preset values. The items follow PrimeUIX 3.1.1 <c>navigation.item</c>, where the selected item takes the
/// neutral active pair.
/// </summary>
[ControlTokenRule]
internal sealed class NavFlyoutPresenterTokenRule : IControlTokenRule<PrimeNGToken, NavFlyoutPresenterToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<NavFlyoutPresenterToken> target)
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

        // Disabled
        token.ItemDisabledColor = global.ColorTextDisabled;

        // Danger
        token.DangerItemColor         = global.ColorError;
        token.DangerItemHoverColor    = global.ColorError;
        token.DangerItemSelectedColor = global.ColorError;
        token.DangerItemActiveBg      = global.ColorErrorBg;
        token.DangerItemSelectedBg    = global.ColorErrorBg;

        token.ItemColor            = global.ColorText;
        token.ItemMargin           = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.GroupTitleLineHeight = global.ControlHeight;
        token.GroupTitleFontSize   = global.FontSize;

        // Dark
        token.DarkDangerItemColor = global.ColorError;
        token.DarkItemBg          = Colors.Transparent;
        token.DarkMenuPopupBg     = darkMenuBg;

        token.DarkItemSelectedBg = global.ColorPrimary;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(ColorContrast.OnSolid(lightText, token.DarkItemSelectedBg),
            token.DarkItemSelectedBg, darkMenuBg);
        token.DarkDangerItemSelectedBg    = global.ColorError;
        token.DarkItemHoverBg             = Colors.Transparent;
        token.DarkDangerItemHoverColor    = global.ColorErrorHover;
        token.DarkDangerItemSelectedColor = ColorContrast.OnSolid(lightText, token.DarkDangerItemSelectedBg);
        token.DarkDangerItemActiveBg      = global.ColorError;

        token.MenuArrowSize = global.FontSize / 7 * 5;
        token.ItemIconSize  = global.IconSize;

        token.MenuPopupMaxWidth               = 800d;
        token.TopLevelItemPopupMarginToAnchor = global.UniformlyMarginXXS;

        token.MenuPopupBg             = global.ColorBgElevated;
        token.MenuPopupContentPadding = new Thickness(0, global.UniformlyMarginXXS, 0, 0);

        // PrimeNG preset values. The dark navigation keeps AtomUI's fixed navy surface; its text is white-based in both
        // appearances.
        var white = Colors.White;
        token.DarkItemColor         = Color.FromArgb(0xA6, 255, 255, 255);
        token.DarkGroupTitleColor   = Color.FromArgb(0xA6, 255, 255, 255);
        token.DarkItemHoverColor    = white;
        token.DarkItemDisabledColor = PrimeNGSideNavTokens.DarkDisabledForeground(darkMenuBg, token.DarkItemSelectedBg);
        var (background, color) = context.Language.GetVisualRecipes(global, context.Variant).NavigationItemActive;

        // The selected item takes the active pair of navigation.item.active (menus have no persistent selection).
        token.ItemSelectedBg    = background;
        token.ItemSelectedColor = ColorContrast.OnSurface(color, token.ItemSelectedBg, global.ColorBgContainer);
        token.ItemHoverBg       = background;
        token.ItemHoverColor    = color;

        // The popups take the menu frame (PrimeUIX menubar submenu).
        token.MenuPopupShadows = PrimeNGMenuFrame.Shadows(context, global);

        // PrimeUIX panelmenu: item.padding 4px 10px (Lara 8px 14px) around the 1.5 line box, item.border.radius the
        // md step of border.radius; submenu.label.color text.muted in Aura, text.color in Lara and Nora.
        var kind    = context.Variant.Style;
        var padding = kind == PrimeNGLanguage.Lara ? new Thickness(14, 8) : new Thickness(10, 4);
        token.ItemContentPadding      = padding;
        token.ItemHeight              = global.FontSize * 1.5 + padding.Top + padding.Bottom;
        token.SubMenuItemBorderRadius = global.BorderRadius;
        token.GroupTitleColor = kind == PrimeNGLanguage.Aura ? global.ColorTextSecondary : global.ColorText;
        token.MenuPopupMinWidth = 200;
        token.MenuPopupMaxHeight = token.ItemHeight * 8;

        token.ItemSelectedPathColor     = token.ItemSelectedColor;
        token.ItemPressedBg             = token.ItemSelectedBg;
        // The dark selected fill is near white and only the selected item has it: a selected-path title sits on the
        // navy surface and a held item keeps its light text, so both take the colours of the dark hover state.
        token.DarkItemSelectedPathColor = token.DarkItemHoverColor;
        token.DarkItemPressedBg         = token.DarkItemHoverBg;
    }
}
