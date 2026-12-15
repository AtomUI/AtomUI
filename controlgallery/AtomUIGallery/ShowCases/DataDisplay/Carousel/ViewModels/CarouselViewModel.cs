using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Carousel;

/// <summary>
/// Provides page data and the selected edge for the carousel examples.
/// </summary>
public class CarouselViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Gallery route for the carousel.
    /// </summary>
    public static EntityKey ID = "Carousel";

    /// <summary>
    /// Pages in the editable collection example.
    /// </summary>
    public ObservableCollection<string> Pages { get; } = ["1", "2", "3"];

    /// <summary>
    /// Screen that owns navigation for this example.
    /// </summary>
    public IScreen HostScreen { get; }

    /// <summary>
    /// Route segment used by the Gallery router.
    /// </summary>
    public string UrlPathSegment { get; } = ID.ToString();

    private CarouselPaginationPosition _paginationPosition = CarouselPaginationPosition.Bottom;

    /// <summary>
    /// Edge selected by the position option group.
    /// </summary>
    public CarouselPaginationPosition PaginationPosition
    {
        get => _paginationPosition;
        set => this.RaiseAndSetIfChanged(ref _paginationPosition, value);
    }

    /// <summary>
    /// Creates the examples for the supplied routing screen.
    /// </summary>
    public CarouselViewModel(IScreen screen)
    {
        HostScreen = screen;
    }

}
