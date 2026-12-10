using AtomUI.Controls;
using Avalonia.Platform.Storage;

namespace AtomUI.Desktop.Controls;

public partial class Upload
{
    internal Task ProcessStorageItemsAsync(
        UploadSource source,
        IReadOnlyList<IStorageItem> storageItems,
        UploadDirectoryDropMode directoryMode,
        int maxDirectoryDepth,
        int maxEnumeratedItems,
        CancellationToken cancellationToken = default)
    {
        return _inputPipeline.ProcessStorageItemsAsync(
            source,
            storageItems,
            directoryMode,
            maxDirectoryDepth,
            maxEnumeratedItems,
            cancellationToken);
    }

    internal Task ProcessInputFailureAsync(
        UploadSource source,
        UploadBatchFailureReason failureReason,
        Exception exception)
    {
        return _inputPipeline.ProcessFailureAsync(source, failureReason, exception);
    }

    internal async Task<UploadInputPipelineOptions> GetInputPipelineOptionsAsync()
    {
        UploadInputPipelineOptions? options = null;
        await InvokeOnUiThreadAsync(() =>
        {
            var fileTypes = AllowedFileTypes?.Select(fileType => new UploadFileTypeRule(
                fileType.Patterns?.ToArray() ?? [],
                fileType.MimeTypes?.ToArray() ?? [])).ToArray() ?? [];
            options = new UploadInputPipelineOptions(
                fileTypes,
                MaxFileSize,
                AdmissionPolicy,
                CountOverflowBehavior,
                MaxCount,
                IsMultipleEnabled);
        }).ConfigureAwait(false);
        return options!;
    }

    // Commits the admitted files of a batch on the UI thread; see CommitAcceptedFiles.
    internal async Task<IReadOnlyList<UploadFileInfo>> CommitAcceptedFilesAsync(
        IReadOnlyList<UploadCommitCandidate> files,
        UploadInputBatchOperation operation,
        UploadInputPipelineOptions options,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<UploadFileInfo>? rejectedFiles = null;
        await InvokeOnUiThreadAsync(() =>
            rejectedFiles = CommitAcceptedFiles(files, operation, options, cancellationToken)).ConfigureAwait(false);
        return rejectedFiles!;
    }

    private Task InvokeOnUiThreadAsync(Action action)
    {
        if (Dispatcher.CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        return Dispatcher.InvokeAsync(action).GetTask();
    }
}
