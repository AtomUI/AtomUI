namespace AtomUI.Theme.DesignTokens;

[GlobalDesignToken]
public partial class DesignToken
{
    /// <summary>
    /// The height of controls at the extra small size. By default it is half of <see cref="ControlHeight" />.
    /// </summary>
    [DesignTokenKind(DesignTokenKind.Map)]
#if ATOMUI_AGENT_DOCS
    [DesignTokenRole(DesignSections.Layout, DesignRoles.ControlHeightExtraSmall, Unit = DesignUnits.Dip)]
#endif
    public partial double ControlHeightXS { get; set; }

    /// <summary>
    /// The height of controls at the small size. By default it is three quarters of <see cref="ControlHeight" />.
    /// </summary>
    [DesignTokenKind(DesignTokenKind.Map)]
#if ATOMUI_AGENT_DOCS
    [DesignTokenRole(DesignSections.Layout, DesignRoles.ControlHeightSmall, Unit = DesignUnits.Dip)]
#endif
    public partial double ControlHeightSM { get; set; }

    /// <summary>
    /// The height of controls at the large size. By default it is one and a quarter times
    /// <see cref="ControlHeight" />.
    /// </summary>
    [DesignTokenKind(DesignTokenKind.Map)]
#if ATOMUI_AGENT_DOCS
    [DesignTokenRole(DesignSections.Layout, DesignRoles.ControlHeightLarge, Unit = DesignUnits.Dip)]
#endif
    public partial double ControlHeightLG { get; set; }
}