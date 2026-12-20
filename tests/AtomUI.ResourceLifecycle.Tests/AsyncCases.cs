using AtomUI.Controls;
using Avalonia;
using Avalonia.Media.Imaging;
using D = AtomUI.Desktop.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static IEnumerable<Scenario> AsyncPaths()
    {
        yield return new(typeof(D.AutoComplete), "late-query-after-detach", LateQuery);
        yield return new(typeof(AsyncImage), "replace-stream-while-opening", ImageStream);
        yield return new(typeof(D.Upload), "pending-input-detach", ReadyFile);
    }

    private sealed class Query : D.ICompleteOptionsAsyncLoader
    {
        internal CancellationToken Token;
        internal readonly TaskCompletionSource<D.CompleteOptionsLoadResult> Reply =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<D.CompleteOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
        {
            Token = token;
            return Reply.Task;
        }
    }

    private static async Task LateQuery(DemoWindow host, Observation row)
    {
        var query = new Query();
        var input = new D.AutoComplete { MinQueryLength = 0, QueryDelay = TimeSpan.Zero, OptionsAsyncLoader = query };
        await Mount(host, input);
        input.IsDropDownOpen = true;
        await Program.Until(() => query.Token.CanBeCanceled);
        row.Tree(input);
        host.Samples.Children.Clear();
        await Program.Frame(host);
        row.Check(query.Token.IsCancellationRequested, "query still active");
        query.Reply.SetResult(new D.CompleteOptionsLoadResult { Data = [new D.AutoCompleteOption { Header = "Old" }] });
        await Program.Frame(host);
        row.Check(!input.IsDropDownOpen && !input.IsLoading, "stale completion reopened dropdown");
        row.Keep(query);
    }

    private sealed class DecodeStream(byte[] data) : MemoryStream(data, false)
    {
        internal int Returns;

        protected override void Dispose(bool disposing)
        {
            if (disposing && CanRead)
            {
                Interlocked.Increment(ref Returns);
            }
            base.Dispose(disposing);
        }
    }

    // Keep the stream delegate separate from the waiter that captures the consumer.
    private static StreamImageSource CreateDelayedSource(TaskCompletionSource<CancellationToken> request,
        TaskCompletionSource<Stream> reply)
    {
        return new StreamImageSource(token =>
        {
            request.TrySetResult(token);
            return new ValueTask<Stream>(reply.Task);
        });
    }

    private static byte[] SampleImage()
    {
        using var image = new WriteableBitmap(new PixelSize(48, 48), new Vector(96, 96));
        using (var surface = image.Lock())
        {
            for (var y = 0; y < 48; y++)
            {
                for (var x = 0; x < 48; x++)
                {
                    System.Runtime.InteropServices.Marshal.WriteInt32(surface.Address, y * surface.RowBytes + x * 4,
                        unchecked((int)(x > y ? 0xff1677ff : 0xff88d2ce)));
                }
            }
        }
        using var stream = new MemoryStream();
        image.Save(stream, new PngBitmapEncoderOptions());
        return stream.ToArray();
    }

    private static async Task ImageStream(DemoWindow host, Observation row)
    {
        var payload = new DecodeStream(SampleImage());
        var request = new TaskCompletionSource<CancellationToken>(TaskCreationOptions.RunContinuationsAsynchronously);
        var reply = new TaskCompletionSource<Stream>(TaskCreationOptions.RunContinuationsAsynchronously);
        var old = CreateDelayedSource(request, reply);
        var image = new AsyncImage { IsLazy = false, Source = old };
        await Mount(host, image);
        var cancellation = await request.Task.WaitAsync(TimeSpan.FromSeconds(3));
        var replacement = new BytesImageSource(SampleImage());
        image.Source = replacement;
        await Program.Frame(host);
        reply.SetResult(payload);
        await Program.Until(() => image.LoadState is ImageLoadState.Loaded or ImageLoadState.Failed);
        await Task.Delay(300);
        row.Check(cancellation.IsCancellationRequested, "old decode not canceled");
        row.Check(image.IsImageLoaded && ReferenceEquals(image.Source, replacement), "late decode replaced image");
        row.Check(payload.Returns == 1, "late stream still owned");
        row.Tree(image);
        row.Keep(old);
    }

    private static async Task ReadyFile(DemoWindow host, Observation row)
    {
        var upload = new D.Upload { IsAutoUploadEnabled = false };
        var source = new Source();
        await Mount(host, upload);
        await upload.AddFilesAsync([new UploadFileInfo("ready.txt", source, size: 64)]);
        var file = upload.Files.Single();
        row.Check(file.Status == UploadFileStatus.Ready, "file never reached ready");
        host.Samples.Children.Remove(upload);
        host.Samples.Children.Add(upload);
        await Program.Frame(host);
        row.Check(file.Status == UploadFileStatus.Ready, "same-turn reparent released file");
        row.Tree(upload);
        host.Samples.Children.Clear();
        await Program.Frame(host);
        row.Check(file.Status == UploadFileStatus.Cancelled, "ready file not released");
        // An application-held file must not retain a detached uploader.
        row.Keep(file);
    }
}
