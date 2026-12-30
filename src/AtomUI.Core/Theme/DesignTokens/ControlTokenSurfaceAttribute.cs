namespace AtomUI.Theme.DesignTokens;

/// <summary>
/// Identifies the color tokens drawn as a shared foreground and its state fills.
/// </summary>
/// <param name="name">
/// Name of the surface in the control's generated token API.
/// </param>
/// <param name="foreground">
/// Foreground token.
/// </param>
/// <param name="rest">
/// Normal fill token.
/// </param>
/// <param name="hover">
/// Optional hover fill, otherwise the normal fill is used.
/// </param>
/// <param name="pressed">
/// Optional pressed fill, otherwise the hover fill is used.
/// </param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class ControlTokenSurfaceAttribute(string name, string foreground, string rest,
    string? hover = null, string? pressed = null) : Attribute
{
    /// <summary>
    /// The surface's API name.
    /// </summary>
    public string Name { get; } = name;
    /// <summary>
    /// The shared foreground.
    /// </summary>
    public string Foreground { get; } = foreground;
    /// <summary>
    /// The normal fill.
    /// </summary>
    public string Rest { get; } = rest;
    /// <summary>
    /// The independently configurable hover fill, when present.
    /// </summary>
    public string? Hover { get; } = hover;
    /// <summary>
    /// The independently configurable pressed fill, when present.
    /// </summary>
    public string? Pressed { get; } = pressed;

#if ATOMUI_AGENT_DOCS
    /// <summary>
    /// Gets or sets the public semantic part shared by the foreground and all declared fills.
    /// Omit this when the surface does not belong to a single part.
    /// </summary>
    public string? Part { get; set; }

    /// <summary>
    /// Gets or sets the semantic style state for the resting pair.
    /// </summary>
    public object? RestStyleState { get; set; }

    /// <summary>
    /// Gets or sets the public control predicates required for the resting pair.
    /// </summary>
    public string? RestOwnerCondition { get; set; }

    /// <summary>
    /// Gets or sets the resting style state when the label occupies a separate element.
    /// </summary>
    public object? RestForegroundStyleState { get; set; }

    /// <summary>
    /// Gets or sets the resting style state when the fill occupies a separate element.
    /// </summary>
    public object? RestBackgroundStyleState { get; set; }

    /// <summary>
    /// Gets or sets the semantic style state for the hovered pair.
    /// </summary>
    public object? HoverStyleState { get; set; }

    /// <summary>
    /// Gets or sets the public semantic setter for the foreground token.
    /// </summary>
    public string? ForegroundSetter { get; set; }

    /// <summary>
    /// Gets or sets the public semantic setter for the background token.
    /// </summary>
    public string? BackgroundSetter { get; set; }
#endif
}
