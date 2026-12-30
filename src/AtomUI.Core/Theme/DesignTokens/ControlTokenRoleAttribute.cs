#if ATOMUI_AGENT_DOCS
namespace AtomUI.Theme.DesignTokens;

/// <summary>
/// Identifies the use of one public Own Token on the declaring control. A concrete token set can
/// describe an inherited member without imposing its part or states on sibling controls.
/// </summary>
/// <param name="token">
/// Name of the token property in this set.
/// </param>
/// <param name="role">
/// Stable visual role within the control, part and state.
/// </param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class ControlTokenRoleAttribute(string token, string role) : Attribute
{
    /// <summary>
    /// Gets the name of the token property.
    /// </summary>
    public string Token { get; } = token;

    /// <summary>
    /// Gets the visual role of the value.
    /// </summary>
    public string Role { get; } = role;

    /// <summary>
    /// Gets or sets the public semantic part name. Omit this for a control-wide role.
    /// </summary>
    public string? Part { get; set; }

    /// <summary>
    /// Gets or sets the state or condition in which the value applies.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the exact AXAML property of the semantic part for this condition.
    /// </summary>
    public string? Setter { get; set; }

    /// <summary>
    /// Gets or sets a second public property on the same part that consumes this exact value,
    /// for example the second dimension of a square icon.
    /// </summary>
    public string? PairedSetter { get; set; }

    /// <summary>
    /// Gets or sets the selector predicates evaluated on the control owning the part.
    /// </summary>
    public string? OwnerCondition { get; set; }

    /// <summary>
    /// Gets or sets the selector predicates evaluated on each matching part instance.
    /// </summary>
    public string? PartCondition { get; set; }

    /// <summary>
    /// Gets or sets a member of the enum accepted by the semantic style's State initializer.
    /// The declaring style owns the selector, including any internal state used by the template.
    /// </summary>
    public object? StyleState { get; set; }

    /// <summary>
    /// Gets or sets the Boolean Own Token that must be true for this role to be active in the baseline.
    /// </summary>
    public string? WhenTrue { get; set; }

    /// <summary>
    /// Gets or sets the Boolean Own Token that must be false for this role to be active in the baseline.
    /// </summary>
    public string? WhenFalse { get; set; }

    /// <summary>
    /// Gets or sets the unit of the declared value without converting it.
    /// </summary>
    public string? Unit { get; set; }
}
#endif
