using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the <see cref="SideNav" />: the surface, the geometry and colors of item headers and group
/// titles, the indent unit of nested items, the background behind expanded child items and the values of the
/// collapsed icon rail. A design language fills them through its control token rule for SideNav.
/// </summary>
[ControlDesignToken]
public sealed partial class SideNavToken : AbstractControlDesignToken
{
    /// <summary>
    /// Foreground of a group title in the light style.
    /// </summary>
    public partial Color GroupTitleColor { get; set; }

    /// <summary>
    /// Height of the row containing a group title.
    /// </summary>
    public partial double GroupTitleLineHeight { get; set; }

    /// <summary>
    /// Font size of the group title.
    /// </summary>
    public partial double GroupTitleFontSize { get; set; }

    /// <summary>
    /// Corner radius of an item header.
    /// </summary>
    public partial CornerRadius ItemBorderRadius { get; set; }

    /// <summary>
    /// Foreground of an enabled item header at rest in the light style. The transparent header shows
    /// <see cref="ItemBg" /> or <see cref="SubMenuItemBg" /> behind it.
    /// </summary>
    public partial Color ItemColor { get; set; }

    /// <summary>
    /// Foreground of an item header under the pointer in the light style. Pairs with <see cref="ItemHoverBg" />.
    /// </summary>
    public partial Color ItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a selected item in the light style. Pairs with <see cref="ItemSelectedBg" />.
    /// </summary>
    public partial Color ItemSelectedColor { get; set; }

    /// <summary>
    /// Foreground of an ancestor of the selected item in the light style.
    /// </summary>
    public partial Color ItemSelectedPathColor { get; set; }

    /// <summary>
    /// Foreground of a disabled item header in the light style.
    /// </summary>
    public partial Color ItemDisabledColor { get; set; }

    /// <summary>
    /// Foreground of a danger item header at rest in the light style.
    /// </summary>
    public partial Color DangerItemColor { get; set; }

    /// <summary>
    /// Foreground of an unselected danger item header under the pointer in the light style.
    /// </summary>
    public partial Color DangerItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a selected danger item. Pairs with <see cref="DangerItemSelectedBg" />.
    /// </summary>
    public partial Color DangerItemSelectedColor { get; set; }

    /// <summary>
    /// Fill of an unselected danger item while the pointer is held down.
    /// </summary>
    public partial Color DangerItemActiveBg { get; set; }

    /// <summary>
    /// Fill of a selected danger item. Pairs with <see cref="DangerItemSelectedColor" />.
    /// </summary>
    public partial Color DangerItemSelectedBg { get; set; }

    /// <summary>
    /// Fill of the navigation surface in the light style, behind transparent headers and group titles.
    /// </summary>
    public partial Color ItemBg { get; set; }

    /// <summary>
    /// Fill of an item header under the pointer in the light style. Pairs with <see cref="ItemHoverColor" />.
    /// </summary>
    public partial Color ItemHoverBg { get; set; }

    /// <summary>
    /// Fill behind the child items of an expanded item in the light style.
    /// </summary>
    public partial Color SubMenuItemBg { get; set; }

    /// <summary>
    /// Fill of an unselected item header while it is the active item of keyboard navigation in the light style.
    /// </summary>
    public partial Color ItemActiveBg { get; set; }

    /// <summary>
    /// Fill of a selected item in the light style. Pairs with <see cref="ItemSelectedColor" />.
    /// </summary>
    public partial Color ItemSelectedBg { get; set; }

    /// <summary>
    /// Fill of an unselected item while the pointer is held down in the light style.
    /// </summary>
    public partial Color ItemPressedBg { get; set; }

    /// <summary>
    /// Size of the icon preceding the item label.
    /// </summary>
    public partial double ItemIconSize { get; set; }

    /// <summary>
    /// Margin around item headers and group title rows.
    /// </summary>
    public partial Thickness ItemContentMargin { get; set; }

    /// <summary>
    /// Padding inside an item header and a group title row.
    /// </summary>
    public partial Thickness ItemContentPadding { get; set; }

    /// <summary>
    /// Gap between adjacent items of the navigation, of an expanded item and of a group.
    /// </summary>
    public partial double VerticalItemsPanelSpacing { get; set; }

    /// <summary>
    /// Margin around the panel containing the child items of an expanded item.
    /// </summary>
    public partial Thickness VerticalChildItemsMargin { get; set; }

    /// <summary>
    /// Padding around the items of the navigation.
    /// </summary>
    public partial Thickness VerticalMenuContentPadding { get; set; }

    /// <summary>
    /// Margin around the icon and the label in an item header.
    /// </summary>
    public partial Thickness ItemMargin { get; set; }

    /// <summary>
    /// Height of an item header.
    /// </summary>
    public partial double ItemHeight { get; set; }

    /// <summary>
    /// Horizontal indent added for each nesting level.
    /// </summary>
    public partial double InlineItemIndentUnit { get; set; }

    /// <summary>
    /// Width of the navigation surface while it is collapsed to an icon rail.
    /// </summary>
    [ReservedToken("The collapsed icon-rail state of SideNav is not implemented yet; the rail reads this width once it " +
                   "exists. SideNav itself never sets its own Width.")]
    public partial double InlineCollapsedWidth { get; set; }

    /// <summary>
    /// Width and height of an item icon while the navigation is collapsed to an icon rail.
    /// </summary>
    [ReservedToken("The collapsed icon-rail state of SideNav is not implemented yet; its icon-only header reads this " +
                   "size once it exists.")]
    public partial double CollapsedIconSize { get; set; }

    /// <summary>
    /// Width and height of the arrow of an item that has child items.
    /// </summary>
    public partial double MenuArrowSize { get; set; }

    // Dark
    /// <summary>
    /// Fill of the navigation surface in the dark style.
    /// </summary>
    public partial Color DarkMenuBg { get; set; }

    /// <summary>
    /// Foreground of an enabled item header at rest in the dark style. Pairs with <see cref="DarkItemBg" />.
    /// </summary>
    public partial Color DarkItemColor { get; set; }

    /// <summary>
    /// Foreground of a danger item header at rest in the dark style. Pairs with <see cref="DarkItemBg" />.
    /// </summary>
    public partial Color DarkDangerItemColor { get; set; }

    /// <summary>
    /// Fill of an item header at rest in the dark style. Pairs with <see cref="DarkItemColor" />,
    /// <see cref="DarkDangerItemColor" /> or <see cref="DarkItemDisabledColor" />.
    /// </summary>
    public partial Color DarkItemBg { get; set; }

    /// <summary>
    /// Fill behind the child items of an expanded item in the dark style.
    /// </summary>
    public partial Color DarkSubMenuItemBg { get; set; }

    /// <summary>
    /// Foreground of a selected item in the dark style. Pairs with <see cref="DarkItemSelectedBg" />.
    /// </summary>
    public partial Color DarkItemSelectedColor { get; set; }

    /// <summary>
    /// Foreground of an ancestor of the selected item in the dark style.
    /// </summary>
    public partial Color DarkItemSelectedPathColor { get; set; }

    /// <summary>
    /// Fill of a selected item in the dark style. Pairs with <see cref="DarkItemSelectedColor" />.
    /// </summary>
    public partial Color DarkItemSelectedBg { get; set; }

    /// <summary>
    /// Fill of an unselected item while the pointer is held down in the dark style.
    /// </summary>
    public partial Color DarkItemPressedBg { get; set; }

    /// <summary>
    /// Fill of an item header under the pointer or active in keyboard navigation in the dark style. Pairs with
    /// <see cref="DarkItemHoverColor" />.
    /// </summary>
    public partial Color DarkItemHoverBg { get; set; }

    /// <summary>
    /// Foreground of a group title in the dark style.
    /// </summary>
    public partial Color DarkGroupTitleColor { get; set; }

    /// <summary>
    /// Foreground of an item header under the pointer in the dark style. Pairs with <see cref="DarkItemHoverBg" />.
    /// </summary>
    public partial Color DarkItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a disabled item header in the dark style. Pairs with <see cref="DarkItemBg" />.
    /// </summary>
    public partial Color DarkItemDisabledColor { get; set; }

    /// <summary>
    /// Fill of a selected danger item in the dark style. Pairs with <see cref="DarkDangerItemSelectedColor" />.
    /// </summary>
    public partial Color DarkDangerItemSelectedBg { get; set; }

    /// <summary>
    /// Foreground of an unselected danger item header under the pointer in the dark style.
    /// </summary>
    public partial Color DarkDangerItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a selected danger item in the dark style. Pairs with <see cref="DarkDangerItemSelectedBg" />.
    /// </summary>
    public partial Color DarkDangerItemSelectedColor { get; set; }

    /// <summary>
    /// Fill of an unselected danger item while the pointer is held down in the dark style.
    /// </summary>
    public partial Color DarkDangerItemActiveBg { get; set; }
}
