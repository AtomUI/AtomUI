using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the suggestion popup of the <see cref="AutoComplete" /> control: the padding and the
/// width limits of the popup, and the height, margin, corner radius and text colors of an option row. The
/// set is inherited unchanged from <see cref="AbstractAutoCompleteToken" />; this class declares no token of
/// its own.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(PopupContentPadding), DesignRoles.PopupPadding, Part = DesignParts.PopupRoot, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(OptionColor), DesignRoles.OptionForeground, Part = DesignParts.PopupListItem, State = DesignStates.Rest,
    Setter = DesignSetters.Foreground, StyleState = Theme.Styling.AutoCompletePopupItemState.Rest)]
[ControlTokenRole(nameof(OptionSelectedColor), DesignRoles.OptionForeground, Part = DesignParts.PopupListItem, State = DesignStates.Selected,
    Setter = DesignSetters.Foreground, StyleState = Theme.Styling.AutoCompletePopupItemState.Selected)]
[ControlTokenRole(nameof(OptionHeight), DesignRoles.OptionMinHeight, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(OptionMargin), DesignRoles.OptionMargin, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(OptionBorderRadius), DesignRoles.OptionRadius, Part = DesignParts.PopupListItem, Unit = DesignUnits.Dip)]
#endif
public sealed partial class AutoCompleteToken : AbstractAutoCompleteToken
{
}
