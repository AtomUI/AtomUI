using System.Collections.ObjectModel;
using System.ComponentModel;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> InteractionPaths()
    {
        foreach (var exit in new[] { "release", "disable", "detach", "capture-loss" })
        {
            yield return new(typeof(D.Slider), "range-drag-" + exit, (host, row) => Drag(host, row, exit));
        }
        yield return new(typeof(D.PopupConfirm), "confirm-show-dismiss", Confirm);
        yield return new(typeof(D.DataGrid), "data-source-sort-scroll-column-clear", Grid);
        yield return new(typeof(D.Expander), "expand-reverse-remove", Expand);
        yield return new(typeof(D.Button), "loading-interrupt-detach", Loading);
        yield return new(typeof(D.ToggleSwitch), "toggle-loading-detach", Toggle);
        yield return new(typeof(D.Spin), "start-stop-detach", Spin);
        foreach (var type in new[]
                 {
                     typeof(D.ListBox), typeof(D.ListView), typeof(D.ComboBox), typeof(D.TabControl),
                     typeof(D.CardTabControl), typeof(D.Carousel), typeof(D.TreeView), typeof(D.Collapse),
                     typeof(D.Segmented), typeof(D.Steps), typeof(D.Menu), typeof(D.TopNav), typeof(D.SideNav)
                 })
        {
            yield return new(type, "source-mutate-reset-replace", (host, row) => Collection(host, row, type));
        }
    }

    private static async Task Drag(DemoWindow host, Observation row, string exit)
    {
        var slider = new D.Slider
        {
            IsRangeMode = true, Width = 550, Minimum = 0, Maximum = 100, RangeValues = [20, 60],
            DragValueUpdateMode = D.DragValueUpdateMode.OnRelease
        };
        var started = 0;
        var previews = 0;
        var completed = 0;
        var canceled = false;
        slider.DragStarted += (_, _) => started++;
        slider.DragPreviewChanged += (_, _) => previews++;
        slider.DragCompleted += (_, e) =>
        {
            completed++;
            canceled = e.IsCanceled;
        };
        await Mount(host, slider);
        row.Tree(slider);
        var thumb = slider.GetVisualDescendants().OfType<D.SliderThumb>().First();
        var origin = thumb.TranslatePoint(new Point(thumb.Bounds.Width / 2, thumb.Bounds.Height / 2), host)
                     ?? throw new InvalidOperationException("Handle is outside this window");
        var moved = origin + new Point(55, 0);
        var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        thumb.RaiseEvent(new PointerPressedEventArgs(thumb, pointer, host, origin, 1,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
            KeyModifiers.None));
        row.Check(started == 1 && pointer.Captured == thumb, "thumb capture not acquired");
        thumb.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, thumb, pointer, host, moved, 2,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));
        await Program.Frame(host);
        row.Check(previews > 0 && slider.RangeValues![0] == 20, "missing deferred preview");
        switch (exit)
        {
            case "disable": slider.IsEnabled = false; break;
            case "detach": host.Samples.Children.Remove(slider); break;
            case "capture-loss": pointer.Capture(null); break;
        }
        await Program.Frame(host);
        if (exit != "release")
        {
            row.Check(pointer.Captured == null, "capture survived cancellation");
        }
        var target = pointer.Captured as Control ?? host;
        target.RaiseEvent(new PointerReleasedEventArgs(target, pointer, host, moved, 3,
            new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
            KeyModifiers.None, MouseButton.Left));
        // Normal release is followed by the platform's pointer capture reset.
        pointer.Capture(null);
        row.Check(completed == 1 && canceled == (exit != "release"), "unexpected drag completion");
        row.Check((slider.RangeValues![0] != 20) == (exit == "release"), "late or missing commit");
    }

    private static async Task Confirm(DemoWindow host, Observation row)
    {
        var confirm = new D.PopupConfirm { Title = "Remove?", Content = new D.Button { Content = "Remove" } };
        await Mount(host, confirm);
        await ActivateHost(host);
        var deactivated = false;
        void HandleDeactivated(object? sender, EventArgs args) => deactivated = true;
        host.Deactivated += HandleDeactivated;
        try
        {
            confirm.ShowFlyout(true);
            await Program.Until(() => confirm.Flyout?.IsOpen == true, TimeSpan.FromSeconds(3));
            await Program.Frame(host);
            row.Tree(confirm);
            foreach (var root in PopupTrees(confirm))
            {
                row.Tree(root);
            }
            await Task.Delay(250);
            row.Check(confirm.Flyout?.IsOpen == true, "confirmation closed before dismissal");
        }
        finally
        {
            row.State = $"open={confirm.Flyout?.IsOpen} deactivated={deactivated}";
            host.Deactivated -= HandleDeactivated;
            confirm.HideFlyout(true);
        }
        await Task.Delay(350);
        row.Check(confirm.Flyout?.IsOpen != true, "confirmation stayed open");
        row.State += $" closed={confirm.Flyout?.IsOpen != true}";
    }

    private sealed record DataRow(int Id, string Label);

    private static async Task Grid(DemoWindow host, Observation row)
    {
        var rows = new ObservableCollection<DataRow>(Enumerable.Range(0, 250)
            .Select(n => new DataRow(n, "Item " + n)));
        var field = new D.DataGridFieldId("name");
        var descriptor = D.DataGridLocalSourceDescriptor.For<DataRow>(r => D.DataGridRowKey.FromInt64(r.Id))
            .Field(field, r => r.Label, StringComparer.Ordinal);
        using var source = D.DataGridLocalSource.Create(rows, descriptor);
        var column = new D.DataGridTextColumn { Header = "Label", FieldId = field };
        var grid = new D.DataGrid { Width = 720, Height = 270, ItemsSource = source, Columns = { column } };
        await Mount(host, grid);
        await Program.Until(() => grid.GetVisualDescendants().OfType<D.DataGridRow>().Any());
        row.Tree(grid);
        row.Track(column);
        grid.Sort(0, ListSortDirection.Ascending);
        await Program.Frame(host);
        grid.ScrollIntoView(rows[^1], column);
        await Program.Frame(host);
        grid.ClearSort();
        grid.Columns.Clear();
        grid.ItemsSource = null;
        rows.Clear();
        await Program.Frame(host);
        row.Check(grid.ItemsSource == null && grid.Columns.Count == 0, "grid kept old bindings");
        row.Keep(rows);
    }

    private static async Task Collection(DemoWindow host, Observation row, Type type)
    {
        var control = (ItemsControl)Activator.CreateInstance(type)!;
        object Entry(int n) => control switch
        {
            D.TreeView => new D.TreeItemNode { Header = "Item " + n, ItemKey = "id" + n },
            D.ListView => new AtomUI.Controls.Data.ListItemData { Content = "Item " + n, ItemKey = "id" + n },
            D.SideNav or D.TopNav => new D.NavNode { Header = "Item " + n, ItemKey = "id" + n },
            D.Menu => new D.MenuItem { Header = "Item " + n },
            D.Collapse => new D.CollapseItem { Header = "Item " + n, Content = "Body " + n },
            D.Segmented => new D.SegmentedItem { Content = "Value " + n },
            _ => "Entry " + n
        };
        var source = new ObservableCollection<object>(Enumerable.Range(0, 8).Select(Entry));
        control.ItemsSource = source;
        await Mount(host, control);
        row.Check(control.ItemCount == 8, "initial items");
        row.Tree(control);
        if (control is SelectingItemsControl selecting)
        {
            selecting.SelectedIndex = 2;
            await Program.Frame(host);
            row.Check(selecting.SelectedIndex == 2, "selection missed");
        }
        source.Move(0, 1);
        source.RemoveAt(1);
        source[2] = Entry(10);
        await Program.Frame(host);
        row.Check(control.ItemCount == 7, "collection mutation");
        source.Clear();
        await Program.Frame(host);
        row.Check(control.ItemCount == 0, "reset");
        var replacement = new ObservableCollection<object> { Entry(11), Entry(12) };
        control.ItemsSource = replacement;
        source.Add(Entry(13));
        replacement.Add(Entry(14));
        await Program.Frame(host);
        row.Check(control.ItemCount == 3, "replacement or stale owner");
        // A caller-owned container can reach its current logical parent until the item is removed.
        replacement.Clear();
        await Program.Frame(host);
        row.Check(control.ItemCount == 0, "final reset");
        row.Keep(source);
        row.Keep(replacement);
    }

    private static async Task Expand(DemoWindow host, Observation row)
    {
        var expander = new D.Expander { Header = "Details", Content = new D.Button { Content = "Body" } };
        await Mount(host, expander);
        expander.IsExpanded = true;
        await Program.Frame(host);
        row.Tree(expander);
        row.Check(expander.IsExpanded, "expand not entered");
        expander.IsExpanded = false;
        await Program.Frame(host);
        expander.IsExpanded = true;
    }

    private static async Task Loading(DemoWindow host, Observation row)
    {
        var button = new D.Button { IsLoading = true, Content = "Save" };
        await Mount(host, button);
        row.Tree(button);
        button.IsLoading = false;
        await Program.Frame(host);
        button.IsLoading = true;
        row.Check(button.IsLoading, "loading missed");
    }

    private static async Task Toggle(DemoWindow host, Observation row)
    {
        var toggle = new D.ToggleSwitch();
        await Mount(host, toggle);
        toggle.IsChecked = true;
        await Program.Frame(host);
        toggle.IsLoading = true;
        await Program.Frame(host);
        row.Tree(toggle);
        row.Check(toggle.IsChecked == true && toggle.IsLoading, "toggle state");
    }

    private static async Task Spin(DemoWindow host, Observation row)
    {
        var spin = new D.Spin { IsSpinning = true };
        await Mount(host, spin);
        row.Tree(spin);
        spin.IsSpinning = false;
        await Program.Frame(host);
        spin.IsSpinning = true;
        await Program.Frame(host);
        row.Check(spin.IsSpinning, "spinner state");
    }
}
