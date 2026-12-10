using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="UploadToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class UploadTokenRule : IControlTokenRule<ShadcnToken, UploadToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<UploadToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        token.ActionsColor             = global.ColorIcon;
        token.PictureCardSize          = global.ControlHeightLG * 2.55;
        token.TextListItemMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TextListNamePadding = new Thickness(global.UniformlyPaddingXS, 0);
        token.TextListItemPadding = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        // shadcn has no stronger step of the secondary surface (accent and muted take the same stop), so the hovered
        // header lays the foreground at 10% over it, as the opacity-modifier recipes do. The link and the error text on
        // the header move only in lightness, as far as they must to read at 4.5:1 on both fills; the error text keeps
        // that value in the Upload view of ColorErrorText, so it also holds on the hovered header.
        token.TextListItemHoverBg = ShadcnRecipes.CompositeOver(global.ColorText, 0.1, global.ColorFillSecondary);
        var container = global.ColorBgContainer;
        var restingHeader = ColorUtils.OnBackground(global.ColorFillSecondary, container);
        var hoveredHeader = ColorUtils.OnBackground(token.TextListItemHoverBg, container);
        Color OnHeaders(Color color) =>
            ColorContrast.FitForeground(ColorContrast.FitForeground(color, hoveredHeader), restingHeader);
        token.TextListLinkColor       = OnHeaders(global.ColorLink ?? global.ColorInfo);
        token.TextListLinkHoverColor  = OnHeaders(global.ColorLinkHover);
        token.TextListLinkActiveColor = OnHeaders(global.ColorLinkActive);
        global.ColorErrorText         = OnHeaders(global.ColorErrorText);

        // Ant Design formula kept as is: shadcn has no Upload, so the language has no values of its own.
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
