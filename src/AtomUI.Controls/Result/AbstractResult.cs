using System.Collections.Specialized;
using System.Reactive.Linq;
using Avalonia.VisualTree;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of controls that report the outcome of an operation. A result stacks, in this order, a status
/// icon or illustration, the header (<see cref="Header" />), the sub-header (<see cref="SubHeader" />), the
/// extra content (<see cref="Extra" />) and the body (<see cref="ContentControl.Content" />).
/// </summary>
public abstract class AbstractResult : ContentControl
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="Extra" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ExtraProperty =
        AvaloniaProperty.Register<AbstractResult, object?>(nameof(Extra));

    /// <summary>
    /// Identifies the <see cref="ExtraTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ExtraTemplateProperty =
        AvaloniaProperty.Register<AbstractResult, IDataTemplate?>(nameof(ExtraTemplate));

    /// <summary>
    /// Identifies the <see cref="StatusImageTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> StatusImageTemplateProperty =
        AvaloniaProperty.Register<AbstractResult, IDataTemplate?>(nameof(StatusImageTemplate));

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<AbstractResult, object?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<ResultStatus> StatusProperty =
        AvaloniaProperty.Register<AbstractResult, ResultStatus>(nameof(Status));

    /// <summary>
    /// Identifies the <see cref="Header" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<AbstractResult, object?>(nameof(Header));

    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<AbstractResult, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>
    /// Identifies the <see cref="SubHeader" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SubHeaderProperty =
        AvaloniaProperty.Register<AbstractResult, object?>(nameof(SubHeader));

    /// <summary>
    /// Identifies the <see cref="SubHeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SubHeaderTemplateProperty =
        AvaloniaProperty.Register<AbstractResult, IDataTemplate?>(nameof(SubHeaderTemplate));

    /// <summary>
    /// Identifies the <see cref="HeaderFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> HeaderFontSizeProperty =
        AvaloniaProperty.Register<AbstractResult, double>(nameof(HeaderFontSize));

    /// <summary>
    /// Identifies the <see cref="SubHeaderFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> SubHeaderFontSizeProperty =
        AvaloniaProperty.Register<AbstractResult, double>(nameof(SubHeaderFontSize));

    /// <summary>
    /// Identifies the <see cref="StrokeDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> StrokeDashArrayProperty =
        AvaloniaProperty.Register<AbstractResult, IReadOnlyList<double>?>(nameof(StrokeDashArray));

    /// <summary>
    /// Content under the sub-header, typically the actions. The area collapses when the presentation
    /// has no visible height. A template can supply actions even for a null value.
    /// Without <see cref="ExtraTemplate" />, a string is shown as text and a control as is.
    /// </summary>
    [DependsOn(nameof(ExtraTemplate))]
    public object? Extra
    {
        get => GetValue(ExtraProperty);
        set => SetValue(ExtraProperty, value);
    }

    /// <summary>
    /// Template that presents <see cref="Extra" />. <see langword="null" />, the default, shows a string as text and
    /// a control as is.
    /// </summary>
    public IDataTemplate? ExtraTemplate
    {
        get => GetValue(ExtraTemplateProperty);
        set => SetValue(ExtraTemplateProperty, value);
    }

    /// <summary>
    /// Presents the current <see cref="ResultStatus" /> above the header. A null template, a mismatch or
    /// an empty result uses the scoped image template and then the built-in image. An explicit
    /// <see cref="Icon" /> takes precedence for statuses other than HTTP errors.
    /// </summary>
    public IDataTemplate? StatusImageTemplate
    {
        get => GetValue(StatusImageTemplateProperty);
        set => SetValue(StatusImageTemplateProperty, value);
    }

    /// <summary>
    /// Icon shown above the header in place of the status image. A null value lets
    /// <see cref="StatusImageTemplate" /> or the theme select the image. HTTP error statuses ignore
    /// this property while retaining its value and binding.
    /// A control set here is shown as is, so the same instance cannot be used by two results.
    /// </summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Outcome shown by the status image. The default is <see cref="ResultStatus.Info" />.
    /// HTTP errors use illustrations by default. Other outcomes use status icons.
    /// </summary>
    public ResultStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// Title of the result, centered above the sub-header. <see langword="null" />, the default, hides the title.
    /// Without <see cref="HeaderTemplate" />, a string is shown as wrapping text and a control as is.
    /// </summary>
    [DependsOn(nameof(HeaderTemplate))]
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Template that presents <see cref="Header" />. <see langword="null" />, the default, shows a string as
    /// wrapping text and a control as is.
    /// </summary>
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    /// <summary>
    /// Sub-header of the result: the secondary text under the title. <see langword="null" />, the default, hides it.
    /// Without <see cref="SubHeaderTemplate" />, a string is shown as wrapping text and a control as is.
    /// </summary>
    [DependsOn(nameof(SubHeaderTemplate))]
    public object? SubHeader
    {
        get => GetValue(SubHeaderProperty);
        set => SetValue(SubHeaderProperty, value);
    }

    /// <summary>
    /// Template that presents <see cref="SubHeader" />. <see langword="null" />, the default, shows a string as
    /// wrapping text and a control as is.
    /// </summary>
    public IDataTemplate? SubHeaderTemplate
    {
        get => GetValue(SubHeaderTemplateProperty);
        set => SetValue(SubHeaderTemplateProperty, value);
    }

    /// <summary>
    /// Font size of the header. The line height of the header is this size multiplied by the line-height ratio in
    /// effect, so it changes with the font size.
    /// The theme of the derived control supplies the value while it is not set here.
    /// </summary>
    public double HeaderFontSize
    {
        get => GetValue(HeaderFontSizeProperty);
        set => SetValue(HeaderFontSizeProperty, value);
    }

    /// <summary>
    /// Font size of the sub-header. The line height of the sub-header is this size multiplied by the line-height
    /// ratio in effect, so it changes with the font size.
    /// The theme of the derived control supplies the value while it is not set here.
    /// </summary>
    public double SubHeaderFontSize
    {
        get => GetValue(SubHeaderFontSizeProperty);
        set => SetValue(SubHeaderFontSizeProperty, value);
    }

    /// <summary>
    /// Dash pattern of the border around the result. <see langword="null" />, the default, and an empty list draw a
    /// solid border.
    /// </summary>
    public IReadOnlyList<double>? StrokeDashArray
    {
        get => GetValue(StrokeDashArrayProperty);
        set => SetValue(StrokeDashArrayProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> RelativeHeaderLineHeightProperty =
        AvaloniaProperty.Register<AbstractResult, double>(nameof(RelativeHeaderLineHeight));

    internal static readonly StyledProperty<double> RelativeSubHeaderLineHeightProperty =
        AvaloniaProperty.Register<AbstractResult, double>(nameof(RelativeSubHeaderLineHeight));

    internal static readonly DirectProperty<AbstractResult, double> HeaderLineHeightProperty =
        AvaloniaProperty.RegisterDirect<AbstractResult, double>(nameof(HeaderLineHeight), o => o.HeaderLineHeight);

    internal static readonly DirectProperty<AbstractResult, double> SubHeaderLineHeightProperty =
        AvaloniaProperty.RegisterDirect<AbstractResult, double>(nameof(SubHeaderLineHeight), o => o.SubHeaderLineHeight);

    internal static readonly DirectProperty<AbstractResult, object?> StatusIconProperty =
        AvaloniaProperty.RegisterDirect<AbstractResult, object?>(nameof(StatusIcon), o => o.StatusIcon);

    internal static readonly DirectProperty<AbstractResult, string?> ErrorCodeImageSourceProperty =
        AvaloniaProperty.RegisterDirect<AbstractResult, string?>(nameof(ErrorCodeImageSource), o => o.ErrorCodeImageSource);

    internal double RelativeHeaderLineHeight
    {
        get => GetValue(RelativeHeaderLineHeightProperty);
        set => SetValue(RelativeHeaderLineHeightProperty, value);
    }

    internal double RelativeSubHeaderLineHeight
    {
        get => GetValue(RelativeSubHeaderLineHeightProperty);
        set => SetValue(RelativeSubHeaderLineHeightProperty, value);
    }

    private double _headerLineHeight;
    internal double HeaderLineHeight => _headerLineHeight;

    private double _subHeaderLineHeight;
    internal double SubHeaderLineHeight => _subHeaderLineHeight;

    private object? _statusIcon;
    internal object? StatusIcon => _statusIcon;

    private string? _errorCodeImageSource;
    internal string? ErrorCodeImageSource => _errorCodeImageSource;

    #endregion

    /// <summary>
    /// Updates the active image and typography. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StatusProperty ||
            (change.Property == IconProperty && !IsErrorCode) ||
            (change.Property == StatusImageTemplateProperty && (IsErrorCode || Icon is null)))
        {
            UpdateStatusImage();
        }
        else if (change.Property == HeaderFontSizeProperty || change.Property == RelativeHeaderLineHeightProperty)
        {
            SetAndRaise(HeaderLineHeightProperty, ref _headerLineHeight, RelativeHeaderLineHeight * HeaderFontSize);
        }
        else if (change.Property == SubHeaderFontSizeProperty || change.Property == RelativeSubHeaderLineHeightProperty)
        {
            SetAndRaise(SubHeaderLineHeightProperty, ref _subHeaderLineHeight, RelativeSubHeaderLineHeight * SubHeaderFontSize);
        }
    }

    private IDisposable? _imageResource;
    private bool _hasTemplate;

    internal bool IsTemplateStatusImage { get; private set; }

    private bool IsErrorCode =>
        Status is ResultStatus.ErrorCode403 or ResultStatus.ErrorCode404 or ResultStatus.ErrorCode500;

    /// <summary>
    /// Initializes the image from the current status, content and resource scope.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _hasTemplate = true;
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
        UpdateStatusImage();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateStatusImage();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseStatusImage();
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs change)
    {
        if (change.Action == NotifyCollectionChangedAction.Remove)
        {
            VisualChildren.CollectionChanged -= HandleTemplateRemoved;
            _hasTemplate = false;
            ReleaseStatusImage();
        }
    }

    private void ReleaseStatusImage()
    {
        _imageResource?.Dispose();
        _imageResource = null;
        SetStatusImage(null, null);
    }

    private void UpdateStatusImage()
    {
        if (!_hasTemplate || !this.IsAttachedToVisualTree())
        {
            return;
        }

        _imageResource?.Dispose();
        _imageResource = null;
        if (!IsErrorCode && Icon is { } icon)
        {
            SetStatusImage(icon, null);
            return;
        }

        if (BuildTemplate(StatusImageTemplate) is { } custom)
        {
            SetStatusImage(custom, null, isTemplate: true);
            return;
        }

        // The key follows the active status. A static theme setter cannot subscribe only after a
        // higher-priority template fails to match or returns null, or release that subscription on detach.
        var key = $"AtomUI.Result.{Status}.ImageTemplate";
        _imageResource = this.GetResourceObservable(key).DistinctUntilChanged().Subscribe(HandleImageResourceChanged);
    }

    private Control? BuildTemplate(IDataTemplate? template) =>
        template is not null && template.Match(Status) ? template.Build(Status) : null;

    private void HandleImageResourceChanged(object? resource)
    {
        if (resource is IDataTemplate template && template is not ResultImageTemplate &&
            BuildTemplate(template) is { } image)
        {
            SetStatusImage(image, null, isTemplate: true);
            return;
        }

        // Native templates render into the two permanent semantic slots instead of allocating
        // another SVG host for each error. A missing or unusable template uses the same artwork.
        if (IsErrorCode)
        {
            SetStatusImage(null, ResultImageTemplate.GetSource(Status));
        }
        else
        {
            SetStatusImage(CreateDefaultStatusIcon(Status), null);
        }
    }

    /// <summary>
    /// Creates an independent icon when the theme supplies the built-in image or has no matching template.
    /// </summary>
    /// <param name="status">
    /// The current outcome.
    /// </param>
    /// <returns>
    /// The status icon, or null when the state has no default icon.
    /// </returns>
    private protected virtual object? CreateDefaultStatusIcon(ResultStatus status) => ResultImageTemplate.CreateIcon(status);

    private void SetStatusImage(object? icon, string? source, bool isTemplate = false)
    {
        IsTemplateStatusImage = isTemplate;
        SetAndRaise(StatusIconProperty, ref _statusIcon, icon);
        SetAndRaise(ErrorCodeImageSourceProperty, ref _errorCodeImageSource, source);
    }
}
