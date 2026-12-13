using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Interactivity;

namespace AtomUI.Performance;

using AvaloniaButton = Avalonia.Controls.Button;

internal static partial class Program
{
    private static bool RunSplitButtonStateVerification()
    {
        var failures = new List<string>();
        VerifySplitButtonFlyoutLifecycle(failures);
        VerifySplitButtonPrimaryClick(failures);
        VerifySplitButtonSecondaryButtonRearrangesAfterCompactThemeToggle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("SplitButton state verification passed.");
            return true;
        }

        Console.Error.WriteLine("SplitButton state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifySplitButtonFlyoutLifecycle(ICollection<string> failures)
    {
        var first = CreateSplitButtonMenuFlyout();
        var second = CreateSplitButtonMenuFlyout();
        var splitButton = new SplitButton
        {
            Content = "Split",
            Flyout = first,
            IsMotionEnabled = false
        };
        var window = new Window { Content = splitButton, Width = 480, Height = 320, ShowInTaskbar = false };
        try
        {
            window.Show();
            RefreshLayout(window);
            var secondary = FindVisualByName<AvaloniaButton>(splitButton, "PART_SecondaryButton");
            if (secondary is null)
            {
                failures.Add("SplitButton should materialize PART_SecondaryButton.");
                return;
            }

            secondary.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
            RefreshLayout(window);
            Expect(first.IsOpen && ReferenceEquals(first.Target, secondary) &&
                   HasPseudoClass(splitButton, StdPseudoClass.FlyoutOpen),
                "The secondary action should open the menu at its own button.", failures);

            splitButton.Flyout = second;
            RefreshLayout(window);
            Expect(!first.IsOpen && first.Target is null && !HasPseudoClass(splitButton, StdPseudoClass.FlyoutOpen),
                "Replacing the menu should release its anchor and clear the open state.", failures);

            secondary.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
            RefreshLayout(window);
            Expect(second.IsOpen && ReferenceEquals(second.Target, secondary),
                "The secondary action should open the replacement menu.", failures);
            second.Hide();
            RefreshLayout(window);
            Expect(!second.IsOpen && !HasPseudoClass(splitButton, StdPseudoClass.FlyoutOpen),
                "Closing the replacement menu should clear the open state.", failures);

            secondary.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
            RefreshLayout(window);
            Expect(second.IsOpen, "A closed menu should reopen.", failures);
            window.Content = null;
            RefreshLayout(window);
            Expect(!second.IsOpen && second.Target is null, "Detaching should retire the open menu.", failures);
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifySplitButtonPrimaryClick(ICollection<string> failures)
    {
        var clickCount = 0;
        var splitButton = new SplitButton
        {
            Content = "Split",
            Flyout  = CreateSplitButtonMenuFlyout()
        };
        splitButton.Click += (_, _) => clickCount++;

        using var _ = RealizeControl(splitButton);
        var primaryButton = FindVisualByName<AvaloniaButton>(splitButton, "PART_PrimaryButton");
        Expect(primaryButton is not null,
            "SplitButton should materialize PART_PrimaryButton.",
            failures);
        if (primaryButton is null)
        {
            return;
        }

        primaryButton.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
        Expect(clickCount == 1,
            $"Primary part click should raise SplitButton.Click once. Actual: {clickCount}.",
            failures);
    }

    private static void VerifySplitButtonSecondaryButtonRearrangesAfterCompactThemeToggle(ICollection<string> failures)
    {
        var application = Application.Current;
        var themeManager = application?.GetThemeManager();
        Expect(themeManager is not null,
            "SplitButton compact theme layout verification requires the AtomUI theme manager.",
            failures);
        if (themeManager is null)
        {
            return;
        }

        ApplyCompactThemeMode(themeManager, isCompact: false);
        var splitButton = new SplitButton
        {
            Content             = "Split",
            ButtonType          = ButtonType.Primary,
            IsMotionEnabled     = false,
            SizeType            = CustomizableSizeType.Large,
            Flyout              = CreateSplitButtonMenuFlyout()
        };

        using var realized = RealizeControl(splitButton);
        var secondaryButton = FindVisualByName<AvaloniaButton>(splitButton, "PART_SecondaryButton");
        Expect(secondaryButton is not null,
            "SplitButton should materialize PART_SecondaryButton before compact theme layout verification.",
            failures);
        if (secondaryButton is null)
        {
            ApplyCompactThemeMode(themeManager, isCompact: false);
            return;
        }

        ApplyCompactThemeMode(themeManager, isCompact: true);
        RefreshLayout(realized.Window);

        Expect(Math.Abs(secondaryButton.Bounds.Right - splitButton.Bounds.Width) <= 0.001,
            $"Secondary button should be rearranged after compact theme is enabled. SplitButton width: {splitButton.Bounds.Width:0.###}, secondary right: {secondaryButton.Bounds.Right:0.###}.",
            failures);

        ApplyCompactThemeMode(themeManager, isCompact: false);
        RefreshLayout(realized.Window);

        Expect(Math.Abs(secondaryButton.Bounds.Right - splitButton.Bounds.Width) <= 0.001,
            $"Secondary button should be rearranged after compact theme is disabled. SplitButton width: {splitButton.Bounds.Width:0.###}, secondary right: {secondaryButton.Bounds.Right:0.###}.",
            failures);
    }

    private static void ApplyCompactThemeMode(IThemeManager themeManager, bool isCompact)
    {
        var config = new ThemeConfigBuilder()
                     .WithDensity(isCompact ? DesignDensity.Compact : DesignDensity.Default)
                     .Build();
        themeManager.ApplyThemeAsync(new ThemeRequest(
            themeManager.CurrentTheme?.ThemeId ?? AntDesignThemes.DaybreakBlue,
            config,
            ThemeTransitionReason.UserRequest)).GetAwaiter().GetResult();
    }
}
