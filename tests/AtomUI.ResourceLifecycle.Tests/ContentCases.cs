using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> ContentPaths()
    {
        yield return new(typeof(D.Pagination), "resize-pages", (host, row) => Pages(host, row,
            new D.Pagination { IsShowQuickJumper = true, IsShowSizeChanger = true }));
        yield return new(typeof(D.SimplePagination), "resize-simple-pages", (host, row) => Pages(host, row,
            new D.SimplePagination()));
        yield return new(typeof(D.NumericUpDown), "number-range-precision", Number);
        yield return new(typeof(D.SelectableTextBlock), "selection-clear-remount", Selection);
        yield return new(typeof(D.HighlightableTextBlock), "pattern-ranges-replace", Highlight);
        yield return new(typeof(D.HyperLinkTextBlock), "text-action-remount", Link);
        yield return new(typeof(D.ScrollViewer), "scroll-content-replace", ScrollContent);
        yield return new(typeof(Avatar), "initials-image-fallback", AvatarImage);
    }

    private static async Task Pages(DemoWindow host, Observation row, D.AbstractPagination page)
    {
        page.Total = 91;
        page.PageSize = 10;
        await Mount(host, page);
        page.CurrentPage = 9;
        await Program.Frame(host);
        row.Check(page.CurrentPage == 9 && page.PageCount == 10, "initial page segment");
        row.Tree(page);
        page.PageSize = 20;
        page.Total = 38;
        await Program.Frame(host);
        row.Check(page.PageCount == 2 && page.CurrentPage <= 2, "current page outside new bounds");
        page.IsHideOnSinglePage = true;
        page.Total = 10;
        await Program.Frame(host);
        row.Check(page.PageCount == 1, "single page");
        page.Total = 126;
        await Program.Frame(host);
        row.Check(page.PageCount == 7, "pages not restored");
    }

    private static async Task Number(DemoWindow host, Observation row)
    {
        var number = new D.NumericUpDown { Minimum = -10, Maximum = 10, Digits = 2, Value = 5.75m };
        await Mount(host, number);
        row.Tree(number);
        row.Check(number.Value == 5.75m, "number assignment");
        number.IsStringMode = true;
        number.StringValue = "7.25";
        await Program.Frame(host);
        row.Check(number.StringValue == "7.25", "string value");
        number.IsStringMode = false;
        number.Value = null;
        await Program.Frame(host);
        row.Check(number.Value == null, "cleared value");
    }

    private static async Task Selection(DemoWindow host, Observation row)
    {
        var label = new D.SelectableTextBlock { Text = "one two three" };
        await Mount(host, label);
        label.Select(4, 3);
        await Program.Frame(host);
        row.Tree(label);
        row.Check(label.SelectionLength == 3 && label.IsTextSelected, "first selection");
        label.Select(0, 0);
        host.Samples.Children.Clear();
        await Program.Frame(host);
        label.Text = "updated";
        await Mount(host, label);
        row.Check(!label.IsTextSelected, "previous selection");
        label.Select(1..4);
        row.Check(label.SelectionLength == 3, "selection after reattach");
    }

    private static async Task Highlight(DemoWindow host, Observation row)
    {
        var text = new D.HighlightableTextBlock { Text = "Red blue red", HighlightText = "red", IsCaseSensitive = false };
        await Mount(host, text);
        row.Tree(text);
        text.HighlightText = null;
        text.HighlightRanges = [0..3, 4..8];
        await Program.Frame(host);
        row.Check(text.HighlightRanges.Count == 2 && text.Bounds.Width > 0, "highlight ranges");
        text.HighlightRanges = null;
        text.Text = "new content";
        await Program.Frame(host);
        row.Check(text.HighlightText == null && text.HighlightRanges == null, "old highlighter");
    }

    private static async Task Link(DemoWindow host, Observation row)
    {
        var link = new D.HyperLinkTextBlock { Content = "Open document" };
        var clicks = 0;
        link.Click += (_, _) => clicks++;
        for (var i = 0; i < 2; i++)
        {
            await Mount(host, link);
            row.Tree(link);
            link.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            row.Check(clicks == i + 1, "duplicate activation");
            host.Samples.Children.Clear();
            await Program.Frame(host);
            link.Content = "Reopen";
        }
    }

    private static async Task ScrollContent(DemoWindow host, Observation row)
    {
        var content = new D.TextBlock { Height = 1600, Text = "Document" };
        var scroll = new D.ScrollViewer { Height = 220, Content = content };
        await Mount(host, scroll);
        scroll.ScrollToEnd();
        await Program.Frame(host);
        row.Tree(scroll);
        row.Check(scroll.Offset.Y > 0 && scroll.GetVisualDescendants().OfType<D.ScrollBar>().Any(), "scroll bar");
        scroll.Content = new Border { Height = 40 };
        await Program.Frame(host);
        row.Check(!content.IsLoaded && scroll.Offset.Y == 0, "old extent");
    }

    private static async Task AvatarImage(DemoWindow host, Observation row)
    {
        var avatar = new Avatar { Text = "A", Source = new BytesImageSource(SampleImage()) };
        await Mount(host, avatar);
        row.Tree(avatar);
        avatar.FallbackSource = avatar.Source;
        avatar.Source = new BytesImageSource(new byte[] { 0, 37, 5 });
        await Program.Frame(host);
        avatar.Source = null;
        avatar.FallbackSource = null;
        avatar.Text = "Z";
        await Program.Frame(host);
        row.Check(avatar.Text == "Z" && avatar.Source == null, "initials not restored");
    }
}
