using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Skeleton;

/// <summary>
/// State shared by the skeleton examples on one Gallery page.
/// </summary>
public class SkeletonViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route identifier for the skeleton page.
    /// </summary>
    public static EntityKey ID = "Skeleton";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string UrlPathSegment { get; } = ID.ToString();

    private bool _isSkeletonShimmerEnabled;

    /// <summary>
    /// Enables the moving highlight on the standalone elements.
    /// </summary>
    public bool IsSkeletonShimmerEnabled
    {
        get => _isSkeletonShimmerEnabled;
        set => this.RaiseAndSetIfChanged(ref _isSkeletonShimmerEnabled, value);
    }

    private bool _isSkeletonBlock;

    /// <summary>
    /// Stretches the button and input examples to the available width.
    /// </summary>
    public bool IsSkeletonBlock
    {
        get => _isSkeletonBlock;
        set => this.RaiseAndSetIfChanged(ref _isSkeletonBlock, value);
    }

    private CustomizableSizeType _skeletonButtonAndInputSizeType = CustomizableSizeType.Middle;

    /// <summary>
    /// Size preset used by the button, input and avatar examples.
    /// </summary>
    public CustomizableSizeType SkeletonButtonAndInputSizeType
    {
        get => _skeletonButtonAndInputSizeType;
        set => this.RaiseAndSetIfChanged(ref _skeletonButtonAndInputSizeType, value);
    }

    private SkeletonButtonShape _skeletonButtonShape;

    /// <summary>
    /// Outline selected for both button placeholders.
    /// </summary>
    public SkeletonButtonShape SkeletonButtonShape
    {
        get => _skeletonButtonShape;
        set => this.RaiseAndSetIfChanged(ref _skeletonButtonShape, value);
    }

    private AvatarShape _skeletonAvatarShape = AvatarShape.Circle;

    /// <summary>
    /// Outline selected for the standalone avatar.
    /// </summary>
    public AvatarShape SkeletonAvatarShape
    {
        get => _skeletonAvatarShape;
        set => this.RaiseAndSetIfChanged(ref _skeletonAvatarShape, value);
    }

    private bool _skeletonLoading;

    /// <summary>
    /// Shows a placeholder while the simulated content request is pending.
    /// </summary>
    public bool SkeletonLoading
    {
        get => _skeletonLoading;
        set => this.RaiseAndSetIfChanged(ref _skeletonLoading, value);
    }

    /// <summary>
    /// Creates the examples for the screen hosting the Gallery route.
    /// </summary>
    public SkeletonViewModel(IScreen screen)
    {
        HostScreen = screen;
    }
}
