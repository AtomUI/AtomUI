using AtomUI.Controls;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Collapse;

/// <summary>
/// Demonstrates panel selection, appearance and independent header actions.
/// </summary>
public partial class CollapseShowCase : GalleryReactiveUserControl<CollapseViewModel>
{
    /// <summary>
    /// Catalog identifier used for the localized examples.
    /// </summary>
    public const string LanguageId = nameof(CollapseShowCase);

    public CollapseShowCase()
    {
        InitializeComponent();
    }

    private void HandleAddPanel(object? sender, RoutedEventArgs e)
    {
        (DataContext as CollapseViewModel)?.AddPanel();
    }

    private void HandleRemovePanel(object? sender, RoutedEventArgs e)
    {
        if (DataContext is CollapseViewModel { Panels.Count: > 0 } viewModel)
        {
            viewModel.Panels.RemoveAt(0);
        }
    }

    private void HandleExpandButtonPosOptionCheckedChanged(object? sender, OptionCheckedChangedEventArgs args)
    {
        if (DataContext is CollapseViewModel viewModel)
        {
            viewModel.HandleExpandButtonPosOptionCheckedChanged(sender, args);
        }
    }
}
