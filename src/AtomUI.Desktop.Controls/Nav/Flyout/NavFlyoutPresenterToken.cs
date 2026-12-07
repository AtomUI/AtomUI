using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the <see cref="NavFlyoutPresenter" />: the frame of the navigation popups and the geometry and
/// colors of the items and group titles inside them, in the light and the dark style. A design language fills them
/// through its control token rule for NavFlyoutPresenter.
/// </summary>
[ControlDesignToken]
public sealed partial class NavFlyoutPresenterToken : AbstractControlDesignToken
{
    /// <summary>
    /// Fill of a popup in the light style.
    /// </summary>
    public partial Color MenuPopupBg { get; set; }

    /// <summary>
    /// Fill of a popup in the dark style.
    /// </summary>
    public partial Color DarkMenuPopupBg { get; set; }

    /// <summary>
    /// Padding inside a popup around its items.
    /// </summary>
    public partial Thickness MenuPopupContentPadding { get; set; }

    /// <summary>
    /// Minimum width of a popup.
    /// </summary>
    public partial double MenuPopupMinWidth { get; set; }

    /// <summary>
    /// Maximum width of a popup.
    /// </summary>
    public partial double MenuPopupMaxWidth { get; set; }

    /// <summary>
    /// Maximum height of a popup; taller content scrolls.
    /// </summary>
    public partial double MenuPopupMaxHeight { get; set; }

    /// <summary>
    /// Shadows of a popup.
    /// </summary>
    public partial BoxShadows MenuPopupShadows { get; set; }

    /// <summary>
    /// Gap between a top-level navigation item and the popup that it opens.
    /// </summary>
    [ReservedToken("The popup placement of the top-level items of TopNav reads this gap; TopNav does not exist yet.")]
    public partial double TopLevelItemPopupMarginToAnchor { get; set; }

    /// <summary>
    /// Corner radius of an item inside a popup.
    /// </summary>
    public partial CornerRadius SubMenuItemBorderRadius { get; set; }

    /// <summary>
    /// Height of an item.
    /// </summary>
    public partial double ItemHeight { get; set; }

    /// <summary>
    /// Margin around an item and a group title row.
    /// </summary>
    public partial Thickness ItemContentMargin { get; set; }

    /// <summary>
    /// Padding inside an item and a group title row.
    /// </summary>
    public partial Thickness ItemContentPadding { get; set; }

    /// <summary>
    /// Margin around the icon and the label of an item.
    /// </summary>
    public partial Thickness ItemMargin { get; set; }

    /// <summary>
    /// Size of the icon preceding the item label.
    /// </summary>
    public partial double ItemIconSize { get; set; }

    /// <summary>
    /// Width and height of the arrow of an item that has child items.
    /// </summary>
    public partial double MenuArrowSize { get; set; }

    /// <summary>
    /// Foreground of an enabled item at rest in the light style.
    /// </summary>
    public partial Color ItemColor { get; set; }

    /// <summary>
    /// Foreground of an item under the pointer in the light style. Pairs with <see cref="ItemHoverBg" />.
    /// </summary>
    public partial Color ItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of the selected item in the light style. Pairs with <see cref="ItemSelectedBg" />.
    /// </summary>
    public partial Color ItemSelectedColor { get; set; }

    /// <summary>
    /// Foreground of an ancestor of the selected item in the light style.
    /// </summary>
    public partial Color ItemSelectedPathColor { get; set; }

    /// <summary>
    /// Foreground of a disabled item in the light style.
    /// </summary>
    public partial Color ItemDisabledColor { get; set; }

    /// <summary>
    /// Fill of an item under the pointer in the light style. Pairs with <see cref="ItemHoverColor" />.
    /// </summary>
    public partial Color ItemHoverBg { get; set; }

    /// <summary>
    /// Fill of an unselected item while it is the highlighted item of keyboard navigation in the light style.
    /// </summary>
    [ReservedToken("The menu family shows no look for its keyboard highlight; the navigation flyout follows it and " +
                   "keys its fill on the pointer only. The keyboard highlight reads this fill once menus show one.")]
    public partial Color ItemActiveBg { get; set; }

    /// <summary>
    /// Fill of the selected item in the light style. Pairs with <see cref="ItemSelectedColor" />.
    /// </summary>
    public partial Color ItemSelectedBg { get; set; }

    /// <summary>
    /// Fill of an unselected item while the pointer is held down in the light style.
    /// </summary>
    public partial Color ItemPressedBg { get; set; }

    /// <summary>
    /// Foreground of a danger item at rest in the light style.
    /// </summary>
    public partial Color DangerItemColor { get; set; }

    /// <summary>
    /// Foreground of an unselected danger item under the pointer in the light style.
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
    /// Foreground of a group title in the light style.
    /// </summary>
    public partial Color GroupTitleColor { get; set; }

    /// <summary>
    /// Height of the row containing a group title.
    /// </summary>
    public partial double GroupTitleLineHeight { get; set; }

    /// <summary>
    /// Font size of a group title.
    /// </summary>
    public partial double GroupTitleFontSize { get; set; }

    // Dark
    /// <summary>
    /// Foreground of an enabled item at rest in the dark style. Pairs with <see cref="DarkItemBg" />.
    /// </summary>
    public partial Color DarkItemColor { get; set; }

    /// <summary>
    /// Foreground of an item under the pointer in the dark style. Pairs with <see cref="DarkItemHoverBg" />.
    /// </summary>
    public partial Color DarkItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of the selected item in the dark style. Pairs with <see cref="DarkItemSelectedBg" />.
    /// </summary>
    public partial Color DarkItemSelectedColor { get; set; }

    /// <summary>
    /// Foreground of an ancestor of the selected item in the dark style.
    /// </summary>
    public partial Color DarkItemSelectedPathColor { get; set; }

    /// <summary>
    /// Foreground of a disabled item in the dark style. Pairs with <see cref="DarkItemBg" />.
    /// </summary>
    public partial Color DarkItemDisabledColor { get; set; }

    /// <summary>
    /// Fill of an item at rest in the dark style. Pairs with <see cref="DarkItemColor" />.
    /// </summary>
    public partial Color DarkItemBg { get; set; }

    /// <summary>
    /// Fill of an item under the pointer or highlighted by keyboard navigation in the dark style. Pairs with
    /// <see cref="DarkItemHoverColor" />.
    /// </summary>
    public partial Color DarkItemHoverBg { get; set; }

    /// <summary>
    /// Fill of the selected item in the dark style. Pairs with <see cref="DarkItemSelectedColor" />.
    /// </summary>
    public partial Color DarkItemSelectedBg { get; set; }

    /// <summary>
    /// Fill of an unselected item while the pointer is held down in the dark style.
    /// </summary>
    public partial Color DarkItemPressedBg { get; set; }

    /// <summary>
    /// Foreground of a danger item at rest in the dark style.
    /// </summary>
    public partial Color DarkDangerItemColor { get; set; }

    /// <summary>
    /// Foreground of an unselected danger item under the pointer in the dark style.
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

    /// <summary>
    /// Fill of a selected danger item in the dark style. Pairs with <see cref="DarkDangerItemSelectedColor" />.
    /// </summary>
    public partial Color DarkDangerItemSelectedBg { get; set; }

    /// <summary>
    /// Foreground of a group title in the dark style.
    /// </summary>
    public partial Color DarkGroupTitleColor { get; set; }
}
