namespace AtomUIGallery.ShowCases.TextBlocks;

/// <summary>
/// Demonstrates display, highlighting, selection and command links.
/// </summary>
public partial class TextBlockShowCase : GalleryReactiveUserControl<TextBlockViewModel>
{
    /// <summary>
    /// Identifies the catalog shared by the text examples.
    /// </summary>
    public const string LanguageId = nameof(TextBlockShowCase);

    /// <summary>
    /// Creates the text controls page.
    /// </summary>
    public TextBlockShowCase()
    {
        InitializeComponent();
    }
}
