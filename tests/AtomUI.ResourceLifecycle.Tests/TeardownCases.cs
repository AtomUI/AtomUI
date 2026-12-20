using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> TeardownPaths()
    {
        yield return new(typeof(D.DataGrid), "operation-column-remove", OperationColumn,
            Subject: typeof(D.DataGridOperationColumn));
        yield return new(typeof(D.Form), "field-delete-button", DeleteFormField);
        yield return new(typeof(D.NavFlyoutPresenter), "grouped-flyout-remove",
            (host, row) => OpenNavigation(host, row, true));
        yield return new(typeof(D.Rate), "character-brush-replace", ReplaceRatingGlyph);
    }

    private static async Task OperationColumn(DemoWindow host, Observation row)
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        var column = new D.DataGridOperationColumn { Header = "Actions" };
        grid.Columns.Add(column);
        await Mount(host, grid);
        var actions = grid.GetVisualDescendants().OfType<Control>()
            .Where(c => c.GetType().Name == "DataGridOperationButtons").ToArray();
        row.Check(actions.Length > 0 && actions.All(c => c.IsLoaded), "operation column missing");
        foreach (var action in actions)
        {
            row.Tree(action);
        }
        row.Track(column);
        grid.Columns.Remove(column);
        grid.IsMotionEnabled = !grid.IsMotionEnabled;
        await Program.Frame(host);
        row.Check(actions.All(c => !c.IsLoaded), "retired row buttons still mounted");
        grid.ItemsSource = null;
        await Program.Frame(host);
        // Detect old action bindings rooted by an otherwise live table.
        row.Keep(grid);
    }

    private static async Task DeleteFormField(DemoWindow host, Observation row)
    {
        var field = new D.FormItem { FieldName = "first", Content = new D.LineEdit() };
        var other = new D.FormItem { FieldName = "second", Content = new D.LineEdit() };
        var form = new D.Form { IsDeleteButtonVisible = true, MinItemCount = 1, Items = { field, other } };
        await Mount(host, form);
        row.Tree(form);
        var delete = field.GetVisualDescendants().OfType<Button>().Single(c => c.Name == "ItemDeleteButton");
        row.Check(delete.IsEffectivelyVisible, "delete action not visible");
        delete.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Program.Frame(host);
        row.Check(!field.IsLoaded && form.ItemCount == 1 && other.IsLoaded, "wrong form field deleted");
        form.Items.Clear();
    }

    private static IEnumerable<Scenario> ColumnPaths()
    {
        yield return RetireColumns<D.DataGridTextColumn>("text", null);
        yield return RetireColumns<D.DataGridOperationColumn>("operation", "DataGridOperationButtons");
        yield return RetireColumns<D.DataGridDetailExpanderColumn>("detail", "DataGridRowExpander");
        yield return RetireColumns<D.DataGridRowReorderColumn>("reorder", "DataGridRowReorderHandle");
    }

    private static Scenario RetireColumns<T>(string kind, string? element) where T : D.DataGridColumn, new()
    {
        return new Scenario(typeof(D.DataGrid), $"retire-{kind}-columns",
            (host, row) => RemoveColumns<T>(host, row, element), Subject: typeof(T));
    }

    private static async Task RemoveColumns<T>(DemoWindow host, Observation row, string? element)
        where T : D.DataGridColumn, new()
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        grid.IsUserRowReorderingEnabled = true;
        await Mount(host, grid);
        row.Keep(grid);
        for (var generation = 0; generation < 20; generation++)
        {
            var existing = grid.GetVisualDescendants().OfType<D.DataGridCell>().ToHashSet();
            var column = new T { Header = $"Column {generation}" };
            grid.Columns.Add(column);
            await Program.Frame(host);
            var cells = grid.GetVisualDescendants().OfType<D.DataGridCell>()
                .Where(c => !existing.Contains(c) && c.IsLoaded && c.Content is Control).ToArray();
            row.Check(cells.Length > 0, $"no realized cells in generation {generation}");
            row.Track(column);
            foreach (var cell in cells)
            {
                var child = (Control)cell.Content!;
                row.Check(element == null || child.GetType().Name == element, $"unexpected {child.GetType().Name}");
                row.Track(child);
            }
            grid.Columns.Remove(column);
            await Program.Frame(host);
            row.Check(grid.Columns.Count == 1 && cells.All(c => !c.IsLoaded), "cell still attached");
        }
        grid.ItemsSource = null;
        await Program.Frame(host);
    }

    private static async Task ReplaceRatingGlyph(DemoWindow host, Observation row)
    {
        var rate = new D.Rate { Character = "A", Value = 2 };
        await Mount(host, rate);
        row.Tree(rate);
        // The brush owns a visual which is not a visual child of the rating control.
        foreach (var next in new string?[] { "B", null })
        {
            var glyphs = rate.GetVisualDescendants().OfType<Rectangle>()
                .Select(shape => (shape.Fill as VisualBrush)?.Visual).OfType<Control>().Distinct().ToArray();
            row.Check(glyphs.Length > 0 && glyphs.All(g => g.GetType().Name == "RateCharacter"),
                "missing text glyph");
            foreach (var glyph in glyphs)
            {
                row.Track(glyph);
            }
            rate.Character = next;
            await Program.Frame(host);
        }
        row.Check(rate.GetVisualDescendants().OfType<Rectangle>()
            .Any(shape => (shape.Fill as VisualBrush)?.Visual is AtomUI.Controls.Icon), "default star missing");
    }
}
