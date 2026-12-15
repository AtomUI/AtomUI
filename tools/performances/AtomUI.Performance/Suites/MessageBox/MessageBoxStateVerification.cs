using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunMessageBoxStateVerification()
    {
        var failures = new List<string>();
        VerifyMessageBoxLifecycle(failures);
        if (failures.Count == 0)
        {
            Console.WriteLine("MessageBox state verification passed.");
            return true;
        }

        Console.Error.WriteLine("MessageBox state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyMessageBoxLifecycle(ICollection<string> failures)
    {
        // The visual count of a scenario root cannot prove that its separate window opened.
        foreach (var scenario in CreateMessageBoxScenarios())
        {
            if (scenario.Name.StartsWith("MessageBox.OpenWindow.", StringComparison.Ordinal))
            {
                VerifyMessageBoxWindow(scenario, failures);
            }
        }

        var messageBox = CreatePerfMessageBox(MessageBoxKind.Information);
        messageBox.IsMotionEnabled = false;
        var window = new AtomUI.Desktop.Controls.Window
        {
            Width         = 800,
            Height        = 600,
            Content       = messageBox,
            ShowInTaskbar = false
        };

        window.Show();
        try
        {
            RefreshLayout(window);
            Expect(messageBox.Icon is null && FindVisualByTypeName(window, "DialogSurface") is null,
                "The closed box should defer its preset icon and surface until first open.", failures);

            var session = OpenMeasuredDialog(messageBox);
            RefreshLayout(window);
            Expect(messageBox.Icon is InfoCircleFilled && CountVisualsByTypeName(window, "DialogSurface") == 1,
                "The information box should present one surface and its information icon.", failures);

            SetMeasuredMessageBoxKind(messageBox, MessageBoxKind.Normal);
            Expect(messageBox.Icon is null, "Normal should remove the preset icon.", failures);
            SetMeasuredMessageBoxKind(messageBox, MessageBoxKind.Warning);
            Expect(messageBox.Icon is ExclamationCircleFilled, "Warning should supply its preset icon.", failures);

            var customIcon = new CloseCircleFilled();
            messageBox.Icon = customIcon;
            SetMeasuredMessageBoxKind(messageBox, MessageBoxKind.Success);
            Expect(ReferenceEquals(customIcon, messageBox.Icon), "A local icon should win over the preset.", failures);
            messageBox.ClearValue(MessageBox.IconProperty);
            Expect(messageBox.Icon is CheckCircleFilled, "Clearing the icon should restore the current preset.", failures);

            SetMeasuredMessageBoxKind(messageBox, MessageBoxKind.Confirm);
            RefreshLayout(window);
            Expect(CountVisualsByTypeName(window, "DialogButton") == 2,
                "Confirmation should have two standard buttons.", failures);
            var footer = FindVisualByName<Border>(window, "FooterFrame");
            var skeleton = FindVisualByTypeName(window, "Skeleton") as Skeleton;
            messageBox.IsLoading = true;
            RefreshLayout(window);
            Expect(footer is { IsVisible: false } && skeleton is { IsLoading: true },
                "Loading should show the skeleton and hide the footer.", failures);
            messageBox.IsLoading = false;
            RefreshLayout(window);
            Expect(footer is { IsVisible: true } && skeleton is { IsLoading: false },
                "The content and footer should return after loading.", failures);

            RejectMeasuredDialog(messageBox, session);
            RefreshLayout(window);
            Expect(!messageBox.IsOpen && messageBox.Result is DialogCode.Rejected &&
                   FindVisualByTypeName(window, "DialogSurface") is null && footer is not null && TopLevel.GetTopLevel(footer) is null,
                "Reject should complete the session and detach the surface and its buttons.", failures);
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyMessageBoxWindow(PerfScenario scenario, ICollection<string> failures)
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime lifetime)
        {
            throw new InvalidOperationException("Window measurements require a desktop lifetime.");
        }

        var host = scenario.Create(0);
        using (var realized = RealizeControl(host))
        {
            var window = lifetime.Windows.SingleOrDefault(w => w != realized.Window && w.IsVisible);
            if (window is null || FindVisualByTypeName(window, "DialogSurface") is not { } surface)
            {
                failures.Add($"{scenario.Name} did not present a dialog window.");
                return;
            }

            var box = host.GetVisualDescendants().OfType<MessageBox>().Single();
            var skeleton = FindVisualByTypeName(surface, "Skeleton") as Skeleton;
            var footer = FindVisualByName<Border>(surface, "FooterFrame");
            var buttons = surface.GetVisualDescendants().OfType<DialogButton>().Count(button => button.IsEffectivelyVisible);
            var expectedButtons = box.IsLoading
                ? 0
                : Enum.GetValues<DialogStandardButton>().Count(flag =>
                    flag != DialogStandardButton.NoButton && box.StandardButtons.HasFlag(flag));
            Expect(box.IsOpen && skeleton?.IsLoading == box.IsLoading &&
                   footer?.IsVisible == !box.IsLoading && buttons == expectedButtons,
                $"{scenario.Name}: open={box.IsOpen}, loading={skeleton?.IsLoading}, " +
                $"footer={footer?.IsVisible}, visible buttons={buttons}, expected={expectedButtons}.", failures);
        }

        Expect(WaitUntil(() => lifetime.Windows.Count == 0, scenario.Name),
            $"{scenario.Name} left a window open.", failures);
    }
}
