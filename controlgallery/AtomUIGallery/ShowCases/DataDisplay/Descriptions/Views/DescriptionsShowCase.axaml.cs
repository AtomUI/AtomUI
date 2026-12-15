using AtomUI;
using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;

namespace AtomUIGallery.ShowCases.Descriptions;

/// <summary>
/// Demonstrates responsive description lists and changes to a bound collection.
/// </summary>
public partial class DescriptionsShowCase : GalleryReactiveUserControl<DescriptionsViewModel>
{
    /// <summary>
    /// Identifies the language catalog for this page.
    /// </summary>
    public const string LanguageId = nameof(DescriptionsShowCase);

    /// <summary>
    /// Creates the examples and initializes the size selection on activation.
    /// </summary>
    public DescriptionsShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            if (DataContext is DescriptionsViewModel viewModel)
            {
                viewModel.DescriptionsSizeType = SizeType.Large;
            }
        });
    }

    private void MoveFirst(object? sender, RoutedEventArgs e)
    {
        if (DataContext is DescriptionsViewModel model && model.Specifications.Count > 1)
        {
            model.Specifications.Move(0, model.Specifications.Count - 1);
        }
    }

    private void ToggleStorage(object? sender, RoutedEventArgs e)
    {
        if (DataContext is DescriptionsViewModel model)
        {
            var specs = model.Specifications;
            var drive = specs.FirstOrDefault(item => item.Label == "SSD");
            if (drive is null)
            {
                specs.Add(new DescriptionItem { Label = "SSD", Content = "512 GiB" });
            }
            else
            {
                specs.Remove(drive);
            }
        }
    }

    private void SizeTypeCheckChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is AtomUIRadioButton { IsChecked: true, Tag: SizeType sizeType })
        {
            if (DataContext is DescriptionsViewModel viewModel)
            {
                viewModel.DescriptionsSizeType = sizeType;
            }
        }
    }
}
