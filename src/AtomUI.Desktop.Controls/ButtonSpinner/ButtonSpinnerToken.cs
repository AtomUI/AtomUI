using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the <see cref="ButtonSpinner" /> control: the spinner button tokens of
/// <see cref="AbstractButtonSpinnerToken" /> plus the reserved <see cref="ControlWidth" />.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(HandleIconColor), DesignRoles.GlyphForeground, Part = DesignParts.IncreaseButton, State = DesignStates.Rest,
    Setter = DesignSetters.IconBrush, PartCondition = DesignConditions.HandleRest)]
[ControlTokenRole(nameof(HandleHoverColor), DesignRoles.GlyphForeground, Part = DesignParts.IncreaseButton, State = DesignStates.Hover,
    Setter = DesignSetters.IconBrush, PartCondition = DesignConditions.HandleHover)]
[ControlTokenRole(nameof(HandlePressedColor), DesignRoles.GlyphForeground, Part = DesignParts.IncreaseButton, State = DesignStates.Pressed,
    Setter = DesignSetters.IconBrush, PartCondition = DesignConditions.HandlePressed)]
[ControlTokenRole(nameof(HandleHoverBg), DesignRoles.HandleBackground, Part = DesignParts.IncreaseButton, State = DesignStates.Hover,
    Setter = DesignSetters.Background, PartCondition = DesignConditions.HandleHover)]
[ControlTokenRole(nameof(HandleActiveBg), DesignRoles.HandleBackground, Part = DesignParts.IncreaseButton, State = DesignStates.Pressed,
    Setter = DesignSetters.Background, PartCondition = DesignConditions.HandlePressed)]
[ControlTokenRole(nameof(HandleIconSize), DesignRoles.GlyphSize, Part = DesignParts.IncreaseButton, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(HandleIconColor), DesignRoles.GlyphForeground, Part = DesignParts.DecreaseButton, State = DesignStates.Rest,
    Setter = DesignSetters.IconBrush, PartCondition = DesignConditions.HandleRest)]
[ControlTokenRole(nameof(HandleHoverColor), DesignRoles.GlyphForeground, Part = DesignParts.DecreaseButton, State = DesignStates.Hover,
    Setter = DesignSetters.IconBrush, PartCondition = DesignConditions.HandleHover)]
[ControlTokenRole(nameof(HandlePressedColor), DesignRoles.GlyphForeground, Part = DesignParts.DecreaseButton, State = DesignStates.Pressed,
    Setter = DesignSetters.IconBrush, PartCondition = DesignConditions.HandlePressed)]
[ControlTokenRole(nameof(HandleHoverBg), DesignRoles.HandleBackground, Part = DesignParts.DecreaseButton, State = DesignStates.Hover,
    Setter = DesignSetters.Background, PartCondition = DesignConditions.HandleHover)]
[ControlTokenRole(nameof(HandleActiveBg), DesignRoles.HandleBackground, Part = DesignParts.DecreaseButton, State = DesignStates.Pressed,
    Setter = DesignSetters.Background, PartCondition = DesignConditions.HandlePressed)]
[ControlTokenRole(nameof(HandleIconSize), DesignRoles.GlyphSize, Part = DesignParts.DecreaseButton, Unit = DesignUnits.Dip)]
#endif
public sealed partial class ButtonSpinnerToken : AbstractButtonSpinnerToken
{
    /// <summary>
    /// Reserved default width of the button spinner. It is not applied: the control takes the width of its
    /// content or of its host layout.
    /// </summary>
    [ReservedToken("No default control width is applied; the input sizes to content or host layout.")]
    public partial double ControlWidth { get; set; }
}
