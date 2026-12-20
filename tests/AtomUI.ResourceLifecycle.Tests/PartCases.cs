using System.Collections.ObjectModel;
using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> PartPaths()
    {
        yield return new(typeof(Thumb), "capture-move-lose", ThumbCapture);
        yield return new(typeof(D.DataGridRowGroupHeader), "group-ungroup", GroupedRows);
        yield return new(typeof(D.CompactSpaceAwareAutoComplete), "compact-slot-swap", CompactInput);
        yield return new(typeof(D.ButtonSpinner), "addon-spin-toggle", Spinner);
        yield return new(typeof(D.MenuItemGroup), "menu-group-remove", MenuGroup);
        yield return new(typeof(D.SplitButton), "flyout-content-swap", SplitAction);
        yield return new(typeof(D.TreeViewFlyoutPresenter), "tree-flyout-close", TreeFlyout);
        yield return new(typeof(D.FloatableTreeView), "float-tree-reset", FloatingTree);
        yield return new(typeof(D.FloatButtonGroupHost), "float-host-retarget", FloatingHosts);
        yield return new(typeof(D.BaseTabControl), "tab-owner-selection-replace", TabOwner);
        yield return new(typeof(D.TabStrip), "tab-strip-selection", (host, row) => Strip(host, row, new D.TabStrip()));
        yield return new(typeof(D.CardTabStrip), "card-strip-selection", (host, row) => Strip(host, row, new D.CardTabStrip()));
        yield return new(typeof(D.WindowTitleBarButton), "title-action-remove-close", WindowAction);
    }

    private static async Task GroupedRows(DemoWindow host, Observation row)
    {
        var items = new ObservableCollection<DataRow>(Enumerable.Range(0, 18)
            .Select(i => new DataRow(i, i < 9 ? "North" : "South")));
        var group = new D.DataGridFieldId("location");
        var desc = D.DataGridLocalSourceDescriptor.For<DataRow>(r => D.DataGridRowKey.FromInt64(r.Id))
            .Field(group, r => r.Label, StringComparer.Ordinal, D.DataGridScalar.FromString, canGroup: true);
        using var source = D.DataGridLocalSource.Create(items, desc);
        var grid = new D.DataGrid { Height = 480, ItemsSource = source,
            Columns = { new D.DataGridTextColumn { FieldId = group, Header = "Region" } } };
        await Mount(host, grid);
        grid.Query = D.DataGridQuery.Empty.WithGroups([new D.DataGridGroup(group, D.DataGridSortDirection.Ascending)]);
        await Program.Until(() => grid.GetVisualDescendants().OfType<D.DataGridRowGroupHeader>().Any(), TimeSpan.FromSeconds(3));
        row.Tree(grid);
        grid.Query = D.DataGridQuery.Empty;
        await Program.Until(() => grid.AppliedQuery.Groups.Length == 0, TimeSpan.FromSeconds(3));
        await Program.Frame(host);
        row.Check(!grid.GetVisualDescendants().OfType<D.DataGridRowGroupHeader>().Any(h => h.IsVisible), "stale group headers");
        grid.ItemsSource = null;
        row.Keep(items);
    }

    private static async Task ThumbCapture(DemoWindow host, Observation row)
    {
        var thumb = new Thumb { Width = 50, Height = 32 };
        var started = 0;
        var moved = 0;
        var ended = 0;
        thumb.DragStarted += (_, _) => started++;
        thumb.DragDelta += (_, _) => moved++;
        thumb.DragCompleted += (_, _) => ended++;
        await Mount(host, thumb);
        row.Tree(thumb);
        var point = thumb.TranslatePoint(new Point(20, 16), host)!.Value;
        var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        thumb.RaiseEvent(new PointerPressedEventArgs(thumb, pointer, host, point, 1,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
            KeyModifiers.None));
        row.Check(pointer.Captured == thumb, "missing thumb capture");
        thumb.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, thumb, pointer, host, point + new Point(15, 0), 2,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));
        pointer.Capture(null);
        await Program.Frame(host);
        row.Check(started == 1 && moved > 0 && ended == 1, $"drag {started}/{moved}/{ended}");
    }

    private static async Task CompactInput(DemoWindow host, Observation row)
    {
        var slot = new D.CompactSpaceAwareAutoComplete();
        var editor = new D.AutoComplete { OptionsSource = [new D.AutoCompleteOption { Header = "Name", ItemKey = "name" }] };
        var group = new D.CompactSpace { Children = { slot, editor } };
        await Mount(host, group);
        row.Tree(group);
        row.Check(slot.IsLoaded && editor.IsLoaded, "missing compact participants");
        group.Orientation = Orientation.Vertical;
        group.Children.Remove(slot);
        await Program.Frame(host);
        row.Check(!slot.IsLoaded && editor.IsLoaded, "released the wrong compact participant");
        group.Children.Add(slot);
        await Program.Frame(host);
        row.Check(slot.IsLoaded, "slot failed to return");
    }

    private static async Task Spinner(DemoWindow host, Observation row)
    {
        var input = new D.LineEdit { Text = "10" };
        var spinner = new D.ButtonSpinner { Content = input, LeftAddOn = "USD", RightAddOn = "per day" };
        await Mount(host, spinner);
        row.Tree(spinner);
        row.Check(input.IsLoaded, "spinner content");
        spinner.IsButtonSpinnerVisible = false;
        spinner.IsSpinEnabled = false;
        spinner.Content = new D.LineEdit { Text = "20" };
        await Program.Frame(host);
        row.Check(!input.IsLoaded && !spinner.IsSpinEnabled, "old spinner input");
        spinner.IsButtonSpinnerVisible = true;
        spinner.IsSpinEnabled = true;
        await Program.Frame(host);
    }

    private static async Task MenuGroup(DemoWindow host, Observation row)
    {
        var command = new D.MenuItem { Header = "Paste" };
        var group = new D.MenuItemGroup { Header = "Edit", Items = { new D.MenuItem { Header = "Copy" }, command } };
        var menu = new D.Menu { Items = { group } };
        await Mount(host, menu);
        row.Tree(menu);
        row.Check(group.IsLoaded && command.IsLoaded, "menu group not realized");
        group.Items.Remove(command);
        await Program.Frame(host);
        row.Check(!command.IsLoaded, "old command still present");
        menu.Items.Clear();
    }

    private static async Task SplitAction(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "Copy" };
        var flyout = new D.Flyout { Content = first };
        var split = new D.SplitButton { Content = "Save", Flyout = flyout };
        await Mount(host, split);
        var presenters = 0;
        using var listener = Control.LoadedEvent.AddClassHandler<D.FlyoutPresenter>((view, _) =>
        {
            row.Tree(view);
            presenters++;
        });
        flyout.ShowAt(split);
        await Program.Until(() => first.IsLoaded && presenters > 0, TimeSpan.FromSeconds(2));
        row.Tree(split);
        var second = new D.Button { Content = "Move" };
        flyout.Content = second;
        await Program.Frame(host);
        row.Check(second.IsLoaded && !first.IsLoaded, "stale flyout action");
        flyout.Hide();
        row.Track(flyout);
    }

    private static async Task TreeFlyout(DemoWindow host, Observation row)
    {
        var button = new D.Button { Content = "Pick a folder" };
        var flyout = new D.TreeViewFlyout { ItemsSource = new[] { new D.TreeItemNode { Header = "Home", ItemKey = "home" } } };
        await Mount(host, button);
        var seen = 0;
        using var listener = Control.LoadedEvent.AddClassHandler<D.TreeViewFlyoutPresenter>((view, _) =>
        {
            row.Tree(view);
            seen++;
        });
        flyout.ShowAt(button);
        await Program.Until(() => flyout.IsOpen && seen == 1, TimeSpan.FromSeconds(2));
        flyout.Hide();
        await Program.Until(() => !flyout.IsOpen, TimeSpan.FromSeconds(2));
        row.Tree(button);
        row.Track(flyout);
    }

    private static async Task FloatingTree(DemoWindow host, Observation row)
    {
        var nodes = new ObservableCollection<D.TreeItemNode> { new() { Header = "Home", ItemKey = "home" } };
        var tree = new D.FloatableTreeView { ItemsSource = nodes };
        await Mount(host, tree);
        row.Tree(tree);
        row.Check(tree.ItemCount == 1, "no root");
        tree.ItemsSource = null;
        nodes.Clear();
        await Program.Frame(host);
        row.Check(tree.ItemCount == 0 && tree.SelectedItem == null, "stale selection");
        row.Keep(nodes);
    }

    private static async Task FloatingHosts(DemoWindow host, Observation row)
    {
        var viewer = new D.ScrollViewer { Height = 180, Content = new Border { Height = 850 } };
        var back = new D.BackTopFloatButtonHost { Target = viewer, VisibilityHeight = 20 };
        var action = new D.FloatButtonHost { Tooltip = "New" };
        var group = new D.FloatButtonGroupHost { Children = { new D.FloatButton { Tooltip = "Save" } } };
        var panel = new StackPanel { Children = { viewer, back, action, group } };
        await Mount(host, panel);
        viewer.ScrollToEnd();
        group.IsOpen = true;
        await Program.Frame(host);
        row.Tree(panel);
        row.Check(back.EffectiveTarget == viewer && action.IsLoaded && group.IsLoaded, "floating owners");
        group.IsOpen = false;
        back.Target = null;
        group.Children.Clear();
        await Program.Frame(host);
    }

    private static async Task TabOwner(DemoWindow host, Observation row)
    {
        var first = new D.TabItem { Header = "One", Content = "A" };
        var second = new D.TabItem { Header = "Two", Content = "B" };
        var tabs = new D.BaseTabControl { Items = { first, second } };
        await Mount(host, tabs);
        tabs.SelectedIndex = 1;
        await Program.Frame(host);
        row.Tree(tabs);
        row.Check(tabs.SelectedItem == second, "selection");
        tabs.Items.Remove(second);
        await Program.Frame(host);
        row.Check(tabs.SelectedItem != second, "stale selection");
        tabs.Items.Clear();
    }

    private static async Task Strip(DemoWindow host, Observation row, D.BaseTabStrip strip)
    {
        var first = new D.TabStripItem { Content = "First" };
        var second = new D.TabStripItem { Content = "Second", IsClosable = true };
        strip.Items.Add(first);
        strip.Items.Add(second);
        await Mount(host, strip);
        strip.SelectedIndex = 1;
        await Program.Frame(host);
        row.Tree(strip);
        row.Check(second.IsLoaded && strip.SelectedIndex == 1, "selected header");
        strip.Items.Remove(second);
        await Program.Frame(host);
        row.Check(!second.IsLoaded && strip.SelectedItem != second, "old tab header");
        strip.Items.Clear();
    }

    private static async Task WindowAction(DemoWindow host, Observation row)
    {
        var action = new D.WindowTitleBarButton();
        var child = new D.Window { Title = "Document", Content = action, Width = 380, Height = 200 };
        child.Show(host);
        await Program.Frame(child);
        row.Tree(child);
        row.Check(action.IsLoaded && TopLevel.GetTopLevel(action) == child, "action window");
        child.Content = new D.TextBlock { Text = "Saved" };
        await Program.Frame(child);
        row.Check(!action.IsLoaded, "window action still attached");
        child.Close();
    }
}
