using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Shell;

namespace AtomUIGallery.Workspace.ViewModels;

public class WorkspaceWindowViewModel : GalleryWorkspaceViewModel
{
    internal int? GuideLanguageIndex { get; set; }

    public CaseNavigationViewModel CaseNavigation => (CaseNavigationViewModel)Navigation;

    public WorkspaceWindowViewModel()
        : base(GalleryKitConfigurationProvider.GetRequired(), screen => new CaseNavigationViewModel(screen))
    {
    }
}
