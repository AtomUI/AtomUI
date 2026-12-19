namespace AtomUI.Controls;

/// <summary>
/// The terminal outcome of one request to upload a file.
/// </summary>
public enum UploadAttemptStatus
{
    /// <summary>
    /// The request could not enter the upload queue. See <see cref="UploadAttemptResult.NotStartedReason" />.
    /// </summary>
    NotStarted,

    /// <summary>
    /// The upload succeeded.
    /// </summary>
    Succeeded,

    /// <summary>
    /// The attempt failed. See <see cref="UploadAttemptResult.Result" /> for details.
    /// </summary>
    Failed,

    /// <summary>
    /// The queued or running upload was canceled, for example when its file was removed.
    /// </summary>
    Cancelled
}
