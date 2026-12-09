using AtomUI.Localization;

namespace AtomUI.Desktop.Controls.Localization;

/// <summary>
/// Localizable text for the drop area, the file status and the file actions.
/// </summary>
[LanguageCatalog]
public enum UploadLangResourceKind
{
    /// <summary>
    /// Status text shown on an item while its file is uploading.
    /// </summary>
    Uploading,
    /// <summary>
    /// Status text shown on an item whose file is added and waits until its upload is started.
    /// </summary>
    Ready,
    /// <summary>
    /// Status text shown on an item whose file is queued and waits for a free upload slot.
    /// </summary>
    Queued,
    /// <summary>
    /// Status text shown on an item whose file was refused when it was added.
    /// </summary>
    Rejected,
    /// <summary>
    /// Generic message shown for a failed upload whose transport gave no message.
    /// </summary>
    UploadFailed,
    /// <summary>
    /// Message of a file whose content was released while the control was detached, so that it has to be selected
    /// again.
    /// </summary>
    SourceReleased,
    /// <summary>
    /// Heading of the default drop area, which tells the user to click or drag files into the area.
    /// </summary>
    DragUploadHead,
    /// <summary>
    /// Accessible name and tooltip text of the action that retries a failed upload.
    /// </summary>
    Retry,
    /// <summary>
    /// Accessible name and tooltip text of the action that previews a file.
    /// </summary>
    Preview,
    /// <summary>
    /// Accessible name and tooltip text of the action that downloads a file.
    /// </summary>
    Download,
    /// <summary>
    /// Accessible name and tooltip text of the action that removes a file.
    /// </summary>
    Remove
}
