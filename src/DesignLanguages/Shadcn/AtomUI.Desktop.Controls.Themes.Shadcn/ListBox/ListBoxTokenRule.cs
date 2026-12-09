using AtomUI.Media;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="ListBoxToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class ListBoxTokenRule : IControlTokenRule<ShadcnToken, ListBoxToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<ListBoxToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var colorTextDisabled  = global.ColorTextDisabled;
        var colorTextSecondary = global.ColorTextSecondary;
        var item               = context.Language.GetListItemRecipe(global);

        token.ItemColor         = colorTextSecondary;
        token.ItemHoverColor    = item.HoverForeground;

        token.ItemBgColor         = global.ColorTransparent;
        token.ItemHoverBgColor    = item.HoverBackground;
        token.ItemSelectedBgColor = item.SelectedBackground;
        token.ItemSelectedColor = context.SurfaceSolver(SurfaceUsage.LabelOnFill).OnFixedFill(item.SelectedForeground,
            token.ItemSelectedBgColor, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
        token.ItemSelectedIndicatorColor = context.SurfaceSolver(SurfaceUsage.IndicatorOnFill).OnFixedFill(global.ColorPrimary,
            token.ItemSelectedBgColor, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);

        token.ItemDisabledColor = colorTextDisabled;

        // Ant Design formula kept as is: only the hover and selected values above come from the list item recipe.
        token.ItemPaddingLG = new Thickness(global.UniformlyPadding, 0);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemPadding   = new Thickness(global.UniformlyPaddingSM, 0);

        token.ContentPadding   = new Thickness(0);
        token.ItemMargin       = new Thickness(0);

        token.FilterHighlightColor = global.ColorError;

        token.SelectedIndicatorMargin = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
        // The hovered text is paired with the hover fill by the language's LabelOnFill rule, after every stage.
        token.ItemHoverColor = context.SurfaceSolver(SurfaceUsage.LabelOnFill).OnFixedFill(
            target.FromOwn(nameof(token.ItemHoverColor), token.ItemHoverColor), token.ItemHoverBgColor,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
    }
}
