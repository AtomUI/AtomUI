using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AtomToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunSideNavStateVerification()
    {
        var failures = new List<string>();
        // Taken before this suite attaches any navigation.
        var processInputObservers = CountInputManagerProcessObservers();
        VerifySideNavHeaderIconState(failures);
        VerifySideNavCollapsedFlyoutState(failures);
        VerifyPinnedFlyoutOpensOnAttach(failures);
        VerifySideNavNestedExpansionState(failures);
        VerifySideNavDefaultPathsApply(failures);
        VerifyNavInteractionSubscriptionsAreLazy(failures);
        VerifyNavSubscriptionsReleasedAfterUse(processInputObservers, failures);
        VerifySideNavContainerBindingsRelease(failures);
        VerifyTopNavContainerBindingsRelease(failures);
        VerifyTopNavFlyoutLifecycle(failures);
        VerifyDetachedNavigationsAreCollected(failures);
        VerifyHeaderTemplateFollowsReattach(failures);
        VerifyCollapsedTooltipFollowsToolTipProperties(failures);
        VerifyCollapsedTitleFollowsHeader(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("SideNav state verification passed.");
            return true;
        }

        Console.Error.WriteLine("SideNav state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifySideNavHeaderIconState(ICollection<string> failures)
    {
        var nav = CreateSideNavLeaf();
        using var realized = RealizeControl(nav);

        var leaf          = nav.ContainerFromIndex(0) as SideNavItem;
        var iconPresenter = leaf == null ? null : FindVisualByName<IconPresenter>(leaf, "ItemIconPresenter");
        Expect(iconPresenter != null,
            "SideNav leaf header should create the template ItemIconPresenter.",
            failures);
        Expect(iconPresenter?.IsVisible == false,
            "SideNav leaf header without Icon should keep ItemIconPresenter hidden.",
            failures);

        var node = nav.Items[0] as NavNode;
        Expect(node != null, "SideNav test node should be available.", failures);
        if (node is null || iconPresenter is null)
        {
            return;
        }

        node.Icon = new MailOutlined();
        RefreshLayout(realized.Window);
        Expect(iconPresenter.IsVisible,
            "SideNav header should show ItemIconPresenter when Icon is assigned.",
            failures);

        node.Icon = null;
        RefreshLayout(realized.Window);
        Expect(!iconPresenter.IsVisible,
            "SideNav header should hide ItemIconPresenter when Icon is cleared.",
            failures);
    }

    // The collapsed rail replaces the popup of the vertical navigation menu: a top-level parent opens a NavFlyout
    // through the FlyoutHost of its template. No flyout, popup or presenter may exist before the first opening, and a
    // leaf never gets one.
    private static void VerifySideNavCollapsedFlyoutState(ICollection<string> failures)
    {
        var nav = CreateSideNavWithParent(isCollapsed: true);
        nav.IsMotionEnabled = false;
        using var realized = RealizeControl(CreateOverlayScope(HostSideNav(nav)));
        var railWidth = (nav.Parent as Border)?.Width ?? double.NaN;
        Expect(!nav.IsSet(Layoutable.WidthProperty) && railWidth < 300 && Math.Abs(nav.Bounds.Width - railWidth) <= 0.5,
            $"The collapsed SideNav should have no Width of its own and fill its host at the collapsed width token. Host: {railWidth}, rail: {nav.Bounds.Width}.",
            failures);

        var items  = Enumerable.Range(0, nav.ItemCount).Select(index => nav.ContainerFromIndex(index) as SideNavItem).ToList();
        var leaf   = items[0];
        var parent = items[2];
        Expect(items.All(item => item != null), "Collapsed SideNav should realize every top-level container.", failures);
        if (leaf is null || parent is null)
        {
            return;
        }

        foreach (var item in items.OfType<SideNavItem>())
        {
            Expect(item.FlyoutHostPart != null,
                $"Collapsed SideNav top-level item '{item.NodeHeader}' should keep the template PART_FlyoutHost.",
                failures);
            Expect(item.ItemFlyout == null && item.FlyoutHostPart?.Flyout == null,
                $"Collapsed SideNav item '{item.NodeHeader}' should not create a NavFlyout before the first opening.",
                failures);
        }
        Expect(!HasNavFlyoutPresenter(realized.Window),
            "Collapsed SideNav should not create a NavFlyoutPresenter before the first opening.",
            failures);

        Expect(!leaf.OpenFlyout(focusMenu: false),
            "A collapsed SideNav leaf should not open a flyout.",
            failures);
        Expect(leaf.ItemFlyout == null && leaf.FlyoutHostPart?.Flyout == null,
            "A collapsed SideNav leaf should never create a NavFlyout.",
            failures);

        Expect(parent.OpenFlyout(focusMenu: false),
            "A collapsed SideNav parent should open its flyout.",
            failures);
        var itemFlyout = parent.ItemFlyout;
        WaitUntil(() => itemFlyout?.IsOpen == true, "collapsed SideNav flyout opened");
        var flyout = itemFlyout?.Flyout;
        Expect(itemFlyout?.IsOpen == true,
            "The first opening should open the parent's NavFlyout.",
            failures);
        Expect(flyout != null && ReferenceEquals(parent.FlyoutHostPart?.Flyout, flyout),
            "The first opening should register the NavFlyout with the parent's FlyoutHost.",
            failures);
        Expect(flyout != null && GetPopupLazyState(flyout) is { IsCreated: true, HasChild: true },
            "The first opening should create the NavFlyout popup and its presenter.",
            failures);
        Expect(flyout?.NavPresenter != null,
            "The open NavFlyout should expose its NavFlyoutPresenter.",
            failures);
        RefreshLayout(realized.Window);
        Expect(HasNavFlyoutPresenter(realized.Window),
            "The window should hold the NavFlyoutPresenter of the open rail flyout, so its absence before is meaningful.",
            failures);
        Expect(items.Where(item => !ReferenceEquals(item, parent)).All(item => item?.ItemFlyout == null),
            "Opening one rail flyout should not create a flyout for another rail item.",
            failures);

        itemFlyout?.Close();
        WaitUntil(() => itemFlyout?.IsOpen == false, "collapsed SideNav flyout closed");
        Expect(itemFlyout?.IsOpen == false,
            "Closing the rail flyout should leave the NavFlyout closed.",
            failures);
        Expect(flyout?.IsOpen == false,
            "Closing the rail flyout should close the NavFlyout popup.",
            failures);

        parent.OpenFlyout(focusMenu: false);
        WaitUntil(() => parent.ItemFlyout?.IsOpen == true, "collapsed SideNav flyout reopened");
        Expect(ReferenceEquals(parent.ItemFlyout?.Flyout, flyout),
            "A second opening should reuse the NavFlyout created by the first opening.",
            failures);

        nav.IsCollapsed = false;
        RefreshLayout(realized.Window);
        Expect(parent.ItemFlyout == null && parent.FlyoutHostPart?.Flyout == null,
            "Expanding the SideNav should release the rail flyout.",
            failures);
        Expect(flyout?.IsOpen == false,
            "Expanding the SideNav should close the released rail flyout.",
            failures);
    }

    // The benchmark scenarios SideNav.Collapsed.PinnedFlyoutOpen and TopNav.PinnedFlyoutOpen rely on this: in a batch
    // realized the way the benchmark realizes it, every pinned navigation has opened the flyout of its first parent,
    // and of no other item, when the realization returns, so the measured time covers each first opening.
    private static void VerifyPinnedFlyoutOpensOnAttach(ICollection<string> failures)
    {
        const int batchCount = 80;
        using (var batch = RealizeScenario(
                   new PerfScenario("SideNav.Collapsed.PinnedFlyoutOpen", _ => CreateOverlayScope(HostSideNav(CreatePinnedCollapsedSideNav()))),
                   batchCount))
        {
            var navs = batch.RootControls.Select(root => (SideNav)((Border)((VisualLayerManager)root).Child!).Child!).ToList();
            var open = navs.Count(nav => (nav.ContainerFromIndex(2) as SideNavItem)?.ItemFlyout?.IsOpen == true);
            Expect(open == batchCount,
                $"Every pinned collapsed SideNav of a batch should have opened its first parent's flyout when realization returns. Open: {open}/{batchCount}.",
                failures);
            Expect(navs.All(nav => Enumerable.Range(0, nav.ItemCount)
                                             .Where(index => index != 2)
                                             .All(index => (nav.ContainerFromIndex(index) as SideNavItem)?.ItemFlyout == null)),
                "A pinned collapsed SideNav should not create a flyout for any other item.",
                failures);
        }

        using (var batch = RealizeScenario(
                   new PerfScenario("TopNav.PinnedFlyoutOpen", _ => CreateOverlayScope(CreatePinnedTopNav())),
                   batchCount))
        {
            var navs = batch.RootControls.Select(root => (TopNav)((VisualLayerManager)root).Child!).ToList();
            var open = navs.Count(nav => (nav.ContainerFromIndex(2) as TopNavItem)?.ItemFlyout?.IsOpen == true);
            Expect(open == batchCount,
                $"Every pinned TopNav of a batch should have opened its first parent's flyout when realization returns. Open: {open}/{batchCount}.",
                failures);
            Expect(navs.All(nav => Enumerable.Range(0, nav.ItemCount)
                                             .Where(index => index != 2)
                                             .All(index => (nav.ContainerFromIndex(index) as TopNavItem)?.ItemFlyout == null)),
                "A pinned TopNav should not create a flyout for any other item.",
                failures);
        }
    }

    private static void VerifySideNavNestedExpansionState(ICollection<string> failures)
    {
        var nav = CreateSideNavWithParent();
        nav.IsMotionEnabled = false;
        using var realized = RealizeControl(nav);
        var leaf       = nav.ContainerFromIndex(0) as SideNavItem;
        var parent     = nav.ContainerFromIndex(2) as SideNavItem;
        var parentNode = nav.Items[2] as NavNode;
        var groupNode  = parentNode?.Children[0] as NavNode;

        Expect(leaf != null, "SideNav leaf container should be realized.", failures);
        Expect(parent != null, "SideNav parent container should be realized.", failures);
        if (leaf is null || parent is null || parentNode is null || groupNode is null)
        {
            return;
        }

        var leafViewport   = FindVisualByTypeName(leaf, nameof(ContentViewport), "PART_ChildItemsViewport");
        var parentViewport = FindVisualByTypeName(parent, nameof(ContentViewport), "PART_ChildItemsViewport");
        Expect(leafViewport != null,
            "SideNav leaf should keep the template child ContentViewport.",
            failures);
        Expect(parentViewport != null,
            "SideNav parent should keep the template child ContentViewport.",
            failures);
        Expect(parentViewport?.IsVisible == false,
            "A SideNav parent that is not expanded should hide its child viewport.",
            failures);

        nav.SetNodeExpanded(parentNode, true);
        RefreshLayout(realized.Window);
        var group = parent.ContainerFromItem(groupNode) as SideNavItem;
        Expect(parent.IsExpanded && parentViewport?.IsVisible == true,
            "SetNodeExpanded should expand the parent item and show its child viewport.",
            failures);
        Expect(group != null,
            "An expanded SideNav parent should realize its child items.",
            failures);

        var groupViewport = group == null ? null : FindVisualByTypeName(group, nameof(ContentViewport), "PART_ChildItemsViewport");
        Expect(groupViewport?.IsVisible == false,
            "A nested SideNav item that is not expanded should hide its child viewport.",
            failures);

        nav.SetNodeExpanded(groupNode, true);
        RefreshLayout(realized.Window);
        Expect(group?.IsExpanded == true && groupViewport?.IsVisible == true,
            "SetNodeExpanded should expand a nested item and show its child viewport.",
            failures);
        Expect(group?.ContainerFromIndex(0) is SideNavItem,
            "An expanded nested SideNav item should realize its child items.",
            failures);

        nav.SetNodeExpanded(parentNode, false);
        RefreshLayout(realized.Window);
        Expect(!parent.IsExpanded && parentViewport?.IsVisible == false,
            "Collapsing the SideNav parent should hide its child viewport.",
            failures);
        Expect(nav.IsNodeExpanded(groupNode),
            "Collapsing the SideNav parent should keep the expansion of the nested node.",
            failures);

        nav.SetNodeExpanded(parentNode, true);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(parentViewport,
                FindVisualByTypeName(parent, nameof(ContentViewport), "PART_ChildItemsViewport")),
            "The SideNav parent should reuse its child ContentViewport on the second expansion.",
            failures);
    }

    private static void VerifySideNavDefaultPathsApply(ICollection<string> failures)
    {
        var nav = CreateSideNavWithDefaultExpandedPath();
        nav.IsMotionEnabled = false;
        using var realized = RealizeControl(nav);

        for (var i = 0; i < 4; i++)
        {
            RefreshLayout(realized.Window);
        }

        var rootNode    = nav.Items[2] as NavNode;
        var group1Node  = rootNode?.Children[0] as NavNode;
        var group2Node  = rootNode?.Children[1] as NavNode;
        var option1Node = group1Node?.Children[0] as NavNode;
        var rootItem    = rootNode == null ? null : nav.ContainerFromItem(rootNode) as SideNavItem;
        var group1Item  = group1Node == null || rootItem == null ? null : rootItem.ContainerFromItem(group1Node) as SideNavItem;
        var group2Item  = group2Node == null || rootItem == null ? null : rootItem.ContainerFromItem(group2Node) as SideNavItem;
        if (rootNode is null || group1Node is null || group2Node is null || option1Node is null)
        {
            failures.Add("SideNav default path test nodes should be available.");
            return;
        }

        Expect(nav.IsNodeExpanded(rootNode) && rootItem?.IsExpanded == true,
            "DefaultExpandedPaths should expand every node on the path, the root included.",
            failures);
        Expect(nav.IsNodeExpanded(group2Node) && group2Item?.IsExpanded == true,
            "DefaultExpandedPaths should expand the configured branch.",
            failures);
        Expect(ReferenceEquals(nav.SelectedItem, option1Node),
            "DefaultSelectedPath should update SideNav.SelectedItem.",
            failures);
        // Unlike the earlier navigation menu, a default selection expands no node; the ancestors are marked as the
        // selected path while they are collapsed.
        Expect(!nav.IsNodeExpanded(group1Node),
            "DefaultSelectedPath should not expand the selected branch.",
            failures);
        Expect(rootItem?.IsInSelectedPath == true && group1Item?.IsInSelectedPath == true,
            "DefaultSelectedPath should mark the ancestors of the selected leaf as the selected path.",
            failures);

        nav.SetNodeExpanded(group1Node, true);
        RefreshLayout(realized.Window);
        var option1Item = group1Item?.ContainerFromItem(option1Node) as SideNavItem;
        Expect(option1Item?.IsSelected == true,
            "A container created after DefaultSelectedPath was applied should show the selected leaf.",
            failures);
    }

    // The earlier vertical navigation menu subscribed to the input manager of the application from its interaction
    // handler. Attaching a navigation control must leave the observer count of IInputManager.Process and the handler
    // count of Window.Deactivated unchanged; what an open flyout subscribes belongs to the menu family and is checked
    // to be released by VerifyNavSubscriptionsReleasedAfterUse.
    private static void VerifyNavInteractionSubscriptionsAreLazy(ICollection<string> failures)
    {
        VerifyAttachAddsNoGlobalSubscription("Expanded SideNav", () => CreateSideNavWithParent(), failures);
        VerifyAttachAddsNoGlobalSubscription("Collapsed SideNav", () => CreateSideNavWithParent(isCollapsed: true), failures);
        VerifyAttachAddsNoGlobalSubscription("TopNav", CreateTopNavWithParent, failures);
    }

    private static void VerifyAttachAddsNoGlobalSubscription(string name,
                                                             Func<Control> createNavigation,
                                                             ICollection<string> failures)
    {
        var host = new StackPanel();
        using var realized = RealizeControl(host);

        var inputObserversBefore = CountInputManagerProcessObservers();
        var deactivatedBefore    = CountWindowDeactivatedHandlers(realized.Window);
        if (inputObserversBefore is null || deactivatedBefore is null)
        {
            failures.Add($"{name}: the global subscription probe could not read IInputManager.Process observers " +
                         "or Window.Deactivated handlers; the Avalonia internals it reads changed.");
            return;
        }

        host.Children.Add(createNavigation());
        RefreshLayout(realized.Window);

        var inputObserversAfter = CountInputManagerProcessObservers();
        var deactivatedAfter    = CountWindowDeactivatedHandlers(realized.Window);
        Expect(inputObserversAfter == inputObserversBefore,
            $"{name} should not subscribe to the global input manager on attach. " +
            $"IInputManager.Process observers: {inputObserversBefore} -> {inputObserversAfter}.",
            failures);
        Expect(deactivatedAfter == deactivatedBefore,
            $"{name} should not subscribe to Window.Deactivated on attach. " +
            $"Handlers: {deactivatedBefore} -> {deactivatedAfter}.",
            failures);
    }

    // The menu family that a flyout opens may subscribe to global input while the flyout is open. After flyouts of the
    // collapsed rail and of a TopNav were opened and closed three times each, the IInputManager.Process observers and
    // the Window.Deactivated handlers must be back at their counts from before the navigations were attached, and once
    // the window is gone the observer count must be back at the count from before this suite attached any navigation:
    // no subscription stays per opening or once per process.
    private static void VerifyNavSubscriptionsReleasedAfterUse(int? processInputObservers, ICollection<string> failures)
    {
        int? inputBefore;
        int? inputAfterClose;
        int? deactivatedBefore;
        int? deactivatedAfterClose;
        var host = new StackPanel();
        using (var realized = RealizeControl(CreateOverlayScope(host)))
        {
            inputBefore       = CountInputManagerProcessObservers();
            deactivatedBefore = CountWindowDeactivatedHandlers(realized.Window);

            var sideNav = CreateSideNavWithParent(isCollapsed: true);
            sideNav.IsMotionEnabled = false;
            var topNav = CreateTopNavWithParent();
            topNav.IsMotionEnabled = false;
            host.Children.Add(HostSideNav(sideNav));
            host.Children.Add(topNav);
            RefreshLayout(realized.Window);

            var sideParent = sideNav.ContainerFromIndex(2) as SideNavItem;
            var topParent  = topNav.ContainerFromIndex(2) as TopNavItem;
            if (sideParent is null || topParent is null)
            {
                failures.Add("The subscription-after-use check should realize the parent items.");
                return;
            }

            for (var round = 0; round < 3; round++)
            {
                OpenAndClose(sideParent.OpenFlyout, () => sideParent.ItemFlyout, realized.Window, "rail", failures);
                OpenAndClose(topParent.OpenFlyout, () => topParent.ItemFlyout, realized.Window, "TopNav", failures);
            }

            inputAfterClose       = CountInputManagerProcessObservers();
            deactivatedAfterClose = CountWindowDeactivatedHandlers(realized.Window);
        }

        Dispatcher.UIThread.RunJobs();
        var inputAfterWindow = CountInputManagerProcessObservers();
        if (processInputObservers is null || inputBefore is null || deactivatedBefore is null)
        {
            failures.Add("The global subscription probe could not read IInputManager.Process observers or " +
                         "Window.Deactivated handlers; the Avalonia internals it reads changed.");
            return;
        }

        Expect(inputAfterClose == inputBefore,
            "Opening and closing rail and TopNav flyouts should leave no IInputManager.Process observer behind. " +
            $"Observers: {inputBefore} -> {inputAfterClose}.",
            failures);
        Expect(deactivatedAfterClose == deactivatedBefore,
            "Opening and closing rail and TopNav flyouts should leave no Window.Deactivated handler behind. " +
            $"Handlers: {deactivatedBefore} -> {deactivatedAfterClose}.",
            failures);
        Expect(inputAfterWindow == processInputObservers,
            "After the suite's windows are closed, IInputManager.Process should have the observers it had before " +
            $"the suite attached any navigation. Observers: {processInputObservers} -> {inputAfterWindow}.",
            failures);
    }

    private static void OpenAndClose(Func<bool, bool> openFlyout,
                                     Func<NavItemFlyout?> itemFlyout,
                                     Avalonia.Controls.Window window,
                                     string name,
                                     ICollection<string> failures)
    {
        openFlyout(false);
        WaitUntil(() => itemFlyout()?.IsOpen == true, $"{name} flyout opened");
        Expect(itemFlyout()?.IsOpen == true, $"The {name} flyout should open in the subscription-after-use check.", failures);
        itemFlyout()?.Close();
        WaitUntil(() => itemFlyout()?.IsOpen == false, $"{name} flyout closed");
        RefreshLayout(window);
        Expect(itemFlyout()?.IsOpen == false, $"The {name} flyout should close in the subscription-after-use check.", failures);
    }

    private static int? CountInputManagerProcessObservers()
    {
        var process = AvaloniaLocator.Current.GetService<IInputManager>()?.Process;
        if (process is null)
        {
            return null;
        }

        for (var type = process.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField("_observers", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null)
            {
                return field.GetValue(process) switch
                {
                    null => 0,
                    ICollection observers => observers.Count,
                    _ => null
                };
            }
        }

        return null;
    }

    private static int? CountWindowDeactivatedHandlers(WindowBase window)
    {
        for (var type = window.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField(nameof(WindowBase.Deactivated),
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field != null && typeof(Delegate).IsAssignableFrom(field.FieldType))
            {
                return (field.GetValue(window) as Delegate)?.GetInvocationList().Length ?? 0;
            }
        }

        return null;
    }

    private static void VerifySideNavContainerBindingsRelease(ICollection<string> failures)
    {
        var nav = CreateSideNavLeaf();
        using var realized = RealizeControl(nav);
        var node      = nav.Items[0] as NavNode;
        var container = nav.ContainerFromIndex(0) as SideNavItem;

        Expect(node != null, "SideNav binding test node should be available.", failures);
        Expect(container != null, "SideNav binding test container should be available.", failures);
        if (node is null || container is null)
        {
            return;
        }

        nav.Items.RemoveAt(0);
        RefreshLayout(realized.Window);
        node.Icon   = new MailOutlined();
        node.Header = "Changed after clear";
        RefreshLayout(realized.Window);

        Expect(container.Icon == null,
            "Cleared SideNav container should release INavNode.Icon binding.",
            failures);
        Expect(container.NodeHeader == null,
            "Cleared SideNav container should release INavNode.Header binding.",
            failures);
        Expect(container.GetVisualParent() == null,
            "Cleared SideNav container should not keep a visual parent.",
            failures);
    }

    private static void VerifyTopNavContainerBindingsRelease(ICollection<string> failures)
    {
        var nav = CreateTopNavWithParent();
        using var realized = RealizeControl(nav);
        var node      = nav.Items[0] as NavNode;
        var container = nav.ContainerFromIndex(0) as TopNavItem;

        Expect(node != null, "TopNav binding test node should be available.", failures);
        Expect(container != null, "TopNav binding test container should be available.", failures);
        if (node is null || container is null)
        {
            return;
        }

        nav.Items.RemoveAt(0);
        RefreshLayout(realized.Window);
        node.Icon   = new AppstoreOutlined();
        node.Header = "Changed after clear";
        RefreshLayout(realized.Window);

        Expect(container.Icon == null,
            "Cleared TopNav container should release INavNode.Icon binding.",
            failures);
        Expect(container.Header == null,
            "Cleared TopNav container should release INavNode.Header binding.",
            failures);
        Expect(container.GetVisualParent() == null,
            "Cleared TopNav container should not keep a visual parent.",
            failures);
    }

    // A TopNav parent creates its NavFlyout on the first opening and releases it when its container is cleared.
    private static void VerifyTopNavFlyoutLifecycle(ICollection<string> failures)
    {
        var nav = CreateTopNavWithParent();
        nav.IsMotionEnabled = false;
        using var realized = RealizeControl(CreateOverlayScope(nav));
        var parentNode = nav.Items[2] as NavNode;
        var parent     = nav.ContainerFromIndex(2) as TopNavItem;
        var host       = parent == null ? null : FindVisualByName<FlyoutHost>(parent, "PART_FlyoutHost");

        Expect(parent != null && host != null,
            "TopNav parent container should be realized with the template PART_FlyoutHost.",
            failures);
        if (parentNode is null || parent is null || host is null)
        {
            return;
        }

        Expect(parent.ItemFlyout == null && host.Flyout == null,
            "TopNav parent should not create a NavFlyout before the first opening.",
            failures);
        Expect(!HasNavFlyoutPresenter(realized.Window),
            "TopNav should not create a NavFlyoutPresenter before the first opening.",
            failures);

        Expect(parent.OpenFlyout(focusMenu: false),
            "TopNav parent should open its flyout.",
            failures);
        var itemFlyout = parent.ItemFlyout;
        WaitUntil(() => itemFlyout?.IsOpen == true, "TopNav flyout opened");
        var flyout = itemFlyout?.Flyout;
        Expect(itemFlyout?.IsOpen == true && parent.IsFlyoutOpen,
            "The first opening should open the TopNav parent's NavFlyout.",
            failures);
        Expect(flyout != null && ReferenceEquals(host.Flyout, flyout) &&
               GetPopupLazyState(flyout) is { IsCreated: true, HasChild: true },
            "The first opening should register the NavFlyout and create its popup and presenter.",
            failures);
        RefreshLayout(realized.Window);
        Expect(HasNavFlyoutPresenter(realized.Window),
            "The window should hold the NavFlyoutPresenter of the open TopNav flyout, so its absence before is meaningful.",
            failures);

        nav.Items.Remove(parentNode);
        RefreshLayout(realized.Window);
        Expect(parent.ItemFlyout == null && !parent.IsFlyoutOpen,
            "Clearing the TopNav parent container should release its flyout.",
            failures);
        Expect(host.Flyout == null,
            "Clearing the TopNav parent container should unregister the NavFlyout from its FlyoutHost.",
            failures);
        Expect(flyout?.IsOpen == false && flyout.OwnerNode == null && flyout.Selection == null,
            "The released NavFlyout should be closed and drop the node and the selection state.",
            failures);
    }

    // The collapsed tooltip of a rail leaf opens on the right after 400 ms with a 100 ms window between tooltips. The
    // ToolTip attached properties set on the SideNav replace these values, and clearing them restores them.
    private static void VerifyCollapsedTooltipFollowsToolTipProperties(ICollection<string> failures)
    {
        var nav = CreateSideNavWithParent(isCollapsed: true);
        nav.IsMotionEnabled = false;
        using var realized = RealizeControl(HostSideNav(nav));
        var header = (nav.ContainerFromIndex(0) as SideNavItem)?.HeaderPart;
        if (header is null)
        {
            failures.Add("The collapsed tooltip check should realize the header of the first rail leaf.");
            return;
        }

        Expect(header.GetValue(AtomToolTip.TipProperty) is not null,
            "A rail leaf header should carry the collapsed tooltip.",
            failures);
        ExpectToolTipValues(PlacementMode.Right, 400, 100, "without ToolTip properties on the SideNav");

        AtomToolTip.SetPlacement(nav, PlacementMode.Bottom);
        AtomToolTip.SetShowDelay(nav, 250);
        AtomToolTip.SetBetweenShowDelay(nav, 0);
        RefreshLayout(realized.Window);
        ExpectToolTipValues(PlacementMode.Bottom, 250, 0, "after the ToolTip properties were set on the SideNav");

        nav.ClearValue(AtomToolTip.PlacementProperty);
        nav.ClearValue(AtomToolTip.ShowDelayProperty);
        nav.ClearValue(AtomToolTip.BetweenShowDelayProperty);
        RefreshLayout(realized.Window);
        ExpectToolTipValues(PlacementMode.Right, 400, 100, "after the ToolTip properties were cleared on the SideNav");

        void ExpectToolTipValues(PlacementMode placement, int showDelay, int betweenShowDelay, string state)
        {
            var actualPlacement        = header.GetValue(AtomToolTip.PlacementProperty);
            var actualShowDelay        = header.GetValue(AtomToolTip.ShowDelayProperty);
            var actualBetweenShowDelay = header.GetValue(AtomToolTip.BetweenShowDelayProperty);
            Expect(actualPlacement == placement && actualShowDelay == showDelay &&
                   actualBetweenShowDelay == betweenShowDelay,
                $"A rail leaf header {state} should carry ToolTip.Placement {placement}, ShowDelay {showDelay} and " +
                $"BetweenShowDelay {betweenShowDelay}. Actual: {actualPlacement}, {actualShowDelay}, " +
                $"{actualBetweenShowDelay}.",
                failures);
        }
    }

    // A rail item without an icon shows the first text element of its title, so a character outside the Basic
    // Multilingual Plane is not split, and it follows a later change of the node header.
    private static void VerifyCollapsedTitleFollowsHeader(ICollection<string> failures)
    {
        var nav = CreateSideNavWithParent(isCollapsed: true);
        nav.IsMotionEnabled = false;
        using var realized = RealizeControl(HostSideNav(nav));
        var node      = nav.Items[3] as NavNode;
        var header    = (nav.ContainerFromIndex(3) as SideNavItem)?.HeaderPart;
        var presenter = header == null ? null : FindVisualByName<Avalonia.Controls.Presenters.ContentPresenter>(header, "CollapsedTitlePresenter");
        if (node is null || presenter is null)
        {
            failures.Add("The collapsed title check should realize the title presenter of a rail item without icon.");
            return;
        }

        Expect(presenter.IsVisible && Equals(presenter.Content, "N"),
            $"A rail item without icon should show the first character of its title. Actual: '{presenter.Content}'.",
            failures);

        const string emoji = "\U0001F600";
        node.Header = emoji + " Smile";
        RefreshLayout(realized.Window);
        Expect(Equals(presenter.Content, emoji),
            $"The collapsed title should follow a header change and keep a surrogate pair whole. Actual: '{presenter.Content}'.",
            failures);
    }

    private static bool HasNavFlyoutPresenter(TopLevel root)
    {
        return root.GetSelfAndVisualDescendants().OfType<NavFlyoutPresenter>().Any();
    }

    // An entry tree usually outlives the navigation that shows it, for example in a view model. Once a navigation
    // left its window and the window is closed, no subscription from a node to an item container may keep the
    // navigation alive. Each tree below holds built-in nodes, groups, dividers and a custom node that reports its
    // changes through INotifyPropertyChanged, so both kinds of node subscription are covered. The nodes carry no
    // icon: an icon is a control that keeps the header template it was first shown in as its TemplatedParent, a
    // reference that IconPresenter and Avalonia make, not a subscription of the navigation. A templated control shown
    // the same way proves that the window, the dispatcher and the compositor keep nothing alive by themselves.
    private static void VerifyDetachedNavigationsAreCollected(ICollection<string> failures)
    {
        Expect(IsCollected(ShowAndDetachTemplatedControl()),
            "A templated control shown and detached like the navigations should be collected; the collect check is not reliable.",
            failures);

        var sideNodes = CreateCollectibleEntryTree();
        Expect(IsCollected(ShowAndDetachExpandedSideNav(sideNodes)),
            "An expanded SideNav that left its closed window should be collected while its entry tree is alive.",
            failures);

        var railNodes = CreateCollectibleEntryTree();
        Expect(IsCollected(ShowAndDetachCollapsedSideNav(railNodes, failures)),
            "A collapsed SideNav whose rail flyout was opened and closed should be collected once it left its closed " +
            "window, while its entry tree is alive.",
            failures);

        var topNodes = CreateCollectibleEntryTree();
        Expect(IsCollected(ShowAndDetachTopNav(topNodes, failures)),
            "A TopNav whose flyout was opened and closed should be collected once it left its closed window, while " +
            "its entry tree is alive.",
            failures);

        GC.KeepAlive(sideNodes);
        GC.KeepAlive(railNodes);
        GC.KeepAlive(topNodes);
    }

    // The header template binding of an item ends when the navigation leaves the visual tree; attaching it again must
    // bind it again, so a template that the node receives afterwards reaches the item.
    private static void VerifyHeaderTemplateFollowsReattach(ICollection<string> failures)
    {
        var sideNav = CreateSideNavLeaf();
        var topNav  = CreateTopNavWithParent();
        var host    = new StackPanel();
        using var realized = RealizeControl(host);
        VerifyReattach("SideNav", sideNav, () => sideNav.ContainerFromIndex(0) as HeaderedItemsControl,
            item => item.HeaderTemplate);
        VerifyReattach("TopNav", topNav, () => topNav.ContainerFromIndex(0) as TopNavItem,
            item => item.HeaderTemplate);

        void VerifyReattach<TItem>(string name, ItemsControl nav, Func<TItem?> item, Func<TItem, IDataTemplate?> template)
            where TItem : Control
        {
            host.Children.Add(nav);
            RefreshLayout(realized.Window);
            host.Children.Remove(nav);
            RefreshLayout(realized.Window);
            host.Children.Add(nav);
            RefreshLayout(realized.Window);

            var node        = nav.Items[0] as NavNode;
            var newTemplate = new FuncDataTemplate<object>((_, _) => new Avalonia.Controls.TextBlock());
            if (node is null || item() is not { } container)
            {
                failures.Add($"The {name} reattach check should realize the first item.");
                return;
            }

            node.HeaderTemplate = newTemplate;
            RefreshLayout(realized.Window);
            Expect(ReferenceEquals(template(container), newTemplate),
                $"A {name} item should follow a header template that its node receives after the navigation was " +
                "attached again.",
                failures);
        }
    }

    private static List<INavEntry> CreateCollectibleEntryTree()
    {
        var parent = CreateNavParentNode("Navigation Three - Submenu", "3", null);
        parent.Entries.Add(new NavDivider());
        parent.Entries.Add(new NavGroup
        {
            Header  = "Item 3",
            Entries = { CreateNavNode("Option 5", "Option5") }
        });
        return
        [
            CreateNavNode("Navigation One", "1"),
            CreateNavNode("Navigation Two", "2", isEnabled: false),
            parent,
            new ObservableNavNode("Navigation Four", "4"),
            new NavDivider(),
            new NavGroup
            {
                Header  = "Group",
                Entries = { CreateNavNode("Navigation Five", "5") }
            }
        ];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndDetachTemplatedControl()
    {
        var control = new ItemsControl { ItemsSource = new[] { "One", "Two" } };
        var host    = new Border { Child = control };
        using (var realized = RealizeControl(host))
        {
            host.Child = null;
            RefreshLayout(realized.Window);
        }

        return new WeakReference(control);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndDetachExpandedSideNav(IReadOnlyList<INavEntry> nodes)
    {
        var nav = CreateSideNav();
        nav.IsMotionEnabled = false;
        nav.ItemsSource     = nodes;
        var host = HostSideNav(nav);
        using (var realized = RealizeControl(host))
        {
            nav.SetNodeExpanded((INavNode)nodes[2], true);
            RefreshLayout(realized.Window);
            host.Child = null;
            RefreshLayout(realized.Window);
        }

        return new WeakReference(nav);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndDetachCollapsedSideNav(IReadOnlyList<INavEntry> nodes,
                                                               ICollection<string> failures)
    {
        var nav = CreateSideNav();
        nav.IsMotionEnabled = false;
        nav.IsCollapsed     = true;
        nav.ItemsSource     = nodes;
        var host = HostSideNav(nav);
        using (var realized = RealizeControl(CreateOverlayScope(host)))
        {
            if (nav.ContainerFromIndex(2) is SideNavItem parent)
            {
                OpenAndClose(parent.OpenFlyout, () => parent.ItemFlyout, realized.Window, "collect rail", failures);
            }
            else
            {
                failures.Add("The collect check should realize the parent item of the collapsed SideNav.");
            }

            host.Child = null;
            RefreshLayout(realized.Window);
        }

        return new WeakReference(nav);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndDetachTopNav(IReadOnlyList<INavEntry> nodes, ICollection<string> failures)
    {
        var nav = new TopNav
        {
            IsMotionEnabled = false,
            ItemsSource     = nodes
        };
        var host = new Border { Child = nav };
        using (var realized = RealizeControl(CreateOverlayScope(host)))
        {
            if (nav.ContainerFromIndex(2) is TopNavItem parent)
            {
                OpenAndClose(parent.OpenFlyout, () => parent.ItemFlyout, realized.Window, "collect TopNav", failures);
            }
            else
            {
                failures.Add("The collect check should realize the parent item of the TopNav.");
            }

            host.Child = null;
            RefreshLayout(realized.Window);
        }

        return new WeakReference(nav);
    }

    private static bool IsCollected(WeakReference reference)
    {
        for (var round = 0; round < 5 && reference.IsAlive; round++)
        {
            // The compositor holds the visuals of its last changes until it commits them on a render tick, which the
            // headless platform runs only on request.
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
            Dispatcher.UIThread.RunJobs();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        return !reference.IsAlive;
    }

    // A custom node as an application writes it: a plain object that reports its changes through
    // INotifyPropertyChanged instead of being an AvaloniaObject.
    private sealed class ObservableNavNode : INavNode, INotifyPropertyChanged
    {
        private object? _header;

        public ObservableNavNode(string header, EntityKey itemKey)
        {
            _header = header;
            ItemKey = itemKey;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public EntityKey? ItemKey { get; }
        public ITreeNode<INavNode>? ParentNode { get; private set; }
        public PathIcon? Icon => null;
        public bool IsEnabled => true;
        public IEnumerable<INavNode> Children => [];
        public IDataTemplate? HeaderTemplate => null;

        public object? Header
        {
            get => _header;
            set
            {
                _header = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Header)));
            }
        }

        public void UpdateParentNode(INavNode? parentNode) => ParentNode = parentNode;
    }
}
