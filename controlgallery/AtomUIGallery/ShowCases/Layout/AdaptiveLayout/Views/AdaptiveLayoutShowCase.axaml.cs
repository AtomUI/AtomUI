namespace AtomUIGallery.ShowCases.AdaptiveLayout;

/// <summary>
/// Demonstrates compact pane actions and focus recovery as the available width changes.
/// </summary>
public partial class AdaptiveLayoutShowCase : GalleryReactiveUserControl<AdaptiveLayoutViewModel>
{
    /// <summary>
    /// Localization scope for the adaptive layout page.
    /// </summary>
    public const string LanguageId = nameof(AdaptiveLayoutShowCase);

    /// <summary>
    /// Loads the workspace and help examples.
    /// </summary>
    public AdaptiveLayoutShowCase()
    {
        InitializeComponent();
    }
}
