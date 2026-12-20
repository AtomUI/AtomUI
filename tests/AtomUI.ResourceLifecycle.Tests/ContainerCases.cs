using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> ContainerPaths()
    {
        yield return new(typeof(MediaBreakPointIndicator), "breakpoint-owner-resize-close", ChangeBreakpoint);
        yield return new(typeof(D.FormActionsItem), "move-actions-between-forms", MoveActions);
        yield return new(typeof(D.TransferTreeViewItem), "transfer-target-keys-replace", ChangeTransferTarget);
        yield return new(typeof(D.TreeViewItemDecoration), "change-lines-collapse-remove", TreeLines);
        yield return GridPart<D.DataGridRowHeader>("resize-row-headers",
            grid => grid.RowHeaderWidth = 72, grid => grid.HeadersVisibility = D.DataGridHeadersVisibility.Column);
        yield return GridPart<D.DataGridColumnHeadersPresenter>("resize-column-headers",
            grid => grid.ColumnHeaderHeight = 55, grid => grid.HeadersVisibility = D.DataGridHeadersVisibility.Row);
        yield return GridPart<D.DataGridGroupColumnHeadersPresenter>("group-rebuild",
            grid =>
            {
                var child = grid.Columns[0];
                grid.Columns.Clear();
                grid.ColumnGroups.Add(new D.DataGridColumnGroupItem { Header = "Identity", GroupChildren = { child } });
            }, grid => grid.ColumnGroups.Clear());
        yield return GridPart<D.DataGridDetailsPresenter>("details-collapse",
            grid =>
            {
                grid.RowDetailsTemplate = new FuncDataTemplate<DataRow>((data, _) => new D.TextBlock { Text = data.Label });
                grid.RowDetailsVisibilityMode = D.DataGridRowDetailsVisibilityMode.Visible;
            }, grid => grid.RowDetailsVisibilityMode = D.DataGridRowDetailsVisibilityMode.Collapsed);
        yield return GridPart<D.DataGridRow>("row-height-change",
            grid => grid.RowHeight = 68, grid => grid.RowHeight = 35);
        yield return GridPart<D.DataGridCellsPresenter>("reorder-cells",
            grid => grid.Columns.Insert(0, new D.DataGridSelectionColumn()), grid => grid.Columns.RemoveAt(0));
        yield return GridPart<D.DataGridCell>("cell-remove",
            grid => grid.Columns.Add(new D.DataGridTextColumn { Header = "Retained" }), grid => grid.Columns.RemoveAt(0));
    }

    private static Scenario GridPart<T>(string path, Action<D.DataGrid> setup, Action<D.DataGrid> change)
        where T : Control =>
        new(typeof(T), path, async (host, row) =>
        {
            var grid = MakeGrid(row);
            using var source = grid.ItemsSource as IDisposable;
            grid.HeadersVisibility = D.DataGridHeadersVisibility.All;
            setup(grid);
            await Mount(host, grid);
            await Program.Until(() => grid.GetVisualDescendants().OfType<D.DataGridCell>().Any(c => c.IsLoaded));
            var parts = grid.GetVisualDescendants().OfType<T>().Where(c => c.IsLoaded).ToArray();
            row.Check(parts.Length > 0, "grid did not create the requested part");
            foreach (var part in parts)
            {
                row.Tree(part);
            }
            change(grid);
            await Program.Frame(host);
            grid.ItemsSource = null;
            await Program.Frame(host);
            host.Samples.Children.Remove(grid);
            await Program.Frame(host);
            row.Check(parts.All(p => !p.IsLoaded && TopLevel.GetTopLevel(p) == null), "stale grid part");
            row.Track(grid);
        });

    private static async Task ChangeBreakpoint(DemoWindow host, Observation row)
    {
        var child = new DemoWindow { Width = 1100, Height = 510 };
        try
        {
            child.Show(host);
            await Program.Frame(child);
            var indicator = child.GetVisualDescendants().OfType<MediaBreakPointIndicator>()
                .First(x => x.Name == MediaBreakPointIndicator.MediaQueryIndicatorName);
            row.Track(indicator);
            row.Track(child);
            var initial = indicator.MediaBreakPoint;
            var changes = 0;
            indicator.MediaBreakPointChanged += (_, _) => changes++;
            child.Width = 460;
            await Program.Until(() => indicator.MediaBreakPoint != initial, TimeSpan.FromSeconds(3));
            child.Width = 1100;
            await Program.Until(() => indicator.MediaBreakPoint == initial, TimeSpan.FromSeconds(3));
            row.Check(changes >= 2, "breakpoint roundtrip missed");
        }
        finally
        {
            child.Close();
        }
        row.Check(child.TryGetPlatformHandle() == null, "breakpoint owner still open");
    }

    private static async Task MoveActions(DemoWindow host, Observation row)
    {
        var submit = new D.SubmitButton { Content = "Save" };
        var actions = new D.FormActionsItem { Content = submit };
        var from = new D.Form { Items = { actions } };
        var to = new D.Form();
        await Mount(host, from);
        await Mount(host, to);
        row.Tree(actions);
        row.Check(submit.IsLoaded, "submit not mounted");
        from.Items.Remove(actions);
        await Program.Frame(host);
        to.Items.Add(actions);
        var reset = new D.ResetButton { Content = "Reset" };
        actions.Content = reset;
        await Program.Frame(host);
        row.Tree(actions);
        row.Check(reset.IsLoaded && !submit.IsLoaded && actions.GetVisualAncestors().Contains(to), "actions not moved");
        to.Items.Clear();
        await Program.Frame(host);
        row.Keep(from);
        row.Keep(to);
    }

    private static async Task ChangeTransferTarget(DemoWindow host, Observation row)
    {
        var items = new ObservableCollection<IItemKey>
        {
            new D.TreeItemNode { ItemKey = "a", Header = "First" },
            new D.TreeItemNode { ItemKey = "b", Header = "Next" }
        };
        var transfer = new D.TreeTransfer { ItemsSource = items };
        await Mount(host, transfer);
        var entries = transfer.GetVisualDescendants().OfType<D.TransferTreeViewItem>().Where(x => x.IsLoaded).ToArray();
        foreach (var item in entries)
        {
            row.Tree(item);
        }
        transfer.TargetKeys = new ObservableCollection<EntityKey> { "a" };
        await Program.Frame(host);
        var list = transfer.GetVisualDescendants().OfType<D.TransferListView>().First();
        row.Check(entries.Length >= 2 && list.ItemCount == 1, "target key not applied");
        transfer.TargetKeys = new ObservableCollection<EntityKey>();
        await Program.Frame(host);
        row.Check(list.ItemCount == 0, "previous key still visible");
        transfer.ItemsSource = null;
        row.Keep(items);
    }

    private static async Task TreeLines(DemoWindow host, Observation row)
    {
        var parent = new D.TreeViewItem
        {
            Header = "Parent", IsExpanded = true, Items = { new D.TreeViewItem { Header = "Child" } }
        };
        var tree = new D.TreeView { IsShowLine = true, Items = { parent } };
        await Mount(host, tree);
        var decorations = tree.GetVisualDescendants().OfType<D.TreeViewItemDecoration>().Where(x => x.IsLoaded).ToArray();
        foreach (var decoration in decorations)
        {
            row.Track(decoration);
        }
        tree.IsShowLine = false;
        parent.IsExpanded = false;
        await Program.Frame(host);
        tree.Items.Clear();
        await Program.Frame(host);
        row.Check(decorations.Length > 0 && decorations.All(c => !c.IsLoaded), "tree line still attached");
        row.Keep(tree);
    }
}
