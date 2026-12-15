using AtomUI.Media;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;

namespace AtomUI.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="AvatarToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class AvatarTokenRule : IControlTokenRule<AntDesignToken, AvatarToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<AvatarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.ContainerSize = global.ControlHeight;
        token.ContainerSizeLG = global.ControlHeightLG;
        token.ContainerSizeSM = global.ControlHeightSM;
        token.AvatarIconSize = Math.Round((global.FontSizeLG + global.FontSizeXL) / 2);
        token.AvatarIconSizeLG = global.FontSizeHeading3;
        token.AvatarIconSizeSM = global.FontSize;
        token.GroupBorderColor = global.ColorBorderBg;
        token.AvatarBg = global.ColorTextPlaceholder;
        // The label on the theme fill, by the same SolidLabel rule an application fill gets at run time.
        token.AvatarColor = context.SurfaceSolver(SurfaceUsage.SolidLabel).OnFixedFill(global.ColorWhite, token.AvatarBg,
            global.ColorBgContainer, global.ColorWhite, global.ColorBlack);
    }
}
