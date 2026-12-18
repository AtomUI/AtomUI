namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects the starting image when a user activates a single preview cover.
/// </summary>
public enum ImagePreviewCoverAction
{
    /// <summary>
    /// Opens the displayed item, including a retained cover while the next thumbnail loads.
    /// </summary>
    OpenCover,

    /// <summary>
    /// Opens the item at <see cref="AbstractImagePreviewer.CurrentIndex" /> even when the cover is fixed.
    /// </summary>
    OpenCurrent
}
