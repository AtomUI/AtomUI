using AtomUI.Controls;
using Avalonia.Platform.Storage;

namespace AtomUI.Desktop.Controls;

internal sealed class UploadInputBatchOperation : IDisposable
{
    private readonly HashSet<IStorageItem> _ownedStorageItems =
        new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<IUploadFileSourceLease> _ownedSourceLeases =
        new(ReferenceEqualityComparer.Instance);
    private readonly List<UploadFile> _acceptedFiles = [];
    private readonly List<UploadRejectedItem> _rejectedItems = [];
    private bool _isDisposed;

    internal Guid BatchId { get; } = Guid.NewGuid();
    internal UploadSource Source { get; }
    internal UploadBatchStatus Status { get; private set; } = UploadBatchStatus.Completed;
    internal UploadBatchFailureReason? FailureReason { get; private set; }

    internal UploadInputBatchOperation(UploadSource source)
    {
        Source = source;
    }

    internal void AdoptStorageItem(IStorageItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ThrowIfDisposed();
        if (!_ownedStorageItems.Add(item))
        {
            throw new InvalidOperationException("The storage item is already owned by this input batch.");
        }
    }

    internal void ReleaseStorageItem(IStorageItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ThrowIfDisposed();
        if (!_ownedStorageItems.Remove(item))
        {
            throw new InvalidOperationException("The storage item is not owned by this input batch.");
        }
        item.Dispose();
    }

    internal UploadStorageFileSource PromoteStorageFile(IStorageFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        ThrowIfDisposed();
        if (!_ownedStorageItems.Remove(file))
        {
            throw new InvalidOperationException("The storage file is not owned by this input batch.");
        }

        UploadStorageFileSource source;
        try
        {
            source = new UploadStorageFileSource(file);
        }
        catch
        {
            file.Dispose();
            throw;
        }

        if (!_ownedSourceLeases.Add(source))
        {
            source.Dispose();
            throw new InvalidOperationException("The promoted file source is already owned by this input batch.");
        }
        return source;
    }

    // Gives the content source of a committed file to the UploadFile the owner created for it: the batch no longer
    // releases it. The pipeline admits only leases this batch owns. Called on the UI thread while the processing of
    // the batch waits for the commit.
    internal void HandOver(UploadFileInfo file)
    {
        ArgumentNullException.ThrowIfNull(file);
        ThrowIfDisposed();
        if (file.Source is IUploadFileSourceLease lease)
        {
            _ownedSourceLeases.Remove(lease);
        }
    }

    // Records a file the batch added to the list as accepted.
    internal void Accept(UploadFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        ThrowIfDisposed();
        _acceptedFiles.Add(file);
    }

    // Whether the source of the file is a lease this batch owns.
    internal bool OwnsSource(UploadFileInfo file)
    {
        ArgumentNullException.ThrowIfNull(file);
        return file.Source is IUploadFileSourceLease lease && _ownedSourceLeases.Contains(lease);
    }

    // Releases the source of a file the batch does not take, if the batch owns it. A source owned elsewhere is left
    // to its owner.
    private void ReleaseOwnedFileSource(UploadFileInfo file)
    {
        if (file.Source is IUploadFileSourceLease lease && _ownedSourceLeases.Remove(lease))
        {
            lease.Dispose();
        }
    }

    internal void Reject(UploadRejectedItem rejection)
    {
        ArgumentNullException.ThrowIfNull(rejection);
        ThrowIfDisposed();
        _rejectedItems.Add(rejection);
    }

    internal void Reject(UploadFileInfo file, UploadRejectedItem rejection)
    {
        ArgumentNullException.ThrowIfNull(file);
        ThrowIfDisposed();
        ReleaseOwnedFileSource(file);
        Reject(rejection);
    }

    internal void SetTerminalState(
        UploadBatchStatus status,
        UploadBatchFailureReason? failureReason)
    {
        if ((status == UploadBatchStatus.Failed) != failureReason.HasValue)
        {
            throw new ArgumentException("FailureReason must be set if and only if Status is Failed.");
        }

        Status        = status;
        FailureReason = failureReason;
    }

    internal UploadBatchCompletedEventArgs CreateCompletedEventArgs()
    {
        return new UploadBatchCompletedEventArgs(
            BatchId,
            Source,
            Status,
            FailureReason,
            _acceptedFiles.ToArray(),
            _rejectedItems.ToArray());
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }
        _isDisposed = true;

        var storageItems = _ownedStorageItems.ToArray();
        var sourceLeases = _ownedSourceLeases.ToArray();
        _ownedStorageItems.Clear();
        _ownedSourceLeases.Clear();

        List<Exception>? exceptions = null;
        foreach (var storageItem in storageItems)
        {
            try
            {
                storageItem.Dispose();
            }
            catch (Exception ex)
            {
                (exceptions ??= []).Add(ex);
            }
        }

        foreach (var sourceLease in sourceLeases)
        {
            try
            {
                sourceLease.Dispose();
            }
            catch (Exception ex)
            {
                (exceptions ??= []).Add(ex);
            }
        }

        if (exceptions is not null)
        {
            throw new AggregateException(exceptions);
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
    }
}
