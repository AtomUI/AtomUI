using Avalonia.Controls;
using Avalonia.Interactivity;

using AtomUIWindow = AtomUI.Desktop.Controls.Window;
using AvaloniaWindow = Avalonia.Controls.Window;

namespace AtomUIGallery.ShowCases.Window;

public partial class WindowShowCase : GalleryReactiveUserControl<WindowViewModel>
{
    public const string LanguageId = nameof(WindowShowCase);

    // The desktop lifetime keeps visible windows alive. A Closed handler capturing this page
    // would keep the entire showcase alive after navigation.
    private readonly Dictionary<Type, WeakReference<AtomUIWindow>> _openDemoWindows = new();

    public WindowShowCase()
    {
        InitializeComponent();
    }

    private void ShowDemoWindow<TDemoWindow>(Func<TDemoWindow> factory)
        where TDemoWindow : AtomUIWindow
    {
        ShowDemoWindow(factory, TopLevel.GetTopLevel(this) as AvaloniaWindow);
    }

    private void ShowDemoWindow<TDemoWindow>(Func<TDemoWindow> factory, AvaloniaWindow? owner)
        where TDemoWindow : AtomUIWindow
    {
        if (_openDemoWindows.TryGetValue(typeof(TDemoWindow), out var reference) &&
            reference.TryGetTarget(out var opened) && opened.IsVisible)
        {
            opened.Activate();
            return;
        }

        var window = factory();
        _openDemoWindows[typeof(TDemoWindow)] = new WeakReference<AtomUIWindow>(window);
        if (owner is not null)
        {
            window.Show(owner);
        }
        else
        {
            window.Show();
        }
    }

    private void HandleBasicWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new BasicDemoWindow());
    }

    private void HandleTitleAlignmentWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new TitleAlignmentDemoWindow());
    }

    private void HandleIsTitleVisibleWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new IsTitleVisibleDemoWindow());
    }

    private void HandleLogoVisibilityWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new LogoVisibilityDemoWindow());
    }

    private void HandleAddOnWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new AddOnDemoWindow());
    }

    private void HandleCaptionButtonsWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new CaptionButtonsDemoWindow());
    }

    private void HandleFullScreenTitleBarWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        // macOS does not take an owned window into native full screen, so this demo has no owner.
        ShowDemoWindow(() => new FullScreenTitleBarDemoWindow(), owner: null);
    }

    private void HandleTitleBarlessWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new TitleBarlessDemoWindow());
    }

    private void HandleFrameLayerWindowButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new FrameLayerDemoWindow());
    }

    private void HandlePlaygroundButtonClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowDemoWindow(() => new WindowPlayground());
    }
}
