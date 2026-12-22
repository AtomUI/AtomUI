using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUIGallery.Workspace.ViewModels;
using AtomUIGallery.Workspace.Views;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUIGallery.Browser;

internal sealed class BrowserGalleryView : GalleryBrowserShellView
{
    private static readonly FontFamily s_appFontFamily =
        FontFamily.Parse($"{AlibabaSansFontConstants.FontFamily}, {AlibabaPuHuiTiFontConstants.FontFamily}, $Default");

    public BrowserGalleryView()
        : base(GalleryKitConfigurationProvider.GetRequired(),
               _ => new WorkspaceWindowViewModel(),
               CreateNavigationView,
               CreateSettingsMenu)
    {
        FontFamily = s_appFontFamily;
    }

    private static Control CreateSettingsMenu(GalleryWorkspaceViewModel viewModel)
    {
        return new WorkspaceAppearanceMenu { DataContext = viewModel };
    }

    private static Control CreateNavigationView(GalleryWorkspaceViewModel workspaceViewModel)
    {
        var viewModel = (WorkspaceWindowViewModel)workspaceViewModel;
        return new GalleryNavigationView(GalleryKitConfigurationProvider.GetRequired(), viewModel.CaseNavigation)
        {
            Name = "ShowCaseNavigation"
        };
    }
}
