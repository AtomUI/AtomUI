using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the <see cref="TopNav" />: the surface and height of the row, the geometry and colors of the
/// top-level items and their active bar, in the light and the dark style. The flyouts of the items take the tokens
/// of <see cref="NavFlyoutPresenter" />. A design language fills them through its control token rule for TopNav.
/// </summary>
[ControlDesignToken]
public sealed partial class TopNavToken : AbstractControlDesignToken
{
    /// <summary>
    /// Minimum height of the item row. The padding, the border and the bottom divider line of the navigation are
    /// added to it.
    /// </summary>
    public partial double MenuHorizontalHeight { get; set; }

    /// <summary>
    /// Fill of the row in the light style.
    /// </summary>
    public partial Color ItemBg { get; set; }

    /// <summary>
    /// Fill of the row in the dark style.
    /// </summary>
    public partial Color DarkMenuBg { get; set; }

    /// <summary>
    /// Foreground of an enabled item at rest in the light style.
    /// </summary>
    public partial Color ItemColor { get; set; }

    /// <summary>
    /// Foreground of an item under the pointer in the light style, unless it is selected or on the selected path.
    /// Pairs with <see cref="HorizontalItemHoverBg" />.
    /// </summary>
    public partial Color ItemHoverColor { get; set; }

    /// <summary>
    /// Reserved foreground role for a hovered item. The template uses <see cref="ItemHoverColor" /> for that state.
    /// </summary>
    [ReservedToken("antd Menu horizontalItemHoverColor. antd 6.7 declares it but its menu style never reads it: " +
                   "horizontal hover text uses itemHoverColor (ItemHoverColor here), so wiring it would diverge from " +
                   "antd's rendering.")]
    public partial Color HorizontalItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a disabled item in the light style.
    /// </summary>
    public partial Color ItemDisabledColor { get; set; }

    /// <summary>
    /// Foreground of a danger item at rest in the light style.
    /// </summary>
    public partial Color DangerItemColor { get; set; }

    /// <summary>
    /// Foreground of an unselected danger item under the pointer in the light style.
    /// </summary>
    public partial Color DangerItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a selected item, or of the item of an ancestor of the selected node, in the light style. Pairs
    /// with <see cref="HorizontalItemSelectedBg" />.
    /// </summary>
    public partial Color HorizontalItemSelectedColor { get; set; }

    /// <summary>
    /// Fill of a selected item, or of the item of an ancestor of the selected node, in the light style.
    /// </summary>
    public partial Color HorizontalItemSelectedBg { get; set; }

    /// <summary>
    /// Fill of an item under the pointer or with an open flyout in the light style.
    /// </summary>
    public partial Color HorizontalItemHoverBg { get; set; }

    /// <summary>
    /// Color of the active bar of an item that is selected, on the selected path, under the pointer or with an open
    /// flyout, in the light style.
    /// </summary>
    public partial Color HorizontalActiveBarColor { get; set; }

    /// <summary>
    /// Corner radius of an item.
    /// </summary>
    public partial CornerRadius HorizontalItemBorderRadius { get; set; }

    /// <summary>
    /// Margin around the frame of an item, which spaces the items of the row.
    /// </summary>
    public partial Thickness HorizontalItemMargin { get; set; }

    /// <summary>
    /// Line height of the item title, which centers it in the row.
    /// </summary>
    public partial double HorizontalLineHeight { get; set; }

    /// <summary>
    /// Margin around the icon of an item.
    /// </summary>
    public partial Thickness IconMargin { get; set; }

    /// <summary>
    /// Size of the icon of an item.
    /// </summary>
    public partial double ItemIconSize { get; set; }

    /// <summary>
    /// Width of the active bar as a fraction of the item width, from 0 to 1.
    /// </summary>
    public partial double ActiveBarScaleX { get; set; }

    /// <summary>
    /// Height of the active bar along the bottom edge of an item; 0 hides it.
    /// </summary>
    public partial double ActiveBarHeight { get; set; }

    /// <summary>
    /// Foreground of an enabled item at rest in the dark style.
    /// </summary>
    public partial Color DarkItemColor { get; set; }

    /// <summary>
    /// Foreground of an item under the pointer in the dark style, unless it is selected or on the selected path.
    /// </summary>
    public partial Color DarkItemHoverColor { get; set; }

    /// <summary>
    /// Foreground of a selected item, or of the item of an ancestor of the selected node, in the dark style. Pairs
    /// with <see cref="DarkItemSelectedBg" />.
    /// </summary>
    public partial Color DarkItemSelectedColor { get; set; }

    /// <summary>
    /// Fill of a selected item, or of the item of an ancestor of the selected node, in the dark style.
    /// </summary>
    public partial Color DarkItemSelectedBg { get; set; }

    /// <summary>
    /// Foreground of a disabled item in the dark style.
    /// </summary>
    public partial Color DarkItemDisabledColor { get; set; }

    /// <summary>
    /// Foreground of a danger item at rest in the dark style.
    /// </summary>
    public partial Color DarkDangerItemColor { get; set; }

    /// <summary>
    /// Foreground of an unselected danger item under the pointer in the dark style.
    /// </summary>
    public partial Color DarkDangerItemHoverColor { get; set; }
}
