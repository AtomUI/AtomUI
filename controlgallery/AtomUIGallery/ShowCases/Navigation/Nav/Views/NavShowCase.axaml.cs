using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUIGallery.Utils;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Nav;

/// <summary>
/// Showcase of the navigation controls SideNav and TopNav.
/// </summary>
public partial class NavShowCase : GalleryReactiveUserControl<NavViewModel>
{
    /// <summary>
    /// Identifier of the language catalog of this showcase.
    /// </summary>
    public const string LanguageId = nameof(NavShowCase);

    private NavNode? _sideNavDefaultSelectedItem;

    // The collapsed SideNav and the TopNav previews show popup parts whose content lives outside the visual root.
    private readonly SemanticPreviewPopupRoots _semanticPreviewPopupRoots = new();

    public NavShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            RefreshCurrentViewModelData();

            var languageManager = GalleryLocalization.GetLanguageManager();
            if (languageManager != null)
            {
                EventHandler<LanguageChangedEventArgs> handler = (_, _) => RefreshCurrentViewModelData();
                languageManager.LanguageChanged += handler;
                Disposable.Create(() => languageManager.LanguageChanged -= handler)
                          .DisposeWith(disposables);
            }

            Disposable.Create(ClearCurrentViewModelData).DisposeWith(disposables);
        });
    }

    private void HandlePopupHostSemanticPreviewLoaded(object? sender, RoutedEventArgs args)
    {
        _semanticPreviewPopupRoots.Attach(sender);
    }

    private void HandlePopupHostSemanticPreviewUnloaded(object? sender, RoutedEventArgs args)
    {
        _semanticPreviewPopupRoots.Detach(sender);
    }

    /// <summary>
    /// Fills the new view model with the demo data of the examples.
    /// </summary>
    /// <param name="e">
    /// The event data.
    /// </param>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        RefreshCurrentViewModelData();
    }

    /// <summary>
    /// Forwards the change of the style switch in the switch style example to the view model.
    /// </summary>
    /// <param name="sender">
    /// The style switch.
    /// </param>
    /// <param name="args">
    /// The event data.
    /// </param>
    public void HandleChangeStyleCheckChanged(object? sender, RoutedEventArgs? args)
    {
        if (DataContext is NavViewModel viewModel)
        {
            viewModel.HandleChangeStyleCheckChanged(sender, args);
        }
    }

    /// <summary>
    /// Forwards the click of the collapse button in the collapsible SideNav example to the view model.
    /// </summary>
    /// <param name="sender">
    /// The collapse button.
    /// </param>
    /// <param name="args">
    /// The event data.
    /// </param>
    public void HandleToggleInlineCollapsedClick(object? sender, RoutedEventArgs? args)
    {
        if (DataContext is NavViewModel viewModel)
        {
            viewModel.HandleToggleInlineCollapsedClick(sender, args);
        }
    }

    /// <summary>
    /// Forwards the click of the collapse button in the structured side navigation example to the view model.
    /// </summary>
    public void HandleToggleStructuredSideNavCollapsedClick(object? sender, RoutedEventArgs? args)
    {
        if (DataContext is NavViewModel viewModel)
        {
            viewModel.HandleToggleStructuredSideNavCollapsedClick(sender, args);
        }
    }

    private void RefreshCurrentViewModelData()
    {
        if (DataContext is NavViewModel viewModel)
        {
            viewModel.DefaultOpenPaths =
            [
                new TreeNodePath("/3/SubGroup2")
            ];
            viewModel.DefaultSelectedPath = new TreeNodePath("/3/SubGroup1/Option1");
            viewModel.IsInlineCollapsedPaneOpen   = true;
            viewModel.IsStructuredSideNavPaneOpen = true;
            viewModel.InlineCollapsedOpenPaths =
            [
                new TreeNodePath("/NavigationOne")
            ];
            viewModel.InlineCollapsedSelectedPath = new TreeNodePath("/Option1");
            // The semantic fixture mirrors openKeys and selectedKeys of the upstream semantic example: the submenu is
            // expanded and its first item selected by default, so the subMenu.* and popup.root parts are instantiated
            // in both the preview and the Examples.
            viewModel.SemanticPreviewOpenPaths    = [new TreeNodePath("/sub-menu")];
            viewModel.SemanticPreviewSelectedPath = new TreeNodePath("/nav-one");
            // A leaf inside the submenu of the third top-level item; the groups do not take part in the path.
            viewModel.TopNavDefaultSelectedPath = new TreeNodePath("/3/Option3");
            InitNavNodes(viewModel);
        }
    }

    /// <summary>
    /// Shows the header of the item that the command TopNav example raised ItemClick for.
    /// </summary>
    public void HandleTopNavItemClick(object? sender, NavItemClickEventArgs args)
    {
        if (DataContext is NavViewModel viewModel)
        {
            viewModel.TopNavLastClickedItem = args.Node.Header?.ToString() ?? "-";
        }
    }

    private void ClearCurrentViewModelData()
    {
        if (DataContext is not NavViewModel viewModel)
        {
            return;
        }

        viewModel.SideNavTemplateNodes        = null;
        viewModel.ItemsSourceDemoSideNavNodes = null;
        viewModel.DefaultOpenPaths            = null;
        viewModel.DefaultSelectedPath         = null;
        viewModel.IsInlineCollapsedPaneOpen   = true;
        viewModel.IsStructuredSideNavPaneOpen = true;
        viewModel.InlineCollapsedOpenPaths    = null;
        viewModel.InlineCollapsedSelectedPath = null;
        viewModel.SemanticPreviewOpenPaths    = null;
        viewModel.SemanticPreviewSelectedPath = null;
        viewModel.DefaultSelectedNode         = null;
        viewModel.TopNavDefaultSelectedPath   = null;
        viewModel.TopNavSelectedNode          = null;
        viewModel.TopNavNodes                 = null;
        viewModel.TopNavDefaultSelectedNode   = null;
    }

    private static string Lang(NavShowCaseLangResourceKind resourceKind, string fallback)
    {
        return GalleryLocalization.Get(resourceKind, fallback);
    }

    // Each navigation gets its own node instances: a node belongs to the entry tree of one control.
    private void InitNavNodes(NavViewModel viewModel)
    {
        viewModel.SideNavTemplateNodes        = BuildNavNodes(out _);
        viewModel.ItemsSourceDemoSideNavNodes = BuildNavNodes(out _sideNavDefaultSelectedItem);
        viewModel.DefaultSelectedNode         = _sideNavDefaultSelectedItem;
        viewModel.TopNavNodes                 = BuildNavNodes(out var topNavDefaultSelected);
        viewModel.TopNavDefaultSelectedNode   = topNavDefaultSelected;
    }

    private static List<INavNode> BuildNavNodes(out NavNode defaultSelected)
    {
        defaultSelected = new NavNode
        {
            Header  = Lang(NavShowCaseLangResourceKind.P2HeaderOptionN4, "Option 4"),
            ItemKey = "Option4",
            Icon    = new TwitterOutlined()
        };
        return new List<INavNode>
        {
            new NavNode
            {
                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderNavigationOne, "Navigation One"),
                Icon    = new MailOutlined(),
                ItemKey = "1"
            },
            new NavNode
            {
                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderNavigationTwo, "Navigation Two"),
                Icon    = new AppstoreOutlined(),
                ItemKey = "2"
            },
            new NavNode
            {
                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderNavigationThreeSubmenu, "Navigation Three - Submenu"),
                Icon    = new SettingOutlined(),
                ItemKey = "3",
                Children =
                [
                    new NavNode
                    {
                        Header  = Lang(NavShowCaseLangResourceKind.P2HeaderItemN1, "Item 1"),
                        ItemKey = "SubGroup1",
                        Children =
                        [
                            new NavNode
                            {
                                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderOptionN1, "Option 1"),
                                ItemKey = "Option1"
                            },
                            new NavNode
                            {
                                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderOptionN2, "Option 2"),
                                ItemKey = "Option2"
                            }
                        ]
                    },
                    new NavNode
                    {
                        Header  = Lang(NavShowCaseLangResourceKind.P2HeaderItemN2, "Item 2"),
                        ItemKey = "SubGroup2",
                        Children =
                        [
                            new NavNode
                            {
                                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderOptionN3, "Option 3"),
                                ItemKey = "Option3"
                            },
                            defaultSelected
                        ]
                    }
                ]
            },
            new NavNode
            {
                Header  = Lang(NavShowCaseLangResourceKind.P2HeaderNavigationFour, "Navigation Four"),
                ItemKey = "4"
            }
        };
    }
}
