using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the desktop check box: the indicator and mark sizes, the content margin and the hover
/// border color.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(IndicatorHoverBorderColor), DesignRoles.UncheckedBorder, Part = DesignParts.Icon, State = DesignStates.Hover,
    Setter = DesignSetters.BorderBrush, OwnerCondition = DesignConditions.UncheckedHover)]
[ControlTokenRole(nameof(IndicatorTristateMarkColor), DesignRoles.MarkForeground, Part = DesignParts.Icon, State = DesignStates.Indeterminate,
    Setter = DesignSetters.TristateMarkBrush, OwnerCondition = DesignConditions.Indeterminate)]
[ControlTokenRole(nameof(CheckIndicatorSize), DesignRoles.IndicatorSize, Part = DesignParts.Icon, Unit = DesignUnits.Dip)]
[ControlTokenRole(nameof(TextMargin), DesignRoles.LabelMargin, Part = DesignParts.Label, Unit = DesignUnits.Dip)]
#endif
public sealed partial class CheckBoxToken : AbstractControlDesignToken
{
    
    /// <summary>
    /// Width and height of the checkbox indicator.
    /// </summary>
    public partial double CheckIndicatorSize { get; set; }
    /// <summary>
    /// Size of the check mark inside a checked checkbox indicator.
    /// </summary>
    public partial double CheckedMarkSize { get; set; }

    /// <summary>
    /// Width of the indeterminate mark in device-independent pixels. Also sets its height when
    /// <see cref="IndicatorTristateMarkHeight" /> is <see langword="null" />.
    /// </summary>
    public partial double IndicatorTristateMarkSize { get; set; }

    /// <summary>
    /// Optional height of the indeterminate mark in device-independent pixels. When
    /// <see langword="null" />, the mark uses <see cref="IndicatorTristateMarkSize" /> for both dimensions.
    /// </summary>
    public partial double? IndicatorTristateMarkHeight { get; set; }

    /// <summary>
    /// Foreground of the enabled indeterminate mark on the indicator's container fill.
    /// </summary>
    public partial Color IndicatorTristateMarkColor { get; set; }
    
    /// <summary>
    /// Margin around the content displayed beside the checkbox indicator.
    /// </summary>
    public partial Thickness TextMargin { get; set; }

    /// <summary>
    /// The border of an unchecked (or indeterminate) indicator under the pointer.
    /// </summary>
    public partial Color IndicatorHoverBorderColor { get; set; }
    
}
