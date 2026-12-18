using System.Collections.ObjectModel;
using AtomUI;
using AtomUI.Controls;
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
    public ObservableCollection<ServerSpecification> Specifications { get; } =
    [
        new("CPU", "8 vCPU"),
        new("RAM", "32 GiB"),
        new("SSD", "512 GiB")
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

/// <summary>
/// One server specification supplied by the application, independent of the control library.
/// </summary>
/// <param name="Name">
/// Name of the resource.
/// </param>
/// <param name="Value">
/// Capacity shown for the resource.
/// </param>
public sealed record ServerSpecification(string Name, string Value);
