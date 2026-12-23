using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.ShowCases.Catalog;
using AtomUIGallery.Workspace.Views;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUIGallery.ShowCases.Button;

public partial class ButtonShowCase : GalleryReactiveUserControl<ButtonViewModel>
{
    public const string LanguageId = nameof(ButtonShowCase);

    public ButtonShowCase()
    {
        InitializeComponent();
        var catalog = GalleryKitConfigurationProvider.Current?.Catalog;
        if (catalog?.Find(ButtonViewModel.ID)?.Category is { } category)
        {
            RelatedLinks.ItemsSource = catalog.Components
                .Where(entry => entry.Category == category && entry.Key != ButtonViewModel.ID)
                .Take(4).ToArray();
        }
        Related.IsVisible = RelatedLinks.ItemCount > 0;
    }

    private void HandleRelatedClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: GalleryCatalogEntry entry } &&
            ViewModel?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.NavigateToCommand.Execute(entry.Key).Subscribe();
        }
    }

    private void HandleJumpClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: ExampleLink link })
        {
            Reader.GoTo(link);
            PageHost.GetVisualDescendants().OfType<Avalonia.Controls.Button>()
                .FirstOrDefault(button => button.Name == "Directory")?.Flyout?.Hide();
        }
    }

    private void HandleCatalogClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.NavigateToCommand.Execute(CatalogViewModel.ID).Subscribe();
        }
    }

    private void HandleCategoryClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.ReturnToCatalog(CatalogViewModel.ID);
        }
    }

    private void HandleSettingsClick(object? sender, RoutedEventArgs e)
    {
        TopLevel.GetTopLevel(this)?.GetVisualDescendants().OfType<WorkspaceAppearanceMenu>().FirstOrDefault()?.OpenSettings();
    }

    /// <summary>
    /// Applies the checked size to the example buttons.
    /// </summary>
    public void HandleButtonSizeTypeOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        if (ViewModel is { } viewModel)
        {
            var sizeType = args.Index switch
            {
                0 => CustomizableSizeType.Large,
                1 => CustomizableSizeType.Middle,
                2 => CustomizableSizeType.Small,
                3 => CustomizableSizeType.Custom,
                _ => viewModel.ButtonSizeType
            };
            viewModel.ButtonSizeType = sizeType;
        }
    }

    /// <summary>
    /// Applies the checked icon position to the example buttons.
    /// </summary>
    public void HandleButtonIconPlacementOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        if (ViewModel is { } viewModel)
        {
            var iconPlacement = args.Index switch
            {
                0 => ButtonIconPlacement.Start,
                1 => ButtonIconPlacement.End,
                _ => viewModel.ButtonIconPlacement
            };
            viewModel.ButtonIconPlacement = iconPlacement;
        }
    }

    public void HandleLoadingBtnClick(object? sender, RoutedEventArgs args)
    {
        if (sender is AtomUIButton button)
        {
            button.IsLoading = true;
            Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
                button.IsLoading = false;
            });
        }
    }
}
