using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="TopNavToken" />. The values are the horizontal top-level values of the NavMenu rule
/// together with the preset values of <see cref="PrimeNGNavMenuTokens" />: the row follows the PrimeUIX 3.1.1
/// menubar, where the selected item takes the neutral active pair with the content radius and no active bar.
/// </summary>
[ControlTokenRule]
internal sealed class TopNavTokenRule : IControlTokenRule<PrimeNGToken, TopNavToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<TopNavToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.ActiveBarScaleX = 1.0d;

        token.MenuHorizontalHeight = global.ControlHeightLG * 1.15;
        token.DarkMenuBg           = Color.Parse("#001529");

        token.ItemColor            = global.ColorText;
        token.ItemDisabledColor    = global.ColorTextDisabled;
        token.DangerItemColor      = global.ColorError;
        token.DangerItemHoverColor = global.ColorError;

        token.HorizontalItemMargin = new Thickness(global.UniformlyPadding, 0);
        token.HorizontalLineHeight = global.ControlHeightLG * 1.15;
        token.ItemIconSize         = global.IconSize;

        // Dark: the dark row keeps AtomUI's fixed navy surface; its text is white-based in both appearances. The
        // selected item keeps the contrast color on its primary fill.
        var white = Colors.White;
        token.DarkItemColor            = Color.FromArgb(0xA6, 255, 255, 255);
        token.DarkItemHoverColor       = white;
        token.DarkItemDisabledColor    = Color.FromArgb(0x40, 255, 255, 255);
        token.DarkDangerItemColor      = global.ColorError;
        token.DarkDangerItemHoverColor = global.ColorErrorHover;
        token.DarkItemSelectedBg       = global.ColorPrimary;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(ColorContrast.OnSolid(global.ColorWhite, token.DarkItemSelectedBg),
            token.DarkItemSelectedBg, token.DarkMenuBg);

        // PrimeUIX navigation.item: the selected and the hovered item take the active pair of
        // navigation.item.active; the menubar shows it with the content radius and without the indicator bar.
        var (background, color) = context.Language.GetVisualRecipes(global, context.Variant).NavigationItemActive;
        token.ItemBg                      = global.ColorBgElevated;
        token.ItemHoverColor              = color;
        token.HorizontalItemHoverColor    = color;
        token.HorizontalItemSelectedBg    = background;
        token.HorizontalItemSelectedColor = ColorContrast.OnSurface(color,
            token.HorizontalItemSelectedBg, global.ColorBgContainer);
        token.HorizontalItemHoverBg      = background;
        token.HorizontalItemBorderRadius = global.BorderRadius;
        token.ActiveBarHeight            = 0;
        token.IconMargin                 = new Thickness(0, 0, 8, 0);

        token.HorizontalActiveBarColor = token.HorizontalItemSelectedColor;
    }
}
