namespace AtomUIGallery.ShowCases.Slider;

/// <summary>
/// Displays the scalar, multi-handle and semantic styling examples.
/// </summary>
public partial class SliderShowCase : GalleryReactiveUserControl<SliderViewModel>
{
    /// <summary>
    /// Resource scope shared by the page and its deferred examples.
    /// </summary>
    public const string LanguageId = nameof(SliderShowCase);

    /// <summary>
    /// Loads the example templates for the Slider route.
    /// </summary>
    public SliderShowCase()
    {
        InitializeComponent();
    }
}
