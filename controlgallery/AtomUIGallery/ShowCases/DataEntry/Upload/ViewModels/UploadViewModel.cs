using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Platform.Storage;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Upload;

public class UploadViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "Upload";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    public IUploadTransport UploadTransport { get; } = new UploadMockTransport();

    /// <summary>
    /// The transport of the examples that upload a file when they load. Its longer delays keep the file in the
    /// uploading state long enough to be seen.
    /// </summary>
    public IUploadTransport SlowUploadTransport { get; } = new UploadMockTransport
    {
        MinChunkDelay = TimeSpan.FromMilliseconds(1000),
        MaxChunkDelay = TimeSpan.FromMilliseconds(2000)
    };

    private IUploadAdmissionPolicy? _avatarAdmissionPolicy;

    /// <summary>
    /// The admission policy of the avatar example. The view replaces it when the language changes, because it carries
    /// localized messages.
    /// </summary>
    public IUploadAdmissionPolicy? AvatarAdmissionPolicy
    {
        get => _avatarAdmissionPolicy;
        set => this.RaiseAndSetIfChanged(ref _avatarAdmissionPolicy, value);
    }

    public IReadOnlyList<FilePickerFileType> PngFileTypes { get; } =
    [
        new FilePickerFileType("PNG")
        {
            Patterns = ["*.png"],
            MimeTypes = ["image/png"]
        }
    ];

    private IReadOnlyList<UploadFile>? _defaultFiles;

    public IReadOnlyList<UploadFile>? DefaultFiles
    {
        get => _defaultFiles;
        set => this.RaiseAndSetIfChanged(ref _defaultFiles, value);
    }

    private IReadOnlyList<UploadFile>? _semanticOwnerFiles;

    /// <summary>
    /// Gets or sets the restored files shown by the upload in the semantic part preview.
    /// </summary>
    public IReadOnlyList<UploadFile>? SemanticOwnerFiles
    {
        get => _semanticOwnerFiles;
        set => this.RaiseAndSetIfChanged(ref _semanticOwnerFiles, value);
    }

    private IReadOnlyList<UploadFile>? _semanticStyleFiles;

    /// <summary>
    /// Gets or sets the restored files shown by the upload of the semantic part styling example.
    /// </summary>
    public IReadOnlyList<UploadFile>? SemanticStyleFiles
    {
        get => _semanticStyleFiles;
        set => this.RaiseAndSetIfChanged(ref _semanticStyleFiles, value);
    }

    private IReadOnlyList<UploadFile>? _semanticStyleFramedFiles;

    /// <summary>
    /// Gets or sets the restored files shown by the framed upload of the semantic part styling example.
    /// </summary>
    public IReadOnlyList<UploadFile>? SemanticStyleFramedFiles
    {
        get => _semanticStyleFramedFiles;
        set => this.RaiseAndSetIfChanged(ref _semanticStyleFramedFiles, value);
    }

    private IReadOnlyList<UploadFile>? _picturesWallFiles;

    public IReadOnlyList<UploadFile>? PicturesWallFiles
    {
        get => _picturesWallFiles;
        set => this.RaiseAndSetIfChanged(ref _picturesWallFiles, value);
    }

    private IReadOnlyList<UploadFile>? _pictureCircleFiles;

    public IReadOnlyList<UploadFile>? PictureCircleFiles
    {
        get => _pictureCircleFiles;
        set => this.RaiseAndSetIfChanged(ref _pictureCircleFiles, value);
    }

    private IReadOnlyList<UploadFile>? _pictureListStyleFiles;

    public IReadOnlyList<UploadFile>? PictureListStyleFiles
    {
        get => _pictureListStyleFiles;
        set => this.RaiseAndSetIfChanged(ref _pictureListStyleFiles, value);
    }

    private IReadOnlyList<UploadFile>? _scrollableUploadFiles;

    public IReadOnlyList<UploadFile>? ScrollableUploadFiles
    {
        get => _scrollableUploadFiles;
        set => this.RaiseAndSetIfChanged(ref _scrollableUploadFiles, value);
    }

    public UploadViewModel(IScreen screen)
    {
        HostScreen = screen;
    }

}
