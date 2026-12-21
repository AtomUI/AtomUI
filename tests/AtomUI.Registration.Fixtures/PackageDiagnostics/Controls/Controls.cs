using AtomUI.Theme.DesignTokens;
using Avalonia.Controls;

namespace Fixture.Controls;

/// <summary>
/// Third-party control whose theme consumes a generated resource key.
/// </summary>
public sealed class Probe : Control
{
}

/// <summary>
/// Exposes one control-specific key alongside the shared keys.
/// </summary>
[ControlDesignToken]
public sealed partial class ProbeToken : AbstractControlDesignToken
{
    /// <summary>
    /// Minimum width read by the control theme through the generated resource key.
    /// </summary>
    public partial double ProbeThickness { get; set; }
}
