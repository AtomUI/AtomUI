using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.VisualTree;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> PresentedContentPaths()
    {
        yield return new(typeof(D.ButtonSpinner), "forwarded-content-remount",
            (host, row) => RemountForwardedContent(host, row, new D.ButtonSpinner()));
        yield return new(typeof(D.SplitButton), "forwarded-content-remount",
            (host, row) => RemountForwardedContent(host, row, new D.SplitButton()));

        // Include only hosts whose shipped template can actually present Control content.
        Type[] types =
        [
            typeof(AdaptivePane), typeof(Col), typeof(AtomUI.Controls.Commons.SimpleButton), typeof(AtomUI.Controls.Primitives.ContentViewport),
            typeof(D.ArrowDecoratedBox), typeof(D.BorderBeam), typeof(D.BreadcrumbItem), typeof(D.Button),
            typeof(D.ButtonSpinner), typeof(D.Card), typeof(D.CardGridItem), typeof(D.CardMetaContent),
            typeof(D.CarouselPage), typeof(D.CheckBox), typeof(D.CheckableTag), typeof(D.CollapseItem),
            typeof(D.ComboBoxItem), typeof(D.DataGridCell), typeof(D.DataGridRowHeader), typeof(D.DialogButton),
            typeof(D.DropdownButton), typeof(D.Expander), typeof(D.FlyoutHost), typeof(D.FlyoutPresenter),
            typeof(D.GroupBox), typeof(D.HyperLinkButton), typeof(D.HyperLinkTextBlock), typeof(D.ListBoxItem),
            typeof(D.ListViewItem), typeof(D.NotificationCard), typeof(D.OptionButton), typeof(D.PopupConfirm),
            typeof(D.Primitives.CandidateListItem), typeof(D.RadioButton), typeof(D.ResetButton), typeof(D.Result),
            typeof(D.ScrollViewer), typeof(D.SegmentedItem), typeof(D.Spin), typeof(D.SplitButton), typeof(D.SplitView),
            typeof(D.Statistic), typeof(D.StepsItem), typeof(D.SubmitButton), typeof(D.TabItem), typeof(D.TabStripItem),
            typeof(D.TimeViewCell), typeof(D.TimelineItem), typeof(D.ToolTip), typeof(D.TransferListItem),
            typeof(D.UploadDropZone), typeof(D.UploadTrigger)
        ];
        foreach (var type in types)
        {
            yield return new(type, "release-presented-content", (host, row) => ReleaseContent(host, row, type));
        }
    }

    private static async Task RemountForwardedContent(DemoWindow host, Observation row, ContentControl owner)
    {
        var label = new TextBlock { Text = "Before" };
        var body = new Border { Child = label };
        owner.Content = body;
        await Mount(host, owner);
        row.Check(label.IsLoaded && body.TemplatedParent == null && label.TemplatedParent == null,
            "a forwarded subtree was adopted as part of the host template");
        row.Track(owner);
        row.Keep(body);
        host.Samples.Children.Remove(owner);
        await Program.Frame(host);
        owner.Content = "After";
        owner.ContentTemplate = new FuncDataTemplate<string>((value, _) => new TextBlock { Text = value });
        await Mount(host, owner);
        var replacement = owner.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == "After");
        row.Check(!body.IsLoaded && body.GetVisualParent() == null && replacement.IsLoaded,
            "a replacement content template did not take over on remount");
        row.Track(replacement);
        owner.Content = null;
        owner.ContentTemplate = null;
        await Program.Frame(host);
        row.Check(!replacement.IsLoaded, "generated content still attached");
        await Mount(host, body);
        row.Check(label.IsLoaded && !owner.IsVisualAncestorOf(label), "original subtree could not be reused");
        host.Samples.Children.Remove(body);
        await Program.Frame(host);
    }

    private static Control ContentSample(ContentControl owner)
    {
        switch (owner)
        {
            case AdaptivePane pane:
                return new AdaptiveLayout { Children = { pane }, Width = 480 };
            case D.CollapseItem item:
                item.Header = "Panel";
                return new D.Collapse { Items = { item } };
            case D.Expander expander:
                expander.IsExpanded = true;
                break;
            case D.TabItem tab:
                tab.Header = "First";
                return new D.TabControl { Items = { tab }, SelectedIndex = 0 };
        }
        return owner;
    }

    private static async Task ReleaseContent(DemoWindow host, Observation row, Type type)
    {
        var samples = new List<(ContentControl Owner, Control Root, Border Leaf)>();
        for (var i = 0; i < 2; i++)
        {
            var owner = (ContentControl)Activator.CreateInstance(type)!;
            var leaf = new Border { Background = Brushes.Blue, Width = 64, Height = 26 };
            owner.Content = leaf;
            var root = ContentSample(owner);
            samples.Add((owner, root, leaf));
            host.Samples.Children.Add(root);
            row.Track(owner);
            row.Keep(leaf);
        }
        await Program.Frame(host);
        foreach (var (owner, _, _) in samples)
        {
            if (owner is D.CollapseItem panel)
            {
                panel.IsSelected = true;
            }
        }
        await Program.Frame(host);
        foreach (var (owner, root, leaf) in samples)
        {
            row.Check(owner.IsLoaded && leaf.IsLoaded && leaf.GetVisualAncestors().Contains(root),
                "content not presented");
        }
        samples[0].Owner.Content = null;
        host.Samples.Children.Clear();
        await Program.Frame(host);
        samples[1].Owner.Content = null;
        await Program.Frame(host);
        foreach (var (owner, _, leaf) in samples)
        {
            row.Check(!owner.IsLoaded && !leaf.IsLoaded && leaf.GetVisualParent() == null,
                "old content still attached");
        }
    }
}
