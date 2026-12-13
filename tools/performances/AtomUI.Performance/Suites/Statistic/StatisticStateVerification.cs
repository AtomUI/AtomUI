using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunStatisticStateVerification()
    {
        var failures = new List<string>();
        VerifyStatisticGeneratedContent(failures);
        VerifyStatisticCountUpDataContext(failures);
        VerifyTimerStatisticLifecycle(failures);
        VerifyTimerStatisticCountdownFinish(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Statistic state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Statistic state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyStatisticGeneratedContent(ICollection<string> failures)
    {
        var statistic = new Statistic
        {
            Value = 112893
        };

        using var realized = RealizeControl(statistic);
        var presenter = statistic.GetVisualDescendants().OfType<ContentPresenter>()
                                 .Single(x => x.Classes.Contains("semantic-value"));
        Expect(statistic.Content is null && Equals(presenter.Content, "112,893"),
            $"Statistic should present 112,893 without writing Content, actual {presenter.Content ?? "<null>"}.",
            failures);

        statistic.Value = 42;
        RefreshLayout(realized.Window);
        Expect(Equals(presenter.Content, "42"),
            $"Statistic should update when Value changes, actual {presenter.Content ?? "<null>"}.",
            failures);

        statistic.Value = null;
        RefreshLayout(realized.Window);
        Expect(presenter.Content is null,
            $"Statistic should clear the display when Value is null, actual {presenter.Content}.",
            failures);
    }

    private static void VerifyStatisticCountUpDataContext(ICollection<string> failures)
    {
        var inheritedContext = new object();
        var localContext = new object();
        var first = new StatisticCountUp { EndValue = 10, DataContext = localContext };
        var second = new StatisticCountUp { EndValue = 20 };
        var statistic = new Statistic
        {
            Value       = 112893,
            Content     = first,
            DataContext = inheritedContext
        };

        using var realized = RealizeControl(statistic);
        Expect(ReferenceEquals(first.DataContext, localContext),
            "The nested counter should keep its local data context.",
            failures);

        statistic.Content = second;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(first.DataContext, localContext),
            "Replacing a counter should preserve its local data context.",
            failures);
        Expect(ReferenceEquals(second.DataContext, inheritedContext),
            "A counter without a local data context should inherit the view model.",
            failures);

        statistic.Value = 24;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(statistic.Content, second),
            "Explicit Statistic.Content should not be overwritten by generated Value content.",
            failures);
    }

    private static void VerifyTimerStatisticLifecycle(ICollection<string> failures)
    {
        var timerStatistic = new TimerStatistic
        {
            Value = DateTime.Now.AddSeconds(30)
        };

        Expect(GetPrivateField(timerStatistic, "AtomUI.Desktop.Controls.TimerStatistic", "_timer") is null,
            "TimerStatistic should not create a DispatcherTimer before visual attachment.",
            failures);

        using (RealizeControl(timerStatistic))
        {
            Expect(GetPrivateField(timerStatistic, "AtomUI.Desktop.Controls.TimerStatistic", "_timer") is DispatcherTimer,
                "TimerStatistic should create a DispatcherTimer after visual attachment.",
                failures);
        }

        Expect(GetPrivateField(timerStatistic, "AtomUI.Desktop.Controls.TimerStatistic", "_timer") is null,
            "TimerStatistic should release the DispatcherTimer after visual detach.",
            failures);
    }

    private static void VerifyTimerStatisticCountdownFinish(ICollection<string> failures)
    {
        var timerStatistic = new TimerStatistic
        {
            Value           = DateTime.Now.AddMilliseconds(25),
            RefreshDuration = TimeSpan.FromMilliseconds(5)
        };
        var finishCount = 0;
        timerStatistic.CountdownFinished += (_, _) => finishCount++;

        using var realized = RealizeControl(timerStatistic);
        timerStatistic.IsVisible = false;
        Thread.Sleep(35);
        timerStatistic.IsVisible = true;
        timerStatistic.RefreshDuration = TimeSpan.FromMilliseconds(20);
        RefreshLayout(realized.Window);

        Expect(finishCount == 1,
            $"TimerStatistic countdown should finish exactly once, actual {finishCount}.",
            failures);
        Expect(GetNonPublicProperty<TimeSpan>(timerStatistic, "RemainingTime") == TimeSpan.Zero,
            $"TimerStatistic RemainingTime should stop at zero, actual {GetNonPublicProperty<TimeSpan>(timerStatistic, "RemainingTime")}.",
            failures);
    }

    private static T? GetNonPublicProperty<T>(object target, string propertyName)
    {
        var property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic);
        return property is null ? default : (T?)property.GetValue(target);
    }
}
