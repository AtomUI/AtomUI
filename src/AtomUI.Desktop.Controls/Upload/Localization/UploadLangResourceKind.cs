using AtomUI.Localization;

namespace AtomUI.Desktop.Controls.Localization;

/// <summary>
/// Localizable text for the drop area, file status and retry action.
/// </summary>
[LanguageCatalog]
public enum UploadLangResourceKind
{
    /// <summary>
    /// Status text shown on a picture-card or picture-circle item while its file is uploading.
    /// </summary>
    Uploading,
    /// <summary>
    /// Status text shown on an item whose file is waiting to be uploaded, in the picture, picture-card and
    /// picture-circle lists.
    /// </summary>
    Pending,
    /// <summary>
    /// Heading of the default drop area, which tells the user to click or drag files into the area.
    /// </summary>
    DragUploadHead,
    /// <summary>
    /// Accessible name and tooltip text of the action that retries a failed upload.
    /// </summary>
    Retry
}
