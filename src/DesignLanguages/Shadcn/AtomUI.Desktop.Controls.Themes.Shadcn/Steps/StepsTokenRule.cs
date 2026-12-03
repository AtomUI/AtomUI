using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Shadcn;

/// <summary>
/// The shadcn view of <see cref="StepsToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class StepsTokenRule : IControlTokenRule<ShadcnToken, StepsToken>
{
    public void Apply(in TokenEvaluationContext<ShadcnToken> context, ControlTokenTarget<StepsToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.CustomIconSize      = global.ControlHeight;
        token.CustomIconFontSize  = global.ControlHeightSM;
        token.IconContainerSize   = global.ControlHeight;

        token.IconContainerCornerRadius = new CornerRadius(token.IconContainerSize);
        token.IconFontSize        = global.FontSize;
        token.IconContainerSizeSM = global.FontSizeHeading3;
        token.DotSize             = global.ControlHeight / 4;
        token.DotCurrentSize      = global.ControlHeightLG / 4;
        token.NavArrowColor       = global.ColorTextDisabled;
        // antd v6 no longer caps the description width; AtomUI keeps 140 as the default of this token.
        token.DescriptionMaxWidth = 140;

        // Ant Design formula kept as is: shadcn has no Steps, so the state colors have no values of their own. The
        // panel radius and the dark panel colors at the end of this method are the language's own values.
        token.WaitIconColor         = global.ColorTextLabel;
        token.WaitIconBgColor       = global.ColorFillContent;
        token.WaitIconBorderColor   = Colors.Transparent;
        token.WaitTitleColor        = global.ColorTextDescription;
        token.WaitDescriptionColor  = global.ColorTextDescription;
        token.WaitTailColor         = global.ColorTextDisabled;
        token.WaitDotColor          = global.ColorTextDisabled;

        token.ProcessIconColor        = global.ColorTextLightSolid;
        token.ProcessTitleColor       = global.ColorText;
        token.TitleFontWeight         = FontWeight.Normal;
        token.ProcessDescriptionColor = global.ColorText;
        token.ProcessIconBorderColor  = global.ColorPrimary;
        token.ProcessDotColor         = global.ColorPrimary;
        token.ProcessTailColor        = global.ColorPrimary;

        token.ProgressGrooveColor = global.ColorSplit;
        token.ProgressColor       = global.ColorPrimary;

        token.FinishIconBgColor       = global.ControlItemBgActive;
        token.FinishIconBorderColor   = global.ControlItemBgActive;
        token.FinishIconColor         = ColorContrast.FitForeground(global.ColorPrimary, global.ColorPrimaryBg);
        token.FinishTitleColor        = global.ColorText;
        token.FinishDescriptionColor  = global.ColorTextDescription;
        token.FinishTailColor         = global.ColorPrimary;
        token.FinishDotColor          = global.ColorPrimary;

        token.ErrorIconColor          = ColorContrast.OnSolid(global.ColorWhite, global.ColorError);
        token.ErrorTitleColor         = global.ColorError;
        token.ErrorDescriptionColor   = global.ColorError;
        token.ErrorTailColor          = global.ColorError;
        token.ErrorIconBgColor        = global.ColorError;
        token.ErrorIconBorderColor    = global.ColorError;
        token.ErrorDotColor           = global.ColorError;
        token.StepsNavActiveColor     = global.ColorPrimary;
        // Steps inline variable
        token.InlineDotSize       = 6;
        token.InlineHeaderMargin  = new Thickness();
        token.InlineHeaderPadding = new Thickness();
        token.InlineTitleColor    = global.ColorTextSecondary;
        token.InlineTailColor     = global.ColorTextDisabled;
        var inlineItemHorizontalPadding = global.UniformlyPaddingXXS + global.UniformlyMarginXXS / 2;
        token.InlineItemPadding   = new Thickness(
            inlineItemHorizontalPadding,
            global.UniformlyPaddingXS + global.LineWidth,
            inlineItemHorizontalPadding,
            0);

        token.HorizontalHeaderMargin     = new Thickness(global.UniformlyMargin, 0);
        token.SubHeaderMargin            = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.VerticalItemSpacing        = global.UniformlyMarginXXS;
        token.VerticalDescriptionPadding = new Thickness();
        token.DotLineThickness           = global.LineWidthBold; // antd Steps progress-dot rail-size
        token.OutlineDotBorderThickness  = new Thickness(global.LineWidthBold);

        token.VerticalLabelContentMargin = new Thickness(0, global.UniformlyMarginSM, 0, 0);
        token.VerticalNavArrowMargin     = new Thickness();
        token.VerticalNavArrowMarginSM   = new Thickness();
        token.VerticalNavItemPadding     = new Thickness(global.UniformlyPaddingSM, global.UniformlyPadding);
        token.NavItemGutter              = global.Spacing;
        token.ProgressFramePadding       = new Thickness(global.LineWidthBold * 2);
        token.ProgressFramePaddingSM     = new Thickness(global.LineWidthBold * 2);

        var panelTitleHeight = global.FontSizeLG * global.RelativeLineHeightLG;
        var panelItemHeight = global.UniformlyPaddingSM * 2 +
                              global.ControlHeight +
                              panelTitleHeight;
        var panelItemHeightSM = global.UniformlyPaddingXS * 2 +
                                global.ControlHeightSM +
                                global.FontSize * global.RelativeLineHeight;
        token.PanelArrowWidth   = panelItemHeight * 0.7071;
        token.PanelArrowWidthSM = panelItemHeightSM * 0.7071;
        token.PanelWaitBackground          = global.ColorFillTertiary;
        token.PanelProcessBackground       = global.ColorPrimaryBg;
        token.PanelFinishBackground        = global.ColorPrimaryBg;
        token.PanelErrorBackground         = global.ColorErrorBg;
        token.PanelErrorActiveBackground   = global.ColorError;
        token.PanelWaitTextColor            = global.ColorTextLabel;
        token.PanelProcessTextColor         = ColorContrast.FitForeground(global.ColorPrimary, global.ColorPrimaryBg);
        token.PanelFinishTextColor          = ColorContrast.FitForeground(global.ColorPrimary, global.ColorPrimaryBg);
        token.PanelErrorTextColor           = global.ColorError;
        token.PanelActiveTextColor          = global.ColorTextLightSolid;
        token.PanelErrorActiveTextColor     = ColorContrast.OnSolid(global.ColorWhite, global.ColorError);
        token.PanelFirstBorderThickness  = new Thickness(global.LineWidthBold, global.LineWidthBold, 0, global.LineWidthBold);
        token.PanelMiddleBorderThickness = new Thickness(0, global.LineWidthBold, 0, global.LineWidthBold);
        token.PanelLastBorderThickness   = new Thickness(0, global.LineWidthBold, global.LineWidthBold, global.LineWidthBold);
        var panelRadius = global.BorderRadius.TopLeft;
        var panelRadiusSM = global.BorderRadiusSM.TopLeft;
        token.PanelFirstCornerRadius = new CornerRadius(panelRadius, 0, 0, panelRadius);
        token.PanelLastCornerRadius  = new CornerRadius(0, panelRadius, panelRadius, 0);
        token.PanelFirstCornerRadiusSM = new CornerRadius(panelRadiusSM, 0, 0, panelRadiusSM);
        token.PanelLastCornerRadiusSM  = new CornerRadius(0, panelRadiusSM, panelRadiusSM, 0);
        // Coordinated value (shadcn has no step component): the panel radius is the global radius capped at 8.
        const double maximumPanelRadius = 8;
        var stylePanelRadius      = Math.Min(global.BorderRadius.TopLeft, maximumPanelRadius);
        var stylePanelSmallRadius = Math.Min(global.BorderRadiusSM.TopLeft, maximumPanelRadius);
        token.PanelFirstCornerRadius   = new CornerRadius(stylePanelRadius, 0, 0, stylePanelRadius);
        token.PanelLastCornerRadius    = new CornerRadius(0, stylePanelRadius, stylePanelRadius, 0);
        token.PanelFirstCornerRadiusSM = new CornerRadius(stylePanelSmallRadius, 0, 0, stylePanelSmallRadius);
        token.PanelLastCornerRadiusSM  = new CornerRadius(0, stylePanelSmallRadius, stylePanelSmallRadius, 0);
        var panelFill = global.ColorPrimary;
        if (context.Variant.IsDark)
        {
            // A filled panel colors the whole step: a tint with its own text color for that larger surface.
            panelFill = ShadcnRecipes.CompositeOver(global.ColorPrimary, 0.18, token.PanelWaitBackground);
            token.PanelActiveTextColor         = global.ColorText;
            token.PanelErrorActiveBackground   = ShadcnRecipes.CompositeOver(global.ColorError, 0.30, token.PanelErrorBackground);
            token.PanelErrorActiveTextColor    = global.ColorText;
        }

        var primary = target.PrimarySurface;
        var indicatorText = target.FromOwn(nameof(token.ProcessIconColor), token.ProcessIconColor);
        target.SetProcessIndicator(new SurfaceStateInputs(indicatorText, global.ColorPrimary, primary.Hover),
            ColorContrast.FitBrandStates);
        var panel = new SurfaceStateInputs(target.FromOwn(nameof(token.PanelActiveTextColor), token.PanelActiveTextColor),
            panelFill);
        target.SetWaitPanel(panel, ColorContrast.FitBrandStates);
        target.SetProcessPanel(panel, ColorContrast.FitBrandStates);
        target.SetFinishPanel(panel, ColorContrast.FitBrandStates);
    }
}
