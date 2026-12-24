using Avalonia.Platform.Storage;

namespace AtomUI.Desktop.Controls;

internal sealed class UploadInputCandidate
{
    internal IStorageFile StorageFile { get; }
    internal string Name { get; }
    internal Uri? Path { get; }

    internal string? RelativePath { get; }

    internal UploadInputCandidate(IStorageFile storageFile, string name, string? relativeDirectory)
    {
        ArgumentNullException.ThrowIfNull(storageFile);
        StorageFile = storageFile;
        Name         = name;
        Path         = storageFile.Path;
        RelativePath = relativeDirectory is null ? null : $"{relativeDirectory}/{Name}";
    }
}

internal sealed record UploadStorageEnumerationResult(
    IReadOnlyList<UploadInputCandidate> Candidates,
    IReadOnlyList<UploadRejectedItem> RejectedItems);
