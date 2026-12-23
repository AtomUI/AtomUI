using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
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
        yield return new(typeof(DeferredContentControl), "viewport-retain-replace-detach", DeferredContent);
        yield return new(typeof(AsyncImage), "lazy-viewport-detach-reenter", LazyImage);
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

    private sealed class DeferredRoot : Border, IDisposable
    {
        internal int Releases { get; private set; }

        public void Dispose() => Releases++;
    }

    private static async Task DeferredContent(DemoWindow host, Observation row)
    {
        var builds = 0;
        var target = new DeferredContentControl
        {
            Height = 60,
            ContentTemplate = new FuncTemplate<Control>(() =>
            {
                builds++;
                return new DeferredRoot { Child = new D.Button { Content = "Preview" } };
            })
        };
        var parent = new Border { Child = target };
        var stack = new StackPanel { Children = { new Border { Height = 240 }, parent } };
        var scroll = new ScrollViewer { Height = 120, Content = stack };
        await Mount(host, scroll);
        row.Track(target);
        row.Check(builds == 0, "created outside viewport");

        scroll.Offset = new Vector(0, 240);
        await Program.Until(() => target.Content is DeferredRoot { IsLoaded: true });
        var first = (DeferredRoot)target.Content!;
        row.Tree(first);
        parent.IsVisible = false;
        await Program.Frame(host);
        row.Check(target.Content == first && first.Releases == 0, "hidden content was discarded");
        parent.IsVisible = true;
        target.ContentTemplate = new FuncTemplate<Control>(() => new DeferredRoot());
        row.Check(first.Releases == 1 && first.Parent is null, "old template root still owned");
        scroll.Offset = new Vector(0, 240);
        await Program.Until(() => target.Content is DeferredRoot { IsLoaded: true });
        var second = (DeferredRoot)target.Content!;
        row.Track(second);
        parent.Child = null;
        row.Check(second.Releases == 1 && first.Releases == 1 && target.Content is null, "detach release count");
        parent.IsVisible = false;
        parent.IsVisible = true;
        await Program.Frame(host);
        row.Check(builds == 1 && target.Content is null, "observer survived detach");
        row.Keep(scroll);
    }

    private static async Task LazyImage(DemoWindow host, Observation row)
    {
        var image = new AsyncImage { Width = 64, Height = 64, IsLazy = true, Source = new BytesImageSource(SampleImage()) };
        var parent = new Border { IsVisible = false, Child = image };
        var container = new Grid { Children = { parent } };
        await Mount(host, container);
        row.Track(image);
        row.Check(image.LoadState == ImageLoadState.Idle, "loaded under hidden ancestor");
        parent.Child = null;
        parent.IsVisible = true;
        await Program.Frame(host);
        row.Check(!image.IsImageLoading && !image.IsImageLoaded, "detached lazy image started");
        parent.Child = image;
        await Program.Until(() => image.IsImageLoaded);
        parent.Child = null;
        row.Check(!image.IsImageLoaded && !image.IsImageLoading, "image not released");
        row.Keep(container);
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
