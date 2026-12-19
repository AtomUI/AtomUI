using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace AtomUI.Controls;

/// <summary>
/// Runs the uploads of an upload control: it keeps the queue, starts transport calls up to a concurrency limit and
/// writes progress and results back to the items.
/// </summary>
/// <remarks>
/// All state is read and written on one thread, the one the given synchronization context runs on; every internal
/// member must be called there. Transport calls run on the thread pool, and their progress and results are posted
/// back through the context. Progress reports can arrive on any thread and are coalesced into at most one pending
/// post. The scheduler holds an item from the moment it is queued until its transport call has exited, or until it is
/// canceled while queued; after that it keeps no reference to it. An exception that an item or a
/// <see cref="HasWorkChanged" /> handler throws does not interrupt the scheduler: it is posted to the context and
/// rethrown there, and the scheduler continues as the item's state allows.
/// </remarks>
internal sealed class UploadScheduler
{
    private static readonly SendOrPostCallback FinishCallback = static state =>
    {
        var entry = (Entry)state!;
        entry.Scheduler.Finish(entry);
    };

    private static readonly SendOrPostCallback ProgressCallback =
        static state => ((UploadScheduler)state!).ApplyPendingProgress();

    private static readonly SendOrPostCallback RethrowCallback =
        static state => ((ExceptionDispatchInfo)state!).Throw();

    private static readonly Action<Task<UploadResult>, object?> CallExitedContinuation = OnCallExited;

    private readonly SynchronizationContext _context;
    private readonly Func<bool> _checkAccess;

    // Every entry the scheduler holds: queued ones and those whose transport call has not exited.
    private readonly Dictionary<IUploadWorkItem, Entry> _entries = new(ReferenceEqualityComparer.Instance);
    private readonly LinkedList<Entry> _queue = new();

    // Entries whose transport call has not exited, including canceled ones; each holds a slot.
    private readonly List<Entry> _running = new();

    private IUploadTransport? _transport;
    private int _maxConcurrency;
    private bool _hasWork;

    // 1 while a progress update is posted and has not run yet. Written from any thread.
    private int _isProgressPending;

    /// <summary>
    /// Creates a scheduler that works on the thread of <paramref name="context" />.
    /// </summary>
    /// <param name="context">
    /// The context that progress and results are posted to. It must run its callbacks on the scheduler's thread.
    /// </param>
    /// <param name="checkAccess">
    /// Returns whether the calling thread is the scheduler's thread; the control passes the UI thread check.
    /// </param>
    /// <param name="maxConcurrency">
    /// The number of transport calls that can run at the same time; at least 1.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxConcurrency" /> is less than 1.
    /// </exception>
    internal UploadScheduler(SynchronizationContext context, Func<bool> checkAccess, int maxConcurrency = 3)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(checkAccess);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxConcurrency, 1);
        _context        = context;
        _checkAccess    = checkAccess;
        _maxConcurrency = maxConcurrency;
    }

    /// <summary>
    /// Gets or sets the transport that uploads started from now on use. Running uploads keep the transport they
    /// started with. A queued item that reaches a free slot while the transport is <see langword="null" /> is canceled.
    /// </summary>
    internal IUploadTransport? Transport
    {
        get
        {
            Debug.Assert(_checkAccess());
            return _transport;
        }
        set
        {
            Debug.Assert(_checkAccess());
            _transport = value;
        }
    }

    /// <summary>
    /// Gets or sets the number of transport calls that can run at the same time. Raising it starts waiting items at
    /// once; lowering it does not interrupt running calls, it only delays new starts. A canceled call keeps its slot
    /// until it has exited.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value is less than 1.
    /// </exception>
    internal int MaxConcurrency
    {
        get
        {
            Debug.Assert(_checkAccess());
            return _maxConcurrency;
        }
        set
        {
            Debug.Assert(_checkAccess());
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
            _maxConcurrency = value;
            try
            {
                Pump();
            }
            finally
            {
                UpdateHasWork();
            }
        }
    }

    /// <summary>
    /// Gets whether an item is queued or uploading.
    /// </summary>
    internal bool HasWork
    {
        get
        {
            Debug.Assert(_checkAccess());
            return ComputeHasWork();
        }
    }

    // Exists for UploadSchedulerTests, which assert that the scheduler lets go of every item.
    /// <summary>
    /// Gets the number of items the scheduler holds a reference to.
    /// </summary>
    internal int TrackedItemCount
    {
        get
        {
            Debug.Assert(_checkAccess());
            return _entries.Count;
        }
    }

    // Exists for UploadSchedulerTests, which count the disposals of the sources.
    /// <summary>
    /// Gets or sets the factory of the cancellation source each transport call gets. Tests replace it to count
    /// disposals; the scheduler disposes every source it creates exactly once, after the transport call has exited.
    /// </summary>
    internal Func<CancellationTokenSource> CancellationSourceFactory { get; set; } =
        static () => new CancellationTokenSource();

    /// <summary>
    /// Occurs on the scheduler's thread when <see cref="HasWork" /> changes.
    /// </summary>
    internal event Action? HasWorkChanged;

    /// <summary>
    /// Queues an item for upload and moves it to <see cref="UploadFileStatus.Queued" />.
    /// </summary>
    /// <param name="item">
    /// The item to upload.
    /// </param>
    /// <returns>
    /// The outcome of this entry, independent of later attempts. A request that cannot be queued
    /// completes immediately with a reason and leaves the item unchanged.
    /// </returns>
    internal Task<UploadAttemptOutcome> EnqueueAsync(IUploadWorkItem item)
    {
        Debug.Assert(_checkAccess());
        ArgumentNullException.ThrowIfNull(item);
        if (GetNotStartedReason(item) is { } reason)
        {
            return Task.FromResult(UploadAttemptOutcome.NotStarted(reason));
        }

        // The entry is registered before the status change, so that a status handler finds it.
        var entry = new Entry(this, item);
        _entries.Add(item, entry);
        entry.Node = _queue.AddLast(entry);
        try
        {
            TryApplyStatus(item, UploadFileStatus.Queued);
            if (entry.State == EntryState.Queued && item.Status != UploadFileStatus.Queued)
            {
                // The item refused to be queued.
                RemoveQueued(entry);
                entry.Completion.TrySetResult(UploadAttemptOutcome.NotStarted(UploadNotStartedReason.InvalidStatus));
            }

            Pump();
        }
        finally
        {
            UpdateHasWork();
        }

        return entry.Completion.Task;
    }

    internal UploadNotStartedReason? GetNotStartedReason(IUploadWorkItem item)
    {
        Debug.Assert(_checkAccess());
        if (_entries.ContainsKey(item) || item.IsAttemptActive)
        {
            return UploadNotStartedReason.AlreadyInProgress;
        }
        if (item.Status is not (UploadFileStatus.Ready or UploadFileStatus.Failed or UploadFileStatus.Cancelled))
        {
            return UploadNotStartedReason.InvalidStatus;
        }
        if (item.Source is null)
        {
            return UploadNotStartedReason.MissingSource;
        }
        return _transport is null ? UploadNotStartedReason.MissingTransport : null;
    }

    /// <summary>
    /// Cancels the upload of an item. A queued item moves to <see cref="UploadFileStatus.Cancelled" /> at once. An
    /// uploading item moves to <see cref="UploadFileStatus.Cancelled" /> at once and its transport call is asked to
    /// stop; whatever the call returns later is dropped. Other items are left unchanged.
    /// </summary>
    /// <param name="item">
    /// The item to cancel.
    /// </param>
    /// <param name="attempt">
    /// When present, only cancel the entry that produced this completion task.
    /// </param>
    /// <returns>
    /// A task that completes when no transport call for the item is running anymore. It never faults.
    /// </returns>
    internal Task CancelAsync(IUploadWorkItem item, Task<UploadAttemptOutcome>? attempt = null)
    {
        Debug.Assert(_checkAccess());
        ArgumentNullException.ThrowIfNull(item);
        if (!_entries.TryGetValue(item, out var entry) ||
            (attempt is not null && !ReferenceEquals(entry.Completion.Task, attempt)))
        {
            return Task.CompletedTask;
        }

        try
        {
            switch (entry.State)
            {
                case EntryState.Queued:
                    RemoveQueued(entry);
                    TryApplyStatus(item, UploadFileStatus.Cancelled);
                    entry.Completion.TrySetResult(UploadAttemptOutcome.Cancelled);
                    return Task.CompletedTask;
                case EntryState.Uploading:
                    Abandon(entry);
                    TryApplyStatus(item, UploadFileStatus.Cancelled);
                    entry.Completion.TrySetResult(UploadAttemptOutcome.Cancelled);
                    return entry.Exit.Task;
                default:
                    return entry.Exit.Task;
            }
        }
        finally
        {
            UpdateHasWork();
        }
    }

    private void RemoveQueued(Entry entry)
    {
        Debug.Assert(entry.State == EntryState.Queued && entry.Node is not null && entry.Item is not null);
        _queue.Remove(entry.Node);
        entry.Node = null;
        _entries.Remove(entry.Item);
        entry.Item  = null;
        entry.State = EntryState.Done;
    }

    // Stops delivering to the item and asks the transport call to stop. The entry keeps the item until the call
    // exits, because the item's attempt has to be ended then.
    private void Abandon(Entry entry)
    {
        Debug.Assert(entry.State == EntryState.Uploading);
        entry.State = EntryState.Abandoned;
        entry.Sink.Close();
        var cancellation = Volatile.Read(ref entry.Cancellation);
        if (cancellation is null)
        {
            return;
        }

        try
        {
            cancellation.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // The call already exited while its result could not be posted; there is nothing left to cancel.
        }
        catch (AggregateException ex)
        {
            // A cancellation callback the transport registered threw; the call still has to exit on its own.
            ReportException(ex);
        }
    }

    // Starts queued items while slots are free. Every start takes its item out of the queue, whatever happens, so
    // the loop always ends; it reads the queue again each time, because a status handler can change it.
    private void Pump()
    {
        while (_running.Count < _maxConcurrency && _queue.First is { } node)
        {
            Start(node.Value);
        }
    }

    private void Start(Entry entry)
    {
        var item      = entry.Item!;
        var transport = _transport;
        if (transport is null || item.Source is null)
        {
            CancelQueued(entry, item);
            return;
        }

        // Everything that can fail on the scheduler's side comes before the entry changes.
        CancellationTokenSource cancellation;
        try
        {
            cancellation = CancellationSourceFactory();
        }
        catch (Exception ex)
        {
            ReportException(ex);
            CancelQueued(entry, item);
            return;
        }

        _queue.Remove(entry.Node!);
        entry.Node         = null;
        entry.State        = EntryState.Uploading;
        entry.Cancellation = cancellation;
        _running.Add(entry);

        TryApplyStatus(item, UploadFileStatus.Uploading);
        if (!item.IsAttemptActive)
        {
            // The item refused the attempt. No call runs, so the entry gives its slot back at once.
            var wasUploading = entry.State == EntryState.Uploading;
            Retire(entry, item);
            if (wasUploading && item.Status == UploadFileStatus.Queued)
            {
                TryApplyStatus(item, UploadFileStatus.Cancelled);
            }

            entry.Completion.TrySetResult(UploadAttemptOutcome.Cancelled);
            entry.Exit.TrySetResult();
            return;
        }

        if (entry.State != EntryState.Uploading)
        {
            // A status handler canceled the item before the transport was called.
            Launch(entry, Task.FromCanceled<UploadResult>(new CancellationToken(canceled: true)));
            return;
        }

        UploadRequest request;
        try
        {
            request = item.CreateRequest();
        }
        catch (Exception ex)
        {
            Launch(entry, Task.FromResult(UploadResult.Failure(UploadErrorKind.File, ex.Message, ex)));
            return;
        }

        var sink  = entry.Sink;
        var token = cancellation.Token;
        Launch(entry, Task.Run(() => InvokeAsync(transport, request, sink, token)));
    }

    private void CancelQueued(Entry entry, IUploadWorkItem item)
    {
        RemoveQueued(entry);
        TryApplyStatus(item, UploadFileStatus.Cancelled);
        entry.Completion.TrySetResult(UploadAttemptOutcome.Cancelled);
    }

    private static async Task<UploadResult> InvokeAsync(
        IUploadTransport transport,
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken)
    {
        var call = transport.UploadAsync(request, progress, cancellationToken) ??
                   throw new InvalidOperationException("The upload transport returned no task.");
        return await call.ConfigureAwait(false) ??
               throw new InvalidOperationException("The upload transport returned no result.");
    }

    private void Launch(Entry entry, Task<UploadResult> call)
    {
        entry.Call = call;
        call.ContinueWith(
            CallExitedContinuation,
            entry,
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }

    // Runs on the thread the call completed on.
    private static void OnCallExited(Task<UploadResult> call, object? state)
    {
        if (call.IsFaulted)
        {
            // Observes the exception here, so that it is never reported as unobserved even if the post fails.
            _ = call.Exception;
        }

        var entry = (Entry)state!;
        try
        {
            entry.Scheduler._context.Post(FinishCallback, entry);
        }
        catch (Exception ex)
        {
            // The context no longer runs callbacks, so Finish will not run. Releases here what is safe to release
            // off the scheduler's thread; the item itself can only be touched on that thread.
            Debug.WriteLine($"Upload result could not be posted to the scheduler context: {ex.Message}");
            Interlocked.Exchange(ref entry.Cancellation, null)?.Dispose();
            entry.Sink.Close();
            entry.Completion.TrySetResult(UploadAttemptOutcome.Cancelled);
            entry.Exit.TrySetResult();
        }
    }

    private void Finish(Entry entry)
    {
        Debug.Assert(_checkAccess());
        Debug.Assert(entry.State is EntryState.Uploading or EntryState.Abandoned && entry.Item is not null);
        var item    = entry.Item!;
        var call    = entry.Call!;
        var deliver = entry.State == EntryState.Uploading;
        Retire(entry, item);
        try
        {
            if (item.IsAttemptActive)
            {
                TryEndAttempt(item);
            }

            // The scheduler cancels a call only when it abandons the entry, so a delivered call that ended in a
            // cancellation was not canceled by the scheduler.
            UploadResult? result = null;
            if (deliver && item.Status == UploadFileStatus.Uploading)
            {
                // Applying the result can synchronously trigger a retry that clears the live file.
                result = GetOutcome(call);
                TryApplyResult(item, result);
            }

            entry.Completion.TrySetResult(new UploadAttemptOutcome(result, null));
            entry.Exit.TrySetResult();
            Pump();
        }
        finally
        {
            UpdateHasWork();
        }
    }

    // Lets go of the item and of everything the entry holds for its call.
    private void Retire(Entry entry, IUploadWorkItem item)
    {
        _running.Remove(entry);
        _entries.Remove(item);
        entry.Sink.Close();
        Interlocked.Exchange(ref entry.Cancellation, null)?.Dispose();
        entry.Call  = null;
        entry.Item  = null;
        entry.State = EntryState.Done;
    }

    private static UploadResult GetOutcome(Task<UploadResult> call)
    {
        try
        {
            return call.GetAwaiter().GetResult();
        }
        catch (OperationCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            return UploadResult.Failure(UploadErrorKind.Network, null, ex);
        }
        catch (Exception ex)
        {
            return UploadResult.Failure(UploadErrorKind.Unknown, null, ex);
        }
    }

    // Called on any thread by a progress sink. It never throws, so a transport's report cannot fail.
    private void RequestProgressUpdate()
    {
        if (Interlocked.CompareExchange(ref _isProgressPending, 1, 0) != 0)
        {
            return;
        }

        try
        {
            _context.Post(ProgressCallback, this);
        }
        catch (Exception ex)
        {
            // Lets a later report try again instead of leaving the update pending forever.
            Volatile.Write(ref _isProgressPending, 0);
            Debug.WriteLine($"Upload progress could not be posted to the scheduler context: {ex.Message}");
        }
    }

    private void ApplyPendingProgress()
    {
        Debug.Assert(_checkAccess());

        // Cleared before the values are taken: a report that comes after this point posts again.
        Interlocked.Exchange(ref _isProgressPending, 0);
        if (_running.Count == 0)
        {
            return;
        }

        // A progress handler can start, cancel or finish entries, so the loop works on a copy.
        foreach (var entry in _running.ToArray())
        {
            if (entry.State != EntryState.Uploading || entry.Sink.TakeLatest() is not { } progress)
            {
                continue;
            }

            if (entry.Item is { Status: UploadFileStatus.Uploading } item)
            {
                try
                {
                    item.ApplyProgress(progress.BytesSent, progress.TotalBytes);
                }
                catch (Exception ex)
                {
                    ReportException(ex);
                }
            }
        }
    }

    private void TryApplyStatus(IUploadWorkItem item, UploadFileStatus status)
    {
        try
        {
            item.ApplyStatus(status);
        }
        catch (Exception ex)
        {
            ReportException(ex);
        }
    }

    private void TryApplyResult(IUploadWorkItem item, UploadResult result)
    {
        try
        {
            item.ApplyResult(result);
        }
        catch (Exception ex)
        {
            ReportException(ex);
        }
    }

    private void TryEndAttempt(IUploadWorkItem item)
    {
        try
        {
            item.EndAttempt();
        }
        catch (Exception ex)
        {
            ReportException(ex);
        }
    }

    // Hands an exception of an item or a handler to the context, which rethrows it as an unhandled exception of its
    // thread, so that the operation that ran into it can finish.
    private void ReportException(Exception exception)
    {
        try
        {
            _context.Post(RethrowCallback, ExceptionDispatchInfo.Capture(exception));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Upload scheduler exception could not be posted: {exception}; {ex.Message}");
        }
    }

    private bool ComputeHasWork()
    {
        if (_queue.Count > 0)
        {
            return true;
        }

        foreach (var entry in _running)
        {
            if (entry.State == EntryState.Uploading)
            {
                return true;
            }
        }

        return false;
    }

    private void UpdateHasWork()
    {
        var hasWork = ComputeHasWork();
        if (hasWork == _hasWork)
        {
            return;
        }

        _hasWork = hasWork;
        try
        {
            HasWorkChanged?.Invoke();
        }
        catch (Exception ex)
        {
            ReportException(ex);
        }
    }

    private enum EntryState
    {
        // Waiting in the queue.
        Queued,

        // The transport call runs and its outcome goes to the item.
        Uploading,

        // The transport call runs, but the item was canceled; the outcome is dropped.
        Abandoned,

        // The scheduler no longer holds the item.
        Done
    }

    // One upload of one item, from queuing until the transport call exits.
    private sealed class Entry
    {
        // Created when the call starts and disposed once, by whoever takes it out of this field.
        public CancellationTokenSource? Cancellation;

        public Entry(UploadScheduler scheduler, IUploadWorkItem item)
        {
            Scheduler = scheduler;
            Item      = item;
            Sink      = new ProgressSink(scheduler);
        }

        public UploadScheduler Scheduler { get; }

        // Cleared when the scheduler lets go of the item.
        public IUploadWorkItem? Item { get; set; }

        public EntryState State { get; set; }

        public LinkedListNode<Entry>? Node { get; set; }

        public Task<UploadResult>? Call { get; set; }

        public ProgressSink Sink { get; }

        // Completes when the item reaches a terminal status.
        public TaskCompletionSource<UploadAttemptOutcome> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        // Completes when the transport call has exited and the scheduler has let go of the item.
        public TaskCompletionSource Exit { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    // The progress object a transport gets. It holds no item, and once closed it neither stores nor posts anything, so
    // a transport that keeps it after the call keeps nothing else alive.
    private sealed class ProgressSink : IProgress<UploadProgress>
    {
        private UploadScheduler? _scheduler;
        private StrongBox<UploadProgress>? _latest;

        public ProgressSink(UploadScheduler scheduler)
        {
            _scheduler = scheduler;
        }

        public void Report(UploadProgress value)
        {
            var scheduler = Volatile.Read(ref _scheduler);
            if (scheduler is null)
            {
                return;
            }

            // The value is stored before the pending flag is tested, so the update that the flag stands for sees it.
            Interlocked.Exchange(ref _latest, new StrongBox<UploadProgress>(value));
            scheduler.RequestProgressUpdate();
        }

        public UploadProgress? TakeLatest() => Interlocked.Exchange(ref _latest, null)?.Value;

        public void Close()
        {
            Volatile.Write(ref _scheduler, null);
            Interlocked.Exchange(ref _latest, null);
        }
    }
}
