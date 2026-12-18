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
        var title = FindVisualByName<MarqueeLabel>(alert, "MessageLabel");
        Expect(title is { IsVisible: true, Text: "Initial message", TextWrapping: Avalonia.Media.TextWrapping.Wrap },
            "Alert should wrap its single title by default.", failures);
        if (title is null)
        {
            return;
        }

        alert.SetCurrentValue(Alert.IsMessageMarqueeEnabledProperty, true);
        alert.SetCurrentValue(Alert.MessageProperty, LongMarqueeText);
        RefreshLayout(realized.Window);
        Expect(title.Text == LongMarqueeText && title.TextWrapping == Avalonia.Media.TextWrapping.NoWrap &&
               alert.GetVisualDescendants().OfType<MarqueeLabel>().SingleOrDefault() == title,
            "Marquee mode should reuse the same title with wrapping disabled.", failures);

        alert.SetCurrentValue(Alert.IsMessageMarqueeEnabledProperty, false);
        alert.SetCurrentValue(Alert.MessageProperty, "Updated message");
        RefreshLayout(realized.Window);
        Expect(title.IsVisible && title.Text == "Updated message" && title.TextWrapping == Avalonia.Media.TextWrapping.Wrap &&
               ReferenceEquals(title, FindVisualByName<MarqueeLabel>(alert, "MessageLabel")),
            "Turning off scrolling should restore wrapping without replacing the bound title.", failures);
    }

    private static void VerifyAlertMarqueeDetachCleanup(ICollection<string> failures)
    {
        var alert = CreateAlert(message: LongMarqueeText, isMessageMarqueeEnabled: true);
        using var realized = RealizeControl(alert);
        var marquee = FindVisualByName<MarqueeLabel>(alert, "MessageLabel");
        Expect(marquee?.IsAttachedToVisualTree() == true, "The marquee should be attached with its alert.", failures);

        realized.Window.Content = null;
        RefreshLayout(realized.Window);
        Expect(marquee?.IsAttachedToVisualTree() == false, "Removing the alert should detach its marquee.", failures);
    }

    private static void VerifyAlertMarqueeDescriptionStyle(ICollection<string> failures)
    {
        var alert = CreateAlert(message: "Styled message", description: "Description", isMessageMarqueeEnabled: true);
        using var realized = RealizeControl(alert);
        var title = FindVisualByName<MarqueeLabel>(alert, "MessageLabel");
        var description = FindVisualByName<Avalonia.Controls.Presenters.ContentPresenter>(alert, "DescriptionLabel");
        Expect(title is not null && description is { IsVisible: true, Content: "Description", ContentTemplate: not null },
            "The description should have its own text template.", failures);
        if (title is null || description is null)
        {
            return;
        }

        var fontSize = title.FontSize;
        alert.SetCurrentValue(Alert.IsMessageMarqueeEnabledProperty, false);
        RefreshLayout(realized.Window);
        Expect(Math.Abs(title.FontSize - fontSize) < 0.001 && description.Margin.Top > 0,
            "Switching modes should preserve title styling and spacing above the description.", failures);

        alert.SetCurrentValue(Alert.MessageProperty, "  ");
        RefreshLayout(realized.Window);
        Expect(!title.IsVisible && description.IsVisible && description.Margin.Top == 0,
            "A blank title must not reserve a line or a gap.", failures);

        alert.SetCurrentValue(Alert.DescriptionProperty, null);
        RefreshLayout(realized.Window);
        Expect(!description.IsVisible, "The blank description must not reserve a line.", failures);
    }
}
