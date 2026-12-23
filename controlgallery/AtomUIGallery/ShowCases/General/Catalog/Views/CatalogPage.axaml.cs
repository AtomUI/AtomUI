using AtomUI;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Localization;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.Shell;
using AtomUI.Theme;
using AtomUIGallery.ShowCases.Overview;
using AtomUIGallery.Workspace.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TextKey = AtomUIGallery.Localization.CaseNavigationLangResourceKind;
using ActionButton = Avalonia.Controls.Button;

namespace AtomUIGallery.ShowCases.Catalog;

internal sealed record CatalogTile(GalleryCatalogEntry Entry, string Illustration, IBrush Wash, string Caption,
                                   bool IsPreviewAvailable);

/// <summary>
/// Displays featured and registered component routes with light and dark component illustrations.
/// </summary>
public partial class CatalogPage : GalleryReactiveUserControl<CatalogViewModel>, AtomUI.Controls.IMotionAwareControl
{
    /// <summary>
    /// Identifies the motion preference shared by catalog surfaces and preview actions.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        AtomUI.Controls.MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CatalogPage>();

    /// <summary>
    /// Gets or sets whether catalog cards animate when the pointer enters or leaves them.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private static readonly string[] Designs = ["AntDesign", "PrimeNG", "Shadcn"];
    private static readonly string[] Tints = ["#236AFB", "#7661EF", "#F25E48", "#DA55A2", "#0CB595", "#E99A28"];
    private readonly Dictionary<Uri, Bitmap> _images = new();
    private GalleryWorkspaceViewModel? _workspace;
    private ILanguageManager? _language;
    private IThemeManager? _theme;
    private bool _isFeatured = true;

    /// <summary>
    /// Creates a product directory without constructing the demonstration pages.
    /// </summary>
    public CatalogPage()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _workspace = ViewModel?.HostScreen as GalleryWorkspaceViewModel;
        if (_workspace is null)
        {
            return;
        }
        _theme = Application.Current?.GetThemeManager();
        if (_theme is not null)
        {
            _theme.ThemeChanged += HandleThemeChanged;
        }
        _language = Application.Current?.GetLanguageManager();
        if (_language is not null)
        {
            _language.LanguageChanged += HandleLanguageChanged;
        }
        var location = _workspace.Navigation.TakeReturnLocation(CatalogViewModel.ID);
        _isFeatured = _workspace.Navigation.CurrentCategory is null && (location?.IsFeatured ?? true);
        RefreshCards();
        if (location is not null)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (_workspace is null)
                {
                    return;
                }
                PageScroll.Offset = new Vector(0, location.Offset);
                Cards.GetVisualDescendants().OfType<ActionButton>().FirstOrDefault(control =>
                    control.Classes.Contains("destination") && control.DataContext is CatalogTile tile &&
                    tile.Entry.Key == location.Entry)?.Focus();
            }, DispatcherPriority.Loaded);
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_language is not null)
        {
            _language.LanguageChanged -= HandleLanguageChanged;
        }
        if (_theme is not null)
        {
            _theme.ThemeChanged -= HandleThemeChanged;
            _theme = null;
        }
        _workspace = null;
        _language = null;
        Cards.ItemsSource = null;
        foreach (var bitmap in _images.Values)
        {
            bitmap.Dispose();
        }
        _images.Clear();
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        RefreshCards();
    }

    private void HandleThemeChanged(object? sender, ThemeChangedEventArgs e)
    {
        // Refresh after both the theme and the workspace selection have been updated.
        Dispatcher.UIThread.Post(RefreshCards, DispatcherPriority.Loaded);
    }

    private int CurrentVariant => Array.FindIndex(Designs, name =>
        name.Equals(_workspace?.CurrentDesignLanguage?.Split('.')[0], StringComparison.OrdinalIgnoreCase));

    private static bool IsDark => Application.Current?.GetThemeManager()?.CurrentTheme?.Appearance == ThemeAppearance.Dark;

    internal GalleryPreviewImage GetImage(GalleryCatalogEntry entry, int variant, bool dark)
    {
        var name = $"{entry.Key.Value}.{Designs[variant]}.{(dark ? "dark" : "light")}.webp";
        var asset = new Uri($"avares://AtomUIGallery/Assets/Gallery/Controls/{name}");
        if (!_images.TryGetValue(asset, out var bitmap))
        {
            using var stream = AssetLoader.Open(asset);
            bitmap = new Bitmap(stream);
            _images.Add(asset, bitmap);
        }
        return new GalleryPreviewImage(bitmap, captureScale: 2);
    }

    private static CatalogTile CreateTile(GalleryCatalogEntry entry, int index, bool hasVariant, bool dark)
    {
        var caption = entry.DisplayName == entry.TechnicalName ? "" : entry.DisplayName;
        var name = $"{entry.Key.Value}.{(dark ? "dark" : "light")}.svg";
        var illustration = $"avares://AtomUIGallery/Assets/Gallery/Concepts/{name}";
        var tint = Color.Parse(Tints[(entry.FeaturedOrder ?? index) % Tints.Length]);
        var brush = new LinearGradientBrush
        {
            StartPoint = RelativePoint.TopLeft,
            EndPoint = RelativePoint.BottomRight,
            GradientStops =
            {
                new GradientStop(Color.FromArgb(dark ? (byte)20 : (byte)15, tint.R, tint.G, tint.B), 0),
                new GradientStop(Color.FromArgb(dark ? (byte)31 : (byte)23, tint.R, tint.G, tint.B), 1)
            }
        };
        return new CatalogTile(entry, illustration, brush, caption, hasVariant && entry.IsPreviewAvailable);
    }

    internal static Image CreateImage() => new() { IsHitTestVisible = false };

    private void RefreshCards()
    {
        if (_workspace is null || Application.Current?.GetLocalizer() is not { } localizer)
        {
            return;
        }
        var category = _workspace.Navigation.CurrentCategory;
        Hero.IsVisible = ScopeAction.IsVisible = category is null;
        Heading.Classes.Set("category", category is not null);
        var count = (category?.Children.Count ?? _workspace.Navigation.Catalog.Components.Count).ToString();
        HeroDescription.Text = localizer.Get(TextKey.ExploreGallery).Replace("COUNT", count);
        AllLink.Content = localizer.Get(TextKey.ViewAll).Replace("COUNT", count);
        AllLink.IsVisible = _isFeatured;
        OtherScope.Text = localizer.Get(_isFeatured ? TextKey.AllComponents : TextKey.Featured);
        SectionTitle.Text = category?.Header is IGalleryLocalizedText label ? label.Resolve()?.ToString() :
            category?.Header.ToString() ?? localizer.Get(_isFeatured ? TextKey.Featured : TextKey.AllComponents);
        SectionCount.IsVisible = !_isFeatured;
        SectionCount.Text = count;
        var indexed = _workspace.Navigation.Catalog.Components.Select((entry, index) => (entry, index));
        if (category is not null)
        {
            indexed = indexed.Where(item => item.entry.Category?.Key == category.Key);
        }
        else if (_isFeatured)
        {
            indexed = indexed.Where(item => item.entry.FeaturedOrder.HasValue).OrderBy(item => item.entry.FeaturedOrder);
        }
        var hasVariant = CurrentVariant >= 0;
        var dark = IsDark;
        Cards.ItemsSource = indexed.Select(item => CreateTile(item.entry, item.index, hasVariant, dark)).ToArray();
    }

    private void HandleScope(object? sender, RoutedEventArgs e)
    {
        _isFeatured = !_isFeatured;
        RefreshCards();
        PageScroll.Offset = default;
    }

    private void HandleStart(object? sender, RoutedEventArgs e)
    {
        _workspace?.Navigation.NavigateToCommand.Execute(OverviewViewModel.ID).Subscribe();
    }

    private void HandleThemes(object? sender, RoutedEventArgs e)
    {
        TopLevel.GetTopLevel(this)?.GetVisualDescendants().OfType<WorkspaceAppearanceMenu>().FirstOrDefault()?.OpenSettings();
    }

    private void HandleNavigate(object? sender, RoutedEventArgs e)
    {
        if (sender is ActionButton { DataContext: CatalogTile tile })
        {
            Visit(tile);
        }
    }

    internal void Visit(CatalogTile tile)
    {
        if (_workspace is { } workspace)
        {
            workspace.Navigation.OpenFromCatalog(new GalleryCatalogAnchor(CatalogViewModel.ID, tile.Entry.Key,
                workspace.Navigation.CurrentCategory?.Key, string.Empty, _isFeatured, PageScroll.Offset.Y));
        }
    }

    private void HandlePreview(object? sender, RoutedEventArgs e)
    {
        if (sender is ActionButton { DataContext: CatalogTile { IsPreviewAvailable: true } tile } && CurrentVariant >= 0)
        {
            new CatalogPreview().Show(this, tile, CurrentVariant, IsDark);
        }
    }
}
