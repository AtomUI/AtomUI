using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="BreadcrumbToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class BreadcrumbTokenRule : IControlTokenRule<AntDesignToken, BreadcrumbToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<BreadcrumbToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var description = target.FromGlobal(nameof(global.ColorTextDescription), global.ColorTextDescription);
        var text = description.IsFixed
            ? description.Color
            : ColorContrast.FitForeground(description.Color, global.ColorBgContainer);

        token.ItemColor = text;
        // Fit text without changing the resting icon. An explicit item color applies to both roles.
        var item = target.FromOwn(nameof(token.ItemColor), token.ItemColor);
        global.ColorIcon = item.IsFixed ? item.Color : description.Color;

        token.LastItemColor               = global.ColorText;
        token.LinkColor                   = text;
        token.LinkHoverColor              = global.ColorText;
        token.LinkHoverBgColor            = global.ColorBgTextHover;
        token.SeparatorColor              = global.ColorTextDescription;
        token.SeparatorMargin             = new Thickness(global.UniformlyMarginXXS, 0);
        token.BreadcrumbItemContentPadding = new Thickness(global.UniformlyPaddingXXS, global.UniformlyPaddingXXS,
            global.UniformlyPaddingXXS, global.UniformlyPaddingXXS);
    }
}
