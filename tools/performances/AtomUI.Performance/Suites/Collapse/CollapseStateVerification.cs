using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunCollapseStateVerification()
    {
        var failures = new List<string>();
        VerifyCollapseClosedTemplate(failures);
        VerifyCollapseNoArrowLifecycle(failures);
        VerifyCollapseAddOnLifecycle(failures);
        VerifyCollapseContentMotionLifecycle(failures);
        VerifyCollapsePaddingAndBorderSync(failures);
        VerifyCollapsePaddingBindingsReleaseOnRemove(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Collapse state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Collapse state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyCollapseClosedTemplate(ICollection<string> failures)
    {
        var item = CreateVerificationItem();
        var collapse = CreateVerificationCollapse(item);
        using var _ = RealizeControl(collapse);

        var viewport = FindVisualByName<Control>(item, "PART_ContentViewport");
        Expect(viewport != null,
            "Closed CollapseItem should keep static PART_ContentViewport in the template.",
            failures);
        Expect(viewport?.IsVisible == false,
            "Closed CollapseItem should hide PART_ContentViewport before first expand.",
            failures);
        var frame = (viewport as ContentViewport)?.Content as PixelAlignedBorder;
        var contentPresenter = frame?.Child as ContentPresenter;
        Expect(contentPresenter?.Name == "PART_ContentPresenter",
            "Closed CollapseItem should keep static PART_ContentPresenter in the template.",
            failures);
        Expect(contentPresenter == null || contentPresenter.TemplatedParent == item,
            "Closed CollapseItem content presenter should use CollapseItem as templated parent.",
            failures);
        var addonPresenter = FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_AddOnContentPresenter");
        Expect(addonPresenter != null,
            "CollapseItem without AddOnContent should keep static PART_AddOnContentPresenter.",
            failures);
        Expect(addonPresenter?.Content is null,
            "CollapseItem without AddOnContent should keep addon presenter empty.",
            failures);
        Expect(FindVisualByName<IconButton>(item, "PART_ExpandButton") != null,
            "Default CollapseItem should still create PART_ExpandButton.",
            failures);
    }

    private static void VerifyCollapseNoArrowLifecycle(ICollection<string> failures)
    {
        var item = CreateVerificationItem();
        item.IsExpandIconVisible = false;
        var collapse = CreateVerificationCollapse(item);
        using var realized = RealizeControl(collapse);

        var firstButton = FindCollapseItemTemplatePart<IconButton>(item, "PART_ExpandButton");
        Expect(firstButton != null,
            "No-arrow CollapseItem should keep static PART_ExpandButton in the template.",
            failures);
        Expect(firstButton?.IsVisible == false,
            "No-arrow CollapseItem should hide PART_ExpandButton.",
            failures);
        Expect(firstButton?.Icon is not null,
            "No-arrow CollapseItem keeps the default expand icon for static template reuse.",
            failures);

        item.IsExpandIconVisible = true;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstButton, FindCollapseItemTemplatePart<IconButton>(item, "PART_ExpandButton")),
            "CollapseItem should reuse the static PART_ExpandButton when IsExpandIconVisible becomes true.",
            failures);
        Expect(firstButton?.IsVisible == true,
            "CollapseItem should show PART_ExpandButton when IsExpandIconVisible becomes true.",
            failures);
        Expect(firstButton?.Icon is not null,
            "CollapseItem should keep the default icon when expand button is visible.",
            failures);

        item.IsExpandIconVisible = false;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstButton, FindCollapseItemTemplatePart<IconButton>(item, "PART_ExpandButton")),
            "CollapseItem should keep the static PART_ExpandButton when IsExpandIconVisible becomes false.",
            failures);
        Expect(firstButton?.IsVisible == false,
            "CollapseItem should hide PART_ExpandButton when IsExpandIconVisible becomes false.",
            failures);
        Expect(firstButton?.Icon is not null,
            "CollapseItem should keep the default expand icon for static template reuse.",
            failures);

        item.IsExpandIconVisible = true;
        RefreshLayout(realized.Window);
        var secondButton = FindCollapseItemTemplatePart<IconButton>(item, "PART_ExpandButton");
        Expect(ReferenceEquals(firstButton, secondButton),
            "CollapseItem should reuse PART_ExpandButton across visibility toggles.",
            failures);
    }

    private static void VerifyCollapseAddOnLifecycle(ICollection<string> failures)
    {
        var item = CreateVerificationItem();
        var collapse = CreateVerificationCollapse(item);
        using var realized = RealizeControl(collapse);

        var firstPresenter = FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_AddOnContentPresenter");
        Expect(firstPresenter != null,
            "CollapseItem without addon should keep static addon presenter.",
            failures);
        Expect(firstPresenter?.Content is null,
            "CollapseItem without addon should keep addon presenter empty.",
            failures);

        var addOn = new SettingOutlined();
        item.AddOnContent = addOn;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstPresenter, FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_AddOnContentPresenter")),
            "CollapseItem should reuse the static addon presenter when AddOnContent is assigned.",
            failures);
        Expect(ReferenceEquals(firstPresenter?.Content, addOn),
            "Addon presenter should bind to AddOnContent.",
            failures);

        item.AddOnContent = null;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstPresenter, FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_AddOnContentPresenter")),
            "CollapseItem should keep the static addon presenter when AddOnContent is cleared.",
            failures);
        Expect(firstPresenter?.Content == null,
            "Addon presenter should clear Content.",
            failures);
        Expect(addOn.GetVisualParent() == null,
            "Cleared addon content should not keep a visual parent.",
            failures);

        item.AddOnContent = new SettingOutlined();
        RefreshLayout(realized.Window);
        var secondPresenter = FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_AddOnContentPresenter");
        Expect(ReferenceEquals(firstPresenter, secondPresenter),
            "CollapseItem should reuse addon presenter across Content toggles.",
            failures);
    }

    private static void VerifyCollapseContentMotionLifecycle(ICollection<string> failures)
    {
        var item = CreateVerificationItem();
        var collapse = CreateVerificationCollapse(item);
        collapse.IsMotionEnabled = false;
        using var realized = RealizeControl(collapse);

        var firstViewport = FindCollapseItemTemplatePart<Control>(item, "PART_ContentViewport");
        Expect(firstViewport != null,
            "Closed CollapseItem should keep static content viewport.",
            failures);
        Expect(firstViewport?.IsVisible == false,
            "Closed CollapseItem should hide content viewport before first expand.",
            failures);

        item.IsSelected = true;
        RefreshLayout(realized.Window);
        var firstPresenter = FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_ContentPresenter");
        Expect(firstViewport != null,
            "CollapseItem should keep content viewport on first expand.",
            failures);
        Expect(firstPresenter != null,
            "CollapseItem should keep content presenter on first expand.",
            failures);
        Expect(firstViewport?.IsVisible == true,
            "Expanded CollapseItem should show content viewport.",
            failures);

        item.IsSelected = false;
        RefreshLayout(realized.Window);
        Expect(CountCollapseVisualsByName(item, "PART_ContentViewport") == 1,
            "CollapseItem should keep one materialized content viewport after collapse, not duplicate it.",
            failures);

        item.IsSelected = true;
        RefreshLayout(realized.Window);
        var secondViewport = FindCollapseItemTemplatePart<Control>(item, "PART_ContentViewport");
        Expect(ReferenceEquals(firstViewport, secondViewport),
            "CollapseItem should reuse the materialized content viewport on second expand.",
            failures);
        Expect(ReferenceEquals(firstPresenter, FindCollapseItemTemplatePart<ContentPresenter>(item, "PART_ContentPresenter")),
            "CollapseItem should not duplicate content presenter across expand/collapse toggles.",
            failures);
        Expect(firstPresenter == null || firstPresenter.TemplatedParent == item,
            "Materialized content presenter should use CollapseItem as templated parent.",
            failures);
    }

    private static void VerifyCollapsePaddingAndBorderSync(ICollection<string> failures)
    {
        var normalItem = CreateVerificationItem();
        var explicitItem = CreateVerificationItem();
        var lastItem = CreateVerificationItem();
        explicitItem.HeaderPadding = new Thickness(3);
        explicitItem.ContentPadding = new Thickness(4);
        explicitItem.IsSelected = true;
        lastItem.IsSelected = true;
        var collapse = CreateVerificationCollapse(normalItem, explicitItem, lastItem);
        collapse.IsMotionEnabled = false;
        using var realized = RealizeControl(collapse);

        collapse.ItemHeaderPadding = new Thickness(7);
        collapse.ItemContentPadding = new Thickness(9);
        RefreshLayout(realized.Window);
        Expect(FindCollapseItemTemplatePart<PixelAlignedBorder>(normalItem, "PART_HeaderDecorator")?.Padding == new Thickness(7),
            "Collapse.ItemHeaderPadding should update prepared items dynamically.",
            failures);
        Expect(GetCollapseBody(normalItem)?.Padding == new Thickness(9),
            "Collapse.ItemContentPadding should update prepared items dynamically.",
            failures);
        Expect(FindCollapseItemTemplatePart<PixelAlignedBorder>(explicitItem, "PART_HeaderDecorator")?.Padding == new Thickness(3),
            "Collapse should not override an item-level HeaderPadding local value.",
            failures);
        Expect(GetCollapseBody(explicitItem)?.Padding == new Thickness(4),
            "Collapse should not override an item-level ContentPadding local value.",
            failures);
        Expect(normalItem.ItemBorderThickness == new Thickness(0, 0, 0, 1),
            $"Collapsed non-last CollapseItem should keep an item shell bottom separator, actual {DescribeThickness(normalItem.ItemBorderThickness)}.",
            failures);
        Expect(normalItem.ContentBorderThickness == new Thickness(0, 1, 0, 0),
            $"Collapsed CollapseItem should keep the constant content top separator (content frame is hidden while collapsed), actual {DescribeThickness(normalItem.ContentBorderThickness)}.",
            failures);
        Expect(explicitItem.ItemBorderThickness == new Thickness(0, 0, 0, 1),
            $"Expanded non-last CollapseItem should keep the item shell bottom separator, actual {DescribeThickness(explicitItem.ItemBorderThickness)}.",
            failures);
        Expect(explicitItem.ContentBorderThickness == new Thickness(0, 1, 0, 0),
            $"Expanded non-last CollapseItem should use the content top separator, actual {DescribeThickness(explicitItem.ContentBorderThickness)}.",
            failures);
        Expect(lastItem.ItemBorderThickness == new Thickness(0),
            $"Expanded last CollapseItem should not keep an item shell border, actual {DescribeThickness(lastItem.ItemBorderThickness)}.",
            failures);
        Expect(lastItem.ContentBorderThickness == new Thickness(0, 1, 0, 0),
            $"Expanded last CollapseItem should keep only the content top separator, actual {DescribeThickness(lastItem.ContentBorderThickness)}.",
            failures);

        normalItem.IsSelected = true;
        collapse.ItemHeaderPadding = new Thickness(11);
        collapse.ItemContentPadding = new Thickness(13);
        RefreshLayout(realized.Window);
        Expect(FindCollapseItemTemplatePart<PixelAlignedBorder>(normalItem, "PART_HeaderDecorator")?.Padding == new Thickness(11),
            "Collapse.ItemHeaderPadding binding should update after the first assignment.",
            failures);
        Expect(GetCollapseBody(normalItem)?.Padding == new Thickness(13),
            "Collapse.ItemContentPadding binding should update after the first assignment.",
            failures);

        var frame = FindVisualByName<PixelAlignedBorder>(collapse, "PART_Frame");
        collapse.BorderThickness = new Thickness(5);
        SetMeasuredCollapseStyle(collapse, FrameStyleVariant.Ghost);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(0),
            $"Ghost style should update effective frame border at runtime, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);

        SetMeasuredCollapseStyle(collapse, FrameStyleVariant.Borderless);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(0),
            $"Borderless style should update effective frame border at runtime, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);

        SetMeasuredCollapseStyle(collapse, FrameStyleVariant.Outlined);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(5),
            $"Collapse should restore effective frame border when ghost/borderless are cleared, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);
    }

    private static void VerifyCollapsePaddingBindingsReleaseOnRemove(ICollection<string> failures)
    {
        var item = CreateVerificationItem();
        item.IsSelected = true;
        var collapse = CreateVerificationCollapse(item);
        using var realized = RealizeControl(collapse);

        collapse.ItemHeaderPadding = new Thickness(7);
        collapse.ItemContentPadding = new Thickness(9);
        RefreshLayout(realized.Window);
        Expect(FindCollapseItemTemplatePart<PixelAlignedBorder>(item, "PART_HeaderDecorator")?.Padding == new Thickness(7),
            "Collapse.ItemHeaderPadding should bind to a realized item before removal.",
            failures);
        Expect(GetCollapseBody(item)?.Padding == new Thickness(9),
            "Collapse.ItemContentPadding should bind to a realized item before removal.",
            failures);

        collapse.Items.Remove(item);
        RefreshLayout(realized.Window);
        var next = CreateVerificationCollapse(item);
        next.ItemHeaderPadding = new Thickness(4);
        next.ItemContentPadding = new Thickness(6);
        using var mounted = RealizeControl(next);

        collapse.ItemHeaderPadding = new Thickness(21);
        collapse.ItemContentPadding = new Thickness(23);
        RefreshLayout(mounted.Window);
        Expect(FindCollapseItemTemplatePart<PixelAlignedBorder>(item, "PART_HeaderDecorator")?.Padding == new Thickness(4),
            "Removed CollapseItem should not keep a live ItemHeaderPadding binding.",
            failures);
        Expect(GetCollapseBody(item)?.Padding == new Thickness(6),
            "Removed CollapseItem should not keep a live ItemContentPadding binding.",
            failures);
    }

    private static Collapse CreateVerificationCollapse(params CollapseItem[] items)
    {
        var collapse = new Collapse();
        foreach (var item in items)
        {
            collapse.Items.Add(item);
        }
        return collapse;
    }

    private static CollapseItem CreateVerificationItem()
    {
        return new CollapseItem
        {
            Header = "Header",
            Content = "Content"
        };
    }

    // A closed viewport can own the body before it joins the visual tree.
    private static PixelAlignedBorder? GetCollapseBody(CollapseItem item) =>
        FindCollapseItemTemplatePart<ContentViewport>(item, "PART_ContentViewport")?.Content as PixelAlignedBorder;

    private static int CountCollapseVisualsByName(Control root, string name)
    {
        return root.GetSelfAndVisualDescendants()
                   .OfType<Control>()
                   .Count(control => control.Name == name);
    }

    private static T? FindCollapseItemTemplatePart<T>(CollapseItem item, string name)
        where T : Control
    {
        return item.GetSelfAndVisualDescendants()
                   .OfType<T>()
                   .FirstOrDefault(control => control.Name == name &&
                                              ReferenceEquals(control.TemplatedParent, item));
    }

    private static string DescribeThickness(Thickness? thickness)
    {
        return thickness is null
            ? "<null>"
            : $"{thickness.Value.Left},{thickness.Value.Top},{thickness.Value.Right},{thickness.Value.Bottom}";
    }
}
