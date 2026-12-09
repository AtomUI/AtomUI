namespace AtomUI.Desktop.Controls;

/// <summary>
/// The actions that the default item template of an <see cref="Upload" /> offers on a file. A custom
/// <see cref="Upload.ItemTemplate" /> decides on its own which actions it shows.
/// </summary>
[Flags]
public enum UploadItemActions
{
    /// <summary>
    /// No action.
    /// </summary>
    None = 0,

    /// <summary>
    /// Opens a preview of an image file through <see cref="Upload.PreviewCommand" />.
    /// </summary>
    Preview = 1,

    /// <summary>
    /// Requests a download of the file through <see cref="Upload.DownloadCommand" />.
    /// </summary>
    Download = 2,

    /// <summary>
    /// Removes the file from the list through <see cref="Upload.RemoveCommand" />.
    /// </summary>
    Remove = 4,

    /// <summary>
    /// Uploads a failed or canceled file again through <see cref="Upload.UploadCommand" />.
    /// </summary>
    Retry = 8,

    /// <summary>
    /// <see cref="Preview" />, <see cref="Remove" /> and <see cref="Retry" />.
    /// </summary>
    Default = Preview | Remove | Retry
}
