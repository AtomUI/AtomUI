namespace AtomUI.Controls;

/// <summary>
/// Sends the content of one file to its destination.
/// </summary>
public interface IUploadTransport
{
    /// <summary>
    /// Uploads one file. The method can be called for several files at the same time and from any thread.
    /// </summary>
    /// <param name="request">
    /// The file to send.
    /// </param>
    /// <param name="progress">
    /// Receives the number of bytes sent. Reports can come from any thread.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the upload. The transport then throws <see cref="OperationCanceledException" />.
    /// </param>
    /// <returns>
    /// A task whose result says whether the upload succeeded. The task must end within a bounded time, because the
    /// content source stays open until it does. An <see cref="OperationCanceledException" /> counts as a
    /// cancellation only when <paramref name="cancellationToken" /> was canceled; any other exception, including a
    /// timeout, counts as a failure.
    /// </returns>
    Task<UploadResult> UploadAsync(
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken);
}
