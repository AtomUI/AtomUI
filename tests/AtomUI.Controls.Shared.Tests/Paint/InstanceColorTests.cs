using AtomUI.Controls.Primitives;
using AtomUI.Theme.Derivation;
using Avalonia.Media;
using Shouldly;
using Xunit;

namespace AtomUI.Controls.Shared.Tests.Paint;

/// <summary>
/// Covers how a color a control instance names is read: preset, status or value.
/// </summary>
public class InstanceColorTests
{
    /// <summary>
    /// A preset name is recognized whatever its case and surrounding whitespace.
    /// </summary>
    [Theory]
    [InlineData("green")]
    [InlineData(" Green ")]
    [InlineData("GEEKBLUE")]
    public void A_Preset_Name_Is_Read_Without_Case_Or_Whitespace(string text)
    {
        InstanceColor.TryParse(text, out var color).ShouldBeTrue();
        color.Preset.ShouldNotBeNull();
        color.IsNamed.ShouldBeTrue();
    }

    /// <summary>
    /// A status name and its alias (processing for info, danger for error) read as the same status.
    /// </summary>
    [Theory]
    [InlineData("primary", "Primary")]
    [InlineData("success", "Success")]
    [InlineData("processing", "Info")]
    [InlineData("info", "Info")]
    [InlineData("warning", "Warning")]
    [InlineData("danger", "Error")]
    [InlineData("Error", "Error")]
    public void A_Status_Name_And_Its_Alias_Are_Read(string text, string expected)
    {
        InstanceColor.TryParse(text, out var color).ShouldBeTrue();
        color.Status.ToString().ShouldBe(expected);
    }

    /// <summary>
    /// A name that is both a preset and an Avalonia color name reads as the preset.
    /// </summary>
    [Fact]
    public void A_Preset_Wins_Over_A_Named_Color_Value()
    {
        // "Red" is both an antd preset and an Avalonia named color; the preset carries a scale.
        InstanceColor.TryParse("Red", out var color).ShouldBeTrue();
        color.Preset.ShouldBe(PresetPrimaryColor.Red);
    }

    /// <summary>
    /// Any text Color.TryParse accepts reads as a color value.
    /// </summary>
    [Fact]
    public void A_Color_Value_Is_Read()
    {
        InstanceColor.TryParse("#696FC7", out var color).ShouldBeTrue();
        color.IsNamed.ShouldBeFalse();
        color.Value.ShouldBe(Color.Parse("#696FC7"));
    }

    /// <summary>
    /// Empty or unknown text names no color, so the control keeps its theme default.
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-color")]
    public void An_Unknown_Or_Empty_Text_Is_Rejected(string text)
    {
        InstanceColor.TryParse(text, out _).ShouldBeFalse();
    }

    /// <summary>
    /// A fixed scale, for a brush the application supplies, offers no shades to move to.
    /// </summary>
    [Fact]
    public void A_Fixed_Scale_Has_No_Shades()
    {
        SurfaceScale.Fixed(Colors.Red).Shades.ShouldBeEmpty();
    }
}
