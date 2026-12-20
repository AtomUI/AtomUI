using System.Collections.ObjectModel;
using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    // Some controls expose a factory through a protected virtual method. A consumer that
    // accepts the default container must be able to replace its source without retaining it.
    private sealed class DefaultFormHost : AbstractForm;
    private sealed class DefaultStepHost : AbstractSteps;
    private sealed class DefaultTabHost : AbstractTabControl;

    private static IEnumerable<Scenario> InternalPaths()
    {
        yield return Fallback("DefaultFormItem", () => new DefaultFormHost());
        yield return Fallback("DefaultStepsItem", () => new DefaultStepHost());
        yield return Fallback("DefaultTabItem", () => new DefaultTabHost());
        yield return InternalDemo("DialogOverlayLayer", "overlay-layer-owner-close", OpenLayerDialog);
        yield return InternalDemo("TopLevelPresentationLayer", "drawer-window-layer", (host, row) => LayerDrawer(host, row, true));
        yield return InternalDemo("ContentPresentationLayer", "drawer-content-layer", (host, row) => LayerDrawer(host, row, false));
        yield return InternalDemo("TourLayer", "tour-shared-layer-close", RetargetTour);
        yield return InternalDemo("WindowFeedbackLayer", "feedback-owner-close", Messages);
        yield return InternalDemo("FloatButtonMenuPanel", "floating-menu-click-reopen", FloatingMenu);
        yield return InternalDemo("PopupConfirmContainer", "confirm-popup-content", Confirm);
        yield return InternalDemo("PopupSurface", "confirm-popup-surface", Confirm);
        yield return InternalDemo("PageSizeComboBoxItem", "page-size-dropdown", PageSelector);
        yield return InternalDemo("CascaderViewFilterListItem", "filter-edit-clear", FilterInput);
    }

    private static Type InternalControl(string name) => Types.Single(t => !t.IsVisible && t.Name == name);

    private static Scenario Fallback(string name, Func<ItemsControl> factory)
    {
        var part = InternalControl(name);
        return new Scenario(part, "default-container-factory", async (host, row) =>
        {
            var list = factory();
            list.Template = new FuncControlTemplate<ItemsControl>((_, scope) =>
                new ItemsPresenter { Name = "PART_ItemsPresenter" }.RegisterInNameScope(scope));
            var source = new ObservableCollection<string> { "North", "South" };
            list.ItemsSource = source;
            await Mount(host, list);
            var old = list.GetRealizedContainers().Where(c => c.GetType() == part).ToArray();
            row.Check(old.Length == 2 && old.All(c => c.IsLoaded), "default containers not realized");
            foreach (var item in old)
            {
                row.Tree(item);
            }
            list.ItemsSource = new[] { "West" };
            source.Clear();
            await Program.Frame(host);
            row.Check(list.ItemCount == 1 && list.ContainerFromIndex(0)?.GetType() == part,
                "replacement lost its default container");
            list.ItemsSource = null;
            await Program.Frame(host);
            row.Check(old.All(c => !c.IsLoaded), "old default container still mounted");
            row.Keep(source);
        });
    }

    // Shared layers have window lifetime. Check the actual native owner's close instead of
    // forcing the overlay cache to discard a layer which the next session may still need.
    private static Scenario InternalDemo(string name, string path, Func<DemoWindow, Observation, Task> exercise)
    {
        var type = InternalControl(name);
        return new Scenario(type, path, async (host, row) =>
        {
            var child = new DemoWindow();
            var active = new HashSet<Control>();
            using var subscription = Control.LoadedEvent.AddClassHandler<Control>((control, _) =>
            {
                if (control.GetType() == type && TopLevel.GetTopLevel(control) != null)
                {
                    active.Add(control);
                }
            });
            try
            {
                child.Show(host);
                await Program.Frame(child);
                await exercise(child, row);
                await Program.Frame(child);
                foreach (var part in child.GetVisualDescendants().OfType<Control>().Where(c => c.GetType() == type && c.IsLoaded))
                {
                    active.Add(part);
                }
                row.Check(active.Count != 0, "no live " + name);
                foreach (var part in active)
                {
                    row.Track(part);
                }
                row.Track(child);
                child.Samples.Children.Clear();
                await Program.Frame(child);
            }
            finally
            {
                child.Close();
            }
            await Program.Frame(host);
            row.Check(active.All(c => !c.IsLoaded) && child.TryGetPlatformHandle() == null, "owner failed to retire " + name);
        });
    }

    private static async Task OpenLayerDialog(DemoWindow host, Observation row)
    {
        var owner = new D.Button { Content = "Open" };
        var body = new D.Button { Content = "Finish" };
        var dialog = new D.Dialog
        {
            PlacementTarget = owner, Content = body, DialogHostType = D.DialogHostType.Overlay
        };
        await Mount(host, owner);
        await Mount(host, dialog);
        var result = dialog.OpenAsync();
        await Program.Until(() => body.IsLoaded, TimeSpan.FromSeconds(3));
        row.Track(dialog);
        row.Track(body);
        dialog.IsOpen = false;
        await result.WaitAsync(TimeSpan.FromSeconds(3));
        row.Check(!body.IsLoaded, "dialog surface remained loaded");
    }

    private static async Task LayerDrawer(DemoWindow host, Observation row, bool window)
    {
        var anchor = new D.Button { Content = "Anchor" };
        var content = new D.Button { Content = "Inside" };
        await Mount(host, anchor);
        var drawer = new D.Drawer { OpenOn = window ? host : anchor, Content = content };
        var closed = 0;
        drawer.Closed += (_, _) => closed++;
        await Mount(host, drawer);
        drawer.IsOpen = true;
        await Program.Until(() => content.IsLoaded, TimeSpan.FromSeconds(3));
        row.Track(content);
        drawer.IsOpen = false;
        await Program.Until(() => closed == 1, TimeSpan.FromSeconds(3));
        row.Check(!content.IsLoaded, "drawer failed to detach");
    }

    private static async Task FloatingMenu(DemoWindow host, Observation row)
    {
        var group = new D.FloatButtonGroup
        {
            Trigger = D.FloatButtonGroupTrigger.Click,
            Children = { new D.FloatButton { Tooltip = "Create" }, new D.FloatButton { Tooltip = "Remove" } }
        };
        await Mount(host, group);
        group.IsOpen = true;
        await Program.Frame(host);
        row.Check(group.IsOpen && group.Children[0].IsLoaded, "floating menu did not open");
        row.Tree(group);
        group.IsOpen = false;
        await Program.Frame(host);
        group.IsOpen = true;
        await Program.Frame(host);
    }

    private static async Task PageSelector(DemoWindow host, Observation row)
    {
        var pages = new D.Pagination { Total = 550, IsShowSizeChanger = true, PageSize = 10 };
        await Mount(host, pages);
        var picker = pages.GetVisualDescendants().OfType<D.ComboBox>().Single();
        await ActivateHost(host);
        picker.IsDropDownOpen = true;
        await Program.Frame(host);
        row.Check(picker.Items.Count > 1 && picker.IsDropDownOpen, "size picker not populated");
        picker.SelectedIndex = 1;
        await Program.Frame(host);
        picker.IsDropDownOpen = false;
        pages.IsShowSizeChanger = false;
        await Program.Frame(host);
        row.Check(pages.PageSize != 10, "size remained unchanged");
        row.Track(picker);
    }

    private static async Task FilterInput(DemoWindow host, Observation row)
    {
        var picker = new D.Cascader
        {
            IsFilterEnabled = true,
            OptionsSource =
            [
                new D.BindableCascaderOption { ItemKey = "city1", Header = "Seattle" },
                new D.BindableCascaderOption { ItemKey = "city2", Header = "Boston" }
            ]
        };
        await Mount(host, picker);
        picker.IsDropDownOpen = true;
        await Program.Frame(host);
        var editor = picker.GetVisualDescendants().OfType<D.AbstractTextInput>().First(x => x.Name == "PART_SingleFilterInput");
        var hits = 0;
        using var listener = Control.LoadedEvent.AddClassHandler<Control>((part, _) =>
        {
            if (part.GetType().Name == "CascaderViewFilterListItem")
            {
                hits++;
            }
        });
        editor.Text = "Bos";
        await Program.Until(() => hits > 0, TimeSpan.FromSeconds(3));
        row.Track(editor);
        editor.Text = string.Empty;
        await Program.Frame(host);
        picker.IsDropDownOpen = false;
        picker.OptionsSource = null;
    }
}
