namespace AtomUI.Controls;

/// <summary>
/// The outcome of one upload attempt that an <see cref="IUploadTransport" /> reports. A canceled attempt has no
/// result: the transport throws <see cref="OperationCanceledException" /> instead. Instances compare by reference.
/// </summary>
public sealed class UploadResult
{
    private UploadResult(
        bool isSuccess,
        Uri? remoteUrl,
        object? payload,
        UploadErrorKind errorKind,
        string? errorMessage,
        Exception? exception)
    {
        IsSuccess    = isSuccess;
        RemoteUrl    = remoteUrl;
        Payload      = payload;
        ErrorKind    = errorKind;
        ErrorMessage = errorMessage;
        Exception    = exception;
    }

    /// <summary>
    /// Gets whether the upload succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the address of the uploaded file on the server, or <see langword="null" /> when the server reports none.
    /// </summary>
    public Uri? RemoteUrl { get; }

    /// <summary>
    /// Gets the data the server returned for a successful upload, for example a parsed response body.
    /// </summary>
    public object? Payload { get; }

    /// <summary>
    /// Gets the category of the failure; <see cref="UploadErrorKind.None" /> for a successful upload.
    /// </summary>
    public UploadErrorKind ErrorKind { get; }

    /// <summary>
    /// Gets the message to show for a failure, or <see langword="null" /> when the transport gives none.
    /// </summary>
    public string? ErrorMessage { get; }

    /// <summary>
    /// Gets the exception that caused the failure, for logging, or <see langword="null" />.
    /// </summary>
    public Exception? Exception { get; }

    /// <summary>
    /// Creates the result of a successful upload.
    /// </summary>
    /// <param name="remoteUrl">
    /// The address of the uploaded file on the server, if the server reports one.
    /// </param>
    /// <param name="payload">
    /// The data the server returned, if any.
    /// </param>
    public static UploadResult Success(Uri? remoteUrl = null, object? payload = null) =>
        new(true, remoteUrl, payload, UploadErrorKind.None, null, null);

    /// <summary>
    /// Creates the result of a failed upload.
    /// </summary>
    /// <param name="kind">
    /// The category of the failure. It must not be <see cref="UploadErrorKind.None" />.
    /// </param>
    /// <param name="message">
    /// The message to show, if any.
    /// </param>
    /// <param name="exception">
    /// The exception that caused the failure, if any.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="kind" /> is <see cref="UploadErrorKind.None" /> or not a defined value.
    /// </exception>
    public static UploadResult Failure(UploadErrorKind kind, string? message = null, Exception? exception = null)
    {
        if (kind == UploadErrorKind.None || !Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "A failure needs a failure category.");
        }

        return new UploadResult(false, null, null, kind, message, exception);
    }
}
