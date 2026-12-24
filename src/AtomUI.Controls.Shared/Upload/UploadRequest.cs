namespace AtomUI.Controls;

/// <summary>
/// The values of one file that an upload attempt sends, taken when the attempt starts. A transport can read it on any
/// thread. Each attempt gets its own instance; instances compare by reference.
/// </summary>
public sealed class UploadRequest
{
    /// <summary>
    /// Creates the values of one upload attempt.
    /// </summary>
    /// <param name="fileId">
    /// The <see cref="UploadFile.Id" /> of the file.
    /// </param>
    /// <param name="name">
    /// The file name.
    /// </param>
    /// <param name="size">
    /// The size of the file in bytes, or <see langword="null" /> when it is unknown.
    /// </param>
    /// <param name="contentType">
    /// The MIME type of the content, or <see langword="null" /> when it is unknown.
    /// </param>
    /// <param name="userData">
    /// The value of <see cref="UploadFile.UserData" /> when the attempt started.
    /// </param>
    /// <param name="source">
    /// The source to read the content from. It stays valid until the attempt ends.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="name" /> is null, empty or white space.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    public UploadRequest(
        Guid fileId,
        string name,
        long? size,
        string? contentType,
        object? userData,
        IUploadFileSource source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(source);
        FileId      = fileId;
        Name        = name;
        Size        = size;
        ContentType = contentType;
        UserData    = userData;
        Source      = source;
    }

    /// <summary>
    /// Gets the <see cref="UploadFile.Id" /> of the file.
    /// </summary>
    public Guid FileId { get; }

    /// <summary>
    /// Gets the file name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the relative path supplied for a directory upload, when available.
    /// </summary>
    public string? RelativePath { get; internal init; }

    /// <summary>
    /// Gets the last modification time supplied by the source, when known.
    /// </summary>
    public DateTimeOffset? DateModified { get; internal init; }


    /// <summary>
    /// Gets the size of the file in bytes, or <see langword="null" /> when it is unknown.
    /// </summary>
    public long? Size { get; }

    /// <summary>
    /// Gets the MIME type of the content, or <see langword="null" /> when it is unknown.
    /// </summary>
    public string? ContentType { get; }

    /// <summary>
    /// Gets the value of <see cref="UploadFile.UserData" /> when the attempt started.
    /// </summary>
    public object? UserData { get; }

    /// <summary>
    /// Gets the source to read the content from. It stays valid until the attempt ends.
    /// </summary>
    public IUploadFileSource Source { get; }
}
