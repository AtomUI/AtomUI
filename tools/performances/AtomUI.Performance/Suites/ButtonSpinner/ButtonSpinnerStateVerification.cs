using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using IconButton = AtomUI.Desktop.Controls.IconButton;
using Avalonia.VisualTree;
using AtomButtonSpinner = AtomUI.Desktop.Controls.ButtonSpinner;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunButtonSpinnerStateVerification()
    {
        var failures = new List<string>();
        VerifyButtonSpinnerHandleLifecycle(failures);
        VerifyFloatingButtonSpinner(failures);
        VerifyButtonSpinnerOuterAddOnLifecycle(failures);
        VerifyButtonSpinnerBorderTransitions(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("ButtonSpinner state verification passed.");
            return true;
        }

        Console.Error.WriteLine("ButtonSpinner state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyButtonSpinnerHandleLifecycle(ICollection<string> failures)
    {
        var spinner = CreateButtonSpinner(isButtonSpinnerVisible: false);
        spinner.IsMotionEnabled = false;
        spinner.ValidSpinDirection = ValidSpinDirections.Decrease;
        using var realized = RealizeControl(spinner);
        var presenter = FindVisualByName<ContentPresenter>(spinner, "PART_SpinnerHandle");
        var clip = FindVisualByName<Border>(spinner, "SpinnerHandleClip");
        var increase = FindVisualByName<IconButton>(spinner, "PART_IncreaseButton");
        var decrease = FindVisualByName<IconButton>(spinner, "PART_DecreaseButton");
        Expect(presenter is { Opacity: 0 } && clip is { IsHitTestVisible: false, ClipToBounds: true },
            "The hidden handle must be transparent and out of the hit path.", failures);
        Expect(increase is { IsEnabled: false } && decrease is { IsEnabled: true },
            "The first template must reflect the requested directions.", failures);

        spinner.IsButtonSpinnerVisible = true;
        RefreshLayout(realized.Window);
        Expect(presenter is { Opacity: 1, HorizontalAlignment: Avalonia.Layout.HorizontalAlignment.Right } &&
               clip is { IsHitTestVisible: true } && spinner.SpinnerHandleWidth is null &&
               presenter.Bounds.Width > 0 && presenter.Bounds.Width == presenter.Child?.Bounds.Width,
            "The visible handle must occupy the requested width at the right edge.", failures);
        spinner.ButtonSpinnerLocation = AtomUI.Desktop.Controls.ButtonSpinnerLocation.Left;
        spinner.IsSpinEnabled = false;
        RefreshLayout(realized.Window);
        Expect(presenter?.HorizontalAlignment == Avalonia.Layout.HorizontalAlignment.Left &&
               increase is { IsEnabled: false } && decrease is { IsEnabled: false },
            "Changing sides and disabling steps must update the current buttons.", failures);

        spinner.IsButtonSpinnerVisible = false;
        RefreshLayout(realized.Window);
        Expect(presenter?.Opacity == 0 && clip?.IsHitTestVisible == false,
            "Hiding a visible handle must also remove it from hit testing.", failures);
        spinner.IsButtonSpinnerVisible = true;
        spinner.IsSpinEnabled = true;
        RefreshLayout(realized.Window);
        Expect(presenter?.Opacity == 1 && ReferenceEquals(presenter, FindVisualByName<ContentPresenter>(spinner, "PART_SpinnerHandle")) &&
               ReferenceEquals(increase, FindVisualByName<IconButton>(spinner, "PART_IncreaseButton")) &&
               ReferenceEquals(decrease, FindVisualByName<IconButton>(spinner, "PART_DecreaseButton")) &&
               CountVisualsByTypeName(spinner, "IconButton") == 2,
            "Toggling visibility must keep one pair of semantic buttons.", failures);
    }

    private static void VerifyFloatingButtonSpinner(ICollection<string> failures)
    {
        var spinner = CreateButtonSpinner(isButtonSpinnerFloatable: true);
        spinner.IsMotionEnabled = false;
        using var realized = RealizeControl(spinner);
        var window = realized.Window;
        var presenter = FindVisualByName<ContentPresenter>(spinner, "PART_SpinnerHandle");
        var center = spinner.TranslatePoint(new Rect(spinner.Bounds.Size).Center, window);
        if (center is null || presenter is null)
        {
            failures.Add("The floating handle needs a realized spinner.");
            return;
        }

        window.MouseMove(center.Value);
        RefreshLayout(window);
        Expect(presenter.Opacity == 1, "Entering the spinner should reveal the floating handle.", failures);
        spinner.IsButtonSpinnerVisible = false;
        window.MouseMove(center.Value + new Vector(spinner.Bounds.Width, 0));
        spinner.IsButtonSpinnerVisible = true;
        RefreshLayout(window);
        Expect(presenter.Opacity == 0, "Moving away while hidden must not leave the handle hovered.", failures);
        spinner.IsEnabled = false;
        RefreshLayout(window);
        Expect(presenter.Opacity == 1, "A disabled spinner displays the inactive handle.", failures);
    }

    private static void VerifyButtonSpinnerOuterAddOnLifecycle(ICollection<string> failures)
    {
        var spinner = CreateButtonSpinner(width: 400);
        using var realized = RealizeControl(spinner);
        var left = FindVisualByName<ContentPresenter>(spinner, "PART_LeftAddOnPresenter");
        var right = FindVisualByName<ContentPresenter>(spinner, "PART_RightAddOnPresenter");
        Expect(left is { IsVisible: false } && right is { IsVisible: false },
            "Empty add-on slots should be collapsed.", failures);

        spinner.LeftAddOn = "http://";
        spinner.RightAddOn = ".com";
        RefreshLayout(realized.Window);
        Expect(left is { IsVisible: true, Content: "http://" } && right is { IsVisible: true, Content: ".com" },
            "Both add-ons should display their supplied content.", failures);
        Expect(FindVisualByName<Border>(spinner, "SpinnerHandleClip")?.ClipToBounds == true,
            "The handle must remain clipped to the inner frame.", failures);

        spinner.LeftAddOn = null;
        spinner.RightAddOn = null;
        RefreshLayout(realized.Window);
        Expect(left is { IsVisible: false, Content: null } && right is { IsVisible: false, Content: null },
            "Clearing the add-ons should collapse their slots and release their content.", failures);
    }

    private static void VerifyButtonSpinnerBorderTransitions(ICollection<string> failures)
    {
        var spinner = new AtomButtonSpinner
        {
            Content = CreateButtonSpinnerText()
        };
        using var _ = RealizeControl(spinner);

        var decoratedBox = FindVisualByTypeName(spinner, "ButtonSpinnerDecoratedBox");
        var colorTransitions = decoratedBox?.Transitions?.OfType<SolidColorBrushTransition>().ToList();
        Expect(colorTransitions?.Any(t => t.Property == Avalonia.Controls.Primitives.TemplatedControl.BorderBrushProperty) == true &&
               colorTransitions.Any(t => t.Property == Avalonia.Controls.Primitives.TemplatedControl.BackgroundProperty),
            "The frame needs both background and border transitions.", failures);
    }

    private static int CountVisualsByTypeName(Control root, string typeName)
    {
        return root.GetSelfAndVisualDescendants()
                   .OfType<Control>()
                   .Count(control => control.GetType().Name == typeName);
    }
}
