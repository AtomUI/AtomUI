using System.Collections.ObjectModel;
using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Descriptions;

/// <summary>
/// Holds the selected size and the editable server specifications for the Descriptions page.
/// </summary>
public class DescriptionsViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route key for the Descriptions page.
    /// </summary>
    public static EntityKey ID = "Descriptions";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    /// <summary>
    /// Server specifications displayed by the live collection example.
    /// </summary>
    public ObservableCollection<DescriptionItem> Specifications { get; } =
    [
        new() { Label = "CPU", Content = "8 vCPU" },
        new() { Label = "RAM", Content = "32 GiB" },
        new() { Label = "SSD", Content = "512 GiB" }
    ];

    private SizeType _descriptionsSizeType;

    /// <summary>
    /// Size shared by the size selector examples and the responsive layout.
    /// </summary>
    public SizeType DescriptionsSizeType
    {
        get => _descriptionsSizeType;
        set => this.RaiseAndSetIfChanged(ref _descriptionsSizeType, value);
    }

    /// <summary>
    /// Creates the page state for the specified navigation host.
    /// </summary>
    public DescriptionsViewModel(IScreen screen)
    {
        HostScreen = screen;
    }
}
