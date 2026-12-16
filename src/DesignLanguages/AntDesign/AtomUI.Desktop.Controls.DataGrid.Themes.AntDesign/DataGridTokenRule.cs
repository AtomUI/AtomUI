using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="DataGridToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class DataGridTokenRule : IControlTokenRule<AntDesignToken, DataGridToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<DataGridToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var colorFillSecondarySolid = ColorUtils.OnBackground(global.ColorFillSecondary, global.ColorBgContainer);
        var colorFillContentSolid = ColorUtils.OnBackground(global.ColorFillContent, global.ColorBgContainer);
        var colorFillAlterSolid = ColorUtils.OnBackground(global.ColorFillAlter, global.ColorBgContainer);

        var baseColorAction      = global.ColorIcon;
        var baseColorActionHover = global.ColorIconHover;
        token.HeaderBg                    = colorFillAlterSolid;
        token.HeaderColor                 = global.ColorTextHeading;
        token.HeaderSortActiveBg          = colorFillSecondarySolid;
        token.HeaderSortHoverBg           = colorFillContentSolid;
        token.BodySortBg                  = colorFillAlterSolid;
        token.RowHoverBg                  = colorFillAlterSolid;
        token.RowSelectedBg               = global.ControlItemBgActive;
        token.RowSelectedHoverBg          = global.ControlItemBgActiveHover;
        token.RowExpandedBg               = global.ColorFillAlter;
        token.CellPadding                 = global.Padding;
        token.CellPaddingMD               = new Thickness(
                global.PaddingXS.Left,
                global.PaddingSM.Top,
                global.PaddingXS.Right,
                global.PaddingSM.Bottom);
        token.CellPaddingSM               = global.PaddingXS;
        token.BorderColor = global.ColorBorderSecondary;
        token.HeaderBorderRadius          = global.BorderRadiusLG;
        token.FooterBg                    = colorFillAlterSolid;
        token.FooterColor                 = global.ColorTextHeading;
        token.CellFontSize                = global.FontSize;
        token.CellFontSizeMD              = global.FontSize;
        token.CellFontSizeSM              = global.FontSize;
        token.HeaderSplitColor            = global.ColorBorderSecondary;
        token.FixedHeaderSortActiveBg     = colorFillSecondarySolid;
        token.HeaderFilterHoverBg         = global.ColorFillContent;

        token.FilterDropdownMenuBg        = global.ColorBgContainer;
        token.FilterDropdownBg            = global.ColorBgContainer;
        token.ExpandIconBg                = global.ColorBgContainer;
        token.SelectionColumnWidth        = global.ControlHeight;

        token.ExpandIconMargin            = new Thickness(0,
            (global.FontSize * global.FontHeight - global.LineWidth * 3) / 2 -
            Math.Ceiling((global.FontSizeSM * 1.4 - global.LineWidth * 3) / 2),
            0,
            0);
        token.HeaderIconColor = ColorUtils.FromRgbF(
            baseColorAction.GetAlphaF() * global.OpacityLoading,
            baseColorAction.GetRedF(),
            baseColorAction.GetGreenF(),
            baseColorAction.GetBlueF());
        token.HeaderIconHoverColor = ColorUtils.FromRgbF(
            baseColorActionHover.GetAlphaF() * global.OpacityLoading,
            baseColorActionHover.GetRedF(),
            baseColorActionHover.GetGreenF(),
            baseColorActionHover.GetBlueF());
        // Reserved geometry is independent, as in the original local calculations. Keep direct field-fed
        // expressions so globals used only by these non-rendered slots are not advertised as consumed.
        token.ExpandIconHalfInner = global.ControlInteractiveSize / 2 - global.LineWidth;
        token.ExpandIconSize = (global.ControlInteractiveSize / 2 - global.LineWidth) * 2 +
                         global.LineWidth * 3;
        token.RowReorderIndicatorSize   = global.SizeMD; // TODO SizeType: verify and adjust per size. Remove when done.
        token.ExpandIconScale = global.ControlInteractiveSize /
                          ((global.ControlInteractiveSize / 2 - global.LineWidth) * 2 +
                           global.LineWidth * 3);
        token.SortIconSize              = global.FontHeight / 2.5;
        token.SortIndicatorLayoutMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.FilterIndicatorPadding    = new Thickness(global.UniformlyPaddingXXS, global.UniformlyPaddingXS);

        // Alias control: the Table* tokens repeat the values of the Cell, Header, Footer and Row tokens.
        token.TableFontSize = token.CellFontSize;
        token.TableBg       = global.ColorBgContainer;
        token.TableRadius   = token.HeaderBorderRadius;

        token.TablePadding                   = token.CellPadding;
        token.TablePaddingMiddle             = token.CellPaddingMD;
        token.TablePaddingSmall              = token.CellPaddingSM;
        token.TableBorderColor               = token.BorderColor;
        token.TableHeaderTextColor           = token.HeaderColor;
        token.TableHeaderBg                  = token.HeaderBg;
        token.TableFooterTextColor           = token.FooterColor;
        token.TableFooterBg                  = token.FooterBg;
        token.TableHeaderCellSplitColor      = token.HeaderSplitColor;
        token.TableHeaderSortBg              = token.HeaderSortActiveBg;
        token.TableHeaderSortHoverBg         = token.HeaderSortHoverBg;
        token.TableBodySortBg                = token.BodySortBg;
        token.TableFixedHeaderSortActiveBg   = token.FixedHeaderSortActiveBg;
        token.TableHeaderFilterActiveBg      = token.HeaderFilterHoverBg;
        token.TableFilterDropdownBg          = token.FilterDropdownBg;
        token.TableRowHoverBg                = token.RowHoverBg;
        token.TableSelectedRowBg             = token.RowSelectedBg;
        token.TableTopLeftColumnCornerRadius = new CornerRadius(global.BorderRadiusLG.TopLeft, 0, 0, 0);

        token.TableFontSizeMiddle       = token.CellFontSizeMD;
        token.TableFontSizeSmall        = token.CellFontSizeSM;
        token.TableSelectionColumnWidth = token.SelectionColumnWidth;
        token.TableExpandIconBg         = token.ExpandIconBg;
        token.TableExpandColumnWidth    = global.ControlInteractiveSize + global.UniformlyPadding * 2;
        token.TableExpandedRowBg        = token.RowExpandedBg;

        // Filter dropdown.
        // TODO TableFilterDropdown: the filter flyout themes read Width, Bg and Padding. Verify whether the filter
        // dropdown consumes Height, SearchWidth and the TableFilterButton* spacings and connect the ones it does
        // not. Remove this TODO when that is done.
        token.TableFilterDropdownWidth               = 120;
        token.TableFilterDropdownHeight              = 264;
        token.TableFilterDropdownSearchWidth         = 140;
        token.TableFilterButtonSpacing               = global.UniformlyMarginXS;
        token.TableFilterButtonContainerMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TableFilterButtonLayoutSeparatorMargin = new Thickness(0, global.UniformlyMarginXXS, 0, 0);
        token.TableFilterDropdownPadding             = global.PaddingXS;
        // Matches the Ant Design source (fixed.ts): the shadow at a frozen column boundary is inset 10px 0 8px -8px
        // on the left and inset -10px 0 8px -8px on the right.
        token.LeftFrozenShadows = new BoxShadows(new BoxShadow
        {
            OffsetX = 10,
            OffsetY = 0,
            Blur    = 8,
            Spread  = -8,
            IsInset = true,
            Color   = global.ColorSplit
        });
        token.RightFrozenShadows = new BoxShadows(new BoxShadow
        {
            OffsetX = -10,
            OffsetY = 0,
            Blur    = 8,
            Spread  = -8,
            IsInset = true,
            Color   = global.ColorSplit
        });
        token.ColumnReorderActiveBg = colorFillContentSolid;

        token.PaginationMargin   = new Thickness(0, global.UniformlyMargin);
        token.PaginationMarginSM = new Thickness(0, global.UniformlyMarginXS);
        token.PaginationPanelMargin   = new Thickness(global.UniformlyMargin, 0);
        token.PaginationPanelMarginSM = new Thickness(global.UniformlyMarginXS, 0);

        var selection = new SurfaceStateInputs(global.ControlItemColorActive,
            target.FromOwn(nameof(token.TableSelectedRowBg), token.TableSelectedRowBg),
            target.FromOwn(nameof(token.RowSelectedHoverBg), token.RowSelectedHoverBg));
        target.SetSelectedRow(selection, ColorContrast.FitTextOnFixedFills);
        var link = ColorContrast.FitForeground(global.ColorLink ?? global.ColorPrimary, token.SelectedRowBackground);
        token.RowSelectedLinkColor = ColorContrast.FitForeground(link, token.TableSelectedRowHoverBg);
        var activeIcon = ColorContrast.FitForeground(global.ColorPrimary, token.TableHeaderBg, ColorContrast.Indicator);
        token.HeaderActiveIconColor = ColorContrast.FitForeground(activeIcon, token.TableHeaderSortBg, ColorContrast.Indicator);
        if (context.Variant.IsDark)
        {
            token.HeaderIconColor = ColorContrast.FitForeground(
                token.HeaderIconColor, token.TableHeaderSortBg, ColorContrast.Indicator);
            token.HeaderIconHoverColor = ColorContrast.FitForeground(
                token.HeaderIconHoverColor, token.TableHeaderSortHoverBg, ColorContrast.Text);
        }
    }
}
