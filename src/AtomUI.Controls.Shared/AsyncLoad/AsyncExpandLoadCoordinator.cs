namespace AtomUI.Controls.AsyncLoad;

/// <summary>
/// Coordinates asynchronous loading for expanding items such as tree nodes. A request for a context that is
/// already loading joins the load that is in flight instead of starting another one, and every load has its own
/// time limit from <see cref="Timeout" />.
/// <para>
/// The coordinator neither debounces nor cancels an earlier request, because the items load independently of
/// each other.
/// </para>
/// </summary>
/// <typeparam name="TContext">
/// The item whose data is loaded. Requests whose contexts are equal under the comparer of the constructor share
/// one load.
/// </typeparam>
/// <typeparam name="TResult">
/// The type of the loaded data.
/// </typeparam>
public sealed class AsyncExpandLoadCoordinator<TContext, TResult>
    where TContext : notnull
    where TResult : class
{
    private readonly object _gate = new();
    private readonly Dictionary<TContext, Operation> _inFlight;

    public AsyncExpandLoadCoordinator() : this(null)
    {
    }

    /// <summary>
    /// Initializes the coordinator with the comparer that decides whether two contexts belong to the same item.
    /// </summary>
    /// <param name="dedupComparer">
    /// The comparer for contexts, or <see langword="null" /> to use the default equality comparer of
    /// <typeparamref name="TContext" />.
    /// </param>
    public AsyncExpandLoadCoordinator(IEqualityComparer<TContext>? dedupComparer)
    {
        _inFlight = new Dictionary<TContext, Operation>(dedupComparer);
    }

    /// <summary>
    /// Gets or sets the maximum duration of one load. A positive value cancels the token of the loader when it
    /// elapses; zero, a negative value and the default infinite timeout disable the limit.
    /// </summary>
    /// <remarks>
    /// The value is read when a load starts. Changing it does not affect loads that are already running.
    /// </remarks>
    public TimeSpan Timeout { get; set; } = System.Threading.Timeout.InfiniteTimeSpan;

    /// <summary>
    /// Loads the data of <paramref name="context" />, or joins the load that is already running for it.
    /// </summary>
    /// <param name="context">
    /// The item to load. Its equality with other contexts is decided by the comparer of the constructor.
    /// </param>
    /// <param name="loader">
    /// The function that loads the data. Only a request that starts a new load calls it, with a token that
    /// <see cref="CancelAll" /> and <see cref="Timeout" /> cancel.
    /// </param>
    /// <param name="external">
    /// Cancels only this wait. The loader is canceled when its last waiter leaves. An already canceled
    /// request neither starts a load nor joins an existing one.
    /// </param>
    /// <returns>
    /// The shared outcome, or <see cref="AsyncLoadStatus.Cancelled" /> for a canceled waiter.
    /// Loader exceptions other than cancellation are reported as <see cref="AsyncLoadStatus.Faulted" />.
    /// </returns>
    public Task<AsyncLoadOutcome<TResult>> LoadOrJoinAsync(
        TContext context,
        Func<TContext, CancellationToken, Task<TResult>> loader,
        CancellationToken external = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(loader);
        if (external.IsCancellationRequested)
        {
            return Task.FromResult(AsyncLoadOutcome<TResult>.Cancel());
        }

        Operation operation;
        var start = false;
        lock (_gate)
        {
            if (!_inFlight.TryGetValue(context, out operation!))
            {
                operation = new Operation(context);
                _inFlight.Add(context, operation);
                start = true;
            }
            operation.Waiters++;
        }

        var wait = external.CanBeCanceled ? WaitAsync(operation, external) : operation.Completion.Task;
        if (start)
        {
            _ = RunAsync(operation, loader);
        }
        return wait;
    }

    /// <summary>
    /// Ends every current load with <see cref="AsyncLoadStatus.Cancelled" /> and signals its loader.
    /// A later call can start a fresh load for the same item without waiting for the old loader to exit.
    /// </summary>
    public void CancelAll()
    {
        lock (_gate)
        {
            foreach (var operation in _inFlight.Values.ToArray())
            {
                Stop(operation, AsyncLoadOutcome<TResult>.Cancel());
            }
        }
    }

    private async Task<AsyncLoadOutcome<TResult>> WaitAsync(Operation operation, CancellationToken external)
    {
        try
        {
            return await operation.Completion.Task.WaitAsync(external).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (external.IsCancellationRequested)
        {
            lock (_gate)
            {
                if (--operation.Waiters == 0)
                {
                    Stop(operation, AsyncLoadOutcome<TResult>.Cancel());
                }
            }
            return AsyncLoadOutcome<TResult>.Cancel();
        }
    }

    private void HandleTimeout(Operation operation)
    {
        lock (_gate)
        {
            Stop(operation, AsyncLoadOutcome<TResult>.Timeout());
        }
    }

    // Under the gate, retire the key before publishing the outcome. CancelAsync marks the token immediately
    // but never invokes application callbacks under this lock. The loader owns the source until it exits.
    private void Stop(Operation operation, AsyncLoadOutcome<TResult> outcome)
    {
        if (operation.Completion.Task.IsCompleted)
        {
            return;
        }

        Retire(operation);
        operation.Cancellation = operation.Source.CancelAsync();
        operation.Completion.SetResult(outcome);
    }

    private void Retire(Operation operation)
    {
        _inFlight.Remove(operation.Context);
        operation.Deadline?.Dispose();
        operation.Deadline = null;
    }

    private async Task RunAsync(Operation operation, Func<TContext, CancellationToken, Task<TResult>> loader)
    {
        using var source = operation.Source;
        AsyncLoadOutcome<TResult> outcome;
        try
        {
            var timeout = Timeout;
            if (timeout > TimeSpan.Zero)
            {
                lock (_gate)
                {
                    source.Token.ThrowIfCancellationRequested();
                    operation.Deadline = new Timer(_ => HandleTimeout(operation), null, timeout,
                        System.Threading.Timeout.InfiniteTimeSpan);
                }
            }
            source.Token.ThrowIfCancellationRequested();
            var result = await loader(operation.Context, source.Token).ConfigureAwait(false);
            outcome = result is null
                ? AsyncLoadOutcome<TResult>.Fault(new InvalidOperationException("Loader returned null."))
                : AsyncLoadOutcome<TResult>.Successful(result);
        }
        catch (OperationCanceledException)
        {
            outcome = AsyncLoadOutcome<TResult>.Cancel();
        }
        catch (Exception exception)
        {
            outcome = AsyncLoadOutcome<TResult>.Fault(exception);
        }

        lock (_gate)
        {
            if (!operation.Completion.Task.IsCompleted)
            {
                Retire(operation);
                operation.Completion.SetResult(outcome);
                return;
            }
        }

        // A cancellation callback can resume the loader synchronously. Disposal must wait for every callback.
        try
        {
            await operation.Cancellation.ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            System.Diagnostics.Trace.TraceError("An expansion cancellation callback failed: {0}", exception);
        }
    }

    private sealed class Operation(TContext context)
    {
        internal readonly TContext Context = context;
        internal readonly CancellationTokenSource Source = new();
        internal readonly TaskCompletionSource<AsyncLoadOutcome<TResult>> Completion =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal Task Cancellation = Task.CompletedTask;
        internal Timer? Deadline;
        internal int Waiters;
    }
}
