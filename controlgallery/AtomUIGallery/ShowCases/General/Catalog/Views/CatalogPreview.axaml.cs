using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUIGallery.ShowCases.Catalog;

/// <summary>
/// Inspects rendered samples without changing the workspace theme or constructing a showcase.
/// </summary>
public partial class CatalogPreview : GalleryOverlay
{
    private CatalogPage? _page;
    private CatalogTile? _tile;
    private int _variant;
    private bool _isDark;

    /// <summary>
    /// Creates an independent catalog preview.
    /// </summary>
    public CatalogPreview()
    {
        InitializeComponent();
    }

    internal void Show(CatalogPage page, CatalogTile tile, int variant, bool dark)
    {
        PreviewSurface.Child = tile.Entry.CreatePreview();
        _page = page;
        _tile = tile;
        _variant = variant;
        _isDark = dark;
        DialogTitle.Text = $"{tile.Entry.TechnicalName} {tile.Caption}".TrimEnd();
        UpdateInspector();
        Open(page, CloseAction);
    }

    private void HandleVariant(object? sender, RoutedEventArgs e)
    {
        if (sender == Mode)
        {
            _isDark = !_isDark;
        }
        else
        {
            _variant = sender == Ant ? 0 : sender == Prime ? 1 : 2;
        }
        UpdateInspector();
    }

    private void UpdateInspector()
    {
        Ant.Classes.Set("chosen", _variant == 0);
        Prime.Classes.Set("chosen", _variant == 1);
        Shad.Classes.Set("chosen", _variant == 2);
        Moon.IsVisible = !_isDark;
        Sun.IsVisible = _isDark;
        PreviewSurface.Background = Brush.Parse(_isDark ? "#161719" : "#F5F7FA");
        if (_page is not null && _tile is not null && PreviewSurface.Child is Image image)
        {
            image.Source = _page.GetImage(_tile.Entry, _variant, _isDark);
        }
    }

    private void HandleVisit(object? sender, RoutedEventArgs e)
    {
        Close();
        if (_tile is not null)
        {
            _page?.Visit(_tile);
        }
    }

    private void HandleBackdrop(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;
        Close();
    }
}
