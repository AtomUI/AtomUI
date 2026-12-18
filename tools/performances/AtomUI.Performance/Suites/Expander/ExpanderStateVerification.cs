using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;
using AtomExpander = AtomUI.Desktop.Controls.Expander;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunExpanderStateVerification()
    {
        var failures = new List<string>();
        VerifyExpanderClosedParts(failures);
        VerifyExpanderNoArrowLifecycle(failures);
        VerifyExpanderAddOnLifecycle(failures);
        VerifyExpanderContentMotionLifecycle(failures);
        VerifyExpanderRuntimeStateSync(failures);
        VerifyExpanderTemplateStyles(failures);
        VerifyExpanderIconPositionRuntimeSync(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Expander state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Expander state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyExpanderClosedParts(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        using var _ = RealizeControl(expander);

        Expect(FindVisualByName<Control>(expander, "PART_ContentViewport") is { IsVisible: false },
            "Closed Expander should keep its static content viewport hidden.",
            failures);
        Expect(FindVisualByName<ContentPresenter>(expander, "PART_ContentPresenter") == null,
            "Closed Expander should not create PART_ContentPresenter before first expand.",
            failures);
        Expect(FindVisualByName<ContentPresenter>(expander, "PART_AddOnContentPresenter") is
                { Content: null, DesiredSize: { Width: 0, Height: 0 } },
            "The empty add-on slot must take no space.", failures);
        Expect(FindVisualByName<IconButton>(expander, "PART_ExpandButton")?.Icon is RightOutlined,
            "The default button must show the arrow.", failures);
    }

    private static void VerifyExpanderNoArrowLifecycle(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        expander.IsExpandIconVisible = false;
        using var realized = RealizeControl(expander);
        var button = FindVisualByName<IconButton>(expander, "PART_ExpandButton");
        Expect(button is { IsVisible: false, DesiredSize: { Width: 0, Height: 0 } },
            "A hidden icon must retain its semantic target without occupying layout space.", failures);

        expander.IsExpandIconVisible = true;
        RefreshLayout(realized.Window);
        Expect(button is { IsEffectivelyVisible: true, Icon: RightOutlined } && expander.ExpandIcon is null,
            "The default arrow belongs to the template.", failures);
        var custom = new SettingOutlined();
        expander.ExpandIcon = custom;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(button?.Icon, custom), "The supplied icon must replace the default.", failures);

        expander.IsExpandIconVisible = false;
        RefreshLayout(realized.Window);
        Expect(button is { IsVisible: false } && button.DesiredSize == default && expander.ExpandIcon == custom,
            "Hiding the button must preserve the supplied icon.", failures);
        expander.ExpandIcon = null;
        expander.IsExpandIconVisible = true;
        RefreshLayout(realized.Window);
        Expect(button?.Icon is RightOutlined && custom.GetVisualParent() is null &&
               ReferenceEquals(button, FindVisualByName<IconButton>(expander, "PART_ExpandButton")),
            "Clearing the icon must detach it and restore the arrow on the same button.", failures);
    }

    private static void VerifyExpanderAddOnLifecycle(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        using var realized = RealizeControl(expander);
        var presenter = FindVisualByName<ContentPresenter>(expander, "PART_AddOnContentPresenter");
        var addOn = new SettingOutlined();
        expander.AddOnContent = addOn;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(presenter?.Child, addOn), "The slot must display the supplied control.", failures);

        expander.AddOnContent = null;
        RefreshLayout(realized.Window);
        Expect(presenter is { Content: null, Child: null } && presenter.DesiredSize == default &&
               addOn.GetVisualParent() is null, "Clearing the slot must release its content and space.", failures);

        expander.AddOnContent = new SettingOutlined();
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(presenter?.Child, expander.AddOnContent) &&
               ReferenceEquals(presenter, FindVisualByName<ContentPresenter>(expander, "PART_AddOnContentPresenter")),
            "A replacement must reuse the add-on presenter.", failures);
    }

    private static void VerifyExpanderContentMotionLifecycle(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        expander.SetValue(AtomExpander.IsMotionEnabledProperty, false, Avalonia.Data.BindingPriority.Animation);
        Control? firstViewport;
        using (var realized = RealizeControl(expander))
        {
            Expect(FindVisualByName<Control>(expander, "PART_ContentViewport") is { IsVisible: false },
                "Closed Expander should keep its static content viewport hidden.",
                failures);

            expander.IsExpanded = true;
            RefreshLayout(realized.Window);
            firstViewport = FindVisualByName<Control>(expander, "PART_ContentViewport");
            var firstPresenter = GetMaterializedExpanderContentPresenter(expander);
            Expect(firstViewport != null,
                "Expander should create content viewport on first expand.",
                failures);
            Expect(firstPresenter != null,
                "Expander should create content presenter on first expand.",
                failures);

            expander.IsExpanded = false;
            RefreshLayout(realized.Window);
            Expect(CountExpanderVisualsByName(expander, "PART_ContentViewport") == 1,
                "Expander should keep one materialized content viewport after collapse, not duplicate it.",
                failures);

            expander.IsExpanded = true;
            RefreshLayout(realized.Window);
            var secondViewport = FindVisualByName<Control>(expander, "PART_ContentViewport");
            Expect(ReferenceEquals(firstViewport, secondViewport),
                "Expander should reuse the materialized content viewport on second expand.",
                failures);
            Expect(firstPresenter is not null && ReferenceEquals(firstPresenter, GetMaterializedExpanderContentPresenter(expander)),
                "Expander should not duplicate content presenter across expand/collapse toggles.",
                failures);
            Expect(firstPresenter?.TemplatedParent == expander,
                "Materialized content presenter should use Expander as templated parent.",
                failures);
            realized.Window.Content = null;
            RefreshLayout(realized.Window);
        }

        Expect(firstViewport == null || TopLevel.GetTopLevel(firstViewport) == null,
            "Detached Expander should detach its content viewport from the visual root.",
            failures);
        Expect(firstViewport == null || Math.Abs(firstViewport.Opacity - 1) < 0.001,
            "Detached Expander should release Motion's opacity cover.",
            failures);
    }

    private static void VerifyExpanderRuntimeStateSync(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        using var realized = RealizeControl(expander);

        var frame = FindVisualByName<PixelAlignedBorder>(expander, "PART_Frame");
        expander.BorderThickness = new Thickness(5);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(5),
            $"Expander should sync normal border thickness, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);

        SetMeasuredExpanderStyle(expander, FrameStyleVariant.Borderless);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(0),
            $"Borderless should update effective frame border at runtime, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);

        SetMeasuredExpanderStyle(expander, FrameStyleVariant.Ghost);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(0),
            $"Ghost should update effective frame border at runtime, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);

        SetMeasuredExpanderStyle(expander, FrameStyleVariant.Outlined);
        RefreshLayout(realized.Window);
        Expect(frame?.BorderThickness == new Thickness(5),
            $"Expander should restore effective frame border when ghost/borderless are cleared, actual {DescribeThickness(frame?.BorderThickness)}.",
            failures);
    }

    private static void VerifyExpanderTemplateStyles(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        expander.SetValue(AtomExpander.IsMotionEnabledProperty, false, Avalonia.Data.BindingPriority.Animation);
        expander.IsExpanded = true;
        using var realized = RealizeControl(expander);

        var headerDecorator = FindVisualByName<PixelAlignedBorder>(expander, "PART_HeaderDecorator");
        var contentPresenter = GetMaterializedExpanderContentPresenter(expander);
        Expect(headerDecorator is not null && headerDecorator.Padding != default,
            $"Default header padding should still come from the Expander theme, actual {DescribeThickness(headerDecorator?.Padding)}.",
            failures);
        Expect(contentPresenter is not null && contentPresenter.Padding != default,
            $"Body padding should still come from the Expander theme, actual {DescribeThickness(contentPresenter?.Padding)}.",
            failures);

        expander.HeaderPadding  = new Thickness(5);
        expander.ContentPadding = new Thickness(6);
        RefreshLayout(realized.Window);
        contentPresenter = GetMaterializedExpanderContentPresenter(expander);
        Expect(expander.ContentPadding == new Thickness(6),
            $"Expander.ContentPadding should keep the assigned custom value, actual {DescribeThickness(expander.ContentPadding)}.",
            failures);
        Expect(headerDecorator?.Padding == new Thickness(5),
            $"Custom HeaderPadding should override theme padding, actual {DescribeThickness(headerDecorator?.Padding)}.",
            failures);
        Expect(contentPresenter?.Padding == new Thickness(6),
            $"Custom ContentPadding should override theme padding, actual {DescribeThickness(contentPresenter?.Padding)}.",
            failures);
    }

    private static void VerifyExpanderIconPositionRuntimeSync(ICollection<string> failures)
    {
        var expander = CreateVerificationExpander();
        expander.AddOnContent = new SettingOutlined();
        using var realized = RealizeControl(expander);

        var expandButton = FindVisualByName<IconButton>(expander, "PART_ExpandButton");
        var addOnPresenter = FindVisualByName<ContentPresenter>(expander, "PART_AddOnContentPresenter");
        if (expandButton is null || addOnPresenter is null)
        {
            Expect(expandButton is not null,
                "Expander should create PART_ExpandButton for icon position verification.",
                failures);
            Expect(addOnPresenter is not null,
                "Expander should create PART_AddOnContentPresenter for icon position verification.",
                failures);
            return;
        }

        var title = FindVisualByName<ContentPresenter>(expander, "PART_HeaderPresenter");
        foreach (var position in new[] { ExpanderIconPosition.Start, ExpanderIconPosition.End, ExpanderIconPosition.Start })
        {
            expander.ExpandIconPosition = position;
            RefreshLayout(realized.Window);
            var start = position == ExpanderIconPosition.Start;
            Expect(title is not null && title.Bounds.Right <= addOnPresenter.Bounds.Left &&
                   (start ? expandButton.Bounds.Right <= title.Bounds.Left
                          : addOnPresenter.Bounds.Right <= expandButton.Bounds.Left),
                $"Icon, title and add-on must occupy separate slots at {position}.", failures);
        }
    }

    private static ContentPresenter? GetMaterializedExpanderContentPresenter(AtomExpander expander)
    {
        // ContentViewport has its own PART_ContentPresenter in a separate template.
        return expander.GetVisualDescendants().OfType<ContentPresenter>().FirstOrDefault(
            part => part.Name == "PART_ContentPresenter" && part.TemplatedParent == expander);
    }

    private static AtomExpander CreateVerificationExpander()
    {
        return new AtomExpander
        {
            Header  = "Header",
            Content = "Content"
        };
    }

    private static int CountExpanderVisualsByName(Control root, string name)
    {
        return root.GetSelfAndVisualDescendants()
                   .OfType<Control>()
                   .Count(control => control.Name == name);
    }
}
