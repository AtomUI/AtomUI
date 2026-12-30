using AtomUI.Theme.DesignTokens;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of <see cref="OtpLineEdit" />: the width of a character cell for each size, the gap between
/// adjacent cells and whether adjacent cells share one frame.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(CellWidth), DesignRoles.CellWidth, Part = DesignParts.Cell, State = DesignStates.AutoWidthMiddle, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Width, OwnerCondition = DesignConditions.Middle,
    StyleState = Theme.Styling.OtpLineEditCellState.AutomaticWidth)]
[ControlTokenRole(nameof(CellWidthSM), DesignRoles.CellWidth, Part = DesignParts.Cell, State = DesignStates.AutoWidthSmall, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Width, OwnerCondition = DesignConditions.Small,
    StyleState = Theme.Styling.OtpLineEditCellState.AutomaticWidth)]
[ControlTokenRole(nameof(CellWidthLG), DesignRoles.CellWidth, Part = DesignParts.Cell, State = DesignStates.AutoWidthLarge, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Width, OwnerCondition = DesignConditions.Large,
    StyleState = Theme.Styling.OtpLineEditCellState.AutomaticWidth)]
#endif
public sealed partial class OtpLineEditToken : AbstractControlDesignToken
{

    /// <summary>
    /// Width of a character cell at the standard size.
    /// </summary>
    public partial double CellWidth { get; set; }

    /// <summary>
    /// Width of a character cell at the large size.
    /// </summary>
    public partial double CellWidthLG { get; set; }

    /// <summary>
    /// Width of a character cell at the small size.
    /// </summary>
    public partial double CellWidthSM { get; set; }

    /// <summary>
    /// Gap between adjacent character cells.
    /// </summary>
    public partial double CellGap { get; set; }

    /// <summary>
    /// Joins adjacent cells into one frame when no separator is provided.
    /// </summary>
    public partial bool JoinCells { get; set; }

}
