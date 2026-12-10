using System.Windows.Input;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The pseudo-classes of <see cref="UploadThumbnail" />: <c>:image</c> while the file is an image, and
/// <c>:has-source</c> while the thumbnail has an image source to load.
/// </summary>
internal static class UploadThumbnailPseudoClass
{
    internal const string Image = ":image";
    internal const string HasSource = ":has-source";
}

/// <summary>
/// The thumbnail of a file in an upload list. It shows the image at <see cref="Source" /> when the file is an image and
/// has a source, and a file icon otherwise: a picture icon for an image, a document icon for any other file. A source
/// that fails to load shows the picture icon. A left click runs <see cref="Command" /> with
/// <see cref="CommandParameter" /> when the command can execute; the control does not track the command otherwise.
/// </summary>
[PseudoClasses(UploadThumbnailPseudoClass.Image, UploadThumbnailPseudoClass.HasSource)]
internal sealed class UploadThumbnail : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Source" /> property.
    /// </summary>
    public static readonly StyledProperty<Uri?> SourceProperty =
        AvaloniaProperty.Register<UploadThumbnail, Uri?>(nameof(Source));

    /// <summary>
    /// Identifies the <see cref="IsImage" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsImageProperty =
        AvaloniaProperty.Register<UploadThumbnail, bool>(nameof(IsImage));

    /// <summary>
    /// Identifies the <see cref="IconSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<UploadThumbnail, double>(nameof(IconSize), double.NaN);

    /// <summary>
    /// Identifies the <see cref="IconBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> IconBrushProperty =
        AvaloniaProperty.Register<UploadThumbnail, IBrush?>(nameof(IconBrush));

    /// <summary>
    /// Identifies the <see cref="ImageSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ImageSizeProperty =
        AvaloniaProperty.Register<UploadThumbnail, double>(nameof(ImageSize), double.NaN);

    /// <summary>
    /// Identifies the <see cref="Command" /> property.
    /// </summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<UploadThumbnail, ICommand?>(nameof(Command));

    /// <summary>
    /// Identifies the <see cref="CommandParameter" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<UploadThumbnail, object?>(nameof(CommandParameter));

    /// <summary>
    /// Gets or sets the address of the image to show. It is used only while <see cref="IsImage" /> is
    /// <see langword="true" />.
    /// </summary>
    public Uri? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the file is an image. It picks the icon and allows <see cref="Source" /> to be shown.
    /// </summary>
    public bool IsImage
    {
        get => GetValue(IsImageProperty);
        set => SetValue(IsImageProperty, value);
    }

    /// <summary>
    /// Gets or sets the width and height of the file icon.
    /// </summary>
    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush of the file icon.
    /// </summary>
    public IBrush? IconBrush
    {
        get => GetValue(IconBrushProperty);
        set => SetValue(IconBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the width and height of the box the image is fitted into, keeping its aspect ratio.
    /// </summary>
    public double ImageSize
    {
        get => GetValue(ImageSizeProperty);
        set => SetValue(ImageSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the command that a left click runs.
    /// </summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the parameter passed to <see cref="Command" />.
    /// </summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    #endregion

    #region 内部属性定义

    /// <summary>
    /// Identifies the <see cref="EffectiveSource" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadThumbnail, ImageSource?> EffectiveSourceProperty =
        AvaloniaProperty.RegisterDirect<UploadThumbnail, ImageSource?>(
            nameof(EffectiveSource),
            o => o.EffectiveSource);

    private ImageSource? _effectiveSource;

    /// <summary>
    /// Gets the image source the template loads: <see cref="Source" /> converted to an <see cref="ImageSource" />
    /// while <see cref="IsImage" /> is <see langword="true" />, otherwise <see langword="null" />.
    /// </summary>
    internal ImageSource? EffectiveSource
    {
        get => _effectiveSource;
        private set => SetAndRaise(EffectiveSourceProperty, ref _effectiveSource, value);
    }

    #endregion

    private bool _isLeftPressed;

    /// <summary>
    /// Converts the address of an upload file into an image source, or returns <see langword="null" /> when the
    /// address is missing, not absolute or not a supported image source. A relative address is never read as a local
    /// path, and a malformed one never throws; the thumbnail then shows its icon.
    /// </summary>
    internal static ImageSource? ToImageSource(Uri? uri)
    {
        if (uri is not { IsAbsoluteUri: true })
        {
            return null;
        }

        try
        {
            return ImageSource.TryParse(uri.AbsoluteUri, out var source) ? source : null;
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException or
                                              NotSupportedException or PathTooLongException or
                                              InvalidOperationException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SourceProperty || change.Property == IsImageProperty)
        {
            EffectiveSource = IsImage ? ToImageSource(Source) : null;
            PseudoClasses.Set(UploadThumbnailPseudoClass.Image, IsImage);
            PseudoClasses.Set(UploadThumbnailPseudoClass.HasSource, EffectiveSource is not null);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && Command?.CanExecute(CommandParameter) == true)
        {
            _isLeftPressed = true;
            e.Handled      = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        var wasPressed = _isLeftPressed;
        _isLeftPressed = false;
        if (!wasPressed || e.InitialPressMouseButton != MouseButton.Left ||
            !new Rect(Bounds.Size).Contains(e.GetPosition(this)))
        {
            return;
        }

        var (command, parameter) = (Command, CommandParameter);
        if (command?.CanExecute(parameter) == true)
        {
            command.Execute(parameter);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        _isLeftPressed = false;
        base.OnPointerCaptureLost(e);
    }
}
