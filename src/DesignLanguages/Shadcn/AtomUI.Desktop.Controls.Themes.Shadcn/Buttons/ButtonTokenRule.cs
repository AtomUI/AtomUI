using AtomUI.Desktop.Controls;
using AtomUI.Media;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="ButtonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class ButtonTokenRule : IControlTokenRule<ShadcnToken, ButtonToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<ButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        ButtonTokenCalculator.CalculateGlobal(in context, global);
        if (context.Variant.IsDark)
        {
            // An outlined or dashed danger button uses the hover border tone for its text as well.
            global.ColorErrorBorderHover = global.ColorErrorHover;
            global.ColorErrorActive      = ShadcnRecipes.CompositeOver(global.ColorError, 0.90, global.ColorBgContainer);
        }
        StandardButtonTokenCalculator.Calculate(in context, global, token);
        // Ant Design formula kept as is: the registry `button` values are merged by ButtonTokenCalculator, before
        // and after this geometry.
        token.GroupBorderColor = global.ColorPrimaryHover;
        token.ContentFontSize = global.FontSize;
        token.ContentLineHeight = ButtonGeometryTokenCalculator.CalculateContentLineHeight(token.ContentFontSize);
        token.ContentPadding = ButtonGeometryTokenCalculator.CalculateContentPadding(token, global, token.ContentLineHeight, CustomizableSizeType.Middle);
        token.IconOnlyPadding = ButtonGeometryTokenCalculator.CalculateIconPadding(token, global, token.ContentLineHeight, CustomizableSizeType.Middle);
        token.ContentFontSizeSM = global.FontSize;
        token.ContentLineHeightSM = ButtonGeometryTokenCalculator.CalculateContentLineHeight(token.ContentFontSizeSM);
        token.ContentPaddingSM = ButtonGeometryTokenCalculator.CalculateContentPadding(token, global, token.ContentLineHeightSM, CustomizableSizeType.Small);
        token.IconOnlyPaddingSM = ButtonGeometryTokenCalculator.CalculateIconPadding(token, global, token.ContentLineHeightSM, CustomizableSizeType.Small);
        token.ContentFontSizeLG = global.FontSizeLG;
        token.ContentLineHeightLG = ButtonGeometryTokenCalculator.CalculateContentLineHeight(token.ContentFontSizeLG);
        token.ContentPaddingLG = ButtonGeometryTokenCalculator.CalculateContentPadding(token, global, token.ContentLineHeightLG, CustomizableSizeType.Large);
        token.IconOnlyPaddingLG = ButtonGeometryTokenCalculator.CalculateIconPadding(token, global, token.ContentLineHeightLG, CustomizableSizeType.Large);
        token.CirclePadding = new Thickness(token.ContentPaddingSM.Left / 2);
        ButtonTokenCalculator.CalculateOwn(in context, global, token);
        // The language pairs the solid danger, success and warning labels with the fills they are drawn on, last.
        ButtonSolidLabels.Fit(context.SurfaceSolver(SurfaceUsage.SolidLabelStates), target);
    }
}
