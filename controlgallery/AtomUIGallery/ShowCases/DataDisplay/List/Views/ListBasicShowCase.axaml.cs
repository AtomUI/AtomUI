using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using IListItemData = AtomUI.Controls.Data.IListItemData;

namespace AtomUIGallery.ShowCases.List;

public partial class ListBasicShowCase : GalleryReactiveUserControl<ListViewModel>
{
    public ListBasicShowCase()
    {
        InitializeComponent();
    }

    private void HandleSelectionModeOptionChecked(object? sender, OptionCheckedEventArgs e)
    {
        if (DataContext is ListViewModel viewModel &&
            e.Option.IsChecked == true &&
            e.Option.Tag is SelectionMode selectionMode)
        {
            viewModel.SelectionMode = selectionMode;
        }
    }

    private void HandleAddEmptyItemClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not ListViewModel viewModel)
        {
            return;
        }

        var items = viewModel.EmptyDemoItems != null
            ? new List<IListItemData>(viewModel.EmptyDemoItems)
            : new List<IListItemData>();

        items.Add(ListShowCase.CreateDynamicItem());
        viewModel.EmptyDemoItems = items;
    }

    private void HandleRemoveEmptyItemClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not ListViewModel viewModel)
        {
            return;
        }

        if (viewModel.EmptyDemoItems is null || viewModel.EmptyDemoItems.Count <= 1)
        {
            viewModel.EmptyDemoItems = [];
            return;
        }

        var items = new List<IListItemData>(viewModel.EmptyDemoItems);
        items.RemoveAt(items.Count - 1);
        viewModel.EmptyDemoItems = items;
    }
}
