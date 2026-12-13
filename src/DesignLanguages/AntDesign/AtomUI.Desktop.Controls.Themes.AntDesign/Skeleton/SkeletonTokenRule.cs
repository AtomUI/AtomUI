using AtomUI.Controls.Themes.AntDesign;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// The AntDesign view of <see cref="SkeletonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SkeletonTokenRule : IControlTokenRule<AntDesignToken, SkeletonToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context, ControlTokenTarget<SkeletonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        SkeletonTokenCalculator.Calculate(in context, global, token);
        token.GradientFromColor              = global.ColorFillContent;
        token.GradientToColor                = global.ColorFill;
        token.ParagraphLineHeight            = global.ControlHeight / 2;

        token.ParagraphMarginTop             = new Thickness(0, global.UniformlyMarginLG + global.UniformlyMarginXXS, 0, 0);
        token.AvatarMarginRight              = new Thickness(0, 0, global.UniformlyMargin, 0);
        token.ParagraphLineRoundCornerRadius = new CornerRadius(token.ParagraphLineHeight / 2);
        // antd fixes the image placeholder fill to #bfbfbf.
        token.ImageColor                     = Color.FromRgb(0xbf, 0xbf, 0xbf);

        var imageSizeBase = global.ControlHeight * 1.5;
        token.ImageSize                      = imageSizeBase;
        token.ImageContainerSize             = imageSizeBase * 2;
        token.ImageContainerMaxSize          = imageSizeBase * 4;
    }
}
