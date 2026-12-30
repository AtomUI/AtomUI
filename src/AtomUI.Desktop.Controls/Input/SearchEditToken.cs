using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the search box: the font size of the text in a small search box.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(InputFontSizeSM), DesignRoles.TextFontSize, Part = DesignParts.Input, State = DesignStates.PresetSmall, Unit = DesignUnits.Dip,
    Setter = DesignSetters.TextFontSize, OwnerCondition = DesignConditions.PresetSmall)]
#endif
public sealed partial class SearchEditToken : AbstractControlDesignToken
{
    /// <summary>
    /// Font size of the text in a small search box.
    /// By default it equals the regular font size, <see cref="DesignToken.FontSize" />, as in Ant Design.
    /// </summary>
    public partial double InputFontSizeSM { get; set; }
}
