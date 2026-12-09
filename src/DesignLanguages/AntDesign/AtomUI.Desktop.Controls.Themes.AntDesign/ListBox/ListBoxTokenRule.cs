using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="ListBoxToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class ListBoxTokenRule : IControlTokenRule<AntDesignToken, ListBoxToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<ListBoxToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var colorTextDisabled  = global.ColorTextDisabled;
        var colorTextSecondary = global.ColorTextSecondary;
        var colorBgTextHover   = global.ColorBgTextHover;

        token.ItemColor         = colorTextSecondary;
        token.ItemHoverColor    = colorTextSecondary;

        token.ItemBgColor         = global.ColorTransparent;
        token.ItemHoverBgColor    = colorBgTextHover;
        token.ItemSelectedBgColor = global.ControlItemBgActive;
        token.ItemSelectedColor = context.SurfaceSolver(SurfaceUsage.LabelOnFill).OnFixedFill(global.ControlItemColorActive,
            token.ItemSelectedBgColor, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
        token.ItemSelectedIndicatorColor = context.SurfaceSolver(SurfaceUsage.IndicatorOnFill).OnFixedFill(global.ColorPrimary,
            token.ItemSelectedBgColor, global.ColorBgContainer, global.ColorWhite, global.ColorBlack);

        token.ItemDisabledColor = colorTextDisabled;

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
