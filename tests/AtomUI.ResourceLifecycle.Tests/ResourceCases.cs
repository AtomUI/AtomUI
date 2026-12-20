using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

/// <summary>
/// Moves a node with a real markup anchor between two navigation owners.
/// </summary>
public partial class ResourceSample : UserControl
{
    /// <summary>
    /// Builds the original dictionary and node before owner resources are supplied.
    /// </summary>
    public ResourceSample()
    {
        InitializeComponent();
    }

    internal async Task MoveNode(DemoWindow host, Observation row)
    {
        var node = (D.NavNode)First.Items[0]!;
        row.Track(node);
        First.Resources["SampleTitle"] = "First";
        Second.Resources["SampleTitle"] = "Second";
        await Program.Frame(host);
        row.Check(Equals(node.Header, "First"), "first local lookup");
        First.Items.Clear();
        Second.Items.Add(node);
        await Program.Frame(host);
        row.Check(Equals(node.Header, "Second"), "new local lookup");
        First.Resources["SampleTitle"] = "Stale";
        row.Check(Equals(node.Header, "Second"), "stale notification");
        Second.Items.Clear();
        First.Items.Add(node);
        await Program.Frame(host);
        First.Resources["SampleTitle"] = "Current";
        row.Check(Equals(node.Header, "Current"), "reentry");
        First.Items.Clear();
        row.Keep(this);
    }
}

internal static partial class Cases
{
    private static IEnumerable<Scenario> ResourcePaths()
    {
        yield return new(typeof(D.TopNav), "markup-navnode-switch-owner", DynamicResource, Subject: typeof(D.NavNode));
        yield return new(typeof(D.TimerStatistic), "timer-detach-reattach", Timer);
        yield return new(typeof(AsyncImage), "decode-reload-replace-fallback", Image);
        yield return new(typeof(TextReveal), "animated-text-replay-interrupt", Motion);
        yield return new(typeof(D.ListBox), "recycle-scroll-reset", Virtualize);
    }

    private static async Task DynamicResource(DemoWindow host, Observation row)
    {
        var sample = new ResourceSample();
        await Mount(host, sample);
        await sample.MoveNode(host, row);
    }

    private static async Task Timer(DemoWindow host, Observation row)
    {
        var ticks = 0;
        var timer = new D.TimerStatistic
        {
            RefreshInterval = 40, Value = DateTime.Now.AddMinutes(5),
            Formatter = _ => (++ticks).ToString()
        };
        await Mount(host, timer);
        await Program.Until(() => ticks >= 3);
        row.Tree(timer);
        host.Samples.Children.Remove(timer);
        await Program.Frame(host);
        var stopped = ticks;
        await Task.Delay(180);
        row.Check(ticks == stopped, "countdown continued after detach");
        await Mount(host, timer);
        await Program.Until(() => ticks > stopped + 1);
    }

    private static async Task Image(DemoWindow host, Observation row)
    {
        var first = new BytesImageSource(SampleImage());
        var missing = new BytesImageSource(new byte[] { 18, 33, 40 });
        var image = new AsyncImage { IsLazy = false, Source = first };
        await Mount(host, image);
        await Program.Until(() => image.IsImageLoaded);
        row.Tree(image);
        image.Reload();
        image.Source = missing;
        await Program.Until(() => image.IsImageLoadFailed);
        image.FallbackSource = first;
        image.Reload();
        await Program.Until(() => image.IsImageLoaded);
        image.Source = null;
        await Program.Frame(host);
        row.Check(!image.IsImageLoading, "load still running after clear");
    }

    private static async Task Motion(DemoWindow host, Observation row)
    {
        var shimmer = new TextShimmer { Text = "Shimmer", IsActive = true };
        var morph = new TextMorph { Text = "First" };
        var reveal = new TextReveal { Text = "Reveal one" };
        var stack = new StackPanel { Children = { shimmer, morph, reveal } };
        await Mount(host, stack);
        reveal.Replay();
        morph.Text = "Second";
        await Program.Frame(host);
        shimmer.IsActive = false;
        reveal.Text = "Reveal two";
        reveal.Replay();
        morph.Text = "Third";
        shimmer.IsActive = true;
        await Program.Frame(host);
        row.Tree(stack);
        row.Check(reveal.IsLoaded && shimmer.IsActive && morph.Text == "Third", "interrupted motion state");
    }

    private static async Task Virtualize(DemoWindow host, Observation row)
    {
        var data = Enumerable.Range(0, 500).Select(n => $"Row {n}").ToArray();
        var list = new D.ListBox { Height = 220, ItemsSource = data };
        await Mount(host, list);
        row.Tree(list);
        row.Check(list.ContainerFromIndex(0) != null, "first row missing");
        list.ScrollIntoView(499);
        await Program.Until(() => list.ContainerFromIndex(499) != null);
        row.Check(list.ContainerFromIndex(0) == null, "first row not virtualized");
        list.ItemsSource = null;
        await Program.Frame(host);
        row.Check(list.ItemCount == 0, "list did not release rows");
        row.Keep(data);
    }
}
