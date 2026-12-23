namespace AtomUIGallery.Localization;

/// <summary>
/// Identifies the localized captions and instructions for the text effects showcase.
/// </summary>
[LanguageCatalog]
public enum TextEffectsShowCaseLangResourceKind
{
    /// <summary>
    /// Introduction to the text effects shown on the page.
    /// </summary>
    PageDescription,

    /// <summary>
    /// Title of the example that reveals two headings at different widths.
    /// </summary>
    RevealTitle,

    /// <summary>
    /// Instructions for comparing line breaks when replaying the headings.
    /// </summary>
    RevealDescription,

    /// <summary>
    /// Title of the example that reveals a heading as it scrolls into view.
    /// </summary>
    ViewportTitle,

    /// <summary>
    /// Instructions for triggering the reveal inside the scrollable preview.
    /// </summary>
    ViewportDescription,

    /// <summary>
    /// Title of the example that animates a status label as its text changes.
    /// </summary>
    MorphTitle,

    /// <summary>
    /// Instructions for cycling through the publication states.
    /// </summary>
    MorphDescription,

    /// <summary>
    /// Title of the example that highlights an ongoing task with a shimmer.
    /// </summary>
    ShimmerTitle,

    /// <summary>
    /// Instructions for comparing the animated and static task labels.
    /// </summary>
    ShimmerDescription,

    /// <summary>
    /// Caption of the button that restarts both heading animations.
    /// </summary>
    Replay,

    /// <summary>
    /// Caption of the button that advances the status label to the next state.
    /// </summary>
    ChangeStatus,

    /// <summary>
    /// Hint shown before the heading enters the preview viewport.
    /// </summary>
    ScrollHint,

    /// <summary>
    /// Caption of the checkbox that toggles the simulated task's busy state.
    /// </summary>
    Working,

    /// <summary>
    /// Caption of the checkbox that enables motion in the shimmer example.
    /// </summary>
    Motion,

    /// <summary>
    /// Task label displayed by the shimmer control.
    /// </summary>
    Generating
}
