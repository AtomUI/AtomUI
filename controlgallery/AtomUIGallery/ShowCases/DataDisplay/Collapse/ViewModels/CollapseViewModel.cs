using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Collapse;

/// <summary>
/// Keeps the example data and arrow placement across deferred card creation.
/// </summary>
public class CollapseViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Navigation key for the Collapse page.
    /// </summary>
    public static EntityKey ID = "Collapse";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string UrlPathSegment { get; } = ID.ToString();

    /// <summary>
    /// The live panel source. Removing an item leaves the other panel numbers unchanged.
    /// </summary>
    public ObservableCollection<CollapseItemData> Panels { get; } = [];

    private int _panelNumber;
    private CollapseExpandIconPosition _collapseExpandIconPosition;

    /// <summary>
    /// Reading-order position selected in the arrow placement example.
    /// </summary>
    public CollapseExpandIconPosition CollapseExpandIconPosition
    {
        get => _collapseExpandIconPosition;
        set => this.RaiseAndSetIfChanged(ref _collapseExpandIconPosition, value);
    }

    /// <summary>
    /// Creates the page with two numbered panels.
    /// </summary>
    public CollapseViewModel(IScreen screen)
    {
        HostScreen = screen;
        AddPanel();
        AddPanel();
    }

    /// <summary>
    /// Appends a panel with a new number, including after the list has been cleared.
    /// </summary>
    public void AddPanel()
    {
        Panels.Add(new CollapseItemData { Header = $"#{++_panelNumber}" });
    }

    /// <summary>
    /// Maps the two placement options to the start and end of the header.
    /// </summary>
    public void HandleExpandButtonPosOptionCheckedChanged(object? sender, OptionCheckedChangedEventArgs args)
    {
        if (args.Index == 0)
        {
            CollapseExpandIconPosition = CollapseExpandIconPosition.Start;
        }
        else if (args.Index == 1)
        {
            CollapseExpandIconPosition = CollapseExpandIconPosition.End;
        }
    }
}
