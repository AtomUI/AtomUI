using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Breadcrumb;

public class BreadcrumbViewModel : ReactiveObject, IRoutableViewModel, IActivatableViewModel
{
    public static EntityKey ID = "Breadcrumb";

    public IScreen HostScreen { get; }
    public ViewModelActivator Activator { get; }

    public string? UrlPathSegment => ID.ToString();

    /// <summary>
    /// The template example binds to this path as soon as its card is created.
    /// </summary>
    public List<BreadcrumbItemData> BreadcrumbItems { get; } =
    [
        new() { Content = "Location", Separator = ":" },
        new() { Content = "Application Center", NavigateContext = "#" },
        new() { Content = "Application List", NavigateContext = "#" },
        new() { Content = "An Application" }
    ];

    public BreadcrumbViewModel(IScreen screen)
    {
        Activator  = new ViewModelActivator();
        HostScreen = screen;
    }
}
