using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Media;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="SplitButtonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SplitButtonTokenRule : IControlTokenRule<AntDesignToken, SplitButtonToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<SplitButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.InsetSeparator = false;
        token.GutterToFlyout = global.UniformlyMarginXXS;

        // Keep the compact divider and trigger hover on the same shade. The
        // shared label ramp can otherwise make the two solid fills nearly identical.
        var primary = target.FromGlobal(nameof(global.ColorPrimaryHover), global.ColorPrimaryHover);
        var danger  = target.FromGlobal(nameof(global.ColorErrorHover), global.ColorErrorHover);
        if (!primary.IsFixed)
        {
            global.ColorPrimaryHover = ColorContrast.FitForeground(primary.Color, global.ColorPrimary, minimum: 1.37);
        }
        if (!danger.IsFixed)
        {
            global.ColorErrorHover = ColorContrast.FitForeground(danger.Color, global.ColorError, minimum: 1.37);
        }

        token.SolidSeparatorColor  = global.ColorPrimaryHover;
        token.DangerSeparatorColor = global.ColorErrorHover;
    }
}
