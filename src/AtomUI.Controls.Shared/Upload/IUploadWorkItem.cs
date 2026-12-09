namespace AtomUI.Controls;

/// <summary>
/// The state of one file that the upload scheduler drives. <see cref="UploadFile" /> implements it; the scheduler uses
/// only this interface, so it can be tested without Avalonia objects.
/// </summary>
/// <remarks>
/// Every member is called on the thread the scheduler runs on.
/// </remarks>
internal interface IUploadWorkItem
{
    /// <summary>
    /// Gets the current status.
    /// </summary>
    UploadFileStatus Status { get; }

    /// <summary>
    /// Gets the content source, or <see langword="null" /> once it was released.
    /// </summary>
    IUploadFileSource? Source { get; }

    /// <summary>
    /// Gets whether an upload attempt began and has not been ended yet, that is, whether the file moved to
    /// <see cref="UploadFileStatus.Uploading" /> and <see cref="EndAttempt" /> was not called since.
    /// </summary>
    bool IsAttemptActive { get; }

    /// <summary>
    /// Takes the values of the file for one upload attempt.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The content source was released.
    /// </exception>
    UploadRequest CreateRequest();

    /// <summary>
    /// Moves the file to <see cref="UploadFileStatus.Queued" /> (from ready, failed or canceled, with a source and no
    /// running attempt), <see cref="UploadFileStatus.Uploading" /> (from queued; this starts an attempt) or
    /// <see cref="UploadFileStatus.Cancelled" /> (from queued or uploading).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="status" /> is a status that only creation, a result or a rejection sets.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The file cannot move from its current status to <paramref name="status" />.
    /// </exception>
    void ApplyStatus(UploadFileStatus status);

    /// <summary>
    /// Records the progress of the running attempt. It is ignored unless the file is uploading. A
    /// <see langword="null" /> or negative total means the total is unknown.
    /// </summary>
    void ApplyProgress(long bytesSent, long? totalBytes);

    /// <summary>
    /// Records the result of the running attempt and moves the file to <see cref="UploadFileStatus.Succeeded" /> or
    /// <see cref="UploadFileStatus.Failed" />.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The file is not uploading.
    /// </exception>
    void ApplyResult(UploadResult result);

    /// <summary>
    /// Reports that the transport call of the running attempt has exited, whatever its outcome. The scheduler calls
    /// it exactly once per attempt, before it applies the result. A release of the source that was requested during
    /// the attempt happens here.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// No attempt is running.
    /// </exception>
    void EndAttempt();
}
