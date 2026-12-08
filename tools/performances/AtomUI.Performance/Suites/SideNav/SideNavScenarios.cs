using System.Reflection;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static IReadOnlyList<PerfScenario> CreateSideNavScenarios()
    {
        return
        [
            new PerfScenario("SideNav.Leaf.NoIcon", _ => HostSideNav(CreateSideNavLeaf())),
            new PerfScenario("SideNav.Leaf.Icon", _ => HostSideNav(CreateSideNavLeaf(withIcon: true))),
            new PerfScenario("SideNav.Parent.NotExpanded", _ => HostSideNav(CreateSideNavWithParent())),
            new PerfScenario("SideNav.Parent.DefaultExpandedPath", _ => HostSideNav(CreateSideNavWithDefaultExpandedPath())),
            new PerfScenario("SideNav.Collapsed.Rail", _ => HostSideNav(CreateSideNavWithParent(isCollapsed: true))),
            new PerfScenario("SideNav.Collapsed.PinnedFlyoutOpen", _ => CreateOverlayScope(HostSideNav(CreatePinnedCollapsedSideNav()))),
            new PerfScenario("TopNav.TopLevel.Closed", _ => CreateTopNavWithParent()),
            new PerfScenario("TopNav.PinnedFlyoutOpen", _ => CreateOverlayScope(CreatePinnedTopNav())),
            new PerfScenario("SideNav.WorkspaceNavigationShape", _ => CreateWorkspaceNavigationShape()),
            new PerfScenario("SideNav.NavShowCaseShape", _ => CreateNavShowCaseShape())
        ];
    }

    private static SideNav CreateSideNavLeaf(bool withIcon = false)
    {
        var nav = CreateSideNav();
        nav.Items.Add(CreateNavNode("Navigation One", "1", withIcon ? new MailOutlined() : null));
        nav.Items.Add(CreateNavNode("Navigation Two", "2"));
        nav.Items.Add(CreateNavNode("Navigation Three", "3"));
        return nav;
    }

    private static SideNav CreateSideNavWithParent(bool isCollapsed = false)
    {
        var nav = CreateSideNav();
        nav.IsCollapsed = isCollapsed;
        foreach (var node in CreateNavNodes())
        {
            nav.Items.Add(node);
        }
        return nav;
    }

    private static SideNav CreateSideNavWithDefaultExpandedPath()
    {
        var nav = CreateSideNavWithParent();
        nav.DefaultExpandedPaths =
        [
            new TreeNodePath(["3", "SubGroup2"])
        ];
        nav.DefaultSelectedPath = new TreeNodePath(["3", "SubGroup1", "Option1"]);
        return nav;
    }

    // The icon rail pins the flyout of its first top-level node with entries open as soon as it is attached, the way
    // the collapsed semantic preview of the Gallery menu page opens it. The measurement therefore covers the creation
    // of the NavFlyout, its popup and its presenter on the first opening.
    private static SideNav CreatePinnedCollapsedSideNav()
    {
        var nav = CreateSideNavWithParent(isCollapsed: true);
        nav.IsPopupPinnedOpen = true;
        return nav;
    }

    private static TopNav CreateTopNavWithParent()
    {
        var nav = new TopNav();
        foreach (var node in CreateNavNodes())
        {
            nav.Items.Add(node);
        }
        return nav;
    }

    private static TopNav CreatePinnedTopNav()
    {
        var nav = CreateTopNavWithParent();
        nav.IsPopupPinnedOpen = true;
        return nav;
    }

    // The flyouts open as overlay popups, which need a popup overlay layer: the measurement window of this tool has
    // none and the headless platform creates no popup window. The layer needs a finite height inside the vertical
    // stack of the runner. An AtomUI popup closes while its anchor is outside the client area of its window, so the
    // scope is only one row tall: the navigation overflows it, and the anchors of a batch of up to 80 navigations stay
    // inside the measured area. The popup content is part of the scenario tree and of its statistics.
    private static VisualLayerManager CreateOverlayScope(Control navigation)
    {
        var scope = new VisualLayerManager
        {
            Height = 40,
            Child  = navigation
        };
        var enablePopupOverlayLayer =
            typeof(VisualLayerManager).GetProperty("EnablePopupOverlayLayer", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("VisualLayerManager.EnablePopupOverlayLayer property was not found.");
        enablePopupOverlayLayer.SetValue(scope, true);
        return scope;
    }

    private static Control CreateWorkspaceNavigationShape()
    {
        var root = new StackPanel
        {
            Spacing = 8
        };
        root.Children.Add(HostSideNav(CreateSideNavWithParent()));
        root.Children.Add(HostSideNav(CreateSideNavWithParent()));
        root.Children.Add(HostSideNav(CreateSideNavWithParent()));
        return root;
    }

    // The navigation examples of the Gallery Nav page, which the Menu page held before the split: an ItemsSource
    // navigation, the collapsed rail in place of the vertical popup menu, expanded side navigations, a light and a
    // dark top navigation, a default expanded path and an explicit selection.
    private static Control CreateNavShowCaseShape()
    {
        var root = new StackPanel
        {
            Spacing = 12
        };

        var itemsSourceNav = CreateSideNav();
        itemsSourceNav.ItemsSource = CreateNavNodes();
        root.Children.Add(HostSideNav(itemsSourceNav));

        root.Children.Add(HostSideNav(CreateSideNavWithParent(isCollapsed: true)));
        root.Children.Add(HostSideNav(CreateSideNavWithParent()));
        root.Children.Add(CreateTopNavWithParent());

        var darkTopNav = CreateTopNavWithParent();
        darkTopNav.IsDarkStyle = true;
        root.Children.Add(darkTopNav);

        root.Children.Add(HostSideNav(CreateSideNavWithParent()));
        root.Children.Add(HostSideNav(CreateSideNavWithDefaultExpandedPath()));

        var selectedNav   = CreateSideNav();
        var selectedNodes = CreateNavNodes();
        selectedNav.ItemsSource         = selectedNodes;
        selectedNav.DefaultSelectedPath = new TreeNodePath(["3", "SubGroup1", "Option1"]);
        selectedNav.SelectedItem        = ((NavNode)selectedNodes[2].Children[0]).Children[0];
        root.Children.Add(HostSideNav(selectedNav));

        return root;
    }

    private static SideNav CreateSideNav()
    {
        return new SideNav();
    }

    // A SideNav sets no width of its own; like the Gallery shell, its host does. An expanded navigation is 300 wide
    // and a collapsed one has the InlineCollapsedWidth token of the navigation.
    private static Border HostSideNav(SideNav nav)
    {
        var host = new Border
        {
            Child = nav
        };
        if (nav.IsCollapsed)
        {
            TokenResourceBinder.CreateControlTokenBinding(nav, host, Layoutable.WidthProperty,
                SideNavTokenKind.InlineCollapsedWidth);
        }
        else
        {
            host.Width = 300;
        }
        return host;
    }

    private static List<NavNode> CreateNavNodes()
    {
        return
        [
            CreateNavNode("Navigation One", "1", new MailOutlined()),
            CreateNavNode("Navigation Two", "2", new AppstoreOutlined(), isEnabled: false),
            CreateNavParentNode("Navigation Three - Submenu", "3", new SettingOutlined()),
            CreateNavNode("Navigation Four", "4")
        ];
    }

    private static NavNode CreateNavParentNode(string header, EntityKey itemKey, PathIcon? icon)
    {
        var node  = CreateNavNode(header, itemKey, icon);
        var item1 = CreateNavNode("Item 1", "SubGroup1");
        item1.Children.Add(CreateNavNode("Option 1", "Option1"));
        item1.Children.Add(CreateNavNode("Option 2", "Option2"));

        var item2 = CreateNavNode("Item 2", "SubGroup2");
        item2.Children.Add(CreateNavNode("Option 3", "Option3"));
        item2.Children.Add(CreateNavNode("Option 4", "Option4"));

        node.Children.Add(item1);
        node.Children.Add(item2);
        return node;
    }

    private static NavNode CreateNavNode(string header,
                                         EntityKey itemKey,
                                         PathIcon? icon = null,
                                         bool isEnabled = true)
    {
        return new NavNode
        {
            Header    = header,
            ItemKey   = itemKey,
            Icon      = icon,
            IsEnabled = isEnabled
        };
    }
}
