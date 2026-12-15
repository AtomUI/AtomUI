using AtomUI.Media;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;

namespace AtomUI.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="AvatarToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class AvatarTokenRule : IControlTokenRule<PrimeNGToken, AvatarToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<AvatarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: the control-global overrides, read by the Avatar theme (CornerRadius) and not by the formulas below.
        PrimeNGAvatarTokens.EvaluateGlobal(in context, global);
        token.ContainerSize = global.ControlHeight;
        token.ContainerSizeLG = global.ControlHeightLG;
        token.ContainerSizeSM = global.ControlHeightSM;
        token.AvatarIconSize = Math.Round((global.FontSizeLG + global.FontSizeXL) / 2);
        token.AvatarIconSizeLG = global.FontSizeHeading3;
        token.AvatarIconSizeSM = global.FontSize;
        token.GroupBorderColor = global.ColorBorderBg;
        token.AvatarBg = global.ColorTextPlaceholder;
        token.AvatarColor = global.ColorWhite;
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGAvatarTokens.EvaluateOwn(in context, global, token);
        // The label on the theme fill, by the same SolidLabel rule an application fill gets at run time.
        token.AvatarColor = context.SurfaceSolver(SurfaceUsage.SolidLabel).OnFixedFill(token.AvatarColor, token.AvatarBg,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
    }
}
