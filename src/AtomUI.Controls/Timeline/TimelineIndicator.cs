using System.Globalization;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

[TemplatePart("PART_Layout", typeof(TimelineIndicatorPanel))]
[TemplatePart("PART_Rail", typeof(Border))]
[TemplatePart("PART_Dot", typeof(Border))]
[TemplatePart("PART_IconHost", typeof(Border))]
[TemplatePart("PART_IconPresenter", typeof(IconTemplatePresenter))]
internal sealed class TimelineIndicator : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<TimelineIndicator>();

    public static readonly StyledProperty<IIconTemplate?> IndicatorIconTemplateProperty =
        AvaloniaProperty.Register<TimelineIndicator, IIconTemplate?>(nameof(IndicatorIconTemplate));

    public static readonly StyledProperty<IBrush?> IndicatorColorProperty =
        AvaloniaProperty.Register<TimelineIndicator, IBrush?>(nameof(IndicatorColor));

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public IIconTemplate? IndicatorIconTemplate
    {
        get => GetValue(IndicatorIconTemplateProperty);
        set => SetValue(IndicatorIconTemplateProperty, value);
    }

    public IBrush? IndicatorColor
    {
        get => GetValue(IndicatorColorProperty);
        set => SetValue(IndicatorColorProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> RelativeLineHeightProperty =
        AvaloniaProperty.Register<TimelineIndicator, double>(nameof(RelativeLineHeight));

    internal static readonly StyledProperty<TimelineIndicatorTokenResourceKeys?> IndicatorTokenResourceKeysProperty =
        AvaloniaProperty.Register<TimelineIndicator, TimelineIndicatorTokenResourceKeys?>(nameof(IndicatorTokenResourceKeys));

    internal static readonly DirectProperty<TimelineIndicator, bool> IsFirstProperty =
        AvaloniaProperty.RegisterDirect<TimelineIndicator, bool>(nameof(IsFirst),
            o => o.IsFirst,
            (o, v) => o.IsFirst = v);

    internal static readonly DirectProperty<TimelineIndicator, bool> IsLastProperty =
        AvaloniaProperty.RegisterDirect<TimelineIndicator, bool>(nameof(IsLast),
            o => o.IsLast,
            (o, v) => o.IsLast = v);

    internal static readonly DirectProperty<TimelineIndicator, double> IndicatorMinHeightProperty =
        AvaloniaProperty.RegisterDirect<TimelineIndicator, double>(nameof(IndicatorMinHeight),
            o => o.IndicatorMinHeight,
            (o, v) => o.IndicatorMinHeight = v);

    internal static readonly StyledProperty<IBrush?> DefaultIndicatorColorProperty =
        AvaloniaProperty.Register<TimelineIndicator, IBrush?>(nameof(DefaultIndicatorColor));

    // The item color takes precedence over the theme's default for the dot and icon.
    internal static readonly DirectProperty<TimelineIndicator, IBrush?> EffectiveIndicatorColorProperty =
        AvaloniaProperty.RegisterDirect<TimelineIndicator, IBrush?>(nameof(EffectiveIndicatorColor),
            o => o.EffectiveIndicatorColor);

    internal static readonly StyledProperty<double> IndicatorDotBorderWidthProperty =
        AvaloniaProperty.Register<TimelineIndicator, double>(nameof(IndicatorDotBorderWidth));

    internal static readonly StyledProperty<IBrush?> IndicatorTailColorProperty =
        AvaloniaProperty.Register<TimelineIndicator, IBrush?>(nameof(IndicatorTailColor));

    internal static readonly StyledProperty<double> IndicatorTailWidthProperty =
        AvaloniaProperty.Register<TimelineIndicator, double>(nameof(IndicatorTailWidth));

    internal static readonly StyledProperty<double> IndicatorDotSizeProperty =
        AvaloniaProperty.Register<TimelineIndicator, double>(nameof(IndicatorDotSize));

    internal static readonly DirectProperty<TimelineIndicator, Thickness> DotThicknessProperty =
        AvaloniaProperty.RegisterDirect<TimelineIndicator, Thickness>(nameof(DotThickness), o => o.DotThickness);

    internal static readonly DirectProperty<TimelineIndicator, CornerRadius> DotRadiusProperty =
        AvaloniaProperty.RegisterDirect<TimelineIndicator, CornerRadius>(nameof(DotRadius), o => o.DotRadius);

    internal double RelativeLineHeight
    {
        get => GetValue(RelativeLineHeightProperty);
        set => SetValue(RelativeLineHeightProperty, value);
    }

    /// <summary>
    /// The resource keys of the two Timeline Tokens that give the indicator its defaults: the line-height ratio
    /// behind <see cref="IndicatorMinHeight" /> and the node color behind <see cref="EffectiveIndicatorColor" />.
    /// While this is set, the indicator subscribes to both Tokens. <see langword="null" /> removes the
    /// subscription, so <see cref="IndicatorMinHeight" /> follows <see cref="RelativeLineHeight" /> and the fallback
    /// color is <see cref="DefaultIndicatorColor" />. An explicitly set <see cref="RelativeLineHeight" /> or
    /// <see cref="DefaultIndicatorColor" /> wins over the Token value. The built-in theme assigns
    /// <c>TimelineIndicatorResources.IndicatorTokenResourceKeys</c>.
    /// </summary>
    internal TimelineIndicatorTokenResourceKeys? IndicatorTokenResourceKeys
    {
        get => GetValue(IndicatorTokenResourceKeysProperty);
        set => SetValue(IndicatorTokenResourceKeysProperty, value);
    }

    private bool _isFirst;

    /// <summary>
    /// Whether the owning timeline item is the first of the visible items. The timeline assigns the value to the
    /// item and the item's template forwards it. In a horizontal timeline the rail of the first item starts at its
    /// own node instead of the item edge; in a vertical one the value changes nothing in the rail. A change
    /// invalidates the arrangement of its parts.
    /// </summary>
    internal bool IsFirst
    {
        get => _isFirst;
        set => SetAndRaise(IsFirstProperty, ref _isFirst, value);
    }

    private bool _isLast;

    /// <summary>
    /// Whether the owning timeline item is the last of the visible items. The timeline assigns the value to the
    /// item and the item's template forwards it. In a horizontal timeline the rail of the last item ends at its own
    /// node instead of the item edge; in a vertical one the last item draws no rail. A change invalidates the
    /// arrangement of its parts.
    /// </summary>
    internal bool IsLast
    {
        get => _isLast;
        set => SetAndRaise(IsLastProperty, ref _isLast, value);
    }

    private double _indicatorMinHeight;

    internal double IndicatorMinHeight
    {
        get => _indicatorMinHeight;
        set => SetAndRaise(IndicatorMinHeightProperty, ref _indicatorMinHeight, value);
    }

    internal IBrush? DefaultIndicatorColor
    {
        get => GetValue(DefaultIndicatorColorProperty);
        set => SetValue(DefaultIndicatorColorProperty, value);
    }

    private IBrush? _effectiveIndicatorColor;

    /// <summary>
    /// Brush of the node ring (<c>PART_Dot</c>) and of the indicator icon: <see cref="IndicatorColor" /> when that
    /// is set, otherwise <see cref="DefaultIndicatorColor" />. While <see cref="IndicatorTokenResourceKeys" /> is
    /// set and <see cref="DefaultIndicatorColor" /> is not, the node color of its Token takes the place of that
    /// fallback. The value is <see langword="null" />, the default, while none of them supplies a brush.
    /// </summary>
    internal IBrush? EffectiveIndicatorColor
    {
        get => _effectiveIndicatorColor;
        private set => SetAndRaise(EffectiveIndicatorColorProperty, ref _effectiveIndicatorColor, value);
    }

    internal double IndicatorDotBorderWidth
    {
        get => GetValue(IndicatorDotBorderWidthProperty);
        set => SetValue(IndicatorDotBorderWidthProperty, value);
    }

    internal IBrush? IndicatorTailColor
    {
        get => GetValue(IndicatorTailColorProperty);
        set => SetValue(IndicatorTailColorProperty, value);
    }

    internal double IndicatorTailWidth
    {
        get => GetValue(IndicatorTailWidthProperty);
        set => SetValue(IndicatorTailWidthProperty, value);
    }

    internal double IndicatorDotSize
    {
        get => GetValue(IndicatorDotSizeProperty);
        set => SetValue(IndicatorDotSizeProperty, value);
    }

    private Thickness _dotThickness;
    internal Thickness DotThickness
    {
        get => _dotThickness;
        private set => SetAndRaise(DotThicknessProperty, ref _dotThickness, value);
    }

    private CornerRadius _dotRadius;
    internal CornerRadius DotRadius
    {
        get => _dotRadius;
        private set => SetAndRaise(DotRadiusProperty, ref _dotRadius, value);
    }

    #endregion

    #region 内部协作 API

    internal void SetNextNodeOffset(double offset)
    {
        if (!_nextNodeOffset.Equals(offset))
        {
            _nextNodeOffset = offset;
            _layout?.InvalidateArrange();
        }
    }

    internal double? NodeTopIn(Visual panel) => Node?.TranslatePoint(default, panel)?.Y;

    internal void ArrangeParts(Size size)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        var node = Node;
        if (node is null)
        {
            return;
        }

        var box = IndicatorDotSize + IndicatorDotBorderWidth;
        var glyph = IndicatorIconTemplate is null ? new Size(box, box) : node.DesiredSize;
        var centerX = size.Width / 2;
        var centerY = horizontal ? size.Height / 2 : IndicatorMinHeight / 2;
        if (!horizontal && IndicatorIconTemplate is null)
        {
            centerY -= 1;
        }
        node.Arrange(new Rect(centerX - glyph.Width / 2, centerY - glyph.Height / 2, glyph.Width, glyph.Height));

        // A template change can arrange just the glyph after the stack has read
        // its old bounds. Request a second pass only if that edge actually moved.
        if (!horizontal && _nodeTop is { } previous && !previous.Equals(node.Bounds.Top) &&
            TemplatedParent is AbstractTimelineItem item)
        {
            (item.GetVisualParent() as TimelineStackPanel)?.InvalidateArrange();
        }
        _nodeTop = node.Bounds.Top;

        if (_rail is null)
        {
            return;
        }
        var width = IndicatorTailWidth;
        if (horizontal)
        {
            // Round the first segment's start before subtracting it from the shared edge.
            // Two half-pixel values rounded independently can extend it into the next slot.
            var edge = UseLayoutRounding ? LayoutHelper.RoundLayoutValue(centerX, LayoutHelper.GetLayoutScale(this)) : centerX;
            var left = IsFirst ? edge : 0;
            var right = IsLast ? edge : size.Width;
            _rail.Arrange(new Rect(left, centerY - width / 2, Math.Max(0, right - left), width));
        }
        else
        {
            var top = node.Bounds.Bottom;
            var height = IsLast ? 0 : Math.Max(0, size.Height + _nextNodeOffset - top);
            _rail.Arrange(new Rect(centerX - width / 2, top, width, height));
        }
    }

    #endregion

    private const string IconPresentPC = ":icon-present";
    private OwnerTokenSet? _defaultTokens;
    private double _themeLineHeightRatio;
    private IBrush? _themeIndicatorColor;
    private double _nextNodeOffset;
    private double? _nodeTop;
    private TimelineIndicatorPanel? _layout;
    private Border? _rail;
    private Border? _dot;
    private Border? _iconHost;
    private Border? Node => IndicatorIconTemplate is null ? _dot : _iconHost;

    static TimelineIndicator()
    {
        OrientationProperty.OverrideDefaultValue<TimelineIndicator>(Orientation.Vertical);
        // The rail has to extend past the bottom edge of the indicator to the top edge of the next item's node. The
        // TemplatedControl default of ClipToBounds=true would cut that part of the rail off.
        ClipToBoundsProperty.OverrideDefaultValue<TimelineIndicator>(false);
        AffectsMeasure<TimelineIndicator>(OrientationProperty, IndicatorIconTemplateProperty, IndicatorMinHeightProperty);
        TextElement.FontSizeProperty.Changed.AddClassHandler<TimelineIndicator>((indicator, _) => indicator.UpdateIndicatorMinHeight());
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateIndicatorColor();
        _layout = e.NameScope.Find<TimelineIndicatorPanel>("PART_Layout");
        _rail = e.NameScope.Find<Border>("PART_Rail");
        _dot = e.NameScope.Find<Border>("PART_Dot");
        _iconHost = e.NameScope.Find<Border>("PART_IconHost");
        UpdatePseudoClasses();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IndicatorTokenResourceKeysProperty)
        {
            UpdateIndicatorDefaultsTokenSubscription();
        }
        else if (change.Property == IndicatorColorProperty || change.Property == DefaultIndicatorColorProperty)
        {
            UpdateIndicatorColor();
        }
        else if (change.Property == RelativeLineHeightProperty)
        {
            UpdateIndicatorMinHeight();
        }
        else if (change.Property == IndicatorIconTemplateProperty)
        {
            UpdatePseudoClasses();
        }
        else if (change.Property == IndicatorDotSizeProperty || change.Property == IndicatorDotBorderWidthProperty)
        {
            DotThickness = new Thickness(IndicatorDotBorderWidth);
            DotRadius = new CornerRadius((IndicatorDotSize + IndicatorDotBorderWidth) / 2);
        }

        if (change.Property == IsFirstProperty || change.Property == IsLastProperty ||
            change.Property == OrientationProperty || change.Property == IndicatorTailWidthProperty)
        {
            _layout?.InvalidateArrange();
        }
        else if (change.Property == IndicatorMinHeightProperty || change.Property == IndicatorIconTemplateProperty ||
                 change.Property == IndicatorDotSizeProperty || change.Property == IndicatorDotBorderWidthProperty)
        {
            _layout?.InvalidateArrange();
        }
    }

    private void UpdateIndicatorDefaultsTokenSubscription()
    {
        _defaultTokens?.Dispose();
        _defaultTokens = null;
        if (IndicatorTokenResourceKeys is { } keys)
        {
            _defaultTokens = new OwnerTokenSet(this, 2, RefreshIndicatorDefaults);
            _defaultTokens.SetResourceKey(0, keys.LineHeightRatio);
            _defaultTokens.SetResourceKey(1, keys.NodeColor);
        }
        RefreshIndicatorDefaults();
    }

    private void RefreshIndicatorDefaults()
    {
        _themeLineHeightRatio = ReadLineHeightRatio(_defaultTokens?.GetValue(0));
        _themeIndicatorColor = _defaultTokens?.GetValue(1) switch
        {
            IBrush brush => brush,
            Color color => new ImmutableSolidColorBrush(color),
            var value when ReferenceEquals(value, BindingOperations.DoNothing) => _themeIndicatorColor,
            _ => null
        };
        UpdateIndicatorMinHeight();
        UpdateIndicatorColor();
    }

    private double ReadLineHeightRatio(object? value)
    {
        if (value is double ratio)
        {
            return ratio;
        }
        if (ReferenceEquals(value, BindingOperations.DoNothing))
        {
            return _themeLineHeightRatio;
        }
        try
        {
            return value is IConvertible convertible ? convertible.ToDouble(CultureInfo.CurrentCulture) : 0;
        }
        catch (Exception error) when (error is FormatException or InvalidCastException or OverflowException)
        {
            return 0;
        }
    }

    private void UpdateIndicatorMinHeight()
    {
        var ratio = _defaultTokens is null || IsSet(RelativeLineHeightProperty) ? RelativeLineHeight : _themeLineHeightRatio;
        IndicatorMinHeight = ratio * TextElement.GetFontSize(this);
    }

    private void UpdateIndicatorColor()
    {
        var fallback = _defaultTokens is null || IsSet(DefaultIndicatorColorProperty) ? DefaultIndicatorColor : _themeIndicatorColor;
        EffectiveIndicatorColor = IndicatorColor ?? fallback;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(IconPresentPC, IndicatorIconTemplate != null);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size   = base.MeasureOverride(availableSize);
        var height = Math.Max(size.Height, IndicatorMinHeight);
        return new Size(size.Width, height);
    }
}

internal sealed class TimelineIndicatorPanel : Panel
{
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (TemplatedParent is TimelineIndicator indicator)
        {
            indicator.ArrangeParts(finalSize);
            return finalSize;
        }
        return base.ArrangeOverride(finalSize);
    }
}

/// <summary>
/// The resource keys of the Timeline tokens that <see cref="TimelineIndicator" /> reads as its default
/// line-height ratio and node color. The Timeline theme in AtomUI.Desktop.Controls assigns the pair to
/// <see cref="TimelineIndicator.IndicatorTokenResourceKeys" />. When that property is <see langword="null" />,
/// the indicator reads no theme value and uses <c>RelativeLineHeight</c>.
/// </summary>
internal sealed record TimelineIndicatorTokenResourceKeys(object LineHeightRatio, object NodeColor);
