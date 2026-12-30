using AtomUI.Theme.DesignTokens;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the standard button. It inherits the layers shared with other standard buttons from
/// <see cref="AbstractStandardButtonToken" /> and adds the stroke that separates adjacent buttons in a button
/// group. Each design language fills the values in its own <c>ButtonTokenRule</c>.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(DefaultBg), DesignRoles.DefaultOutlinedBackground, State = DesignStates.Rest)]
[ControlTokenRole(nameof(DefaultBorderColor), DesignRoles.DefaultOutlinedBorder, State = DesignStates.Rest)]
[ControlTokenRole(nameof(DefaultColor), DesignRoles.DefaultOutlinedForeground, Part = DesignParts.Content, State = DesignStates.Rest)]
[ControlTokenRole(nameof(PrimaryColor), DesignRoles.PrimarySolidForeground, Part = DesignParts.Content, State = DesignStates.Rest)]
[ControlTokenRole(nameof(DefaultHoverBg), DesignRoles.DefaultOutlinedBackground, State = DesignStates.Hover)]
[ControlTokenRole(nameof(DefaultHoverBorderColor), DesignRoles.DefaultOutlinedBorder, State = DesignStates.Hover)]
[ControlTokenRole(nameof(DefaultHoverColor), DesignRoles.DefaultOutlinedForeground, Part = DesignParts.Content, State = DesignStates.Hover)]
[ControlTokenRole(nameof(PrimaryHoverColor), DesignRoles.PrimarySolidForeground, Part = DesignParts.Content, State = DesignStates.Hover)]
[ControlTokenRole(nameof(DefaultActiveBg), DesignRoles.DefaultOutlinedBackground, State = DesignStates.Pressed,
    WhenFalse = nameof(PressMoves))]
[ControlTokenRole(nameof(DefaultActiveBorderColor), DesignRoles.DefaultOutlinedBorder, State = DesignStates.Pressed,
    WhenFalse = nameof(PressMoves))]
[ControlTokenRole(nameof(DefaultActiveColor), DesignRoles.DefaultOutlinedForeground, Part = DesignParts.Content,
    State = DesignStates.Pressed, WhenFalse = nameof(PressMoves))]
[ControlTokenRole(nameof(PrimaryActiveColor), DesignRoles.PrimarySolidForeground, Part = DesignParts.Content,
    State = DesignStates.Pressed, WhenFalse = nameof(PressMoves))]
[ControlTokenRole(nameof(PressMoves), DesignRoles.ButtonPressMoves, State = DesignStates.Pressed, WhenTrue = nameof(PressMoves))]
[ControlTokenRole(nameof(DefaultBorderColorDisabled), DesignRoles.DefaultOutlinedBorder, State = DesignStates.Disabled,
    WhenFalse = nameof(DisabledByOpacity))]
[ControlTokenRole(nameof(DisabledOpacity), DesignRoles.ButtonOpacity, State = DesignStates.Disabled,
    WhenTrue = nameof(DisabledByOpacity), Unit = DesignUnits.Ratio)]
[ControlTokenRole(nameof(ContentFontSize), DesignRoles.TextFontSize, Part = DesignParts.Content, State = DesignStates.SizeTypeMiddle, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(ContentFontSizeSM), DesignRoles.TextFontSize, Part = DesignParts.Content, State = DesignStates.SizeTypeSmall, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(ContentFontSizeLG), DesignRoles.TextFontSize, Part = DesignParts.Content, State = DesignStates.SizeTypeLarge, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(OnlyIconSize), DesignRoles.IconOnlyLoadingSize, Part = DesignParts.Icon, State = DesignStates.SizeTypeMiddle, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(OnlyIconSizeSM), DesignRoles.IconOnlyLoadingSize, Part = DesignParts.Icon, State = DesignStates.SizeTypeSmall, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(OnlyIconSizeLG), DesignRoles.IconOnlyLoadingSize, Part = DesignParts.Icon, State = DesignStates.SizeTypeLarge, Unit = DesignUnits.Dip)]
#endif
public sealed partial class ButtonToken : AbstractStandardButtonToken
{

    /// <summary>
    /// Stroke separating adjacent buttons in a button group.
    /// </summary>
    [ReservedToken("Compact-space primary buttons do not draw a group separator yet.")]
    public partial Color GroupBorderColor { get; set; }
}
