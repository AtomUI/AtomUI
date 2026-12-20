using AtomUI.Controls;
using AtomUI.Controls.Commons;
using Avalonia.Controls;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private sealed class MotionSource : IMotionActivitySource
    {
        public bool IsActive { get; private set; } = true;
        public event EventHandler? IsActiveChanged;
        internal int Subscribers => IsActiveChanged?.GetInvocationList().Length ?? 0;

        internal void Toggle()
        {
            IsActive = !IsActive;
            IsActiveChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private static IEnumerable<Scenario> ActivityPaths()
    {
        yield return ChangeSource(() => new D.Carousel
        {
            IsAutoPlay = true, AutoPlaySpeed = TimeSpan.FromMilliseconds(180),
            Items = { new D.CarouselPage { Content = "First" }, new D.CarouselPage { Content = "Next" } }
        });
        yield return ChangeSource(() => new D.MarqueeLabel { Width = 140, Text = new string('A', 100) });
        yield return ChangeSource(() => new D.SpinIndicator());
        yield return ChangeSource(() => new D.Skeleton { IsLoading = true, IsShimmerEnabled = true });
        yield return ChangeSource(() => new D.ProgressBar { IsIndeterminate = true });
        yield return ChangeSource(() => new D.CircleProgress { IsIndeterminate = true });
        yield return ChangeSource(() => new D.DashboardProgress { IsIndeterminate = true });
        yield return ChangeSource(() => new D.StepsProgressBar { IsIndeterminate = true });
        yield return ChangeSource(() => new D.ToggleSwitch(), toggle => toggle.IsLoading = true);
        yield return ChangeSource(() => new D.TabControl
        {
            IsIndicatorLengthAnimated = true,
            Items = { new D.TabItem { Header = "One", Content = "A" }, new D.TabItem { Header = "Two", Content = "B" } }
        }, tabs => tabs.SelectedIndex = 1);
        yield return ChangeSource(() => new TextShimmer { Text = "Working", IsActive = true, IsMotionEnabled = true });
        yield return ChangeSource(() => new TextMorph { Text = "Start", IsMotionEnabled = true }, t => t.Text = "Finish");
        yield return ChangeSource(() => new TextReveal { Text = "Reveal", IsMotionEnabled = true }, t => t.Replay());
    }

    private static Scenario ChangeSource<T>(Func<T> create, Action<T>? start = null) where T : Control =>
        new(typeof(T), "motion-source-swap-detach", async (host, row) =>
        {
            var first = new MotionSource();
            var second = new MotionSource();
            var target = create();
            var scope = new Border { Child = target };
            MotionActivity.SetSource(scope, first);
            await Mount(host, scope);
            start?.Invoke(target);
            await Program.Frame(host);
            row.Tree(target);
            row.Check(first.Subscribers > 0, "first source unused");
            row.State = $"initial {first.Subscribers}";
            // A disabled source ends one-shot text effects. Transfer their running session first.
            MotionActivity.SetSource(scope, second);
            await Program.Frame(host);
            row.Check(first.Subscribers == 0 && second.Subscribers > 0, "motion source transfer");
            first.Toggle();
            second.Toggle();
            await Program.Frame(host);
            row.State += $", paused {second.Subscribers}";
            scope.Child = null;
            await Program.Frame(host);
            row.Check(!target.IsLoaded && second.Subscribers == 0 && first.Subscribers == 0, "live after detach");
            second.Toggle();
            await Program.Frame(host);
            row.Check(second.Subscribers == 0, "detached animation restarted");
            row.Keep(first);
            row.Keep(second);
        });
}
