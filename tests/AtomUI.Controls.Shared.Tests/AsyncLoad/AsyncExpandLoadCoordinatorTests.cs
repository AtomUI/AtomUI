using AtomUI.Controls.AsyncLoad;
using Shouldly;
using Xunit;

namespace AtomUI.Controls.Shared.Tests.AsyncLoad;

public class AsyncExpandLoadCoordinatorTests
{
    [Fact]
    public async Task Concurrent_requests_for_the_same_context_share_one_loader_operation()
    {
        var coordinator = new AsyncExpandLoadCoordinator<string, string>();
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var callBarrier = new Barrier(64);
        var calls = 0;

        async Task<string> LoadAsync(string context, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref calls);
            await release.Task.WaitAsync(cancellationToken);
            return context;
        }

        var allRequestsEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var requestCount = 0;
        var requests = Enumerable.Range(0, 64)
            .Select(_ => Task.Run(
                () =>
                {
                    callBarrier.SignalAndWait(TestContext.Current.CancellationToken);
                    var operation = coordinator.LoadOrJoinAsync("same", LoadAsync);
                    if (Interlocked.Increment(ref requestCount) == 64)
                    {
                        allRequestsEntered.TrySetResult();
                    }
                    return operation;
                },
                TestContext.Current.CancellationToken))
            .ToArray();

        await allRequestsEntered.Task.WaitAsync(TestContext.Current.CancellationToken);
        release.TrySetResult();
        var outcomes = await Task.WhenAll(requests);

        calls.ShouldBe(1);
        outcomes.ShouldAllBe(outcome => outcome.IsSuccess);
        outcomes.ShouldAllBe(outcome => outcome.Result == "same");
    }

    /// <summary>
    /// The first caller can leave a shared load without interrupting the remaining caller.
    /// The last caller to leave cancels the loader even when it ignores cancellation.
    /// </summary>
    [Fact]
    public async Task A_shared_loader_is_cancelled_only_when_its_last_waiter_leaves()
    {
        var coordinator = new AsyncExpandLoadCoordinator<string, string>();
        using var first = new CancellationTokenSource();
        using var second = new CancellationTokenSource();
        var release = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var loaderToken = CancellationToken.None;

        var owner = coordinator.LoadOrJoinAsync("branch", (_, token) =>
        {
            loaderToken = token;
            return release.Task;
        }, first.Token);
        var joined = coordinator.LoadOrJoinAsync("branch", (_, _) => Task.FromResult("duplicate"), second.Token);

        first.Cancel();
        (await owner.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken)).IsCancelled.ShouldBeTrue();
        loaderToken.IsCancellationRequested.ShouldBeFalse();

        second.Cancel();
        (await joined.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken)).IsCancelled.ShouldBeTrue();
        loaderToken.IsCancellationRequested.ShouldBeTrue();
        release.SetResult("late");
    }

    /// <summary>
    /// Canceling all loads releases the key immediately. A late result cannot replace the cancellation
    /// or become the result of a retry.
    /// </summary>
    [Fact]
    public async Task CancelAll_retires_an_uncooperative_load_before_a_retry_for_the_same_key()
    {
        var coordinator = new AsyncExpandLoadCoordinator<string, string>();
        var late = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = coordinator.LoadOrJoinAsync("branch", (_, _) => late.Task, CancellationToken.None);

        coordinator.CancelAll();
        pending.IsCompletedSuccessfully.ShouldBeTrue();
        (await pending).Status.ShouldBe(AsyncLoadStatus.Cancelled);
        var retry = coordinator.LoadOrJoinAsync("branch", (_, _) => Task.FromResult("fresh"), TestContext.Current.CancellationToken);
        late.SetResult("late");

        (await retry).Result.ShouldBe("fresh");
        (await pending).Status.ShouldBe(AsyncLoadStatus.Cancelled);
    }

    [Fact]
    public async Task Cancel_reports_cancellation_instead_of_timeout()
    {
        var coordinator = new AsyncSearchLoadCoordinator<string, string>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var loadTask = coordinator.LoadAsync(
            "same",
            async (_, cancellationToken) =>
            {
                started.TrySetResult();
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return "unreachable";
            },
            TestContext.Current.CancellationToken);

        await started.Task.WaitAsync(TestContext.Current.CancellationToken);
        coordinator.Cancel();

        var outcome = await loadTask;

        outcome.IsCancelled.ShouldBeTrue();
        outcome.IsTimedOut.ShouldBeFalse();
    }
}
