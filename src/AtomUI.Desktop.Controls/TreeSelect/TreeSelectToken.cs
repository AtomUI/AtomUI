using Avalonia.Media;
using Avalonia;
using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the <see cref="TreeSelect" /> drop-down tree: node size and spacing, node hover and
/// selected colors, the filter highlight color, and the padding and minimum width of the drop-down frame.
/// Tokens of the selection input come from the base class.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(OptionFontSize), DesignRoles.TagFontSize, Part = DesignParts.Item, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(TreeItemMargin), DesignRoles.OptionMargin, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(TreeItemHeaderMargin), DesignRoles.OptionHeaderMargin, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(PopupContentPadding), DesignRoles.PopupPadding, Part = DesignParts.PopupRoot, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(MultipleItemBg), DesignRoles.TagBackground, Part = DesignParts.Item, State = DesignStates.Rest,
    Setter = DesignSetters.Background, OwnerCondition = DesignConditions.NotFilled, PartCondition = DesignConditions.Enabled)]
[ControlTokenRole(nameof(FilledMultipleItemBg), DesignRoles.TagBackground, Part = DesignParts.Item, State = DesignStates.StyleVariantFilled,
    Setter = DesignSetters.Background, OwnerCondition = DesignConditions.Filled, PartCondition = DesignConditions.Enabled)]
[ControlTokenRole(nameof(MultipleItemColorDisabled), DesignRoles.TagForeground, Part = DesignParts.Item, State = DesignStates.Disabled,
    Setter = DesignSetters.Foreground, PartCondition = DesignConditions.Disabled)]
[ControlTokenRole(nameof(NodeHoverBg), DesignRoles.OptionBackground, Part = DesignParts.PopupListItem, State = DesignStates.Hover,
    Setter = DesignSetters.NodeHoverBackground, StyleState = Theme.Styling.TreeSelectPopupItemState.Hover)]
[ControlTokenRole(nameof(NodeHoverBg), DesignRoles.OptionBackground, Part = DesignParts.PopupListItem, State = DesignStates.KeyboardActive,
    Setter = DesignSetters.NodeHoverBackground, StyleState = Theme.Styling.TreeSelectPopupItemState.KeyboardActive)]
[ControlTokenRole(nameof(NodeSelectedBg), DesignRoles.OptionBackground, Part = DesignParts.PopupListItem, State = DesignStates.Selected,
    Setter = DesignSetters.NodeSelectedBackground, StyleState = Theme.Styling.TreeSelectPopupItemState.Selected)]
[ControlTokenRole(nameof(NodeSelectedColor), DesignRoles.OptionForeground, Part = DesignParts.PopupListItem, State = DesignStates.Selected,
    Setter = DesignSetters.NodeSelectedForeground, StyleState = Theme.Styling.TreeSelectPopupItemState.Selected)]
[ControlTokenRole(nameof(HeaderHeight), DesignRoles.OptionHeaderHeight, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(TreeItemHeaderPadding), DesignRoles.OptionHeaderPadding, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
#endif
public sealed partial class TreeSelectToken : AbstractSelectInputToken
{
    
    /// <summary>
    /// Minimum height of a tree item header in the drop-down. Also sets the size of the expand and collapse
    /// switcher.
    /// </summary>
    public partial double HeaderHeight { get; set; }
    /// <summary>
    /// Background color of a hovered tree node.
    /// </summary>
    public partial Color NodeHoverBg { get; set; }
    /// <summary>
    /// Background color of a selected tree node.
    /// </summary>
    public partial Color NodeSelectedBg { get; set; }

    /// <summary>
    /// The text color of a selected node in the dropdown tree, drawn on <see cref="NodeSelectedBg" />. Defaults to
    /// the global <c>ControlItemColorActive</c>.
    /// </summary>
    public partial Color NodeSelectedColor { get; set; }
    /// <summary>
    /// Margin around a tree item.
    /// </summary>
    public partial Thickness TreeItemMargin { get; set; }
    /// <summary>
    /// Padding inside a tree item header.
    /// </summary>
    public partial Thickness TreeItemHeaderPadding { get; set; }
    /// <summary>
    /// Margin around a tree item header.
    /// </summary>
    public partial Thickness TreeItemHeaderMargin { get; set; }
    /// <summary>
    /// Margin around the tree node's expand and collapse switcher.
    /// </summary>
    public partial Thickness TreeNodeSwitcherMargin { get; set; }
    /// <summary>
    /// Margin around the tree node icon.
    /// </summary>
    public partial Thickness TreeNodeIconMargin { get; set; }
    /// <summary>
    /// Foreground color of text that matches the filter.
    /// </summary>
    public partial Color FilterHighlightColor { get; set; }

    /// <summary>
    /// Padding inside the drop-down content area.
    /// </summary>
    public partial Thickness PopupContentPadding { get; set; }

    /// <summary>
    /// Minimum width of the drop-down.
    /// </summary>
    public partial double MinPopupWidth { get; set; }
}
