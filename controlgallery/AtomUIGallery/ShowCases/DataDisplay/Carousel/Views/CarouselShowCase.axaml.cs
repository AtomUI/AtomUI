using AtomUI.Controls;
using Avalonia.Interactivity;
using AtomUI.Desktop.Controls;

namespace AtomUIGallery.ShowCases.Carousel;

/// <summary>
/// Shows carousel navigation, playback and styling examples.
/// </summary>
public partial class CarouselShowCase : GalleryReactiveUserControl<CarouselViewModel>
{
    /// <summary>
    /// Catalog identifier for this showcase.
    /// </summary>
    public const string LanguageId = nameof(CarouselShowCase);

    /// <summary>
    /// Creates the carousel examples and semantic preview.
    /// </summary>
    public CarouselShowCase()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Applies the selected edge to the position example.
    /// </summary>
    public void HandlePositionOptionChanged(object? sender, OptionCheckedChangedEventArgs args)
    {
        if (DataContext is CarouselViewModel viewModel && args.Index is >= 0 and <= 3)
        {
            viewModel.PaginationPosition = (CarouselPaginationPosition)args.Index;
        }
    }

    /// <summary>
    /// Appends a numbered page to the bound collection.
    /// </summary>
    public void AddPage(object? sender, RoutedEventArgs args)
    {
        if (DataContext is CarouselViewModel viewModel)
        {
            viewModel.Pages.Add((viewModel.Pages.Count + 1).ToString());
        }
    }

    /// <summary>
    /// Removes the last page when the collection is not empty.
    /// </summary>
    public void RemovePage(object? sender, RoutedEventArgs args)
    {
        if (DataContext is CarouselViewModel viewModel && viewModel.Pages.Count > 0)
        {
            viewModel.Pages.RemoveAt(viewModel.Pages.Count - 1);
        }
    }
}
