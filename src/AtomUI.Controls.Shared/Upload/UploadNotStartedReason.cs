namespace AtomUI.Controls;

/// <summary>
/// Why a request to upload a file did not enter the queue.
/// </summary>
public enum UploadNotStartedReason
{
    /// <summary>
    /// The file does not belong to the control.
    /// </summary>
    NotInList,

    /// <summary>
    /// The control has left the visual tree and has not been attached again.
    /// </summary>
    Detached,

    /// <summary>
    /// No upload transport is configured.
    /// </summary>
    MissingTransport,

    /// <summary>
    /// The file is queued or uploading, or its previous canceled call has not exited yet.
    /// </summary>
    AlreadyInProgress,

    /// <summary>
    /// The file's status does not allow this request, for example because it has already succeeded.
    /// </summary>
    InvalidStatus,

    /// <summary>
    /// The file no longer has a content source.
    /// </summary>
    MissingSource
}
