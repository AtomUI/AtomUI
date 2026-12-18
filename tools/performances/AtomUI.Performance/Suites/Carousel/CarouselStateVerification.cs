using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using AtomCarousel = AtomUI.Desktop.Controls.Carousel;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunCarouselStateVerification()
    {
        var failures = new List<string>();
        VerifyCarouselDefaultState(failures);
        VerifyCarouselNavButtonLifecycle(failures);
        VerifyCarouselPaginationLifecycle(failures);
        VerifyCarouselProgressLifecycle(failures);
        VerifyCarouselPageTransitionLifecycle(failures);
        VerifyCarouselTimerLifecycle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Carousel state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Carousel state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyCarouselDefaultState(ICollection<string> failures)
    {
        var carousel = CreateCarousel();
        using var _ = RealizeControl(carousel);

        Expect(carousel.GetVisualDescendants().OfType<CarouselNavButton>().All(button => !button.IsEffectivelyVisible),
            "Default navigation buttons must not participate in hit testing.", failures);
        Expect(CountVisualByTypeName(carousel, "CarouselPagination") == 1 &&
               CountVisualByTypeName(carousel, "CarouselPageIndicator") == carousel.ItemCount,
            "Each page needs a single indicator.", failures);
        Expect(carousel.GetVisualDescendants().OfType<CarouselPageIndicator>().All(dot => !dot.Classes.Contains(":progress")),
            "Default pagination must have no active progress animations.", failures);
        Expect(carousel.PageTransitionOverride is null && GetBuiltInTransition(carousel) is null,
            "Initial layout must not create a transition.", failures);
        Expect(GetTimer(carousel) is null, "Default Carousel should not create an autoplay timer.", failures);
    }

    private static void VerifyCarouselNavButtonLifecycle(ICollection<string> failures)
    {
        var carousel = CreateCarousel();
        using var realized = RealizeControl(carousel);

        carousel.SetCurrentValue(AtomCarousel.IsShowNavButtonsProperty, true);
        RefreshLayout(realized.Window);
        var firstPrevious = FindVisualByName<Control>(carousel, "PART_PreviousButton");
        var firstNext     = FindVisualByName<Control>(carousel, "PART_NextButton");
        Expect(firstPrevious != null && firstNext != null,
            "Carousel should create both nav buttons when IsShowNavButtons becomes true.",
            failures);
        Expect(CountVisualByTypeName(carousel, "CarouselNavButton") == 2,
            "Carousel should create exactly two nav buttons.",
            failures);
        Expect(firstNext is CarouselNavButton { IconBrush: ISolidColorBrush nextIconBrush } &&
               nextIconBrush.Color == Avalonia.Media.Colors.White,
            "Carousel nav button should keep the Carousel white icon brush.",
            failures);
        Expect(firstNext is CarouselNavButton nextButton &&
               Math.Abs(nextButton.Opacity - 0.2) < 0.001,
            "Carousel nav button should keep the Carousel default opacity.",
            failures);

        if (firstNext is CarouselNavButton navButton)
        {
            navButton.SetCurrentValue(IconButton.IsMotionEnabledProperty, false);
            RefreshLayout(realized.Window);
            MoveMouseToControl(realized.Window, navButton);
            RefreshLayout(realized.Window);
            Expect(navButton.IsPointerOver,
                "Carousel nav button verification should exercise the real pointerover state.",
                failures);
            Expect(navButton.IconBrush is ISolidColorBrush hoverIconBrush &&
                   hoverIconBrush.Color == Avalonia.Media.Colors.White,
                "Carousel nav button should keep the Carousel white icon brush while pointerover.",
                failures);
            Expect(Math.Abs(navButton.Opacity - 1.0) < 0.001,
                "Carousel nav button should keep the Carousel hover opacity while pointerover.",
                failures);

            var navButtonPoint = GetControlCenterPoint(realized.Window, navButton);
            if (navButtonPoint.HasValue)
            {
                realized.Window.MouseDown(navButtonPoint.Value, MouseButton.Left);
                RefreshLayout(realized.Window);
                Expect(navButton.Classes.Contains(":pressed"),
                    "Carousel nav button verification should exercise the real pressed state.",
                    failures);
                Expect(navButton.IconBrush is ISolidColorBrush pressedIconBrush &&
                       pressedIconBrush.Color == Avalonia.Media.Colors.White,
                    "Carousel nav button should keep the Carousel white icon brush while pressed.",
                    failures);
                realized.Window.MouseUp(navButtonPoint.Value, MouseButton.Left);
                RefreshLayout(realized.Window);
            }
            else
            {
                failures.Add("Carousel nav button should translate to a window point for pressed verification.");
            }
        }

        carousel.SetCurrentValue(AtomCarousel.IsShowNavButtonsProperty, false);
        RefreshLayout(realized.Window);
        Expect(firstPrevious?.IsEffectivelyVisible == false && firstNext?.IsEffectivelyVisible == false,
            "Both buttons should be hidden when navigation is disabled.", failures);
        carousel.SetCurrentValue(AtomCarousel.IsShowNavButtonsProperty, true);
        RefreshLayout(realized.Window);
        Expect(firstPrevious?.IsEffectivelyVisible == true && firstNext?.IsEffectivelyVisible == true &&
               carousel.SelectedIndex == 1, "One navigation click should move exactly one page.", failures);
    }

    private static void VerifyCarouselPaginationLifecycle(ICollection<string> failures)
    {
        var carousel = CreateCarousel();
        using var realized = RealizeControl(carousel);
        var first = carousel.GetVisualDescendants().OfType<CarouselPageIndicator>().First();
        carousel.PaginationPosition = CarouselPaginationPosition.Left;
        RefreshLayout(realized.Window);
        var transform = FindVisualByName<LayoutTransformControl>(carousel, "PART_PaginationHost");
        Expect(transform?.LayoutTransform is not null && CountVisualByTypeName(carousel, "CarouselPagination") == 1,
            "Vertical pagination should rotate one strip.", failures);
        carousel.PaginationPosition = CarouselPaginationPosition.Bottom;
        RefreshLayout(realized.Window);
        Expect(transform?.LayoutTransform is null && first.IsEffectivelyVisible,
            "Bottom pagination should restore horizontal layout.", failures);
        carousel.IsShowPagination = false;
        RefreshLayout(realized.Window);
        Expect(first.GetVisualParent() is null && CountVisualByTypeName(carousel, "CarouselPageIndicator") == 0,
            "Hiding pagination must release its indicators.", failures);
        carousel.IsShowPagination = true;
        RefreshLayout(realized.Window);
        Expect(CountVisualByTypeName(carousel, "CarouselPageIndicator") == carousel.ItemCount,
            "Restored pagination should match the current page count.", failures);
    }

    private static void VerifyCarouselProgressLifecycle(ICollection<string> failures)
    {
        var carousel = CreateCarousel(isAutoPlay: true);
        using var realized = RealizeControl(carousel);
        var indicators = carousel.GetVisualDescendants().OfType<CarouselPageIndicator>().ToArray();
        Expect(indicators.All(dot => !dot.Classes.Contains(":progress")), "Progress is opt-in.", failures);
        carousel.IsShowTransitionProgress = true;
        RefreshLayout(realized.Window);
        var current = indicators[carousel.SelectedIndex];
        var progress = FindVisualByName<Border>(current, "Progress");
        Expect(indicators.Count(dot => dot.Classes.Contains(":progress")) == 1 && current.Classes.Contains(":progress") &&
               progress?.IsEffectivelyVisible == true, "Only the current page should animate progress.", failures);
        MoveMouseToControl(realized.Window, current);
        RefreshLayout(realized.Window);
        Expect(current.IsPointerOver && progress is { IsVisible: true, Opacity: 0 }, "Hover should hide the progress bar.", failures);
        MoveMouseToControl(realized.Window, carousel);
        RefreshLayout(realized.Window);
        Expect(progress is { IsVisible: true, Opacity: 1 }, "Leaving the indicator should restore progress.", failures);
        carousel.Next();
        RefreshLayout(realized.Window);
        Expect(!current.Classes.Contains(":progress") && indicators[carousel.SelectedIndex].Classes.Contains(":progress"),
            "Progress should follow navigation.", failures);
        carousel.IsShowTransitionProgress = false;
        RefreshLayout(realized.Window);
        Expect(indicators.All(dot => !dot.Classes.Contains(":progress")), "Disabling progress should cancel its animation.", failures);
    }

    private static void VerifyCarouselPageTransitionLifecycle(ICollection<string> failures)
    {
        var carousel = CreateCarousel();
        using var realized = RealizeControl(carousel);
        carousel.Next();
        RefreshLayout(realized.Window);
        Expect(carousel.PageTransitionOverride is null && GetBuiltInTransition(carousel) is not null,
            "The built-in transition should leave the custom transition property alone.", failures);
        carousel.IsMotionEnabled = false;
        RefreshLayout(realized.Window);
        Expect(GetBuiltInTransition(carousel) is null && carousel.ItemsPanelRoot?.Children.Count == 1,
            "Disabling motion should retire the outgoing page and its transition.", failures);
    }

    private static void VerifyCarouselTimerLifecycle(ICollection<string> failures)
    {
        var carousel = CreateCarousel(isInfinite: false);
        using var realized = RealizeControl(carousel);
        carousel.IsAutoPlay = true;
        RefreshLayout(realized.Window);
        Expect(GetTimer(carousel)?.IsEnabled == true, "Autoplay should start while attached.", failures);
        carousel.SelectedIndex = carousel.ItemCount - 1;
        Expect(GetTimer(carousel)?.IsEnabled == false, "Finite playback should stop on its last page.", failures);
        carousel.Previous();
        Expect(GetTimer(carousel)?.IsEnabled == true, "Leaving the last page should restart playback.", failures);
        carousel.IsAutoPlay = false;
        Expect(GetTimer(carousel) is null, "Disabling playback should release the timer.", failures);
    }

    private static Avalonia.Threading.DispatcherTimer? GetTimer(AtomCarousel carousel) =>
        GetPrivateField(carousel, "AtomUI.Controls.Commons.AbstractCarousel", "_autoPlayTimer") as Avalonia.Threading.DispatcherTimer;

    private static object? GetBuiltInTransition(AtomCarousel carousel) =>
        GetPrivateField(carousel, "AtomUI.Desktop.Controls.Carousel", "_builtInTransition");

    private static void MoveMouseToControl(Avalonia.Controls.Window window, Control control)
    {
        var point = GetControlCenterPoint(window, control);
        if (point.HasValue)
        {
            window.MouseMove(point.Value);
        }
    }

    private static Avalonia.Point? GetControlCenterPoint(Avalonia.Controls.Window window, Control control)
    {
        return control.TranslatePoint(
            new Avalonia.Point(control.Bounds.Width / 2, control.Bounds.Height / 2),
            window);
    }
}
