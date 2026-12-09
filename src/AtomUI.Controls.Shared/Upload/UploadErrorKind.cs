namespace AtomUI.Controls;

/// <summary>
/// The category of an upload failure.
/// </summary>
public enum UploadErrorKind
{
    /// <summary>
    /// No failure. Only a successful result has this value.
    /// </summary>
    None,

    /// <summary>
    /// The server could not be reached or the connection broke.
    /// </summary>
    Network,

    /// <summary>
    /// The server failed to handle a valid request.
    /// </summary>
    Server,

    /// <summary>
    /// The server refused the request, for example because it is unauthorized or malformed.
    /// </summary>
    Client,

    /// <summary>
    /// The content of the file could not be read.
    /// </summary>
    File,

    /// <summary>
    /// The failure has no known category.
    /// </summary>
    Unknown
}
