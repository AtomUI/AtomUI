using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> LayoutPaths()
    {
        yield return new(typeof(AdaptiveLayout), "pane-collapse-restore", Adaptive);
        yield return new(typeof(Row), "span-reorder-reparent", GridRow);
        yield return new(typeof(D.Space), "wrap-reparent-compact", Spaces);
        yield return new(typeof(D.Masonry), "column-reflow-remove", Tiles);
        yield return new(typeof(D.Descriptions), "item-subscription-replace", Details);
        yield return new(typeof(D.Breadcrumb), "separator-replace-clear", Crumbs);
        yield return new(typeof(D.AvatarGroup), "overflow-regroup", Avatars);
        yield return new(typeof(D.Card), "actions-grid-loading", Cards);
        yield return new(typeof(D.BorderBeam), "motion-stop-restart", Beam);
        yield return new(typeof(Splash), "indeterminate-to-determinate", SplashProgress);
        yield return new(typeof(D.Skeleton), "placeholder-replace", Skeletons);
        yield return new(typeof(D.DotBadge), "badge-retarget", Badges);
        yield return new(typeof(ScopeAwareOverlayLayer), "layer-host-release", Layers);
    }

    private static async Task Adaptive(DemoWindow host, Observation row)
    {
        var full = new D.GroupBox { HeaderTitle = "Details", Content = "Full" };
        var compact = new SimpleButton { Content = "Short" };
        var pane = new AdaptivePane { RevealWidth = 420, CompactRevealWidth = 100, Content = full, CompactContent = compact };
        var layout = new AdaptiveLayout { Width = 680, Children = { pane } };
        await Mount(host, layout);
        var original = pane.ContentState;
        row.Tree(layout);
        layout.Width = 240;
        await Program.Frame(host);
        row.Check(pane.ContentState != original && compact.IsLoaded, "compact pane missing");
        row.Track(compact);
        layout.Width = 680;
        await Program.Frame(host);
        row.Check(pane.ContentState == original && full.IsLoaded, "pane not restored");
        layout.Children.Clear();
    }

    private static async Task GridRow(DemoWindow host, Observation row)
    {
        var first = new Col { Span = 8, Content = new D.TextBlock { Text = "A" } };
        var second = new Col { Span = 16, Content = new D.TextBlock { Text = "B" } };
        var grid = new Row { Width = 720, Children = { first, second } };
        await Mount(host, grid);
        row.Tree(grid);
        row.Check(first.Bounds.Width > 0 && first.Bounds.Width < second.Bounds.Width, "span ratio");
        first.Span = 16;
        second.Span = 8;
        first.Order = 2;
        await Program.Frame(host);
        row.Check(first.Bounds.Width > second.Bounds.Width, "column update");
        grid.Children.Clear();
        var flex = new AtomUI.Controls.FlexPanel { ColumnSpacing = 18, Children = { first, new D.VerticalSeparator(), second } };
        await Mount(host, flex);
        row.Tree(flex);
        row.Check(first.Parent == flex && second.IsLoaded, "column reparent");
        flex.Children.Remove(first);
        grid.Children.Clear();
    }

    private static async Task Spaces(DemoWindow host, Observation row)
    {
        var input = new D.LineEdit { Text = "atomui.net", Width = 240 };
        var space = new D.Space { Width = 260, IsWrap = true, Children = { input, new D.Button { Content = "Open" } } };
        await Mount(host, space);
        row.Tree(space);
        row.Check(input.IsLoaded && space.Children[1].Bounds.Y > input.Bounds.Y, "wrap did not occur");
        space.Orientation = Orientation.Vertical;
        space.Children.Remove(input);
        var prefix = new D.CompactSpaceAddOn { Content = "https://" };
        var compact = new D.CompactSpace { Children = { prefix, input, new D.Button { Content = "Go" }, new D.CompactSpaceFiller() } };
        await Mount(host, compact);
        row.Check(input.IsLoaded && prefix.IsLoaded, "input lost during slot transfer");
        row.Tree(compact);
        compact.Orientation = Orientation.Vertical;
        compact.Children.Remove(input);
        await Program.Frame(host);
        row.Check(!input.IsLoaded, "compact slot retained input");
        compact.Children.Clear();
    }

    private static async Task Tiles(DemoWindow host, Observation row)
    {
        var tiles = new ObservableCollection<string>(Enumerable.Range(0, 24).Select(i => $"Tile {i}"));
        var masonry = new D.Masonry { ColumnCount = 3, ItemsSource = tiles };
        await Mount(host, masonry);
        row.Tree(masonry);
        row.Check(masonry.GetLayoutSnapshot()?.Count == 24, "missing initial layout");
        tiles.Move(3, 1);
        tiles.RemoveAt(5);
        masonry.ColumnCount = 2;
        await Program.Frame(host);
        row.Check(masonry.GetLayoutSnapshot()?.Count == 23, "stale layout snapshot");
        tiles.Clear();
        row.Keep(tiles);
    }

    private static async Task Details(DemoWindow host, Observation row)
    {
        var item = new D.DescriptionItem { Label = "Name", Content = "Alice" };
        var current = new D.DescriptionItem { Label = "Name", Content = "Bob" };
        var details = new D.Descriptions { Items = { item }, Header = "Account" };
        await Mount(host, details);
        row.Tree(details);
        item.Content = "Updated";
        await Program.Frame(host);
        row.Check(details.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "Updated"), "item update");
        details.Items[0] = current;
        details.Layout = Orientation.Vertical;
        item.Content = "Stale";
        await Program.Frame(host);
        row.Check(details.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "Bob"), "replacement item");
        row.Keep(item);
    }

    private static async Task Crumbs(DemoWindow host, Observation row)
    {
        var home = new D.BreadcrumbItem { Content = "Home" };
        var next = new D.BreadcrumbItem { Content = "Settings" };
        var crumbs = new D.Breadcrumb { Separator = "/", Items = { home, next } };
        await Mount(host, crumbs);
        row.Tree(crumbs);
        row.Check(home.IsLoaded && next.IsLoaded, "path not mounted");
        crumbs.Separator = "›";
        crumbs.Items.Remove(next);
        await Program.Frame(host);
        row.Check(!next.IsLoaded && crumbs.ItemCount == 1, "truncated breadcrumb");
        crumbs.Items.Clear();
    }

    private static async Task Avatars(DemoWindow host, Observation row)
    {
        var group = new D.AvatarGroup { MaxVisibleCount = 2 };
        foreach (var label in new[] { "Alice", "Bob", "Chen", "Dan" })
        {
            group.Children.Add(new Avatar { Text = label });
        }
        await Mount(host, group);
        group.IsPopupPinnedOpen = true;
        await Program.Frame(host);
        row.Tree(group);
        group.IsPopupPinnedOpen = false;
        group.MaxVisibleCount = 4;
        await Program.Frame(host);
        row.Check(group.GetVisualDescendants().OfType<Avatar>().Count() >= 4, "overflow items not restored");
        group.Children.Clear();
    }

    private static async Task Cards(DemoWindow host, Observation row)
    {
        var meta = new D.CardMetaContent { Header = "Owner", Avatar = new Avatar { Text = "A" }, Content = "Account" };
        var action = new D.CardActionButton();
        var card = new D.Card { Header = "Overview", Content = meta, Actions = { action } };
        await Mount(host, card);
        row.Tree(card);
        row.Check(meta.IsLoaded && action.IsLoaded, "meta or actions missing");
        var tile = new D.CardGridItem { Content = "Tile" };
        var grid = new D.CardGridContent { Items = { tile } };
        card.Content = grid;
        card.Actions.Clear();
        await Program.Frame(host);
        row.Tree(grid);
        row.Check(tile.IsLoaded && !action.IsLoaded, "card grid or action replacement");
        card.IsLoading = true;
        await Program.Frame(host);
        card.IsLoading = false;
        grid.Items.Clear();
    }

    private static async Task Beam(DemoWindow host, Observation row)
    {
        var beam = new D.BorderBeam { Content = new D.Button { Content = "Preview" }, Duration = TimeSpan.FromSeconds(1) };
        await Mount(host, beam);
        row.Tree(beam);
        beam.IsMotionEnabled = false;
        await Program.Frame(host);
        beam.Count = 2;
        beam.IsMotionEnabled = true;
        await Program.Frame(host);
        row.Check(beam.IsLoaded && beam.Count == 2 && beam.IsMotionEnabled, "beam restart");
    }

    private static async Task SplashProgress(DemoWindow host, Observation row)
    {
        var splash = new Splash { Title = "Opening", IsIndeterminate = true };
        splash.Resources.MergedDictionaries.Add(new SplashDefaultTheme());
        await Mount(host, splash);
        var bar = splash.GetVisualDescendants().OfType<SplashProgressBar>().Single();
        row.Tree(splash);
        row.Check(bar.IsIndeterminate, "indeterminate progress");
        splash.IsIndeterminate = false;
        splash.Progress = 0.65;
        await Program.Frame(host);
        row.Check(!bar.IsIndeterminate && bar.Value > 0, "determinate progress");
    }

    private static async Task Skeletons(DemoWindow host, Observation row)
    {
        var panel = new StackPanel
        {
            Children = { new D.Skeleton { IsLoading = true }, new D.SkeletonAvatar(), new D.SkeletonButton(),
                         new D.SkeletonInput(), new D.SkeletonLine(), new D.SkeletonImage(), new D.SkeletonTitle(),
                         new D.SkeletonParagraph(), new D.SkeletonNode { Content = "Custom" } }
        };
        await Mount(host, panel);
        row.Tree(panel);
        row.Check(panel.Children.All(c => c.IsLoaded), "placeholder not mounted");
        ((D.Skeleton)panel.Children[0]).IsLoading = false;
        await Program.Frame(host);
        panel.Children.Clear();
        panel.Children.Add(new D.TextBlock { Text = "Ready" });
        await Program.Frame(host);
    }

    private static async Task Badges(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "Messages" };
        var second = new D.Button { Content = "Inbox" };
        var dot = new D.DotBadge { DecoratedTarget = first, IsBadgeVisible = true };
        var ribbon = new D.RibbonBadge { Text = "Hot" };
        var panel = new StackPanel { Children = { dot, ribbon } };
        await Mount(host, panel);
        row.Tree(panel);
        dot.DecoratedTarget = second;
        dot.IsBadgeVisible = false;
        await Program.Frame(host);
        row.Check(dot.DecoratedTarget == second && !dot.IsBadgeVisible, "badge retarget");
        dot.IsBadgeVisible = true;
        ribbon.Text = "New";
        await Program.Frame(host);
        dot.DecoratedTarget = null;
    }

    private static async Task Layers(DemoWindow host, Observation row)
    {
        var anchor = new D.Button { Content = "Anchor" };
        var adorners = new ScopeAwareAdornerLayer { LayerHost = anchor };
        var overlays = new ScopeAwareOverlayLayer { LayerHost = anchor };
        var panel = new Panel { Children = { anchor, adorners, overlays } };
        await Mount(host, panel);
        row.Tree(panel);
        row.Check(overlays.IsLoaded && adorners.IsLoaded, "layers not mounted");
        adorners.LayerHost = null;
        overlays.LayerHost = null;
        panel.Children.Clear();
        await Program.Frame(host);
        row.Check(!anchor.IsLoaded && !overlays.IsLoaded && !adorners.IsLoaded, "layer detach");
    }
}
