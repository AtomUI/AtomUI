using AtomUI.Controls;
using AtomUI.Controls.Commons;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> StatePaths()
    {
        yield return new(typeof(D.OptionButtonGroup), "selection-orientation-remove", Options);
        yield return new(typeof(D.Alert), "close-icon-dispatch", Alert);
        yield return new(typeof(D.Calendar), "month-year-switch", (host, row) => DateModes(host, row, new D.Calendar()));
        yield return new(typeof(D.LunarCalendar), "lunar-year-switch", (host, row) => DateModes(host, row, new D.LunarCalendar()));
        yield return new(typeof(D.CircleProgress), "circle-pulse-stop", (host, row) => Pulse(host, row, new D.CircleProgress()));
        yield return new(typeof(D.DashboardProgress), "dashboard-pulse-stop", (host, row) => Pulse(host, row, new D.DashboardProgress()));
        yield return new(typeof(D.StepsProgressBar), "steps-pulse-stop", (host, row) => Pulse(host, row, new D.StepsProgressBar()));
        yield return new(typeof(D.ProgressBar), "line-pulse-stop", (host, row) => Pulse(host, row, new D.ProgressBar()));
        yield return new(typeof(D.MarqueeLabel), "overflow-stop-restart", Marquee);
        yield return new(typeof(D.CountBadge), "count-overflow-retarget", CountBadge);
        yield return new(typeof(D.OtpLineEdit), "mask-shorten-clear", Otp);
        yield return new(typeof(D.QRCode), "expire-reload-scan", Code);
        yield return new(typeof(D.Rate), "half-star-count-reset", Rating);
        yield return new(typeof(D.SplitView), "reverse-pane-remove", Pane);
        yield return new(typeof(D.SearchEdit), "enter-submit-remount", Search);
        yield return new(typeof(D.Statistic), "precision-loading-restore", Statistic);
        yield return new(typeof(D.Tag), "close-button-recreate", CloseTag);
        yield return new(typeof(D.TextArea), "replace-selection-multiline", (host, row) => Editing(host, row, new D.TextArea()));
        yield return new(typeof(D.TextBox), "replace-selection-single", (host, row) => Editing(host, row, new D.TextBox()));
        yield return new(typeof(D.ToggleIconButton), "toggle-content-remove", (host, row) => CheckButton(host, row, new D.ToggleIconButton()));
        yield return new(typeof(D.WindowTitleBarToggleButton), "title-toggle-remove", (host, row) => CheckButton(host, row, new D.WindowTitleBarToggleButton()));
    }

    private static async Task Options(DemoWindow host, Observation row)
    {
        var one = new D.OptionButton { Content = "A" };
        var two = new D.OptionButton { Content = "B" };
        var group = new D.OptionButtonGroup { Items = { one, two } };
        await Mount(host, group);
        group.SelectedIndex = 1;
        await Program.Frame(host);
        row.Tree(group);
        row.Check(two.IsChecked == true && group.GetVisualDescendants().OfType<OptionButtonGroupChrome>().Any(),
            "option selection or chrome missing");
        group.Orientation = Orientation.Vertical;
        group.Items.Remove(two);
        await Program.Frame(host);
        row.Check(!two.IsLoaded && group.SelectedItem != two, "selected option retained");
    }

    private static async Task Alert(DemoWindow host, Observation row)
    {
        var alert = new D.Alert { Message = "Retry", IsClosable = true, IsShowIcon = true };
        var requests = 0;
        alert.CloseRequest += (_, _) => requests++;
        await Mount(host, alert);
        row.Tree(alert);
        var close = alert.GetVisualDescendants().OfType<D.IconButton>().Single(b => b.Name == "PART_CloseBtn");
        close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        row.Check(requests == 1, "close request count");
        alert.IsClosable = false;
        await Program.Frame(host);
        row.Check(!close.IsEffectivelyVisible, "old close action");
    }

    private static async Task DateModes(DemoWindow host, Observation row, D.Calendar calendar)
    {
        calendar.Value = new DateTime(2024, 2, 29);
        await Mount(host, calendar);
        row.Tree(calendar);
        calendar.Mode = D.CalendarMode.Year;
        await Program.Frame(host);
        row.Check(calendar.Mode == D.CalendarMode.Year, "year panel");
        calendar.Value = new DateTime(2025, 3, 1);
        calendar.Mode = D.CalendarMode.Month;
        await Program.Frame(host);
        row.Check(calendar.Value.Month == 3 && calendar.Mode == D.CalendarMode.Month, "month restore");
    }

    private static async Task Pulse(DemoWindow host, Observation row, AbstractProgressBar bar)
    {
        bar.IsIndeterminate = true;
        await Mount(host, bar);
        row.Tree(bar);
        row.Check(bar.IsIndeterminate, "indeterminate mode");
        bar.IsIndeterminate = false;
        bar.Value = 46;
        await Program.Until(() => Math.Abs(bar.Percentage - 46) < 0.01, TimeSpan.FromSeconds(2));
        bar.IsIndeterminate = true;
        await Program.Frame(host);
    }

    private static async Task Marquee(DemoWindow host, Observation row)
    {
        var label = new D.MarqueeLabel { Text = new string('W', 100), Width = 160, StartDelay = TimeSpan.Zero };
        await Mount(host, label);
        row.Tree(label);
        row.Check(label.Bounds.Width == 160, "viewport");
        label.Text = "Fits";
        await Program.Frame(host);
        label.IsMotionEnabled = false;
        label.Text = new string('M', 100);
        await Program.Frame(host);
        label.IsMotionEnabled = true;
        await Program.Frame(host);
    }

    private static async Task CountBadge(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "Files" };
        var badge = new D.CountBadge { DecoratedTarget = first, Count = 9, OverflowCount = 10 };
        await Mount(host, badge);
        row.Tree(badge);
        badge.Count = 11;
        await Program.Frame(host);
        row.Check(badge.IsEffectiveBadgeVisible, "overflow indicator");
        badge.DecoratedTarget = new D.Button { Content = "Messages" };
        badge.Count = 0;
        badge.IsZeroVisible = false;
        await Program.Frame(host);
        row.Check(!first.IsLoaded && !badge.IsEffectiveBadgeVisible, "zero count or previous target");
    }

    private static async Task Otp(DemoWindow host, Observation row)
    {
        var input = new D.OtpLineEdit { Length = 6, Text = "123456", IsMasked = true };
        await Mount(host, input);
        row.Tree(input);
        input.Clear();
        input.Length = 4;
        input.IsMasked = false;
        input.Text = "4321";
        await Program.Frame(host);
        row.Check(input.Text == "4321" && !input.IsMasked, "new cells");
        input.Clear();
        row.Check(string.IsNullOrEmpty(input.Text), "stale code");
    }

    private static async Task Code(DemoWindow host, Observation row)
    {
        var qr = new D.QRCode { Value = "item-a" };
        await Mount(host, qr);
        foreach (var state in new[] { QRCodeStatus.Expired, QRCodeStatus.Loading, QRCodeStatus.Active, QRCodeStatus.Scanned })
        {
            qr.Status = state;
            if (state == QRCodeStatus.Loading)
            {
                qr.Value = "item-b";
            }
            await Program.Frame(host);
            row.Check(qr.Status == state, "status transition");
            row.Tree(qr);
        }
    }

    private static async Task Rating(DemoWindow host, Observation row)
    {
        var rate = new D.Rate { Count = 5, IsAllowHalf = true, Value = 2.5 };
        await Mount(host, rate);
        row.Tree(rate);
        row.Check(rate.Value == 2.5, "half selection");
        rate.Count = 7;
        rate.Value = 6;
        await Program.Frame(host);
        row.Check(rate.Value == 6, "rating replacement");
        rate.Value = null;
        await Program.Frame(host);
    }

    private static async Task Pane(DemoWindow host, Observation row)
    {
        var first = new D.Button { Content = "Navigation" };
        var view = new D.SplitView { Pane = first, Content = new D.TextBlock { Text = "Document" } };
        await Mount(host, view);
        view.IsPaneOpen = true;
        await Program.Frame(host);
        row.Tree(view);
        row.Check(view.IsPaneOpen && first.IsLoaded, "pane not displayed");
        view.IsPaneOpen = false;
        await Program.Frame(host);
        view.Pane = new D.Button { Content = "Tools" };
        view.IsPaneOpen = true;
        await Program.Frame(host);
        row.Check(!first.IsLoaded && view.IsPaneOpen, "reversed pane");
    }

    private static async Task Search(DemoWindow host, Observation row)
    {
        var input = new D.SearchEdit { Text = "example", IsSearchOnEnterEnabled = true };
        var requests = 0;
        input.SearchRequested += (_, _) => requests++;
        for (var i = 1; i <= 2; i++)
        {
            await Mount(host, input);
            input.Focus();
            row.Check(input.IsFocused, "search editor focus");
            input.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            input.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyUpEvent, Key = Key.Enter });
            row.Check(requests == i, $"search request count {requests}/{i}");
            input.IsOperating = true;
            await Program.Frame(host);
            row.Tree(input);
            host.Samples.Children.Clear();
            await Program.Frame(host);
            input.IsOperating = false;
        }
    }

    private static async Task Statistic(DemoWindow host, Observation row)
    {
        var statistic = new D.Statistic { Value = 1234.5, Precision = 2 };
        await Mount(host, statistic);
        row.Tree(statistic);
        var original = statistic.EffectiveContent;
        statistic.IsLoading = true;
        statistic.Value = 145.6;
        await Program.Frame(host);
        statistic.IsLoading = false;
        await Program.Frame(host);
        row.Check(!Equals(original, statistic.EffectiveContent), "stale formatted value");
    }

    private static async Task CloseTag(DemoWindow host, Observation row)
    {
        var tag = new D.Tag { Text = "Label", IsClosable = true };
        await Mount(host, tag);
        row.Tree(tag);
        row.Check(tag.EffectiveCloseIcon != null, "no tag action");
        tag.IsClosable = false;
        await Program.Frame(host);
        row.Check(tag.EffectiveCloseIcon == null, "old action");
        tag.IsClosable = true;
        await Program.Frame(host);
        row.Check(tag.EffectiveCloseIcon != null, "action did not return");
    }

    private static async Task Editing(DemoWindow host, Observation row, Avalonia.Controls.TextBox input)
    {
        input.Text = input is D.TextArea ? "one\ntwo" : "one";
        await Mount(host, input);
        row.Tree(input);
        input.Focus();
        input.SelectAll();
        row.Check(input.SelectedText == input.Text, "selection");
        input.SelectedText = "edited";
        await Program.Frame(host);
        row.Check(input.Text == "edited", "replace");
        input.Text = "";
        input.IsReadOnly = true;
        await Program.Frame(host);
    }

    private static async Task CheckButton(DemoWindow host, Observation row, Avalonia.Controls.Primitives.ToggleButton toggle)
    {
        await Mount(host, toggle);
        toggle.IsChecked = true;
        await Program.Frame(host);
        row.Tree(toggle);
        row.Check(toggle.IsChecked == true, "toggle on");
        toggle.IsChecked = false;
        host.Samples.Children.Clear();
        await Program.Frame(host);
        await Mount(host, toggle);
        row.Check(toggle.IsChecked == false && toggle.IsLoaded, "toggle reset");
    }
}
