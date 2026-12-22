using AtomUI.GalleryKit.Desktop.Shell;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia.Controls;
using AtomUIGallery.ShowCases.Overview;
using Avalonia.Interactivity;
using System.Reactive.Disposables;
using AtomUI;
using AtomUI.Theme;
using Avalonia;

namespace AtomUIGallery.ShowCases.Community;

public partial class CommunityPage : GalleryReactiveUserControl<CommunityViewModel>
{
    public const string LanguageId = nameof(CommunityPage);

    /// <summary>
    /// Identifies the <see cref="IsDarkThemeMode" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDarkThemeModeProperty =
        AvaloniaProperty.Register<CommunityPage, bool>(nameof(IsDarkThemeMode));

    public bool IsDarkThemeMode
    {
        get => GetValue(IsDarkThemeModeProperty);
        set => SetValue(IsDarkThemeModeProperty, value);
    }

    public CommunityPage()
    {
        this.WhenActivated(disposables =>
        {
            var themeManager = Application.Current?.GetThemeManager();
            if (themeManager != null)
            {
                SyncThemeMode(themeManager.CurrentTheme);
                EventHandler<ThemeChangedEventArgs> handler = (_, args) => SyncThemeMode(args.State);
                themeManager.ThemeChanged += handler;
                disposables.Add(Disposable.Create(() => themeManager.ThemeChanged -= handler));
            }
        });
        InitializeComponent();
    }

    private void HandleChannelZoom(object? sender, ShowCaseZoomRequestedEventArgs e)
    {
        if (e.Item is GalleryResourcePreview { Content: Border { Child: Image { Source: { } source } } })
        {
            e.Handled = true;
            new ChannelPreview().Show(this, source, e.Title, e.Description);
        }
    }

    private void HandleInstallationClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.NavigateToCommand.Execute(OverviewViewModel.ID).Subscribe();
        }
    }

    private void SyncThemeMode(ThemeState? state)
    {
        SetCurrentValue(IsDarkThemeModeProperty, state?.Appearance == ThemeAppearance.Dark);
    }
}
