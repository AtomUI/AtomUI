using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Navigation;
using ReactiveUI;

namespace AtomUIGallery.Workspace.ViewModels;

public class CaseNavigationViewModel : GalleryNavigationViewModel
{
    public CaseNavigationViewModel(IScreen hostScreen)
        : base(hostScreen, GalleryKitConfigurationProvider.GetRequired())
    {
    }
}
