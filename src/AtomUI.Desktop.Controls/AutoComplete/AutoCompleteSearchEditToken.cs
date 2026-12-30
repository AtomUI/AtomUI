using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of <see cref="AutoCompleteSearchEdit" />. The class declares no token of its own: every
/// value is the shared one from <see cref="AbstractAutoCompleteToken" />, which styles the suggestion options
/// and the popup.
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
public sealed partial class AutoCompleteSearchEditToken : AbstractAutoCompleteToken
{
}
