using System.Diagnostics;
using System.Runtime.ExceptionServices;
using AtomUI.Controls;
using Avalonia.Platform.Storage;

namespace AtomUI.Desktop.Controls;

// Runs the input batches of one Upload. Batches are started, tracked and canceled on the UI thread of the owner;
// their processing runs on the thread pool and commits files through the owner on the UI thread.
internal sealed class UploadInputPipeline
{
    private readonly Upload _owner;
    private readonly SemaphoreSlim _arrivalGate = new(1, 1);
    private readonly HashSet<Task> _activeOperations = [];
    private CancellationTokenSource _generationCancellation = new();

    // Set while the owner is detached from the visual tree: every new batch starts canceled.
    private bool _isSuspended;

    internal UploadInputPipeline(Upload owner)
    {
        _owner = owner;
    }

    internal Task<UploadAdmissionResult> ProcessFilesAsync(
        UploadSource source,
        IReadOnlyList<UploadFileInfo> files,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(files);
        var operation = new UploadInputBatchOperation(source);
        return TrackOperation(operation, (batch, options, token) =>
            ProcessFileInfosAsync(batch, files, options, token), cancellationToken);
    }

    internal Task ProcessStorageItemsAsync(
        UploadSource source,
        IReadOnlyList<IStorageItem> storageItems,
        UploadDirectoryDropMode directoryMode,
        int maxDirectoryDepth,
        int maxEnumeratedItems,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(storageItems);
        _owner.VerifyAccess();

        // The whole list is checked before any item is adopted. The caller handed the items over, so a list with a
        // null releases every item it has instead of leaving some adopted by a batch that never runs.
        var seenStorageItems = new HashSet<IStorageItem>(ReferenceEqualityComparer.Instance);
        var snapshot = new List<IStorageItem>(storageItems.Count);
        var hasNull = false;
        foreach (var storageItem in storageItems)
        {
            if (storageItem is null)
            {
                hasNull = true;
            }
            else if (seenStorageItems.Add(storageItem))
            {
                snapshot.Add(storageItem);
            }
        }

        if (hasNull)
        {
            foreach (var storageItem in snapshot)
            {
                try
                {
                    storageItem.Dispose();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Upload storage item release failed: {ex.Message}");
                }
            }

            throw new ArgumentException("The storage items contain null.", nameof(storageItems));
        }

        var operation = new UploadInputBatchOperation(source);
        foreach (var storageItem in snapshot)
        {
            operation.AdoptStorageItem(storageItem);
        }

        return TrackOperation(operation, async (batch, options, token) =>
        {
            var enumeration = await UploadStorageItemEnumerator.EnumerateAsync(
                batch,
                snapshot,
                directoryMode,
                maxDirectoryDepth,
                maxEnumeratedItems,
                options.IsMultipleEnabled,
                token).ConfigureAwait(false);

            foreach (var rejection in enumeration.RejectedItems)
            {
                batch.Reject(rejection);
            }

            var fileInfos = new List<UploadFileInfo>(enumeration.Candidates.Count);
            foreach (var candidate in enumeration.Candidates)
            {
                token.ThrowIfCancellationRequested();
                StorageItemProperties properties;
                long? size;
                try
                {
                    ArgumentException.ThrowIfNullOrWhiteSpace(candidate.Name);
                    properties = await candidate.StorageFile.GetBasicPropertiesAsync()
                                                .WaitAsync(token)
                                                .ConfigureAwait(false);
                    size = properties.Size switch
                    {
                        null => null,
                        <= long.MaxValue => (long)properties.Size.Value,
                        _ => throw new OverflowException("The storage item size exceeds Int64.MaxValue.")
                    };
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Upload storage metadata read failed for '{candidate.Name}': {ex.Message}");
                    batch.ReleaseStorageItem(candidate.StorageFile);
                    batch.Reject(new UploadRejectedItem(
                        candidate.Name,
                        candidate.Path,
                        UploadRejectionReason.StorageReadFailed,
                        message: "The storage file could not be read."));
                    continue;
                }

                fileInfos.Add(CreateStorageFileInfo(batch, candidate, properties, size));
            }

            await ProcessFileInfosAsync(batch, fileInfos, options, token)
                .ConfigureAwait(false);
        }, cancellationToken);
    }

    internal Task ProcessFailureAsync(
        UploadSource source,
        UploadBatchFailureReason failureReason,
        Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return TrackTerminalFailure(source, failureReason, exception);
    }

    // Cancels every running batch. The task completes when they have ended, whatever their outcome; each batch
    // reports its own outcome through its task and its completion event. It never faults.
    internal Task CancelAllAsync()
    {
        _owner.VerifyAccess();
        var oldGeneration = _generationCancellation;
        _generationCancellation = new CancellationTokenSource();
        var activeOperations = _activeOperations.ToArray();
        try
        {
            oldGeneration.Cancel();
        }
        catch (AggregateException ex)
        {
            // A cancellation callback of a policy threw; the batches still end on their own.
            Debug.WriteLine($"Upload input cancellation callback failed: {ex.Message}");
        }

        return WaitForOperationsAsync(oldGeneration, activeOperations);
    }

    // Cancels the running batches and makes every later batch start canceled, until Resume is called.
    internal void Suspend()
    {
        _isSuspended = true;
        Upload.ObserveInBackground(CancelAllAsync());
    }

    internal void Resume()
    {
        _owner.VerifyAccess();
        _isSuspended = false;
    }

    private static async Task WaitForOperationsAsync(CancellationTokenSource generation, Task[] operations)
    {
        foreach (var operation in operations)
        {
            try
            {
                await operation.ConfigureAwait(false);
            }
            catch (Exception)
            {
                // The batch reported its outcome to its own caller.
            }
        }

        generation.Dispose();
    }

    private Task<UploadAdmissionResult> TrackOperation(
        UploadInputBatchOperation operation,
        Func<UploadInputBatchOperation, UploadInputPipelineOptions, CancellationToken, Task> process,
        CancellationToken cancellationToken,
        UploadBatchFailureReason processingFailureReason = UploadBatchFailureReason.ProcessingFailed)
    {
        _owner.VerifyAccess();
        var linkedCancellation = CancellationTokenSource.CreateLinkedTokenSource(
            _generationCancellation.Token,
            cancellationToken);
        if (_isSuspended)
        {
            // The batch still runs to its end, so that it releases what it holds and reports a canceled batch.
            linkedCancellation.Cancel();
        }

        var operationTask = ExecuteAsync(operation, process, linkedCancellation, processingFailureReason);
        _activeOperations.Add(operationTask);
        return ObserveOperationAsync(operationTask);
    }

    private async Task<UploadAdmissionResult> ExecuteAsync(
        UploadInputBatchOperation operation,
        Func<UploadInputBatchOperation, UploadInputPipelineOptions, CancellationToken, Task> process,
        CancellationTokenSource linkedCancellation,
        UploadBatchFailureReason processingFailureReason)
    {
        var gateEntered = false;
        var wasCancelled = false;
        Exception? terminalException = null;
        try
        {
            // The batch never runs inside the call that started it, so AdmissionCompleted is raised only after the caller
            // has its task, even for a batch that starts canceled.
            await Task.Yield();
            await _arrivalGate.WaitAsync(linkedCancellation.Token).ConfigureAwait(false);
            gateEntered = true;
            var options = await _owner.GetInputPipelineOptionsAsync().ConfigureAwait(false);
            await Task.Run(
                () => process(operation, options, linkedCancellation.Token),
                CancellationToken.None).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (linkedCancellation.IsCancellationRequested)
        {
            wasCancelled = true;
            terminalException = ex;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Upload input batch failed: {ex.Message}");
            terminalException = ex;
        }

        Exception? cleanupException = null;
        try
        {
            operation.Dispose();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Upload input batch cleanup failed: {ex.Message}");
            cleanupException = ex;
            terminalException = CombineExceptions(terminalException, ex);
        }

        var status = cleanupException is not null || terminalException is not null && !wasCancelled
            ? UploadBatchStatus.Failed
            : wasCancelled
                ? UploadBatchStatus.Cancelled
                : UploadBatchStatus.Completed;
        UploadBatchFailureReason? failureReason = status == UploadBatchStatus.Failed
            ? processingFailureReason
            : null;
        operation.SetTerminalState(status, failureReason);
        var result = operation.CreateAdmissionResult();

        try
        {
            await _owner.RaiseAdmissionCompletedAsync(result).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            terminalException = CombineExceptions(terminalException, ex);
        }
        finally
        {
            if (gateEntered)
            {
                _arrivalGate.Release();
            }
            linkedCancellation.Dispose();
        }

        if (terminalException is not null)
        {
            ExceptionDispatchInfo.Capture(terminalException).Throw();
        }

        return result;
    }

    private Task TrackTerminalFailure(
        UploadSource source,
        UploadBatchFailureReason failureReason,
        Exception exception)
    {
        var operation = new UploadInputBatchOperation(source);
        return TrackOperation(
            operation,
            (_, _, _) => Task.FromException(exception),
            CancellationToken.None,
            failureReason);
    }

    private async Task<UploadAdmissionResult> ObserveOperationAsync(Task<UploadAdmissionResult> operationTask)
    {
        try
        {
            return await operationTask.ConfigureAwait(false);
        }
        finally
        {
            if (_owner.Dispatcher.CheckAccess())
            {
                _activeOperations.Remove(operationTask);
            }
            else
            {
                _owner.Dispatcher.Post(() => _activeOperations.Remove(operationTask));
            }
        }
    }

    private async Task ProcessFileInfosAsync(
        UploadInputBatchOperation operation,
        IReadOnlyList<UploadFileInfo> files,
        UploadInputPipelineOptions options,
        CancellationToken cancellationToken)
    {
        var candidates = new List<UploadCommitCandidate>(files.Count);
        var claimedLeases = new HashSet<IUploadFileSourceLease>(ReferenceEqualityComparer.Instance);

        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(file);

            // A lease belongs to the upload that created it. One that this batch does not own, or that an earlier file
            // of this batch already claimed, comes from a description fed again and is refused before any other rule,
            // so that only its owner ever releases it.
            if (file.Source is IUploadFileSourceLease lease &&
                (!operation.OwnsSource(file) || !claimedLeases.Add(lease)))
            {
                operation.Reject(new UploadRejectedItem(
                    file.Name,
                    file.Path,
                    UploadRejectionReason.UnsupportedStorageItem,
                    message: "The file source belongs to another upload."));
                continue;
            }

            var admission = await UploadFileAdmissionService.EvaluateAsync(
                operation.BatchId,
                operation.Source,
                file,
                options.AllowedFileTypes,
                options.MaxFileSize,
                options.AdmissionPolicy,
                cancellationToken).ConfigureAwait(false);
            if (admission.IsAccepted)
            {
                candidates.Add(new UploadCommitCandidate(file, null));
            }
            else if (admission.IsKeptInList)
            {
                // Reported now; the batch keeps the source until the commit hands it to the rejected file, and
                // releases it itself if the commit never happens.
                operation.Reject(admission.Rejection!);
                candidates.Add(new UploadCommitCandidate(file, admission.Rejection!.Message));
            }
            else
            {
                operation.Reject(file, admission.Rejection!);
            }
        }

        if (candidates.Count == 0)
        {
            return;
        }

        var rejectedFiles = await _owner.CommitAcceptedFilesAsync(candidates, operation, options, cancellationToken)
                                        .ConfigureAwait(false);

        foreach (var file in rejectedFiles)
        {
            operation.Reject(file, CreateCountRejection(file));
        }
    }

    private static UploadRejectedItem CreateCountRejection(UploadFileInfo file)
    {
        return new UploadRejectedItem(
            file.Name,
            file.Path,
            UploadRejectionReason.CountLimitExceeded,
            message: "The upload count limit has been reached.");
    }

    private static UploadFileInfo CreateStorageFileInfo(
        UploadInputBatchOperation operation,
        UploadInputCandidate candidate,
        StorageItemProperties properties,
        long? size)
    {
        var source = operation.PromoteStorageFile(candidate.StorageFile);
        return new UploadFileInfo(
            candidate.Name,
            source,
            candidate.Path,
            size,
            dateCreated: properties.DateCreated,
            dateModified: properties.DateModified)
        {
            RelativePath = candidate.RelativePath
        };
    }

    private static Exception CombineExceptions(Exception? first, Exception second)
    {
        return first is null
            ? second
            : new AggregateException(first, second).Flatten();
    }
}

internal sealed record UploadFileTypeRule(
    IReadOnlyList<string> Patterns,
    IReadOnlyList<string> MimeTypes);

internal sealed record UploadInputPipelineOptions(
    IReadOnlyList<UploadFileTypeRule> AllowedFileTypes,
    long? MaxFileSize,
    IUploadAdmissionPolicy? AdmissionPolicy,
    UploadCountOverflowBehavior CountOverflowBehavior,
    int MaxCount,
    bool IsMultipleEnabled);

// A file that passed the admission and goes to the commit: accepted, or, with a message, rejected but kept in the list.
internal sealed record UploadCommitCandidate(
    UploadFileInfo File,
    string? RejectedInListMessage);
