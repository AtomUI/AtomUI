namespace AtomUIGallery.ShowCases.Segmented;

/// <summary>
/// Demonstrates single selection, layout, sizing and semantic styles for Segmented.
/// </summary>
public partial class SegmentedShowCase : GalleryReactiveUserControl<SegmentedViewModel>
{
    /// <summary>
    /// Identifies the resource catalog for this page.
    /// </summary>
    public const string LanguageId = nameof(SegmentedShowCase);

    /// <summary>
    /// Initializes the deferred example templates.
    /// </summary>
    public SegmentedShowCase()
    {
        InitializeComponent();
    }
}
