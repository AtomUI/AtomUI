using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunTimelineStateVerification()
    {
        var failures = new List<string>();
        VerifyTimelinePendingLifecycle(failures);
        VerifyTimelinePendingIcon(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Timeline state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Timeline state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyTimelinePendingLifecycle(ICollection<string> failures)
    {
        var timeline = new Timeline
        {
            PendingContent = "Recording..."
        };
        timeline.Items.Add(new TimelineItem { Content = "First" });
        timeline.Items.Add(new TimelineItem { Content = "Second" });

        using var realized = RealizeControl(timeline);
        Expect(GetPendingTimelineItems(timeline).Count == 1,
            $"Timeline should create one pending item, actual {GetPendingTimelineItems(timeline).Count}.",
            failures);
        Expect(timeline.ItemCount == 2,
            $"Timeline should count only the two source events, actual {timeline.Items.Count}.",
            failures);

        timeline.PendingContent = null;
        RefreshLayout(realized.Window);
        Expect(GetPendingTimelineItems(timeline).Count == 0,
            $"Timeline should remove pending item when PendingContent is cleared, actual {GetPendingTimelineItems(timeline).Count}.",
            failures);
        Expect(timeline.Items.Count == 2,
            $"Timeline should restore user item count after PendingContent is cleared, actual {timeline.Items.Count}.",
            failures);

        timeline.PendingContent = "Again";
        RefreshLayout(realized.Window);
        var pendingItems = GetPendingTimelineItems(timeline);
        Expect(pendingItems.Count == 1,
            $"Timeline should recreate one pending item when PendingContent is set again, actual {pendingItems.Count}.",
            failures);
        Expect(Equals(pendingItems.FirstOrDefault()?.Content, "Again"),
            $"Timeline recreated pending item should use latest PendingContent content, actual {pendingItems.FirstOrDefault()?.Content ?? "<null>"}.",
            failures);
    }

    private static void VerifyTimelinePendingIcon(ICollection<string> failures)
    {
        var timeline = new Timeline
        {
            PendingContent = "Recording..."
        };
        timeline.Items.Add(new TimelineItem { Content = "First" });

        using var realized = RealizeControl(timeline);
        var pending = GetPendingTimelineItems(timeline).SingleOrDefault();
        Expect(pending?.GetVisualDescendants().OfType<LoadingOutlined>().SingleOrDefault()?.LoadingAnimation == IconAnimation.Spin,
            "The default pending template should create a spinning LoadingOutlined icon.",
            failures);

        timeline.PendingIconTemplate = CreateTimelineClockTemplate();
        RefreshLayout(realized.Window);
        var current = GetPendingTimelineItems(timeline).SingleOrDefault();
        Expect(ReferenceEquals(pending, current),
            "Replacing a pending icon should preserve its container.",
            failures);
        Expect(current?.GetVisualDescendants().OfType<ClockCircleOutlined>().SingleOrDefault()?.LoadingAnimation == IconAnimation.None,
            "The pending container should preserve the animation chosen by the icon template.",
            failures);
    }

    private static IReadOnlyList<TimelineItem> GetPendingTimelineItems(Timeline timeline)
    {
        return timeline.GetVisualDescendants()
                       .OfType<TimelineItem>()
                       .Where(item => item.Classes.Contains(TimelineItem.PendingItemPC))
                       .ToList();
    }
}
