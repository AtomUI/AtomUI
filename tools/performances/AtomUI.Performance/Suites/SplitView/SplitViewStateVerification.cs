using Avalonia;
using AtomUI.Utils;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using AtomSplitView = AtomUI.Desktop.Controls.SplitView;
using PaneTriggers = AtomUI.Desktop.Controls.SplitViewPaneDismissTriggers;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunSplitViewStateVerification()
    {
        var failures = new List<string>();
        VerifySplitViewEventOrder(failures);
        VerifySplitViewTemplateSettings(failures);
        VerifySplitViewPlacementParts(failures);
        VerifySplitViewDeferredTransitions(failures);
        VerifySplitViewMotionDisabledSkipsTransitions(failures);
        VerifySplitViewTransitionAxisUpdates(failures);
        VerifySplitViewCloseDuration(failures);
        VerifySplitViewOverlayBounds(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("SplitView state verification passed.");
            return true;
        }

        Console.Error.WriteLine("SplitView state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifySplitViewEventOrder(ICollection<string> failures)
    {
        var splitView = CreateSplitView();
        Expect(AtomSplitView.IsPaneOpenProperty.GetMetadata(splitView).DefaultBindingMode == Avalonia.Data.BindingMode.TwoWay &&
               splitView.PaneDismissTriggers == PaneTriggers.All,
            "SplitView should bind IsPaneOpen two-way and enable every dismissal trigger by default.",
            failures);
        var events    = new List<string>();
        splitView.PaneOpening += (_, _) => events.Add("opening");
        splitView.PaneOpened += (_, _) => events.Add("opened");
        splitView.PaneClosing += (_, _) => events.Add("closing");
        splitView.PaneClosed += (_, _) => events.Add("closed");

        using var realized = RealizeControl(splitView);
        splitView.PaneDismissTriggers = PaneTriggers.None;
        splitView.IsPaneOpen = true;
        splitView.IsPaneOpen = true;
        RefreshLayout(realized.Window);
        splitView.IsPaneOpen = false;
        splitView.IsPaneOpen = false;
        RefreshLayout(realized.Window);

        var actual = string.Join(",", events);
        Expect(actual == "opening,opened,closing,closed",
            $"SplitView pane event order should be opening,opened,closing,closed, actual {actual}.",
            failures);
    }

    private static void VerifySplitViewTemplateSettings(ICollection<string> failures)
    {
        VerifySplitViewTemplateSettings(
            SplitViewDisplayMode.Overlay,
            0,
            GridUnitType.Pixel,
            0,
            failures);
        VerifySplitViewTemplateSettings(
            SplitViewDisplayMode.CompactOverlay,
            48,
            GridUnitType.Pixel,
            48,
            failures);
        VerifySplitViewTemplateSettings(
            SplitViewDisplayMode.Inline,
            0,
            GridUnitType.Auto,
            0,
            failures);
        VerifySplitViewTemplateSettings(
            SplitViewDisplayMode.CompactInline,
            48,
            GridUnitType.Auto,
            0,
            failures);
    }

    private static void VerifySplitViewTemplateSettings(
        SplitViewDisplayMode displayMode,
        double expectedClosedLength,
        GridUnitType expectedGridUnit,
        double expectedGridLength,
        ICollection<string> failures)
    {
        var splitView = CreateSplitView(displayMode);

        using var realized = RealizeControl(splitView);
        var settings = splitView.TemplateSettings;
        Expect(MathUtils.AreClose(settings.ClosedPaneWidth, expectedClosedLength),
            $"{displayMode} ClosedPaneWidth should be {expectedClosedLength}, actual {settings.ClosedPaneWidth}.",
            failures);
        Expect(MathUtils.AreClose(settings.ClosedPaneHeight, expectedClosedLength),
            $"{displayMode} ClosedPaneHeight should be {expectedClosedLength}, actual {settings.ClosedPaneHeight}.",
            failures);
        Expect(settings.PaneColumnGridLength.GridUnitType == expectedGridUnit &&
               MathUtils.AreClose(settings.PaneColumnGridLength.Value, expectedGridLength),
            $"{displayMode} PaneColumnGridLength should be {expectedGridLength} {expectedGridUnit}, actual {settings.PaneColumnGridLength}.",
            failures);
        Expect(settings.PaneRowGridLength.GridUnitType == expectedGridUnit &&
               MathUtils.AreClose(settings.PaneRowGridLength.Value, expectedGridLength),
            $"{displayMode} PaneRowGridLength should be {expectedGridLength} {expectedGridUnit}, actual {settings.PaneRowGridLength}.",
            failures);
    }

    private static void VerifySplitViewPlacementParts(ICollection<string> failures)
    {
        foreach (var placement in new[]
                 {
                     SplitViewPanePlacement.Left,
                     SplitViewPanePlacement.Right,
                     SplitViewPanePlacement.Top,
                     SplitViewPanePlacement.Bottom
                 })
        {
            var splitView = CreateSplitView(isPaneOpen: true, panePlacement: placement);

            using var _ = RealizeControl(splitView);
            Expect(FindVisualByName<Panel>(splitView, "PART_PaneRoot") != null,
                $"{placement} SplitView should create PART_PaneRoot.",
                failures);
            Expect(FindVisualByName<ContentPresenter>(splitView, "PART_PanePresenter") != null,
                $"{placement} SplitView should create PART_PanePresenter.",
                failures);
            Expect(FindVisualByName<ContentPresenter>(splitView, "PART_ContentPresenter") != null,
                $"{placement} SplitView should create PART_ContentPresenter.",
                failures);
            Expect(FindVisualByName<Rectangle>(splitView, "LightDismissLayer") is { IsVisible: true },
                $"{placement} open overlay SplitView should expose the LightDismissLayer.",
                failures);
        }
    }

    private static void VerifySplitViewMotionDisabledSkipsTransitions(ICollection<string> failures)
    {
        var splitView = CreateSplitView(isMotionEnabled: false);

        using var realized = RealizeControl(splitView);
        splitView.IsPaneOpen = true;
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<Panel>(splitView, "PART_PaneRoot") is { Transitions: null },
            "Motion-disabled SplitView pane root should not receive transitions.",
            failures);
    }

    private static void VerifySplitViewDeferredTransitions(ICollection<string> failures)
    {
        foreach (var initiallyOpen in new[] { false, true })
        {
            var splitView = CreateSplitView(isPaneOpen: initiallyOpen);
            using var realized = RealizeControl(splitView);
            Expect(FindVisualByName<Panel>(splitView, "PART_PaneRoot") is { Transitions: null },
                "The initial pane state should not materialize a transition.",
                failures);

            splitView.IsPaneOpen = !initiallyOpen;
            RefreshLayout(realized.Window);
            var transition = GetPaneTransition(splitView);
            Expect(transition?.Property == Control.WidthProperty &&
                   transition.Duration == (initiallyOpen ? splitView.PaneCloseMotionDuration : splitView.PaneOpenMotionDuration),
                "The first runtime change should animate the pane width for the requested duration.",
                failures);

            splitView.IsPaneOpen = initiallyOpen;
            RefreshLayout(realized.Window);
            Expect(GetPaneTransition(splitView)?.Duration ==
                   (initiallyOpen ? splitView.PaneOpenMotionDuration : splitView.PaneCloseMotionDuration),
                "Reversing the pane should select the other duration.",
                failures);
        }
    }

    private static void VerifySplitViewTransitionAxisUpdates(ICollection<string> failures)
    {
        var splitView = CreateSplitView();
        using var realized = RealizeControl(splitView);
        splitView.IsPaneOpen = true;
        RefreshLayout(realized.Window);
        Expect(GetPaneTransition(splitView)?.Property == Control.WidthProperty,
            "Left SplitView should animate Width.",
            failures);

        splitView.PanePlacement = SplitViewPanePlacement.Top;
        RefreshLayout(realized.Window);
        splitView.IsPaneOpen = false;
        RefreshLayout(realized.Window);
        Expect(GetPaneTransition(splitView)?.Property == Control.HeightProperty,
            "Top SplitView should animate Height after placement changes.",
            failures);
    }

    private static void VerifySplitViewCloseDuration(ICollection<string> failures)
    {
        var splitView = CreateSplitView(isPaneOpen: true);
        using var realized = RealizeControl(splitView);
        splitView.IsPaneOpen = false;
        RefreshLayout(realized.Window);
        var closeTransition = GetPaneTransition(splitView);
        Expect(closeTransition?.Duration == TimeSpan.FromMilliseconds(100),
            $"SplitView close transition should be 100ms, actual {closeTransition?.Duration}.",
            failures);
    }

    private static void VerifySplitViewOverlayBounds(ICollection<string> failures)
    {
        foreach (var mode in new[] { SplitViewDisplayMode.Overlay, SplitViewDisplayMode.CompactOverlay })
        {
            var splitView = CreateSplitView(mode, isPaneOpen: true);
            using var realized = RealizeControl(splitView);
            var pane = FindVisualByName<Panel>(splitView, "PART_PaneRoot");
            var content = FindVisualByName<ContentPresenter>(splitView, "PART_ContentPresenter");
            var inset = mode == SplitViewDisplayMode.CompactOverlay ? splitView.CompactPaneLength : 0;
            Expect(pane is not null && MathUtils.AreClose(pane.Bounds.Width, splitView.OpenPaneLength) &&
                   pane.TranslatePoint(default, splitView) == new Point(0, 0),
                $"Left {mode} pane should occupy the open length at the left edge.",
                failures);
            Expect(content is not null && MathUtils.AreClose(content.Bounds.Width, splitView.Bounds.Width - inset) &&
                   content.TranslatePoint(default, splitView) == new Point(inset, 0),
                $"Left {mode} content should reserve {inset} units.",
                failures);
        }
    }

    private static DoubleTransition? GetPaneTransition(AtomSplitView splitView)
    {
        return FindVisualByName<Panel>(splitView, "PART_PaneRoot")?.Transitions?
            .OfType<DoubleTransition>().SingleOrDefault();
    }
}
