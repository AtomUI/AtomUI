using System.Diagnostics;
using System.Text.RegularExpressions;
using Avalonia;

namespace AtomUI.Controls;

/// <summary>
/// One file in the list of an upload control. The control creates it for every accepted file and is the only writer of
/// its upload state; applications read the state and bind to it. <see cref="Restore" /> creates display-only files
/// for a list that is filled from saved data.
/// </summary>
public sealed class UploadFile : AvaloniaObject, IUploadWorkItem
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, UploadFileStatus> StatusProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, UploadFileStatus>(nameof(Status), o => o.Status);

    /// <summary>
    /// Identifies the <see cref="Progress" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, double> ProgressProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, double>(nameof(Progress), o => o.Progress);

    /// <summary>
    /// Identifies the <see cref="IsProgressIndeterminate" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, bool> IsProgressIndeterminateProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, bool>(
            nameof(IsProgressIndeterminate),
            o => o.IsProgressIndeterminate);

    /// <summary>
    /// Identifies the <see cref="ErrorMessage" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, string?> ErrorMessageProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, string?>(nameof(ErrorMessage), o => o.ErrorMessage);

    /// <summary>
    /// Identifies the <see cref="Result" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, UploadResult?> ResultProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, UploadResult?>(nameof(Result), o => o.Result);

    /// <summary>
    /// Identifies the <see cref="RemoteUrl" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, Uri?> RemoteUrlProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, Uri?>(nameof(RemoteUrl), o => o.RemoteUrl);

    /// <summary>
    /// Identifies the <see cref="PreviewUri" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, Uri?> PreviewUriProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, Uri?>(nameof(PreviewUri), o => o.PreviewUri);

    /// <summary>
    /// Identifies the <see cref="CanUpload" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, bool> CanUploadProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, bool>(nameof(CanUpload), o => o.CanUpload);

    /// <summary>
    /// Identifies the <see cref="UserData" /> property.
    /// </summary>
    public static readonly DirectProperty<UploadFile, object?> UserDataProperty =
        AvaloniaProperty.RegisterDirect<UploadFile, object?>(
            nameof(UserData),
            o => o.UserData,
            (o, v) => o.UserData = v);

    /// <summary>
    /// Gets the identifier of the file. It is unique and does not change.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the file name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the path within a directory upload, including the selected folder, when available.
    /// </summary>
    public string? RelativePath { get; }

    /// <summary>
    /// Gets the last modification time supplied by the source, when known.
    /// </summary>
    public DateTimeOffset? DateModified { get; }

    /// <summary>
    /// Gets the directory-relative path for display, falling back to the file name.
    /// </summary>
    public string DisplayName => RelativePath ?? Name;


    /// <summary>
    /// Gets the size of the file in bytes, or <see langword="null" /> when it is unknown.
    /// </summary>
    public long? Size { get; }

    /// <summary>
    /// Gets the MIME type of the content, or <see langword="null" /> when it is unknown.
    /// </summary>
    public string? ContentType { get; }

    /// <summary>
    /// Gets the location the file was picked from, or <see langword="null" /> when it has none.
    /// </summary>
    public Uri? LocalPath { get; }

    /// <summary>
    /// Gets whether the file is shown as an image.
    /// </summary>
    public bool IsImage { get; }

    private UploadFileStatus _status = UploadFileStatus.Ready;

    /// <summary>
    /// Gets the stage the file is in.
    /// </summary>
    public UploadFileStatus Status
    {
        get => _status;
        private set => SetAndRaise(StatusProperty, ref _status, value);
    }

    private double _progress;

    /// <summary>
    /// Gets the progress of the current or last upload attempt, from 0 to 100.
    /// </summary>
    public double Progress
    {
        get => _progress;
        private set => SetAndRaise(ProgressProperty, ref _progress, value);
    }

    private bool _isProgressIndeterminate;

    /// <summary>
    /// Gets whether the file is being uploaded while the transport does not know the total size, so that
    /// <see cref="Progress" /> cannot advance.
    /// </summary>
    public bool IsProgressIndeterminate
    {
        get => _isProgressIndeterminate;
        private set => SetAndRaise(IsProgressIndeterminateProperty, ref _isProgressIndeterminate, value);
    }

    private string? _errorMessage;

    /// <summary>
    /// Gets the message of the last failure or rejection, or the reason the control canceled a file it could no longer
    /// upload; otherwise <see langword="null" />.
    /// </summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetAndRaise(ErrorMessageProperty, ref _errorMessage, value);
    }

    private UploadResult? _result;

    /// <summary>
    /// Gets the result of the last finished upload attempt, or <see langword="null" />.
    /// </summary>
    public UploadResult? Result
    {
        get => _result;
        private set => SetAndRaise(ResultProperty, ref _result, value);
    }

    private Uri? _remoteUrl;

    /// <summary>
    /// Gets the address of the file on the server: the one a successful upload reported, or the one given to
    /// <see cref="Restore" />.
    /// </summary>
    public Uri? RemoteUrl
    {
        get => _remoteUrl;
        private set
        {
            SetAndRaise(RemoteUrlProperty, ref _remoteUrl, value);
            UpdatePreviewUri();
        }
    }

    private Uri? _previewUri;

    /// <summary>
    /// Gets the address to show a preview from: <see cref="RemoteUrl" /> when it is set, otherwise
    /// <see cref="LocalPath" />.
    /// </summary>
    public Uri? PreviewUri
    {
        get => _previewUri;
        private set => SetAndRaise(PreviewUriProperty, ref _previewUri, value);
    }

    private bool _canUpload;

    /// <summary>
    /// Gets whether the file can be uploaded now: it still has its content source, no upload attempt of it is running,
    /// and it is ready, failed or canceled.
    /// </summary>
    public bool CanUpload
    {
        get => _canUpload;
        private set => SetAndRaise(CanUploadProperty, ref _canUpload, value);
    }

    private object? _userData;

    /// <summary>
    /// Gets or sets a value the application attaches to the file. Each upload attempt passes the value it has when the
    /// attempt starts to the transport.
    /// </summary>
    public object? UserData
    {
        get => _userData;
        set => SetAndRaise(UserDataProperty, ref _userData, value);
    }

    #endregion

    #region 内部属性定义

    /// <summary>
    /// The upload control the file belongs to, or <see langword="null" /> while it belongs to none.
    /// </summary>
    internal object? Owner { get; set; }

    #endregion

    private static readonly Regex ImageExtensionRegex =
        new(@"\.(webp|svg|png|gif|jpg|jpeg|jfif|bmp|dpg|ico|heic|heif)$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private IUploadFileSource? _source;

    // True from the start of an upload attempt until the scheduler reports that the transport call has exited. While
    // it is set the transport may still read the source, so the source is never disposed and no new attempt can start.
    private bool _isAttemptActive;

    // Set when the source was released while an attempt was active; EndAttempt then disposes it.
    private bool _isReleasePending;

    internal UploadFile(UploadFileInfo info, bool isImage)
    {
        ArgumentNullException.ThrowIfNull(info);
        Name         = info.Name;
        RelativePath = info.RelativePath;
        DateModified = info.DateModified;
        Size        = info.Size;
        ContentType = info.ContentType;
        LocalPath   = info.Path;
        IsImage     = isImage;
        _source     = info.Source;
        UpdatePreviewUri();
        CanUpload = ComputeCanUpload(UploadFileStatus.Ready);
    }

    private UploadFile(string name, Uri? remoteUrl, long? size, bool isImage)
    {
        Name      = name;
        Size      = size;
        IsImage   = isImage;
        RemoteUrl = remoteUrl;
    }

    /// <summary>
    /// Creates a display-only file, for example one that was uploaded earlier and is shown again from saved data. The
    /// file has no content source, so it cannot be uploaded or retried. Whether it is an image is decided by the file
    /// name extension, or by the extension in the path of <paramref name="remoteUrl" /> when the name has none.
    /// </summary>
    /// <param name="name">
    /// The file name.
    /// </param>
    /// <param name="remoteUrl">
    /// The address of the file on the server, if known. It can be absolute or relative.
    /// </param>
    /// <param name="size">
    /// The size of the file in bytes, if known.
    /// </param>
    /// <param name="status">
    /// <see cref="UploadFileStatus.Succeeded" />, <see cref="UploadFileStatus.Failed" /> or
    /// <see cref="UploadFileStatus.Cancelled" />.
    /// </param>
    /// <param name="errorMessage">
    /// The message to show for a failed or canceled file. It must be <see langword="null" /> for a succeeded file.
    /// </param>
    /// <param name="userData">
    /// A value the application attaches to the file.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="name" /> is null, empty or white space, or a succeeded file is given an error message.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="status" /> is not one of the three finished statuses.
    /// </exception>
    /// <remarks>
    /// Like every Avalonia object, the file belongs to the thread that creates it. Create it on the UI thread of the
    /// upload control that will show it.
    /// </remarks>
    public static UploadFile Restore(
        string name,
        Uri? remoteUrl = null,
        long? size = null,
        UploadFileStatus status = UploadFileStatus.Succeeded,
        string? errorMessage = null,
        object? userData = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (status is not (UploadFileStatus.Succeeded or UploadFileStatus.Failed or UploadFileStatus.Cancelled))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status),
                status,
                "A restored file can only be succeeded, failed or canceled.");
        }

        if (status == UploadFileStatus.Succeeded && errorMessage is not null)
        {
            throw new ArgumentException("A succeeded file has no error message.", nameof(errorMessage));
        }

        var isImage = IsImageByName(name) || (!HasExtension(name) && IsImageByName(GetUriPath(remoteUrl)));
        var file = new UploadFile(name, remoteUrl, size, isImage)
        {
            UserData = userData
        };
        file.ErrorMessage = errorMessage;
        if (status == UploadFileStatus.Succeeded)
        {
            file.Progress = 100;
        }

        file.SetStatus(status);
        return file;
    }

    /// <summary>
    /// Decides by the extension of a file name or path whether it names an image.
    /// </summary>
    internal static bool IsImageByName(string? nameOrPath)
    {
        if (string.IsNullOrEmpty(nameOrPath))
        {
            return false;
        }

        var extension = Path.GetExtension(nameOrPath);
        return !string.IsNullOrEmpty(extension) && ImageExtensionRegex.IsMatch(extension);
    }

    /// <summary>
    /// Moves a ready file to <see cref="UploadFileStatus.Rejected" /> with the given message and releases its content
    /// source.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The file is not ready.
    /// </exception>
    internal void MarkRejected(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (Status != UploadFileStatus.Ready)
        {
            throw new InvalidOperationException($"Only a ready file can be rejected; the file is {Status}.");
        }

        // A ready file has never been uploaded, so it has no attempt, progress or result to clear.
        ReleaseSource();
        ErrorMessage = message;
        SetStatus(UploadFileStatus.Rejected);
    }

    /// <summary>
    /// Releases the content source of a ready file whose control left the visual tree and moves it to
    /// <see cref="UploadFileStatus.Cancelled" /> with the given message, so that a later upload of the list does not
    /// skip it silently.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The file is not ready.
    /// </exception>
    internal void ReleaseForDetach(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (Status != UploadFileStatus.Ready)
        {
            throw new InvalidOperationException($"Only a ready file is released this way; the file is {Status}.");
        }

        ReleaseSource();
        ErrorMessage = message;
        SetStatus(UploadFileStatus.Cancelled);
    }

    /// <summary>
    /// Releases the content source. A source that is a lease is disposed exactly once; a failure to dispose it is
    /// written to the debug output and does not stop the caller. While an upload attempt is running the dispose is
    /// deferred until the attempt ends, so the transport never reads a released source. Further calls do nothing.
    /// </summary>
    internal void ReleaseSource()
    {
        if (_source is null)
        {
            return;
        }

        if (_isAttemptActive)
        {
            _isReleasePending = true;
            return;
        }

        var source = _source;
        _source = null;
        DisposeSource(source);
        CanUpload = ComputeCanUpload(Status);
    }

    IUploadFileSource? IUploadWorkItem.Source => _source;

    bool IUploadWorkItem.IsAttemptActive => _isAttemptActive;

    UploadRequest IUploadWorkItem.CreateRequest()
    {
        var source = _source;
        if (source is null || _isReleasePending)
        {
            throw new InvalidOperationException("The content source of the file was released.");
        }

        return new UploadRequest(Id, Name, Size, ContentType, UserData, source)
        {
            RelativePath = RelativePath,
            DateModified = DateModified
        };
    }

    void IUploadWorkItem.ApplyStatus(UploadFileStatus status)
    {
        switch (status)
        {
            case UploadFileStatus.Queued:
                if (Status is not (UploadFileStatus.Ready or UploadFileStatus.Failed or UploadFileStatus.Cancelled) ||
                    _source is null || _isAttemptActive || _isReleasePending)
                {
                    throw InvalidTransition(status);
                }

                // A new attempt starts from scratch, including a retry of a failed or canceled file.
                Progress                = 0;
                IsProgressIndeterminate = false;
                ErrorMessage            = null;
                Result                  = null;
                break;
            case UploadFileStatus.Uploading:
                if (Status != UploadFileStatus.Queued || _source is null || _isAttemptActive || _isReleasePending)
                {
                    throw InvalidTransition(status);
                }

                _isAttemptActive        = true;
                IsProgressIndeterminate = false;
                break;
            case UploadFileStatus.Cancelled:
                if (Status is not (UploadFileStatus.Queued or UploadFileStatus.Uploading))
                {
                    throw InvalidTransition(status);
                }

                IsProgressIndeterminate = false;
                ErrorMessage            = null;
                break;
            default:
                throw new ArgumentOutOfRangeException(
                    nameof(status),
                    status,
                    "Succeeded and Failed come from a result, Rejected from a rejection, Ready only from creation.");
        }

        SetStatus(status);
    }

    void IUploadWorkItem.ApplyProgress(long bytesSent, long? totalBytes)
    {
        if (Status != UploadFileStatus.Uploading)
        {
            return;
        }

        if (totalBytes is null or < 0)
        {
            IsProgressIndeterminate = true;
            return;
        }

        IsProgressIndeterminate = false;
        Progress = totalBytes.Value == 0
            ? 100
            : Math.Clamp(bytesSent * 100.0 / totalBytes.Value, 0, 100);
    }

    void IUploadWorkItem.ApplyResult(UploadResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (Status != UploadFileStatus.Uploading)
        {
            throw new InvalidOperationException($"A result can only be applied while uploading; the file is {Status}.");
        }

        if (result.IsSuccess)
        {
            // Release first, so that a throwing change handler cannot skip it.
            ReleaseSource();
            IsProgressIndeterminate = false;
            Result                  = result;
            Progress                = 100;
            ErrorMessage            = null;
            if (result.RemoteUrl is not null)
            {
                RemoteUrl = result.RemoteUrl;
            }

            SetStatus(UploadFileStatus.Succeeded);
        }
        else
        {
            IsProgressIndeterminate = false;
            Result                  = result;
            ErrorMessage            = result.ErrorMessage;
            SetStatus(UploadFileStatus.Failed);
        }
    }

    void IUploadWorkItem.EndAttempt()
    {
        if (!_isAttemptActive)
        {
            throw new InvalidOperationException("No upload attempt of the file is running.");
        }

        _isAttemptActive = false;
        if (_isReleasePending)
        {
            _isReleasePending = false;
            var source = _source;
            _source = null;
            DisposeSource(source);
        }

        CanUpload = ComputeCanUpload(Status);
    }

    private static string? GetUriPath(Uri? uri)
    {
        if (uri is null)
        {
            return null;
        }

        if (uri.IsAbsoluteUri)
        {
            return uri.AbsolutePath;
        }

        var text = uri.OriginalString;
        var end  = text.IndexOfAny(['?', '#']);
        return end < 0 ? text : text[..end];
    }

    private static bool HasExtension(string name) => !string.IsNullOrEmpty(Path.GetExtension(name));

    private void DisposeSource(IUploadFileSource? source)
    {
        if (source is not IUploadFileSourceLease lease)
        {
            return;
        }

        try
        {
            lease.Dispose();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Upload file source release failed for '{Name}': {ex.Message}");
        }
    }

    // Updates the values derived from the status first, then the status, so that a status change handler sees a
    // consistent file.
    private void SetStatus(UploadFileStatus status)
    {
        CanUpload = ComputeCanUpload(status);
        Status    = status;
    }

    private bool ComputeCanUpload(UploadFileStatus status) =>
        _source is not null && !_isAttemptActive && !_isReleasePending &&
        status is UploadFileStatus.Ready or UploadFileStatus.Failed or UploadFileStatus.Cancelled;

    private InvalidOperationException InvalidTransition(UploadFileStatus target) =>
        new($"The file cannot move from {Status} to {target}.");

    private void UpdatePreviewUri() => PreviewUri = RemoteUrl ?? LocalPath;
}
