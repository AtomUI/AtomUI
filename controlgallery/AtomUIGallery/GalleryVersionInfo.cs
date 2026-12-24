using System.Reflection;
using AtomUI;

namespace AtomUIGallery;

public static class GalleryVersionInfo
{
    private const string GalleryVersionMetadataKey = "GalleryVersion";

    /// <summary>
    /// Gets the version of the AtomUI packages that the Gallery demonstrates.
    /// </summary>
    public static string Version => AtomUIRuntimeInfo.GetAtomUIVersion();

    public static string DisplayVersion => $"v{Version}";

    /// <summary>
    /// Gets the version of the Gallery application, which is released independently of AtomUI.
    /// </summary>
    public static string ApplicationDisplayVersion => $"v{ApplicationVersion}";

    /// <summary>
    /// Gets the version of the Gallery application without the v prefix.
    /// </summary>
    public static string ApplicationVersion => typeof(GalleryVersionInfo).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == GalleryVersionMetadataKey)
        .Value!;
}
