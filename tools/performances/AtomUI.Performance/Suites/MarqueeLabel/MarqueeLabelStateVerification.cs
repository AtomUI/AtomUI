using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunMarqueeLabelStateVerification()
    {
        var failures = new List<string>();

        VerifyAlertMarqueeSwitching(failures);
        VerifyAlertMarqueeDetachCleanup(failures);
        VerifyAlertMarqueeDescriptionStyle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("MarqueeLabel state verification passed.");
            return true;
        }

        Console.Error.WriteLine("MarqueeLabel state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyAlertMarqueeSwitching(ICollection<string> failures)
    {
        var alert = CreateAlert(message: "Initial message");
        using var realized = RealizeControl(alert);

        // Both title targets belong to the same template and share the message while hidden.
        var label = FindVisualByName<Label>(alert, "MessageLabel");
        var marquee = FindVisualByName<MarqueeLabel>(alert, "MarqueeLabel");
        Expect(label is { IsVisible: true } && marquee is { IsVisible: false, Text: "Initial message" },
            "Alert should initially show the ordinary title and keep a bound marquee.", failures);
        if (label is null || marquee is null)
        {
            return;
        }

        alert.SetCurrentValue(Alert.IsMessageMarqueeEnabledProperty, true);
        alert.SetCurrentValue(Alert.MessageProperty, LongMarqueeText);
        RefreshLayout(realized.Window);
        Expect(marquee.IsVisible && !label.IsVisible && marquee.Text == LongMarqueeText,
            "The visible marquee should receive the updated message.", failures);

        alert.SetCurrentValue(Alert.IsMessageMarqueeEnabledProperty, false);
        alert.SetCurrentValue(Alert.MessageProperty, "Updated while hidden");
        RefreshLayout(realized.Window);
        Expect(label.IsVisible && !marquee.IsVisible && marquee.Text == "Updated while hidden" &&
               Equals(label.Content, marquee.Text),
            "Switching back should keep both title bindings current.", failures);

        alert.SetCurrentValue(Alert.IsMessageMarqueeEnabledProperty, true);
        RefreshLayout(realized.Window);
        Expect(marquee.IsVisible && !label.IsVisible &&
               ReferenceEquals(marquee, FindVisualByName<MarqueeLabel>(alert, "MarqueeLabel")) &&
               ReferenceEquals(label, FindVisualByName<Label>(alert, "MessageLabel")),
            "Switching the title should preserve both semantic targets.", failures);
    }

    private static void VerifyAlertMarqueeDetachCleanup(ICollection<string> failures)
    {
        var alert = CreateAlert(message: LongMarqueeText, isMessageMarqueeEnabled: true);
        using var realized = RealizeControl(alert);
        var marquee = FindVisualByName<MarqueeLabel>(alert, "MarqueeLabel");
        Expect(marquee?.IsAttachedToVisualTree() == true, "The marquee should be attached with its alert.", failures);

        realized.Window.Content = null;
        RefreshLayout(realized.Window);
        Expect(marquee?.IsAttachedToVisualTree() == false, "Removing the alert should detach its marquee.", failures);
    }

    private static void VerifyAlertMarqueeDescriptionStyle(ICollection<string> failures)
    {
        var alert = CreateAlert(
            message: "Styled message",
            description: "Description",
            isMessageMarqueeEnabled: true);
        using var realized = RealizeControl(alert);

        var messageLabel = FindVisualByName<Label>(alert, "MessageLabel");
        var marqueeLabel = FindVisualByName<MarqueeLabel>(alert, "MarqueeLabel");

        Expect(messageLabel != null, "Alert should materialize MessageLabel.", failures);
        Expect(marqueeLabel != null, "Alert with marquee enabled should materialize MarqueeLabel.", failures);
        if (messageLabel is null || marqueeLabel is null)
        {
            return;
        }

        Expect(Math.Abs(messageLabel.FontSize - marqueeLabel.FontSize) < 0.001,
            $"MarqueeLabel should receive the same description font size as MessageLabel, message={messageLabel.FontSize}, marquee={marqueeLabel.FontSize}.",
            failures);
        Expect(messageLabel.VerticalAlignment == marqueeLabel.VerticalAlignment,
            $"MarqueeLabel should receive the same description vertical alignment as MessageLabel, message={messageLabel.VerticalAlignment}, marquee={marqueeLabel.VerticalAlignment}.",
            failures);

        alert.SetCurrentValue(Alert.DescriptionProperty, null);
        RefreshLayout(realized.Window);
        Expect(Math.Abs(messageLabel.FontSize - marqueeLabel.FontSize) < 0.001,
            $"MarqueeLabel should keep style parity after Description is cleared, message={messageLabel.FontSize}, marquee={marqueeLabel.FontSize}.",
            failures);
        Expect(messageLabel.VerticalAlignment == marqueeLabel.VerticalAlignment,
            $"MarqueeLabel should keep vertical alignment parity after Description is cleared, message={messageLabel.VerticalAlignment}, marquee={marqueeLabel.VerticalAlignment}.",
            failures);
    }
}
