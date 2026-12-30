using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Design tokens of the expander: padding, fill and text style of the header, padding and fill of the
/// expanded body, the corner radius of the frame and the spacing around the toggle.
/// </summary>
[ControlDesignToken]
#if ATOMUI_AGENT_DOCS
[ControlTokenRole(nameof(HeaderPaddingSM), DesignRoles.HeaderPadding, Part = DesignParts.Header, State = DesignStates.SizeTypeSmall, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Small + DesignConditions.HeaderPadding)]
[ControlTokenRole(nameof(HeaderPadding), DesignRoles.HeaderPadding, Part = DesignParts.Header, State = DesignStates.SizeTypeMiddle, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Middle + DesignConditions.HeaderPadding)]
[ControlTokenRole(nameof(HeaderPaddingLG), DesignRoles.HeaderPadding, Part = DesignParts.Header, State = DesignStates.SizeTypeLarge, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Large + DesignConditions.HeaderPadding)]
[ControlTokenRole(nameof(ContentPaddingSM), DesignRoles.BodyPadding, Part = DesignParts.Body, State = DesignStates.SizeTypeSmall, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Small + DesignConditions.ContentPadding)]
[ControlTokenRole(nameof(ContentPadding), DesignRoles.BodyPadding, Part = DesignParts.Body, State = DesignStates.SizeTypeMiddle, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Middle + DesignConditions.ContentPadding)]
[ControlTokenRole(nameof(ContentPaddingLG), DesignRoles.BodyPadding, Part = DesignParts.Body, State = DesignStates.SizeTypeLarge, Unit = DesignUnits.Dip,
    Setter = DesignSetters.Padding, OwnerCondition = DesignConditions.Large + DesignConditions.ContentPadding)]
[ControlTokenRole(nameof(HeaderFontWeight), DesignRoles.HeaderFontWeight, Part = DesignParts.Header)]
[ControlTokenRole(nameof(HeaderColor), DesignRoles.TitleForeground, Part = DesignParts.Title)]
#endif
public sealed partial class ExpanderToken : AbstractControlDesignToken
{

    /// <summary>
    /// Padding around the title and affordance in a regular expander header.
    /// </summary>
    public partial Thickness HeaderPadding { get; set; }

    /// <summary>
    /// Padding around the title and affordance in a small expander header.
    /// </summary>
    public partial Thickness HeaderPaddingSM { get; set; }

    /// <summary>
    /// Padding around the title and affordance in a large expander header.
    /// </summary>
    public partial Thickness HeaderPaddingLG { get; set; }

    /// <summary>
    /// Fill of the header area containing the title and toggle.
    /// </summary>
    public partial Color HeaderBg { get; set; }

    /// <summary>
    /// Text color of the header.
    /// </summary>
    public partial Color HeaderColor { get; set; }

    /// <summary>
    /// Font weight of the header text.
    /// </summary>
    public partial FontWeight HeaderFontWeight { get; set; }

    /// <summary>
    /// Padding around the expanded body at regular size.
    /// </summary>
    public partial Thickness ContentPadding { get; set; }

    /// <summary>
    /// Padding around the expanded body at small size.
    /// </summary>
    public partial Thickness ContentPaddingSM { get; set; }

    /// <summary>
    /// Padding around the expanded body at large size.
    /// </summary>
    public partial Thickness ContentPaddingLG { get; set; }

    /// <summary>
    /// Fill of the expanded body behind its content.
    /// </summary>
    public partial Color ContentBg { get; set; }

    #region 内部 Token 定义

    /// <summary>
    /// Corner radius of the expander frame.
    /// </summary>
    public partial CornerRadius ExpanderBorderRadius { get; set; }
    /// <summary>
    /// Horizontal spacing around the toggle when it is placed on the left.
    /// </summary>
    public partial Thickness LeftExpandButtonHMargin { get; set; }
    /// <summary>
    /// Horizontal spacing around the toggle when it is placed on the right.
    /// </summary>
    public partial Thickness RightExpandButtonHMargin { get; set; }
    
    #endregion
}
