using AtomUI.Media;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG values of the shared <see cref="AbstractCalendarToken" /> layer.
/// </summary>
public static class CalendarTokenCalculator
{
    /// <summary>
    /// Writes the PrimeNG values into the shared calendar layer: the panel background, the active cell colors, the
    /// widths of the year and month controls, the week header and the geometry of the full cell and the range bar.
    /// </summary>
    public static void Calculate(in TokenEvaluationContext<PrimeNGToken> context, DesignToken global, AbstractCalendarToken token)
    {


        // Ant Design formula kept as is; the PrimeNG calendar stage (PrimeNGCalendarTokens.EvaluateOwn)
        // replaces only ItemActiveColor, under a solid highlight (Nora, or the noir primary).
        token.FullBg = global.ColorBgContainer;
        token.FullPanelBg = global.ColorBgContainer;
        token.ItemActiveBg = global.ControlItemBgActive;
        token.ItemActiveColor = ColorContrast.FitForeground(global.ColorPrimary, token.ItemActiveBg);
        token.YearControlWidth = 80;
        token.MonthControlWidth = 70;
        token.WeekHeaderHeight = global.ControlHeightSM * 0.75 +
                           global.UniformlyPaddingXXS;
        token.WeekHeaderPadding = new Thickness(0, 0, global.UniformlyPaddingSM,
            global.UniformlyPaddingXXS);
        token.FullCellMargin = new Thickness(global.UniformlyMarginXS / 2, 0);
        token.FullCellPadding = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXS / 2,
            global.UniformlyPaddingXS, 0);
        token.FullCellBorderThickness = new Thickness(0, global.LineWidthBold, 0, 0);
        token.RangeBarHeight = global.ControlHeightSM - global.UniformlyMarginXXS;
        token.RangeBarGap = global.UniformlyMarginXXS / 2;
        token.RangeBarLabelPadding = new Thickness(global.UniformlyPaddingXS, 0);
    }
}
