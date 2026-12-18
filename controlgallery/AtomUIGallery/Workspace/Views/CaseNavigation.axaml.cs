using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.Workspace.ViewModels;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using DesktopButton = AtomUI.Desktop.Controls.Button;
using Window = Avalonia.Controls.Window;

namespace AtomUIGallery.Workspace.Views;

public partial class CaseNavigation : GalleryReactiveUserControl<CaseNavigationViewModel>,
                                      IGallerySidebarNavHost
{
    public const string LanguageId = nameof(CaseNavigation);
    private ILanguageManager? _subscribedLanguageManager;
    private EventHandler<LanguageChangedEventArgs>? _languageChangedHandler;
    private readonly PathIcon _collapseNavigationIcon;
    private readonly PathIcon _expandNavigationIcon;
    private readonly DesktopButton _navigationCollapseButton;

    SideNav? IGallerySidebarNavHost.SidebarNav => ShowCaseSideNav;
    Control? IGallerySidebarNavHost.SidebarHeaderAction => _navigationCollapseButton;

    public CaseNavigation()
    {
        InitializeComponent();
        _collapseNavigationIcon = CreateNavigationIcon(AntDesignIconKind.MenuFoldOutlined);
        _expandNavigationIcon   = CreateNavigationIcon(AntDesignIconKind.MenuUnfoldOutlined);
        _navigationCollapseButton = new DesktopButton
        {
            Name                = "NavigationCollapseButton",
            Width               = 40,
            Height              = 40,
            ButtonType          = ButtonType.Text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center
        };
        _navigationCollapseButton.Click += HandleToggleNavigationCollapsedClick;
        ConfigureNavigation();
        UpdateNavigationCollapseButtonPresentation();

        this.WhenActivated(disposables =>
        {
            // ItemClick also follows the expansion toggle of a node with entries; only a page node navigates.
            void ItemClickHandler(object? sender, NavItemClickEventArgs args)
            {
                var key = args.Node.ItemKey;
                if (!args.Node.Entries.Any() &&
                    key.HasValue &&
                    ViewModel is not null &&
                    ViewModel.CanNavigateTo(key.Value))
                {
                    ViewModel.NavigateToCommand.Execute(key.Value)
                             .Subscribe()
                             .DisposeWith(disposables);
                }
            }

            ShowCaseSideNav.ItemClick += ItemClickHandler;
            Disposable.Create(() => ShowCaseSideNav.ItemClick -= ItemClickHandler)
                      .DisposeWith(disposables);
            ShowCaseSideNav.GetObservable(SideNav.IsCollapsedProperty)
                           .Subscribe(_ => UpdateNavigationCollapseButtonPresentation())
                           .DisposeWith(disposables);
        });
    }

    private void ConfigureNavigation()
    {
        var configuration = GalleryKitConfigurationProvider.GetRequired();
        var adapter       = new GalleryNavigationMenuAdapter();

        ShowCaseSideNav.Items.Clear();
        foreach (var node in adapter.BuildNodes(configuration.NavigationNodes))
        {
            ShowCaseSideNav.Items.Add(node);
        }

        ShowCaseSideNav.DefaultExpandedPaths = adapter.BuildDefaultOpenPaths(configuration.DefaultOpenKeys);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SubscribeLanguageChanged();
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            window.AddHandler(InputElement.KeyDownEvent, OnGlobalKeyDown, RoutingStrategies.Tunnel);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        UnsubscribeLanguageChanged();
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            window.RemoveHandler(InputElement.KeyDownEvent, OnGlobalKeyDown);
        }

        base.OnDetachedFromVisualTree(e);
    }

    private void SubscribeLanguageChanged()
    {
        if (_subscribedLanguageManager is not null)
        {
            return;
        }

        _subscribedLanguageManager = GalleryLocalization.GetLanguageManager();
        if (_subscribedLanguageManager is null)
        {
            return;
        }

        _languageChangedHandler = (_, _) =>
        {
            ConfigureNavigation();
            UpdateNavigationCollapseButtonPresentation();
        };
        _subscribedLanguageManager.LanguageChanged += _languageChangedHandler;
    }

    private void UnsubscribeLanguageChanged()
    {
        if (_subscribedLanguageManager is null || _languageChangedHandler is null)
        {
            return;
        }

        _subscribedLanguageManager.LanguageChanged -= _languageChangedHandler;
        _subscribedLanguageManager = null;
        _languageChangedHandler = null;
    }

    private void OnGlobalKeyDown(object? sender, KeyEventArgs e)
    {
        if (ViewModel is not null)
        {
            if (e.Key == Key.F5)
            {
                ViewModel.TestNavigatePagesCommand.Execute(TimeSpan.FromMilliseconds(300))
                         .Subscribe();
                e.Handled = true;
            }
            else if (e.Key == Key.F6)
            {
                ViewModel.StopTestNavigatePagesCommand.Execute()
                         .Subscribe();
            }
        }
    }

    private void HandleToggleNavigationCollapsedClick(object? sender, RoutedEventArgs e)
    {
        ShowCaseSideNav.IsCollapsed = !ShowCaseSideNav.IsCollapsed;
        UpdateNavigationCollapseButtonPresentation();
    }

    private void UpdateNavigationCollapseButtonPresentation()
    {
        var isCollapsed = ShowCaseSideNav.IsCollapsed;
        var resourceKind = isCollapsed
            ? CaseNavigationLangResourceKind.ExpandNavigation
            : CaseNavigationLangResourceKind.CollapseNavigation;
        var fallback = isCollapsed ? "Expand navigation" : "Collapse navigation";
        var accessibleText = GalleryLocalization.Get(resourceKind, fallback);

        _navigationCollapseButton.Icon = isCollapsed
            ? _expandNavigationIcon
            : _collapseNavigationIcon;
        AutomationProperties.SetName(_navigationCollapseButton, accessibleText);
    }

    private static PathIcon CreateNavigationIcon(AntDesignIconKind iconKind)
    {
        return (PathIcon)new AntDesignIconProvider(iconKind).ProvideValue(null!);
    }
}
