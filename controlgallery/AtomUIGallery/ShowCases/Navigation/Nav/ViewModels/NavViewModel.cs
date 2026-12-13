using System.Reactive;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Nav;

/// <summary>
/// View model of the navigation showcase, which presents SideNav and TopNav.
/// </summary>
public class NavViewModel : ReactiveObject, IRoutableViewModel, IActivatableViewModel
{
    /// <summary>
    /// Route key of the navigation showcase.
    /// </summary>
    public static EntityKey ID = "Nav";

    /// <summary>
    /// Gets the screen that hosts this view model.
    /// </summary>
    public IScreen HostScreen { get; }

    /// <summary>
    /// Gets the activator of this view model.
    /// </summary>
    public ViewModelActivator Activator { get; }

    /// <summary>
    /// Gets the route segment of this view model.
    /// </summary>
    public string UrlPathSegment { get; } = ID.ToString();

    private bool _isDark;

    /// <summary>
    /// Gets or sets whether the SideNav of the switch style example uses the dark style.
    /// </summary>
    public bool IsDark
    {
        get => _isDark;
        set => this.RaiseAndSetIfChanged(ref _isDark, value);
    }

    private IList<TreeNodePath>? _defaultOpenPaths;

    /// <summary>
    /// Gets or sets the paths that the default expanded paths SideNav example opens on load.
    /// </summary>
    public IList<TreeNodePath>? DefaultOpenPaths
    {
        get => _defaultOpenPaths;
        set => this.RaiseAndSetIfChanged(ref _defaultOpenPaths, value);
    }

    private TreeNodePath? _defaultSelectedPath;

    /// <summary>
    /// Gets or sets the path that the default expanded paths SideNav example selects on load.
    /// </summary>
    public TreeNodePath? DefaultSelectedPath
    {
        get => _defaultSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _defaultSelectedPath, value);
    }

    private IList<TreeNodePath>? _semanticPreviewOpenPaths;

    /// <summary>
    /// Gets or sets the paths that the semantic previews open, so that the submenu parts exist.
    /// </summary>
    public IList<TreeNodePath>? SemanticPreviewOpenPaths
    {
        get => _semanticPreviewOpenPaths;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewOpenPaths, value);
    }

    private TreeNodePath? _semanticPreviewSelectedPath;

    /// <summary>
    /// Gets or sets the path that the semantic previews select.
    /// </summary>
    public TreeNodePath? SemanticPreviewSelectedPath
    {
        get => _semanticPreviewSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewSelectedPath, value);
    }

    private bool _isInlineCollapsedPaneOpen = true;

    /// <summary>
    /// Gets or sets whether the inline collapsed example is expanded. The SideNav of the example is collapsed while
    /// it is <see langword="false" />, and narrows itself to its rail.
    /// </summary>
    public bool IsInlineCollapsedPaneOpen
    {
        get => _isInlineCollapsedPaneOpen;
        set => this.RaiseAndSetIfChanged(ref _isInlineCollapsedPaneOpen, value);
    }

    private bool _isStructuredSideNavPaneOpen = true;

    /// <summary>
    /// Gets or sets whether the structured side navigation example is expanded. The SideNav of the example is
    /// collapsed while it is <see langword="false" />, and narrows itself to its rail.
    /// </summary>
    public bool IsStructuredSideNavPaneOpen
    {
        get => _isStructuredSideNavPaneOpen;
        set => this.RaiseAndSetIfChanged(ref _isStructuredSideNavPaneOpen, value);
    }

    private IList<TreeNodePath>? _inlineCollapsedOpenPaths;

    /// <summary>
    /// Gets or sets the paths that the collapsible SideNav example opens on load.
    /// </summary>
    public IList<TreeNodePath>? InlineCollapsedOpenPaths
    {
        get => _inlineCollapsedOpenPaths;
        set => this.RaiseAndSetIfChanged(ref _inlineCollapsedOpenPaths, value);
    }

    private TreeNodePath? _inlineCollapsedSelectedPath;

    /// <summary>
    /// Gets or sets the path that the collapsible SideNav example selects on load.
    /// </summary>
    public TreeNodePath? InlineCollapsedSelectedPath
    {
        get => _inlineCollapsedSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _inlineCollapsedSelectedPath, value);
    }

    private INavNode? _defaultSelectedNode;

    /// <summary>
    /// Gets or sets the node that the ItemsSource SideNav example selects.
    /// </summary>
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

    /// <summary>
    /// Gets the command parameter that the NavNode command SideNav example executed last.
    /// </summary>
    public string LastCommandKey
    {
        get => _lastCommandKey;
        private set => this.RaiseAndSetIfChanged(ref _lastCommandKey, value);
    }

    /// <summary>
    /// Gets the command that the nodes of the NavNode command SideNav example invoke with their key.
    /// </summary>
    public ReactiveCommand<string, Unit> NavigateCommand { get; }

    private TreeNodePath? _topNavDefaultSelectedPath;

    /// <summary>
    /// Gets or sets the path that the default selected path TopNav example selects on load.
    /// </summary>
    public TreeNodePath? TopNavDefaultSelectedPath
    {
        get => _topNavDefaultSelectedPath;
        set => this.RaiseAndSetIfChanged(ref _topNavDefaultSelectedPath, value);
    }

    private INavNode? _topNavSelectedNode;

    /// <summary>
    /// Gets or sets the selected node of the default selected path TopNav example.
    /// </summary>
    public INavNode? TopNavSelectedNode
    {
        get => _topNavSelectedNode;
        set
        {
            this.RaiseAndSetIfChanged(ref _topNavSelectedNode, value);
            this.RaisePropertyChanged(nameof(TopNavSelectedHeader));
        }
    }

    /// <summary>
    /// Gets the header text of <see cref="TopNavSelectedNode" />, or "-" without a selection.
    /// </summary>
    public string TopNavSelectedHeader => _topNavSelectedNode?.Header?.ToString() ?? "-";

    private List<INavNode>? _topNavNodes;

    /// <summary>
    /// Gets or sets the nodes of the TopNav that is built from ItemsSource.
    /// </summary>
    public List<INavNode>? TopNavNodes
    {
        get => _topNavNodes;
        private set => this.RaiseAndSetIfChanged(ref _topNavNodes, value);
    }

    private INavNode? _topNavDefaultSelectedNode;

    /// <summary>
    /// Gets or sets the node that the ItemsSource TopNav example selects.
    /// </summary>
    public INavNode? TopNavDefaultSelectedNode
    {
        get => _topNavDefaultSelectedNode;
        set => this.RaiseAndSetIfChanged(ref _topNavDefaultSelectedNode, value);
    }

    private NavNode? _fourthOption;
    private NavNode? _optionParent;

    /// <summary>
    /// Adds or removes the fourth option from its live submenu. Removing the selected option clears selection.
    /// </summary>
    public bool IncludeFourthOption
    {
        get => _fourthOption?.ParentNode is not null;
        set
        {
            if (value == IncludeFourthOption || _optionParent is null || _fourthOption is null)
            {
                return;
            }

            if (value)
            {
                _optionParent.Entries.Add(_fourthOption);
            }
            else
            {
                _optionParent.Entries.Remove(_fourthOption);
            }

            this.RaisePropertyChanged();
        }
    }

    internal void SetTopNavItems(List<INavNode>? nodes, NavNode? fourthOption)
    {
        _fourthOption = fourthOption;
        _optionParent = fourthOption?.ParentNode as NavNode;
        TopNavNodes = nodes;
        TopNavDefaultSelectedNode = fourthOption;
        this.RaisePropertyChanged(nameof(IncludeFourthOption));
    }

    private string _topNavLastCommandKey = "-";

    /// <summary>
    /// Gets the command parameter that the command TopNav example executed last.
    /// </summary>
    public string TopNavLastCommandKey
    {
        get => _topNavLastCommandKey;
        private set => this.RaiseAndSetIfChanged(ref _topNavLastCommandKey, value);
    }

    private string _topNavLastClickedItem = "-";

    /// <summary>
    /// Gets or sets the header of the item that the command TopNav example raised ItemClick for last.
    /// </summary>
    public string TopNavLastClickedItem
    {
        get => _topNavLastClickedItem;
        set => this.RaiseAndSetIfChanged(ref _topNavLastClickedItem, value);
    }

    /// <summary>
    /// Gets the command that the nodes of the command TopNav example invoke with their key.
    /// </summary>
    public ReactiveCommand<string, Unit> TopNavNavigateCommand { get; }

    /// <summary>
    /// Initializes the view model for the given host screen.
    /// </summary>
    /// <param name="screen">
    /// The screen that hosts the view model.
    /// </param>
    public NavViewModel(IScreen screen)
    {
        HostScreen            = screen;
        Activator             = new ViewModelActivator();
        NavigateCommand       = ReactiveCommand.Create<string>(OnNavigate);
        TopNavNavigateCommand = ReactiveCommand.Create<string>(OnTopNavNavigate);
    }

    private void OnNavigate(string itemKey)
    {
        LastCommandKey = itemKey;
    }

    private void OnTopNavNavigate(string itemKey)
    {
        TopNavLastCommandKey = itemKey;
    }

    /// <summary>
    /// Applies the state of the style switch to <see cref="IsDark" />.
    /// </summary>
    /// <param name="sender">
    /// The style switch.
    /// </param>
    /// <param name="args">
    /// The event data.
    /// </param>
    public void HandleChangeStyleCheckChanged(object? sender, RoutedEventArgs? args)
    {
        if (sender is AtomUIToggleSwitch changeStyleSwitch)
        {
            IsDark = changeStyleSwitch.IsChecked.GetValueOrDefault();
        }
    }

    /// <summary>
    /// Expands or collapses the collapsible SideNav example.
    /// </summary>
    /// <param name="sender">
    /// The collapse button.
    /// </param>
    /// <param name="args">
    /// The event data.
    /// </param>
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
