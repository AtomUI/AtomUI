using System.Reactive.Disposables;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Base class of the statistics that show a header above a value row made of an optional prefix, the value and
/// an optional suffix. It declares the properties that the statistics share; each derived statistic brings its
/// own template.
/// </summary>
public abstract class AbstractStatistic : HeaderedContentControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsLoading" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<AbstractStatistic, bool>(nameof(IsLoading));

    /// <summary>
    /// Identifies the <see cref="ValuePrefixAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ValuePrefixAddOnProperty =
        AvaloniaProperty.Register<AbstractStatistic, object?>(nameof(ValuePrefixAddOn));

    /// <summary>
    /// Identifies the <see cref="ValuePrefixAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ValuePrefixAddOnTemplateProperty =
        AvaloniaProperty.Register<AbstractStatistic, IDataTemplate?>(nameof(ValuePrefixAddOnTemplate));

    /// <summary>
    /// Identifies the <see cref="ValueSuffixAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ValueSuffixAddOnProperty =
        AvaloniaProperty.Register<AbstractStatistic, object?>(nameof(ValueSuffixAddOn));

    /// <summary>
    /// Identifies the <see cref="ValueSuffixAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ValueSuffixAddOnTemplateProperty =
        AvaloniaProperty.Register<AbstractStatistic, IDataTemplate?>(nameof(ValueSuffixAddOnTemplate));

    /// <summary>
    /// Identifies the <see cref="ContentForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ContentForegroundProperty =
        AvaloniaProperty.Register<AbstractStatistic, IBrush?>(nameof(ContentForeground));

    /// <summary>
    /// Identifies the <see cref="ContentFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ContentFontSizeProperty =
        AvaloniaProperty.Register<AbstractStatistic, double>(nameof(ContentFontSize));

    /// <summary>
    /// Identifies the <see cref="StrokeDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> StrokeDashArrayProperty =
        AvaloniaProperty.Register<AbstractStatistic, IReadOnlyList<double>?>(nameof(StrokeDashArray));

    /// <summary>
    /// Shows a skeleton in place of the value row while <see langword="true" />; the header is not affected. The
    /// default is <see langword="false" />.
    /// </summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>
    /// The content shown before the value in the value row, for example a currency symbol or an <see cref="Icon" />.
    /// It is visible only while it is not <see langword="null" />. A control set here becomes a logical child of the
    /// statistic.
    /// </summary>
    [DependsOn(nameof(ValuePrefixAddOnTemplate))]
    public object? ValuePrefixAddOn
    {
        get => GetValue(ValuePrefixAddOnProperty);
        set => SetValue(ValuePrefixAddOnProperty, value);
    }

    /// <summary>
    /// The template that builds the prefix from <see cref="ValuePrefixAddOn" /> when the content is not a control.
    /// When it is <see langword="null" />, the content is presented without a template.
    /// </summary>
    public IDataTemplate? ValuePrefixAddOnTemplate
    {
        get => GetValue(ValuePrefixAddOnTemplateProperty);
        set => SetValue(ValuePrefixAddOnTemplateProperty, value);
    }

    /// <summary>
    /// The content shown after the value in the value row, for example a unit. It is visible only while it is not
    /// <see langword="null" />. A control set here becomes a logical child of the statistic.
    /// </summary>
    [DependsOn(nameof(ValueSuffixAddOnTemplate))]
    public object? ValueSuffixAddOn
    {
        get => GetValue(ValueSuffixAddOnProperty);
        set => SetValue(ValueSuffixAddOnProperty, value);
    }

    /// <summary>
    /// The template that builds the suffix from <see cref="ValueSuffixAddOn" /> when the content is not a control.
    /// When it is <see langword="null" />, the content is presented without a template.
    /// </summary>
    public IDataTemplate? ValueSuffixAddOnTemplate
    {
        get => GetValue(ValueSuffixAddOnTemplateProperty);
        set => SetValue(ValueSuffixAddOnTemplateProperty, value);
    }

    /// <summary>
    /// The foreground of the value row: the value and the prefix and suffix add-ons. It does not affect the header.
    /// When unset, the theme uses the global color token <c>ColorTextHeading</c>.
    /// </summary>
    public IBrush? ContentForeground
    {
        get => GetValue(ContentForegroundProperty);
        set => SetValue(ContentForegroundProperty, value);
    }

    /// <summary>
    /// The font size of the value row: the value and the prefix and suffix add-ons, including the size of an icon
    /// placed there. It does not affect the header. When unset, the theme of the concrete statistic supplies its own
    /// content font size token.
    /// </summary>
    public double ContentFontSize
    {
        get => GetValue(ContentFontSizeProperty);
        set => SetValue(ContentFontSizeProperty, value);
    }

    /// <summary>
    /// Dash pattern of the frame border. An unset pattern draws a solid line.
    /// </summary>
    public IReadOnlyList<double>? StrokeDashArray
    {
        get => GetValue(StrokeDashArrayProperty);
        set => SetValue(StrokeDashArrayProperty, value);
    }

    #endregion

    private CompositeDisposable? _prefixBindings;
    private CompositeDisposable? _suffixBindings;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _prefixBindings = BindIcon(ValuePrefixAddOn);
        _suffixBindings = BindIcon(ValueSuffixAddOn);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _prefixBindings?.Dispose();
        _prefixBindings = null;
        _suffixBindings?.Dispose();
        _suffixBindings = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Maintains the logical children of the two add-on slots. The base class manages the header
    /// and content. Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValuePrefixAddOnProperty)
        {
            ReplaceAddOn(change, ref _prefixBindings);
        }
        else if (change.Property == ValueSuffixAddOnProperty)
        {
            ReplaceAddOn(change, ref _suffixBindings);
        }
    }

    private void ReplaceAddOn(AvaloniaPropertyChangedEventArgs change, ref CompositeDisposable? bindings)
    {
        bindings?.Dispose();
        bindings = null;
        if (change.OldValue is ILogical oldChild)
        {
            LogicalChildren.Remove(oldChild);
        }

        if (change.NewValue is ILogical newChild)
        {
            LogicalChildren.Add(newChild);
            if (this.IsAttachedToVisualTree())
            {
                bindings = BindIcon(newChild);
            }
        }
    }

    private static CompositeDisposable? BindIcon(object? content)
    {
        if (content is not Icon icon)
        {
            return null;
        }

        // Caller-owned icons are logical children outside the ControlTheme template. Project their
        // inherited presenter typography below local values, only until replacement or detach.
        var size = icon.GetObservable(FontSizeProperty);
        var color = icon.GetObservable(ForegroundProperty);
        return new CompositeDisposable
        {
            icon.Bind(WidthProperty, size, BindingPriority.Template),
            icon.Bind(HeightProperty, size, BindingPriority.Template),
            icon.Bind(Icon.FillBrushProperty, color, BindingPriority.Template),
            icon.Bind(Icon.StrokeBrushProperty, color, BindingPriority.Template)
        };
    }
}
