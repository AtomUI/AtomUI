using System.Collections.ObjectModel;
using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Controls.Data;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> WorkflowPaths()
    {
        yield return new(typeof(D.Form), "field-errors-submit-reset", Form);
        yield return new(typeof(D.ListTransfer), "transfer-keys-replace", (host, row) => TransferSelection(host, row, false));
        yield return new(typeof(D.TreeTransfer), "tree-transfer-keys-replace", (host, row) => TransferSelection(host, row, true));
        yield return new(typeof(D.Carousel), "autoplay-detach-restart", (host, row) => Carousel(host, row, null));
        yield return new(typeof(D.Carousel), "autoplay-pause-source-restart",
            (host, row) => Carousel(host, row, new MotionSource()));
        yield return new(typeof(D.Steps), "steps-reorder-current", Steps);
        yield return new(typeof(D.Timeline), "timeline-reverse-reset", Timeline);
        yield return new(typeof(D.Splitter), "collapse-reorient-replace", Splitter);
        yield return new(typeof(D.BackTopFloatButton), "scroll-retarget", (host, row) => BackTop(host, row, false));
        yield return new(typeof(D.BackTopFloatButton), "scroll-retarget-remove-together", (host, row) => BackTop(host, row, true));
        yield return new(typeof(D.BackTopFloatButton), "scroll-reuse-same-viewer", ReuseViewer);
        yield return new(typeof(D.BackTopFloatButton), "scroll-button-reattach", ReattachBackTop);
        yield return new(typeof(D.ScrollViewer), "removed-sibling-control",
            (host, row) => Sibling(host, row, true), Subject: typeof(Border));
        yield return new(typeof(D.ScrollViewer), "removed-sibling-after-frame",
            (host, row) => Sibling(host, row, false), Subject: typeof(Border));
        yield return new(typeof(D.ContextMenu), "context-menu-reopen-detach", ContextMenu);
        yield return new(typeof(D.ToolTip), "tip-replace-dismiss", Tip);
    }

    private static async Task Form(DemoWindow host, Observation row)
    {
        var input = new D.LineEdit();
        var field = new D.FormItem { FieldName = "name", InitialValue = "Alice", Content = input };
        var submit = new D.SubmitButton { Content = "Save" };
        var reset = new D.ResetButton { Content = "Reset" };
        var actions = new D.FormActionsItem { Content = new StackPanel { Children = { submit, reset } } };
        var form = new D.Form { Items = { field, actions } };
        var submissions = 0;
        var resets = 0;
        form.Submitted += (_, _) => submissions++;
        form.ResetCompleted += (_, _) => resets++;
        await Mount(host, form);
        row.Check(input.IsLoaded && submit.IsLoaded && reset.IsLoaded, "form controls missing");
        input.Text = "Bob";
        await Program.Frame(host);
        form.SetFieldErrors("name", ["Already taken"]);
        row.Check(form.IsFormValid == false, $"synchronous external error {field.ValidateStatus}");
        await Program.Frame(host);
        row.Check(form.IsFormValid == false, $"external error after frame {field.ValidateStatus}");
        row.Tree(form);
        form.ClearFieldErrors("name");
        await form.ValidateAsync(CancellationToken.None);
        submit.RaiseEvent(new RoutedEventArgs(D.SubmitButton.SubmitEvent));
        await Program.Until(() => submissions == 1, TimeSpan.FromSeconds(2));
        reset.RaiseEvent(new RoutedEventArgs(D.ResetButton.ResetEvent));
        await Program.Frame(host);
        row.Check(resets == 1 && input.Text == "Alice", "reset did not restore the field");
        form.Items.Remove(field);
        form.SetFieldErrors("name", ["Old name"]);
        await Program.Frame(host);
        row.Check(!input.IsLoaded && !field.IsValidating, "field still active after removal");
    }

    private static async Task TransferSelection(DemoWindow host, Observation row, bool tree)
    {
        var source = new ObservableCollection<IItemKey>();
        for (var i = 0; i < 6; i++)
        {
            var key = "id" + i;
            source.Add(tree ? new D.TreeItemNode { Header = key, ItemKey = key }
                            : new ListItemData { Content = key, ItemKey = key });
        }
        D.AbstractTransfer view = tree ? new D.TreeTransfer() : new D.ListTransfer();
        var targets = new ObservableCollection<EntityKey> { "id1" };
        view.ItemsSource = source;
        view.TargetKeys = targets;
        view.SelectedKeys = new ObservableCollection<EntityKey> { "id2" };
        view.IsFilterEnabled = true;
        await Mount(host, view);
        row.Check(view.GetVisualDescendants().OfType<D.TransferListView>().Any(), "missing target list");
        row.Tree(view);
        targets.Add("id2");
        await Program.Frame(host);
        row.Check(view.TargetKeys?.Count == 2, "target migration");
        view.TargetKeys = new ObservableCollection<EntityKey> { "id4" };
        targets.Clear();
        await Program.Frame(host);
        row.Check(view.TargetKeys?.Count == 1, "previous target collection is still applied");
        view.ItemsSource = null;
        await Program.Frame(host);
        row.Keep(targets);
        row.Keep(source);
    }

    private static async Task Carousel(DemoWindow host, Observation row, MotionSource? source)
    {
        var carousel = new D.Carousel
        {
            AutoPlaySpeed = TimeSpan.FromMilliseconds(180),
            IsAutoPlay = true,
            Items = { new D.CarouselPage { Content = "First" }, new D.CarouselPage { Content = "Second" },
                      new D.CarouselPage { Content = "Third" } }
        };
        if (source is not null)
        {
            MotionActivity.SetSource(carousel, source);
            row.Keep(source);
        }

        async Task WaitForAdvance(int initial)
        {
            // A native deactivation can occur even after the timer starts. Keep the full
            // foreground deadline across pauses, with a separate bound for regaining focus.
            var elapsed = Stopwatch.StartNew();
            var pauses = 0;
            try
            {
                while (carousel.SelectedIndex == initial)
                {
                    if (source is null && !MotionActivity.Application.IsActive)
                    {
                        elapsed.Stop();
                        pauses++;
                        host.Activate();
                        await Program.Until(() => MotionActivity.Application.IsActive, TimeSpan.FromSeconds(3));
                        elapsed.Start();
                    }
                    if (elapsed.Elapsed >= TimeSpan.FromSeconds(3))
                    {
                        throw new TimeoutException("Carousel did not advance in three seconds of activity.");
                    }
                    await Task.Delay(10);
                }
            }
            finally
            {
                var active = source?.IsActive ?? MotionActivity.Application.IsActive;
                row.State += $" {initial}->{carousel.SelectedIndex} active={active} pauses={pauses}";
            }
        }

        await Mount(host, carousel);
        row.Tree(carousel);
        await WaitForAdvance(0);
        if (source is not null)
        {
            source.Toggle();
            await Program.Frame(host);
            var paused = carousel.SelectedIndex;
            await Task.Delay(450);
            row.Check(carousel.SelectedIndex == paused, "autoplay while inactive");
            source.Toggle();
            await WaitForAdvance(paused);
        }
        host.Samples.Children.Clear();
        await Program.Frame(host);
        var stopped = carousel.SelectedIndex;
        await Task.Delay(600);
        row.Check(carousel.SelectedIndex == stopped, "autoplay while detached");
        row.Check(source is null || source.Subscribers == 0, "detached motion source still subscribed");
        await Mount(host, carousel);
        await WaitForAdvance(stopped);
        carousel.IsAutoPlay = false;
        carousel.Next();
        await Program.Frame(host);
    }

    private static async Task Steps(DemoWindow host, Observation row)
    {
        var steps = new D.Steps { Items = { new D.StepsItem { Header = "Input" }, new D.StepsItem { Header = "Check" },
                                           new D.StepsItem { Header = "Finish" } } };
        await Mount(host, steps);
        steps.Current = 1;
        await Program.Frame(host);
        row.Tree(steps);
        row.Check(steps.Current == 1 && steps.ContainerFromIndex(1) is D.StepsItem, "step selection");
        steps.Items.RemoveAt(0);
        steps.Current = 0;
        await Program.Frame(host);
        row.Check(steps.Current == 0 && steps.ItemCount == 2, "steps not reindexed");
        steps.Items.Clear();
    }

    private static async Task Timeline(DemoWindow host, Observation row)
    {
        var first = new D.TimelineItem { Content = "First" };
        var last = new D.TimelineItem { Content = "Last" };
        var timeline = new D.Timeline { Items = { first, last } };
        await Mount(host, timeline);
        row.Check(first.IsLoaded && last.IsLoaded, "missing timeline items");
        row.Tree(timeline);
        timeline.IsReverse = true;
        await Program.Frame(host);
        row.Check(timeline.IsReverse && first.IsLoaded, "reversal");
        timeline.Items.Clear();
        await Program.Frame(host);
        row.Check(!first.IsLoaded && !last.IsLoaded, "old timeline items still loaded");
    }

    private static async Task Splitter(DemoWindow host, Observation row)
    {
        var left = new D.Button { Content = "Pane A" };
        var right = new D.Button { Content = "Pane B" };
        var splitter = new D.Splitter { Children = { left, right } };
        await Mount(host, splitter);
        row.Tree(splitter);
        row.Check(left.Bounds.Width > 0 && right.Bounds.Width > 0, "missing panes");
        D.Splitter.SetIsCollapsed(left, true);
        await Program.Frame(host);
        row.Check(D.Splitter.GetIsCollapsed(left), "pane collapse");
        splitter.Orientation = Orientation.Vertical;
        D.Splitter.SetIsCollapsed(left, false);
        await Program.Frame(host);
        var builds = 0;
        var model = new object();
        var pane = new ContentControl
        {
            Content = model,
            ContentTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<object>((_, _) =>
            {
                builds++;
                return new TextBlock { Text = "Template view" };
            })
        };
        D.Splitter.SetIsContentReleasedOnCollapse(pane, true);
        splitter.Children[0] = pane;
        await Program.Frame(host);
        var retired = new Observation(typeof(D.Splitter).FullName!, "collapsed-view", 0);
        TrackPaneView(pane, retired);
        D.Splitter.SetIsCollapsed(pane, true);
        await Program.Frame(host);
        row.Check(builds == 1 && pane.Presenter?.Child is Panel && ReferenceEquals(model, pane.Content),
            "collapse must detach the view and retain its data");
        if (!Program.Natural)
        {
            await Observation.Collect(host, [retired]);
            row.Check(retired.Survivors() == 0, "collapsed view survived on the live splitter");
        }
        D.Splitter.SetIsCollapsed(pane, false);
        await Program.Frame(host);
        row.Check(builds == 2 && pane.Presenter?.Child is TextBlock, "expansion must build a fresh view");
        row.Track(pane);
        splitter.Children[0] = new D.TextArea { Text = "Replacement" };
        await Program.Frame(host);
        row.Check(!left.IsLoaded && right.Bounds.Height > 0, "pane replacement");
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void TrackPaneView(ContentControl pane, Observation row)
    {
        row.Track(pane.GetVisualDescendants().OfType<TextBlock>().Single());
    }

    private static async Task BackTop(DemoWindow host, Observation row, bool sameTurn)
    {
        var a = new D.ScrollViewer { Height = 180, Content = new Border { Height = 1600 } };
        var b = new D.ScrollViewer { Height = 180, Content = new Border { Height = 1600 } };
        var back = new D.BackTopFloatButton { Target = a, VisibilityHeight = 50 };
        var stack = new StackPanel { Children = { a, b, back } };
        await Mount(host, stack);
        a.ScrollToEnd();
        await Program.Frame(host);
        row.Check(a.Offset.Y > 50, "source not scrolled");
        back.Target = b;
        b.ScrollToEnd();
        a.ScrollToHome();
        await Program.Frame(host);
        row.Check(b.Offset.Y > 50 && back.Target == b, "scroll target replacement");
        row.Tree(back);
        stack.Children.Remove(back);
        b.ScrollToHome();
        if (!sameTurn)
        {
            await Program.Frame(host);
            await Program.Frame(host);
        }
        row.Keep(a);
        row.Keep(b);
    }

    private static async Task Sibling(DemoWindow host, Observation row, bool sameTurn)
    {
        var scrolling = new Avalonia.Controls.ScrollViewer { Height = 180, Content = new Border { Height = 1600 } };
        var peer = new Border { Width = 48, Height = 48, Background = Avalonia.Media.Brushes.Blue };
        var stack = new StackPanel { Children = { scrolling, peer } };
        await Mount(host, stack);
        scrolling.ScrollToEnd();
        await Program.Frame(host);
        row.Check(scrolling.Offset.Y > 50 && peer.IsLoaded, "comparison did not render");
        row.Track(peer);
        stack.Children.Remove(peer);
        scrolling.ScrollToHome();
        if (!sameTurn)
        {
            await Program.Frame(host);
            await Program.Frame(host);
        }
        row.Keep(scrolling);
    }

    private static async Task ReattachBackTop(DemoWindow host, Observation row)
    {
        var viewer = new D.ScrollViewer { Height = 180, Content = new Border { Height = 1600 } };
        var button = new D.BackTopFloatButton { Target = viewer, VisibilityHeight = 20 };
        var panel = new StackPanel { Children = { viewer, button } };
        await Mount(host, panel);
        viewer.ScrollToEnd();
        await Program.Frame(host);
        host.Samples.Children.Remove(panel);
        await Mount(host, panel);
        row.Check(button.IsLoaded && button.GetVisualParent() == panel, "whole panel did not reattach");
        panel.Children.Remove(button);
        panel.Children.Add(button);
        await Program.Frame(host);
        var surface = button.GetVisualDescendants().OfType<Panel>().Single(p => p.Name == "PART_VisibilityRoot");
        viewer.ScrollToHome();
        await Program.Frame(host);
        row.Check(!Animations.Motion.GetIsVisible(surface), "reattached button ignored scroll to top");
        viewer.ScrollToEnd();
        await Program.Frame(host);
        row.Check(button.IsLoaded && viewer.Offset.Y > 20 && Animations.Motion.GetIsVisible(surface),
            "reattached button ignored scroll to bottom");
        row.Tree(button);
        panel.Children.Remove(button);
        host.Samples.Children.Clear();
        panel.Children.Remove(viewer);
        row.Keep(viewer);
    }

    private static async Task ReuseViewer(DemoWindow host, Observation row)
    {
        var viewer = new D.ScrollViewer { Height = 180, Content = new Border { Height = 1600 } };
        for (var n = 0; n < 20; n++)
        {
            var back = new D.BackTopFloatButton { Target = viewer, VisibilityHeight = 20 };
            var panel = new StackPanel { Children = { viewer, back } };
            await Mount(host, panel);
            viewer.ScrollToEnd();
            await Program.Frame(host);
            row.Check(viewer.Offset.Y > 20 && back.IsLoaded, "scroll target inactive");
            row.Track(back);
            panel.Children.Remove(back);
            viewer.ScrollToHome();
            host.Samples.Children.Clear();
            panel.Children.Remove(viewer);
            await Program.Frame(host);
        }
        row.Keep(viewer);
    }

    private static async Task ContextMenu(DemoWindow host, Observation row)
    {
        var anchor = new D.Button { Content = "Context" };
        var menu = new D.ContextMenu { Items = { new D.MenuItem { Header = "Copy" }, new D.MenuSeparator(),
                                                 new D.MenuItem { Header = "Paste" } } };
        anchor.ContextMenu = menu;
        await Mount(host, anchor);
        menu.Open(anchor);
        await Program.Until(() => menu.IsOpen && menu.IsLoaded, TimeSpan.FromSeconds(2));
        row.Tree(menu);
        menu.Close();
        await Program.Until(() => !menu.IsOpen, TimeSpan.FromSeconds(2));
        menu.Open(anchor);
        await Program.Frame(host);
        row.Check(menu.IsOpen, "menu failed to reopen");
        host.Samples.Children.Clear();
        await Program.Frame(host);
        row.Check(!menu.IsOpen, "menu survived target detach");
        row.Track(anchor);
    }

    private static async Task Tip(DemoWindow host, Observation row)
    {
        var anchor = new D.Button { Content = "Information" };
        var tip = new D.ToolTip { Content = "First" };
        D.ToolTip.SetTip(anchor, tip);
        await Mount(host, anchor);
        D.ToolTip.SetIsOpen(anchor, true);
        await Program.Until(() => tip.IsLoaded, TimeSpan.FromSeconds(2));
        row.Tree(tip);
        D.ToolTip.SetIsOpen(anchor, false);
        await Program.Until(() => !tip.IsLoaded, TimeSpan.FromSeconds(2));
        var second = new D.ToolTip { Content = "Second" };
        D.ToolTip.SetTip(anchor, second);
        D.ToolTip.SetIsOpen(anchor, true);
        await Program.Until(() => second.IsLoaded, TimeSpan.FromSeconds(2));
        row.Tree(second);
        D.ToolTip.SetIsOpen(anchor, false);
        D.ToolTip.SetTip(anchor, null);
        row.Keep(anchor);
    }
}
