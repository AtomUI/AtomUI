using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;
using SkiaSharp.QrCode;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class for controls that render <see cref="Value" /> as a QR code image.
/// </summary>
[TemplatePart("PART_RefreshButton", typeof(Button))]
public abstract class AbstractQRCode : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<AbstractQRCode, string?>(nameof(Value));

    /// <summary>
    /// Identifies the <see cref="IsBordered" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBorderedProperty =
        AvaloniaProperty.Register<AbstractQRCode, bool>(nameof(IsBordered), true);

    /// <summary>
    /// Identifies the <see cref="CodeBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> CodeBrushProperty =
        AvaloniaProperty.Register<AbstractQRCode, IBrush?>(nameof(CodeBrush));

    /// <summary>
    /// Identifies the <see cref="EccLevel" /> property.
    /// </summary>
    public static readonly StyledProperty<QRCodeEccLevel> EccLevelProperty =
        AvaloniaProperty.Register<AbstractQRCode, QRCodeEccLevel>(nameof(EccLevel), QRCodeEccLevel.M,
            validate: static level => level is >= QRCodeEccLevel.L and <= QRCodeEccLevel.H);

    /// <summary>
    /// Identifies the <see cref="QuietZone" /> property.
    /// </summary>
    public static readonly StyledProperty<int> QuietZoneProperty =
        AvaloniaProperty.Register<AbstractQRCode, int>(nameof(QuietZone),
            coerce: static (_, value) => Math.Max(0, value));

    /// <summary>
    /// Identifies the <see cref="Size" /> property.
    /// </summary>
    public static readonly StyledProperty<int> SizeProperty =
        AvaloniaProperty.Register<AbstractQRCode, int>(nameof(Size), 160, coerce: static (_, value) => Math.Max(1, value));

    /// <summary>
    /// Identifies the <see cref="IconSize" /> property.
    /// </summary>
    public static readonly StyledProperty<int?> IconSizeProperty =
        AvaloniaProperty.Register<AbstractQRCode, int?>(nameof(IconSize));

    /// <summary>
    /// Identifies the read-only <see cref="EffectiveIconSize" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractQRCode, int> EffectiveIconSizeProperty =
        AvaloniaProperty.RegisterDirect<AbstractQRCode, int>(nameof(EffectiveIconSize), owner => owner.EffectiveIconSize);

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<IImage?> IconProperty =
        AvaloniaProperty.Register<AbstractQRCode, IImage?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="IconBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> IconBackgroundProperty =
        AvaloniaProperty.Register<AbstractQRCode, IBrush?>(nameof(IconBackground));

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<QRCodeStatus> StatusProperty =
        AvaloniaProperty.Register<AbstractQRCode, QRCodeStatus>(nameof(Status),
            validate: static status => status is >= QRCodeStatus.Active and <= QRCodeStatus.Scanned);

    /// <summary>
    /// Identifies the <see cref="LoadingContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> LoadingContentProperty =
        AvaloniaProperty.Register<AbstractQRCode, object?>(nameof(LoadingContent));

    /// <summary>
    /// Identifies the <see cref="LoadingContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LoadingContentTemplateProperty =
        AvaloniaProperty.Register<AbstractQRCode, IDataTemplate?>(nameof(LoadingContentTemplate));

    /// <summary>
    /// Identifies the <see cref="ExpiredContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ExpiredContentProperty =
        AvaloniaProperty.Register<AbstractQRCode, object?>(nameof(ExpiredContent));

    /// <summary>
    /// Identifies the <see cref="ExpiredContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ExpiredContentTemplateProperty =
        AvaloniaProperty.Register<AbstractQRCode, IDataTemplate?>(nameof(ExpiredContentTemplate));

    /// <summary>
    /// Identifies the <see cref="ScannedContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ScannedContentProperty =
        AvaloniaProperty.Register<AbstractQRCode, object?>(nameof(ScannedContent));

    /// <summary>
    /// Identifies the <see cref="ScannedContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ScannedContentTemplateProperty =
        AvaloniaProperty.Register<AbstractQRCode, IDataTemplate?>(nameof(ScannedContentTemplate));

    /// <summary>
    /// Text to encode verbatim. An empty string, <see langword="null" /> or text exceeding the selected
    /// error correction level's capacity clears the code and icon. The frame and status remain in place.
    /// </summary>
    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// When <see langword="true" /> (the default), applies the theme's border, padding and corner radius.
    /// The borderless theme uses a transparent border, square corners and no padding.
    /// </summary>
    public bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    /// <summary>
    /// Paints the QR modules independently of the status text. The default comes from the QR code text token.
    /// An explicit <see langword="null" /> uses the same QR code text token.
    /// </summary>
    public IBrush? CodeBrush
    {
        get => GetValue(CodeBrushProperty);
        set => SetValue(CodeBrushProperty, value);
    }

    /// <summary>
    /// The error-correction level used to encode <see cref="Value" />. Higher levels keep the code readable when more
    /// of it is damaged, at the cost of more modules for the same text. Changing it regenerates the code.
    /// </summary>
    public QRCodeEccLevel EccLevel
    {
        get => GetValue(EccLevelProperty);
        set => SetValue(EccLevelProperty, value);
    }

    /// <summary>
    /// Number of blank modules along each side of the code. Defaults to zero. Negative values become zero.
    /// </summary>
    public int QuietZone
    {
        get => GetValue(QuietZoneProperty);
        set => SetValue(QuietZoneProperty, value);
    }

    /// <summary>
    /// Side of the square frame in device-independent units, including border and padding. Defaults to 160.
    /// Values below one are coerced to one.
    /// </summary>
    public int Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Requested icon side in the coordinate system of <see cref="Size" />. The default,
    /// <see langword="null" />, uses one quarter of the frame side. Zero or a negative value
    /// hides the icon without cutting a hole in the code.
    /// </summary>
    public int? IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    /// <summary>
    /// Icon side before the viewbox scales the code, limited to one third of the frame side.
    /// The layout value is available even when the image or the code is absent.
    /// </summary>
    public int EffectiveIconSize => _effectiveIconSize;

    /// <summary>
    /// Image centered in the matching cutout of the code. The image and code scale together inside the padding.
    /// A <see langword="null" /> image leaves the full code visible. The caller retains ownership of the image.
    /// </summary>
    public IImage? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Background of the center icon. The default is transparent so the frame background shows through.
    /// </summary>
    public IBrush? IconBackground
    {
        get => GetValue(IconBackgroundProperty);
        set => SetValue(IconBackgroundProperty, value);
    }

    /// <summary>
    /// The status presented over the code. <see cref="QRCodeStatus.Active" /> shows the code alone.
    /// <see cref="QRCodeStatus.Loading" />, <see cref="QRCodeStatus.Expired" /> and
    /// <see cref="QRCodeStatus.Scanned" /> cover the code with a mask and show the content set for that status, or the
    /// theme default when none is set.
    /// </summary>
    public QRCodeStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// The content shown over the code while <see cref="Status" /> is <see cref="QRCodeStatus.Loading" />.
    /// When it is <see langword="null" />, the theme shows its default spinner instead.
    /// </summary>
    [DependsOn(nameof(LoadingContentTemplate))]
    public object? LoadingContent
    {
        get => GetValue(LoadingContentProperty);
        set => SetValue(LoadingContentProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="LoadingContent" />. It applies only when that content is set.
    /// </summary>
    public IDataTemplate? LoadingContentTemplate
    {
        get => GetValue(LoadingContentTemplateProperty);
        set => SetValue(LoadingContentTemplateProperty, value);
    }

    /// <summary>
    /// The content shown over the code while <see cref="Status" /> is <see cref="QRCodeStatus.Expired" />.
    /// When it is <see langword="null" />, the theme shows its default text and refresh button instead. Setting it
    /// replaces that button, which is the only trigger of <see cref="RefreshRequested" />.
    /// </summary>
    [DependsOn(nameof(ExpiredContentTemplate))]
    public object? ExpiredContent
    {
        get => GetValue(ExpiredContentProperty);
        set => SetValue(ExpiredContentProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="ExpiredContent" />. It applies only when that content is set.
    /// </summary>
    public IDataTemplate? ExpiredContentTemplate
    {
        get => GetValue(ExpiredContentTemplateProperty);
        set => SetValue(ExpiredContentTemplateProperty, value);
    }

    /// <summary>
    /// The content shown over the code while <see cref="Status" /> is <see cref="QRCodeStatus.Scanned" />.
    /// When it is <see langword="null" />, the theme shows its default text instead.
    /// </summary>
    [DependsOn(nameof(ScannedContentTemplate))]
    public object? ScannedContent
    {
        get => GetValue(ScannedContentProperty);
        set => SetValue(ScannedContentProperty, value);
    }

    /// <summary>
    /// The template used to present <see cref="ScannedContent" />. It applies only when that content is set.
    /// </summary>
    public IDataTemplate? ScannedContentTemplate
    {
        get => GetValue(ScannedContentTemplateProperty);
        set => SetValue(ScannedContentTemplateProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the refresh button is clicked. The theme shows that button only in its default presentation of
    /// <see cref="QRCodeStatus.Expired" />, so the event occurs only while <see cref="Status" /> has that value and
    /// <see cref="ExpiredContent" /> is <see langword="null" />. The handler is
    /// expected to provide a fresh <see cref="Value" />.
    /// </summary>
    public event EventHandler? RefreshRequested;

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<AbstractQRCode, Thickness> QuietZoneMarginProperty =
        AvaloniaProperty.RegisterDirect<AbstractQRCode, Thickness>(nameof(QuietZoneMargin), owner => owner.QuietZoneMargin);

    internal static readonly DirectProperty<AbstractQRCode, Geometry?> ModuleGeometryProperty =
        AvaloniaProperty.RegisterDirect<AbstractQRCode, Geometry?>(nameof(ModuleGeometry), owner => owner.ModuleGeometry);

    internal static readonly DirectProperty<AbstractQRCode, Geometry?> IconClipProperty =
        AvaloniaProperty.RegisterDirect<AbstractQRCode, Geometry?>(nameof(IconClip), owner => owner.IconClip);

    internal static readonly DirectProperty<AbstractQRCode, object?> StatusContentProperty =
        AvaloniaProperty.RegisterDirect<AbstractQRCode, object?>(nameof(StatusContent), owner => owner.StatusContent);

    internal static readonly DirectProperty<AbstractQRCode, IDataTemplate?> StatusContentTemplateProperty =
        AvaloniaProperty.RegisterDirect<AbstractQRCode, IDataTemplate?>(
            nameof(StatusContentTemplate), owner => owner.StatusContentTemplate);

    private int _effectiveIconSize = 40;
    private int _moduleCount;
    private Thickness _quietZoneMargin;
    internal Thickness QuietZoneMargin => _quietZoneMargin;

    private Geometry? _moduleGeometry;
    internal Geometry? ModuleGeometry => _moduleGeometry;

    private Geometry? _iconClip;
    internal Geometry? IconClip => _iconClip;

    private object? _statusContent;
    internal object? StatusContent => _statusContent;

    private IDataTemplate? _statusContentTemplate;
    internal IDataTemplate? StatusContentTemplate => _statusContentTemplate;

    #endregion

    static AbstractQRCode()
    {
        Button.ClickEvent.AddClassHandler<AbstractQRCode>(static (owner, args) =>
        {
            if (args.Source is Button { Name: "PART_RefreshButton", IsEffectivelyVisible: true, IsEffectivelyEnabled: true } button &&
                button.TemplatedParent == owner && owner.IsAttachedToVisualTree() &&
                owner.Status == QRCodeStatus.Expired && owner.ExpiredContent is null)
            {
                owner.RefreshRequested?.Invoke(owner, EventArgs.Empty);
            }
        });
    }

    /// <summary>
    /// Encodes the latest inputs on first attachment or after an off-tree edit. Overrides must call base.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (ModuleGeometry is null)
        {
            UpdateModules();
        }
    }

    /// <summary>
    /// Invalidates the encoded modules only when their data changes. Overrides must call base to keep
    /// the icon and its cutout aligned when the frame is resized.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == QuietZoneProperty || change.Property == SizeProperty)
        {
            UpdateQuietZoneMargin();
        }
        if (change.Property == ValueProperty || change.Property == EccLevelProperty)
        {
            UpdateModules();
        }
        else if (change.Property == SizeProperty || change.Property == IconSizeProperty)
        {
            var size = Math.Clamp(IconSize ?? Size / 4, 0, Size / 3);
            // A larger frame can move the cutout even if its requested side is unchanged.
            if (SetAndRaise(EffectiveIconSizeProperty, ref _effectiveIconSize, size) || change.Property == SizeProperty)
            {
                UpdateIconClip();
            }
        }
        else if (change.Property == IconProperty && (change.OldValue is null || change.NewValue is null))
        {
            UpdateIconClip();
        }
        else if (change.Property == StatusProperty ||
                 change.Property == LoadingContentProperty || change.Property == LoadingContentTemplateProperty ||
                 change.Property == ExpiredContentProperty || change.Property == ExpiredContentTemplateProperty ||
                 change.Property == ScannedContentProperty || change.Property == ScannedContentTemplateProperty)
        {
            UpdateStatusContent();
        }
    }

    private void UpdateStatusContent()
    {
        // Switching TemplateBinding setters for both properties can present the previous child with the next
        // template and allocates bindings even for default states. Keep a single pair of bindings on the presenter.
        var (content, template) = Status switch
        {
            QRCodeStatus.Loading => (LoadingContent, LoadingContentTemplate),
            QRCodeStatus.Expired => (ExpiredContent, ExpiredContentTemplate),
            QRCodeStatus.Scanned => (ScannedContent, ScannedContentTemplate),
            _ => (null, null)
        };
        if (content is null)
        {
            template = null;
        }
        if (_statusContentTemplate != template)
        {
            SetAndRaise(StatusContentProperty, ref _statusContent, null);
            SetAndRaise(StatusContentTemplateProperty, ref _statusContentTemplate, template);
        }
        SetAndRaise(StatusContentProperty, ref _statusContent, content);
    }

    private void UpdateModules()
    {
        _moduleCount = 0;
        var modules = this.IsAttachedToVisualTree() && !string.IsNullOrEmpty(Value)
            ? Encode(Value, EccLevel, out _moduleCount)
            : null;
        UpdateQuietZoneMargin();
        SetAndRaise(ModuleGeometryProperty, ref _moduleGeometry, modules);
        if ((modules is not null && Icon is not null && EffectiveIconSize > 0) != (IconClip is not null))
        {
            UpdateIconClip();
        }
    }

    private void UpdateQuietZoneMargin()
    {
        // Stretch.Fill removes empty geometry bounds. Scale the margin with the code and its icon instead.
        var margin = _moduleCount == 0 ? 0 : (double)Size * QuietZone / _moduleCount;
        SetAndRaise(QuietZoneMarginProperty, ref _quietZoneMargin, new Thickness(margin));
    }

    private static Geometry? Encode(string value, QRCodeEccLevel level, out int moduleCount)
    {
        moduleCount = 0;
        var correction = level switch
        {
            QRCodeEccLevel.L => ECCLevel.L,
            QRCodeEccLevel.M => ECCLevel.M,
            QRCodeEccLevel.Q => ECCLevel.Q,
            QRCodeEccLevel.H => ECCLevel.H,
            _ => throw new ArgumentOutOfRangeException(nameof(level))
        };

        QRCodeData matrix;
        try
        {
            matrix = QRCodeGenerator.CreateQrCode(value, correction, quietZoneSize: 0);
        }
        catch (InvalidOperationException ex) when (ex.Message.StartsWith("Data too large for QR code", StringComparison.Ordinal))
        {
            // The encoder has no distinct capacity exception. Other failures must remain observable.
            return null;
        }

        moduleCount = matrix.Size;
        // One figure per horizontal run keeps the path independent of the output resolution and brush.
        var geometry = new StreamGeometry();
        using var context = geometry.Open();
        for (var row = 0; row < matrix.Size; row++)
        {
            var column = 0;
            while (column < matrix.Size)
            {
                if (!matrix[row, column])
                {
                    column++;
                    continue;
                }

                var start = column;
                do
                {
                    column++;
                } while (column < matrix.Size && matrix[row, column]);

                AddRectangle(context, new Rect(start, row, column - start, 1));
            }
        }

        return geometry;
    }

    private void UpdateIconClip()
    {
        StreamGeometry? clip = null;
        if (ModuleGeometry is not null && Icon is not null && EffectiveIconSize > 0)
        {
            // The viewbox scales the clip and the icon together. An even-odd hole keeps translucent backgrounds intact.
            var offset = (Size - EffectiveIconSize) / 2.0;
            clip = new StreamGeometry();
            using var context = clip.Open();
            context.SetFillRule(FillRule.EvenOdd);
            AddRectangle(context, new Rect(0, 0, Size, Size));
            AddRectangle(context, new Rect(offset, offset, EffectiveIconSize, EffectiveIconSize));
        }

        SetAndRaise(IconClipProperty, ref _iconClip, clip);
    }

    private static void AddRectangle(StreamGeometryContext context, Rect rect)
    {
        context.BeginFigure(rect.TopLeft);
        context.LineTo(rect.TopRight);
        context.LineTo(rect.BottomRight);
        context.LineTo(rect.BottomLeft);
        context.EndFigure(true);
    }
}
