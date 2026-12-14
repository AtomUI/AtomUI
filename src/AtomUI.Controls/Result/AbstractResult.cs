using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using AtomUI.Icons.AntDesign;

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
    /// Content of the area under the sub-header, typically the actions. <see langword="null" />, the default, leaves
    /// the area empty.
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
    /// Icon shown above the header in place of the built-in status icon. <see langword="null" />, the default, shows
    /// the built-in icon. <see cref="ResultStatus.ErrorCode403" />, <see cref="ResultStatus.ErrorCode404" /> and
    /// <see cref="ResultStatus.ErrorCode500" /> show an illustration instead, so this value does not apply to them.
    /// A control set here is shown as is, so the same instance cannot be used by two results.
    /// </summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Outcome the result reports. It selects what is shown above the header: <see cref="ResultStatus.Info" />,
    /// <see cref="ResultStatus.Success" />, <see cref="ResultStatus.Warning" />, <see cref="ResultStatus.Error" />
    /// and <see cref="ResultStatus.Waiting" /> show the status icon, and <see cref="ResultStatus.ErrorCode403" />,
    /// <see cref="ResultStatus.ErrorCode404" /> and <see cref="ResultStatus.ErrorCode500" /> show a built-in
    /// illustration. The default is <see cref="ResultStatus.Info" />.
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
    /// Updates the applied template even while it is detached. Reattaching the same template does not
    /// call <see cref="OnApplyTemplate" /> again. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StatusProperty || change.Property == IconProperty)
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

    /// <summary>
    /// Initializes the image from the current status and icon. Overrides must call the base implementation.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateStatusImage();
    }

    /// <summary>
    /// Creates a distinct control for each default status icon. An illustration status has no default icon.
    /// </summary>
    /// <param name="status">
    /// The outcome to illustrate when the caller has not supplied an icon.
    /// </param>
    /// <returns>
    /// The icon for this result, or <see langword="null" /> when the status has no icon.
    /// </returns>
    private protected virtual object? CreateDefaultStatusIcon(ResultStatus status)
    {
        return status switch
        {
            ResultStatus.Info    => new ExclamationCircleFilled(),
            ResultStatus.Success => new CheckCircleFilled(),
            ResultStatus.Warning => new WarningFilled(),
            ResultStatus.Error   => new CloseCircleFilled(),
            ResultStatus.Waiting => new ClockCircleFilled(),
            _                    => null
        };
    }

    private void UpdateStatusImage()
    {
        var source = Status switch
        {
            ResultStatus.ErrorCode403 => ResultIndicator.UnauthorizedImageSource(),
            ResultStatus.ErrorCode404 => ResultIndicator.NotFoundImageSource(),
            ResultStatus.ErrorCode500 => ResultIndicator.ServerErrorImageSource(),
            _                         => null
        };
        // Release the previous child even if the template was removed. Only materialize a new icon for a live slot.
        var icon = source is null && VisualChildren.Count > 0 ? Icon ?? CreateDefaultStatusIcon(Status) : null;
        SetAndRaise(StatusIconProperty, ref _statusIcon, icon);
        SetAndRaise(ErrorCodeImageSourceProperty, ref _errorCodeImageSource, source);
    }
}
