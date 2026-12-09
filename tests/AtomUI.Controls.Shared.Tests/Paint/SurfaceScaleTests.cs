using AtomUI.Controls.Primitives;
using AtomUI.Media;
using AtomUI.Theme.Derivation;
using Avalonia.Media;
using Avalonia.Styling;
using Shouldly;
using Xunit;

namespace AtomUI.Controls.Shared.Tests.Paint;

/// <summary>
/// Covers the shades a solid fill may move to: the darker neighbors of step 6, whichever way the palette of the
/// appearance runs.
/// </summary>
public class SurfaceScaleTests
{
    private static readonly PaletteGenerateOption Dark = new() { ThemeVariant = ThemeVariant.Dark };

    /// <summary>
    /// Preset seeds in light and dark palettes.
    /// </summary>
    public static TheoryData<string, bool> Seeds()
    {
        var data = new TheoryData<string, bool>();
        foreach (var seed in new[]
                 {
                     "#f5222d", "#fa541c", "#fa8c16", "#faad14", "#fadb14", "#a0d911", "#52c41a", "#13c2c2",
                     "#1677ff", "#2f54eb", "#722ed1", "#eb2f96", "#2db7f5", "#87d068", "#696fc7"
                 })
        {
            data.Add(seed, false);
            data.Add(seed, true);
        }
        return data;
    }

    /// <summary>
    /// The shades of a scale are the two neighbors of step 6 on its darker side, in light and dark palettes alike.
    /// </summary>
    [Theory]
    [MemberData(nameof(Seeds))]
    public void The_Shades_Are_The_Two_Darker_Neighbors_Of_Step_Six(string seed, bool dark)
    {
        var sequence = PaletteGenerator.GeneratePalette(Color.Parse(seed), dark ? Dark : null);

        var scale = SurfaceScale.FromSequence(sequence, sequence[5]);

        scale.HasShades.ShouldBeTrue();
        scale.NextShade.GetLuminance().ShouldBeLessThan(scale.Base.GetLuminance(), $"{seed} dark={dark}");
        scale.FarShade.GetLuminance().ShouldBeLessThan(scale.NextShade.GetLuminance(), $"{seed} dark={dark}");
        var expected = dark ? new[] { sequence[4], sequence[3] } : new[] { sequence[6], sequence[7] };
        scale.Shades.ShouldBe(expected);
    }

    /// <summary>
    /// In a dark palette a bright solid still finds a darker shade that keeps white ink readable.
    /// </summary>
    [Theory]
    [InlineData("#52c41a")]
    [InlineData("#13c2c2")]
    [InlineData("#fa8c16")]
    public void A_Dark_Palette_Keeps_White_Ink_On_A_Bright_Solid(string seed)
    {
        // The dark palette of antd keeps white on these solids; steps 7 and 8 are lighter there and offered no shade.
        var sequence = PaletteGenerator.GeneratePalette(Color.Parse(seed), Dark);
        var scale = SurfaceScale.FromSequence(sequence, sequence[5]);
        var palette = new SurfacePalette(Colors.White, Colors.Black, Color.Parse("#141414"), scale.Base, scale.Base,
            scale.Base);

        var result = SurfaceSolvers.WhiteFirst(palette, new SurfaceStateInputs(Colors.White, scale.Base), scale.Shades);

        result.Foreground.ShouldBe(Colors.White);
        ColorUtils.Readability(Colors.White, result.Rest).ShouldBeGreaterThanOrEqualTo(ColorContrast.Text);
    }
}
