using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia.Controls;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> CompositePaths()
    {
        yield return new(typeof(D.CheckBoxGroup), "checked-collection-switch", Checks);
        yield return new(typeof(D.RadioButtonGroup), "exclusive-reselect", Radios);
        yield return new(typeof(D.CheckableTagGroup), "multiple-to-single", Tags);
        yield return new(typeof(D.Mentions), "options-switch-reopen", Mentions);
        yield return new(typeof(D.UploadDropZone), "drop-trigger-replace", DropZone);
        yield return new(typeof(D.FormItemDecorator), "validation-feedback-replace", Feedback);
        yield return new(typeof(D.Result), "warning-success-extra-replace", Result);
        yield return new(typeof(D.StatisticCountUp), "count-interrupt-restart", CountUp);
        yield return new(typeof(D.CardTabsContent), "tab-strip-reselect", TabbedCard);
        yield return new(typeof(D.FloatButtonGroup), "floating-group-reopen", Floating);
        yield return new(typeof(D.MessageBox), "confirm-dismiss", (host, row) => PopupCycle(host, typeof(D.MessageBox), row, false));
        yield return new(typeof(D.ImageGroupPreviewer), "group-preview-reopen", (host, row) => PopupCycle(host, typeof(D.ImageGroupPreviewer), row, false));
        yield return new(typeof(D.Tour), "indicator-target-switch", Tour);
        yield return new(typeof(D.DropdownButton), "menu-flyout-reopen", Dropdown);
        yield return new(typeof(ThemeConfigProvider), "scoped-appearance-replace", Scoped);
    }

    private static async Task Checks(DemoWindow host, Observation row)
    {
        var first = new D.CheckBox { Content = "One" };
        var other = new D.CheckBox { Content = "Two" };
        var values = new ObservableCollection<object>();
        var group = new D.CheckBoxGroup { CheckedItems = values, Items = { first, other } };
        await Mount(host, group);
        first.IsChecked = true;
        await Program.Frame(host);
        row.Check(group.CheckedItems?.Count == 1, "selection not published");
        row.Tree(group);
        group.CheckedItems = new ObservableCollection<object>();
        values.Clear();
        other.IsChecked = true;
        await Program.Frame(host);
        row.Check(other.IsChecked == true && values.Count == 0, "old checked collection mutated");
        group.Items.Clear();
        row.Keep(values);
    }

    private static async Task Radios(DemoWindow host, Observation row)
    {
        var a = new D.RadioButton { Content = "A" };
        var b = new D.RadioButton { Content = "B" };
        var group = new D.RadioButtonGroup { Items = { a, b } };
        await Mount(host, group);
        a.IsChecked = true;
        await Program.Frame(host);
        row.Check(a.IsChecked == true, "first radio");
        b.IsChecked = true;
        await Program.Frame(host);
        row.Check(a.IsChecked != true && b.IsChecked == true, "exclusive selection");
        row.Tree(group);
        group.Items.Clear();
    }

    private static async Task Tags(DemoWindow host, Observation row)
    {
        var values = new ObservableCollection<object> { "Warm", "Cool" };
        var group = new D.CheckableTagGroup { Options = values, IsMultiple = true,
            CheckedItems = new ObservableCollection<object> { "Warm", "Cool" } };
        await Mount(host, group);
        row.Tree(group);
        row.Check(group.EffectiveCheckedItems.Count == 2, "multiple tags");
        group.IsMultiple = false;
        group.CheckedItem = "Cool";
        await Program.Frame(host);
        row.Check(group.EffectiveCheckedItems.Count == 1, "single tag");
        group.Options = null;
        values.Clear();
        row.Keep(values);
    }

    private static async Task Mentions(DemoWindow host, Observation row)
    {
        var source = new ObservableCollection<D.IMentionOption> { new D.MentionOption { Header = "Alice", Value = "alice" } };
        var editor = new D.Mentions { OptionsSource = source, Value = "@a" };
        await Mount(host, editor);
        editor.Focus();
        editor.IsPopupPinnedOpen = true;
        editor.IsDropDownOpen = true;
        await Program.Frame(host);
        row.Check(editor.IsDropDownOpen, "candidate popup");
        row.Tree(editor);
        foreach (var root in PopupTrees(editor))
        {
            row.Tree(root);
        }
        editor.IsPopupPinnedOpen = false;
        editor.IsDropDownOpen = false;
        editor.OptionsSource = [new D.MentionOption { Header = "Bob", Value = "bob" }];
        source.Clear();
        editor.Value = "@b";
        editor.IsDropDownOpen = true;
        await Program.Frame(host);
        row.Check(editor.IsDropDownOpen && editor.Value == "@b", "mentions reopen");
        row.Keep(source);
    }

    private static async Task DropZone(DemoWindow host, Observation row)
    {
        var area = new D.UploadDefaultDropArea { Header = "Drop files", SubHeader = "Local data only" };
        var zone = new D.UploadDropZone { Content = area, IsOpenFileDialogOnClick = false };
        var upload = new D.Upload { TriggerContent = zone, IsAutoUploadEnabled = false };
        await Mount(host, upload);
        row.Tree(upload);
        row.Check(zone.IsLoaded && area.IsLoaded, "drop target");
        zone.IsFileDropEnabled = false;
        var trigger = new D.UploadTrigger { Content = new D.Button { Content = "Browse" } };
        upload.TriggerContent = trigger;
        await Program.Frame(host);
        row.Tree(trigger);
        row.Check(!zone.IsLoaded && trigger.IsLoaded, "upload trigger replacement");
        upload.TriggerContent = null;
        await Program.Frame(host);
        row.Check(!trigger.IsLoaded, "trigger did not detach");
    }

    private static async Task Feedback(DemoWindow host, Observation row)
    {
        var child = new D.LineEdit { Text = "user" };
        var feedback = new FormValidateFeedback { ErrorFeedback = "Invalid", SuccessFeedback = "Valid" };
        var wrapper = new D.FormItemDecorator { Child = child, Extra = feedback };
        await Mount(host, wrapper);
        feedback.ValidateStatus = FormValidateStatus.Error;
        await Program.Frame(host);
        row.Tree(wrapper);
        row.Check(child.IsLoaded && feedback.IsLoaded, "feedback absent");
        wrapper.Child = new D.TextArea { Text = "notes" };
        feedback.ValidateStatus = FormValidateStatus.Success;
        await Program.Frame(host);
        row.Check(!child.IsLoaded && wrapper.Child.IsLoaded, "decorated input not replaced");
        wrapper.Child = null;
    }

    private static async Task Result(DemoWindow host, Observation row)
    {
        var link = new D.HyperLinkButton { Content = "Details" };
        var result = new D.Result { Header = "Check", Status = ResultStatus.Warning, Extra = link };
        await Mount(host, result);
        row.Tree(result);
        row.Check(link.IsLoaded, "result action missing");
        result.Status = ResultStatus.Success;
        result.Extra = new D.Button { Content = "Done" };
        await Program.Frame(host);
        row.Check(!link.IsLoaded && result.Status == ResultStatus.Success, "status change");
    }

    private static async Task CountUp(DemoWindow host, Observation row)
    {
        var value = new D.StatisticCountUp { EndValue = 100 };
        await Mount(host, value);
        await Program.Until(() => value.AnimatingValue > 0, TimeSpan.FromSeconds(2));
        row.Tree(value);
        host.Samples.Children.Clear();
        await Program.Frame(host);
        value.EndValue = 320;
        await Mount(host, value);
        await Program.Until(() => value.AnimatingValue > 100, TimeSpan.FromSeconds(4));
    }

    private static async Task TabbedCard(DemoWindow host, Observation row)
    {
        var tabs = new D.CardTabsContent { Items = { new D.TabItem { Header = "First", Content = "One" },
                                                     new D.TabItem { Header = "Second", Content = "Two" } } };
        var card = new D.Card { Content = tabs };
        await Mount(host, card);
        var inner = tabs.GetVisualDescendants().OfType<D.BaseTabControl>().Single();
        inner.SelectedIndex = 1;
        await Program.Frame(host);
        row.Tree(card);
        row.Check(inner.SelectedIndex == 1, "card tab selection");
        tabs.Items.RemoveAt(0);
        await Program.Frame(host);
        tabs.Items.Clear();
    }

    private static async Task Floating(DemoWindow host, Observation row)
    {
        var group = new D.FloatButtonGroup { Children = { new D.FloatButton { Tooltip = "Create" },
                                                          new D.FloatButton { Tooltip = "Delete" } } };
        await Mount(host, group);
        group.IsOpen = true;
        await Program.Frame(host);
        row.Check(group.IsOpen && group.Children.Any(c => c.IsLoaded), "no floating actions");
        row.Tree(group);
        group.IsOpen = false;
        await Program.Frame(host);
        group.Children.RemoveAt(0);
        group.IsOpen = true;
        await Program.Frame(host);
        row.Check(group.Children.Count == 1 && group.IsOpen, "floating group reopen");
    }

    private static async Task Tour(DemoWindow host, Observation row)
    {
        var a = new D.Button { Content = "Step A" };
        var b = new D.Button { Content = "Step B" };
        var indicator = new D.DefaultTourIndicator();
        var second = new D.TextTourIndicator();
        var tour = new D.Tour { Indicator = indicator, Steps =
            { new D.TourStep { Target = a, Title = "Start" }, new D.TourStep { Target = b, Title = "Next" } } };
        await Mount(host, new StackPanel { Children = { a, b, tour } });
        tour.ShowTour();
        await Program.Frame(host);
        row.Check(tour.IsOpen && indicator.IsLoaded, "default indicator");
        row.Tree(tour);
        row.Track(indicator);
        tour.Indicator = second;
        tour.CurrentIndex = 1;
        await Program.Frame(host);
        row.Check(tour.CurrentIndex == 1 && second.IsLoaded, "text indicator");
        row.Track(second);
        tour.HideTour();
    }

    private static async Task Dropdown(DemoWindow host, Observation row)
    {
        var flyout = new D.MenuFlyout { Items = { new D.MenuItem { Header = "Action" } } };
        var button = new D.DropdownButton { Content = "Actions", DropdownFlyout = flyout };
        await Mount(host, button);
        var count = 0;
        using var listener = Control.LoadedEvent.AddClassHandler<D.MenuFlyoutPresenter>((menu, _) =>
        {
            count++;
            row.Tree(menu);
        });
        flyout.ShowAt(button);
        await Program.Until(() => flyout.IsOpen && count > 0, TimeSpan.FromSeconds(2));
        flyout.Hide();
        await Program.Until(() => !flyout.IsOpen, TimeSpan.FromSeconds(2));
        flyout.ShowAt(button);
        await Program.Frame(host);
        row.Check(flyout.IsOpen, "flyout reopen");
        row.Tree(button);
        row.Track(flyout);
        flyout.Hide();
    }

    private static async Task Scoped(DemoWindow host, Observation row)
    {
        var config = new ThemeConfigBuilder().WithAppearance(ThemeAppearance.Dark).Build();
        var button = new D.Button { Content = "Scoped" };
        var scope = new ThemeConfigProvider { Config = config, Child = button };
        await Mount(host, scope);
        var first = button.ActualThemeVariant;
        row.Tree(scope);
        scope.Config = new ThemeConfigBuilder().WithAppearance(ThemeAppearance.Light).Build();
        await Program.Until(() => !Equals(button.ActualThemeVariant, first), TimeSpan.FromSeconds(2));
        scope.Config = null;
        await Program.Frame(host);
        row.Keep(config);
    }
}
