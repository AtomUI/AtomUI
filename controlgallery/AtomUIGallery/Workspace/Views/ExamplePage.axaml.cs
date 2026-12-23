using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.ShowCases.Catalog;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using ReactiveUI;

namespace AtomUIGallery.Workspace.Views;

// Keep the product view as the nearest UserControl. The snippet provider uses that
// view's type together with the original panel name and declaration index.
internal sealed partial class ExamplePage : Grid
{
    public static FuncMultiValueConverter<object?, bool> HasTranslation { get; } = new(values =>
    {
        var labels = values.ToArray();
        return labels is [string name, string subtitle] && subtitle.Length > 0 &&
               !string.Equals(name.Replace(" ", ""), subtitle.Replace(" ", ""), StringComparison.OrdinalIgnoreCase);
    });

    public ExamplePage()
    {
        InitializeComponent();
        AddHandler(Button.ClickEvent, HandleRelatedClick);
    }

    public ExampleReader? Reader => Children.FirstOrDefault() switch
    {
        GalleryShowCaseHost host => host.ExamplesContent as ExampleReader,
        GalleryStickyTabsHost host => host.Content as ExampleReader,
        _ => null
    };

    public object? Heading => Children.FirstOrDefault() switch
    {
        GalleryShowCaseHost host => host.Header,
        GalleryStickyTabsHost host => host.Header,
        Grid grid => grid.Children.OfType<GalleryShowCaseHeader>().FirstOrDefault(),
        _ => null
    };

    private void HandleRelatedClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is Control { Name: "RelatedLink", DataContext: GalleryCatalogEntry entry } &&
            (DataContext as IRoutableViewModel)?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.NavigateToCommand.Execute(entry.Key).Subscribe();
        }
    }

    private void HandleJumpClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: ExampleLink link })
        {
            Reader?.GoTo(link);
            this.GetVisualDescendants().OfType<Avalonia.Controls.Button>()
                .FirstOrDefault(button => button.Name == "Directory")?.Flyout?.Hide();
        }
    }

    private void HandleCatalogClick(object? sender, RoutedEventArgs e)
    {
        if ((DataContext as IRoutableViewModel)?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.NavigateToCommand.Execute(CatalogViewModel.ID).Subscribe();
        }
    }

    private void HandleCategoryClick(object? sender, RoutedEventArgs e)
    {
        if ((DataContext as IRoutableViewModel)?.HostScreen is GalleryWorkspaceViewModel workspace)
        {
            workspace.Navigation.ReturnToCatalog(CatalogViewModel.ID);
        }
    }

    private void HandleSettingsClick(object? sender, RoutedEventArgs e)
    {
        TopLevel.GetTopLevel(this)?.GetVisualDescendants().OfType<WorkspaceAppearanceMenu>().FirstOrDefault()?.OpenSettings();
    }
}
