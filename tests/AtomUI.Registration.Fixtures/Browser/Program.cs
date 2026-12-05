using AtomUI;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using AtomUI.Registration.Fixtures;

await AppBuilder.Configure<BrowserApp>()
    .UseAtomUI(ProductApp.Configure)
    .StartBrowserAppAsync("out");

/// <summary>
/// Runs the shared registration fixture in the browser's single-view lifetime.
/// </summary>
public sealed class BrowserApp : ProductApp
{
    /// <inheritdoc />
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime single)
        {
            single.MainView = CreateContent();
            single.MainView.Loaded += (_, _) => Dispatcher.UIThread.Post(async () =>
            {
                try { await VerifyAsync(); Console.WriteLine("PRODUCT_PASS browser"); }
                catch (Exception e) { Console.WriteLine(e.ToString()); throw; }
            }, DispatcherPriority.Loaded);
        }
        base.OnFrameworkInitializationCompleted();
    }
}
