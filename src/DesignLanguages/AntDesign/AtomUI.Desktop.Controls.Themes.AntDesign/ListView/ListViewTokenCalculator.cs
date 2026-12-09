using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign values of the shared <see cref="AbstractListViewToken" /> layer.
/// </summary>
public static class ListViewTokenCalculator
{
    /// <summary>
    /// Assigns the Ant Design values of the shared <see cref="AbstractListViewToken" /> layer to
    /// <paramref name="token" />: the item colors for every state, the item paddings by size, and the content
    /// padding, item margin and group header color.
    /// </summary>
    public static void Calculate(in TokenEvaluationContext<AntDesignToken> context, DesignToken global, AbstractListViewToken token)
    {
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

        token.ItemDisabledColor = colorTextDisabled;

        token.ItemPaddingLG = new Thickness(global.UniformlyPadding, 0);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemPadding   = new Thickness(global.UniformlyPaddingSM, 0);

        token.ContentPadding          = new Thickness(0);
        token.ItemMargin              = new Thickness(0);
        token.GroupHeaderColor        = global.ColorTextDescription;
    }
}
