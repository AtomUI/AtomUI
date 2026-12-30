using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Own Tokens of <see cref="ListBox" />: the padding of the list, the padding, margin and colors of one entry row,
/// and the color of the highlighted filter words.
/// <see cref="ListBoxItem" /> is token-owner transparent and reads them from the list that hosts it.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(ItemHoverBgColor), DesignRoles.ItemBackground, Part = DesignParts.Item, State = DesignStates.Hover,
    Setter = DesignSetters.Background, PartCondition = DesignConditions.Unselected + DesignConditions.Enabled + DesignConditions.Hover)]
[ControlTokenRole(nameof(ItemSelectedBgColor), DesignRoles.ItemBackground, Part = DesignParts.Item, State = DesignStates.Selected,
    Setter = DesignSetters.Background, PartCondition = DesignConditions.Selected + DesignConditions.Enabled)]
[ControlTokenRole(nameof(ItemPaddingSM), DesignRoles.ItemPadding, Part = DesignParts.Item, State = DesignStates.SizeTypeSmall, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Small)]
[ControlTokenRole(nameof(ItemPadding), DesignRoles.ItemPadding, Part = DesignParts.Item, State = DesignStates.SizeTypeMiddle, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Middle)]
[ControlTokenRole(nameof(ItemPaddingLG), DesignRoles.ItemPadding, Part = DesignParts.Item, State = DesignStates.SizeTypeLarge, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Large)]
#endif
public sealed partial class ListBoxToken : AbstractControlDesignToken
{
    
    /// <summary>
    /// Padding around the list content.
    /// </summary>
    public partial Thickness ContentPadding { get; set; }

    /// <summary>
    /// Default foreground color of a list item, paired with <see cref="ItemBgColor" />.
    /// </summary>
    public partial Color ItemColor { get; set; }

    /// <summary>
    /// Foreground color of a hovered list item, paired with <see cref="ItemHoverBgColor" />.
    /// </summary>
    public partial Color ItemHoverColor { get; set; }

    /// <summary>
    /// Foreground color of a selected list item, paired with <see cref="ItemSelectedBgColor" />.
    /// </summary>
    public partial Color ItemSelectedColor { get; set; }

    /// <summary>
    /// Color of the check mark on a selected item.
    /// </summary>
    public partial Color ItemSelectedIndicatorColor { get; set; }

    /// <summary>
    /// Foreground color of a disabled list item.
    /// </summary>
    public partial Color ItemDisabledColor { get; set; }

    /// <summary>
    /// Default background color of a list item, paired with <see cref="ItemColor" />.
    /// </summary>
    public partial Color ItemBgColor { get; set; }

    /// <summary>
    /// Background color of a hovered list item, paired with <see cref="ItemHoverColor" />.
    /// </summary>
    public partial Color ItemHoverBgColor { get; set; }

    /// <summary>
    /// Background color of a selected list item, paired with <see cref="ItemSelectedColor" />.
    /// </summary>
    public partial Color ItemSelectedBgColor { get; set; }
    
    /// <summary>
    /// Margin around the list item's selection indicator.
    /// </summary>
    public partial Thickness SelectedIndicatorMargin { get; set; }
    
    /// <summary>
    /// Foreground color of text that matches the filter.
    /// </summary>
    public partial Color FilterHighlightColor { get; set; }

    /// <summary>
    /// Padding inside a small list item.
    /// </summary>
    public partial Thickness ItemPaddingSM { get; set; }

    /// <summary>
    /// Padding inside a list item at the default size.
    /// </summary>
    public partial Thickness ItemPadding { get; set; }

    /// <summary>
    /// Padding inside a large list item.
    /// </summary>
    public partial Thickness ItemPaddingLG { get; set; }

    /// <summary>
    /// Margin around a list item.
    /// </summary>
    public partial Thickness ItemMargin { get; set; }
}
