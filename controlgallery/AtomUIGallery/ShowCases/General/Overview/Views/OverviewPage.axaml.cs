using System.Reactive.Linq;
using AtomUI.Controls;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.ShowCases.Button;
using AtomUIGallery.ShowCases.Catalog;
using AtomUIGallery.ShowCases.Community;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Overview;

public partial class OverviewPage : GalleryReactiveUserControl<OverviewViewModel>
{
    public const string LanguageId = nameof(OverviewPage);

    public OverviewPage()
    {
        InitializeComponent();
    }

    private void HandleCatalogClick(object? sender, RoutedEventArgs e)
    {
        OpenPage(CatalogViewModel.ID);
    }

    private void HandleSampleClick(object? sender, RoutedEventArgs e)
    {
        OpenPage(ButtonViewModel.ID);
    }

    private void HandleCommunityClick(object? sender, RoutedEventArgs e)
    {
        OpenPage(CommunityViewModel.ID);
    }

    private void OpenPage(EntityKey route)
    {
        if (ViewModel?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.NavigateToCommand.Execute(route).Subscribe();
        }
    }
}
