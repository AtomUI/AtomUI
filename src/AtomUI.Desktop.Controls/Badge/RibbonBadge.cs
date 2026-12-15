using AtomUI.Theme.Resources;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Controls.Commons;
using AtomUI.Generated.AtomUIDesktopControls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The desktop ribbon badge. It adds to <see cref="AbstractRibbonBadge" /> the adorner that paints the ribbon.
/// </summary>
public partial class RibbonBadge : AbstractRibbonBadge
{
    /// <inheritdoc />
    private protected override object? LabelTokenKey =>
        ControlTokenResourceKey.Global(RibbonBadgeTokens.Identity, SharedTokenKind.ColorTextLightSolid);

    /// <inheritdoc />
    private protected override AbstractRibbonBadgeAdorner CreateBadgeAdorner() =>
        new RibbonBadgeAdorner { Classes = { RibbonBadgeSemanticParts.IndicatorClass } };
}
