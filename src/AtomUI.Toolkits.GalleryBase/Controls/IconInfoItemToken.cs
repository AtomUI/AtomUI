using AtomUI.Theme.DesignTokens;

namespace AtomUI.Toolkits.GalleryBase.Controls;

/// <summary>
/// Design values for the name displayed with an icon in the Gallery.
/// </summary>
[ControlDesignToken]
public sealed partial class IconInfoItemToken : AbstractControlDesignToken
{
    /// <summary>
    /// Font size of the icon name shown with the icon in an item of the icon gallery.
    /// </summary>
    public partial double IconNameFontSize { get; set; }
}
