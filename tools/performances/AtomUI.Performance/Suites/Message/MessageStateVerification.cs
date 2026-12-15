using AtomUI.Controls;
using Avalonia.Threading;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunMessageStateVerification()
    {
        var failures = new List<string>();
        VerifyMessageCardTypeState(failures);
        VerifyMessageCardCustomIcon(failures);
        VerifyMessageManagerPreTemplateShow(failures);
        VerifyMessageManagerTimerLifecycle(failures);
        VerifyMessageManagerDisposeWithoutTopLevel(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Message state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Message state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyMessageCardTypeState(ICollection<string> failures)
    {
        var card = CreateMessageCard(MessageType.Information, isMotionEnabled: false);
        using var realized = RealizeControl(card);

        Expect(HasPseudoClass(card, MessageCardPseudoClass.Information),
            "Information MessageCard should set :information.",
            failures);
        Expect(!HasPseudoClass(card, MessageCardPseudoClass.Error),
            "Information MessageCard should not set :error.",
            failures);

        Expect(card.GetVisualDescendants().OfType<IconPresenter>().Single().Icon is InfoCircleFilled,
            "The information card should render its default icon.", failures);

        card.MessageType = MessageType.Error;
        RefreshLayout(realized.Window);
        Expect(!HasPseudoClass(card, MessageCardPseudoClass.Information),
            "MessageCard should clear :information when MessageType changes.",
            failures);
        Expect(HasPseudoClass(card, MessageCardPseudoClass.Error),
            "MessageCard should set :error when MessageType changes to Error.",
            failures);
        Expect(card.GetVisualDescendants().OfType<IconPresenter>().Single().Icon is CloseCircleFilled,
            "Changing the message type should replace the displayed status icon.", failures);
    }

    private static void VerifyMessageCardCustomIcon(ICollection<string> failures)
    {
        var customIcon = new GithubOutlined();
        var card = new MessageCard
        {
            Icon            = customIcon,
            Message         = "Custom icon",
            MessageType     = MessageType.Information,
            IsMotionEnabled = false
        };
        using var realized = RealizeControl(card);

        Expect(ReferenceEquals(customIcon, card.Icon),
            "MessageCard should keep the caller-provided custom icon.",
            failures);

        card.MessageType = MessageType.Error;
        RefreshLayout(realized.Window);
        var presenter = card.GetVisualDescendants().OfType<IconPresenter>().Single();
        Expect(ReferenceEquals(customIcon, presenter.Icon),
            "Changing the type should preserve the custom icon.", failures);
        card.Icon = null;
        RefreshLayout(realized.Window);
        Expect(presenter.Icon is CloseCircleFilled,
            "Clearing the custom icon should restore the current type's icon.", failures);
    }

    private static void VerifyMessageManagerTimerLifecycle(ICollection<string> failures)
    {
        using var manager = CreateWindowMessageManager();
        manager.IsMotionEnabled = false;
        using var realized = RealizeControl(manager);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var closed = 0;
        manager.Show(new Message("Permanent") { Expiration = TimeSpan.Zero });
        manager.Show(new Message("Timed")
        {
            Expiration = TimeSpan.FromMilliseconds(100),
            OnClose = () =>
            {
                closed++;
                timeout.Cancel();
            }
        });
        RefreshLayout(realized.Window);
        Dispatcher.UIThread.MainLoop(timeout.Token);
        RefreshLayout(realized.Window);
        Expect(closed == 1 && manager.GetVisualDescendants().OfType<MessageCard>()
                .Select(card => card.Message).SequenceEqual(["Permanent"]),
            "Only the timed message should expire and notify its owner.", failures);

        manager.DestroyAll();
        RefreshLayout(realized.Window);
        Expect(closed == 1 && !manager.GetVisualDescendants().OfType<MessageCard>().Any(),
            "Closing the remaining message should not repeat the expiry callback.", failures);
    }

    private static void VerifyMessageManagerPreTemplateShow(ICollection<string> failures)
    {
        using var manager = CreateWindowMessageManager();
        manager.IsMotionEnabled = false;
        manager.Show(new Message("Immediate") { Type = MessageType.Success, Expiration = TimeSpan.Zero });
        using var realized = RealizeControl(manager);
        RefreshLayout(realized.Window);
        Expect(manager.GetVisualDescendants().OfType<MessageCard>().SingleOrDefault()?.Message == "Immediate",
            "WindowMessageManager should preserve a message shown before its template is applied.", failures);
    }

    private static void VerifyMessageManagerDisposeWithoutTopLevel(ICollection<string> failures)
    {
        var closed = 0;
        var message = new Message("Dispose") { OnClose = () => closed++ };
        using var pending = CreateWindowMessageManager();
        pending.Show(message);
        pending.Dispose();
        using var pendingHost = RealizeControl(pending);
        Expect(!pending.GetVisualDescendants().OfType<MessageCard>().Any(),
            "A manager disposed before first layout should discard its pending messages.", failures);

        using var manager = CreateWindowMessageManager();
        manager.IsMotionEnabled = false;
        using var realized = RealizeControl(manager);
        manager.Show(message);
        RefreshLayout(realized.Window);
        Expect(manager.GetVisualDescendants().OfType<MessageCard>().Count() == 1,
            "The inline manager should display one card before disposal.", failures);
        manager.Dispose();
        manager.Show(message);
        manager.DestroyAll();
        RefreshLayout(realized.Window);
        Expect(closed == 0 && !manager.GetVisualDescendants().OfType<MessageCard>().Any(),
            "Disposal should release all messages without callbacks and ignore later requests.", failures);
    }
}
