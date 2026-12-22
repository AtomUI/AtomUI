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

internal sealed record CatalogTile(GalleryCatalogEntry Entry, Control Preview, IBrush Wash, string Caption);

/// <summary>
/// Displays featured and registered component routes with independent, passive preview images.
/// </summary>
public partial class CatalogPage : GalleryReactiveUserControl<CatalogViewModel>
{
    private static readonly string[] Designs = ["AntDesign", "PrimeNG", "Shadcn"];
    private static readonly string[] Tints = ["#236AFB", "#7661EF", "#F25E48", "#DA55A2", "#0CB595", "#E99A28"];
    private readonly Dictionary<string, Bitmap> _images = new();
    private GalleryWorkspaceViewModel? _workspace;
    private ILanguageManager? _language;
    private IThemeManager? _theme;
    private bool _isFeatured = true;
    private bool _isList;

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
        _isList = location?.IsList ?? false;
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

    internal GalleryPreviewImage GetImage(string name, int variant, bool dark)
    {
        var asset = $"{name}.{Designs[variant]}.{(dark ? "dark" : "light")}.webp";
        if (!_images.TryGetValue(asset, out var bitmap))
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AtomUIGallery/Assets/Gallery/Controls/{asset}"));
            bitmap = new Bitmap(stream);
            _images.Add(asset, bitmap);
        }
        return new GalleryPreviewImage(bitmap, captureScale: 2);
    }

    private CatalogTile CreateTile(GalleryCatalogEntry entry, int index)
    {
        var name = entry.TechnicalName;
        if (entry.CreatePreview() is not Avalonia.Controls.Image preview || CurrentVariant < 0)
        {
            return new CatalogTile(entry, GalleryGlyph.Create(PlaceholderIcon(name))(),
                                   (IBrush)this.FindResource("CatalogPanel")!, entry.DisplayName == name ? "" : entry.DisplayName);
        }
        preview.Source = GetImage(name, CurrentVariant, IsDark);
        var tint = Color.Parse(Tints[(entry.FeaturedOrder ?? index) % Tints.Length]);
        var brush = new LinearGradientBrush
        {
            StartPoint = RelativePoint.TopLeft,
            EndPoint = RelativePoint.BottomRight,
            GradientStops =
            {
                new GradientStop(Color.FromArgb(IsDark ? (byte)20 : (byte)15, tint.R, tint.G, tint.B), 0),
                new GradientStop(Color.FromArgb(IsDark ? (byte)31 : (byte)23, tint.R, tint.G, tint.B), 1)
            }
        };
        return new CatalogTile(entry, preview, brush, entry.DisplayName == name ? "" : entry.DisplayName);
    }

    internal static Control CreateImage() => new Avalonia.Controls.Image { IsHitTestVisible = false };

    private static string PlaceholderIcon(string name) => name switch
    {
        "Palette" => "palette",
        "Icons" => "shapes",
        "FloatButton" => "circle-plus",
        "Separator" => "separator-horizontal",
        "TextBlock" => "type",
        "CustomizeTheme" => "swatch-book",
        "Window" => "app-window",
        "AdaptiveLayout" => "panels-top-left",
        "FlexPanel" => "panels-left-bottom",
        "Grid" => "layout-grid",
        "Space" => "space",
        "Splitter" => "columns-2",
        "Masonry" => "layout-dashboard",
        "ButtonSpinner" => "chevrons-up-down",
        "ComboBox" => "list-filter",
        "DropdownButton" => "panel-top-open",
        "Menu" => "menu",
        "SideNav / TopNav" => "panel-left",
        "TabControl" => "panels-top-left",
        "TabStrip" => "panel-top",
        "AutoComplete" => "text-cursor-input",
        "Cascader" => "list-tree",
        "Form" => "clipboard-list",
        "Mentions" => "at-sign",
        "NumberUpDown" => "list-plus",
        "Select" => "list-filter",
        "TreeSelect" => "network",
        "Transfer" => "arrow-right-left",
        "Upload" => "upload",
        "Badge" => "badge",
        "Calendar" => "calendar-days",
        "Card" => "panels-top-left",
        "Carousel" => "gallery-horizontal-end",
        "Collapse" => "chevrons-down-up",
        "Descriptions" => "list",
        "DateViewer" => "calendar-range",
        "Expander" => "unfold-vertical",
        "Empty" => "inbox",
        "ImagePreviewer" => "images",
        "GroupBox" => "group",
        "InfoFlyout" => "info",
        "List" => "list",
        "QRCode" => "qr-code",
        "Statistic" => "chart-column",
        "Timeline" => "list-tree",
        "TreeView" => "network",
        "Tooltip" => "message-circle-question",
        "Tour" => "signpost",
        "Drawer" => "panel-right-open",
        "Message" => "message-square",
        "Notification" => "bell",
        "PopupConfirm" => "message-square-more",
        "Result" => "circle-check",
        "Skeleton" => "panel-top",
        "Spin" => "loader-circle",
        "Watermark" => "stamp",
        "BorderBeam" => "scan-line",
        "Text Effects" => "baseline",
        "Splash" => "sparkles",
        _ => "box"
    };

    private void RefreshCards()
    {
        if (_workspace is null || Application.Current?.GetLocalizer() is not { } localizer)
        {
            return;
        }
        var category = _workspace.Navigation.CurrentCategory;
        Hero.IsVisible = ScopeAction.IsVisible = ScopeDivider.IsVisible = category is null;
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
        Cards.ItemsSource = indexed.Select(item => CreateTile(item.entry, item.index)).ToArray();
        UpdateMode();
    }

    private void UpdateMode()
    {
        GridAction.Classes.Set("chosen", !_isList);
        ListAction.Classes.Set("chosen", _isList);
        Cards.Classes.Set("list", _isList);
    }

    private void HandleScope(object? sender, RoutedEventArgs e)
    {
        _isFeatured = !_isFeatured;
        RefreshCards();
        PageScroll.Offset = default;
    }

    private void HandleMode(object? sender, RoutedEventArgs e)
    {
        _isList = sender == ListAction;
        UpdateMode();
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
                workspace.Navigation.CurrentCategory?.Key, string.Empty, _isFeatured, _isList, PageScroll.Offset.Y));
        }
    }

    private void HandlePreview(object? sender, RoutedEventArgs e)
    {
        if (sender is ActionButton { DataContext: CatalogTile tile })
        {
            new CatalogPreview().Show(this, tile, Math.Max(0, CurrentVariant), IsDark);
        }
    }
}
