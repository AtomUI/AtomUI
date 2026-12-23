using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Localization;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.Workspace.ViewModels;
using AtomUIGallery.ShowCases.Community;
using AtomUIGallery.ShowCases.Catalog;
using AtomUIGallery.ShowCases.Overview;
using Avalonia.Threading;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using DesktopMenu = AtomUI.Desktop.Controls.Menu;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace AtomUIGallery.Workspace.Views;

internal enum WindowMenuItemKind
{
    ThemeCatalog,
    BrandColor,
    NeutralColor,
    OtherThemes,
    LightMode,
    DarkMode,
    FollowSystem,
    Compact,
    Motion,
    WaveSpirit,
    LanguageZhCN,
    LanguageZhTW,
    LanguageEnUS,
    LanguagePtBR,
    LayoutDirectionFollowLanguage,
    LayoutDirectionLeftToRight,
    LayoutDirectionRightToLeft,
}

public partial class WorkspaceWindow : ReactiveWindow<WorkspaceWindowViewModel>
{
    public const string LanguageId = nameof(WorkspaceWindow);
    private const string TitleBarMenuResourceKey = "WorkspaceTitleBarMenu";
    private GalleryShellView? _shellView;
    private GalleryNavigationView? _navigation;
    private GalleryWindowTitleBar? _galleryTitleBar;
    private string? _compactTitle;
    private bool _closed;
    private ILanguageManager? _languages;

    public WorkspaceWindow()
    {
        // The splash is shown before the kernel is committed; when the main window appears the kernel is ready,
        // so the window builds the full shell directly and has no loading placeholder.
        ViewModel = new WorkspaceWindowViewModel();
        InitializeComponent();
        BuildContent();
    }

    private void BuildContent()
    {
        if (ViewModel is null || _shellView is not null)
        {
            return;
        }
        var showCaseNavigation = new GalleryNavigationView(
            GalleryKitConfigurationProvider.GetRequired(), ViewModel.CaseNavigation)
        {
            Name   = "ShowCaseNavigation",
            Footer = Resources["GalleryRepositoryFooter"]
        };
        _navigation = showCaseNavigation;
        _shellView = new GalleryShellView(
            GalleryKitConfigurationProvider.GetRequired(),
            showCaseNavigation,
            ViewModel.Router);
        if (_galleryTitleBar is not null)
        {
            _galleryTitleBar.NavigationToggle = _shellView.NavigationToggle;
        }
        ShellHost.Children.Add(_shellView);
        ViewModel.CaseNavigation.PropertyChanged += HandleRouteChanged;
        UpdateWindowTitle();
    }

    private void HandleRouteChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ViewModel.CaseNavigation.CurrentRoute) or nameof(ViewModel.CaseNavigation.CurrentCategory))
        {
            UpdateWindowTitle();
        }
    }

    private void UpdateWindowTitle()
    {
        var configuration = GalleryKitConfigurationProvider.GetRequired();
        var appName       = configuration.Branding.AppName;
        var page          = ViewModel?.CaseNavigation.CurrentRoute is { } key
            ? configuration.Catalog.Find(key)
            : null;
        var group = ViewModel?.CaseNavigation.CurrentCategory?.Header;
        var name = group is IGalleryLocalizedText label ? label.Resolve()?.ToString() :
            group?.ToString() ?? (page?.Category is null ? page?.DisplayName : page.TechnicalName);
        _compactTitle = string.IsNullOrWhiteSpace(name) || (group is null && page?.Key == CatalogViewModel.ID)
            ? null
            : name;
        Title = _compactTitle is null ? appName : $"{_compactTitle} — {appName}";
        if (_galleryTitleBar is not null)
        {
            _galleryTitleBar.CompactTitle = _compactTitle;
        }
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs args)
    {
        UpdateWindowTitle();
        UpdateMenuLabels();
    }

    private void HandleAbout(object? sender, RoutedEventArgs e)
    {
        ViewModel?.CaseNavigation.NavigateToCommand.Execute(CommunityViewModel.ID).Subscribe();
    }

    private void HandleOverview(object? sender, RoutedEventArgs e)
    {
        ViewModel?.CaseNavigation.NavigateToCommand.Execute(OverviewViewModel.ID).Subscribe();
    }

    private void HandleOpenSettings(object? sender, RoutedEventArgs e)
    {
        Dispatcher.UIThread.Post(() => WindowTools.OpenSettings());
    }

    private void HandleSearch(object? sender, RoutedEventArgs e)
    {
        Dispatcher.UIThread.Post(() => _navigation?.FocusSearch());
    }

    private void HandleInterfaceLanguage(object? sender, RoutedEventArgs e)
    {
        _languages?.ChangeLanguage(_languages.Current.CurrentLanguage == LanguageTags.EnUS
            ? LanguageTags.ZhCN : LanguageTags.EnUS);
    }

    private void HandleDirection(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not null)
        {
            ViewModel.LayoutDirectionMode = FlowDirection == Avalonia.Media.FlowDirection.LeftToRight
                ? FlowDirectionMode.RightToLeft : FlowDirectionMode.LeftToRight;
            UpdateMenuLabels();
        }
    }

    private void UpdateMenuLabels()
    {
        if (_galleryTitleBar?.Menu is not DesktopMenu menu ||
            menu.Items.OfType<MenuItem>().FirstOrDefault() is not { } root)
        {
            return;
        }
        foreach (var grid in root.Items.OfType<MenuItem>().Select(item => item.Header).OfType<Grid>())
        {
            foreach (var text in grid.GetLogicalDescendants().OfType<Avalonia.Controls.TextBlock>())
            {
                switch (text.Name)
                {
                    case "MenuShortcut":
                        text.Text = OperatingSystem.IsMacOS() ? "⌘ K" : "Ctrl K";
                        break;
                    case "MenuLanguage":
                        var tag = _languages?.Current.CurrentLanguage;
                        text.Text = tag == LanguageTags.ZhCN ? "简体中文" : tag == LanguageTags.ZhTW ? "繁體中文" :
                            tag == LanguageTags.PtBR ? "Português" : "English";
                        break;
                    case "MenuDirection":
                        text.Text = ViewModel?.IsLayoutDirectionRightToLeft == true ? "RTL" : "LTR";
                        break;
                }
            }
        }
    }

    protected override WindowTitleBar? NotifyCreateTitleBar(WindowTitleBar? oldTitleBar)
    {
        return new GalleryWindowTitleBar
        {
            Name = "PART_TitleBar"
        };
    }

    protected override void NotifyConfigureTitleBar(WindowTitleBar titleBar)
    {
        base.NotifyConfigureTitleBar(titleBar);
        if (titleBar is GalleryWindowTitleBar galleryTitleBar &&
            Resources.TryGetValue(TitleBarMenuResourceKey, out var titleBarMenu))
        {
            _galleryTitleBar = galleryTitleBar;
            galleryTitleBar.CompactTitle = _compactTitle;
            galleryTitleBar.NavigationToggle = _shellView?.NavigationToggle;
            galleryTitleBar.Menu = titleBarMenu as Control;
            UpdateMenuLabels();
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _languages = GalleryLocalization.GetLanguageManager();
        if (_languages is not null)
        {
            _languages.LanguageChanged += HandleLanguageChanged;
        }
        UpdateWindowTitle();
        UpdateMenuLabels();
    }

    protected override void OnClosed(EventArgs e)
    {
        ReleaseWorkspace();
        base.OnClosed(e);
    }

    private void ReleaseWorkspace()
    {
        if (_closed)
        {
            return;
        }
        _closed = true;
        if (_languages is not null)
        {
            _languages.LanguageChanged -= HandleLanguageChanged;
            _languages = null;
        }
        if (ViewModel is not null)
        {
            ViewModel.CaseNavigation.PropertyChanged -= HandleRouteChanged;
        }
        if (_galleryTitleBar is not null)
        {
            _galleryTitleBar.NavigationToggle = null;
            _galleryTitleBar = null;
        }
        _shellView?.Dispose();
        _shellView = null;
        _navigation = null;
        ViewModel?.Dispose();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseWorkspace();
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleWindowOptions(object? sender, RoutedEventArgs e)
    {
        Dispatcher.UIThread.Post(() => OpenPreferences(true));
    }

    internal void OpenPreferences(bool windowOptions)
    {
        if (ViewModel is not null && !_closed)
        {
            WorkspacePreferences.Show(this, WindowTools, ViewModel, windowOptions);
        }
    }
}
