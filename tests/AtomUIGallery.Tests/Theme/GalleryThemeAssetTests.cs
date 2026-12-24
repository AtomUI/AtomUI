using AtomUI.Theme;
using Avalonia;
using Shouldly;
using Xunit;

namespace AtomUIGallery.Tests.Theme;

/// <summary>
/// Loads the theme assets of the complete Gallery application, including those supplied by GalleryKit.
/// The library checks its own assets without the Gallery.
/// </summary>
public class GalleryThemeAssetTests
{
    /// <summary>
    /// Verifies that every theme asset registered by the Gallery can be created.
    /// </summary>
    [Fact]
    public void Registered_Theme_Assets_Materialize()
    {
        AvaloniaTestApp.EnsureInitialized();
        var manager = (ThemeManager)Application.Current!.GetThemeManager()!;

        manager.MaterializeThemeAssets().ShouldBeGreaterThan(0);
    }
}
