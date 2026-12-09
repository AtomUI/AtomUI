using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Carries the file of an <see cref="Upload" /> event, for example <see cref="Upload.FileRemoved" />.
/// </summary>
public class UploadFileEventArgs : EventArgs
{
    /// <summary>
    /// Creates the arguments for one file.
    /// </summary>
    /// <param name="file">
    /// The file the event is about.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="file" /> is <see langword="null" />.
    /// </exception>
    public UploadFileEventArgs(UploadFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        File = file;
    }

    /// <summary>
    /// Gets the file the event is about.
    /// </summary>
    public UploadFile File { get; }
}

/// <summary>
/// Carries the data of <see cref="Upload.FileStatusChanged" />: the file and the status it moved from and to.
/// </summary>
public sealed class UploadFileStatusChangedEventArgs : UploadFileEventArgs
{
    /// <summary>
    /// Creates the arguments for one status change.
    /// </summary>
    /// <param name="file">
    /// The file whose status changed.
    /// </param>
    /// <param name="oldStatus">
    /// The status before the change.
    /// </param>
    /// <param name="newStatus">
    /// The status after the change; it equals the current <see cref="UploadFile.Status" /> when the event is raised.
    /// </param>
    public UploadFileStatusChangedEventArgs(UploadFile file, UploadFileStatus oldStatus, UploadFileStatus newStatus)
        : base(file)
    {
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }

    /// <summary>
    /// Gets the status before the change.
    /// </summary>
    public UploadFileStatus OldStatus { get; }

    /// <summary>
    /// Gets the status after the change.
    /// </summary>
    public UploadFileStatus NewStatus { get; }
}

/// <summary>
/// Carries the data of an action that the application can take over, such as <see cref="Upload.PreviewRequested" />
/// and <see cref="Upload.DownloadRequested" />.
/// </summary>
public sealed class UploadFileRequestEventArgs : UploadFileEventArgs
{
    /// <summary>
    /// Creates the arguments for one request.
    /// </summary>
    /// <param name="file">
    /// The file the action is requested for.
    /// </param>
    public UploadFileRequestEventArgs(UploadFile file)
        : base(file)
    {
    }

    /// <summary>
    /// Gets or sets whether a handler took care of the request. A handled request skips the default behavior of the
    /// control, if it has one.
    /// </summary>
    public bool Handled { get; set; }
}
