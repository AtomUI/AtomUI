using System.Buffers;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;

namespace AtomUI.Controls;

/// <summary>
/// Uploads each file as a <c>multipart/form-data</c> POST request through an <see cref="HttpClient" />. The file
/// content is streamed from its source without buffering, and progress is reported as bytes are written to the
/// request.
/// </summary>
/// <remarks>
/// <para>
/// Each attempt ends within bounded time. <see cref="StallTimeout" /> limits how long the attempt may go without
/// progress: opening the file, writing each chunk of the body, waiting for the response headers after the last chunk,
/// and each read of the response body. <see cref="HttpClient.Timeout" /> still applies on top of that and limits the
/// time until the response headers arrive, so for large files set it to <see cref="Timeout.InfiniteTimeSpan" /> and
/// rely on <see cref="StallTimeout" />. The client is shared, never disposed, and can serve several uploads at once.
/// </para>
/// <para>
/// Results: a 2xx response succeeds. A 4xx response fails with <see cref="UploadErrorKind.Client" />, a 5xx response
/// with <see cref="UploadErrorKind.Server" />, and any other status with <see cref="UploadErrorKind.Unknown" />. A
/// file whose content cannot be opened or read, or does not match <see cref="UploadRequest.Size" />, fails with
/// <see cref="UploadErrorKind.File" />. A connection failure, a timeout or a stall fails with
/// <see cref="UploadErrorKind.Network" />. A body that has to be sent again after a redirect or retry, from a source
/// that cannot seek, fails with <see cref="UploadErrorKind.Unknown" />. When the caller's token is canceled, the
/// attempt throws <see cref="OperationCanceledException" /> instead of returning a result.
/// </para>
/// </remarks>
public class HttpUploadTransport : IUploadTransport
{
    private const string DefaultContentType = "application/octet-stream";
    private const int BufferSize = 81920;
    private const string StalledMessage = "The upload stalled.";

    // CancellationTokenSource.CancelAfter rejects longer delays.
    private const double MaxStallMilliseconds = uint.MaxValue - 1;

    private readonly HttpClient _httpClient;
    private readonly Uri _endpoint;
    private readonly string _fieldName;
    private readonly long _maxResponseBodySize = 1024 * 1024;
    private readonly TimeSpan _stallTimeout = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Creates a transport that posts files to <paramref name="endpoint" />.
    /// </summary>
    /// <param name="httpClient">
    /// The client that sends the requests. The transport does not dispose it.
    /// </param>
    /// <param name="endpoint">
    /// The absolute <c>http</c> or <c>https</c> address to post to.
    /// </param>
    /// <param name="fieldName">
    /// The name of the form field that carries the file.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="httpClient" />, <paramref name="endpoint" /> or <paramref name="fieldName" /> is
    /// <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="endpoint" /> is not an absolute <c>http</c> or <c>https</c> address, or
    /// <paramref name="fieldName" /> is empty or white space.
    /// </exception>
    public HttpUploadTransport(HttpClient httpClient, Uri endpoint, string fieldName = "file")
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
        if (!IsHttp(endpoint))
        {
            throw new ArgumentException("The endpoint must be an absolute http or https address.", nameof(endpoint));
        }

        _httpClient = httpClient;
        _endpoint   = endpoint;
        _fieldName  = fieldName;
    }

    /// <summary>
    /// Gets the largest response body, in bytes, that the default <see cref="ParseResponseAsync" /> reads into
    /// <see cref="UploadResult.Payload" />. A larger body of a successful response leaves the payload
    /// <see langword="null" /> and the upload still succeeds. The default is 1 MiB.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value is not positive.
    /// </exception>
    public long MaxResponseBodySize
    {
        get => _maxResponseBodySize;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _maxResponseBodySize = value;
        }
    }

    /// <summary>
    /// Gets how long an attempt may go without progress before it fails with <see cref="UploadErrorKind.Network" />.
    /// The timer restarts after each chunk of the file is written and before each read of the response body; it also
    /// limits opening the file and the wait for the response headers. The default is 60 seconds.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value is shorter than one millisecond, is <see cref="Timeout.InfiniteTimeSpan" />, or is longer than about
    /// 49 days.
    /// </exception>
    public TimeSpan StallTimeout
    {
        get => _stallTimeout;
        init
        {
            if (value.TotalMilliseconds < 1 || value.TotalMilliseconds > MaxStallMilliseconds)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The stall timeout must be at least one millisecond and finite.");
            }

            _stallTimeout = value;
        }
    }

    /// <inheritdoc />
    public async Task<UploadResult> UploadAsync(
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(progress);
        cancellationToken.ThrowIfCancellationRequested();

        var stallTimeout = _stallTimeout;
        Stream? source;
        using (var openCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
        {
            openCts.CancelAfter(stallTimeout);
            try
            {
                source = await request.Source.OpenReadAsync(openCts.Token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                ThrowIfCallerCanceled(ex, cancellationToken);
                var message = openCts.IsCancellationRequested
                    ? "The file could not be opened in time."
                    : MessageOf(ex, "The file could not be opened.");
                return UploadResult.Failure(UploadErrorKind.File, message, ex);
            }
        }

        if (source is null)
        {
            return UploadResult.Failure(UploadErrorKind.File, "The file source returned no content stream.");
        }

        // The attempt token stops the request and every body send. Its stall timer starts when the request is sent
        // and restarts after each chunk; the transport cancels it itself only in the finally block below, so while
        // the attempt runs, "canceled but not by the caller" means stalled.
        using var attempt = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        ProgressStreamContent? fileContent = null;
        UploadFormContent?     form        = null;
        try
        {
            fileContent = new ProgressStreamContent(source, request.Size >= 0 ? request.Size : null, progress,
                () => attempt.CancelAfter(stallTimeout), attempt.Token);
            form = new UploadFormContent(fileContent, attempt.Token);
            // Browsers send part headers as raw UTF-8; the default Latin-1 would mangle non-ASCII file names.
            form.HeaderEncodingSelector = (_, _) => Encoding.UTF8;
            using var message = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            message.Content = form;
            fileContent.Headers.ContentType = ParseContentType(request.ContentType);
            form.Add(fileContent);
            // Replace the disposition that Add creates: the typed header would add a filename* parameter and
            // MIME-encode non-ASCII names, which many servers do not understand.
            fileContent.Headers.Remove("Content-Disposition");
            fileContent.Headers.TryAddWithoutValidation("Content-Disposition",
                $"form-data; name=\"{EscapeQuoted(_fieldName)}\"; filename=\"{EscapeQuoted(request.Name)}\"");

            try
            {
                await ConfigureRequestAsync(message, form, request, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException ex)
            {
                ThrowIfCallerCanceled(ex, cancellationToken);
                return UploadResult.Failure(UploadErrorKind.Unknown,
                    MessageOf(ex, "The request could not be prepared."), ex);
            }

            HttpResponseMessage response;
            attempt.CancelAfter(stallTimeout);
            try
            {
                response = await _httpClient
                                 .SendAsync(message, HttpCompletionOption.ResponseHeadersRead, attempt.Token)
                                 .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // The request is over, so a send the handler left running is stopped before its outcome is read.
                var stalled = IsStalled(attempt, cancellationToken);
                CancelQuietly(attempt);
                await form.WhenSendsEndedAsync().ConfigureAwait(false);
                var failure = ClassifySendFailure(ex, stalled, form, cancellationToken);
                if (failure is null)
                {
                    throw;
                }

                return failure;
            }

            using (response)
            {
                if (response.IsSuccessStatusCode)
                {
                    // A server can answer before the body is fully sent; the upload counts only if the send also
                    // completed.
                    await form.WhenSendsEndedAsync().ConfigureAwait(false);
                    var (kind, sendException) = form.LastSendFailure;
                    if (kind != ContentSendFailure.None && sendException is not null)
                    {
                        return ClassifySendFailure(sendException, IsStalled(attempt, cancellationToken), form,
                                   cancellationToken)
                               ?? UploadResult.Failure(UploadErrorKind.Network,
                                   MessageOf(sendException, "The file could not be sent."), sendException);
                    }
                }

                try
                {
                    return await ParseResponseAsync(response, request, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException ex)
                {
                    ThrowIfCallerCanceled(ex, cancellationToken);
                    return UploadResult.Failure(UploadErrorKind.Unknown,
                        MessageOf(ex, "The response could not be read."), ex);
                }
            }
        }
        finally
        {
            // Disposal order: the response and the request message (above); then stop any send the handler left
            // running, before disposing the content, because disposing the form removes its parts and a send that
            // outlived the stop would otherwise write a form without the file and end successfully; then dispose the
            // content, so no new send can start, and wait for the sends; only then the source.
            CancelQuietly(attempt);
            form?.Dispose();
            fileContent?.Dispose();
            if (form is not null)
            {
                await form.WhenSendsEndedAsync().ConfigureAwait(false);
            }
            else if (fileContent is not null)
            {
                await fileContent.WhenSendsEndedAsync().ConfigureAwait(false);
            }

            try
            {
                await source.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // The result or the original exception matters more than a failure to close the file.
                Debug.WriteLine($"HttpUploadTransport: disposing the content stream of '{request.Name}' failed: {ex}");
            }
        }
    }

    /// <summary>
    /// Adjusts the request before it is sent, for example to add headers or form fields.
    /// </summary>
    /// <param name="message">
    /// The POST request to the endpoint. Its <see cref="HttpRequestMessage.Content" /> is
    /// <paramref name="content" />.
    /// </param>
    /// <param name="content">
    /// The form, which already holds the file part.
    /// </param>
    /// <param name="request">
    /// The file being uploaded.
    /// </param>
    /// <param name="cancellationToken">
    /// The caller's token for the upload.
    /// </param>
    /// <returns>
    /// A task that completes when the request is ready to send.
    /// </returns>
    /// <remarks>
    /// The default implementation does nothing. The transport disposes the message and all of its content after the
    /// attempt, so an override must not dispose them or keep them. An <see cref="OperationCanceledException" /> thrown
    /// while the caller's token is not canceled makes the attempt fail with <see cref="UploadErrorKind.Unknown" />;
    /// any other exception propagates to the caller.
    /// </remarks>
    protected virtual ValueTask ConfigureRequestAsync(
        HttpRequestMessage message,
        MultipartFormDataContent content,
        UploadRequest request,
        CancellationToken cancellationToken) => ValueTask.CompletedTask;

    /// <summary>
    /// Converts the response to the result of the attempt.
    /// </summary>
    /// <param name="response">
    /// The response. Its headers are available; its body has not been read yet.
    /// </param>
    /// <param name="request">
    /// The file being uploaded.
    /// </param>
    /// <param name="cancellationToken">
    /// The caller's token for the upload.
    /// </param>
    /// <returns>
    /// The result of the attempt.
    /// </returns>
    /// <remarks>
    /// <para>
    /// The default implementation treats a 2xx status as success. <see cref="UploadResult.RemoteUrl" /> is the
    /// <c>Location</c> header when it is an absolute <c>http</c> or <c>https</c> address or a relative address,
    /// resolved against the final request address; otherwise it is <see langword="null" />.
    /// <see cref="UploadResult.Payload" /> is the body text, decoded with the declared charset or UTF-8, or
    /// <see langword="null" /> when the body is larger than <see cref="MaxResponseBodySize" /> or cannot be read in
    /// time. Problems with the body never turn a successful upload into a failure. Any other status fails as described
    /// on <see cref="HttpUploadTransport" />, with the status code and reason phrase as the message, and the body is
    /// not read.
    /// </para>
    /// <para>
    /// The transport disposes the response after this method ends, so an override must not keep it. An override that
    /// reads the body is responsible for bounding the time it takes. An <see cref="OperationCanceledException" />
    /// thrown while the caller's token is not canceled makes the attempt fail with
    /// <see cref="UploadErrorKind.Unknown" />; any other exception propagates to the caller.
    /// </para>
    /// </remarks>
    protected virtual async ValueTask<UploadResult> ParseResponseAsync(
        HttpResponseMessage response,
        UploadRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(response);
        var status = (int)response.StatusCode;
        if (response.IsSuccessStatusCode)
        {
            var payload = await TryReadBodyAsync(response.Content, cancellationToken).ConfigureAwait(false);
            return UploadResult.Success(ResolveRemoteUrl(response), payload);
        }

        var kind = status switch
        {
            >= 400 and < 500 => UploadErrorKind.Client,
            >= 500 and < 600 => UploadErrorKind.Server,
            _ => UploadErrorKind.Unknown
        };
        var message = string.IsNullOrWhiteSpace(response.ReasonPhrase)
            ? $"The server responded with status code {status}."
            : $"The server responded with status code {status} ({response.ReasonPhrase}).";
        return UploadResult.Failure(kind, message);
    }

    // Returns null when the exception is not one the transport classifies, so that the caller rethrows it.
    private static UploadResult? ClassifySendFailure(
        Exception exception,
        bool stalled,
        UploadFormContent content,
        CancellationToken cancellationToken)
    {
        ThrowIfCallerCanceled(exception, cancellationToken);
        var (kind, sendException) = content.LastSendFailure;
        if (kind == ContentSendFailure.Source && sendException is not null)
        {
            return UploadResult.Failure(UploadErrorKind.File, MessageOf(sendException, "The file could not be read."),
                sendException);
        }

        if (kind == ContentSendFailure.NotResendable && sendException is not null)
        {
            return UploadResult.Failure(UploadErrorKind.Unknown,
                MessageOf(sendException, "The file could not be sent again."), sendException);
        }

        if (stalled)
        {
            return UploadResult.Failure(UploadErrorKind.Network, StalledMessage, exception);
        }

        return exception switch
        {
            OperationCanceledException { InnerException: TimeoutException } => UploadResult.Failure(
                UploadErrorKind.Network, MessageOf(exception, "The request timed out."), exception),
            OperationCanceledException => UploadResult.Failure(UploadErrorKind.Network,
                "The request was canceled before it completed.", exception),
            HttpRequestException => UploadResult.Failure(UploadErrorKind.Network,
                MessageOf(exception, "The server could not be reached."), exception),
            _ => null
        };
    }

    // Any problem reading a successful response's body yields null: the file is already stored, and failing here
    // would make the caller upload it again.
    private async Task<string?> TryReadBodyAsync(HttpContent content, CancellationToken cancellationToken)
    {
        var limit = _maxResponseBodySize;
        if (content.Headers.ContentLength > limit)
        {
            return null;
        }

        using var readCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
        try
        {
            readCts.CancelAfter(_stallTimeout);
            var stream = await content.ReadAsStreamAsync(readCts.Token).ConfigureAwait(false);
            await using (stream.ConfigureAwait(false))
            {
                using var body = new MemoryStream();
                while (true)
                {
                    readCts.CancelAfter(_stallTimeout);
                    var wanted = (int)Math.Min(buffer.Length, limit - body.Length + 1);
                    var read   = await stream.ReadAsync(buffer.AsMemory(0, wanted), readCts.Token).ConfigureAwait(false);
                    if (read == 0)
                    {
                        break;
                    }

                    body.Write(buffer, 0, read);
                    if (body.Length > limit)
                    {
                        return null;
                    }
                }

                return Decode(body.GetBuffer().AsSpan(0, (int)body.Length), content.Headers.ContentType?.CharSet);
            }
        }
        catch (Exception ex)
        {
            ThrowIfCallerCanceled(ex, cancellationToken);
            return null;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private Uri? ResolveRemoteUrl(HttpResponseMessage response)
    {
        if (!response.Headers.NonValidated.TryGetValues("Location", out var values))
        {
            return null;
        }

        string? raw = null;
        foreach (var value in values)
        {
            raw = value.Trim();
            break;
        }

        if (string.IsNullOrEmpty(raw))
        {
            return null;
        }

        if (Uri.TryCreate(raw, UriKind.Absolute, out var absolute) && IsHttp(absolute))
        {
            return absolute;
        }

        // On Unix "/path" parses as an absolute file URI, so anything that is not an absolute http address is
        // resolved against the request address; an absolute address with another scheme stays non-http and is
        // rejected.
        var baseUri = response.RequestMessage?.RequestUri is { IsAbsoluteUri: true } requestUri
            ? requestUri
            : _endpoint;
        return Uri.TryCreate(baseUri, raw, out var resolved) && IsHttp(resolved) ? resolved : null;
    }

    private static string Decode(ReadOnlySpan<byte> bytes, string? charset)
    {
        var encoding = Encoding.UTF8;
        if (!string.IsNullOrWhiteSpace(charset))
        {
            try
            {
                encoding = Encoding.GetEncoding(charset.Trim().Trim('"'));
            }
            catch (Exception)
            {
                // An unknown or unsupported charset falls back to UTF-8.
            }
        }

        var preamble = encoding.Preamble;
        if (!preamble.IsEmpty && bytes.StartsWith(preamble))
        {
            bytes = bytes[preamble.Length..];
        }

        return encoding.GetString(bytes);
    }

    // Matches how browsers write form-data names: the value is sent as is, except for the characters that would end
    // the quoted string or the header line.
    private static string EscapeQuoted(string value) =>
        value.Replace("\"", "%22").Replace("\r", "%0D").Replace("\n", "%0A");

    private static bool IsStalled(CancellationTokenSource attempt, CancellationToken cancellationToken) =>
        attempt.IsCancellationRequested && !cancellationToken.IsCancellationRequested;

    private static void ThrowIfCallerCanceled(Exception exception, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException("The upload was canceled.", exception, cancellationToken);
        }
    }

    private static void CancelQuietly(CancellationTokenSource source)
    {
        try
        {
            source.Cancel();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"HttpUploadTransport: a cancellation callback failed: {ex}");
        }
    }

    private static bool IsHttp(Uri uri) =>
        uri.IsAbsoluteUri && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private static MediaTypeHeaderValue ParseContentType(string? contentType) =>
        MediaTypeHeaderValue.TryParse(contentType, out var parsed)
            ? parsed
            : new MediaTypeHeaderValue(DefaultContentType);

    private static string MessageOf(Exception exception, string fallback) =>
        string.IsNullOrWhiteSpace(exception.Message) ? fallback : exception.Message;
}
