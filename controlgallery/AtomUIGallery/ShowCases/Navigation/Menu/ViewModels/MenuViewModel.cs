using System.Reactive;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Menu;

public class MenuViewModel : ReactiveObject, IRoutableViewModel, IActivatableViewModel
{
    public static EntityKey ID = "Menu";

    public IScreen HostScreen { get; }
    public ViewModelActivator Activator { get; }

    public string UrlPathSegment { get; } = ID.ToString();

    private List<IMenuItemData>? _menuItems;

    public List<IMenuItemData>? MenuItems
    {
        get => _menuItems;
        set => this.RaiseAndSetIfChanged(ref _menuItems, value);
    }

    private List<IMenuItemData>? _menuFlyoutItems;

    public List<IMenuItemData>? MenuFlyoutItems
    {
        get => _menuFlyoutItems;
        set => this.RaiseAndSetIfChanged(ref _menuFlyoutItems, value);
    }

    private List<IMenuItemData>? _contextMenuItems;

    public List<IMenuItemData>? ContextMenuItems
    {
        get => _contextMenuItems;
        set => this.RaiseAndSetIfChanged(ref _contextMenuItems, value);
    }

    private bool _isDark;

    public bool IsDark
    {
        get => _isDark;
        set => this.RaiseAndSetIfChanged(ref _isDark, value);
    }

    private bool _isPopupScrollEnabled = true;

    public bool IsPopupScrollEnabled
    {
        get => _isPopupScrollEnabled;
        set => this.RaiseAndSetIfChanged(ref _isPopupScrollEnabled, value);
    }

    private IList<TreeNodePath>? _defaultOpenPaths;

    public IList<TreeNodePath>? DefaultOpenPaths
    {
        get => _defaultOpenPaths;
        set => this.RaiseAndSetIfChanged(ref _defaultOpenPaths, value);
    }

    private TreeNodePath? _defaultSelectedPath;

    public TreeNodePath? DefaultSelectedPath
    {
        get => _defaultSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _defaultSelectedPath, value);
    }

    private IList<TreeNodePath>? _semanticPreviewOpenPaths;

    public IList<TreeNodePath>? SemanticPreviewOpenPaths
    {
        get => _semanticPreviewOpenPaths;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewOpenPaths, value);
    }

    private TreeNodePath? _semanticPreviewSelectedPath;

    public TreeNodePath? SemanticPreviewSelectedPath
    {
        get => _semanticPreviewSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewSelectedPath, value);
    }

    private bool _isInlineCollapsedPaneOpen = true;

    /// <summary>
    /// Gets or sets whether the inline collapsed example is expanded: its host Border then has the open width, and
    /// otherwise the InlineCollapsedWidth token width while the SideNav in it is collapsed.
    /// </summary>
    public bool IsInlineCollapsedPaneOpen
    {
        get => _isInlineCollapsedPaneOpen;
        set => this.RaiseAndSetIfChanged(ref _isInlineCollapsedPaneOpen, value);
    }

    private bool _isStructuredSideNavPaneOpen = true;

    /// <summary>
    /// Gets or sets whether the structured side navigation example is expanded: its host Border then has the open
    /// width, and otherwise the InlineCollapsedWidth token width while the SideNav in it is collapsed.
    /// </summary>
    public bool IsStructuredSideNavPaneOpen
    {
        get => _isStructuredSideNavPaneOpen;
        set => this.RaiseAndSetIfChanged(ref _isStructuredSideNavPaneOpen, value);
    }

    private IList<TreeNodePath>? _inlineCollapsedOpenPaths;

    public IList<TreeNodePath>? InlineCollapsedOpenPaths
    {
        get => _inlineCollapsedOpenPaths;
        set => this.RaiseAndSetIfChanged(ref _inlineCollapsedOpenPaths, value);
    }

    private TreeNodePath? _inlineCollapsedSelectedPath;

    public TreeNodePath? InlineCollapsedSelectedPath
    {
        get => _inlineCollapsedSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _inlineCollapsedSelectedPath, value);
    }

    private INavNode? _defaultSelectedNode;

    public INavNode? DefaultSelectedNode
    {
        get => _defaultSelectedNode;
        set => this.RaiseAndSetIfChanged(ref _defaultSelectedNode, value);
    }

    private List<INavNode>? _sideNavTemplateNodes;

    /// <summary>
    /// Gets or sets the nodes of the SideNav that uses an item template.
    /// </summary>
    public List<INavNode>? SideNavTemplateNodes
    {
        get => _sideNavTemplateNodes;
        set => this.RaiseAndSetIfChanged(ref _sideNavTemplateNodes, value);
    }

    private List<INavNode>? _itemsSourceDemoSideNavNodes;

    /// <summary>
    /// Gets or sets the nodes of the SideNav that is built from ItemsSource with a default selected node.
    /// </summary>
    public List<INavNode>? ItemsSourceDemoSideNavNodes
    {
        get => _itemsSourceDemoSideNavNodes;
        set => this.RaiseAndSetIfChanged(ref _itemsSourceDemoSideNavNodes, value);
    }

    private string _lastCommandKey = "-";

    public string LastCommandKey
    {
        get => _lastCommandKey;
        private set => this.RaiseAndSetIfChanged(ref _lastCommandKey, value);
    }

    public ReactiveCommand<string, Unit> NavigateCommand { get; }

    public MenuViewModel(IScreen screen)
    {
        HostScreen      = screen;
        Activator       = new ViewModelActivator();
        NavigateCommand = ReactiveCommand.Create<string>(OnNavigate);
    }

    private void OnNavigate(string itemKey)
    {
        LastCommandKey = itemKey;
    }

    public void HandleChangeStyleCheckChanged(object? sender, RoutedEventArgs? args)
    {
        if (sender is AtomUIToggleSwitch changeStyleSwitch)
        {
            IsDark = changeStyleSwitch.IsChecked.GetValueOrDefault();
        }
    }

    public void HandleToggleInlineCollapsedClick(object? sender, RoutedEventArgs? args)
    {
        IsInlineCollapsedPaneOpen = !IsInlineCollapsedPaneOpen;
    }

    /// <summary>
    /// Expands or collapses the structured side navigation example.
    /// </summary>
    public void HandleToggleStructuredSideNavCollapsedClick(object? sender, RoutedEventArgs? args)
    {
        IsStructuredSideNavPaneOpen = !IsStructuredSideNavPaneOpen;
    }

}
