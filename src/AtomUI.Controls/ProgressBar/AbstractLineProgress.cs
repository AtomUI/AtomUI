using System.Globalization;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

internal enum LineSizeTokenMode
{
    None,
    FontPresets,
    FontAndStrokePresets,
    FontAndStepPresets
}

internal readonly struct SizeTypeThresholdValue
{
    internal SizeTypeThresholdValue(double normalStateValue, double innerStateValue = 0)
    {
        NormalStateValue = normalStateValue;
        InnerStateValue  = innerStateValue;
    }

    internal double NormalStateValue { get; }
    internal double InnerStateValue { get; }
}

/// <summary>
/// Base class of the line progress bars and the common root of
/// <see cref="AbstractGeneralProgressBar" /> and <see cref="AbstractGeneralStepsProgressBar" />. It owns the
/// orientation, info area size and subscription to the theme size presets.
/// </summary>
[PseudoClasses(ProgressBarPseudoClass.Vertical, ProgressBarPseudoClass.Horizontal)]
public abstract class AbstractLineProgress : AbstractProgressBar
{
    #region 公共属性定义
    /// <summary>
    /// Defines the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<AbstractLineProgress, Orientation>(nameof(Orientation));

    /// <summary>
    /// Identifies the <see cref="PercentageLabelBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> PercentageLabelBrushProperty =
        AvaloniaProperty.Register<AbstractLineProgress, IBrush?>(nameof(PercentageLabelBrush));

    /// <summary>
    /// Gets or sets whether the bar runs horizontally or vertically; horizontal is the default. The value selects
    /// the <c>vertical</c> or <c>horizontal</c> pseudo class, and the explicit height of a horizontal bar or width
    /// of a vertical bar determines the size type.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// The brush of the percentage text. A null value uses the automatic label color.
    /// </summary>
    public IBrush? PercentageLabelBrush
    {
        get => GetValue(PercentageLabelBrushProperty);
        set => SetValue(PercentageLabelBrushProperty, value);
    }
    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<AbstractLineProgress, IBrush?> EffectivePercentageLabelBrushProperty =
        AvaloniaProperty.RegisterDirect<AbstractLineProgress, IBrush?>(nameof(EffectivePercentageLabelBrush),
            owner => owner.EffectivePercentageLabelBrush);

    private IBrush? _effectivePercentageLabelBrush;
    internal IBrush? EffectivePercentageLabelBrush => _effectivePercentageLabelBrush;

    /// <summary>
    /// Provides the label color when no percentage brush has been supplied.
    /// </summary>
    private protected virtual IBrush? AutomaticLabelBrush => Foreground;

    private protected void UpdatePercentageLabelBrush()
    {
        SetAndRaise(EffectivePercentageLabelBrushProperty, ref _effectivePercentageLabelBrush,
            PercentageLabelBrush ?? AutomaticLabelBrush);
    }

    internal static readonly StyledProperty<double> LineProgressPaddingProperty =
        AvaloniaProperty.Register<AbstractLineProgress, double>(
            nameof(LineProgressPadding));

    internal static readonly StyledProperty<double> LineExtraInfoMarginProperty =
        AvaloniaProperty.Register<AbstractLineProgress, double>(
            nameof(LineExtraInfoMargin));

    internal static readonly StyledProperty<double> LineInfoIconSizeProperty =
        AvaloniaProperty.Register<AbstractLineProgress, double>(
            nameof(LineInfoIconSize));

    internal static readonly StyledProperty<LineSizeTokenMode> LineSizeTokenResourceModeProperty =
        AvaloniaProperty.Register<AbstractLineProgress, LineSizeTokenMode>(nameof(LineSizeTokenResourceMode));

    // Text-geometry minimum computed at runtime. The control theme projects it to MinWidth / MinHeight with a theme
    // Setter, so local values and application Styles keep their native precedence over this fallback.
    internal static readonly StyledProperty<double> FallbackMinWidthProperty =
        AvaloniaProperty.Register<AbstractLineProgress, double>(nameof(FallbackMinWidth));

    internal static readonly StyledProperty<double> FallbackMinHeightProperty =
        AvaloniaProperty.Register<AbstractLineProgress, double>(nameof(FallbackMinHeight));

    internal double LineProgressPadding
    {
        get => _resourcePadding is { } padding && !IsSet(LineProgressPaddingProperty)
            ? padding
            : GetValue(LineProgressPaddingProperty);
        set => SetValue(LineProgressPaddingProperty, value);
    }

    internal double LineExtraInfoMargin
    {
        get => _resourceMargin is { } margin && !IsSet(LineExtraInfoMarginProperty)
            ? margin
            : GetValue(LineExtraInfoMarginProperty);
        set => SetValue(LineExtraInfoMarginProperty, value);
    }

    /// <summary>
    /// The side length of the status icon of the bar, in DIPs. The theme of the derived control sets it from its
    /// Token and projects it to the width of the status icon in the template. The control reserves a square of this
    /// size for the icon in the progress info area and takes it as the least height of that area.
    /// </summary>
    internal double LineInfoIconSize
    {
        get => GetValue(LineInfoIconSizeProperty);
        set => SetValue(LineInfoIconSizeProperty, value);
    }

    /// <summary>
    /// Selects which size presets the control reads from Tokens: the font size presets alone, together with the
    /// stroke presets, or together with the step presets; <see cref="LineSizeTokenMode.None" /> reads none, so
    /// every preset keeps its fallback value. The theme of the derived control sets it. The subscription starts
    /// when the control joins a logical tree and when the value changes there, and ends when it leaves the tree.
    /// </summary>
    internal LineSizeTokenMode LineSizeTokenResourceMode
    {
        get => GetValue(LineSizeTokenResourceModeProperty);
        set => SetValue(LineSizeTokenResourceModeProperty, value);
    }

    /// <summary>
    /// A minimum width of the control computed from the size of its text at runtime; the derived control sets it.
    /// The theme projects it to <c>MinWidth</c> with a Setter, so a local <c>MinWidth</c> or an application Style
    /// takes precedence over this fallback.
    /// </summary>
    internal double FallbackMinWidth
    {
        get => GetValue(FallbackMinWidthProperty);
        set => SetValue(FallbackMinWidthProperty, value);
    }

    /// <summary>
    /// A minimum height of the control computed from the size of its text at runtime; the derived control sets it.
    /// The theme projects it to <c>MinHeight</c> with a Setter, so a local <c>MinHeight</c> or an application Style
    /// takes precedence over this fallback.
    /// </summary>
    internal double FallbackMinHeight
    {
        get => GetValue(FallbackMinHeightProperty);
        set => SetValue(FallbackMinHeightProperty, value);
    }

    #endregion

    #region 令牌查询契约

    private protected const int LineFontPresetCount = 2;

    private OwnerTokenSet? _lineSizeTokens;
    private LineSizeTokenMode _activeLineSizeMode;
    private (double Normal, double Small) _fontPresets;
    private double? _resourcePadding;
    private double? _resourceMargin;

    /// <summary>
    /// Creates the Token set that holds the font size presets of the line followed by the own Tokens of the
    /// derived control. <see cref="UpdateLineSizeTokenSubscription" /> calls it when
    /// <see cref="LineSizeTokenResourceMode" /> changes to a mode other than <c>None</c>, and the control owns and
    /// disposes the returned set. The base member returns <see langword="null" />, which makes every preset keep
    /// its fallback value. An override returns the set built by <see cref="CreateLineSizeTokenSetFromKeys" />,
    /// whose first <see cref="LineFontPresetCount" /> slots hold the presets.
    /// </summary>
    private protected virtual OwnerTokenSet? CreateLineSizeTokenSet() => null;

    private protected OwnerTokenSet CreateLineSizeTokenSetFromKeys(ReadOnlySpan<object> ownKeys)
    {
        // Layout compares both font presets. The theme continues to set FontSize for the active visual state.
        var tokens = new OwnerTokenSet(this, LineFontPresetCount + ownKeys.Length, RefreshLineSizePresets);
        tokens.SetKind(0, SharedTokenKey.FontSize);
        tokens.SetKind(1, SharedTokenKey.FontSizeSM);
        for (var i = 0; i < ownKeys.Length; i++)
        {
            tokens.SetResourceKey(LineFontPresetCount + i, ownKeys[i]);
        }
        return tokens;
    }

    private protected double ReadLineSizeToken(int index, double fallback)
    {
        var value = _lineSizeTokens?.GetValue(index);
        return value is null || ReferenceEquals(value, AvaloniaProperty.UnsetValue) ? fallback : (double)value;
    }

    private protected Color? ReadLineColorToken(int index) => _lineSizeTokens?.GetValue(index) switch
    {
        Color color => color,
        ISolidColorBrush brush => brush.Color,
        _ => null
    };

    private protected bool SetResourceLineSpacing(double? padding, double? margin)
    {
        var previous = (LineProgressPadding, LineExtraInfoMargin);
        _resourcePadding = padding;
        _resourceMargin = margin;
        return previous != (LineProgressPadding, LineExtraInfoMargin);
    }

    private void RefreshLineSizePresets()
    {
        var next = (ReadFontPreset(0, _fontPresets.Normal), ReadFontPreset(1, _fontPresets.Small));
        var fontPresetsChanged = next != _fontPresets;
        _fontPresets = next;
        if (fontPresetsChanged)
        {
            _sizeTypeThresholdValuesInitialized = false;
        }
        OnLineSizeTokensChanged(fontPresetsChanged);
    }

    private double ReadFontPreset(int index, double previous)
    {
        var value = _lineSizeTokens?.GetValue(index);
        if (value is double size)
        {
            return size;
        }
        if (ReferenceEquals(value, BindingOperations.DoNothing))
        {
            return previous;
        }
        // The original compiled font bindings convert local numeric resources and default if conversion fails.
        try
        {
            return value is IConvertible convertible ? convertible.ToDouble(CultureInfo.CurrentCulture) : 0;
        }
        catch (Exception error) when (error is FormatException or InvalidCastException or OverflowException)
        {
            return 0;
        }
    }

    /// <summary>
    /// Called when a value of the line-size Token set changes, after the font size presets were read again.
    /// <c>fontPresetsChanged</c> is <see langword="true" /> when the pair of preset font sizes changed; the base
    /// member then calls <c>NotifyLineMetricsChanged</c>, but only while the control is attached to a visual
    /// tree. An override that reads own Tokens from the set calls the base member with <see langword="true" />
    /// also when its own change affects the line metrics.
    /// </summary>
    private protected virtual void OnLineSizeTokensChanged(bool fontPresetsChanged)
    {
        if (fontPresetsChanged && this.IsAttachedToVisualTree())
        {
            NotifyLineMetricsChanged();
        }
    }

    private protected double QueryPresetFontSize(bool small)
    {
        var preset = small ? _fontPresets.Small : _fontPresets.Normal;
        return preset > 0 ? preset : FontSize;
    }

    /// <summary>
    /// Returns the built-in Ant Design line thickness of the bar for a size type, which is 8 for large, 6 for middle
    /// and 4 for small.
    /// </summary>
    private protected virtual double QueryLineStrokeThickness(SizeType sizeType) => sizeType switch
    {
        SizeType.Large => LARGE_STROKE_THICKNESS,
        SizeType.Small => SMALL_STROKE_THICKNESS,
        _              => MIDDLE_STROKE_THICKNESS,
    };

    #endregion

    private protected SizeTypeThresholdValue _largeSizeTypeThresholdValue;
    private protected SizeTypeThresholdValue _middleSizeTypeThresholdValue;
    private protected SizeTypeThresholdValue _smallSizeTypeThresholdValue;
    private protected bool _sizeTypeThresholdValuesInitialized;
    /// <summary>
    /// Size of the progress info area of the bar: the measured custom info content, the status icon box, or the
    /// percentage text. It holds <see cref="Size.Infinity" /> until it is first calculated.
    /// </summary>
    protected Size _extraInfoSize = Size.Infinity;
    /// <summary>
    /// Bounds of the groove (track) of the bar, relative to the top-left corner of the control. It is empty until
    /// a derived control assigns it, and the derived controls read it to place the indicator.
    /// </summary>
    protected Rect _grooveRect;

    static AbstractLineProgress()
    {
        AffectsMeasure<AbstractLineProgress>(LineProgressPaddingProperty,
            LineExtraInfoMarginProperty,
            LineInfoIconSizeProperty);
    }

    /// <summary>
    /// Measures the active content, icon or percentage. Vertical inline text exchanges width and height.
    /// Hidden information occupies no space.
    /// </summary>
    /// <param name="fontSize">
    /// Font size used to measure the percentage text.
    /// </param>
    protected virtual Size CalculateExtraInfoSize(double fontSize)
    {
        if (!IsProgressInfoPresented)
        {
            return default;
        }
        if (ProgressInfoContent is not null)
        {
            return MeasureProgressInfoContent() ?? default;
        }
        if (InfoKind is ProgressInfoKind.Exception or ProgressInfoKind.Success)
        {
            return new Size(LineInfoIconSize, LineInfoIconSize);
        }

        var text = ProgressText ?? string.Format(ProgressTextFormat, Percentage);
        var size = TextUtils.CalculateTextSize(text, fontSize, FontFamily);
        return UsesInlinePercentage && Orientation == Orientation.Vertical ? new Size(size.Height, size.Width) : size;
    }

    /// <summary>
    /// Reserves space for an outer label and centers the track in the remaining area.
    /// </summary>
    private protected Rect GetTrackBounds(Rect bounds, LinePercentAlignment alignment)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        if (IsProgressInfoPresented && !UsesInlinePercentage)
        {
            var width = _extraInfoSize.Width + LineExtraInfoMargin;
            var height = _extraInfoSize.Height + LineExtraInfoMargin;
            var inset = alignment switch
            {
                LinePercentAlignment.Start => horizontal ? new Thickness(width, 0, 0, 0) : new Thickness(0, height, 0, 0),
                LinePercentAlignment.End => horizontal ? new Thickness(0, 0, width, 0) : new Thickness(0, 0, 0, height),
                _ => horizontal ? new Thickness(0, 0, 0, height) : new Thickness(0, 0, width, 0)
            };
            bounds = bounds.Deflate(inset);
        }

        var size = horizontal ? new Size(bounds.Width, EffectiveStrokeThickness) : new Size(EffectiveStrokeThickness, bounds.Height);
        return bounds.CenterRect(new Rect(size));
    }

    /// <summary>
    /// Positions the information area outside the track for the current orientation.
    /// </summary>
    private protected Rect GetOuterInfoBounds(Rect bounds, LinePercentAlignment alignment)
    {
        if (!IsProgressInfoPresented)
        {
            return default;
        }

        var size = _extraInfoSize;
        var x = Math.Max(0, bounds.Width - size.Width);
        var y = Math.Max(0, bounds.Height - size.Height);
        var origin = (Orientation, alignment) switch
        {
            (Orientation.Horizontal, LinePercentAlignment.Start) => new Point(0, y / 2),
            (Orientation.Horizontal, LinePercentAlignment.End) => new Point(x, y / 2),
            (Orientation.Vertical, LinePercentAlignment.Start) => new Point(x / 2, 0),
            (Orientation.Vertical, LinePercentAlignment.Center) => new Point(x, y / 2),
            _ => new Point(x / 2, y)
        };
        return new Rect(origin, size);
    }

    /// <summary>
    /// The height the built-in info takes across a horizontal bar: the taller of the percentage text and the status
    /// icon, so the bar keeps one height whether it shows a value or an icon (antd gives both one line box) and stacked
    /// bars stay evenly spaced. Custom info content keeps its own measured size.
    /// </summary>
    private protected double CalculateInfoLineHeight(Size extraInfoSize, double fontSize, bool isInnerLabel)
    {
        // An inner label sits inside the bar, which keeps its own geometry.
        if (!IsProgressInfoPresented || ProgressInfoContent is not null || isInnerLabel)
        {
            return extraInfoSize.Height;
        }

        var textHeight = TextUtils.CalculateTextSize(string.Format(ProgressTextFormat, 100d), fontSize, FontFamily).Height;
        return Math.Max(extraInfoSize.Height, Math.Max(textHeight, LineInfoIconSize));
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(ProgressBarPseudoClass.Vertical, Orientation == Orientation.Vertical);
        PseudoClasses.Set(ProgressBarPseudoClass.Horizontal, Orientation == Orientation.Horizontal);
    }

    /// <inheritdoc />
    protected override void NotifyPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.NotifyPropertyChanged(change);
        if (change.Property == PercentageLabelBrushProperty || change.Property == ForegroundProperty)
        {
            UpdatePercentageLabelBrush();
        }
        if (change.Property == BoundsProperty && change.GetOldValue<Rect>().Size != change.GetNewValue<Rect>().Size)
        {
            UpdateProgressInfo();
        }

        if (change.Property == LineSizeTokenResourceModeProperty && ((ILogical)this).IsAttachedToLogicalTree)
        {
            UpdateLineSizeTokenSubscription();
        }

        if (this.IsAttachedToVisualTree())
        {
            if ((change.Property == WidthProperty && Orientation == Orientation.Vertical) ||
                (change.Property == HeightProperty && Orientation == Orientation.Horizontal))
            {
                UpdateEffectiveSizeTypeFromExplicitDimension();
                CalculateStrokeThickness();
            }
            else if (change.Property == OrientationProperty)
            {
                NotifyOrientationChanged();
                NotifyLineMetricsChanged();
                UpdateEffectiveSizeTypeFromExplicitDimension();
            }
            else if (change.Property == ProgressTextProperty && InfoKind == ProgressInfoKind.Percent)
            {
                RefreshProgressInfoContentSize();
            }
            else if (change.Property == InfoKindProperty ||
                     change.Property == ProgressInfoContentTemplateProperty ||
                     change.Property == FontFamilyProperty ||
                     change.Property == LineInfoIconSizeProperty ||
                     change.Property == LineProgressPaddingProperty ||
                     change.Property == LineExtraInfoMarginProperty ||
                     change.Property == FontSizeProperty)
            {
                NotifyLineMetricsChanged();
            }
        }
    }

    /// <summary>
    /// Recalculates the size of the info area and invalidates the measurement and the arrangement, so that a
    /// change of a Token-driven line metric re-lays the bar out instead of keeping values computed when the
    /// template was applied.
    /// </summary>
    /// <remarks>
    /// Changes to the active information, orientation, font or theme metrics can affect the space
    /// available for the track. Derived overrides must call the base member.
    /// </remarks>
    private protected virtual void NotifyLineMetricsChanged()
    {
        _progressInfoSizeDirty = false;
        _extraInfoSize = CalculateExtraInfoSize(FontSize);
        InvalidateMeasure();
        InvalidateArrange();
    }

    /// <summary>
    /// Starts the Token subscription that <see cref="LineSizeTokenResourceMode" /> selects; it exists only while
    /// the control is in a logical tree. Derived overrides must call the base member.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        UpdateLineSizeTokenSubscription();
    }

    private void UpdateLineSizeTokenSubscription()
    {
        // A replacement ControlTheme may omit preset styling altogether.
        var mode = LineSizeTokenResourceMode;
        if (_activeLineSizeMode == mode)
        {
            return;
        }

        _lineSizeTokens?.Dispose();
        _lineSizeTokens = null;
        _activeLineSizeMode = mode;
        try
        {
            if (mode != LineSizeTokenMode.None)
            {
                _lineSizeTokens = CreateLineSizeTokenSet();
            }
            RefreshLineSizePresets();
        }
        catch
        {
            _lineSizeTokens?.Dispose();
            _lineSizeTokens = null;
            _activeLineSizeMode = LineSizeTokenMode.None;
            throw;
        }
    }

    /// <summary>
    /// Disposes the size Token subscription and clears the values read from it (font presets, bar padding and the
    /// gap to the info area) and the cached size type thresholds, so that they are resolved again in the tree the
    /// control is attached to next. Derived overrides must call the base member.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _lineSizeTokens?.Dispose();
        _lineSizeTokens = null;
        _activeLineSizeMode = LineSizeTokenMode.None;
        _fontPresets = default;
        _resourcePadding = null;
        _resourceMargin = null;
        _sizeTypeThresholdValuesInitialized = false;
        base.OnDetachedFromLogicalTree(e);
    }

    /// <summary>
    /// Recalculates the info area size and invalidates the layout when the template supplies the progress visuals,
    /// because a reused template may have received new scope resources before the control was attached. Derived
    /// overrides must call the base member.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (HasTemplateProgressVisuals)
        {
            // Orientation and dimensions may have changed while this tree was detached.
            NotifyOrientationChanged();
            NotifyLineMetricsChanged();
            UpdateEffectiveSizeTypeFromExplicitDimension();
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        UpdateEffectiveSizeTypeFromExplicitDimension();
        _progressInfoSizeDirty = false;
        _extraInfoSize = CalculateExtraInfoSize(FontSize);
        NotifyOrientationChanged();
    }

    private protected void UpdateEffectiveSizeTypeFromExplicitDimension()
    {
        var size = Orientation == Orientation.Horizontal ? Height : Width;
        EffectiveSizeType = double.IsNaN(size) ? SizeType : CalculateEffectiveSizeType(size);
    }

    /// <summary>
    /// Recalculates the info area size and invalidates the layout after custom progress info content is set or
    /// cleared. Derived overrides must call the base member.
    /// </summary>
    protected override void OnProgressInfoContentChanged()
    {
        base.OnProgressInfoContentChanged();
        _progressInfoSizeDirty = false;
        _extraInfoSize = CalculateExtraInfoSize(FontSize);
        InvalidateMeasure();
        InvalidateArrange();
    }

    private bool _progressInfoSizeDirty;

    /// <summary>
    /// Registers properties whose changes require a new measurement of the information area.
    /// Call this once from the static constructor of the derived control.
    /// </summary>
    protected static void AffectsProgressInfoSize<T>(params AvaloniaProperty[] properties) where T : AbstractLineProgress
    {
        foreach (var property in properties)
        {
            property.Changed.AddClassHandler<T>(static (control, _) => control.InvalidateProgressInfoSize());
        }
    }

    /// <summary>
    /// Requests an updated information size and track layout. Changes before the next measure pass are combined.
    /// </summary>
    protected void InvalidateProgressInfoSize()
    {
        _progressInfoSizeDirty = true;
        InvalidateMeasure();
    }

    /// <summary>
    /// Measures the control. When custom progress info content is set, the info area size is refreshed first, so
    /// that the layout uses the current size of that content.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (_progressInfoSizeDirty)
        {
            NotifyLineMetricsChanged();
            UpdateEffectiveSizeTypeFromExplicitDimension();
        }
        else if (ProgressInfoContent is not null)
        {
            RefreshProgressInfoContentSize();
        }

        return base.MeasureOverride(availableSize);
    }

    /// <summary>
    /// Recalculates the size of the info area, so that the layout follows the current size of custom progress
    /// info content.
    /// </summary>
    /// <remarks>
    /// The base class calls it from <see cref="MeasureOverride" /> before measuring, but only while
    /// <see cref="AbstractProgressBar.ProgressInfoContent" /> is set, because custom content can change its
    /// size after it was set. An override must call the base member.
    /// </remarks>
    private protected virtual void RefreshProgressInfoContentSize()
    {
        _progressInfoSizeDirty = false;
        _extraInfoSize = CalculateExtraInfoSize(FontSize);
    }

    /// <summary>
    /// Updates the <c>vertical</c> and <c>horizontal</c> pseudo classes from <see cref="Orientation" />. It is called
    /// after a template is applied and when <see cref="Orientation" /> changes while the control is attached to a
    /// visual tree. Derived overrides must call the base member.
    /// </summary>
    protected virtual void NotifyOrientationChanged()
    {
        UpdatePseudoClasses();
    }
}
