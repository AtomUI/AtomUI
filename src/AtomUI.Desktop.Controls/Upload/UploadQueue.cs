using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

internal sealed class UploadQueue
{
    private readonly Upload _owner;
    private readonly object _syncRoot = new();
    private readonly Dictionary<Guid, FileUploadTask> _tasks = new();
    private readonly FileUploadScheduler _scheduler;

    public UploadQueue(Upload owner, IFileUploadTransport? transport = null, int maxConcurrentTasks = 3)
    {
        _owner     = owner;
        _scheduler = new FileUploadScheduler(transport, maxConcurrentTasks);
    }

    internal Task SetTransportAsync(IFileUploadTransport? transport, CancellationToken cancellationToken = default)
    {
        return _scheduler.SetTransportAsync(transport, cancellationToken);
    }

    internal Task SetMaxConcurrentTasksAsync(int maxConcurrentTasks, CancellationToken cancellationToken = default)
    {
        return _scheduler.SetMaxConcurrentTasksAsync(maxConcurrentTasks, cancellationToken);
    }

    internal bool HasTransport => _scheduler.Transport is not null;

    internal bool TryEnqueue(UploadFileItem item, UploadFileInfo fileInfo)
    {
        if (!HasTransport)
        {
            return false;
        }

        var fileId = item.Id;
        var task = new FileUploadTask
        {
            // The scheduler can still be releasing the failed attempt when the UI retries this file.
            Id             = Guid.NewGuid(),
            UploadFileInfo = fileInfo,
            Context        = item.UserData
        };

        task.UploadProgressHandler  = (_, info, progress) => _owner.NotifyUploadProgress(task, item, info, progress);
        task.UploadCompletedHandler = (_, info, result) => HandleCompleted(fileId, task, item, info, result);
        task.UploadFailedHandler    = (_, info, result) => HandleFailed(fileId, task, item, info, result);
        task.UploadCancelledHandler = (_, info, result) => HandleCancelled(fileId, task, item, info, result);

        lock (_syncRoot)
        {
            if (!_tasks.TryAdd(fileId, task))
            {
                return false;
            }
        }

        _scheduler.EnqueueTask(task);
        return true;
    }

    internal bool IsCurrent(Guid id, FileUploadTask task)
    {
        lock (_syncRoot)
        {
            return _tasks.TryGetValue(id, out var current) && ReferenceEquals(current, task);
        }
    }

    internal async Task CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FileUploadTask? task;
        lock (_syncRoot)
        {
            _tasks.TryGetValue(id, out task);
        }

        if (task is null)
        {
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();
        await _scheduler.CancelUploadAsync(task);
        RemoveTask(id, task);
    }

    internal async Task CancelAllAsync(CancellationToken cancellationToken = default)
    {
        await _scheduler.CancelAllAsync(cancellationToken);
        lock (_syncRoot)
        {
            _tasks.Clear();
        }
    }

    private void HandleCompleted(Guid id, FileUploadTask task, UploadFileItem item, UploadFileInfo fileInfo, FileUploadResult result)
    {
        if (RemoveTask(id, task))
        {
            _owner.NotifyUploadCompleted(item, fileInfo, result);
        }
    }

    private void HandleFailed(Guid id, FileUploadTask task, UploadFileItem item, UploadFileInfo fileInfo, FileUploadResult result)
    {
        if (RemoveTask(id, task))
        {
            _owner.NotifyUploadFailed(item, fileInfo, result);
        }
    }

    private void HandleCancelled(Guid id, FileUploadTask task, UploadFileItem item, UploadFileInfo fileInfo, FileUploadResult result)
    {
        if (RemoveTask(id, task))
        {
            _owner.NotifyUploadCancelled(item, fileInfo, result);
        }
    }

    private bool RemoveTask(Guid id, FileUploadTask task)
    {
        lock (_syncRoot)
        {
            return _tasks.TryGetValue(id, out var current) && ReferenceEquals(current, task) && _tasks.Remove(id);
        }
    }
}
