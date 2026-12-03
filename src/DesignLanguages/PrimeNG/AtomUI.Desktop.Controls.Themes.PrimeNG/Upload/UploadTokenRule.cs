using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="UploadToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class UploadTokenRule : IControlTokenRule<PrimeNGToken, UploadToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<UploadToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        // PrimeNG: the control-global overrides (BorderRadiusLG, ColorFillAlter, ColorBorder), read by the Upload theme
        // (Background, BorderBrush, CornerRadius) and not by the formulas below.
        PrimeNGUploadTokens.EvaluateGlobal(in context, global);
        // Ant Design formula kept as is: the preset writes no Upload token value (its overrides are the three
        // control-global values above), so the formulas run over the PrimeNG global tokens.
        token.ActionsColor             = global.ColorIcon;
        token.PictureCardSize          = global.ControlHeightLG * 2.55;
        token.TextListItemMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TextListNamePadding = new Thickness(global.UniformlyPaddingXS, 0);
        token.TextListItemPadding = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);

        token.TextListProgressLineHeight = 2;
        token.TextListProgressPadding = new Thickness(
                token.TextListItemPadding.Left + global.FontSize + token.TextListNamePadding.Left,
                0, token.TextListItemPadding.Right, 0);

        token.UploadThumbnailSize      = global.FontSizeHeading2;
        token.DragIconSize             = global.FontSizeHeading3 * 2;
        token.DragIconMargin           = new Thickness(0, 0, 0, global.UniformlyMargin);
        token.DragHeaderMargin         = new Thickness(0, 0, 0, global.UniformlyMarginXXS);
        var sideInset = global.LineWidth;
        token.PictureListItemMargin = new Thickness(sideInset, global.UniformlyMarginXS, sideInset, 0);

        token.PictureListPreviewerSize = global.SizeXXL;
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGUploadTokens.EvaluateOwn(in context, global, token);
    }
}
