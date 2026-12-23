using AtomUI.Desktop.Controls;

namespace AtomUIGallery.ShowCases.List;

public partial class ListAdvancedShowCase : GalleryReactiveUserControl<ListViewModel>
{
    public ListAdvancedShowCase()
    {
        InitializeComponent();
    }

    private void HandleFilterListBoxSearchRequested(object? sender, SearchRequestedEventArgs e)
    {
        if (DataContext is ListViewModel viewModel)
        {
            viewModel.SearchFilterValue = e.Query.Trim();
        }
    }
}
