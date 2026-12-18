using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects the preferred host for a popup when it opens.
/// </summary>
public enum PopupHostMode
{
    /// <summary>
    /// Show the popup in the overlay layer of the containing window. This is the default.
    /// </summary>
    Overlay,

    /// <summary>
    /// Request a native popup window. Avalonia uses the overlay layer when the platform cannot create one.
    /// </summary>
    Native
}

internal static class PopupHostModeConverter
{
    public static readonly IValueConverter UseOverlayLayer =
        new FuncValueConverter<PopupHostMode, bool>(ShouldUseOverlayLayer);

    internal static bool ShouldUseOverlayLayer(PopupHostMode mode) => mode == PopupHostMode.Overlay;
}
