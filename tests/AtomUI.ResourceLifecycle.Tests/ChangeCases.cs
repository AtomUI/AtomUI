using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> ChangePaths()
    {
        yield return new(typeof(D.Select), "multiple-to-tags", TagsAndOptions);
        yield return new(typeof(D.ListView), "group-reset", GroupedList);
        yield return new(typeof(D.TopNav), "group-divider-switch", (host, row) => MoveNavigation(host, row, true));
        yield return new(typeof(D.SideNav), "group-divider-switch", (host, row) => MoveNavigation(host, row, false));
        yield return new(typeof(D.TabControl), "reject-then-close-active", CloseTab);
        yield return new(typeof(D.TabControl), "overflow-mutate-reopen", OverflowMenu);
        yield return new(typeof(D.TabMenuItem), "tab-menu-replace-reopen-detach", TabMenu);
        yield return new(typeof(D.Window), "cancel-close-reenter", CloseWindow);
        yield return new(typeof(D.LineEdit), "password-reveal-detach", RevealPassword);
        yield return new(typeof(D.Descriptions), "bordered-replace", Bordered);
        yield return new(typeof(D.Cascader), "filter-multiple-clear", CascadeFilter);
        yield return new(typeof(D.Upload), "picture-list-retire", Pictures);
        yield return new(typeof(D.DataGrid), "selection-change-mode", GridSelection);
        yield return new(typeof(D.DataGrid), "column-group-teardown", ColumnGroup);
        yield return new(typeof(D.DataGrid), "row-details-reorder-columns", RowControls);
        yield return new(typeof(D.DataGrid), "reject-readonly-edit", Edit);
        yield return new(typeof(D.DataGrid), "editable-cancel-commit", Editable);
        yield return new(typeof(D.DataGrid), "menu-filter-remove-column",
            (host, row) => FilterMenu(host, row, D.DataGridFilterPresenterMode.Menu));
        yield return new(typeof(D.DataGrid), "tree-filter-remove-column",
            (host, row) => FilterMenu(host, row, D.DataGridFilterPresenterMode.Tree));
        yield return new(typeof(D.Form), "cancel-validation", CancelValidation);
    }

    private static async Task TagsAndOptions(DemoWindow host, Observation row)
    {
        var options = new ObservableCollection<D.ISelectOption>(Enumerable.Range(1, 5)
            .Select(i => new D.SelectOption { Header = $"Option {i}", ItemKey = $"option{i}" }));
        var control = new D.Select
        {
            Width = 220, Mode = D.SelectMode.Multiple, MaxTagCount = 1, OptionsSource = options,
            SelectedOptions = options.Take(3).ToList()
        };
        await Mount(host, control);
        row.Check(control.SelectedOptions?.Count == 3, "selected tags");
        row.Tree(control);
        control.IsResponsiveTagMode = true;
        control.Width = 560;
        await Program.Frame(host);
        row.Tree(control);
        control.Mode = D.SelectMode.Tags;
        await ActivateHost(host);
        control.IsDropDownOpen = true;
        await Program.Frame(host);
        row.Check(control.IsDropDownOpen && control.Mode == D.SelectMode.Tags, "tag picker");
        control.IsDropDownOpen = false;
        control.SelectedOptions = null;
        control.OptionsSource = null;
        options.Clear();
        await Program.Frame(host);
        row.Check(control.SelectedOptions is not { Count: > 0 }, "stale tag selection");
        row.Keep(options);
    }

    private static async Task GroupedList(DemoWindow host, Observation row)
    {
        var items = new ObservableCollection<ListItemData>(Enumerable.Range(0, 8)
            .Select(i => new ListItemData { Content = $"Row {i}", Group = i < 4 ? "North" : "South" }));
        var list = new D.ListView { IsGroupEnabled = true, IsGroupExpansionEnabled = true, ItemsSource = items };
        await Mount(host, list);
        row.Tree(list);
        row.Check(list.IsGroupEnabled && list.GetVisualDescendants().OfType<D.ListViewItem>().Any(), "grouped rows");
        list.IsGroupEnabled = false;
        items.RemoveAt(0);
        await Program.Frame(host);
        list.ItemsSource = null;
        items.Clear();
        await Program.Frame(host);
        row.Check(list.ItemCount == 0, "list projection retained rows");
        row.Keep(items);
    }

    private static async Task MoveNavigation(DemoWindow host, Observation row, bool top)
    {
        var item = new D.NavNode { Header = "Account", ItemKey = "account" };
        var group = new D.NavGroup { Header = "Settings", Entries = { item } };
        var divider = new D.NavDivider();
        ItemsControl first = top ? new D.TopNav() : new D.SideNav();
        ItemsControl second = top ? new D.SideNav() : new D.TopNav();
        first.Items.Add(group);
        first.Items.Add(divider);
        await Mount(host, first);
        row.Tree(first);
        row.Check(first.ContainerFromIndex(0) is { IsLoaded: true } &&
                  first.ContainerFromIndex(1) is { IsLoaded: true }, "group or divider not realized");
        first.Items.Clear();
        second.Items.Add(divider);
        second.Items.Add(group);
        await Mount(host, second);
        row.Tree(second);
        row.Check(second.ContainerFromIndex(1) is { IsLoaded: true }, "group not transferred");
        group.Header = "Preferences";
        second.Items.Clear();
        await Program.Frame(host);
        row.Keep(group);
        row.Keep(divider);
    }

    private static async Task CloseTab(DemoWindow host, Observation row)
    {
        var tabs = new D.TabControl { Width = 340 };
        for (var i = 0; i < 12; i++)
        {
            tabs.Items.Add(new D.TabItem { Header = $"Document {i}", Content = $"Page {i}", IsClosable = true });
        }
        var closing = 0;
        var closed = 0;
        tabs.Closing += (_, e) => e.Cancel = ++closing == 1;
        tabs.Closed += (_, _) => closed++;
        tabs.SelectedIndex = 1;
        await Mount(host, tabs);
        var active = (D.TabItem)tabs.Items[1]!;
        row.Tree(tabs);
        row.Check(!tabs.CloseTab(active) && tabs.SelectedIndex == 1 && closed == 0, "canceled tab close");
        row.Check(tabs.CloseTab(active) && closed == 1 && closing == 2, "accepted tab close");
        await Program.Frame(host);
        row.Check(!active.IsLoaded && tabs.SelectedIndex == 0, "adjacent tab selection");
        tabs.Items.Clear();
    }

    private static async Task CloseWindow(DemoWindow host, Observation row)
    {
        var window = new D.Window { Width = 440, Height = 270, Content = new D.Button { Content = "Continue" } };
        var closing = 0;
        var closed = 0;
        window.Closing += (_, e) => e.Cancel = ++closing == 1;
        window.Closed += (_, _) => closed++;
        window.Show(host);
        await Program.Frame(window);
        window.Close();
        await Program.Frame(window);
        row.Check(window.IsVisible && closed == 0 && closing == 1, "canceled window close");
        row.Tree(window);
        window.Close();
        row.Check(closed == 1 && closing == 2 && window.TryGetPlatformHandle() == null, "final window close");
    }

    private static async Task RevealPassword(DemoWindow host, Observation row)
    {
        var input = new D.LineEdit { PasswordChar = '*', Text = "sample", IsRevealButtonEnabled = true };
        await Mount(host, input);
        await ActivateHost(host);
        input.Focus();
        input.RevealPassword = true;
        await Program.Frame(host);
        row.Tree(input);
        row.Check(input.IsFocused && input.RevealPassword, "reveal mode");
        input.RevealPassword = false;
        input.IsRevealButtonEnabled = false;
        input.Text = "";
        await Program.Frame(host);
        row.Check(!input.RevealPassword && input.Text == "", "input reset");
    }

    private static async Task Bordered(DemoWindow host, Observation row)
    {
        var initial = new D.DescriptionItem { Label = "City", Content = "Boston" };
        var data = new ObservableCollection<D.DescriptionItem> { initial };
        var view = new D.Descriptions { IsBordered = true, ItemsSource = data };
        await Mount(host, view);
        row.Tree(view);
        data[0] = new D.DescriptionItem { Label = "Address", Content = "Portland" };
        await Program.Frame(host);
        row.Check(view.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "Portland"), "bordered item update");
        view.ItemsSource = null;
        data.Clear();
        row.Keep(data);
        row.Keep(initial);
    }

    private static async Task CascadeFilter(DemoWindow host, Observation row)
    {
        var option = new D.BindableCascaderOption { Header = "Boston", ItemKey = "city" };
        var picker = new D.Cascader { IsFilterEnabled = true, IsMultiple = true, OptionsSource = [option] };
        await Mount(host, picker);
        picker.IsDropDownOpen = true;
        await Program.Frame(host);
        picker.SelectedOptions = [option];
        await Program.Frame(host);
        row.Check(picker.SelectedOptions?.Count == 1 && picker.IsFilterEnabled, "multiple selection");
        row.Tree(picker);
        foreach (var popup in PopupTrees(picker))
        {
            row.Tree(popup);
        }
        picker.SelectedOptions = null;
        picker.OptionsSource = null;
        picker.IsDropDownOpen = false;
        await Program.Frame(host);
        row.Keep(option);
    }

    private static async Task Pictures(DemoWindow host, Observation row)
    {
        var bytes = SampleImage();
        var file = Path.Combine(Path.GetTempPath(), $"atomui-preview-{Guid.NewGuid():N}.png");
        try
        {
            await File.WriteAllBytesAsync(file, bytes);
            await RetirePicture(host, row, bytes, new Uri(file));
        }
        finally
        {
            File.Delete(file);
        }
    }

    private static async Task RetirePicture(DemoWindow host, Observation row, byte[] bytes, Uri path)
    {
        // The thumbnail binds PreviewUri on success. Transfer and preview use independent streams.
        var source = new Source(bytes);
        var transport = new Transport("complete");
        var upload = new D.Upload { ListType = D.UploadListType.PictureCard, IsAutoUploadEnabled = false,
                                    IsMultipleEnabled = true, UploadTransport = transport };
        await Mount(host, upload);
        await upload.AddFilesAsync([new UploadFileInfo("sample.png", source, path, bytes.Length, "image/png")]);
        row.Tree(upload);
        var file = upload.Files.Single();
        row.Check(file.PreviewUri == path && source.Opened == 0, "missing preview uri or premature transfer");
        await upload.UploadAsync(file);
        row.Check(file.Status == UploadFileStatus.Succeeded && transport.Ended == 1, "picture transfer incomplete");
        row.Track(file);
        await Program.Until(() => upload.GetVisualDescendants().OfType<AsyncImage>()
            .Any(image => image.IsImageLoaded), TimeSpan.FromSeconds(3));
        foreach (var type in new[] { D.UploadListType.PictureCard, D.UploadListType.PictureCircle,
                                     D.UploadListType.Picture, D.UploadListType.Text })
        {
            upload.ListType = type;
            await Program.Frame(host);
            row.Check(upload.Files.Count == 1 && upload.ListType == type, "picture list presentation");
            row.Tree(upload);
        }
        await upload.ClearAsync();
        await Program.Frame(host);
        row.Check(upload.Files.Count == 0 && source.Opened > 0 && source.Opened == source.Returned,
            "picture list or transport stream still active");
        row.Keep(source);
    }

    private static D.DataGrid MakeGrid(Observation row)
    {
        var items = new ObservableCollection<DataRow>(Enumerable.Range(0, 18)
            .Select(i => new DataRow(i, "Row " + i)));
        var id = new D.DataGridFieldId("label");
        var desc = D.DataGridLocalSourceDescriptor.For<DataRow>(r => D.DataGridRowKey.FromInt64(r.Id))
            .Field(id, r => r.Label, StringComparer.Ordinal);
        var source = D.DataGridLocalSource.Create(items, desc);
        row.Keep(items);
        row.Track(source);
        return new D.DataGrid { Height = 310, Width = 720, ItemsSource = source,
            Columns = { new D.DataGridTextColumn { FieldId = id, Header = "Description" } } };
    }

    private static async Task GridSelection(DemoWindow host, Observation row)
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        var selection = new D.DataGridSelectionColumn();
        grid.Columns.Insert(0, selection);
        grid.SelectionMode = D.DataGridSelectionMode.Extended;
        await Mount(host, grid);
        grid.SelectAll();
        await Program.Frame(host);
        row.Tree(grid);
        row.Check(!grid.Selection.IsEmpty, "select all");
        grid.Selection = D.DataGridSelectionState.Empty;
        grid.SelectionMode = D.DataGridSelectionMode.Single;
        await Program.Frame(host);
        row.Tree(grid);
        row.Check(grid.Selection.IsEmpty, "clear selection");
        grid.Columns.Remove(selection);
        grid.ItemsSource = null;
        row.Track(selection);
    }

    private static async Task ColumnGroup(DemoWindow host, Observation row)
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        var child = grid.Columns[0];
        grid.Columns.Clear();
        var group = new D.DataGridColumnGroupItem { Header = "Identity", GroupChildren = { child } };
        grid.ColumnGroups.Add(group);
        await Mount(host, grid);
        row.Tree(grid);
        row.Track(group);
        row.Check(grid.Columns.Contains(child), "grouped column missing");
        grid.ColumnGroups.Clear();
        grid.ItemsSource = null;
        await Program.Frame(host);
    }

    private static async Task RowControls(DemoWindow host, Observation row)
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        grid.IsUserRowReorderingEnabled = true;
        grid.RowDetailsVisibilityMode = D.DataGridRowDetailsVisibilityMode.Collapsed;
        grid.RowDetailsTemplate = new FuncDataTemplate<DataRow>((data, _) => new D.TextBlock { Text = data.Label });
        grid.Columns.Insert(0, new D.DataGridDetailExpanderColumn());
        grid.Columns.Insert(0, new D.DataGridRowReorderColumn());
        await Mount(host, grid);
        row.Tree(grid);
        row.Check(grid.GetVisualDescendants().OfType<D.DataGridRow>().Any(), "row controls missing");
        grid.Columns.RemoveAt(0);
        grid.Columns.RemoveAt(0);
        grid.RowDetailsVisibilityMode = D.DataGridRowDetailsVisibilityMode.Visible;
        await Program.Frame(host);
        row.Check(grid.GetVisualDescendants().OfType<D.TextBlock>().Any(t => t.Text == "Row 0"), "row details absent");
        grid.RowDetailsTemplate = null;
        grid.ItemsSource = null;
    }

    private static async Task Edit(DemoWindow host, Observation row)
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        grid.IsReadOnly = true;
        await Mount(host, grid);
        row.Tree(grid);
        var key = D.DataGridRowKey.FromInt64(1);
        grid.CurrentRowKey = key;
        grid.CurrentColumn = grid.Columns[0];
        row.Check(grid.CurrentRowKey == key && grid.CurrentColumn != null, "missing current cell");
        row.Check(!grid.BeginEdit(new KeyEventArgs { Key = Key.F2 }), "unexpected edit of read-only descriptor");
        grid.CancelEdit();
        grid.ItemsSource = null;
        await Program.Frame(host);
    }

    private sealed class EditableRow
    {
        public string Text { get; set; } = "Original";
    }

    private static async Task Editable(DemoWindow host, Observation row)
    {
        var item = new EditableRow();
        var writes = new List<string>();
        var id = new D.DataGridFieldId("text");
        var key = D.DataGridRowKey.FromInt64(1);
        var descriptor = D.DataGridLocalSourceDescriptor.For<EditableRow>(_ => key)
            .Field(id, r => r.Text, StringComparer.Ordinal, D.DataGridScalar.FromString,
                setter: (r, text) =>
                {
                    writes.Add(text);
                    r.Text = text;
                }, fromScalar: scalar => scalar.GetString());
        using var source = D.DataGridLocalSource.Create(new ObservableCollection<EditableRow> { item }, descriptor);
        var grid = new D.DataGrid { IsColumnAutoGenerationEnabled = true, ItemsSource = source, IsReadOnly = false };
        await Mount(host, grid);
        row.Tree(grid);
        var column = grid.Columns.OfType<D.DataGridTextColumn>().Single();
        row.Check(column.IsAutoGenerated && column.Binding != null, "missing editable binding");
        column.IsReadOnly = false;
        var exits = new List<D.DataGridEditAction>();
        grid.CellEditEnded += (_, e) => exits.Add(e.EditAction);
        var next = new D.Button { Content = "Outside the grid" };
        await Mount(host, next);
        row.Track(next);
        foreach (var action in new[] { "cancel", "commit", "focus-out", "cancel-after-reopen" })
        {
            await ActivateHost(host);
            exits.Clear();
            writes.Clear();
            var before = item.Text;
            grid.CurrentRowKey = key;
            grid.CurrentColumn = column;
            if (!grid.BeginEdit(new KeyEventArgs { Key = Key.F2 }))
            {
                throw new InvalidOperationException("Grid did not enter edit mode.");
            }
            await Program.Frame(host);
            var text = grid.GetVisualDescendants().OfType<D.LineEdit>().Single(e => e.Name == "CellTextBox");
            row.Track(text);
            row.Check(text.Focus(), "editor focus");
            var value = action == "focus-out" ? "Next" : "Changed";
            var cancel = action is "cancel" or "cancel-after-reopen";
            text.Text = value;
            // Compare same-turn commands with a delayed cancel in a reopened editor.
            if (action is "focus-out" or "cancel-after-reopen")
            {
                await Program.Frame(host);
            }
            row.State += $" {action} active={host.IsActive} pending={exits.Count == 0}";
            row.Check(exits.Count == 0, "editor exited before the requested action");
            if (action == "focus-out")
            {
                row.Check(next.Focus(), "external focus");
                await Program.Frame(host);
                row.Check(exits.SequenceEqual([D.DataGridEditAction.Commit]) && item.Text == value,
                    "moving focus did not finish the edit");
                row.Check(grid.CancelEdit(), "idle cancel failed");
            }
            else
            {
                row.Check(cancel ? grid.CancelEdit() : grid.CommitEdit(), "editor did not finish");
            }
            await Program.Frame(host);
            var expected = cancel ? D.DataGridEditAction.Cancel : D.DataGridEditAction.Commit;
            row.State += $" exit={string.Join(",", exits)} writes={writes.Count} value={item.Text}";
            row.Check(exits.Count == 1 && exits[0] == expected, "unexpected editor exit");
            row.Check(cancel ? writes.Count == 0 : writes.SequenceEqual([value]), "unexpected setter calls");
            row.Check(item.Text == (cancel ? before : value), "unexpected writeback");
        }
        grid.ItemsSource = null;
        row.Keep(item);
    }

    private static async Task TabMenu(DemoWindow host, Observation row)
    {
        var action = new D.TabMenuItem { Action = D.TabMenuAction.CloseOthers };
        var custom = new D.MenuItem { Header = "Save" };
        var source = new ObservableCollection<string> { "First", "Second" };
        var tabs = new D.CardTabControl
        {
            ItemsSource = source,
            IsTabClosable = true,
            TabContextMenu = new D.TabContextMenu { Items = { custom, action } }
        };
        await Mount(host, tabs);
        row.Tree(tabs);
        row.Keep(source);
        for (var pass = 0; pass < 2; pass++)
        {
            var target = tabs.ContainerFromIndex(pass)!;
            target.RaiseEvent(new ContextRequestedEventArgs());
            await Program.Until(() => action.IsLoaded, TimeSpan.FromSeconds(3));
            var menu = (D.ContextMenu)action.Parent!;
            row.Tree(menu);
            var command = action.Command!;
            row.Check(menu.IsOpen && command.CanExecute(action.CommandParameter) &&
                      ReferenceEquals(custom.CommandParameter, tabs.Items[pass]), "wrong tab menu target");
            // A consumer may retain the old action. It must release the host and stay inert on reuse.
            row.Keep(command);
            if (pass == 0)
            {
                tabs.ItemsSource = new ObservableCollection<string> { "Third", "Fourth" };
            }
            else
            {
                host.Samples.Children.Remove(tabs);
            }
            await Program.Frame(host);
            row.Check(!menu.IsOpen && action.Parent == null && action.Command == null &&
                      custom.CommandParameter == null && !command.CanExecute(D.TabMenuAction.CloseOthers),
                "retired tab menu retained its command or parameter");
        }
    }

    private static async Task OverflowMenu(DemoWindow host, Observation row)
    {
        var tabs = new D.TabControl { Width = 300 };
        for (var i = 0; i < 12; i++)
        {
            tabs.Items.Add(new D.TabItem { Header = $"Document {i}", Content = $"Editor {i}" });
        }
        await Mount(host, tabs);
        row.Tree(tabs);
        var more = tabs.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_ScrollMenuIndicator");
        var popup = tabs.GetVisualDescendants().OfType<D.Popup>().Single(c => c.Name == "PART_OverflowPopup");
        for (var pass = 0; pass < 2; pass++)
        {
            row.Check(more.IsEffectivelyVisible, "missing overflow action");
            more.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Program.Until(() => popup.IsOpen && popup.Child is { IsLoaded: true }, TimeSpan.FromSeconds(3));
            await Program.Frame(host);
            var menu = popup.Child!;
            row.Tree(menu);
            row.Check(menu.GetVisualDescendants().Any(c => c.GetType().Name == "TabOverflowMenuItem"),
                "empty overflow list");
            if (pass == 0)
            {
                tabs.Items.RemoveAt(8);
            }
            else
            {
                tabs.SelectedIndex = 6;
                await Program.Frame(host);
                row.Check(popup.IsOpen && tabs.SelectedIndex == 6, "overflow lost selection session");
                row.Check(more.Focus(), "overflow action not focusable");
                more.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
            }
            await Program.Until(() => !popup.IsOpen, TimeSpan.FromSeconds(3));
        }
        tabs.Items.Clear();
    }

    private static async Task FilterMenu(DemoWindow host, Observation row, D.DataGridFilterPresenterMode mode)
    {
        var grid = MakeGrid(row);
        using var owned = grid.ItemsSource as IDisposable;
        var filters = new ObservableCollection<D.DataGridFilterItem>
        {
            new() { Text = "First", Value = "Row 0" },
            new() { Text = "Second", Value = "Row 1" }
        };
        row.Keep(filters);
        var column = grid.Columns[0];
        column.Filters = filters;
        column.FilterPresenterMode = mode;
        column.FilterEvaluator = (item, value) => item is DataRow data && Equals(data.Label, value);
        grid.IsUserColumnFilteringEnabled = true;
        grid.Columns.Add(new D.DataGridTextColumn { Header = "Details" });
        await Mount(host, grid);
        row.Tree(grid);
        column.SetFilter("Row 1");
        await Program.Frame(host);
        row.Check(column.SelectedFilterValues is { Count: 1 }, "filter did not apply");
        column.ClearFilter();
        await Program.Frame(host);
        row.Check(column.SelectedFilterValues is not { Count: > 0 }, "filter did not clear");
        var button = grid.GetVisualDescendants().OfType<Button>()
            .Single(b => b.GetType().Name == "DataGridFilterIndicator" && b.IsEffectivelyVisible);
        Control? presenter = null;
        using var listener = Control.LoadedEvent.AddClassHandler<Control>((view, _) =>
        {
            if (view.GetType().Name == $"DataGrid{mode}FilterFlyoutPresenter")
            {
                presenter = view;
            }
        });
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Program.Until(() => presenter is { IsLoaded: true }, TimeSpan.FromSeconds(3));
        await Program.Frame(host);
        row.Tree(presenter!);
        var entry = mode == D.DataGridFilterPresenterMode.Menu ? "DataGridFilterMenuItem" : "DataGridFilterTreeViewItem";
        row.Check(presenter!.GetVisualDescendants().Any(c => c.GetType().Name == entry), "missing " + entry);
        grid.Columns.Remove(column);
        await Program.Until(() => !presenter!.IsLoaded || !presenter.IsEffectivelyVisible, TimeSpan.FromSeconds(3));
        filters.Clear();
        grid.ItemsSource = null;
        await Program.Frame(host);
    }

    private static async Task CancelValidation(DemoWindow host, Observation row)
    {
        var form = new D.Form { Items = { new D.FormItem { FieldName = "value", Content = new D.LineEdit() } } };
        await Mount(host, form);
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();
        var canceled = false;
        try
        {
            await form.ValidateAsync(cancel.Token);
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested)
        {
            canceled = true;
        }
        row.Check(canceled, "pre-canceled validation completed");
        await form.ValidateAsync(CancellationToken.None);
        row.Tree(form);
        row.Check(form.IsFormValid == true, "validation after cancellation");
    }
}
