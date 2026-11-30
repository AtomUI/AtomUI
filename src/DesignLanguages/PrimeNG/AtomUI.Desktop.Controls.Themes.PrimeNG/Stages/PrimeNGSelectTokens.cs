using AtomUI.Media;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using AtomUI.Theme.DesignTokens;
using Avalonia.Media;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// Select under the PrimeNG presets: option and panel padding, computed from the control's effective global size
/// tokens by the preset's rule table: PrimeUIX 3.1.1 <c>list.option.padding</c> and <c>list.padding</c> (Aura 10,4 and 4;
/// Lara 14,8 and 0,8; Nora 10,4 and 0,2). PrimeUIX has no compact density; the option padding follows the size ladder.
/// </summary>
internal static class PrimeNGSelectTokens
{
    internal static void EvaluateGlobal(in TokenEvaluationContext<PrimeNGToken> context, DesignToken controlGlobal)
    {
        PrimeNGInputStage.Apply(context, controlGlobal);
    }
    internal static void EvaluateOwn(in TokenEvaluationContext<PrimeNGToken> context, DesignToken effectiveGlobal, SelectToken token)
    {
        // PrimeUIX form.field.sm.font.size 0.75rem.
        token.InputFontSizeSM = effectiveGlobal.FontSizeSM;
        var recipes = context.Language.GetVisualRecipes(effectiveGlobal, context.Variant);
        var item     = context.Language.GetListItemRecipe(effectiveGlobal);
        // PrimeUIX list.option.padding and list.padding; only the option padding follows the size ladder, so the
        // compact density narrows it.
        token.OptionPadding       = recipes.ListOptionPadding;
        token.PopupContentPadding = context.Language.GetSelectOverlayRecipe(effectiveGlobal, context.Variant).Padding;
        // PrimeUIX .p-select-option has no minimum height: the row is the option padding around the 1.5 line box
        // (Aura and Nora 29, Lara 37); option.selected.font.weight is normal.
        token.OptionHeight             = effectiveGlobal.FontSize * 1.5 + token.OptionPadding.Top + token.OptionPadding.Bottom;
        token.OptionSelectedFontWeight = FontWeight.Normal;
        // The check mark of a selected item takes the selected text color (PrimeUIX highlight.color): the primary check
        // vanishes on a solid primary highlight (noir, Nora), and on the pale highlight it is the primary 700 text.
        token.OptionSelectedIndicatorColor = ColorContrast.OnSurface(token.OptionSelectedColor,
            token.OptionSelectedBg, effectiveGlobal.ColorBgContainer, ColorContrast.Indicator);
        // chip.background (Aura and Lara surface.100 / 800, Nora surface.200 / 700) = list.option.focus.background.
        token.OptionActiveBg = item.FocusBackground;
        if (context.Variant.Style == PrimeNGLanguage.Aura)
        {
            // Aura list.option.border.radius {border.radius.sm} (4; the form field overrides have moved the scope's
            // BorderRadiusSM to the field radius) and list.gap 2px, measured on primeng.dev. The gap is drawn by
            // insetting each option background 1px top and bottom inside a row 2px taller, and the list padding loses
            // that 1px so the first and last backgrounds stay list.padding (4) from the panel edge. Lara and Nora have
            // square options without a gap.
            token.OptionBorderRadius    = new CornerRadius(4);
            token.OptionBackgroundInset = new Thickness(0, 1);
            token.OptionHeight         += 2;
            token.PopupContentPadding   = new Thickness(token.PopupContentPadding.Left, token.PopupContentPadding.Top - 1,
                token.PopupContentPadding.Right, token.PopupContentPadding.Bottom - 1);
        }
        // chip.background is list.option.focus.background, the value the active option takes above.
        token.MultipleItemBg = item.FocusBackground;
    }
}
