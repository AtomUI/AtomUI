using System.Reactive;
using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Collections;
using Avalonia.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.TabControl;

public class TabControlViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "TabControl";

    public IScreen HostScreen { get; }

    public string UrlPathSegment { get; } = ID.ToString();

    private Dock _positionTabControlPlacement = Dock.Top;

    public Dock PositionTabControlPlacement
    {
        get => _positionTabControlPlacement;
        set => this.RaiseAndSetIfChanged(ref _positionTabControlPlacement, value);
    }

    private Dock _positionCardTabControlPlacement = Dock.Top;

    public Dock PositionCardTabControlPlacement
    {
        get => _positionCardTabControlPlacement;
        set => this.RaiseAndSetIfChanged(ref _positionCardTabControlPlacement, value);
    }

    private Dock _reorderTabControlPlacement = Dock.Top;

    public Dock ReorderTabControlPlacement
    {
        get => _reorderTabControlPlacement;
        set => this.RaiseAndSetIfChanged(ref _reorderTabControlPlacement, value);
    }

    private SizeType _sizeTypeControl = SizeType.Middle;

    public SizeType SizeTypeTabControl
    {
        get => _sizeTypeControl;
        set => this.RaiseAndSetIfChanged(ref _sizeTypeControl, value);
    }

    public AvaloniaList<TabItemData> TabItemDataSource { get; set; } = new();

    public AvaloniaList<MyTabItemData> OverflowTabItems { get; } = [];

    /// <summary>
    /// Documents in the menu example. The first tab stays open after a batch close.
    /// </summary>
    public AvaloniaList<TabItemData> MenuDocuments { get; } =
    [
        new() { Header = "README.md", IsClosable = false },
        new() { Header = "App.axaml" },
        new() { Header = "Program.cs" }
    ];

    /// <summary>
    /// Inserts a copy beside the tab that requested the menu, even when another tab is selected.
    /// </summary>
    public ReactiveCommand<TabItemData, Unit> DuplicateTabCommand { get; }

    private int _copyNumber;

    public TabControlViewModel(IScreen screen)
    {
        HostScreen = screen;
        DuplicateTabCommand = ReactiveCommand.Create<TabItemData>(document =>
        {
            var index = MenuDocuments.IndexOf(document);
            if (index >= 0)
            {
                MenuDocuments.Insert(index + 1, new TabItemData { Header = $"{document.Header} ({++_copyNumber})" });
            }
        });
        for (var index = 0; index < 30; index++)
        {
            OverflowTabItems.Add(new MyTabItemData
            {
                Header = $"Tab-{index}",
                Content = $"Content of tab {index}",
                IsEnabled = index != 28
            });
        }
    }

    /// <summary>
    /// Sets the edge used by the tab placement example.
    /// </summary>
    public void HandlePlacementOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        PositionTabControlPlacement = args.Index switch
        {
            0 => Dock.Top,
            1 => Dock.Bottom,
            2 => Dock.Left,
            _ => Dock.Right
        };
    }

    /// <summary>
    /// Sets the edge used by the card tab example.
    /// </summary>
    public void HandleCardPlacementOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        PositionCardTabControlPlacement = args.Index switch
        {
            0 => Dock.Top,
            1 => Dock.Bottom,
            2 => Dock.Left,
            _ => Dock.Right
        };
    }

    /// <summary>
    /// Moves the reorderable tabs to the selected edge.
    /// </summary>
    public void HandleReorderPlacementOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        ReorderTabControlPlacement = args.Index switch
        {
            0 => Dock.Top,
            1 => Dock.Bottom,
            2 => Dock.Left,
            _ => Dock.Right
        };
    }

    /// <summary>
    /// Updates the host size for the tab size example.
    /// </summary>
    public void HandleSizeTypeOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        SizeTypeTabControl = args.Index switch
        {
            0 => SizeType.Small,
            1 => SizeType.Middle,
            _ => SizeType.Large
        };
    }

}
