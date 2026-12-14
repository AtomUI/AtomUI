using AtomUI.Theme.DesignTokens;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the desktop rate: the star colors, the star size per size level and the hover scale.
/// </summary>
[ControlDesignToken]
public sealed partial class RateToken : AbstractControlDesignToken
{
    /// <summary>
    /// Color of selected stars, the leading half of a half-selected star and the current keyboard outline.
    /// </summary>
    public partial Color StarColor { get; set; }

    /// <summary>
    /// Width and height of a star in a regular-size rate.
    /// </summary>
    public partial double StarSize { get; set; }

    /// <summary>
    /// Width and height of a star in a small rate.
    /// </summary>
    public partial double StarSizeSM { get; set; }

    /// <summary>
    /// Width and height of a star in a large rate.
    /// </summary>
    public partial double StarSizeLG { get; set; }

    /// <summary>
    /// Scale of the hovered star and the current keyboard star. A value of one keeps the normal size.
    /// </summary>
    public partial double StarHoverScale { get; set; }

    /// <summary>
    /// Color of unselected stars and the trailing half of a half-selected star.
    /// </summary>
    public partial Color StarBg { get; set; }
}
