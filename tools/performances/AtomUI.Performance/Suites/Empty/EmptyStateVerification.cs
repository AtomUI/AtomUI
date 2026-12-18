using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Presenters;
using SvgControl = Avalonia.Svg.Svg;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunEmptyStateVerification()
    {
        var failures = new List<string>();
        VerifyEmptyDescriptionVisibility(failures);
        VerifyEmptyImagePriority(failures);
        VerifyEmptyImageStateSwitching(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Empty state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Empty state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyEmptyDescriptionVisibility(ICollection<string> failures)
    {
        var empty = new Empty
        {
            PresetImage          = PresetEmptyImage.Default,
            IsDescriptionVisible = false
        };

        using var realized = RealizeControl(empty);
        var description = FindVisualByName<ContentPresenter>(empty, "Description");
        Expect(description is { IsVisible: false },
            "Empty should not show Description when IsDescriptionVisible is false.",
            failures);

        empty.SetCurrentValue(Empty.IsDescriptionVisibleProperty, true);
        RefreshLayout(realized.Window);
        description = FindVisualByName<ContentPresenter>(empty, "Description");
        Expect(description is { IsEffectivelyVisible: true, Content: string { Length: > 0 } },
            "Empty should show Description after IsDescriptionVisible becomes true.",
            failures);

        empty.SetCurrentValue(Empty.IsDescriptionVisibleProperty, false);
        RefreshLayout(realized.Window);
        description = FindVisualByName<ContentPresenter>(empty, "Description");
        Expect(description is { IsVisible: false },
            "Empty should hide Description again after IsDescriptionVisible becomes false.",
            failures);
    }

    private static void VerifyEmptyImagePriority(ICollection<string> failures)
    {
        var empty = new Empty
        {
            PresetImage = PresetEmptyImage.Simple
        };
        using var realized = RealizeControl(empty);
        var svg = FindVisualByName<SvgControl>(empty, "PART_SvgImage");
        empty.SetCurrentValue(Empty.SvgPathProperty, GetEmptySvgPath());
        empty.SetCurrentValue(Empty.SvgMarkupProperty, EmptyInlineSvgSource);
        empty.SetCurrentValue(Empty.ImageProperty, "custom");
        RefreshLayout(realized.Window);
        Expect(svg is { IsVisible: false, Path: null, Source: null } &&
               FindVisualByName<ContentPresenter>(empty, "ImageContent") is { IsVisible: true, Content: "custom" },
            "Custom content should take precedence over both SVG inputs and the preset.", failures);
        empty.SetCurrentValue(Empty.ImageProperty, null);
        RefreshLayout(realized.Window);
        Expect(svg is { IsVisible: true, Path: null } && svg.Source == EmptyInlineSvgSource,
            "Clearing content should restore inline SVG.", failures);
        empty.SetCurrentValue(Empty.SvgMarkupProperty, "  ");
        RefreshLayout(realized.Window);
        Expect(svg is { Source: null } && svg.Path == GetEmptySvgPath(),
            "Blank markup should restore the SVG path.", failures);
        empty.SetCurrentValue(Empty.IsImageVisibleProperty, false);
        empty.SetCurrentValue(Empty.SvgPathProperty, null);
        RefreshLayout(realized.Window);
        Expect(svg is { IsVisible: false, Path: null, Source: null },
            "Hidden images should release both SVG inputs.", failures);
        empty.SetCurrentValue(Empty.IsImageVisibleProperty, true);
        RefreshLayout(realized.Window);
        Expect(svg is { IsVisible: true, Source: not null, Path: null } && empty.PresetImage == PresetEmptyImage.Simple,
            "Showing the image should resolve the current preset.", failures);
    }

    private static void VerifyEmptyImageStateSwitching(ICollection<string> failures)
    {
        var empty = new Empty();

        using var realized = RealizeControl(empty);
        var firstSvg = FindVisualByName<SvgControl>(empty, "PART_SvgImage");
        Expect(firstSvg != null,
            "Empty should create Svg presenter when PresetImage is set.",
            failures);
        Expect(firstSvg is { Source: not null, Path: null },
            "Empty built-in preset should use Source and clear Path.",
            failures);

        empty.SetCurrentValue(Empty.PresetImageProperty, null);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstSvg, FindVisualByName<SvgControl>(empty, "PART_SvgImage")),
            "Empty should keep the template Svg presenter when image source is cleared.",
            failures);
        Expect(firstSvg is { Source: null, Path: null, IsVisible: false },
            "Empty should clear Source and Path when image source is cleared.",
            failures);

        empty.SetCurrentValue(Empty.SvgMarkupProperty, EmptyInlineSvgSource);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstSvg, FindVisualByName<SvgControl>(empty, "PART_SvgImage")),
            "Empty should reuse the template Svg presenter when switching to SvgMarkup.",
            failures);
        Expect(firstSvg is { Source: EmptyInlineSvgSource, Path: null },
            "Empty SvgMarkup should use Source and clear Path.",
            failures);

        empty.SetCurrentValue(Empty.SvgMarkupProperty, null);
        empty.SetCurrentValue(Empty.SvgPathProperty, GetEmptySvgPath());
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(firstSvg, FindVisualByName<SvgControl>(empty, "PART_SvgImage")),
            "Empty should reuse the template Svg presenter when switching to SvgPath.",
            failures);
        Expect(firstSvg is { Source: null } && firstSvg.Path == GetEmptySvgPath(),
            "Empty SvgPath should use Path and clear Source.",
            failures);
    }
}
