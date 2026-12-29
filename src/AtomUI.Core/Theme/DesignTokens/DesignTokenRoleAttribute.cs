#if ATOMUI_AGENT_DOCS
namespace AtomUI.Theme.DesignTokens;

/// <summary>
/// Associates a public token with a visual role independently of the value assigned by a design language.
/// </summary>
/// <param name="section">
/// The design section containing this role, such as <c>colors</c> or <c>layout</c>.
/// </param>
/// <param name="role">
/// The stable role of the token within its owner and state.
/// </param>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = false)]
public sealed class DesignTokenRoleAttribute(string section, string role) : Attribute
{
    /// <summary>
    /// Gets the design section that contains the role.
    /// </summary>
    public string Section { get; } = section;

    /// <summary>
    /// Gets the visual role, independent of the current palette or style.
    /// </summary>
    public string Role { get; } = role;

    /// <summary>
    /// Gets or sets the state in which the role applies. Omit it for an unconditional role.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the unit of the declared value, when known. The unit does not convert the value.
    /// </summary>
    public string? Unit { get; set; }
}
#endif
