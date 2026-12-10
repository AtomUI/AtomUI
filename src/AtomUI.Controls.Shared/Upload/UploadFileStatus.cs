namespace AtomUI.Controls;

/// <summary>
/// The stage a file of an upload list is in.
/// </summary>
public enum UploadFileStatus
{
    /// <summary>
    /// The file was accepted and is not queued for upload yet.
    /// </summary>
    Ready,

    /// <summary>
    /// The file waits for a free upload slot.
    /// </summary>
    Queued,

    /// <summary>
    /// The transport is sending the file.
    /// </summary>
    Uploading,

    /// <summary>
    /// The upload succeeded. The content source of the file has been released.
    /// </summary>
    Succeeded,

    /// <summary>
    /// The upload failed. A file that still has its content source can be uploaded again.
    /// </summary>
    Failed,

    /// <summary>
    /// The upload was canceled. A file that still has its content source can be uploaded again.
    /// </summary>
    Cancelled,

    /// <summary>
    /// The admission check rejected the file and kept it in the list to show the reason. The file has no content
    /// source and cannot be uploaded.
    /// </summary>
    Rejected
}
