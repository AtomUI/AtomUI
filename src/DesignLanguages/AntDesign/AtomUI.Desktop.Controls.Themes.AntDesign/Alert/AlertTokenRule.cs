using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="AlertToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class AlertTokenRule : IControlTokenRule<AntDesignToken, AlertToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<AlertToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.DefaultPadding            = new Thickness(12, global.PaddingContentVerticalSM);
        token.WithDescriptionPadding    = new Thickness(global.PaddingContentHorizontalLG, global.UniformlyPaddingMD);
        token.IconDefaultMargin         = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.IconWithDescriptionMargin = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.ExtraElementMargin        = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.DescriptionLabelMargin    = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.DefaultIconSize           = global.FontSizeLG;
        token.WithDescriptionIconSize   = global.FontSizeHeading3;
        token.CloseIconSize             = global.FontSizeIcon;
        token.TextFontWeight            = FontWeight.Normal;

        var text = target.FromGlobal(nameof(global.ColorText), global.ColorText);
        token.SuccessMessageColor = ColorContrast.OnSurface(text, global.ColorSuccessBg, global.ColorBgContainer);
        token.InfoMessageColor    = ColorContrast.OnSurface(text, global.ColorInfoBg, global.ColorBgContainer);
        token.WarningMessageColor = ColorContrast.OnSurface(text, global.ColorWarningBg, global.ColorBgContainer);
        token.ErrorMessageColor   = ColorContrast.OnSurface(text, global.ColorErrorBg, global.ColorBgContainer);

        token.SuccessIconColor = ColorContrast.OnSurface(
            target.FromGlobal(nameof(global.ColorSuccess), global.ColorSuccess),
            global.ColorSuccessBg, global.ColorBgContainer, ColorContrast.Indicator);
        token.InfoIconColor = ColorContrast.OnSurface(
            target.FromGlobal(nameof(global.ColorPrimary), global.ColorPrimary),
            global.ColorInfoBg, global.ColorBgContainer, ColorContrast.Indicator);
        token.WarningIconColor = ColorContrast.OnSurface(
            target.FromGlobal(nameof(global.ColorWarning), global.ColorWarning),
            global.ColorWarningBg, global.ColorBgContainer, ColorContrast.Indicator);
        token.ErrorIconColor = ColorContrast.OnSurface(
            target.FromGlobal(nameof(global.ColorError), global.ColorError),
            global.ColorErrorBg, global.ColorBgContainer, ColorContrast.Indicator);
    }
}
