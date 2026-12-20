using AtomUI.Controls;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private sealed class Source(byte[]? data = null) : IUploadFileSource
    {
        internal int Opened;
        internal int Returned;

        public ValueTask<Stream> OpenReadAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Interlocked.Increment(ref Opened);
            return ValueTask.FromResult<Stream>(new Payload(this, data ?? new byte[64]));
        }

        private sealed class Payload(Source owner, byte[] bytes) : MemoryStream(bytes, false)
        {
            protected override void Dispose(bool disposing)
            {
                if (disposing && CanRead)
                {
                    Interlocked.Increment(ref owner.Returned);
                }
                base.Dispose(disposing);
            }
        }
    }

    private sealed class Transport(string exit) : IUploadTransport
    {
        internal readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal int Attempts;
        internal int Ended;
        internal int Canceled;

        public async Task<UploadResult> UploadAsync(UploadRequest request, IProgress<UploadProgress> progress,
                                                    CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Attempts);
            try
            {
                await using var stream = await request.Source.OpenReadAsync(cancellationToken);
                Started.TrySetResult();
                if (exit == "detach")
                {
                    await Task.Delay(300, cancellationToken);
                }
                if (exit is "cancel" or "remove")
                {
                    await Task.Delay(TimeSpan.FromSeconds(6), cancellationToken);
                }
                if (exit == "fail-retry" && Attempts == 1)
                {
                    return UploadResult.Failure(UploadErrorKind.Server);
                }
                return UploadResult.Success();
            }
            catch (OperationCanceledException)
            {
                Interlocked.Increment(ref Canceled);
                throw;
            }
            finally
            {
                Interlocked.Increment(ref Ended);
            }
        }
    }

    private static async Task Transfer(DemoWindow host, Observation row, string exit)
    {
        var source = new Source();
        var transport = new Transport(exit);
        var upload = new D.Upload { IsAutoUploadEnabled = false, UploadTransport = transport };
        await Mount(host, upload);
        await upload.AddFilesAsync([new UploadFileInfo("sample.txt", source, size: 64)]);
        var file = upload.Files.Single();
        row.Track(file);
        row.Track(source);
        row.Track(transport);
        var attempt = upload.UploadAsync(file);
        await transport.Started.Task.WaitAsync(TimeSpan.FromSeconds(4));
        await Program.Frame(host);
        row.Tree(upload);
        switch (exit)
        {
            case "cancel": await upload.CancelAsync(file); break;
            case "remove": await upload.RemoveAsync(file); break;
            case "detach": host.Samples.Children.Remove(upload); break;
        }
        await attempt;
        if (exit == "fail-retry")
        {
            await upload.UploadAsync(file);
        }
        // A queued or active transfer must finish after detach. Only pending input batches are canceled.
        if (exit is "complete" or "detach" or "fail-retry")
        {
            row.Check(file.Status == UploadFileStatus.Succeeded, "missing successful transfer");
        }
        row.Check(transport.Attempts == (exit == "fail-retry" ? 2 : 1), "transport attempts");
        row.Check(transport.Ended == transport.Attempts, "incomplete transport");
        row.Check(transport.Canceled == (exit is "cancel" or "remove" ? 1 : 0), "cancellation count");
        row.Check(source.Opened > 0 && source.Opened == source.Returned, "unreturned transport streams");
        if (exit != "detach")
        {
            await upload.ClearAsync();
            row.Check(upload.Files.Count == 0, "files after clear");
        }
    }
}
