using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using BrowserMenu = AtomUI.Desktop.Controls.Menu;
using BrowserMenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace AtomUIGallery.Browser;

internal static class BrowserEntry
{
    /// <summary>
    /// Starts the browser Gallery and exercises its direction menu in the real visual tree.
    /// </summary>
    public static async Task Main(string[] args)
    {
        string result;
        try
        {
            await Program.Main(args);
            if (Application.Current?.ApplicationLifetime is not ISingleViewApplicationLifetime
                { MainView: BrowserGalleryView view })
            {
                throw new InvalidOperationException("Browser Gallery did not install its single view");
            }
            await WaitFor(() => view.IsLoaded && view.Bounds.Width > 0, "Gallery view");
            var toolbar = view.GetVisualDescendants().OfType<BrowserMenu>().First(m =>
                m.Items.Count == 1 && m.Items[0] is BrowserMenuItem { ItemCount: 3 });
            if (toolbar.PopupHostMode != AtomUI.Desktop.Controls.PopupHostMode.Overlay || toolbar.Bounds.Width <= 0)
            {
                throw new InvalidOperationException("Browser toolbar did not enable overlay popups");
            }
            var submenu = (BrowserMenuItem)toolbar.Items[0]!;
            var options = submenu.Items.OfType<BrowserMenuItem>().ToArray();
            foreach (var index in new[] { 2, 1, 0 })
            {
                submenu.IsSubMenuOpen = true;
                var option = options[index];
                await WaitFor(() => option.IsEffectivelyVisible && option.Bounds.Width > 0 &&
                    option.IsAttachedToVisualTree() && TopLevel.GetTopLevel(option) == TopLevel.GetTopLevel(view),
                    "direction menu overlay");
                option.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                await WaitFor(() => option.IsChecked && options.Count(item => item.IsChecked) == 1,
                    "exclusive direction selection");
                submenu.IsSubMenuOpen = false;
                await WaitFor(() => !submenu.IsSubMenuOpen, "direction menu close");
            }
            result = "PASS browser direction overlay RTL LTR FollowLanguage";
        }
        catch (Exception ex)
        {
            result = ex.ToString();
        }
        using var client = new HttpClient();
        await client.PostAsync("ENDPOINT", new StringContent(result));
    }

    private static async Task WaitFor(Func<bool> condition, string stage)
    {
        for (var attempt = 0; attempt < 250; ++attempt)
        {
            if (condition())
            {
                return;
            }
            await Task.Delay(40);
        }
        throw new TimeoutException(stage);
    }
}
