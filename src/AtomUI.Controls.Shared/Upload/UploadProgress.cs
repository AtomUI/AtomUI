namespace AtomUI.Controls;

/// <summary>
/// The progress of one upload attempt, in bytes.
/// </summary>
/// <param name="BytesSent">
/// The number of bytes sent so far.
/// </param>
/// <param name="TotalBytes">
/// The total number of bytes to send, or <see langword="null" /> when it is unknown.
/// </param>
public readonly record struct UploadProgress(long BytesSent, long? TotalBytes);
