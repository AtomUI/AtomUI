using System.Collections.ObjectModel;
using System.Reactive;
using AtomUI;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Segmented;

/// <summary>
/// Supplies the Gallery route and the intervals for the dynamic options example.
/// </summary>
public class SegmentedViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Navigation key for the Segmented showcase.
    /// </summary>
    public static EntityKey ID = "Segmented";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    /// <summary>
    /// Intervals displayed by the data-bound group, in selection order.
    /// </summary>
    public ObservableCollection<string> DynamicOptions { get; } = new()
    {
        "Daily",
        "Weekly",
        "Monthly"
    };

    private bool _isDynamicOptionsLoaded;

    /// <summary>
    /// Whether the quarterly and yearly intervals have already been appended.
    /// </summary>
    public bool IsDynamicOptionsLoaded
    {
        get => _isDynamicOptionsLoaded;
        private set => this.RaiseAndSetIfChanged(ref _isDynamicOptionsLoaded, value);
    }

    /// <summary>
    /// Appends the two additional intervals once without replacing the collection.
    /// </summary>
    public ReactiveCommand<Unit, Unit> LoadMoreOptionsCommand { get; }

    /// <summary>
    /// Creates the showcase model for the supplied navigation host.
    /// </summary>
    public SegmentedViewModel(IScreen screen)
    {
        HostScreen = screen;
        LoadMoreOptionsCommand = ReactiveCommand.Create(LoadMoreOptions);
    }

    private void LoadMoreOptions()
    {
        if (IsDynamicOptionsLoaded)
        {
            return;
        }

        DynamicOptions.Add("Quarterly");
        DynamicOptions.Add("Yearly");
        IsDynamicOptionsLoaded = true;
    }
}
