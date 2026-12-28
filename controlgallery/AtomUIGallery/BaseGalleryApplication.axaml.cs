using System.Reactive.Linq;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using AtomUIGallery.Workspace.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUIGallery;

public abstract partial class BaseGalleryApplication : Application
{
    public BaseGalleryApplication()
    {
        Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        BindGalleryAccent();
    }

    private void BindGalleryAccent()
    {
        // A ControlTheme cannot fit one accent across the page, preferences and navigation together.
        // The application owns the brush and its resource subscriptions for its whole lifetime.
        var accent = new SolidColorBrush();
        Resources["GuideAccent"] = accent;

        IObservable<Color> Observe(object key) =>
            this.GetResourceObservable(key)
                .Where(static value => value is ISolidColorBrush)
                .Select(static value => ((ISolidColorBrush)value!).Color)
                .DistinctUntilChanged();

        accent.Bind(SolidColorBrush.ColorProperty, Observable.CombineLatest(
            Observe(SharedTokenKey.ColorPrimary),
            Observe(SharedTokenKey.ColorPrimaryBg),
            Observe("GuidePaper"),
            Observe("CatalogPanel"),
            Observe("CatalogSelectedView"),
            // The two panel fills span the page luminance in both appearances. A selection tint can be translucent.
            static (primary, tint, paper, panel, selected) => SurfaceSolvers.For(SurfaceUsage.LabelOnFill)
                .OnFixedFills(primary, panel, selected, tint, backdrop: paper)));
    }

    protected WorkspaceWindow CreateWorkspaceWindow()
    {
        return new WorkspaceWindow();
    }
}
