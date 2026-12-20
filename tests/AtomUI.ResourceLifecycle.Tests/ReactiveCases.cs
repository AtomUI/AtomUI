using ReactiveUI;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private sealed class ActivationProbe : IActivatableViewModel, IDisposable
    {
        public ViewModelActivator Activator { get; } = new();

        public void Dispose() => Activator.Dispose();
    }

    private static IEnumerable<Scenario> ReactivePaths()
    {
        foreach (var path in new[] { "viewmodel-replace", "context-clear", "deactivate-reentrant" })
        {
            yield return new(typeof(D.ReactiveWindow<>), path, (host, row) => ReactiveCycle(host, row, path),
                Subject: typeof(D.ReactiveWindow<ActivationProbe>));
        }
    }

    private static async Task ReactiveCycle(DemoWindow host, Observation row, string path)
    {
        using var first = new ActivationProbe();
        using var next = new ActivationProbe();
        var events = new List<string>();
        var child = new D.ReactiveWindow<ActivationProbe>
        {
            Width = 380, Height = 200, ViewModel = first, Content = new D.TextBlock { Text = path }
        };
        using var start = first.Activator.Activated.Subscribe(_ => events.Add("start"));
        using var stop = first.Activator.Deactivated.Subscribe(_ =>
        {
            events.Add("stop");
            if (path == "deactivate-reentrant")
            {
                child.ViewModel = next;
            }
        });
        using var restart = next.Activator.Activated.Subscribe(_ => events.Add("restart"));
        using var end = next.Activator.Deactivated.Subscribe(_ => events.Add("end"));
        try
        {
            child.Show(host);
            await Program.Frame(child);
            row.Tree(child);
            row.Check(child.IsLoaded && child.DataContext == first && events.SequenceEqual(["start"]),
                "initial activation");
            if (path == "viewmodel-replace")
            {
                child.ViewModel = next;
            }
            else
            {
                child.DataContext = null;
                if (path == "context-clear")
                {
                    row.Check(child.ViewModel == null && events.SequenceEqual(["start", "stop"]), "model still active");
                    child.DataContext = next;
                }
            }
            await Program.Frame(child);
            row.Check(child.DataContext == next && child.ViewModel == next &&
                      events.SequenceEqual(["start", "stop", "restart"]), "replacement activation");
        }
        finally
        {
            child.Close();
        }
        await Program.Frame(host);
        row.Check(child.TryGetPlatformHandle() == null && !child.IsLoaded &&
                  events.SequenceEqual(["start", "stop", "restart", "end"]), "unbalanced close");
        row.Track(first);
        row.Track(next);
    }
}
