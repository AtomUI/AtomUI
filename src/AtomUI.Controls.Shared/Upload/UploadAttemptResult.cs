namespace AtomUI.Controls;

/// <summary>
/// The outcome of one request to upload a file. Retries and removal do not change this snapshot.
/// </summary>
public sealed class UploadAttemptResult
{
    /// <summary>
    /// The file targeted by the request. Its live status can already describe a later attempt.
    /// </summary>
    public UploadFile File { get; }

    /// <summary>
    /// How this request ended, including a request that could not be queued.
    /// </summary>
    public UploadAttemptStatus Status { get; }

    /// <summary>
    /// Why the file could not be queued. Set only for <see cref="UploadAttemptStatus.NotStarted" />.
    /// </summary>
    public UploadNotStartedReason? NotStartedReason { get; }

    /// <summary>
    /// The success or failure of this attempt. A request that was canceled or never started has no result.
    /// </summary>
    public UploadResult? Result { get; }

    internal UploadAttemptResult(UploadFile file, UploadAttemptOutcome outcome)
    {
        File             = file;
        NotStartedReason = outcome.NotStartedReason;
        Result           = outcome.Result;
        Status = outcome switch
        {
            { NotStartedReason: not null } => UploadAttemptStatus.NotStarted,
            { Result.IsSuccess: true }     => UploadAttemptStatus.Succeeded,
            { Result.IsSuccess: false }    => UploadAttemptStatus.Failed,
            _                              => UploadAttemptStatus.Cancelled
        };
    }
}

// A scheduler completion stays independent of its work item. The control pairs it with the
// requested file, even if an event handler has since removed the file or started another attempt.
internal readonly record struct UploadAttemptOutcome(UploadResult? Result, UploadNotStartedReason? NotStartedReason)
{
    internal static UploadAttemptOutcome NotStarted(UploadNotStartedReason reason) => new(null, reason);

    internal static UploadAttemptOutcome Cancelled => default;
}
