using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Logging;
using Avalonia.Platform;
using Avalonia.VisualTree;
using UploadControl = AtomUI.Desktop.Controls.Upload;

namespace AtomUIGallery.ShowCases.Upload;

/// <summary>
/// Demonstrates file admission, manual upload and automatic transport using in-memory sample data.
/// </summary>
public partial class UploadShowCase : GalleryReactiveUserControl<UploadViewModel>
{
    /// <summary>
    /// The localization scope for the upload examples.
    /// </summary>
    public const string LanguageId = nameof(UploadShowCase);

    private static readonly Uri DemoImageUri = new("avares://AtomUIGallery/Assets/ImagePreviewerShowCase/1.png");

    // Files that the examples upload by code when they load. Their results are not announced, so that opening the
    // page does not pop up messages the user did not cause.
    private static readonly object PreloadedFileMarker = new();

    // Files the examples restore at start. A language change replaces only these, so that files the user added and
    // their uploads are left alone.
    private static readonly object RestoredFileMarker = new();

    private WindowMessageManager? _messageManager;

    // The upload controls that show restored files, held weakly so that the page does not keep a discarded one alive.
    private readonly ConditionalWeakTable<UploadControl, object> _restoredUploads = new();

    // Upload controls whose preloaded files are being added, and those asked again meanwhile. An entry lives only for
    // one add, so neither set keeps a control alive.
    private readonly HashSet<UploadControl> _preloadingUploads = [];
    private readonly HashSet<UploadControl> _preloadRequests = [];

    public UploadShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            if (DataContext is UploadViewModel viewModel)
            {
                RefreshLocalizedFiles(viewModel, keepAddedFiles: false);

                var languageManager = GalleryLocalization.GetLanguageManager();
                if (languageManager != null)
                {
                    EventHandler<LanguageChangedEventArgs> handler =
                        (_, _) => RefreshLocalizedFiles(viewModel, keepAddedFiles: true);
                    languageManager.LanguageChanged += handler;
                    Disposable.Create(() => languageManager.LanguageChanged -= handler)
                              .DisposeWith(disposables);
                }

                Disposable.Create(() =>
                {
                    viewModel.DefaultFiles             = null;
                    viewModel.SemanticOwnerFiles       = null;
                    viewModel.SemanticStyleFiles       = null;
                    viewModel.SemanticStyleFramedFiles = null;
                    viewModel.PicturesWallFiles        = null;
                    viewModel.PictureCircleFiles       = null;
                    viewModel.PictureListStyleFiles    = null;
                    viewModel.ScrollableUploadFiles    = null;
                }).DisposeWith(disposables);
            }
        });
    }

    /// <summary>
    /// Releases the notification manager associated with the previous window.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _messageManager?.Dispose();
        _messageManager = null;
    }

    // A restored file can belong to one upload control only, so every control gets files of its own, created anew
    // on every refresh. On a language change, the files an attached control holds besides its restored ones, such as
    // files the user added and the file uploaded at load, are passed back with the new restored files: the control
    // keeps a file that is already in its list untouched, so their uploads go on. The admission policy carries its
    // messages, so it is created again with the new language.
    private void RefreshLocalizedFiles(UploadViewModel viewModel, bool keepAddedFiles)
    {
        viewModel.AvatarAdmissionPolicy = new UploadAvatarAdmissionPolicy(
            UploadShowCaseLanguage.Get(
                UploadShowCaseLangResourceKind.P2CancelJpgPngOnly,
                "You can only upload JPG/PNG file!"),
            UploadShowCaseLanguage.Get(
                UploadShowCaseLangResourceKind.P2CancelImageSize,
                "Image must be smaller than 2MB!"));
        viewModel.DefaultFiles = MergeRestoredFiles("DefaultFileList", CreateDefaultFiles(), keepAddedFiles);
        viewModel.SemanticOwnerFiles =
            MergeRestoredFiles("UploadSemanticOwner", CreateSemanticFiles(), keepAddedFiles);
        viewModel.SemanticStyleFiles =
            MergeRestoredFiles("SemanticStyleUpload", CreateSemanticFiles(), keepAddedFiles);
        viewModel.SemanticStyleFramedFiles =
            MergeRestoredFiles("SemanticStyleFramedUpload", CreateSemanticFiles(), keepAddedFiles);
        viewModel.PicturesWallFiles =
            MergeRestoredFiles("PicturesWallUpload", CreatePictureWallFiles(), keepAddedFiles);
        viewModel.PictureCircleFiles =
            MergeRestoredFiles("PicturesCircleWallUpload", CreatePictureCircleFiles(), keepAddedFiles);
        viewModel.PictureListStyleFiles =
            MergeRestoredFiles("PictureListUpload", CreatePictureListStyleFiles(), keepAddedFiles);
        viewModel.ScrollableUploadFiles =
            MergeRestoredFiles("ScrollableUpload", CreateScrollableFiles(), keepAddedFiles);
    }

    private UploadFile[] MergeRestoredFiles(string uploadName, UploadFile[] restoredFiles, bool keepAddedFiles)
    {
        if (!keepAddedFiles || FindAttachedRestoredUpload(uploadName) is not { } upload)
        {
            return restoredFiles;
        }

        return
        [
            ..restoredFiles,
            ..upload.Files.Where(file => !ReferenceEquals(file.UserData, RestoredFileMarker))
        ];
    }

    // Only an attached control counts: a detached one may be a discarded copy whose files must not reach another
    // control.
    private UploadControl? FindAttachedRestoredUpload(string uploadName)
    {
        foreach (var (upload, _) in _restoredUploads)
        {
            if (upload.Name == uploadName && upload.IsAttachedToVisualTree())
            {
                return upload;
            }
        }

        return null;
    }

    private void HandleRestoredUploadLoaded(object? sender, RoutedEventArgs e)
    {
        if (sender is UploadControl upload)
        {
            _restoredUploads.AddOrUpdate(upload, RestoredFileMarker);
        }
    }

    private static UploadFile[] CreateDefaultFiles()
    {
        return
        [
            Restore("yyy.png"),
            Restore(
                "zzz.png",
                status: UploadFileStatus.Failed,
                errorMessage: UploadShowCaseLanguage.Get(
                    UploadShowCaseLangResourceKind.P2ErrorServer500,
                    "Server Error 500"))
        ];
    }

    private static UploadFile[] CreateSemanticFiles()
    {
        return
        [
            Restore("xxx.png"),
            Restore("yyy.png"),
            Restore(
                "zzz.png",
                status: UploadFileStatus.Failed,
                errorMessage: UploadShowCaseLanguage.Get(
                    UploadShowCaseLangResourceKind.P2ErrorServer500,
                    "Server Error 500"))
        ];
    }

    private static UploadFile[] CreatePictureWallFiles()
    {
        return
        [
            CreatePictureFile(),
            CreatePictureFile(),
            CreatePictureFile(),
            CreatePictureFile(),
            Restore(
                "image.png",
                status: UploadFileStatus.Failed,
                errorMessage: UploadShowCaseLanguage.Get(
                    UploadShowCaseLangResourceKind.P2ErrorUpload,
                    "Upload error!"))
        ];
    }

    private static UploadFile[] CreatePictureCircleFiles()
    {
        return
        [
            CreatePictureFile(),
            CreatePictureFile(),
            CreatePictureFile()
        ];
    }

    private static UploadFile[] CreatePictureListStyleFiles()
    {
        return
        [
            CreatePictureFile("yyy.png"),
            Restore(
                "zzz.png",
                status: UploadFileStatus.Failed,
                errorMessage: UploadShowCaseLanguage.Get(
                    UploadShowCaseLangResourceKind.P2ErrorUpload,
                    "Upload error!"))
        ];
    }

    private static UploadFile[] CreateScrollableFiles()
    {
        return
        [
            CreateTextFile("design-spec.pdf"),
            CreateTextFile("avatar.png"),
            CreateTextFile("large-video.mov", UploadFileStatus.Failed, UploadShowCaseLanguage.Get(
                UploadShowCaseLangResourceKind.P2ErrorServer500,
                "Server Error 500")),
            CreateTextFile("contract.docx"),
            CreateTextFile("screenshot.jpg"),
            CreateTextFile("data.csv")
        ];
    }

    private static UploadFile CreatePictureFile(string name = "image.png")
    {
        return Restore(name, DemoImageUri);
    }

    private static UploadFile CreateTextFile(
        string name,
        UploadFileStatus status = UploadFileStatus.Succeeded,
        string? errorMessage = null)
    {
        return Restore(name, size: 1024 * 128, status: status, errorMessage: errorMessage);
    }

    private static UploadFile Restore(
        string name,
        Uri? remoteUrl = null,
        long? size = null,
        UploadFileStatus status = UploadFileStatus.Succeeded,
        string? errorMessage = null)
    {
        return UploadFile.Restore(name, remoteUrl, size, status, errorMessage, RestoredFileMarker);
    }

    // The examples that show a file being uploaded add it by code when they load, and add it again when their restored
    // files are replaced without it, as on reactivation. The mock transport then uploads it for real.
    private void HandlePreloadedUploadLoaded(object? sender, RoutedEventArgs e)
    {
        if (sender is UploadControl upload)
        {
            _restoredUploads.AddOrUpdate(upload, RestoredFileMarker);
            upload.PropertyChanged -= HandlePreloadedUploadPropertyChanged;
            upload.PropertyChanged += HandlePreloadedUploadPropertyChanged;
            PreloadFiles(upload);
        }
    }

    private void HandlePreloadedUploadUnloaded(object? sender, RoutedEventArgs e)
    {
        if (sender is UploadControl upload)
        {
            upload.PropertyChanged -= HandlePreloadedUploadPropertyChanged;
        }
    }

    private void HandlePreloadedUploadPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is UploadControl upload && e.Property == UploadControl.DefaultFilesProperty)
        {
            PreloadFiles(upload);
        }
    }

    // An event-style entry point: it handles every exception itself, so that a failed demo never takes the app down.
    private async void PreloadFiles(UploadControl upload)
    {
        if (!_preloadingUploads.Add(upload))
        {
            _preloadRequests.Add(upload);
            return;
        }

        try
        {
            do
            {
                _preloadRequests.Remove(upload);
                var files = CreateMissingPreloadedFiles(upload);
                if (files.Length == 0)
                {
                    break;
                }

                try
                {
                    var admission = await upload.AddFilesAsync(files);
                    foreach (var file in admission.AcceptedFiles)
                    {
                        file.UserData = PreloadedFileMarker;
                    }
                }
                catch (OperationCanceledException)
                {
                    // A canceled task has no result. Retain any demo files committed before cancellation.
                    MarkPreloadedFiles(upload, files);
                }
            } while (_preloadRequests.Contains(upload));
        }
        catch (Exception exception)
        {
            Logger.TryGet(LogEventLevel.Warning, LogArea.Control)?.Log(
                this,
                "Could not add the demo files of {Upload}: {Error}",
                upload.Name,
                exception);
        }
        finally
        {
            _preloadingUploads.Remove(upload);
            _preloadRequests.Remove(upload);
        }
    }

    private static void MarkPreloadedFiles(UploadControl upload, IEnumerable<UploadFileInfo> infos)
    {
        foreach (var info in infos)
        {
            var file = upload.Files.FirstOrDefault(file => file.UserData is null &&
                                                           file.Name == info.Name &&
                                                           file.LocalPath == info.Path &&
                                                           file.Size == info.Size);
            if (file is not null)
            {
                file.UserData = PreloadedFileMarker;
            }
        }
    }

    // Nothing is added before the restored files arrive, because assigning them replaces the whole list.
    private static UploadFileInfo[] CreateMissingPreloadedFiles(UploadControl upload)
    {
        if (!upload.IsAttachedToVisualTree() || upload.DefaultFiles is null)
        {
            return [];
        }

        string[] names = upload.Name switch
        {
            "DefaultFileList" => ["xxx.png"],
            "PicturesWallUpload" => ["image.png"],
            "PictureListUpload" => ["xxx.png"],
            "ScrollableUpload" => ["release-notes.md", "archive.zip"],
            _ => []
        };
        return names.Where(name => !upload.Files.Any(file => file.Name == name &&
                                                             ReferenceEquals(file.UserData, PreloadedFileMarker)))
                    .Select(CreateInMemoryFile)
                    .ToArray();
    }

    private static UploadFileInfo CreateInMemoryFile(string name)
    {
        return name switch
        {
            "release-notes.md" => CreateInMemoryFile(name, 96 * 1024, "text/markdown"),
            "archive.zip" => CreateInMemoryFile(name, 512 * 1024, "application/zip"),
            _ => CreateInMemoryPicture(name)
        };
    }

    private static UploadFileInfo CreateInMemoryPicture(string name)
    {
        using var stream = AssetLoader.Open(DemoImageUri);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var source = new InMemoryUploadFileSource(buffer.ToArray());
        // The path only gives the thumbnail something to show; the content is sent from memory.
        return new UploadFileInfo(name, source, DemoImageUri, source.Length, "image/png");
    }

    private static UploadFileInfo CreateInMemoryFile(string name, int size, string contentType)
    {
        var source = new InMemoryUploadFileSource(new byte[size]);
        return new UploadFileInfo(name, source, size: source.Length, contentType: contentType);
    }

    private async void HandleStartUploadClick(object? sender, RoutedEventArgs e)
    {
        // The button carries the upload it starts in Tag, bound by element name in the same template.
        if (sender is Control { Tag: UploadControl upload })
        {
            var attempts = await upload.UploadAsync();
            // Files that never entered the queue have no status change for the regular handler to announce.
            if (upload.IsAttachedToVisualTree() &&
                attempts.Any(attempt => attempt.Status == UploadAttemptStatus.NotStarted))
            {
                GetMessageManager()?.Show(new AtomUIMessage(
                    UploadShowCaseLanguage.Get(UploadShowCaseLangResourceKind.P2ErrorUpload, "Upload error!"))
                {
                    Type = MessageType.Error
                });
            }
        }
    }

    private void HandlePngOnlyAdmissionCompleted(object? sender, UploadAdmissionResult e)
    {
        if (e.RejectedItems.Any(item => item.Reason == UploadRejectionReason.FileTypeNotAllowed))
        {
            GetMessageManager()?.Show(new AtomUIMessage(
                UploadShowCaseLanguage.Get(
                    UploadShowCaseLangResourceKind.P2CancelPngOnly,
                    "You can only upload PNG file!"))
            {
                Type = MessageType.Error
            });
        }
    }

    private void HandleFileStatusChanged(object? sender, UploadFileStatusChangedEventArgs e)
    {
        if (ReferenceEquals(e.File.UserData, PreloadedFileMarker))
        {
            return;
        }

        if (e.NewStatus == UploadFileStatus.Failed)
        {
            GetMessageManager()?.Show(new AtomUIMessage(
                e.File.ErrorMessage ?? UploadShowCaseLanguage.Get(
                    UploadShowCaseLangResourceKind.P2ErrorUpload,
                    "Upload error!"))
            {
                Type = MessageType.Error
            });
        }
        else if (e.NewStatus == UploadFileStatus.Succeeded)
        {
            GetMessageManager()?.Show(new AtomUIMessage(
                UploadShowCaseLanguage.Format(
                    UploadShowCaseLangResourceKind.P2UploadSuccessFormat,
                    "{0} uploaded successfully!",
                    e.File.Name))
            {
                Type = MessageType.Success
            });
        }
    }

    private WindowMessageManager? GetMessageManager()
    {
        if (_messageManager is not null)
        {
            return _messageManager;
        }

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return null;
        }

        _messageManager = new WindowMessageManager(topLevel)
        {
            MaxItems = 10
        };
        return _messageManager;
    }
}

internal static class UploadShowCaseLanguage
{
    public static string Get(UploadShowCaseLangResourceKind resourceKind, string fallback)
    {
        return GalleryLocalization.Get(resourceKind, fallback);
    }

    public static string Format(UploadShowCaseLangResourceKind resourceKind, string fallback, params object?[] args)
    {
        return GalleryLocalization.Format(resourceKind, fallback, args);
    }
}

/// <summary>
/// Pretends to upload a file: reads its content chunk by chunk, waits a random delay before each chunk and reports the
/// bytes read as sent, never more than the size of the file. About one upload in three fails with a server error after
/// a few chunks, and content shorter than its announced size fails as a file error.
/// </summary>
public class UploadMockTransport : IUploadTransport
{
    private const int ChunkSizeOfUnknownLength = 64 * 1024;

    /// <summary>
    /// The shortest delay before a chunk is sent.
    /// </summary>
    public TimeSpan MinChunkDelay { get; init; } = TimeSpan.FromMilliseconds(300);

    /// <summary>
    /// The longest delay before a chunk is sent. Longer delays keep a file in the uploading state for longer.
    /// </summary>
    public TimeSpan MaxChunkDelay { get; init; } = TimeSpan.FromMilliseconds(1000);

    /// <inheritdoc />
    public async Task<UploadResult> UploadAsync(
        UploadRequest request,
        IProgress<UploadProgress> progress,
        CancellationToken cancellationToken)
    {
        var bytesSent     = 0L;
        var isServerError = Random.Shared.Next(1, 10) % 3 == 0;
        var cycle         = 0;
        var buffer        = new byte[16 * 1024];
        await using var stream = await request.Source.OpenReadAsync(cancellationToken);
        var totalBytes = request.Size ?? (stream.CanSeek ? stream.Length - stream.Position : null);
        while (totalBytes is null || bytesSent < totalBytes)
        {
            await Task.Delay(NextChunkDelay(), cancellationToken);
            var chunkSize = NextChunkSize(totalBytes);
            if (totalBytes is { } total)
            {
                chunkSize = Math.Min(chunkSize, total - bytesSent);
            }

            var chunkRead = await ReadChunkAsync(stream, buffer, chunkSize, cancellationToken);
            if (chunkRead == 0)
            {
                if (totalBytes is null)
                {
                    break;
                }

                // The content is shorter than its announced size.
                return UploadResult.Failure(UploadErrorKind.File);
            }

            bytesSent += chunkRead;
            progress.Report(new UploadProgress(bytesSent, totalBytes));
            if (isServerError && cycle > 2)
            {
                // No message: the upload control then shows its own localized failure text.
                return UploadResult.Failure(UploadErrorKind.Server);
            }

            ++cycle;
        }

        return UploadResult.Success();
    }

    private TimeSpan NextChunkDelay()
    {
        var min = (long)MinChunkDelay.TotalMilliseconds;
        var max = Math.Max(min + 1, (long)MaxChunkDelay.TotalMilliseconds);
        return TimeSpan.FromMilliseconds(Random.Shared.NextInt64(min, max));
    }

    private static long NextChunkSize(long? totalBytes)
    {
        if (totalBytes is not { } total)
        {
            return ChunkSizeOfUnknownLength;
        }

        var minChunk = Math.Max(1, total / 20);
        var maxChunk = Math.Max(minChunk + 1, total / 10 + 1);
        return Random.Shared.NextInt64(minChunk, maxChunk);
    }

    private static async Task<long> ReadChunkAsync(
        Stream stream,
        byte[] buffer,
        long chunkSize,
        CancellationToken cancellationToken)
    {
        var chunkRead = 0L;
        while (chunkRead < chunkSize)
        {
            var count = (int)Math.Min(buffer.Length, chunkSize - chunkRead);
            var read  = await stream.ReadAsync(buffer.AsMemory(0, count), cancellationToken);
            if (read == 0)
            {
                break;
            }

            chunkRead += read;
        }

        return chunkRead;
    }
}

/// <summary>
/// The content of a file held in memory, so that an example can upload a file without asking the user for one. The
/// application owns it; it holds no resource to release.
/// </summary>
public sealed class InMemoryUploadFileSource : IUploadFileSource
{
    private readonly byte[] _content;

    /// <summary>
    /// Creates a source that reads the given bytes. The array is not copied and must not change afterwards.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="content" /> is <see langword="null" />.
    /// </exception>
    public InMemoryUploadFileSource(byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);
        _content = content;
    }

    /// <summary>
    /// The size of the content in bytes.
    /// </summary>
    public long Length => _content.Length;

    /// <inheritdoc />
    public ValueTask<Stream> OpenReadAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<Stream>(new MemoryStream(_content, writable: false));
    }
}

/// <summary>
/// Admits only JPG and PNG images smaller than 2 MB. Other files stay in the list as rejected, with the reason.
/// </summary>
public sealed class UploadAvatarAdmissionPolicy : IUploadAdmissionPolicy
{
    private const long MaxImageSize = 2 * 1024 * 1024;

    // The policy runs off the UI thread, so it receives its messages already localized.
    private readonly string _fileTypeMessage;
    private readonly string _fileSizeMessage;

    /// <summary>
    /// Creates the policy with the messages to show on a rejected file.
    /// </summary>
    /// <param name="fileTypeMessage">
    /// Shown on a file that is not a JPG or PNG image.
    /// </param>
    /// <param name="fileSizeMessage">
    /// Shown on an image of 2 MB or more.
    /// </param>
    public UploadAvatarAdmissionPolicy(string fileTypeMessage, string fileSizeMessage)
    {
        _fileTypeMessage = fileTypeMessage;
        _fileSizeMessage = fileSizeMessage;
    }

    /// <inheritdoc />
    public ValueTask<UploadAdmissionDecision> EvaluateAsync(
        UploadAdmissionContext context,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(context.File.Name);
        var isAllowedFileType = extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                extension.Equals(".png", StringComparison.OrdinalIgnoreCase);
        if (!isAllowedFileType)
        {
            return ValueTask.FromResult(UploadAdmissionDecision.RejectInList(_fileTypeMessage));
        }

        if (context.File.Size is >= MaxImageSize)
        {
            return ValueTask.FromResult(UploadAdmissionDecision.RejectInList(_fileSizeMessage));
        }

        return ValueTask.FromResult(UploadAdmissionDecision.Accept());
    }
}

/// <summary>
/// Converters for the custom item template example.
/// </summary>
public static class UploadShowCaseConverters
{
    private static readonly string[] SizeUnits = ["B", "KB", "MB", "GB"];

    /// <summary>
    /// Formats a size in bytes for display, such as 128 KB; an unknown size becomes an empty text.
    /// </summary>
    public static readonly IValueConverter FileSize = new FuncValueConverter<long?, string>(FormatFileSize);

    /// <summary>
    /// Whether a file status is <see cref="UploadFileStatus.Uploading" />.
    /// </summary>
    public static readonly IValueConverter IsUploading =
        new FuncValueConverter<UploadFileStatus, bool>(status => status == UploadFileStatus.Uploading);

    /// <summary>
    /// The text to show under a file that did not upload: its error message, or a general one when the transport gave
    /// none. Takes the status and the error message of the file; other files get no text.
    /// </summary>
    public static readonly IMultiValueConverter FailureText = new FuncMultiValueConverter<object?, string?>(values =>
    {
        var list = values.ToList();
        if (list is not [UploadFileStatus status, var message] ||
            status is not (UploadFileStatus.Failed or UploadFileStatus.Cancelled or UploadFileStatus.Rejected))
        {
            return null;
        }

        return message as string is { Length: > 0 } text
            ? text
            : UploadShowCaseLanguage.Get(UploadShowCaseLangResourceKind.P2ErrorUpload, "Upload error!");
    });

    private static string FormatFileSize(long? size)
    {
        if (size is not { } bytes)
        {
            return string.Empty;
        }

        double value = bytes;
        var    unit  = 0;
        while (value >= 1024 && unit < SizeUnits.Length - 1)
        {
            value /= 1024;
            ++unit;
        }

        var format = unit == 0 ? "0" : "0.#";
        return $"{value.ToString(format, GalleryLocalization.GetFormattingCulture())} {SizeUnits[unit]}";
    }
}
