using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of <see cref="MarqueeLabel" />: the gap between successive copies of its scrolling text and
/// its scrolling speed.
/// </summary>
[ControlDesignToken]
public sealed partial class MarqueeLabelToken : AbstractControlDesignToken
{
    
    /// <summary>
    /// Upper bound on the automatic gap between successive copies of the scrolling text, in DIPs.
    /// </summary>
    public partial double MaxAutoRepeatSpacing { get; set; }

    /// <summary>
    /// Default speed in DIPs per second.
    /// </summary>
    public partial double ScrollSpeed { get; set; }
    
}
