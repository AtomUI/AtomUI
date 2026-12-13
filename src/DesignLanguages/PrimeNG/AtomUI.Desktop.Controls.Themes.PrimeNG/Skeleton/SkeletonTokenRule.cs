using AtomUI.Controls.Themes.PrimeNG;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.PrimeNG;

/// <summary>
/// The PrimeNG view of <see cref="SkeletonToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class SkeletonTokenRule : IControlTokenRule<PrimeNGToken, SkeletonToken>
{
    public void Apply(in TokenEvaluationContext<PrimeNGToken> context, ControlTokenTarget<SkeletonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        // PrimeNG: the control-global overrides (BorderRadiusSM), read by the formulas below (SkeletonTokenCalculator)
        // and by the Skeleton theme (CornerRadius).
        PrimeNGSkeletonTokens.EvaluateGlobal(in context, global);
        SkeletonTokenCalculator.Calculate(in context, global, token);
        token.ParagraphLineHeight            = global.ControlHeight / 2;

        // Ant Design formula kept as is: the skeleton stage (PrimeNGSkeletonTokens) replaces the gradient colors,
        // the block radius and the motion duration (PrimeUIX skeleton); the paragraph and image metrics keep the
        // Ant Design formula.
        token.ParagraphMarginTop             = new Thickness(0, global.UniformlyMarginLG + global.UniformlyMarginXXS, 0, 0);
        token.AvatarMarginRight              = new Thickness(0, 0, global.UniformlyMargin, 0);
        token.ParagraphLineRoundCornerRadius = new CornerRadius(token.ParagraphLineHeight / 2);
        // antd fixes the image placeholder fill to #bfbfbf.
        token.ImageColor                     = Color.FromRgb(0xbf, 0xbf, 0xbf);

        var imageSizeBase = global.ControlHeight * 1.5;
        token.ImageSize                      = imageSizeBase;
        token.ImageContainerSize             = imageSizeBase * 2;
        token.ImageContainerMaxSize          = imageSizeBase * 4;
        // PrimeNG: the preset's control values, over the formulas.
        PrimeNGSkeletonTokens.EvaluateOwn(in context, global, token);
    }
}
