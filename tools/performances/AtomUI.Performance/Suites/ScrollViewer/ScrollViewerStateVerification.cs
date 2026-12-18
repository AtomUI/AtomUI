using AtomUI.Controls.Primitives;
using AtomUI.Utils;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using AtomScrollBar = AtomUI.Desktop.Controls.ScrollBar;
using AtomScrollBarThumb = AtomUI.Desktop.Controls.ScrollBarThumb;
using AtomScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using AvaScrollBar = Avalonia.Controls.Primitives.ScrollBar;
using AvaThumb = Avalonia.Controls.Primitives.Thumb;
using AvaScrollViewer = Avalonia.Controls.ScrollViewer;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunScrollViewerStateVerification()
    {
        var failures = new List<string>();
        VerifyScrollViewerTemplateParts(failures);
        VerifyScrollViewerAutoHideSpansContentHost(failures);
        VerifyAvaScrollViewerAutoHideSpansContentHost(failures);
        VerifyScrollViewerLiteModeState(failures);
        VerifyLiteModeScrollBarStaysVisibleDuringThumbDrag(failures);
        VerifyScrollViewerOverlayLayerLifecycle(failures);
        VerifyScrollBarMotionBinding(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("ScrollViewer state verification passed.");
            return true;
        }

        Console.Error.WriteLine("ScrollViewer state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyScrollViewerTemplateParts(ICollection<string> failures)
    {
        var scrollViewer = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(640, 900),
            horizontalVisibility: ScrollBarVisibility.Auto,
            verticalVisibility: ScrollBarVisibility.Auto);
        using var _ = RealizeControl(scrollViewer);

        Expect(FindVisualByName<ScrollContentPresenter>(scrollViewer, "PART_ContentPresenter") != null,
            "Atom ScrollViewer should expose PART_ContentPresenter.",
            failures);
        Expect(FindScrollViewerVisual<ScopeAwareOverlayLayerPanel>(scrollViewer) != null,
            "Atom ScrollViewer should expose a scoped overlay host.",
            failures);
        Expect(FindVisualByName<AtomScrollBar>(scrollViewer, "PART_HorizontalScrollBar") != null,
            "Atom ScrollViewer should expose PART_HorizontalScrollBar.",
            failures);
        Expect(FindVisualByName<AtomScrollBar>(scrollViewer, "PART_VerticalScrollBar") != null,
            "Atom ScrollViewer should expose PART_VerticalScrollBar.",
            failures);
        Expect(FindVisualByName<AtomScrollBarThumb>(scrollViewer, "PART_Thumb") != null,
            "Atom ScrollViewer scrollbars should expose PART_Thumb.",
            failures);
    }

    private static void VerifyScrollViewerAutoHideSpansContentHost(ICollection<string> failures)
    {
        var normal = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(640, 900),
            horizontalVisibility: ScrollBarVisibility.Auto,
            verticalVisibility: ScrollBarVisibility.Auto,
            isLiteMode: false,
            allowAutoHide: false);
        using var normalRealized = RealizeControl(normal);

        VerifyScrollViewport(normal, 1, failures);

        normal.SetCurrentValue(AtomScrollViewer.AllowAutoHideProperty, true);
        RefreshLayout(normalRealized.Window);
        VerifyScrollViewport(normal, 2, failures);

        normal.SetCurrentValue(AtomScrollViewer.AllowAutoHideProperty, false);
        normal.SetCurrentValue(AtomScrollViewer.IsLiteModeProperty, true);
        RefreshLayout(normalRealized.Window);
        VerifyScrollViewport(normal, 2, failures);
    }

    private static void VerifyAvaScrollViewerAutoHideSpansContentHost(ICollection<string> failures)
    {
        var scrollViewer = new AvaScrollViewer
        {
            Width                         = 260,
            Height                        = 120,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility   = ScrollBarVisibility.Auto,
            AllowAutoHide                 = true,
            Content                       = CreateContentBlock(640, 900)
        };
        using var _ = RealizeControl(scrollViewer);

        VerifyScrollViewport(scrollViewer, 2, failures);
    }

    private static void VerifyScrollViewport(AvaScrollViewer viewer, int span, ICollection<string> failures)
    {
        var host = FindVisualByName<Panel>(viewer, "PART_ScrollContentHost");
        var horizontal = FindVisualByName<AvaScrollBar>(viewer, "PART_HorizontalScrollBar");
        var vertical = FindVisualByName<AvaScrollBar>(viewer, "PART_VerticalScrollBar");
        if (host is null || horizontal is not { IsVisible: true } || vertical is not { IsVisible: true })
        {
            failures.Add($"{viewer.GetType()} should realize the content host and both overflowing scroll bars.");
            return;
        }

        // The outer overlay host covers the whole viewer. Only the inner content host occupies grid cells.
        Expect(Grid.GetColumnSpan(host) == span && Grid.GetRowSpan(host) == span,
            $"{viewer.GetType()} content should span {span} row(s) and column(s).", failures);
        var width = viewer.Bounds.Width - (span == 1 ? vertical.Bounds.Width : 0);
        var height = viewer.Bounds.Height - (span == 1 ? horizontal.Bounds.Height : 0);
        Expect(MathUtils.AreClose(viewer.Viewport.Width, width) && MathUtils.AreClose(viewer.Viewport.Height, height),
            $"{viewer.GetType()} viewport was {viewer.Viewport}, expected {width} x {height}.", failures);
    }

    private static void VerifyScrollViewerLiteModeState(ICollection<string> failures)
    {
        var normal = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(640, 900),
            horizontalVisibility: ScrollBarVisibility.Auto,
            verticalVisibility: ScrollBarVisibility.Auto,
            isLiteMode: false,
            allowAutoHide: true);
        using (RealizeControl(normal))
        {
            var normalBar = FindVisualByName<AtomScrollBar>(normal, "PART_VerticalScrollBar");
            Expect(normalBar != null && MathUtils.AreClose(normalBar.Opacity, 1d, 0.001),
                "Non-lite ScrollViewer should keep visible scrollbars.",
                failures);
        }

        var lite = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(640, 900),
            horizontalVisibility: ScrollBarVisibility.Auto,
            verticalVisibility: ScrollBarVisibility.Auto,
            isLiteMode: true,
            allowAutoHide: true);
        // Check the policy's target opacity synchronously, independent of the theme transition clock.
        lite.IsMotionEnabled = false;
        using (var realized = RealizeControl(lite))
        {
            var horizontal = FindVisualByName<AtomScrollBar>(lite, "PART_HorizontalScrollBar");
            var vertical = FindVisualByName<AtomScrollBar>(lite, "PART_VerticalScrollBar");
            Expect(horizontal is { Opacity: 0 } && vertical is { Opacity: 0 },
                "Lite ScrollViewer should start with hidden overlay scrollbars when auto-hide is enabled.",
                failures);

            lite.SetCurrentValue(AtomScrollViewer.AllowAutoHideProperty, false);
            RefreshLayout(realized.Window);
            Expect(horizontal is { Opacity: 1, IsExpanded: true } && vertical is { Opacity: 1, IsExpanded: true },
                "Disabling auto-hide should keep both lite scrollbars visible and expanded.",
                failures);
            VerifyScrollViewport(lite, 2, failures);

            lite.SetCurrentValue(AtomScrollViewer.AllowAutoHideProperty, true);
            RefreshLayout(realized.Window);
            Expect(horizontal is { Opacity: 0, IsExpanded: false } && vertical is { Opacity: 0, IsExpanded: false },
                "Re-enabling auto-hide should collapse both lite scrollbars while the pointer is outside.",
                failures);
        }
    }

    private static void VerifyLiteModeScrollBarStaysVisibleDuringThumbDrag(ICollection<string> failures)
    {
        var scrollViewer = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(640, 900),
            horizontalVisibility: ScrollBarVisibility.Auto,
            verticalVisibility: ScrollBarVisibility.Auto,
            isLiteMode: true,
            allowAutoHide: true);
        scrollViewer.IsMotionEnabled = false;
        using var realized = RealizeControl(scrollViewer);

        var scrollBar = FindVisualByName<AtomScrollBar>(scrollViewer, "PART_VerticalScrollBar");
        var thumb     = scrollBar is null ? null : FindVisualByName<AtomScrollBarThumb>(scrollBar, "PART_Thumb");
        Expect(scrollBar != null && thumb != null,
            "Lite ScrollViewer should realize a vertical scrollbar thumb for drag visibility verification.",
            failures);
        if (scrollBar is null || thumb is null)
        {
            return;
        }

        Expect(MathUtils.AreClose(scrollBar.Opacity, 0d, 0.001),
            "Lite ScrollViewer should start with hidden overlay scrollbars before thumb dragging.",
            failures);

        RaiseThumbDragStarted(thumb);
        RefreshLayout(realized.Window);
        Expect(MathUtils.AreClose(scrollBar.Opacity, 1d, 0.001),
            "Lite ScrollViewer should keep scrollbars visible while the thumb is dragging outside the ScrollViewer pointer-over area.",
            failures);

        RaiseThumbDragCompleted(thumb);
        RefreshLayout(realized.Window);
        Expect(MathUtils.AreClose(scrollBar.Opacity, 0d, 0.001),
            "Lite ScrollViewer should allow scrollbars to hide again after thumb dragging completes outside the ScrollViewer pointer-over area.",
            failures);
    }

    private static void VerifyScrollViewerOverlayLayerLifecycle(ICollection<string> failures)
    {
        var withoutRequester = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(220, 900),
            verticalVisibility: ScrollBarVisibility.Auto);
        using (RealizeControl(withoutRequester))
        {
            Expect(CountScrollViewerVisualByTypeName(withoutRequester, nameof(ScopeAwareOverlayLayerPanel)) == 1,
                "ScrollViewer should keep one scoped overlay host panel.",
                failures);
            Expect(CountScrollViewerVisualByTypeName(withoutRequester, nameof(ScopeAwareOverlayLayer)) == 0,
                "ScrollViewer should not create ScopeAwareOverlayLayer until a child requests it.",
                failures);
        }

        var withRequester = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateOverlayRequesterContent(),
            verticalVisibility: ScrollBarVisibility.Auto);
        using (RealizeControl(withRequester))
        {
            Expect(CountScrollViewerVisualByTypeName(withRequester, nameof(ScopeAwareOverlayLayer)) == 1,
                "ScrollViewer should create exactly one ScopeAwareOverlayLayer when scoped overlay is requested.",
                failures);
        }
    }

    private static void VerifyScrollBarMotionBinding(ICollection<string> failures)
    {
        var scrollViewer = CreateAtomScrollViewer(
            width: 260,
            height: 120,
            content: CreateContentBlock(640, 900),
            horizontalVisibility: ScrollBarVisibility.Auto,
            verticalVisibility: ScrollBarVisibility.Auto);
        scrollViewer.IsMotionEnabled = false;
        using var realized = RealizeControl(scrollViewer);

        var scrollBar = FindVisualByName<AtomScrollBar>(scrollViewer, "PART_VerticalScrollBar");
        var thumb = FindVisualByName<AtomScrollBarThumb>(scrollViewer, "PART_Thumb");
        Expect(scrollBar is { IsMotionEnabled: false } && thumb is { IsMotionEnabled: false },
            "ScrollViewer IsMotionEnabled=false should flow to ScrollBar and ScrollBarThumb.",
            failures);

        scrollViewer.IsMotionEnabled = true;
        RefreshLayout(realized.Window);
        scrollBar = FindVisualByName<AtomScrollBar>(scrollViewer, "PART_VerticalScrollBar");
        thumb = FindVisualByName<AtomScrollBarThumb>(scrollViewer, "PART_Thumb");
        Expect(scrollBar is { IsMotionEnabled: true } && thumb is { IsMotionEnabled: true },
            "ScrollViewer IsMotionEnabled=true should flow to ScrollBar and ScrollBarThumb.",
            failures);
    }

    private static int CountScrollViewerVisualByTypeName(Control root, string typeName)
    {
        return root.GetSelfAndVisualDescendants()
                   .Count(visual => visual.GetType().Name == typeName);
    }

    private static T? FindScrollViewerVisual<T>(Control root)
        where T : Control
    {
        return root.GetSelfAndVisualDescendants()
                   .OfType<T>()
                   .FirstOrDefault();
    }

    private static void RaiseThumbDragStarted(AvaThumb thumb)
    {
        thumb.RaiseEvent(new VectorEventArgs
        {
            RoutedEvent = AvaThumb.DragStartedEvent,
            Vector      = default
        });
    }

    private static void RaiseThumbDragCompleted(AvaThumb thumb)
    {
        thumb.RaiseEvent(new VectorEventArgs
        {
            RoutedEvent = AvaThumb.DragCompletedEvent,
            Vector      = default
        });
    }
}
