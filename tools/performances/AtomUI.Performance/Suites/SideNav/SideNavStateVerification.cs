using System.Collections;
using System.Reflection;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;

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

    private static bool HasNavFlyoutPresenter(TopLevel root)
    {
        return root.GetSelfAndVisualDescendants().OfType<NavFlyoutPresenter>().Any();
    }
}
