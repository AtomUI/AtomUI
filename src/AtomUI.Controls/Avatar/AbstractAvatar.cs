using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

internal enum AvatarContentType
{
    Icon,
    Image,
    Text
}

/// <summary>
/// Base class of the avatar, which shows an image, a text or an icon in a circular or square frame. The loaded
/// image is shown when there is one, else <see cref="Text" />, else <see cref="Icon" />.
/// </summary>
/// <remarks>
/// The image is loaded asynchronously. A load starts when a <see cref="Source" /> is set and the avatar is
/// attached to a visual tree and arranged. It starts again when <see cref="Source" />,
/// <see cref="FallbackSource" /> or <see cref="RequestOptions" /> changes, when the decode size changes, and
/// when the avatar is attached again. <see cref="LoadState" /> reports the load, and the pseudo-classes
/// <c>:loading</c>, <c>:loaded</c>, <c>:failed</c> and <c>:fallback</c> follow that state; <c>:fallback</c> is
/// set in the loaded state when the shown image came from <see cref="FallbackSource" />. The default theme
/// targets <see cref="Avatar" />, so another subclass needs its own theme.
/// </remarks>
[PseudoClasses(":loading", ":loaded", ":failed", ":fallback")]
[TemplatePart("PART_TextPresenter", typeof(TextBlock))]
public abstract class AbstractAvatar : TemplatedControl, IMotionAwareControl, ICustomizableSizeTypeAware,
                                       IImageLoadControl, IImageLoadControllerHost
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Gap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GapProperty =
        AvaloniaProperty.Register<AbstractAvatar, double>(nameof(Gap), 4.0,
            validate: static gap => double.IsFinite(gap) && gap >= 0);

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<AbstractAvatar, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="Source" /> property.
    /// </summary>
    public static readonly StyledProperty<ImageSource?> SourceProperty =
        AvaloniaProperty.Register<AbstractAvatar, ImageSource?>(nameof(Source));

    /// <summary>
    /// Identifies the <see cref="FallbackSource" /> property.
    /// </summary>
    public static readonly StyledProperty<ImageSource?> FallbackSourceProperty =
        AvaloniaProperty.Register<AbstractAvatar, ImageSource?>(nameof(FallbackSource));

    /// <summary>
    /// Identifies the <see cref="RequestOptions" /> property.
    /// </summary>
    public static readonly StyledProperty<ImageRequestOptions?> RequestOptionsProperty =
        AvaloniaProperty.Register<AbstractAvatar, ImageRequestOptions?>(nameof(RequestOptions));

    /// <summary>
    /// Identifies the <see cref="Text" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<AbstractAvatar, string?>(nameof(Text));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractAvatar>();

    /// <summary>
    /// Identifies the <see cref="Size" /> property.
    /// </summary>
    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<AbstractAvatar, double>(nameof(Size), double.NaN,
            validate: static size => double.IsNaN(size) || (double.IsFinite(size) && size >= 0));

    /// <summary>
    /// Identifies the <see cref="IconSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<AbstractAvatar, double>(nameof(IconSize), double.NaN,
            validate: static size => double.IsNaN(size) || (double.IsFinite(size) && size >= 0));

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public static readonly StyledProperty<AvatarShape> ShapeProperty =
        AvaloniaProperty.Register<AbstractAvatar, AvatarShape>(nameof(Shape), AvatarShape.Circle);

    /// <summary>
    /// Identifies the <see cref="Stretch" /> property.
    /// </summary>
    public static readonly StyledProperty<Stretch> StretchProperty =
        AvaloniaProperty.Register<AbstractAvatar, Stretch>(nameof(Stretch), Stretch.Uniform);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractAvatar>();

    /// <summary>
    /// Identifies the <see cref="LoadState" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAvatar, ImageLoadState> LoadStateProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, ImageLoadState>(nameof(LoadState), control => control.LoadState);

    /// <summary>
    /// Identifies the <see cref="LoadError" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAvatar, ImageLoadError?> LoadErrorProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, ImageLoadError?>(nameof(LoadError), control => control.LoadError);

    /// <summary>
    /// Identifies the <see cref="LoadProgress" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAvatar, ImageLoadProgress?> LoadProgressProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, ImageLoadProgress?>(nameof(LoadProgress), control => control.LoadProgress);

    /// <summary>
    /// Identifies the <see cref="IsImageLoading" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAvatar, bool> IsImageLoadingProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsImageLoading), control => control.IsImageLoading);

    /// <summary>
    /// Identifies the <see cref="IsImageLoaded" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAvatar, bool> IsImageLoadedProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsImageLoaded), control => control.IsImageLoaded);

    /// <summary>
    /// Identifies the <see cref="IsImageLoadFailed" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractAvatar, bool> IsImageLoadFailedProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsImageLoadFailed), control => control.IsImageLoadFailed);

    /// <summary>
    /// Space, in DIPs, between the left and right edges of the avatar and the area that <see cref="Text" /> is
    /// laid out in. Text that does not fit is scaled down. The icon and the image are not affected. The default
    /// is 4.
    /// </summary>
    public double Gap
    {
        get => GetValue(GapProperty);
        set => SetValue(GapProperty, value);
    }

    /// <summary>
    /// The icon shown in the center of the avatar while no image is loaded and <see cref="Text" /> is <see
    /// langword="null" />. It is drawn with the <see cref="TemplatedControl.Foreground" /> brush. Its size is half of
    /// <see cref="Size" /> while an explicit edge is set, and otherwise follows <see cref="SizeType" />.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// The image that fills the avatar once it has loaded. Until then, and when the load fails without a fallback,
    /// the avatar shows <see cref="Text" /> or <see cref="Icon" /> instead. <see langword="null" /> removes the
    /// image and loads nothing.
    /// </summary>
    /// <remarks>
    /// Setting another source hides the image that is shown and loads the new one.
    /// </remarks>
    public ImageSource? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>
    /// The image that is loaded and shown when loading <see cref="Source" /> fails. It is not loaded while
    /// <see cref="Source" /> is <see langword="null" />. It is loaded like the main image, with the same
    /// <see cref="RequestOptions" /> and decode size.
    /// </summary>
    /// <remarks>
    /// A shown fallback raises <see cref="ImageOpened" /> with <see cref="ImageOpenedEventArgs.IsFallback" /> set
    /// and leaves <see cref="IsImageLoadFailed" /> <see langword="false" />.
    /// </remarks>
    public ImageSource? FallbackSource
    {
        get => GetValue(FallbackSourceProperty);
        set => SetValue(FallbackSourceProperty, value);
    }

    /// <summary>
    /// The <see cref="ImageRequestOptions" /> of the loads of <see cref="Source" /> and
    /// <see cref="FallbackSource" />: their cache and network options. <see langword="null" /> lets the loader use
    /// the defaults of <see cref="ImageRequestOptions" />.
    /// </summary>
    public ImageRequestOptions? RequestOptions
    {
        get => GetValue(RequestOptionsProperty);
        set => SetValue(RequestOptionsProperty, value);
    }

    /// <summary>
    /// The text shown inside the avatar while no image is loaded. It is scaled down when it does not fit into the
    /// area that <see cref="Gap" /> leaves. <see langword="null" /> shows the <see cref="Icon" /> instead. It is the
    /// content property, so text written between the start and the end tag of the avatar in XAML also sets it.
    /// </summary>
    [Content]
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// The size preset of the avatar. <see cref="CustomizableSizeType.Large" />,
    /// <see cref="CustomizableSizeType.Middle" /> and <see cref="CustomizableSizeType.Small" /> make the theme set
    /// the width, the height, the icon size and, for the square shape, the corner radius.
    /// <see cref="CustomizableSizeType.Custom" /> leaves sizing to the application, with a regular frame by default.
    /// An explicit <see cref="Size" /> takes precedence without changing this property.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Edge length in DIPs. A finite nonnegative value overrides the preset and sizes the icon to half the edge.
    /// Clearing it or setting <c>NaN</c> restores the current preset, including changes made while overridden.
    /// </summary>
    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon size in device-independent units. The default, <see cref="double.NaN" />,
    /// uses half the explicit <see cref="Size" /> or the theme icon size for <see cref="SizeType" />.
    /// This setting leaves the avatar dimensions and text size unchanged.
    /// </summary>
    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    /// <summary>
    /// Whether the avatar is a circle or a square. A circle gets a corner radius of half its width. A square gets
    /// the corner radius that the theme's border radius token of its size type gives. The default is a circle.
    /// </summary>
    public AvatarShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>
    /// How the loaded image is scaled into the avatar. <c>Stretch.Fill</c> and
    /// <c>Stretch.UniformToFill</c> also make the image decode large enough to cover the avatar; the other
    /// values make it decode to fit inside. The default is <c>Stretch.Uniform</c>.
    /// </summary>
    public Stretch Stretch
    {
        get => GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    /// <summary>
    /// Whether the avatar takes part in motion. The default theme sets the value from the <c>EnableMotion</c>
    /// token, and <c>AvatarGroup</c> passes its own value down to its avatars. No transition of the default
    /// template depends on it.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private ImageLoadState _loadState;

    /// <summary>
    /// The state of the current image load. It is <see cref="ImageLoadState.Loaded" /> also while the fallback
    /// image is shown.
    /// </summary>
    public ImageLoadState LoadState => _loadState;

    private ImageLoadError? _loadError;

    /// <summary>
    /// Why the image load failed. It is <see langword="null" /> unless <see cref="LoadState" /> is
    /// <see cref="ImageLoadState.Failed" />. When the main image and the fallback both failed, it describes the
    /// fallback.
    /// </summary>
    public ImageLoadError? LoadError => _loadError;

    private ImageLoadProgress? _loadProgress;

    /// <summary>
    /// How far the running image load has advanced. It is <see langword="null" /> unless <see cref="LoadState" />
    /// is <see cref="ImageLoadState.Loading" />.
    /// </summary>
    public ImageLoadProgress? LoadProgress => _loadProgress;

    private bool _isImageLoading;

    /// <summary>
    /// <see langword="true" /> while an image load is running.
    /// </summary>
    public bool IsImageLoading => _isImageLoading;

    private bool _isImageLoaded;

    /// <summary>
    /// <see langword="true" /> when an image load has ended with an image, which includes the fallback image. It is
    /// <see langword="false" /> again while a new load runs, even when the image of the previous load is still
    /// shown.
    /// </summary>
    /// <remarks>
    /// The inherited <see cref="Control.IsLoaded" /> reports the visual lifecycle independently.
    /// </remarks>
    public bool IsImageLoaded => _isImageLoaded;

    private bool _isImageLoadFailed;

    /// <summary>
    /// <see langword="true" /> when the image load ended with an error and no image is shown. It is
    /// <see langword="false" /> while the fallback image is shown.
    /// </summary>
    public bool IsImageLoadFailed => _isImageLoadFailed;

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised on the UI thread after a loaded image has become the shown image and <see cref="LoadState" /> has
    /// been set to loaded, so the handler sees the final state. This includes the fallback image;
    /// <see cref="ImageOpenedEventArgs.IsFallback" /> tells which image was shown.
    /// </summary>
    public event EventHandler<ImageOpenedEventArgs>? ImageOpened;

    /// <summary>
    /// Raised on the UI thread after a load ended with an error and no image is shown. <see cref="LoadState" />
    /// is <see cref="ImageLoadState.Failed" /> and <see cref="LoadError" /> is set when the handler runs. When the
    /// main image and the fallback both failed, the event reports the fallback.
    /// </summary>
    public event EventHandler<ImageFailedEventArgs>? ImageFailed;

    #endregion

    #region 内部属性定义

    /// <summary>
    /// The fill the theme gives the avatar. The theme projects this same brush onto <c>Background</c>, so the label is
    /// fitted only when the application replaces <c>Background</c> with a fill of its own.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ThemeBackgroundProperty =
        AvaloniaProperty.Register<AbstractAvatar, IBrush?>(nameof(ThemeBackground));

    internal static readonly StyledProperty<double> EffectiveIconSizeProperty =
        AvaloniaProperty.Register<AbstractAvatar, double>(nameof(EffectiveIconSize));

    internal static readonly DirectProperty<AbstractAvatar, bool> IsCustomIconSizeProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsCustomIconSize), control => control.IsCustomIconSize);

    internal bool IsCustomIconSize => !double.IsNaN(IconSize);

    internal static readonly DirectProperty<AbstractAvatar, bool> IsCustomSizeProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, bool>(nameof(IsCustomSize), control => control.IsCustomSize);

    internal static readonly DirectProperty<AbstractAvatar, Thickness> TextPaddingProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, Thickness>(nameof(TextPadding), control => control.TextPadding);

    internal static readonly DirectProperty<AbstractAvatar, AvatarContentType> ContentTypeProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, AvatarContentType>(
            nameof(ContentType),
            control => control.ContentType);

    internal static readonly DirectProperty<AbstractAvatar, IImage?> LoadedImageProperty =
        AvaloniaProperty.RegisterDirect<AbstractAvatar, IImage?>(nameof(LoadedImage), control => control.LoadedImage);

    internal IBrush? ThemeBackground
    {
        get => GetValue(ThemeBackgroundProperty);
        set => SetValue(ThemeBackgroundProperty, value);
    }

    internal double EffectiveIconSize
    {
        get => GetValue(EffectiveIconSizeProperty);
        set => SetValue(EffectiveIconSizeProperty, value);
    }

    internal bool IsCustomSize => !double.IsNaN(Size);

    internal Thickness TextPadding => new(Gap, 0);

    private AvatarContentType _contentType;

    internal AvatarContentType ContentType => _contentType;

    private IImage? _loadedImage;

    internal IImage? LoadedImage => _loadedImage;

    #endregion

    private ImageLoadController? _controller;
    private bool _isAttached;

    /// <summary>
    /// Refreshes the current source without changing the bound request options. The previous image stays visible
    /// until the request ends. Detached avatars and avatars without a source have nothing to refresh.
    /// </summary>
    public void Reload() => _controller?.Reload();

    /// <summary>
    /// Updates content, layout inputs and the current request. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SizeProperty)
        {
            var wasCustom = !double.IsNaN(change.GetOldValue<double>());
            if (wasCustom != IsCustomSize)
            {
                RaisePropertyChanged(IsCustomSizeProperty, wasCustom, IsCustomSize);
            }
        }
        else if (change.Property == IconSizeProperty)
        {
            var wasCustom = !double.IsNaN(change.GetOldValue<double>());
            if (wasCustom != IsCustomIconSize)
            {
                RaisePropertyChanged(IsCustomIconSizeProperty, wasCustom, IsCustomIconSize);
            }
        }
        else if (change.Property == GapProperty)
        {
            RaisePropertyChanged(TextPaddingProperty, new Thickness(change.GetOldValue<double>(), 0), TextPadding);
        }
        else if (change.Property == TextProperty)
        {
            UpdateContentType();
        }
        else if (change.Property == SourceProperty && _isAttached)
        {
            if (Source is null)
            {
                DetachImage();
            }
            else if (_controller is null)
            {
                AttachImage();
            }
            else
            {
                _controller.SourceConfigurationChanged();
            }
        }
        else if (change.Property == FallbackSourceProperty || change.Property == RequestOptionsProperty)
        {
            _controller?.SourceConfigurationChanged();
        }
        else if (change.Property == StretchProperty)
        {
            _controller?.RefreshSize();
        }
    }

    /// <summary>
    /// Reports the arranged size in physical pixels to the image loader. Overrides must call the base implementation.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arranged = base.ArrangeOverride(finalSize);
        _controller?.RefreshSize(GetDecodePixelSize(arranged));
        return arranged;
    }

    /// <summary>
    /// Starts loading if a source is set. Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        if (Source is not null)
        {
            AttachImage();
        }
    }

    /// <summary>
    /// Releases the image lease and scaling subscription. Overrides must call the base implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        DetachImage();
        base.OnDetachedFromVisualTree(e);
    }

    #region 实现 IImageLoadControllerHost 接口

    Visual IImageLoadControllerHost.Visual => this;

    ImageRequestPriority IImageLoadControllerHost.Priority => ImageRequestPriority.Normal;

    bool IImageLoadControllerHost.IsImageLoadAttached => _isAttached;

    (int Width, int Height)? IImageLoadControllerHost.GetDecodePixelSize()
    {
        return GetDecodePixelSize(Bounds.Size);
    }

    bool IImageLoadControllerHost.DecodeToCover => Stretch is Stretch.Fill or Stretch.UniformToFill;

    ImageLoadError? IImageLoadControllerHost.GetConfigurationError() => null;

    void IImageLoadControllerHost.SetLoadedImage(IImage? image)
    {
        SetAndRaise(LoadedImageProperty, ref _loadedImage, image);
        UpdateContentType();
    }

    void IImageLoadControllerHost.SetLoadState(
        ImageLoadState state,
        ImageLoadError? error,
        ImageLoadProgress? progress,
        bool isFallback)
    {
        SetAndRaise(LoadStateProperty, ref _loadState, state);
        SetAndRaise(LoadErrorProperty, ref _loadError, error);
        SetAndRaise(LoadProgressProperty, ref _loadProgress, progress);
        SetAndRaise(IsImageLoadingProperty, ref _isImageLoading, state == ImageLoadState.Loading);
        SetAndRaise(IsImageLoadedProperty, ref _isImageLoaded, state == ImageLoadState.Loaded);
        SetAndRaise(IsImageLoadFailedProperty, ref _isImageLoadFailed, state == ImageLoadState.Failed);
        PseudoClasses.Set(":loading", state == ImageLoadState.Loading);
        PseudoClasses.Set(":loaded", state == ImageLoadState.Loaded);
        PseudoClasses.Set(":failed", state == ImageLoadState.Failed);
        PseudoClasses.Set(":fallback", state == ImageLoadState.Loaded && isFallback);
    }

    void IImageLoadControllerHost.RaiseImageOpened(ImageOpenedEventArgs eventArgs) =>
        ImageLoadEventDispatcher.Dispatch(ImageOpened, this, eventArgs);

    void IImageLoadControllerHost.RaiseImageFailed(ImageFailedEventArgs eventArgs) =>
        ImageLoadEventDispatcher.Dispatch(ImageFailed, this, eventArgs);

    #endregion

    private void AttachImage()
    {
        // A controller subscribes to the window scale. Text and icon avatars need no window subscription.
        _controller = new ImageLoadController(this);
        _controller.Attach();
    }

    private void DetachImage()
    {
        var controller = _controller;
        _controller = null;
        controller?.Detach();
    }

    private void UpdateContentType()
    {
        var content = LoadedImage is not null
            ? AvatarContentType.Image
            : Text is not null
                ? AvatarContentType.Text
                : AvatarContentType.Icon;
        SetAndRaise(ContentTypeProperty, ref _contentType, content);
    }

    private (int Width, int Height)? GetDecodePixelSize(Size arrangedSize)
    {
        var scaling = this.GetPresentationSource()?.RenderScaling ?? 1;
        var width = Quantize(arrangedSize.Width * scaling);
        var height = Quantize(arrangedSize.Height * scaling);
        return width == 0 && height == 0 ? null : (width, height);
    }

    private static int Quantize(double value)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            return 0;
        }
        return checked((int)(Math.Ceiling(value / 16) * 16));
    }
}
