using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.Resources;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;
using AtomSpin = AtomUI.Desktop.Controls.Spin;
using AtomTextBlock = AtomUI.Desktop.Controls.TextBlock;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunSpinStateVerification()
    {
        var failures = new List<string>();
        VerifySpinMaskLifecycle(failures);
        VerifySpinIndicatorAnimationLifecycle(failures);
        VerifySpinIndicatorBuiltInDotColor(failures);
        VerifySpinCustomIndicatorSizeSync(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Spin state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Spin state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifySpinMaskLifecycle(ICollection<string> failures)
    {
        var spin = CreateContentSpin(isSpinning: false, isTipVisible: true);
        using var realized = RealizeControl(spin);
        var mask = FindVisualByName<Panel>(spin, "MaskLayout");
        var indicator = FindVisualByName<SpinIndicator>(spin, "Indicator");
        var tip = FindVisualByName<AtomTextBlock>(spin, "Tip");
        if (mask is null || indicator is null || tip is null)
        {
            failures.Add("Spin must keep the mask, indicator and tip in its template while idle.");
            return;
        }

        Expect(!mask.IsVisible && !indicator.IsVisible, "Idle Spin should hide the mask and indicator.", failures);
        spin.IsSpinning = true;
        RefreshLayout(realized.Window);
        Expect(mask.IsEffectivelyVisible && indicator.IsEffectivelyVisible && tip.IsEffectivelyVisible,
            "Starting Spin should show the mask, indicator and enabled tip.", failures);
        Expect(indicator.HorizontalAlignment == HorizontalAlignment.Center,
            "The embedded indicator should be centered.", failures);

        spin.SizeType = CustomizableSizeType.Large;
        spin.Tip = "Still loading...";
        spin.IsTipVisible = false;
        spin.CustomIndicator = new LoadingOutlined();
        RefreshLayout(realized.Window);
        Expect(indicator.SizeType == spin.SizeType && ReferenceEquals(indicator.CustomIndicator, spin.CustomIndicator),
            "Spin should forward size and custom content.", failures);
        Expect(tip.Text == spin.Tip && !tip.IsVisible, "Spin should update and hide the tip.", failures);

        spin.IsSpinning = false;
        RefreshLayout(realized.Window);
        Expect(!mask.IsVisible && !indicator.IsVisible, "Stopping Spin should hide the mask and indicator.", failures);
        spin.IsSpinning = true;
        RefreshLayout(realized.Window);
        Expect(indicator.IsEffectivelyVisible && ReferenceEquals(indicator, FindVisualByName<SpinIndicator>(spin, "Indicator")),
            "Restarting Spin should reuse the indicator.", failures);
    }

    private static void VerifySpinIndicatorAnimationLifecycle(ICollection<string> failures)
    {
        var indicator = new SpinIndicator { IsVisible = false };
        var host = new Border { Child = indicator };
        using var realized = RealizeControl(host);
        indicator.IsVisible = true;
        RefreshLayout(realized.Window);
        Expect(indicator.HorizontalAlignment == HorizontalAlignment.Left && indicator.VerticalAlignment == VerticalAlignment.Top,
            "Standalone indicators should be left and top aligned.", failures);
        var panel = FindVisualByName<Control>(indicator, "BuiltInIndicatorLayout");
        if (panel is null || ElementComposition.GetElementVisual(panel) is not { } visual)
        {
            failures.Add("The visible dot panel needs a composition visual.");
            return;
        }

        // Advance the actual window frames. A missing private field says nothing about playback.
        bool IsRotating()
        {
            var angle = visual.RotationAngle;
            return WaitUntil(() =>
            {
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
                return visual.RotationAngle != angle;
            }, "Spin rotation", 1000);
        }

        Expect(IsRotating(), "Showing the indicator should start rotation.", failures);
        indicator.MotionDuration = TimeSpan.Zero;
        RefreshLayout(realized.Window);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
        Expect(visual.RotationAngle == 0, "Zero duration should stop rotation.", failures);
        indicator.MotionDuration = TimeSpan.FromMilliseconds(1234);
        RefreshLayout(realized.Window);
        Expect(IsRotating(), "Positive duration should restart rotation.", failures);
        host.IsVisible = false;
        RefreshLayout(realized.Window);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
        Expect(visual.RotationAngle == 0, "Hiding an ancestor should stop rotation.", failures);
        host.IsVisible = true;
        RefreshLayout(realized.Window);
        Expect(IsRotating(), "Showing an ancestor should restart rotation.", failures);
        host.Child = null;
        RefreshLayout(realized.Window);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
        Expect(!panel.IsAttachedToVisualTree() && visual.RotationAngle == 0,
            "Detaching should release the rotating visual and stop queued frames.", failures);
    }

    private static void VerifySpinIndicatorBuiltInDotColor(ICollection<string> failures)
    {
        var indicator = new SpinIndicator();
        using var realized = RealizeControl(indicator);
        var dots = indicator.GetVisualDescendants().OfType<Ellipse>().ToArray();
        Expect(dots.Length == 4 && dots.All(dot => Math.Abs(dot.Opacity - 0.3) < 0.001),
            "The four dots should start at the template opacity.", failures);

        var primary = ControlTokenResourceKey.Global(SpinTokens.Identity, SharedTokenKey.ColorPrimary);
        if (indicator.FindResource(primary) is not IBrush themeBrush)
        {
            failures.Add("Spin ColorPrimary should resolve in the active theme.");
            return;
        }

        void CheckDots(IBrush expected, string source)
        {
            RefreshLayout(realized.Window);
            foreach (var dot in dots)
            {
                ExpectBrush(dot.Fill, expected, source, failures);
            }
        }

        CheckDots(themeBrush, "Spin ColorPrimary");
        indicator.Resources[primary] = Brushes.Crimson;
        CheckDots(Brushes.Crimson, "Scoped ColorPrimary");
        indicator.DotBgBrush = Brushes.Green;
        CheckDots(Brushes.Green, "Explicit DotBgBrush");
        indicator.DotBgBrush = Brushes.Purple;
        CheckDots(Brushes.Purple, "Updated DotBgBrush");
        indicator.ClearValue(SpinIndicator.DotBgBrushProperty);
        CheckDots(Brushes.Crimson, "Cleared DotBgBrush");
        indicator.Resources.Remove(primary);
        CheckDots(themeBrush, "Restored ColorPrimary");
    }

    private static void VerifySpinCustomIndicatorSizeSync(ICollection<string> failures)
    {
        var indicator = new SpinIndicator
        {
            SizeType = CustomizableSizeType.Large,
            CustomIndicatorTemplate = new FuncDataTemplate<object>((_, _) => new Border())
        };
        using var realized = RealizeControl(indicator);
        var panel = FindVisualByName<Control>(indicator, "BuiltInIndicatorLayout");
        var presenter = FindVisualByName<ContentPresenter>(indicator, "PART_CustomIndicatorPresenter");
        if (panel is null || presenter is null)
        {
            failures.Add("The indicator template needs both the dot panel and the custom presenter.");
            return;
        }
        Expect(panel.IsVisible && !presenter.IsVisible, "A template alone should leave the dots visible.", failures);

        var icon = new LoadingOutlined();
        indicator.CustomIndicatorTemplate = null;
        indicator.CustomIndicator = icon;
        RefreshLayout(realized.Window);
        Expect(!panel.IsVisible && presenter.IsVisible && ReferenceEquals(presenter.Child, icon),
            "A custom icon should replace the dots.", failures);
        var large = icon.Bounds.Width;
        indicator.SizeType = CustomizableSizeType.Small;
        RefreshLayout(realized.Window);
        Expect(icon.Bounds.Width < large && Math.Abs(icon.Bounds.Width - indicator.IndicatorSize) <= 1 &&
               icon.Bounds.Height == icon.Bounds.Width && double.IsNaN(icon.Width) && double.IsNaN(icon.Height),
            "An unsized icon should follow the indicator size.", failures);
        icon.Width = 17;
        indicator.SizeType = CustomizableSizeType.Large;
        RefreshLayout(realized.Window);
        Expect(icon.Width == 17 && double.IsNaN(icon.Height) && icon.Bounds.Width == 17 && icon.Bounds.Height == 17 &&
               presenter.Bounds.Width >= large,
            "A single explicit dimension should yield a square icon inside the preset area.", failures);
        indicator.CustomIndicator = null;
        RefreshLayout(realized.Window);
        Expect(panel.IsVisible && !presenter.IsVisible && !icon.IsAttachedToVisualTree(),
            "Clearing custom content should detach the icon and restore the dots.", failures);
    }
}
