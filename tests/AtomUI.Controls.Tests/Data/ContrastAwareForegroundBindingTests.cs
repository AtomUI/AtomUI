using AtomUI.Controls.Data;
using AtomUI.Media;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Shouldly;
using Xunit;

namespace AtomUI.Controls.Tests.Data;

/// <summary>
/// Covers which fill the contrast-aware foreground is fitted to: the fill the part settles on, never a frame of its
/// color transition.
/// </summary>
public class ContrastAwareForegroundBindingTests
{
    private static readonly IBrush s_themeFill = new ImmutableSolidColorBrush(Color.Parse("#1677FF"));
    private static readonly IBrush s_themeLabel = new ImmutableSolidColorBrush(Colors.White);

    /// <summary>
    /// While styles re-apply during a transition, the fill has no base value and shows a transition frame: the theme
    /// label is kept instead of being fitted to that frame.
    /// </summary>
    [AvaloniaFact]
    public void A_Transition_Frame_Without_A_Base_Value_Keeps_The_Theme_Label()
    {
        var part = CreatePart();
        part.SetValue(TemplatedControl.BackgroundProperty, new ImmutableSolidColorBrush(Color.Parse("#4C8DF0")),
            BindingPriority.Animation);

        part.Foreground.ShouldBeSameAs(s_themeLabel);
    }

    /// <summary>
    /// A transition frame over the theme fill keeps the theme label: the base value is the theme's own brush.
    /// </summary>
    [AvaloniaFact]
    public void A_Transition_Frame_Over_The_Theme_Fill_Keeps_The_Theme_Label()
    {
        var part = CreatePart();
        part.SetValue(TemplatedControl.BackgroundProperty, s_themeFill, BindingPriority.Style);
        part.SetValue(TemplatedControl.BackgroundProperty, new ImmutableSolidColorBrush(Color.Parse("#9CC2FA")),
            BindingPriority.Animation);

        part.Foreground.ShouldBeSameAs(s_themeLabel);
    }

    /// <summary>
    /// A fill the application supplies, as a value or written with SetCurrentValue, is still fitted.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_Application_Fill_Is_Fitted(bool currentValue)
    {
        var part = CreatePart();
        var fill = new ImmutableSolidColorBrush(Color.Parse("#1677FF"));
        if (currentValue)
        {
            part.SetCurrentValue(TemplatedControl.BackgroundProperty, fill);
        }
        else
        {
            part.Background = fill;
        }

        var fitted = part.Foreground.ShouldBeOfType<ImmutableSolidColorBrush>();
        fitted.Color.ShouldNotBe(Colors.White);
    }

    private static Part CreatePart()
    {
        var part = new Part
        {
            ThemeFill  = s_themeFill,
            ThemeLabel = s_themeLabel
        };
        part.Bind(TemplatedControl.ForegroundProperty,
            ContrastAwareForegroundBinding.OnInstanceFill(Part.ThemeLabelProperty, TemplatedControl.BackgroundProperty,
                Part.ThemeFillProperty, SurfaceUsage.SolidLabel));
        return part;
    }

    private sealed class Part : TemplatedControl
    {
        public static readonly StyledProperty<IBrush?> ThemeFillProperty =
            AvaloniaProperty.Register<Part, IBrush?>(nameof(ThemeFill));

        public static readonly StyledProperty<IBrush?> ThemeLabelProperty =
            AvaloniaProperty.Register<Part, IBrush?>(nameof(ThemeLabel));

        public IBrush? ThemeFill
        {
            get => GetValue(ThemeFillProperty);
            set => SetValue(ThemeFillProperty, value);
        }

        public IBrush? ThemeLabel
        {
            get => GetValue(ThemeLabelProperty);
            set => SetValue(ThemeLabelProperty, value);
        }
    }
}
