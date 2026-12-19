using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.AdaptiveLayout;

/// <summary>
/// Shares the workspace width between the slider and the compact pane actions.
/// </summary>
public class AdaptiveLayoutViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route key used by the layout menu and the page factory.
    /// </summary>
    public static EntityKey ID = "AdaptiveLayoutShowCase";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private double _previewWidth = 304;

    /// <summary>
    /// Maximum workspace width in device-independent pixels. The host can constrain it further.
    /// </summary>
    public double PreviewWidth
    {
        get => _previewWidth;
        set => this.RaiseAndSetIfChanged(ref _previewWidth, value);
    }

    /// <summary>
    /// Initializes the workspace with the details pane in its compact range.
    /// </summary>
    public AdaptiveLayoutViewModel(IScreen screen)
    {
        HostScreen = screen;
    }

    /// <summary>
    /// Sets the preview width to the upper end of the details growth range.
    /// </summary>
    public void ExpandDetails() => PreviewWidth = 360;

    /// <summary>
    /// Sets the preview width to the upper end of the navigation growth range.
    /// </summary>
    public void ExpandNavigation() => PreviewWidth = 600;
}
