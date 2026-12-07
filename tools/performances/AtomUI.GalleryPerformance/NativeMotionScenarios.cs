using System.Reactive.Linq;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Toolkits.GalleryBase.Shell;
using AtomUIGallery.Workspace.Views;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using NativePopup = AtomUI.Desktop.Controls.Popup;
using ScrollViewer = Avalonia.Controls.ScrollViewer;

namespace AtomUI.GalleryPerformance;

internal sealed class NativeMotionScenarios : IDisposable
{
    internal required Control Target { get; init; }
    internal required TopLevel Root { get; init; }
    internal required string PropertyName { get; init; }
    internal required string[] Directions { get; init; }
    internal required Action<string> Change { get; init; }
    internal required Action<string> Validate { get; init; }
    internal required Func<double> ReadFinalValue { get; init; }
    internal Action<NativeMotionObservation>? ObserveAfterChange { get; init; }
    internal int MinimumSampleMilliseconds { get; init; } = 400;
    internal bool RequiresMotion { get; init; } = true;
    internal string AnimationContract { get; init; } = "Animated values are required";
    private Action? Cleanup { get; init; }
    internal double FinalValue => ReadFinalValue();

    internal static async Task<NativeMotionScenarios> CreateAsync(string name, WorkspaceWindow window)
    {
        if (name is "progress" or "statistic" or "beam" or "beam-offscreen")
        {
            var route = name switch { "progress" => "ProgressBar", "statistic" => "Statistic", _ => "BorderBeam" };
            using var navigation = window.ViewModel!.CaseNavigation.NavigateToCommand.Execute(new EntityKey(route)).Subscribe();
            await NativeMotionProbe.WaitUntilAsync(() => FindTarget(name, window) is { IsLoaded: true, IsEffectivelyVisible: true });
            await Task.Delay(1200);
            var target = FindTarget(name, window)!;
            target.BringIntoView();
            await Task.Delay(300);
            if (name == "progress")
            {
                var progress = (AtomUI.Controls.Commons.AbstractProgressBar)target;
                return new NativeMotionScenarios
                {
                    Root = window, Target = target, PropertyName = "Value", Directions = ["low", "high"],
                    MinimumSampleMilliseconds = 1000,
                    Change = direction => progress.Value = progress.Minimum + (progress.Maximum - progress.Minimum) * (direction == "low" ? 0.2 : 0.8),
                    Validate = direction => Require(Math.Abs(progress.Value - (progress.Minimum + (progress.Maximum - progress.Minimum) * (direction == "low" ? 0.2 : 0.8))) < 0.001, "Progress did not settle"),
                    ReadFinalValue = () => progress.Value
                };
            }
            if (name == "statistic")
            {
                var statistic = (StatisticCountUp)target;
                return new NativeMotionScenarios
                {
                    Root = window, Target = target, PropertyName = "AnimatingValue", Directions = ["low", "high"],
                    MinimumSampleMilliseconds = 1000,
                    Change = direction => statistic.EndValue = direction == "low" ? 1000 : 9000,
                    Validate = direction => Require(Math.Abs(statistic.AnimatingValue - (direction == "low" ? 1000 : 9000)) < 0.001, "Statistic did not settle"),
                    ReadFinalValue = () => statistic.AnimatingValue
                };
            }

            var scroll = target.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault(view => view.Extent.Height > view.Viewport.Height);
            var offset = scroll?.Offset ?? default;
            if (name == "beam-offscreen")
            {
                Require(scroll is not null, "Beam scene has no scrollable viewport");
                scroll!.Offset = new Vector(offset.X, scroll.Extent.Height - scroll.Viewport.Height);
                await Task.Delay(300);
                var point = target.TranslatePoint(default, scroll);
                Require(point.HasValue && !new Rect(scroll.Viewport).Intersects(new Rect(point.Value, target.Bounds.Size)), "Beam target is not outside its viewport");
            }
            return new NativeMotionScenarios
            {
                Root = window, Target = target, PropertyName = "Progress", Directions = ["observe"],
                Change = _ => { }, Validate = _ => Require(target.IsEffectivelyVisible, "Beam was hidden instead of scrolled"),
                ReadFinalValue = () => target.Bounds.Width,
                RequiresMotion = name != "beam-offscreen",
                AnimationContract = name == "beam-offscreen" ? "Offscreen loop window; no progress updates are allowed" : "Visible Beam progress updates are required",
                Cleanup = () => { if (scroll is not null) { scroll.Offset = offset; } }
            };
        }

        var nav = ((IGallerySidebarNavHost)window.GetVisualDescendants().OfType<CaseNavigation>().First()).SidebarNav
            ?? throw new NotSupportedException("The Gallery navigation has no sidebar SideNav.");
        var collapseButton = window.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(button => button.Name == "NavigationCollapseButton");
        // The Gallery collapses and expands its sidebar from the collapse button of the navigation, which toggles
        // SideNav.IsCollapsed; the shell then animates the width of the sidebar container.
        void SetCollapsed(bool isCollapsed)
        {
            if (nav.IsCollapsed != isCollapsed)
            {
                collapseButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            }
        }

        SetCollapsed(name == "popup");
        await Task.Delay(500);
        if (name == "sidebar")
        {
            var sidebar = nav.GetVisualAncestors().OfType<Border>().First(border => border.Name == "WorkspaceSidebar");
            var shell = sidebar.GetVisualAncestors().OfType<GalleryShellView>().First();
            var collapsedWidth = (double)(typeof(GalleryShellView).GetProperty("CollapsedSidebarWidth",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(shell)
                ?? throw new NotSupportedException("GalleryShellView collapsed sidebar width diagnostic reference changed."));
            var expandedWidth = sidebar.Bounds.Width;
            var widthTransition = sidebar.Transitions?.OfType<DoubleTransition>().FirstOrDefault();
            return new NativeMotionScenarios
            {
                Root = window, Target = sidebar, PropertyName = "Width", Directions = ["collapse", "expand"],
                Change = direction => SetCollapsed(direction == "collapse"),
                Validate = direction =>
                {
                    Require(nav.IsCollapsed == (direction == "collapse") &&
                            Math.Abs(sidebar.Bounds.Width - (direction == "collapse" ? collapsedWidth : expandedWidth)) <= 0.5,
                        "Sidebar did not settle");
                    Require(!nav.IsSet(Layoutable.WidthProperty), "The SideNav has a Width of its own");
                },
                ReadFinalValue = () => sidebar.Bounds.Width,
                AnimationContract = $"Gallery shell sidebar container Border.Width between {expandedWidth} and {collapsedWidth}: " +
                                    $"DoubleTransition {widthTransition?.Duration.TotalMilliseconds.ToString() ?? "none"} ms " +
                                    $"{widthTransition?.Easing?.GetType().Name ?? "none"}, driven by SideNav.IsCollapsed from the " +
                                    "collapse button. Each sample checks that no Width is set on the SideNav."
            };
        }

        var node = EnumerateRailNodes(nav.Items).First(railNode => railNode.Entries.Any());
        var item = Program.FindNavContainer(nav, node) ?? throw new InvalidOperationException("The first sidebar parent has no container.");
        if (name == "popup")
        {
            // The collapsed rail opens the flyout of its first parent through public API: IsPopupPinnedOpen pins it
            // open and clearing it closes it, through the FlyoutHost of the rail item with the motions of the host.
            // The flyout is created on the first opening and its popup is the menu family's popup. Read it through the
            // existing PopupFlyoutBase reference in this diagnostic tool; do not add a product hook. The host opens a
            // pinned flyout from a queued dispatcher job, which runs before the motion surface is read.
            var host = item.GetVisualDescendants().OfType<FlyoutHost>().First(flyoutHost => flyoutHost.Name == "PART_FlyoutHost");
            NativePopup? popup = null;
            Control? actor = null;
            return new NativeMotionScenarios
            {
                Root = window, Target = nav, PropertyName = "Opacity", Directions = ["open", "close"],
                Change = direction =>
                {
                    nav.IsPopupPinnedOpen = direction == "open";
                    Dispatcher.UIThread.RunJobs();
                },
                ObserveAfterChange = observation =>
                {
                    popup ??= typeof(PopupFlyoutBase).GetProperty("Popup", System.Reflection.BindingFlags.Instance |
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)?.GetValue(host.Flyout) as NativePopup
                        ?? throw new NotSupportedException("NavFlyout popup diagnostic reference changed.");
                    if (popup.IsOpen)
                    {
                        actor = popup.Child?.GetVisualAncestors().OfType<Control>().FirstOrDefault(control => control.Name == "PART_PopupSurface")
                            ?? throw new InvalidOperationException("Opened popup has no motion surface.");
                    }
                    observation.ObserveTarget(actor ?? throw new InvalidOperationException("Popup surface was not captured."));
                },
                Validate = direction => Require(popup?.IsOpen == (direction == "open"), "Popup did not settle"),
                ReadFinalValue = () => actor?.Opacity ?? 0,
                RequiresMotion = true,
                AnimationContract = $"Real NavFlyout popup of the collapsed SideNav rail, pinned open by SideNav.IsPopupPinnedOpen: OpenMotion={host.OpenMotion?.GetType().Name ?? "none"}; CloseMotion={host.CloseMotion?.GetType().Name ?? "none"}. Missing default animation is an invalid popup motion measurement.",
                Cleanup = () => nav.IsPopupPinnedOpen = false
            };
        }

        nav.SetNodeExpanded(node, false);
        await Task.Delay(500);
        var contentActor = item.GetVisualDescendants().OfType<ContentViewport>().First(actor => actor.Name == "PART_ChildItemsViewport");
        return new NativeMotionScenarios
        {
            Root = window, Target = contentActor, PropertyName = "Opacity", Directions = ["open", "close"],
            Change = direction => nav.SetNodeExpanded(node, direction == "open"),
            Validate = direction => Require(nav.IsNodeExpanded(node) == (direction == "open") && contentActor.IsVisible == (direction == "open"), "Submenu did not settle"),
            ReadFinalValue = () => contentActor.Bounds.Height,
            AnimationContract = "PART_ChildItemsViewport of the first sidebar parent, expanded and collapsed by " +
                                "SideNav.SetNodeExpanded: the sampled value is the Opacity of the viewport; the " +
                                "final value is the settled viewport Bounds.Height. Animated values are required."
        };
    }

    // The nodes shown on the rail: the top-level nodes, also those inside top-level groups.
    private static IEnumerable<INavNode> EnumerateRailNodes(IEnumerable<object?> entries)
    {
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case INavNode node:
                    yield return node;
                    break;
                case NavGroup group:
                    foreach (var groupedNode in group.Entries.OfType<INavNode>())
                    {
                        yield return groupedNode;
                    }
                    break;
            }
        }
    }

    private static Control? FindTarget(string name, WorkspaceWindow window)
    {
        return window.GetVisualDescendants().OfType<Control>().FirstOrDefault(control => control.IsEffectivelyVisible &&
            control.Bounds.Width > 0 && (name switch
            {
                "progress" => control is AtomUI.Controls.Commons.AbstractProgressBar,
                "statistic" => control is StatisticCountUp,
                _ => control.GetType().Name == "BorderBeamPresenter"
            }));
    }

    private static void Require(bool condition, string error)
    {
        if (!condition)
        {
            throw new InvalidOperationException(error);
        }
    }

    public void Dispose() => Cleanup?.Invoke();
}
