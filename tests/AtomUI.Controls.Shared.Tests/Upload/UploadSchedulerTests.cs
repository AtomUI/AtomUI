using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using Shouldly;
using Xunit;

namespace AtomUI.Controls.Shared.Tests.Upload;

// Every test body runs on one dedicated thread that pumps a single-thread synchronization context, which is the
// scheduler's context. Transports run on thread-pool threads and are driven by explicit gates, never by timing.
/// <summary>
/// Tests of the single-thread upload scheduler.
/// </summary>
public class UploadSchedulerTests
{
    private static readonly TimeSpan HangGuard = TimeSpan.FromSeconds(30);

    /// <summary>
    /// No more transport calls run at the same time than the concurrency limit allows, and a finished call frees its
    /// slot.
    /// </summary>
    [Fact]
    public Task RespectsMaxConcurrency() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 2);
        var a         = context.CreateItem("a");
        var b         = context.CreateItem("b");
        var c         = context.CreateItem("c");

        var uploadA = scheduler.EnqueueAsync(a);
        var uploadB = scheduler.EnqueueAsync(b);
        var uploadC = scheduler.EnqueueAsync(c);

        a.Status.ShouldBe(UploadFileStatus.Uploading);
        b.Status.ShouldBe(UploadFileStatus.Uploading);
        c.Status.ShouldBe(UploadFileStatus.Queued);

        (await transport.GateFor(a)).Succeed();
        await uploadA.WaitAsync(HangGuard);
        c.Status.ShouldBe(UploadFileStatus.Uploading);

        (await transport.GateFor(b)).Succeed();
        (await transport.GateFor(c)).Succeed();
        await Task.WhenAll(uploadB, uploadC).WaitAsync(HangGuard);
        transport.CallCount.ShouldBe(3);
        new[] { a, b, c }.ShouldAllBe(item => item.Status == UploadFileStatus.Succeeded && item.EndAttemptCount == 1);
    });

    /// <summary>
    /// Queued items start in the order they were queued.
    /// </summary>
    [Fact]
    public Task StartsInQueueOrder() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var a         = context.CreateItem("a");
        var b         = context.CreateItem("b");
        var c         = context.CreateItem("c");

        var uploads = new[] { scheduler.EnqueueAsync(a), scheduler.EnqueueAsync(b), scheduler.EnqueueAsync(c) };
        foreach (var item in new[] { a, b, c })
        {
            (await transport.GateFor(item)).Succeed();
        }

        await Task.WhenAll(uploads).WaitAsync(HangGuard);
        context.StartOrder.ShouldBe(["a", "b", "c"]);
        transport.Calls.ShouldBe([a.Id, b.Id, c.Id]);
    });

    /// <summary>
    /// Raising the concurrency limit starts waiting items at once.
    /// </summary>
    [Fact]
    public Task RaisingConcurrencyStartsWaitingItems() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var items     = new[] { context.CreateItem("a"), context.CreateItem("b"), context.CreateItem("c") };
        var uploads   = items.Select(scheduler.EnqueueAsync).ToArray();
        items.Select(item => item.Status)
             .ShouldBe([UploadFileStatus.Uploading, UploadFileStatus.Queued, UploadFileStatus.Queued]);

        scheduler.MaxConcurrency = 3;

        items.ShouldAllBe(item => item.Status == UploadFileStatus.Uploading);
        foreach (var item in items)
        {
            (await transport.GateFor(item)).Succeed();
        }

        await Task.WhenAll(uploads).WaitAsync(HangGuard);
    });

    /// <summary>
    /// Lowering the concurrency limit cancels no running call and delays new starts until enough calls finished.
    /// </summary>
    [Fact]
    public Task LoweringConcurrencyDoesNotInterrupt() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 3);
        var running   = new[] { context.CreateItem("a"), context.CreateItem("b"), context.CreateItem("c") };
        var uploads   = running.Select(scheduler.EnqueueAsync).ToArray();
        var waiting   = context.CreateItem("d");
        var uploadD   = scheduler.EnqueueAsync(waiting);
        var gates     = new List<Gate>();
        foreach (var item in running)
        {
            gates.Add(await transport.GateFor(item));
        }

        scheduler.MaxConcurrency = 1;

        running.ShouldAllBe(item => item.Status == UploadFileStatus.Uploading);
        gates.ShouldAllBe(gate => !gate.Token.IsCancellationRequested);

        gates[0].Succeed();
        await uploads[0].WaitAsync(HangGuard);
        waiting.Status.ShouldBe(UploadFileStatus.Queued);

        gates[1].Succeed();
        await uploads[1].WaitAsync(HangGuard);
        waiting.Status.ShouldBe(UploadFileStatus.Queued);
        transport.CallCount.ShouldBe(3);

        gates[2].Succeed();
        await uploads[2].WaitAsync(HangGuard);
        waiting.Status.ShouldBe(UploadFileStatus.Uploading);

        (await transport.GateFor(waiting)).Succeed();
        await uploadD.WaitAsync(HangGuard);
        running.ShouldAllBe(item => item.Status == UploadFileStatus.Succeeded);
    });

    /// <summary>
    /// Canceling a queued item completes at once and never calls the transport for it.
    /// </summary>
    [Fact]
    public Task CancelQueuedCompletesImmediately() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var a         = context.CreateItem("a");
        var b         = context.CreateItem("b");
        var uploadA   = scheduler.EnqueueAsync(a);
        var uploadB   = scheduler.EnqueueAsync(b);

        var cancel = scheduler.CancelAsync(b);

        cancel.IsCompleted.ShouldBeTrue();
        uploadB.IsCompleted.ShouldBeTrue();
        (await uploadB).ShouldBe(UploadAttemptOutcome.Cancelled);
        b.Status.ShouldBe(UploadFileStatus.Cancelled);
        b.History.ShouldBe([UploadFileStatus.Queued, UploadFileStatus.Cancelled]);

        (await transport.GateFor(a)).Succeed();
        await uploadA.WaitAsync(HangGuard);
        transport.Calls.ShouldBe([a.Id]);
        b.AttemptCount.ShouldBe(0);
        scheduler.HasWork.ShouldBeFalse();
    });

    /// <summary>
    /// Canceling an uploading item cancels it at once, but the returned task waits until a transport that ignores the
    /// cancellation exits, and its result is dropped.
    /// </summary>
    [Fact]
    public Task CancelRunningWaitsForTransportExit() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport(ignoreCancellation: true);
        var scheduler = context.CreateScheduler(transport);
        var item      = context.CreateItem("a");
        var upload    = scheduler.EnqueueAsync(item);
        var gate      = await transport.GateFor(item);

        var cancel = scheduler.CancelAsync(item);

        item.Status.ShouldBe(UploadFileStatus.Cancelled);
        gate.Token.IsCancellationRequested.ShouldBeTrue();
        upload.IsCompleted.ShouldBeTrue();
        await context.DrainAsync();
        cancel.IsCompleted.ShouldBeFalse();
        item.EndAttemptCount.ShouldBe(0);
        scheduler.HasWork.ShouldBeFalse();

        gate.Succeed();
        await cancel.WaitAsync(HangGuard);

        await gate.Exited.WaitAsync(HangGuard);
        item.EndAttemptCount.ShouldBe(1);
        item.Status.ShouldBe(UploadFileStatus.Cancelled);
        item.Result.ShouldBeNull();
        item.History.ShouldBe([UploadFileStatus.Queued, UploadFileStatus.Uploading, UploadFileStatus.Cancelled]);
    });

    /// <summary>
    /// An item whose canceled transport call has not exited yet cannot be queued again.
    /// </summary>
    [Fact]
    public Task CancelledItemIsNotRequeuedBeforeTransportExit() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport(ignoreCancellation: true);
        var scheduler = context.CreateScheduler(transport);
        var item      = context.CreateItem("a");
        _ = scheduler.EnqueueAsync(item);
        var gate   = await transport.GateFor(item);
        var cancel = scheduler.CancelAsync(item);

        var retry = scheduler.EnqueueAsync(item);

        retry.IsCompleted.ShouldBeTrue();
        (await retry).NotStartedReason.ShouldBe(UploadNotStartedReason.AlreadyInProgress);
        item.Status.ShouldBe(UploadFileStatus.Cancelled);
        scheduler.HasWork.ShouldBeFalse();

        gate.Succeed();
        await cancel.WaitAsync(HangGuard);
        transport.CallCount.ShouldBe(1);
        item.AttemptCount.ShouldBe(1);
    });

    /// <summary>
    /// A new transport is used only by uploads that start after the change.
    /// </summary>
    [Fact]
    public Task TransportChangeAffectsOnlyNewUploads() => SingleThreadContext.Run(async context =>
    {
        var first     = new GatedTransport();
        var second    = new GatedTransport();
        var scheduler = context.CreateScheduler(first, maxConcurrency: 2);
        var a         = context.CreateItem("a");
        var b         = context.CreateItem("b");
        var uploadA   = scheduler.EnqueueAsync(a);
        var gateA     = await first.GateFor(a);

        scheduler.Transport = second;
        var uploadB = scheduler.EnqueueAsync(b);
        var gateB   = await second.GateFor(b);

        var resultA = UploadResult.Success(new Uri("https://first/a"));
        var resultB = UploadResult.Success(new Uri("https://second/b"));
        gateA.Succeed(resultA);
        gateB.Succeed(resultB);
        var outcomes = await Task.WhenAll(uploadA, uploadB).WaitAsync(HangGuard);

        outcomes[0].Result.ShouldBeSameAs(resultA);
        outcomes[1].Result.ShouldBeSameAs(resultB);
        a.Result.ShouldBeSameAs(resultA);
        b.Result.ShouldBeSameAs(resultB);
        first.Calls.ShouldBe([a.Id]);
        second.Calls.ShouldBe([b.Id]);
    });

    /// <summary>
    /// Without a transport an item is not queued and stays ready.
    /// </summary>
    [Fact]
    public Task NoTransportLeavesItemReady() => SingleThreadContext.Run(async context =>
    {
        var scheduler = context.CreateScheduler(transport: null);
        var item      = context.CreateItem("a");

        var upload = scheduler.EnqueueAsync(item);

        upload.IsCompleted.ShouldBeTrue();
        (await upload).NotStartedReason.ShouldBe(UploadNotStartedReason.MissingTransport);
        item.Status.ShouldBe(UploadFileStatus.Ready);
        item.History.ShouldBeEmpty();
        scheduler.HasWork.ShouldBeFalse();
    });

    /// <summary>
    /// A queued item that reaches a free slot after the transport was removed is canceled instead of started.
    /// </summary>
    [Fact]
    public Task QueuedItemIsCancelledWhenTransportIsRemovedBeforeItStarts() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var a         = context.CreateItem("a");
        var b         = context.CreateItem("b");
        var uploadA   = scheduler.EnqueueAsync(a);
        var uploadB   = scheduler.EnqueueAsync(b);
        var gate      = await transport.GateFor(a);

        scheduler.Transport = null;
        gate.Succeed();
        await Task.WhenAll(uploadA, uploadB).WaitAsync(HangGuard);

        a.Status.ShouldBe(UploadFileStatus.Succeeded);
        b.Status.ShouldBe(UploadFileStatus.Cancelled);
        b.AttemptCount.ShouldBe(0);
        transport.CallCount.ShouldBe(1);
    });

    /// <summary>
    /// An exception from the transport becomes a failure of the unknown category that carries the exception.
    /// </summary>
    [Fact]
    public Task TransportExceptionBecomesFailure() => SingleThreadContext.Run(async context =>
    {
        var error     = new InvalidOperationException("boom");
        var scheduler = context.CreateScheduler(new ThrowingTransport(error));
        var item      = context.CreateItem("a");

        var outcome = await scheduler.EnqueueAsync(item).WaitAsync(HangGuard);

        outcome.Result.ShouldBeSameAs(item.Result);
        item.Status.ShouldBe(UploadFileStatus.Failed);
        item.Result.ShouldNotBeNull();
        item.Result.ErrorKind.ShouldBe(UploadErrorKind.Unknown);
        item.Result.Exception.ShouldBeSameAs(error);
        item.EndAttemptCount.ShouldBe(1);
    });

    /// <summary>
    /// A cancellation that the scheduler did not request is a failure; one caused by a timeout is a network failure.
    /// </summary>
    [Fact]
    public Task CancellationNotRequestedBySchedulerIsFailure() => SingleThreadContext.Run(async context =>
    {
        var plain     = new OperationCanceledException("transport gave up");
        var timeout   = new TaskCanceledException("timed out", new TimeoutException());
        var scheduler = context.CreateScheduler(new ThrowingTransport(plain));
        var a         = context.CreateItem("a");
        await scheduler.EnqueueAsync(a).WaitAsync(HangGuard);

        scheduler.Transport = new ThrowingTransport(timeout);
        var b = context.CreateItem("b");
        await scheduler.EnqueueAsync(b).WaitAsync(HangGuard);

        a.Status.ShouldBe(UploadFileStatus.Failed);
        a.Result!.ErrorKind.ShouldBe(UploadErrorKind.Unknown);
        a.Result.Exception.ShouldBeSameAs(plain);
        b.Status.ShouldBe(UploadFileStatus.Failed);
        b.Result!.ErrorKind.ShouldBe(UploadErrorKind.Network);
        b.Result.Exception.ShouldBeSameAs(timeout);
    });

    /// <summary>
    /// Many progress reports from a transport thread result in one pending update, which applies the latest value.
    /// </summary>
    [Fact]
    public Task ProgressIsCoalesced() => SingleThreadContext.Run(async context =>
    {
        const int reports   = 10000;
        var       transport = new GatedTransport();
        var       scheduler = context.CreateScheduler(transport);
        var       item      = context.CreateItem("a");
        var       upload    = scheduler.EnqueueAsync(item);
        var       gate      = await transport.GateFor(item);
        await context.DrainAsync();
        var postsBefore = context.PostCount;

        // The scheduler thread is blocked while the transport thread reports, so every report but the first finds an
        // update already pending.
        Task.Run(() =>
        {
            for (var i = 1; i <= reports; i++)
            {
                gate.Progress.Report(new UploadProgress(i, reports));
            }
        }).Wait(HangGuard).ShouldBeTrue();

        (context.PostCount - postsBefore).ShouldBe(1);
        await context.DrainAsync();
        item.ProgressApplied.ShouldBe(1);
        item.LastProgress.ShouldBe(new UploadProgress(reports, reports));

        gate.Succeed();
        await upload.WaitAsync(HangGuard);
    });

    /// <summary>
    /// Progress that is pending when the item is canceled, or reported after its result, is not applied.
    /// </summary>
    [Fact]
    public Task ProgressAfterTerminalIsDropped() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 2);

        // A report that is still pending when the file is cancelled is not applied.
        var cancelled = context.CreateItem("a");
        _ = scheduler.EnqueueAsync(cancelled);
        var cancelledGate = await transport.GateFor(cancelled);
        Task.Run(() => cancelledGate.Progress.Report(new UploadProgress(1, 3))).Wait(HangGuard).ShouldBeTrue();
        var cancel = scheduler.CancelAsync(cancelled);
        await context.DrainAsync();
        cancelled.ProgressApplied.ShouldBe(0);
        await cancel.WaitAsync(HangGuard);

        // A report after the result is not even posted.
        var finished = context.CreateItem("b");
        var upload   = scheduler.EnqueueAsync(finished);
        var gate     = await transport.GateFor(finished);
        gate.Succeed();
        await upload.WaitAsync(HangGuard);
        var postsBefore = context.PostCount;
        Task.Run(() => gate.Progress.Report(new UploadProgress(2, 3))).Wait(HangGuard).ShouldBeTrue();
        (context.PostCount - postsBefore).ShouldBe(0);
        await context.DrainAsync();
        finished.ProgressApplied.ShouldBe(0);
    });

    /// <summary>
    /// A status handler that cancels the item while it starts and then throws neither breaks the caller nor skips
    /// the end of the attempt; the exception reaches the context.
    /// </summary>
    [Fact]
    public Task ThrowingHandlerThatCancelsWhileStartingEndsTheAttempt() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport);
        var item      = context.CreateItem("a");
        item.StatusChanged = status =>
        {
            if (status == UploadFileStatus.Uploading)
            {
                _ = scheduler.CancelAsync(item);
                throw new InvalidOperationException("handler");
            }
        };

        var upload = scheduler.EnqueueAsync(item);

        upload.IsCompleted.ShouldBeTrue();
        item.Status.ShouldBe(UploadFileStatus.Cancelled);
        scheduler.HasWork.ShouldBeFalse();
        await context.DrainAsync();
        item.EndAttemptCount.ShouldBe(1);
        item.IsAttemptActive.ShouldBeFalse();
        transport.CallCount.ShouldBe(0);
        scheduler.TrackedItemCount.ShouldBe(0);
        context.TakeUnhandled().Select(ex => ex.Message).ShouldBe(["handler"]);
    });

    /// <summary>
    /// A status handler that throws after the item started uploading does not stop the upload; the exception
    /// reaches the context.
    /// </summary>
    [Fact]
    public Task ThrowingHandlerDoesNotStopTheUpload() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport);
        var item      = context.CreateItem("a");
        item.StatusChanged = status =>
        {
            if (status == UploadFileStatus.Uploading)
            {
                throw new InvalidOperationException("handler");
            }
        };

        var upload = scheduler.EnqueueAsync(item);

        item.Status.ShouldBe(UploadFileStatus.Uploading);
        (await transport.GateFor(item)).Succeed();
        await upload.WaitAsync(HangGuard);
        item.Status.ShouldBe(UploadFileStatus.Succeeded);
        item.EndAttemptCount.ShouldBe(1);
        context.TakeUnhandled().Select(ex => ex.Message).ShouldBe(["handler"]);
    });

    /// <summary>
    /// An item that refuses to start uploading is canceled, its task completes and it holds no slot.
    /// </summary>
    [Fact]
    public Task RefusedUploadingTransitionCancelsItem() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var refusing  = context.CreateItem("refusing");
        refusing.RefusesUploading = true;
        var next = context.CreateItem("next");

        var uploadRefusing = scheduler.EnqueueAsync(refusing);
        var uploadNext     = scheduler.EnqueueAsync(next);

        uploadRefusing.IsCompleted.ShouldBeTrue();
        refusing.History.ShouldBe([UploadFileStatus.Queued, UploadFileStatus.Cancelled]);
        refusing.AttemptCount.ShouldBe(0);
        next.Status.ShouldBe(UploadFileStatus.Uploading);
        (await transport.GateFor(next)).Succeed();
        await uploadNext.WaitAsync(HangGuard);
        transport.Calls.ShouldBe([next.Id]);
        scheduler.HasWork.ShouldBeFalse();
        scheduler.TrackedItemCount.ShouldBe(0);
        context.TakeUnhandled().Count.ShouldBe(1);
    });

    /// <summary>
    /// A status handler that throws while several queued items start stalls neither the queue nor HasWork, and
    /// every task completes.
    /// </summary>
    [Fact]
    public Task ThrowingHandlerDoesNotStallTheQueue() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var changes   = new List<bool>();
        scheduler.HasWorkChanged += () => changes.Add(scheduler.HasWork);
        var items = new[]
        {
            context.CreateItem("a"), context.CreateItem("b"), context.CreateItem("c"), context.CreateItem("d")
        };
        items[1].StatusChanged = status =>
        {
            if (status == UploadFileStatus.Uploading)
            {
                throw new InvalidOperationException("handler");
            }
        };
        var uploads = items.Select(scheduler.EnqueueAsync).ToArray();

        scheduler.MaxConcurrency = 4;

        items.ShouldAllBe(item => item.Status == UploadFileStatus.Uploading);
        scheduler.HasWork.ShouldBeTrue();
        foreach (var item in items)
        {
            (await transport.GateFor(item)).Succeed();
        }

        await Task.WhenAll(uploads).WaitAsync(HangGuard);
        items.ShouldAllBe(item => item.Status == UploadFileStatus.Succeeded && item.EndAttemptCount == 1);
        scheduler.HasWork.ShouldBeFalse();
        changes.ShouldBe([true, false]);
        context.TakeUnhandled().Select(ex => ex.Message).ShouldBe(["handler"]);
    });

    /// <summary>
    /// A canceled call that has not exited keeps its slot when the limit is lowered and raised again.
    /// </summary>
    [Fact]
    public Task AbandonedCallsKeepTheirSlotsAcrossConcurrencyChanges() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport(ignoreCancellation: true);
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 2);
        var a         = context.CreateItem("a");
        var b         = context.CreateItem("b");
        var c         = context.CreateItem("c");
        var uploads   = new[] { scheduler.EnqueueAsync(a), scheduler.EnqueueAsync(b), scheduler.EnqueueAsync(c) };
        var gateA     = await transport.GateFor(a);
        var gateB     = await transport.GateFor(b);
        var cancelA   = scheduler.CancelAsync(a);

        scheduler.MaxConcurrency = 1;
        scheduler.MaxConcurrency = 2;

        c.Status.ShouldBe(UploadFileStatus.Queued);
        transport.CallCount.ShouldBe(2);
        gateA.Succeed();
        await cancelA.WaitAsync(HangGuard);
        c.Status.ShouldBe(UploadFileStatus.Uploading);
        gateB.Succeed();
        (await transport.GateFor(c)).Succeed();
        await Task.WhenAll(uploads).WaitAsync(HangGuard);
        a.Status.ShouldBe(UploadFileStatus.Cancelled);
        a.Result.ShouldBeNull();
    });

    /// <summary>
    /// A cancel that comes after the transport returned but before the result was applied wins: the result is
    /// dropped and the attempt is ended once.
    /// </summary>
    [Fact]
    public Task CancelBetweenPostedResultAndFinish() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport);
        var item      = context.CreateItem("a");
        var upload    = scheduler.EnqueueAsync(item);
        var gate      = await transport.GateFor(item);
        await context.DrainAsync();
        var postsBefore = context.PostCount;

        // The scheduler thread is busy here, so the posted result waits behind it.
        gate.Succeed();
        SpinWait.SpinUntil(() => context.PostCount > postsBefore, HangGuard).ShouldBeTrue();
        var cancel = scheduler.CancelAsync(item);

        item.Status.ShouldBe(UploadFileStatus.Cancelled);
        upload.IsCompleted.ShouldBeTrue();
        cancel.IsCompleted.ShouldBeFalse();
        await cancel.WaitAsync(HangGuard);
        item.Result.ShouldBeNull();
        item.EndAttemptCount.ShouldBe(1);
        item.History.ShouldBe([UploadFileStatus.Queued, UploadFileStatus.Uploading, UploadFileStatus.Cancelled]);
    });

    /// <summary>
    /// When the context refuses posts, progress reports do not throw and do not leave an update stuck as pending,
    /// and a call that exits still completes its tasks and disposes its cancellation source.
    /// </summary>
    [Fact]
    public Task RefusedPostsReleaseWhatTheyCan() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 2);
        var sources   = new ConcurrentQueue<CountingCancellationTokenSource>();
        scheduler.CancellationSourceFactory = () =>
        {
            var source = new CountingCancellationTokenSource();
            sources.Enqueue(source);
            return source;
        };
        var item   = context.CreateItem("a");
        var upload = scheduler.EnqueueAsync(item);
        var gate   = await transport.GateFor(item);

        // Nothing may be awaited while posts fail: awaiting needs the context.
        context.FailsPosts = true;
        Task.Run(() => gate.Progress.Report(new UploadProgress(1, 3))).Wait(HangGuard).ShouldBeTrue();
        gate.Succeed();
        upload.Wait(HangGuard).ShouldBeTrue();
        scheduler.CancelAsync(item).Wait(HangGuard).ShouldBeTrue();
        sources.Single().DisposeCount.ShouldBe(1);
        context.FailsPosts = false;

        var next     = context.CreateItem("b");
        var nextTask = scheduler.EnqueueAsync(next);
        var nextGate = await transport.GateFor(next);
        Task.Run(() => nextGate.Progress.Report(new UploadProgress(2, 3))).Wait(HangGuard).ShouldBeTrue();
        await context.DrainAsync();
        next.ProgressApplied.ShouldBe(1);
        nextGate.Succeed();
        await nextTask.WaitAsync(HangGuard);
    });

    /// <summary>
    /// HasWork is true while an item is queued or uploading, and each change is raised once.
    /// </summary>
    [Fact]
    public Task HasWorkTracksQueuedAndUploading() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport();
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 1);
        var changes   = new List<bool>();
        scheduler.HasWorkChanged += () => changes.Add(scheduler.HasWork);
        var a = context.CreateItem("a");
        var b = context.CreateItem("b");

        var uploads = new[] { scheduler.EnqueueAsync(a), scheduler.EnqueueAsync(b) };
        scheduler.HasWork.ShouldBeTrue();

        (await transport.GateFor(a)).Succeed();
        await uploads[0].WaitAsync(HangGuard);
        scheduler.HasWork.ShouldBeTrue();
        (await transport.GateFor(b)).Fail(new IOException("disk"));
        await uploads[1].WaitAsync(HangGuard);

        scheduler.HasWork.ShouldBeFalse();
        changes.ShouldBe([true, false]);
    });

    /// <summary>
    /// Every cancellation source is disposed exactly once, and only after its transport call exited.
    /// </summary>
    [Fact]
    public Task CancellationSourceIsDisposedOnceAfterTransportExits() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport(ignoreCancellation: true);
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 3);
        var sources   = new ConcurrentQueue<CountingCancellationTokenSource>();
        scheduler.CancellationSourceFactory = () =>
        {
            var source = new CountingCancellationTokenSource();
            sources.Enqueue(source);
            return source;
        };
        var succeeded = context.CreateItem("ok");
        var cancelled = context.CreateItem("cancel");
        var uploads   = new[] { succeeded, cancelled }.Select(scheduler.EnqueueAsync).ToArray();
        var gates     = new[] { await transport.GateFor(succeeded), await transport.GateFor(cancelled) };
        var cancel    = scheduler.CancelAsync(cancelled);
        await context.DrainAsync();
        sources.Count.ShouldBe(2);
        sources.ShouldAllBe(source => source.DisposeCount == 0);

        foreach (var gate in gates)
        {
            gate.Succeed();
        }

        await Task.WhenAll(uploads.Append(cancel)).WaitAsync(HangGuard);
        sources.ShouldAllBe(source => source.DisposeCount == 1);
        gates.ShouldAllBe(gate => gate.ExitedWithTokenUsable);
    });

    /// <summary>
    /// The scheduler keeps no reference to items whose transport call exited, whether they finished or were canceled.
    /// </summary>
    [Fact]
    public Task FinishedOrCancelledItemsAreNotReferenced() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport(ignoreCancellation: true);
        var scheduler = context.CreateScheduler(transport, maxConcurrency: 3);

        var (finished, finishedUpload)   = EnqueueUntracked(context, scheduler);
        var (cancelled, cancelledUpload) = EnqueueUntracked(context, scheduler);
        var finishedGate  = await transport.GateFor(finished.Id);
        var cancelledGate = await transport.GateFor(cancelled.Id);
        scheduler.TrackedItemCount.ShouldBe(2);

        finishedGate.Succeed();
        await finishedUpload.WaitAsync(HangGuard);
        var cancel = CancelUntracked(scheduler, cancelled);
        await cancelledUpload.WaitAsync(HangGuard);
        cancelledGate.Succeed();
        await cancel.WaitAsync(HangGuard);

        scheduler.TrackedItemCount.ShouldBe(0);
        await context.DrainAsync();
        CollectGarbage();
        finished.Reference.IsAlive.ShouldBeFalse();
        cancelled.Reference.IsAlive.ShouldBeFalse();
        GC.KeepAlive(scheduler);
        GC.KeepAlive(transport);
    });

    /// <summary>
    /// A concurrency limit below 1 is rejected.
    /// </summary>
    [Fact]
    public Task MaxConcurrencyMustBePositive() => SingleThreadContext.Run(context =>
    {
        var scheduler = context.CreateScheduler(transport: null);
        Should.Throw<ArgumentOutOfRangeException>(() => scheduler.MaxConcurrency = 0);
        Should.Throw<ArgumentOutOfRangeException>(
            () => new UploadScheduler(context, context.CheckAccess, maxConcurrency: 0));
        return Task.CompletedTask;
    });

    /// <summary>
    /// An uploading file that is removed is canceled at once, and its content source is released exactly once, after
    /// the transport call exited.
    /// </summary>
    [Fact]
    public Task RemovedUploadFileReleasesLeaseOnceAfterTransportExit() => SingleThreadContext.Run(async context =>
    {
        var transport = new GatedTransport(ignoreCancellation: true);
        var scheduler = context.CreateScheduler(transport);
        var lease     = new CountingLeaseSource();
        var file      = new UploadFile(new UploadFileInfo("a.txt", lease), isImage: false);
        _ = scheduler.EnqueueAsync(file);
        var gate = await transport.GateFor(file.Id);

        // The control's removal path: cancel, release the source, then wait for the transport call to exit.
        var cancel = scheduler.CancelAsync(file);
        file.ReleaseSource();
        file.Status.ShouldBe(UploadFileStatus.Cancelled);
        await context.DrainAsync();
        lease.DisposeCount.ShouldBe(0);

        gate.Succeed();
        await cancel.WaitAsync(HangGuard);
        lease.DisposeCount.ShouldBe(1);
        file.Status.ShouldBe(UploadFileStatus.Cancelled);
        file.Result.ShouldBeNull();
        file.ReleaseSource();
        lease.DisposeCount.ShouldBe(1);
    });

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (TrackedItem Item, Task Upload) EnqueueUntracked(
        SingleThreadContext context,
        UploadScheduler scheduler)
    {
        var item = context.CreateItem("tracked");
        return (new TrackedItem(item.Id, new WeakReference(item)), scheduler.EnqueueAsync(item));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Task CancelUntracked(UploadScheduler scheduler, TrackedItem item) =>
        scheduler.CancelAsync((IUploadWorkItem)item.Reference.Target!);

    private static void CollectGarbage()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    private sealed record TrackedItem(Guid Id, WeakReference Reference);

    private sealed class SingleThreadContext : SynchronizationContext
    {
        private readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = new();
        private Thread? _thread;
        private readonly List<Exception> _unhandled = new();
        private int _postCount;
        private volatile bool _failsPosts;

        public int PostCount => Volatile.Read(ref _postCount);

        // When set, Post throws, as a context whose thread has shut down does.
        public bool FailsPosts
        {
            get => _failsPosts;
            set => _failsPosts = value;
        }

        public List<string> StartOrder { get; } = new();

        public bool CheckAccess() => Thread.CurrentThread == _thread;

        public override void Post(SendOrPostCallback d, object? state)
        {
            if (_failsPosts)
            {
                throw new InvalidOperationException("The context no longer accepts callbacks.");
            }

            Interlocked.Increment(ref _postCount);
            try
            {
                _queue.Add((d, state));
            }
            catch (InvalidOperationException)
            {
                // The test has ended; nothing pumps the queue anymore.
            }
        }

        public override void Send(SendOrPostCallback d, object? state) => throw new NotSupportedException();

        public override SynchronizationContext CreateCopy() => this;

        public UploadScheduler CreateScheduler(IUploadTransport? transport, int maxConcurrency = 3) =>
            new(this, CheckAccess, maxConcurrency) { Transport = transport };

        public FakeItem CreateItem(string name) => new(name, this);

        // Returns and forgets the exceptions that posted callbacks threw; any left at the end fail the test.
        public List<Exception> TakeUnhandled()
        {
            var taken = _unhandled.ToList();
            _unhandled.Clear();
            return taken;
        }

        // Every callback posted before this call runs before the returned task completes.
        public async Task DrainAsync()
        {
            await Task.Yield();
            await Task.Yield();
        }

        public static Task Run(Func<SingleThreadContext, Task> body)
        {
            var context  = new SingleThreadContext();
            var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var thread = new Thread(() =>
            {
                SetSynchronizationContext(context);
                var errors = new List<Exception>();
                Task task;
                try
                {
                    task = body(context);
                }
                catch (Exception ex)
                {
                    task = Task.FromException(ex);
                }

                task.ContinueWith(
                    static (_, state) => ((SingleThreadContext)state!)._queue.CompleteAdding(),
                    context,
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default);
                foreach (var (callback, state) in context._queue.GetConsumingEnumerable())
                {
                    try
                    {
                        callback(state);
                    }
                    catch (Exception ex)
                    {
                        context._unhandled.Add(ex);
                    }
                }

                errors.AddRange(context._unhandled);
                if (task.Exception is { } failure)
                {
                    errors.AddRange(failure.InnerExceptions);
                }

                if (errors.Count > 0)
                {
                    finished.SetException(errors);
                }
                else
                {
                    finished.SetResult();
                }
            })
            {
                IsBackground = true,
                Name         = "Upload scheduler test context"
            };
            context._thread = thread;
            thread.Start();
            return finished.Task.WaitAsync(HangGuard);
        }
    }

    // Follows the transition rules of UploadFile and fails on any call from another thread than the scheduler's.
    private sealed class FakeItem(string name, SingleThreadContext context) : IUploadWorkItem
    {
        public Guid Id { get; } = Guid.NewGuid();
        public bool IsAttemptActive { get; private set; }

        // Runs after every status change, like a status change handler of UploadFile.
        public Action<UploadFileStatus>? StatusChanged { get; set; }

        // When set, the move to Uploading throws before anything changes.
        public bool RefusesUploading { get; set; }
        public UploadFileStatus Status { get; private set; } = UploadFileStatus.Ready;
        public IUploadFileSource? Source { get; set; } = new MemorySource();
        public List<UploadFileStatus> History { get; } = new();
        public int ProgressApplied { get; private set; }
        public UploadProgress? LastProgress { get; private set; }
        public UploadResult? Result { get; private set; }
        public int AttemptCount { get; private set; }
        public int EndAttemptCount { get; private set; }

        public UploadRequest CreateRequest()
        {
            VerifyAccess();
            var source = Source ?? throw new InvalidOperationException("No source.");
            return new UploadRequest(Id, name, 3, null, null, source);
        }

        public void ApplyStatus(UploadFileStatus status)
        {
            VerifyAccess();
            var allowed = status switch
            {
                UploadFileStatus.Queued => Status is UploadFileStatus.Ready or UploadFileStatus.Failed
                                               or UploadFileStatus.Cancelled &&
                                           Source is not null && !IsAttemptActive,
                UploadFileStatus.Uploading => Status == UploadFileStatus.Queued && Source is not null &&
                                              !IsAttemptActive,
                UploadFileStatus.Cancelled => Status is UploadFileStatus.Queued or UploadFileStatus.Uploading,
                _ => throw new ArgumentOutOfRangeException(nameof(status))
            };
            if (status == UploadFileStatus.Uploading && RefusesUploading)
            {
                throw new InvalidOperationException($"{name} refuses to upload.");
            }

            if (!allowed)
            {
                throw new InvalidOperationException($"{name}: {Status} -> {status} is not allowed.");
            }

            if (status == UploadFileStatus.Uploading)
            {
                IsAttemptActive = true;
                AttemptCount++;
                context.StartOrder.Add(name);
            }

            SetStatus(status);
        }

        public void ApplyProgress(long bytesSent, long? totalBytes)
        {
            VerifyAccess();
            if (Status != UploadFileStatus.Uploading)
            {
                return;
            }

            ProgressApplied++;
            LastProgress = new UploadProgress(bytesSent, totalBytes);
        }

        public void ApplyResult(UploadResult result)
        {
            VerifyAccess();
            if (Status != UploadFileStatus.Uploading)
            {
                throw new InvalidOperationException($"{name}: a result while {Status}.");
            }

            Result = result;
            SetStatus(result.IsSuccess ? UploadFileStatus.Succeeded : UploadFileStatus.Failed);
        }

        public void EndAttempt()
        {
            VerifyAccess();
            if (!IsAttemptActive)
            {
                throw new InvalidOperationException($"{name}: no attempt is running.");
            }

            IsAttemptActive = false;
            EndAttemptCount++;
        }

        private void SetStatus(UploadFileStatus status)
        {
            Status = status;
            History.Add(status);
            StatusChanged?.Invoke(status);
        }

        private void VerifyAccess()
        {
            if (!context.CheckAccess())
            {
                throw new InvalidOperationException($"{name}: called from another thread than the scheduler's.");
            }
        }
    }

    private sealed class MemorySource : IUploadFileSource
    {
        public ValueTask<Stream> OpenReadAsync(CancellationToken cancellationToken = default) =>
            new(new MemoryStream([1, 2, 3]));
    }

    private sealed class CountingLeaseSource : IUploadFileSource, IUploadFileSourceLease
    {
        private int _disposeCount;

        public int DisposeCount => Volatile.Read(ref _disposeCount);

        public ValueTask<Stream> OpenReadAsync(CancellationToken cancellationToken = default) =>
            new(new MemoryStream([1, 2, 3]));

        public void Dispose() => Interlocked.Increment(ref _disposeCount);
    }

    private sealed class CountingCancellationTokenSource : CancellationTokenSource
    {
        private int _disposeCount;

        public int DisposeCount => Volatile.Read(ref _disposeCount);

        protected override void Dispose(bool disposing)
        {
            Interlocked.Increment(ref _disposeCount);
            base.Dispose(disposing);
        }
    }

    private sealed class Gate(UploadRequest request, IProgress<UploadProgress> progress, CancellationToken token)
    {
        private readonly TaskCompletionSource _exited = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public UploadRequest Request { get; } = request;
        public IProgress<UploadProgress> Progress { get; } = progress;
        public CancellationToken Token { get; } = token;

        public TaskCompletionSource<UploadResult> Result { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Exited => _exited.Task;

        // Whether the token was still usable (its source not yet disposed) when the transport call exited.
        public bool ExitedWithTokenUsable { get; private set; }

        public void Succeed(UploadResult? result = null) => Result.SetResult(result ?? UploadResult.Success());

        public void Fail(Exception exception) => Result.SetException(exception);

        public void MarkExited()
        {
            try
            {
                _ = Token.WaitHandle;
                ExitedWithTokenUsable = true;
            }
            catch (ObjectDisposedException)
            {
                ExitedWithTokenUsable = false;
            }

            _exited.SetResult();
        }
    }

    // Each call creates a gate that the test opens; with ignoreCancellation the call does not react to cancellation.
    private sealed class GatedTransport(bool ignoreCancellation = false) : IUploadTransport
    {
        private readonly ConcurrentDictionary<Guid, TaskCompletionSource<Gate>> _gates = new();
        private readonly ConcurrentQueue<Guid> _calls = new();

        public int CallCount => _calls.Count;

        public Guid[] Calls => _calls.ToArray();

        public Task<Gate> GateFor(FakeItem item) => GateFor(item.Id);

        public Task<Gate> GateFor(Guid fileId) => GetGateSource(fileId).Task.WaitAsync(HangGuard);

        public async Task<UploadResult> UploadAsync(
            UploadRequest request,
            IProgress<UploadProgress> progress,
            CancellationToken cancellationToken)
        {
            _calls.Enqueue(request.FileId);
            var gate = new Gate(request, progress, cancellationToken);
            GetGateSource(request.FileId).SetResult(gate);
            try
            {
                return ignoreCancellation
                    ? await gate.Result.Task.ConfigureAwait(false)
                    : await gate.Result.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                gate.MarkExited();
            }
        }

        private TaskCompletionSource<Gate> GetGateSource(Guid fileId) =>
            _gates.GetOrAdd(
                fileId,
                static _ => new TaskCompletionSource<Gate>(TaskCreationOptions.RunContinuationsAsynchronously));
    }

    private sealed class ThrowingTransport(Exception exception) : IUploadTransport
    {
        public Task<UploadResult> UploadAsync(
            UploadRequest request,
            IProgress<UploadProgress> progress,
            CancellationToken cancellationToken) => throw exception;
    }
}
