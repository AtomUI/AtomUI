using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="UploadToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class UploadTokenRule : IControlTokenRule<AntDesignToken, UploadToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<UploadToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        token.ActionsColor             = global.ColorIcon;
        token.PictureCardSize          = global.ControlHeightLG * 2.55;
        token.TextListItemMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TextListNamePadding = new Thickness(global.UniformlyPaddingXS, 0);
        token.TextListItemPadding = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        // The hovered header takes the next fill step, ColorFill over the resting ColorFillSecondary. The link and the
        // error text on the header move only in lightness, as far as they must to read at 4.5:1 on both fills; the
        // error text keeps that value in the Upload view of ColorErrorText, so it also holds on the hovered header.
        token.TextListItemHoverBg = global.ColorFill;
        var container = global.ColorBgContainer;
        var restingHeader = ColorUtils.OnBackground(global.ColorFillSecondary, container);
        var hoveredHeader = ColorUtils.OnBackground(token.TextListItemHoverBg, container);
        Color OnHeaders(Color color) =>
            ColorContrast.FitForeground(ColorContrast.FitForeground(color, hoveredHeader), restingHeader);
        token.TextListLinkColor       = OnHeaders(global.ColorLink ?? global.ColorInfo);
        token.TextListLinkHoverColor  = OnHeaders(global.ColorLinkHover);
        token.TextListLinkActiveColor = OnHeaders(global.ColorLinkActive);
        global.ColorErrorText         = OnHeaders(global.ColorErrorText);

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
    }
}
