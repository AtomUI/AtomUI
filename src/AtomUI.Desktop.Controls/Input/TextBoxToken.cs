using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the text box: the padding inside the box for each size.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(ContentPadding), DesignRoles.TextPadding, State = DesignStates.SizeTypeMiddle, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(ContentPaddingSM), DesignRoles.TextPadding, State = DesignStates.SizeTypeSmall, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(ContentPaddingLG), DesignRoles.TextPadding, State = DesignStates.SizeTypeLarge, Unit = DesignUnits.Dip)]
#endif
public sealed partial class TextBoxToken : AbstractControlDesignToken
{

    /// <summary>
    /// Padding inside the text box at the default size.
    /// </summary>
    public partial Thickness ContentPadding { get; set; }

    /// <summary>
    /// Padding inside a small text box.
    /// </summary>
    public partial Thickness ContentPaddingSM { get; set; }

    /// <summary>
    /// Padding inside a large text box.
    /// </summary>
    public partial Thickness ContentPaddingLG { get; set; }

}
