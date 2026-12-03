using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using Avalonia.Media;

namespace AtomUI.Theme.Languages;

/// <summary>
/// The token objects a rule can write during control evaluation. <see cref="Own" /> holds the control tokens.
/// Reading <see cref="Global" /> gives this control's value; writing it overrides the value for this control only, and
/// only Map and Alias tokens may be written: a seed write throws.
/// </summary>
public sealed class ControlTokenTarget<TToken>
    where TToken : AbstractControlDesignToken
{
    /// <summary>
    /// Creates the target of one control evaluation.
    /// </summary>
    /// <param name="own">
    /// The control's token object, which the rule writes.
    /// </param>
    /// <param name="global">
    /// The global tokens the control sees; the rule may override Map and Alias tokens in them for this control only.
    /// </param>
    public ControlTokenTarget(TToken own, DesignToken global)
    {
        ArgumentNullException.ThrowIfNull(own);
        ArgumentNullException.ThrowIfNull(global);
        Own    = own;
        Global = global;
    }

    /// <summary>
    /// The control's token object. Explicit control tokens are written and frozen before the rule runs, so
    /// its writes to them are ignored.
    /// </summary>
    public TToken Own { get; }

    /// <summary>
    /// The global tokens as this control sees them. Reading gives this control's value; writing overrides a
    /// Map or Alias token for this control only, and writing a seed throws.
    /// </summary>
    public DesignToken Global { get; }

    /// <summary>
    /// Uses the effective color of an own token as a source, preserving explicit configuration.
    /// </summary>
    public SurfaceColor FromOwn(string name, Color value) => Own.ColorSource(name, value);

    /// <summary>
    /// Uses a control-global color as a source, including overrides inherited from the scope.
    /// </summary>
    public SurfaceColor FromGlobal(string name, Color value) => Global.ColorSource(name, value);

    /// <summary>
    /// The effective palette of this control, including control-local global overrides.
    /// </summary>
    public SurfacePalette SurfacePalette => new(Global.ColorWhite, Global.ColorBlack, Global.ColorBgContainer,
        Global.ColorPrimary, Global.ColorPrimaryHover, Global.ColorPrimaryActive);

    /// <summary>
    /// The published primary fills and their shared foreground for this control.
    /// </summary>
    public SurfaceStateInputs PrimarySurface => new(
        Global.ColorSource(nameof(Global.ColorTextLightSolid), Global.ColorTextLightSolid),
        new SurfaceColor(Global.ColorPrimary, Global.IsFrozenName(nameof(Global.ColorPrimary))),
        Global.ColorSource(nameof(Global.ColorPrimaryHover), Global.ColorPrimaryHover),
        Global.ColorSource(nameof(Global.ColorPrimaryActive), Global.ColorPrimaryActive));
}
