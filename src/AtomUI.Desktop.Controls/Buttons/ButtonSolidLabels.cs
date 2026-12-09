using AtomUI.Media;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Pairs the labels of the solid danger, success and warning buttons with the fills those buttons draw in their rest,
/// hover and pressed states, by the <see cref="SurfaceUsage.SolidLabelStates" /> rule of the language. Value packages
/// call it last in the rule of every token that carries the button variants, after every stage that sets a fill or a
/// preferred label, so that the language owns each pair and nothing refits it at run time.
/// </summary>
public static class ButtonSolidLabels
{
    /// <summary>
    /// Writes <c>DangerColor</c>, <c>SuccessColor</c> and <c>WarningColor</c>. Each starts from the value the rule gave
    /// it and keeps an explicitly configured value. The fills stay as published.
    /// </summary>
    /// <param name="solver">
    /// The rule of <see cref="SurfaceUsage.SolidLabelStates" />: <c>context.SurfaceSolver(SurfaceUsage.SolidLabelStates)</c>.
    /// </param>
    /// <param name="target">
    /// The evaluation target of the button token.
    /// </param>
    public static void Fit<TToken>(SurfaceSolver solver, ControlTokenTarget<TToken> target)
        where TToken : AbstractButtonVariantToken
    {
        var token = target.Own;
        var global = target.Global;
        // A recipe draws the solid danger button on the tinted error fill (AbstractButtonGeometryToken.RecipeVariants).
        var tinted = token is AbstractButtonGeometryToken { RecipeVariants: true };
        var (dangerRest, dangerHover, dangerPressed) = tinted
            ? (global.ColorErrorBg, global.ColorErrorBgHover, global.ColorErrorBgHover)
            : (token.DangerAccentColor, global.ColorErrorHover, global.ColorErrorActive);
        token.DangerColor = solver.OnFixedFills(target.FromOwn(nameof(token.DangerColor), token.DangerColor),
            dangerRest, dangerHover, dangerPressed, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
        token.SuccessColor = solver.OnFixedFills(target.FromOwn(nameof(token.SuccessColor), token.SuccessColor),
            global.ColorSuccess, global.ColorSuccessHover, global.ColorSuccessActive, global.ColorBgContainer,
            global.ColorWhite, global.ColorBlack);
        token.WarningColor = solver.OnFixedFills(target.FromOwn(nameof(token.WarningColor), token.WarningColor),
            global.ColorWarning, global.ColorWarningHover, global.ColorWarningActive, global.ColorBgContainer,
            global.ColorWhite, global.ColorBlack);
    }
}
