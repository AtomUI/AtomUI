using System.Buffers;
using System.Net;

namespace AtomUI.Controls;

/// <summary>
/// The reason the latest send of a <see cref="ProgressStreamContent" /> failed.
/// </summary>
internal enum ContentSendFailure
{
    /// <summary>
    /// The latest send completed, or no send has run.
    /// </summary>
    None,

    /// <summary>
    /// The source stream could not be read, or held a different number of bytes than declared.
    /// </summary>
    Source,

    /// <summary>
    /// The handler asked to send the body again, but the source stream cannot seek back to the start.
    /// </summary>
    NotResendable,

    /// <summary>
    /// Writing to the request stream failed or was canceled.
    /// </summary>
    Transfer
}

/// <summary>
/// Sends the content of a source stream in chunks and reports the bytes written. Sends never overlap: a send that
/// starts while another runs waits for it to end and then rewinds the source. The content does not own the stream;
/// the caller disposes this content, then awaits <see cref="WhenSendsEndedAsync" />, and only then disposes the stream.
/// </summary>
internal sealed class ProgressStreamContent : HttpContent
{
    private const int BufferSize = 81920;

    private readonly Stream _source;
    private readonly long? _length;
    private readonly IProgress<UploadProgress> _progress;
    private readonly Action _chunkWritten;
    private readonly CancellationToken _attemptToken;
    private readonly object _gate = new();

    // Guarded by _gate.
    private Task _sends = Task.CompletedTask;
    private int _sendCount;
    private bool _disposed;
    private ContentSendFailure _lastFailureKind;
    private Exception? _lastFailure;

    // Touched only by the running send; sends are serialized through _sends.
    private long _startPosition = -1;
    private long _highestReported = -1;
    private ContentSendFailure _currentFailureKind;

    /// <summary>
    /// Creates content that sends <paramref name="source" /> from its current position.
    /// </summary>
    /// <param name="source">
    /// The stream to read. It stays owned by the caller.
    /// </param>
    /// <param name="length">
    /// The number of bytes the stream holds from its current position, or <see langword="null" /> when unknown.
    /// A known length becomes the Content-Length of this part, and a stream that ends earlier or later fails.
    /// </param>
    /// <param name="progress">
    /// Receives the bytes written so far, with <paramref name="length" /> as the total. Values only increase, also
    /// when the body is sent again.
    /// </param>
    /// <param name="chunkWritten">
    /// Called after each chunk is written, for example to restart a stall timer.
    /// </param>
    /// <param name="attemptToken">
    /// Stops every send in addition to the token the handler passes, so that a send the handler left running still
    /// ends when the upload attempt ends.
    /// </param>
    public ProgressStreamContent(
        Stream source,
        long? length,
        IProgress<UploadProgress> progress,
        Action chunkWritten,
        CancellationToken attemptToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(progress);
        ArgumentNullException.ThrowIfNull(chunkWritten);
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), length, "The length must not be negative.");
        }

        _source       = source;
        _length       = length;
        _progress     = progress;
        _chunkWritten = chunkWritten;
        _attemptToken = attemptToken;
    }

    /// <summary>
    /// Gets why the latest send failed and the exception it failed with. Read it after
    /// <see cref="WhenSendsEndedAsync" /> completes.
    /// </summary>
    public (ContentSendFailure Kind, Exception? Exception) LastSendFailure
    {
        get
        {
            lock (_gate)
            {
                return (_lastFailureKind, _lastFailure);
            }
        }
    }

    /// <summary>
    /// Returns a task that completes, without fault, when every send started so far has ended.
    /// </summary>
    public Task WhenSendsEndedAsync()
    {
        lock (_gate)
        {
            return _sends;
        }
    }

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context,
                                                   CancellationToken cancellationToken)
    {
        Task                 previous;
        TaskCompletionSource ended;
        int                  index;
        // Registering the send and checking disposal happen together, so a caller that disposes this content and
        // then awaits WhenSendsEndedAsync sees every send that can still touch the source.
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            previous = _sends;
            ended    = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _sends   = ended.Task;
            index    = _sendCount++;
        }

        return SendAsync(stream, previous, ended, index, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            lock (_gate)
            {
                _disposed = true;
            }
        }

        base.Dispose(disposing);
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _length ?? 0;
        return _length.HasValue;
    }

    private async Task SendAsync(Stream target, Task previous, TaskCompletionSource ended, int index,
                                 CancellationToken cancellationToken)
    {
        try
        {
            // Each send's task completes only after the send before it, so awaiting it waits for all earlier sends.
            await previous.ConfigureAwait(false);
            _currentFailureKind = ContentSendFailure.None;
            // A form serializes its parts without the handler's token; it passes the token of its own send on the
            // stream instead, so every send carries its own token.
            var formSendToken = target is FormSendStream formStream ? formStream.SendToken : CancellationToken.None;
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _attemptToken,
                formSendToken);
            await CopyAsync(target, index, linked.Token).ConfigureAwait(false);
            SetLastFailure(ContentSendFailure.None, null);
        }
        catch (Exception ex)
        {
            SetLastFailure(_currentFailureKind == ContentSendFailure.None
                ? ContentSendFailure.Transfer
                : _currentFailureKind, ex);
            throw;
        }
        finally
        {
            ended.TrySetResult();
        }
    }

    private async Task CopyAsync(Stream target, int index, CancellationToken cancellationToken)
    {
        Rewind(index, cancellationToken);
        var buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
        try
        {
            long sent = 0;
            while (true)
            {
                // A source may ignore the token, so a stopped send must not reach it at all.
                cancellationToken.ThrowIfCancellationRequested();
                int read;
                try
                {
                    read = await _source.ReadAsync(buffer.AsMemory(0, BufferSize), cancellationToken)
                                        .ConfigureAwait(false);
                }
                catch (Exception ex) when (!IsCancellation(ex, cancellationToken))
                {
                    _currentFailureKind = ContentSendFailure.Source;
                    throw;
                }

                if (read == 0)
                {
                    break;
                }

                if (sent + read > _length)
                {
                    _currentFailureKind = ContentSendFailure.Source;
                    throw new IOException($"The file holds more than the {_length} bytes it was declared to have.");
                }

                await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                sent += read;
                _chunkWritten();
                Report(sent);
            }

            if (sent < _length)
            {
                _currentFailureKind = ContentSendFailure.Source;
                throw new IOException($"The file ended after {sent} of the {_length} bytes it was declared to have.");
            }

            Report(sent);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    // A handler may send the body again, for example after a redirect; each send starts where the first one did.
    private void Rewind(int index, CancellationToken cancellationToken)
    {
        if (index > 0 && _startPosition < 0)
        {
            _currentFailureKind = ContentSendFailure.NotResendable;
            throw new InvalidOperationException(
                "The file cannot be sent again because its content stream does not support seeking.");
        }

        try
        {
            if (index == 0)
            {
                if (_source.CanSeek)
                {
                    _startPosition = _source.Position;
                }
            }
            else
            {
                _source.Position = _startPosition;
            }
        }
        catch (Exception ex) when (!IsCancellation(ex, cancellationToken))
        {
            _currentFailureKind = ContentSendFailure.Source;
            throw;
        }
    }

    private void Report(long sent)
    {
        if (sent <= _highestReported)
        {
            return;
        }

        _highestReported = sent;
        try
        {
            _progress.Report(new UploadProgress(sent, _length));
        }
        catch
        {
            // A failing progress observer must not fail the upload.
        }
    }

    private void SetLastFailure(ContentSendFailure kind, Exception? exception)
    {
        lock (_gate)
        {
            _lastFailureKind = kind;
            _lastFailure     = exception;
        }
    }

    private static bool IsCancellation(Exception exception, CancellationToken cancellationToken) =>
        exception is OperationCanceledException && cancellationToken.IsCancellationRequested;
}

/// <summary>
/// The form that carries a <see cref="ProgressStreamContent" /> part. It tracks sends of the whole body from the
/// moment the handler starts one, so a response that arrives before the handler reaches the file part still finds
/// the send registered. Sends of the form never overlap.
/// </summary>
internal sealed class UploadFormContent : MultipartFormDataContent
{
    private readonly ProgressStreamContent _filePart;
    private readonly CancellationToken _attemptToken;
    private readonly object _gate = new();

    // Guarded by _gate.
    private Task _sends = Task.CompletedTask;
    private int _sendCount;
    private bool _disposed;
    private Exception? _lastFailure;

    /// <summary>
    /// Creates an empty form whose outcome is reported together with <paramref name="filePart" />. The caller adds the
    /// part.
    /// </summary>
    /// <param name="filePart">
    /// The file part whose read failures decide the failure category.
    /// </param>
    /// <param name="attemptToken">
    /// Stops every send of the form, including its boundaries and part headers, in addition to the token the handler
    /// passes. Cancel it before disposing the form: a send that is still running then ends with
    /// <see cref="OperationCanceledException" /> instead of writing a form whose parts were removed by disposal.
    /// </param>
    public UploadFormContent(ProgressStreamContent filePart, CancellationToken attemptToken)
    {
        ArgumentNullException.ThrowIfNull(filePart);
        _filePart     = filePart;
        _attemptToken = attemptToken;
    }

    /// <summary>
    /// Gets why the latest send of the body failed and the exception it failed with. A failure of the file part
    /// keeps its own category; any other failure while sending the form is <see cref="ContentSendFailure.Transfer" />.
    /// Read it after <see cref="WhenSendsEndedAsync" /> completes.
    /// </summary>
    public (ContentSendFailure Kind, Exception? Exception) LastSendFailure
    {
        get
        {
            int        sendCount;
            Exception? lastFailure;
            lock (_gate)
            {
                sendCount   = _sendCount;
                lastFailure = _lastFailure;
            }

            var part = _filePart.LastSendFailure;
            if (sendCount == 0 || part.Kind is ContentSendFailure.Source or ContentSendFailure.NotResendable)
            {
                return part;
            }

            return lastFailure is null ? (ContentSendFailure.None, null) : (ContentSendFailure.Transfer, lastFailure);
        }
    }

    /// <summary>
    /// Returns a task that completes, without fault, when every send of the form and of the file part started so far
    /// has ended.
    /// </summary>
    public async Task WhenSendsEndedAsync()
    {
        Task sends;
        lock (_gate)
        {
            sends = _sends;
        }

        await sends.ConfigureAwait(false);
        await _filePart.WhenSendsEndedAsync().ConfigureAwait(false);
    }

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context,
                                                   CancellationToken cancellationToken)
    {
        Task                 previous;
        TaskCompletionSource ended;
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            previous = _sends;
            ended    = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _sends   = ended.Task;
            _sendCount++;
        }

        return SendAsync(stream, context, previous, ended, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            lock (_gate)
            {
                _disposed = true;
            }
        }

        base.Dispose(disposing);
    }

    private async Task SendAsync(Stream stream, TransportContext? context, Task previous, TaskCompletionSource ended,
                                 CancellationToken cancellationToken)
    {
        try
        {
            await previous.ConfigureAwait(false);
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _attemptToken);
            try
            {
                // For a derived type, the token overload of the base forwards to the virtual overload without a
                // token, which is overridden here and would register this send again and wait for itself. The
                // overload without a token serializes the parts directly, so the token of this send travels on the
                // stream: every write of the base checks it, and the file part links it into its own send.
                await base.SerializeToStreamAsync(new FormSendStream(stream, linked.Token), context)
                          .ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException && linked.IsCancellationRequested)
            {
                // Disposing the form empties its part list and disposes the parts; a send that the attempt has
                // already stopped then fails in whatever step it was in. It reports the stop, not that step.
                throw new OperationCanceledException("The form was sent after the upload attempt ended.", ex,
                    linked.Token);
            }

            SetLastFailure(null);
        }
        catch (Exception ex)
        {
            SetLastFailure(ex);
            throw;
        }
        finally
        {
            ended.TrySetResult();
        }
    }

    private void SetLastFailure(Exception? exception)
    {
        lock (_gate)
        {
            _lastFailure = exception;
        }
    }
}

/// <summary>
/// The stream an <see cref="UploadFormContent" /> serializes its parts to during one send. It checks the token of that
/// send before every write and hands it to the file part, because the base form passes no token to either.
/// </summary>
internal sealed class FormSendStream : Stream
{
    private readonly Stream _inner;

    /// <summary>
    /// Wraps <paramref name="inner" /> for the send that <paramref name="sendToken" /> stops.
    /// </summary>
    /// <param name="inner">
    /// The stream the handler serializes the request body to. It stays owned by the handler.
    /// </param>
    /// <param name="sendToken">
    /// The token of the send: the handler's token linked with the token of the upload attempt.
    /// </param>
    public FormSendStream(Stream inner, CancellationToken sendToken)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner    = inner;
        SendToken = sendToken;
    }

    /// <summary>
    /// Gets the token of the send that writes to this stream.
    /// </summary>
    public CancellationToken SendToken { get; }

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        SendToken.ThrowIfCancellationRequested();
        _inner.Write(buffer, offset, count);
    }

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        SendToken.ThrowIfCancellationRequested();
        _inner.Write(buffer);
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        WriteAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,
                                               CancellationToken cancellationToken = default)
    {
        if (!cancellationToken.CanBeCanceled || cancellationToken == SendToken)
        {
            SendToken.ThrowIfCancellationRequested();
            await _inner.WriteAsync(buffer, SendToken).ConfigureAwait(false);
            return;
        }

        using var linked = CancellationTokenSource.CreateLinkedTokenSource(SendToken, cancellationToken);
        linked.Token.ThrowIfCancellationRequested();
        await _inner.WriteAsync(buffer, linked.Token).ConfigureAwait(false);
    }

    public override void Flush() => _inner.Flush();

    public override Task FlushAsync(CancellationToken cancellationToken) => _inner.FlushAsync(cancellationToken);

    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
}
