using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunNotificationStateVerification()
    {
        var failures = new List<string>();
        VerifyNotificationCardTypeState(failures);
        VerifyNotificationCardCustomIcon(failures);
        VerifyNotificationProgressBarLifecycle(failures);
        VerifyNotificationManagerPreTemplateShow(failures);
        VerifyNotificationManagerTimerLifecycle(failures);
        VerifyNotificationManagerMaxItemsConverges(failures);
        VerifyNotificationManagerDisposeWithoutTopLevel(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Notification state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Notification state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyNotificationCardTypeState(ICollection<string> failures)
    {
        var card = CreateNotificationCard(NotificationType.Information, isShowProgress: false);
        using var realized = RealizeControl(card);

        Expect(HasPseudoClass(card, StdPseudoClass.Information),
            "Information NotificationCard should set :information.",
            failures);
        Expect(!HasPseudoClass(card, StdPseudoClass.Error),
            "Information NotificationCard should not set :error.",
            failures);

        card.NotificationType = NotificationType.Error;
        RefreshLayout(realized.Window);
        Expect(!HasPseudoClass(card, StdPseudoClass.Information),
            "NotificationCard should clear :information when NotificationType changes.",
            failures);
        Expect(HasPseudoClass(card, StdPseudoClass.Error),
            "NotificationCard should set :error when NotificationType changes to Error.",
            failures);
    }

    private static void VerifyNotificationCardCustomIcon(ICollection<string> failures)
    {
        var customIcon = new GithubOutlined();
        var card = new NotificationCard()
        {
            Icon               = customIcon,
            Title              = "Custom icon",
            Content            = "Custom icon content",
            NotificationType   = NotificationType.Information,
            IsMotionEnabled    = false
        };
        using var realized = RealizeControl(card);

        Expect(ReferenceEquals(customIcon, card.Icon),
            "NotificationCard should keep the caller-provided custom icon.",
            failures);

        card.NotificationType = NotificationType.Error;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(customIcon, card.Icon),
            "NotificationCard should not replace a custom icon when NotificationType changes.",
            failures);
    }

    private static void VerifyNotificationProgressBarLifecycle(ICollection<string> failures)
    {
        var host = new NotificationManagerShowHost(1, isShowProgress: true, expiration: TimeSpan.FromSeconds(30));
        using (var managed = RealizeControl(host))
        {
            RefreshLayout(managed.Window);
            var card = host.GetVisualDescendants().OfType<NotificationCard>().Single();
            Expect(card.IsProgressBarEnabled && FindVisualByName<NotificationProgressBar>(card, "ProgressBar") is not null,
                "The manager should copy IsProgressBarEnabled from the notification to its timed card.", failures);
        }

        var normalCard = CreateNotificationCard(NotificationType.Information, isShowProgress: false);
        normalCard.Expiration = TimeSpan.FromSeconds(5);
        using (RealizeControl(normalCard))
        {
            Expect(FindVisualByName<NotificationProgressBar>(normalCard, "ProgressBar") == null,
                "NotificationCard without progress should not create NotificationProgressBar.",
                failures);
        }

        var progressCard = CreateNotificationCard(NotificationType.Information, isShowProgress: true);
        progressCard.Expiration = TimeSpan.FromSeconds(5);
        using var realized = RealizeControl(progressCard);
        Expect(FindVisualByName<NotificationProgressBar>(progressCard, "ProgressBar") != null,
            "NotificationCard with progress should create NotificationProgressBar.",
            failures);

        progressCard.IsProgressBarEnabled = false;
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<NotificationProgressBar>(progressCard, "ProgressBar") == null,
            "NotificationCard should remove NotificationProgressBar when progress is disabled.",
            failures);

        progressCard.IsProgressBarEnabled = true;
        progressCard.Expiration     = TimeSpan.FromSeconds(5);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<NotificationProgressBar>(progressCard, "ProgressBar") != null,
            "NotificationCard should recreate NotificationProgressBar when progress is enabled again.",
            failures);

        progressCard.Expiration = null;
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<NotificationProgressBar>(progressCard, "ProgressBar") == null,
            "NotificationCard should remove NotificationProgressBar when expiration is cleared.",
            failures);
    }

    private static void VerifyNotificationManagerPreTemplateShow(ICollection<string> failures)
    {
        using var manager = CreateWindowNotificationManager();
        manager.IsMotionEnabled = false;

        manager.Show(new Notification("Immediate notification", "Immediate content")
        {
            Type = NotificationType.Success,
            Expiration = TimeSpan.Zero
        });

        using var realized = RealizeControl(manager);
        RefreshLayout(realized.Window);

        Expect(CountNotificationCards(manager) == 1,
            "WindowNotificationManager should preserve a notification shown before visual realization.",
            failures);
    }

    private static void VerifyNotificationManagerTimerLifecycle(ICollection<string> failures)
    {
        using var manager = CreateWindowNotificationManager();
        using var realized = RealizeControl(manager);
        var closed = 0;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        manager.Show(new Notification("Permanent", null) { Expiration = TimeSpan.Zero });
        manager.Show(new Notification("Timed", null)
        {
            Expiration = TimeSpan.FromMilliseconds(100),
            OnClose = () =>
            {
                closed++;
                timeout.Cancel();
            }
        });
        RefreshLayout(realized.Window);
        // A real dispatcher loop advances the deadline timer even when no layout jobs are queued.
        Dispatcher.UIThread.MainLoop(timeout.Token);
        Expect(closed == 1,
            "A timed notification should close automatically.", failures);
        RefreshLayout(realized.Window);
        Expect(manager.GetVisualDescendants().OfType<NotificationCard>().Select(card => card.Title).SequenceEqual(["Permanent"]),
            "Only the permanent notification should remain.", failures);
        manager.DestroyAll();
        RefreshLayout(realized.Window);
        Expect(closed == 1 && CountNotificationCards(manager) == 0,
            "DestroyAll should clear the remaining card without repeating the expiry callback.", failures);
    }

    private static void VerifyNotificationManagerMaxItemsConverges(ICollection<string> failures)
    {
        using var manager = CreateWindowNotificationManager();
        manager.IsMotionEnabled = false;
        manager.MaxItems        = 3;
        using var realized = RealizeControl(manager);

        for (var i = 0; i < 8; i++)
        {
            manager.Show(new Notification($"Notification {i}", "MaxItems content")
            {
                Type = NotificationType.Information,
                Expiration = TimeSpan.Zero
            });
        }

        RefreshLayout(realized.Window);
        RefreshLayout(realized.Window);
        Expect(CountNotificationCards(manager) == 3,
            $"WindowNotificationManager MaxItems should converge to 3 cards, actual {CountNotificationCards(manager)}.",
            failures);
    }

    private static void VerifyNotificationManagerDisposeWithoutTopLevel(ICollection<string> failures)
    {
        var closed = 0;
        var notification = new Notification("Pending", null) { OnClose = () => closed++ };
        var pendingManager = CreateWindowNotificationManager();
        pendingManager.Show(notification);
        pendingManager.Dispose();
        using var pending = RealizeControl(pendingManager);
        Expect(CountNotificationCards(pendingManager) == 0,
            "A disposed manager should discard notifications submitted before attach.", failures);

        using var manager = CreateWindowNotificationManager();
        using var realized = RealizeControl(manager);
        manager.Show(notification);
        RefreshLayout(realized.Window);
        Expect(CountNotificationCards(manager) == 1, "Expected one active notification before disposal.", failures);
        manager.Dispose();
        manager.Show(notification);
        manager.DestroyAll();
        RefreshLayout(realized.Window);
        Expect(closed == 0 && CountNotificationCards(manager) == 0,
            "Disposal should discard cards without callbacks and reject subsequent shows.", failures);
    }

    private static int CountNotificationCards(Control root)
    {
        return root.GetSelfAndVisualDescendants().OfType<NotificationCard>().Count();
    }
}
