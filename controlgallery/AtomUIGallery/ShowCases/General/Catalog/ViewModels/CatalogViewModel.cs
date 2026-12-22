using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Catalog;

/// <summary>
/// Identifies the component catalog in the shared route registry.
/// </summary>
public sealed class CatalogViewModel(IScreen screen) : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Stable route shared by both hosts.
    /// </summary>
    public static readonly EntityKey ID = "Catalog";

    /// <inheritdoc />
    public IScreen HostScreen { get; } = screen;

    /// <inheritdoc />
    public string UrlPathSegment => ID.ToString();
}
