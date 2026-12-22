using Avalonia.Controls;

namespace AtomUIGallery.Workspace.Views;

/// <summary>
/// Scalable stroke icon with the same viewport as the Gallery design reference.
/// </summary>
public sealed class GalleryGlyph : PathIcon
{
    internal static Func<Control> Create(string name) => () =>
        new GalleryGlyph { Data = (Avalonia.Media.Geometry)Avalonia.Application.Current!.FindResource("Gallery." + name)! };
}
