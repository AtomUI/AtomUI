using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Menu;

public class MenuViewModel : ReactiveObject, IRoutableViewModel, IActivatableViewModel
{
    public static EntityKey ID = "Menu";

    public IScreen HostScreen { get; }
    public ViewModelActivator Activator { get; }

    public string UrlPathSegment { get; } = ID.ToString();

    private List<IMenuItemData>? _menuItems;

    public List<IMenuItemData>? MenuItems
    {
        get => _menuItems;
        set => this.RaiseAndSetIfChanged(ref _menuItems, value);
    }

    private List<IMenuItemData>? _menuFlyoutItems;

    public List<IMenuItemData>? MenuFlyoutItems
    {
        get => _menuFlyoutItems;
        set => this.RaiseAndSetIfChanged(ref _menuFlyoutItems, value);
    }

    private List<IMenuItemData>? _contextMenuItems;

    public List<IMenuItemData>? ContextMenuItems
    {
        get => _contextMenuItems;
        set => this.RaiseAndSetIfChanged(ref _contextMenuItems, value);
    }

    private string? _menuLifecycle;

    /// <summary>
    /// The last menu event or sequence observed in the scrolling example.
    /// </summary>
    public string? MenuLifecycle
    {
        get => _menuLifecycle;
        set => this.RaiseAndSetIfChanged(ref _menuLifecycle, value);
    }

    private bool _isPopupScrollEnabled = true;

    public bool IsPopupScrollEnabled
    {
        get => _isPopupScrollEnabled;
        set => this.RaiseAndSetIfChanged(ref _isPopupScrollEnabled, value);
    }

    public MenuViewModel(IScreen screen)
    {
        HostScreen = screen;
        Activator  = new ViewModelActivator();
    }
}
