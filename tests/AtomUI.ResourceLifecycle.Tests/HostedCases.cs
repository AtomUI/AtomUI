using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Controls.Primitives;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> HostedPaths()
    {
        yield return MoveDemo("feedback-revalidate", () => new FormValidateFeedback
            { ErrorFeedback = "Missing", SuccessFeedback = "Complete" },
            (x, b) => x.ValidateStatus = b ? FormValidateStatus.Success : FormValidateStatus.Error,
            (x, b) => (x.ValidateStatus == FormValidateStatus.Success) == b);
        yield return MoveDemo("separator-retitle", () => new D.Separator(),
            (x, b) => x.Title = Label(b), (x, b) => x.Title == Label(b));
        yield return MoveDemo("vertical-separator-resize", () => new D.VerticalSeparator { Height = 26 },
            (x, b) => x.Height = b ? 48 : 16, (x, b) => x.Bounds.Height == (b ? 48 : 16));
        yield return SwapContent(() => new D.FlyoutHost());
        yield return CommandDemo(() => new D.FloatButton { Icon = new HomeOutlined() });
        yield return MoveDemo("floating-icon-replace", () => new D.FloatButtonHost(),
            (x, b) => x.Icon = b ? new HomeOutlined() : new CheckOutlined(),
            (x, b) => x.Icon is { } icon && (icon is HomeOutlined) == b);
        yield return MoveDemo("candidate-selection-reparent",
            () => new D.Primitives.CandidateList { Items = { "Berlin", "Paris" } },
            (x, b) => x.SelectedIndex = b ? 1 : 0, (x, b) => x.SelectedIndex == (b ? 1 : 0));
        yield return MoveDemo("time-cell-selection-reparent", () => new D.TimeViewCell { Content = "09" },
            (x, b) => x.IsSelected = b, (x, b) => x.IsSelected == b);
        yield return new(typeof(D.CardGridContent), "card-tiles-replace", CardTiles);
        yield return new(typeof(D.CompactSpaceFiller), "compact-insert-remove", CompactFiller);
        yield return new(typeof(D.DataGridRowsPresenter), "grid-viewport-replace", GridViewport);
        yield return new(typeof(OptionButtonGroupChrome), "option-chrome-rebuild", OptionsChrome);
        yield return new(typeof(ScopeAwareAdornerLayer), "adorner-host-retarget", AdornerTargets);
        yield return new(typeof(D.WindowTitleBar), "chrome-resize-reopen", ChromeResize);
        yield return new(typeof(D.BackTopFloatButtonHost), "floating-retarget-scroll", FloatingRetarget);
        yield return new(typeof(D.RibbonBadge), "ribbon-swap-decorated-target", RibbonTargets);
        yield return new(typeof(D.SliderThumb), "range-handles-retire", RetireThumbs);
        yield return new(typeof(D.FormItem), "field-identity-reuse", ReuseField);
        yield return new(typeof(D.TreeViewItem), "tree-collapse-clear", ResetTree);
        yield return new(typeof(D.TabItem), "tab-move-selection", MoveTab);
        yield return new(typeof(D.CollapseItem), "item-toggle-remove", RemoveExpanded);
        yield return new(typeof(D.TransferListView), "transfer-items-reset", (host, row) => TransferReset(host, row, false));
        yield return new(typeof(D.TransferTreeView), "transfer-items-reset", (host, row) => TransferReset(host, row, true));
        yield return new(typeof(D.MessageCard), "message-close-twice", (host, row) => CloseFeedback(host, row, false));
        yield return new(typeof(D.NotificationCard), "notification-close-twice", (host, row) => CloseFeedback(host, row, true));
        yield return new(typeof(D.MenuFlyoutPresenter), "menu-retarget-while-closed", RetargetMenu);
        yield return new(typeof(D.TourStep), "tour-retarget-step", RetargetTour);
        yield return PickerPart<D.DateViewer>(() => new D.DatePicker());
        yield return PickerPart<D.RangeDateViewer>(() => new D.RangeDatePicker());
        yield return PickerPart<D.CascaderView>(() => new D.Cascader
        {
            OptionsSource = [new D.BindableCascaderOption { Header = "North", ItemKey = "n" }]
        });
    }

    private static async Task CardTiles(DemoWindow host, Observation row)
    {
        var old = new D.CardGridItem { Content = "Old" };
        var next = new D.CardGridItem { Content = "Replacement" };
        var grid = new D.CardGridContent { Items = { old } };
        await Mount(host, grid);
        row.Check(old.IsLoaded, "tile never loaded");
        row.Tree(grid);
        grid.Items[0] = next;
        grid.IsHoverable = !grid.IsHoverable;
        await Program.Frame(host);
        row.Check(!old.IsLoaded && next.IsLoaded, "tile did not leave the grid");
        row.Track(next);
        grid.Items.Clear();
    }

    private static async Task CompactFiller(DemoWindow host, Observation row)
    {
        var filler = new D.CompactSpaceFiller();
        var compact = new D.CompactSpace { Children = { new D.LineEdit(), new D.Button(), filler } };
        await Mount(host, compact);
        row.Track(filler);
        row.Check(filler.IsLoaded, "missing filler");
        compact.Children.Remove(filler);
        compact.Orientation = Orientation.Vertical;
        await Program.Frame(host);
        row.Check(!filler.IsLoaded, "compact layout kept filler");
        row.Keep(compact);
    }

    private static async Task GridViewport(DemoWindow host, Observation row)
    {
        var grid = MakeGrid(row);
        using var source = grid.ItemsSource as IDisposable;
        await Mount(host, grid);
        await Program.Until(() => grid.GetVisualDescendants().OfType<D.DataGridCell>().Any(c => c.IsLoaded));
        var first = grid.GetVisualDescendants().OfType<D.DataGridRowsPresenter>().Single();
        row.Tree(grid);
        grid.Height = 110;
        grid.Columns.Add(new D.DataGridTextColumn { Header = "Temporary" });
        await Program.Frame(host);
        row.Check(first.IsLoaded && first.GetVisualDescendants().OfType<D.DataGridRow>().Any(), "viewport empty");
        grid.Columns.RemoveAt(1);
        grid.ItemsSource = null;
        await Program.Frame(host);
        host.Samples.Children.Remove(grid);
        var next = MakeGrid(row);
        using var second = next.ItemsSource as IDisposable;
        await Mount(host, next);
        row.Check(!first.IsLoaded && next.GetVisualDescendants().OfType<D.DataGridCell>().Any(c => c.IsLoaded),
            "old viewport still active or new viewport empty");
        row.Tree(next);
        next.ItemsSource = null;
    }

    private static async Task OptionsChrome(DemoWindow host, Observation row)
    {
        var group = new D.OptionButtonGroup
        {
            Items = { new D.OptionButton { Content = "A" }, new D.OptionButton { Content = "B" } }
        };
        await Mount(host, group);
        group.SelectedIndex = 1;
        var chrome = group.GetVisualDescendants().OfType<OptionButtonGroupChrome>().First();
        row.Track(chrome);
        group.Items.RemoveAt(1);
        group.Orientation = Orientation.Vertical;
        group.SelectedIndex = 0;
        await Program.Frame(host);
        row.Check(group.SelectedIndex == 0 && group.GetVisualDescendants().OfType<OptionButtonGroupChrome>().Any(),
            "chrome lost on selection change");
        row.Tree(group);
    }

    private static async Task AdornerTargets(DemoWindow host, Observation row)
    {
        var old = new D.Button { Content = "Old" };
        var current = new D.Button { Content = "Current" };
        var layer = new ScopeAwareAdornerLayer { LayerHost = old };
        await Mount(host, old);
        await Mount(host, current);
        await Mount(host, layer);
        layer.LayerHost = current;
        old.Width = 120;
        await Program.Frame(host);
        row.Check(layer.LayerHost == current, "old host reclaimed layer");
        row.Tree(layer);
        layer.LayerHost = null;
        row.Keep(old);
        row.Keep(current);
    }

    private static async Task ChromeResize(DemoWindow host, Observation row)
    {
        var child = new D.Window { Width = 500, Height = 340, Title = "Opening", Content = new D.Button() };
        try
        {
            child.Show(host);
            await Program.Frame(child);
            var bar = child.GetVisualDescendants().OfType<D.WindowTitleBar>().First();
            row.Tree(child);
            child.Title = "Resized";
            child.Width = 890;
            child.Hide();
            child.Show();
            await Program.Frame(child);
            row.Check(bar.IsLoaded && child.TryGetPlatformHandle() is { Handle: not 0 }, "chrome lost on reuse");
        }
        finally
        {
            child.Close();
        }
        row.Check(child.TryGetPlatformHandle() == null, "window handle not released");
    }

    private static async Task FloatingRetarget(DemoWindow host, Observation row)
    {
        var a = new D.ScrollViewer { Content = new Border { Height = 1300 }, Height = 150 };
        var b = new D.ScrollViewer { Content = new Border { Height = 1300 }, Height = 150 };
        var button = new D.BackTopFloatButtonHost { Target = a, VisibilityHeight = 5 };
        await Mount(host, new StackPanel { Children = { a, b, button } });
        a.ScrollToEnd();
        await Program.Frame(host);
        button.Target = b;
        b.ScrollToEnd();
        a.ScrollToHome();
        await Program.Frame(host);
        row.Check(b.Offset.Y > 5 && button.Target == b, "new target inactive");
        row.Tree(button);
        ((StackPanel)button.Parent!).Children.Remove(button);
        await Program.Frame(host);
        row.Keep(a);
        row.Keep(b);
    }

    private static async Task RibbonTargets(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "First" };
        var next = new D.Button { Content = "Next" };
        var badge = new D.RibbonBadge { DecoratedTarget = first, Text = "New" };
        await Mount(host, badge);
        row.Check(first.IsLoaded && first.GetVisualParent() == badge, "first ribbon content never mounted");
        row.Track(badge);
        badge.DecoratedTarget = next;
        first.IsVisible = false;
        await Program.Frame(host);
        row.Check(!first.IsLoaded && first.GetVisualParent() == null &&
                  badge.DecoratedTarget == next && next.IsLoaded, "ribbon target not replaced");
        badge.DecoratedTarget = null;
        row.Keep(first);
        row.Keep(next);
    }

    private static async Task RetireThumbs(DemoWindow host, Observation row)
    {
        var slider = new D.Slider { Width = 460, IsRangeMode = true, RangeValues = [15, 40, 80] };
        await Mount(host, slider);
        var thumbs = slider.GetVisualDescendants().OfType<D.SliderThumb>().Where(t => t.IsVisible).ToArray();
        row.Check(thumbs.Length == 3, "not all range handles mounted");
        row.Tree(slider);
        slider.IsRangeMode = false;
        slider.Value = 25;
        await Program.Frame(host);
        row.Check(slider.GetVisualDescendants().OfType<D.SliderThumb>().Count(t => t.IsVisible) == 1,
            "surplus range handles visible");
        slider.IsRangeMode = true;
        slider.RangeValues = [20, 55];
        await Program.Frame(host);
        row.Check(slider.GetVisualDescendants().OfType<D.SliderThumb>().Count(t => t.IsVisible) == 2,
            "range did not recover");
    }

    private static async Task ReuseField(DemoWindow host, Observation row)
    {
        var input = new D.LineEdit();
        var retired = new D.FormItem { FieldName = "value", Content = input, InitialValue = "before" };
        var actions = new D.FormActionsItem { Content = new D.SubmitButton { Content = "Save" } };
        var form = new D.Form { Items = { retired, actions } };
        await Mount(host, form);
        row.Tree(retired);
        row.Tree(actions);
        form.Items.Clear();
        await Program.Frame(host);
        var replacement = new D.FormItem { FieldName = "value", Content = new D.LineEdit(), InitialValue = "after" };
        form.Items.Add(replacement);
        await Program.Frame(host);
        form.SetFieldErrors("value", ["Rejected"]);
        await Program.Frame(host);
        row.Check(!actions.IsLoaded && !input.IsLoaded && replacement.IsLoaded && form.IsFormValid == false,
            "reused field identity did not reach its new editor");
        form.ClearFieldErrors("value");
        row.Keep(form);
    }

    private static async Task ResetTree(DemoWindow host, Observation row)
    {
        var node = new D.TreeViewItem { Header = "Parent", Items = { new D.TreeViewItem { Header = "Child" } } };
        var tree = new D.TreeView { Items = { node } };
        await Mount(host, tree);
        node.IsExpanded = true;
        await Program.Frame(host);
        row.Tree(node);
        node.IsExpanded = false;
        tree.Items.Clear();
        await Program.Frame(host);
        row.Check(!node.IsLoaded && tree.Items.Count == 0, "tree retained child");
        row.Keep(tree);
    }

    private static async Task MoveTab(DemoWindow host, Observation row)
    {
        var item = new D.TabItem { Header = "Move", Content = new D.LineEdit() };
        var a = new D.TabControl { Items = { item } };
        var b = new D.TabControl();
        await Mount(host, a);
        await Mount(host, b);
        row.Tree(item);
        a.Items.Remove(item);
        await Program.Frame(host);
        b.Items.Add(item);
        b.SelectedIndex = 0;
        await Program.Frame(host);
        row.Check(item.IsLoaded && b.SelectedItem == item && a.SelectedItem != item, "tab selection stayed in first strip");
        b.Items.Remove(item);
        await Program.Frame(host);
        row.Keep(a);
        row.Keep(b);
    }

    private static async Task RemoveExpanded(DemoWindow host, Observation row)
    {
        var item = new D.CollapseItem { Header = "Expand", Content = new D.LineEdit() };
        var list = new D.Collapse { Items = { item } };
        await Mount(host, list);
        item.IsSelected = true;
        await Program.Frame(host);
        row.Check(item.IsSelected && item.IsLoaded, "collapse did not expand");
        row.Tree(item);
        list.Items.Clear();
        await Program.Frame(host);
        row.Check(!item.IsLoaded, "expanded item still mounted");
        row.Keep(list);
    }

    private static async Task TransferReset(DemoWindow host, Observation row, bool tree)
    {
        var items = new ObservableCollection<IItemKey>();
        for (var i = 0; i < 5; i++)
        {
            var key = "key" + i;
            items.Add(tree ? new D.TreeItemNode { ItemKey = key, Header = key }
                           : new ListItemData { ItemKey = key, Content = key });
        }
        D.AbstractTransfer box = tree ? new D.TreeTransfer() : new D.ListTransfer();
        box.ItemsSource = items;
        box.TargetKeys = new ObservableCollection<EntityKey> { "key0" };
        await Mount(host, box);
        row.Tree(box);
        var old = items[1];
        items.Clear();
        await Program.Frame(host);
        items.Add(old);
        await Program.Frame(host);
        row.Check(box.IsLoaded && box.GetVisualDescendants().OfType<D.TransferListView>().Any(v => v.IsLoaded),
            "transfer views missing after reset");
        box.ItemsSource = null;
        row.Keep(items);
        row.Keep(old);
    }

    private static async Task CloseFeedback(DemoWindow host, Observation row, bool notification)
    {
        if (notification)
        {
            using var manager = new D.WindowNotificationManager(host);
            manager.Show(new D.Notification("Dismiss") { IsProgressBarEnabled = true, Expiration = TimeSpan.FromSeconds(6) });
            await Program.Frame(host);
            var card = manager.GetVisualDescendants().OfType<D.NotificationCard>().Single();
            row.Tree(card);
            card.Close();
            card.Close();
            await Program.Until(() => !card.IsLoaded, TimeSpan.FromSeconds(3));
        }
        else
        {
            using var manager = new D.WindowMessageManager(host);
            manager.Show(new D.Message("Dismiss"));
            await Program.Frame(host);
            var card = manager.GetVisualDescendants().OfType<D.MessageCard>().Single();
            row.Tree(card);
            card.Close();
            card.Close();
            await Program.Until(() => !card.IsLoaded, TimeSpan.FromSeconds(3));
        }
    }

    private static async Task RetargetMenu(DemoWindow host, Observation row)
    {
        var menu = new D.MenuFlyout { Items = { new D.MenuItem { Header = "Action" } } };
        var shown = 0;
        using var listener = Control.LoadedEvent.AddClassHandler<D.MenuFlyoutPresenter>((presenter, _) =>
        {
            shown++;
            row.Tree(presenter);
        });
        foreach (var text in new[] { "First", "Second" })
        {
            var owner = new D.Button { Content = text };
            await Mount(host, owner);
            menu.ShowAt(owner);
            await Program.Until(() => menu.IsOpen && shown == (text == "First" ? 1 : 2), TimeSpan.FromSeconds(3));
            menu.Hide();
            await Program.Until(() => !menu.IsOpen, TimeSpan.FromSeconds(3));
            host.Samples.Children.Remove(owner);
            row.Track(owner);
        }
    }

    private static async Task RetargetTour(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "First" };
        var second = new D.Button { Content = "Second" };
        await Mount(host, first);
        await Mount(host, second);
        var step = new D.TourStep { Title = "Hint", Target = first };
        var tour = new D.Tour { Steps = { step } };
        await Mount(host, tour);
        tour.ShowTour();
        await Program.Frame(host);
        row.Track(step);
        step.Target = second;
        await Program.Frame(host);
        row.Check(tour.IsOpen && step.Target == second, "tour target switch failed");
        tour.HideTour();
        tour.Steps.Clear();
        row.Keep(first);
        row.Keep(second);
    }

    private static Scenario PickerPart<T>(Func<Control> create) where T : Control =>
        new(typeof(T), "picker-part-open-retire", async (host, row) =>
        {
            var picker = create();
            await Mount(host, picker);
            T? live = null;
            using var listener = Control.LoadedEvent.AddClassHandler<T>((element, _) => live = element);
            Switch(picker, true);
            await Program.Until(() => live != null, TimeSpan.FromSeconds(3));
            row.Check(live!.IsLoaded, "picker part not visible");
            row.Tree(live);
            Switch(picker, false);
            await Program.Until(() => !live.IsLoaded, TimeSpan.FromSeconds(3));
            row.Track(picker);
        });
}
