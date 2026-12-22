using System.Reactive;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUIGallery.Workspace.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace AtomUIGallery.Workspace.Views;

/// <summary>
/// Shares appearance, language and direction commands between the desktop and browser hosts.
/// </summary>
public partial class WorkspaceAppearanceMenu : UserControl
{
    private GalleryThemeMenu? _themeMenu;
    private TopLevel? _root;
    private WorkspaceWindowViewModel? _observed;

    /// <summary>
    /// Creates a view that follows its workspace data context.
    /// </summary>
    public WorkspaceAppearanceMenu()
    {
        InitializeComponent();
        if (OperatingSystem.IsBrowser())
        {
            AppearanceMenu.PopupHostMode = PopupHostMode.Overlay;
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _root = TopLevel.GetTopLevel(this);
        if (_root is not null)
        {
            _root.SizeChanged += HandleRootSizeChanged;
            UpdateTools(_root.Bounds.Width);
        }
        AdvancedMenu.PropertyChanged += HandleAdvancedChanged;
        AddHandler(MenuItem.ClickEvent, HandleMenuItemClick);
        ConfigureThemeMenu();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_root is not null)
        {
            _root.SizeChanged -= HandleRootSizeChanged;
            _root = null;
        }
        AdvancedMenu.PropertyChanged -= HandleAdvancedChanged;
        RemoveHandler(MenuItem.ClickEvent, HandleMenuItemClick);
        ReleaseMenu();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (this.IsAttachedToVisualTree())
        {
            ConfigureThemeMenu();
        }
    }

    private void HandleRootSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        UpdateTools(e.NewSize.Width);
    }

    private void UpdateTools(double width)
    {
        DesignName.IsVisible = width >= (OperatingSystem.IsMacOS() ? 718 : 890);
        LanguageAction.IsVisible = width >= 890;
        CompactSearch.IsVisible = width < 652;
    }

    internal void OpenSettings()
    {
        if (_root is WorkspaceWindow window)
        {
            window.OpenPreferences(false);
        }
        else
        {
            OpenAdvanced();
        }
    }

    internal void OpenAdvanced()
    {
        DesignPicker.IsVisible = false;
        AdvancedMenu.IsVisible = true;
        AdvancedMenu.Focus();
        AdvancedMenu.IsSubMenuOpen = true;
    }

    private void HandleAdvancedChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == MenuItem.IsSubMenuOpenProperty && !AdvancedMenu.IsSubMenuOpen)
        {
            AdvancedMenu.IsVisible = false;
            DesignPicker.IsVisible = true;
        }
    }

    private void HandleFamily(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem { Tag: string family })
        {
            SelectFamily(family);
        }
    }

    internal void SelectFamily(string family)
    {
        if (_observed is not { } model || model.CurrentDesignLanguage?.Split('.')[0] == family)
        {
            return;
        }
        var key = model.DesignLanguages.FirstOrDefault(value => value.Split('.')[0] == family);
        if (key is not null)
        {
            model.SwitchDesignLanguageCommand.Execute(key).Subscribe();
        }
    }

    private void HandleSearch(object? sender, RoutedEventArgs args)
    {
        _root?.GetVisualDescendants().OfType<AtomUI.GalleryKit.Desktop.Shell.GalleryNavigationView>()
             .FirstOrDefault()?.FocusSearch();
    }

    private void HandleAppearanceClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is WorkspaceWindowViewModel model)
        {
            var dark = Application.Current?.GetThemeManager()?.CurrentTheme?.Appearance == ThemeAppearance.Dark;
            model.SetAppearanceModeCommand.Execute(dark ? ThemePreference.Light : ThemePreference.Dark).Subscribe();
        }
    }

    private void ReleaseMenu()
    {
        _themeMenu?.Dispose();
        _themeMenu = null;
        if (_observed is not null)
        {
            _observed.PropertyChanged -= HandleDesignChanged;
            _observed = null;
        }
    }

    private void HandleDesignChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(WorkspaceWindowViewModel.CurrentDesignLanguage))
        {
            RefreshDesignName();
        }
    }

    private void RefreshDesignName()
    {
        var family = _observed?.CurrentDesignLanguage?.Split('.')[0] ?? "AntDesign";
        AntLogo.IsVisible = AntCheck.IsVisible = family == "AntDesign";
        PrimeLogo.IsVisible = PrimeCheck.IsVisible = family == "PrimeNG";
        ShadLogo.IsVisible = ShadCheck.IsVisible = family == "Shadcn";
        DesignName.Text = family switch
        {
            "AntDesign" => "Ant Design",
            "Shadcn" => "shadcn",
            _ => family
        };
    }

    private void ConfigureThemeMenu()
    {
        ReleaseMenu();
        if (DataContext is not WorkspaceWindowViewModel viewModel)
        {
            return;
        }
        _observed = viewModel;
        _observed.PropertyChanged += HandleDesignChanged;
        RefreshDesignName();
        var themeItems = AppearanceMenu.Items
                             .OfType<MenuItem>()
                             .SelectMany(static item => item.Items.OfType<MenuItem>())
                             .Where(static item => item.Tag is WindowMenuItemKind.ThemeCatalog or
                                 WindowMenuItemKind.BrandColor or
                                 WindowMenuItemKind.NeutralColor or
                                 WindowMenuItemKind.OtherThemes)
                             .ToDictionary(static item => (WindowMenuItemKind)item.Tag!);
        if (!themeItems.TryGetValue(WindowMenuItemKind.ThemeCatalog, out var designLanguageItem) ||
            !themeItems.TryGetValue(WindowMenuItemKind.BrandColor, out var brandColorItem) ||
            !themeItems.TryGetValue(WindowMenuItemKind.NeutralColor, out var neutralColorItem) ||
            !themeItems.TryGetValue(WindowMenuItemKind.OtherThemes, out var otherThemesItem))
        {
            return;
        }

        _themeMenu = new GalleryThemeMenu(viewModel, designLanguageItem, brandColorItem, neutralColorItem, otherThemesItem);
    }

    private void HandleMenuItemClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not WorkspaceWindowViewModel viewModel)
        {
            return;
        }
        if (e.Source is MenuItem menuItem && menuItem.Tag is WindowMenuItemKind kind &&
            menuItem.ToggleType != MenuItemToggleType.None)
        {
            switch (kind)
            {
                case WindowMenuItemKind.LightMode:
                    viewModel.SetAppearanceModeCommand.Execute(ThemePreference.Light)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.DarkMode:
                    viewModel.SetAppearanceModeCommand.Execute(ThemePreference.Dark)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.FollowSystem:
                    viewModel.SetAppearanceModeCommand.Execute(ThemePreference.System)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.Compact:
                    viewModel.ToggleCompactModeCommand.Execute(menuItem.IsChecked)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.Motion:
                    if (!menuItem.IsChecked &&
                        FindSiblingMenuItem(menuItem, WindowMenuItemKind.WaveSpirit) is { } waveSpiritMenuItem)
                    {
                        waveSpiritMenuItem.IsChecked = false;
                    }
                    viewModel.ToggleMotionCommand.Execute(menuItem.IsChecked)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.WaveSpirit:
                    if (menuItem.IsChecked &&
                        FindSiblingMenuItem(menuItem, WindowMenuItemKind.Motion) is { } motionMenuItem)
                    {
                        motionMenuItem.IsChecked = true;
                    }
                    viewModel.ToggleWaveSpiritCommand.Execute(menuItem.IsChecked)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.LayoutDirectionFollowLanguage:
                    viewModel.LayoutDirectionMode = FlowDirectionMode.FollowLanguage;
                    break;
                case WindowMenuItemKind.LayoutDirectionLeftToRight:
                    viewModel.LayoutDirectionMode = FlowDirectionMode.LeftToRight;
                    break;
                case WindowMenuItemKind.LayoutDirectionRightToLeft:
                    viewModel.LayoutDirectionMode = FlowDirectionMode.RightToLeft;
                    break;
                case WindowMenuItemKind.LanguageZhCN:
                    viewModel.SwitchToZhCNCommand.Execute(Unit.Default)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.LanguageZhTW:
                    viewModel.SwitchToZhTWCommand.Execute(Unit.Default)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.LanguageEnUS:
                    viewModel.SwitchToEnUSCommand.Execute(Unit.Default)
                             .Subscribe();
                    break;
                case WindowMenuItemKind.LanguagePtBR:
                    viewModel.SwitchToPtBRCommand.Execute(Unit.Default)
                             .Subscribe();
                    break;
            }
        }
    }

    private static MenuItem? FindSiblingMenuItem(MenuItem menuItem, WindowMenuItemKind kind)
    {
        if (menuItem.Parent is not MenuItem parent)
        {
            return null;
        }

        foreach (var item in parent.Items)
        {
            if (item is MenuItem sibling &&
                sibling.Tag is WindowMenuItemKind siblingKind &&
                siblingKind == kind)
            {
                return sibling;
            }
        }

        return null;
    }
}
