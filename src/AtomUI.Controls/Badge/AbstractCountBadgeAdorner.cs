using AtomUI.Animations;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of the count badge indicator, the small label that shows a count at a corner of another control;
/// <c>CountBadgeAdorner</c> in AtomUI.Desktop.Controls derives from it.
/// </summary>
/// <remarks>
/// The indicator surface is <c>PART_IndicatorSurface</c> and the content presenter is <c>PART_ContentPresenter</c>.
/// The indicator shows <c>Content</c> when it is set, otherwise the count text. <c>AbstractCountBadge</c> creates
/// the indicator through <c>AbstractCountBadge.CreateBadgeAdorner</c>, which the concrete badge overrides.
/// </remarks>
[TemplatePart("PART_IndicatorSurface", typeof(Control))]
[TemplatePart("PART_ContentPresenter", typeof(ContentPresenter))]
internal abstract class AbstractCountBadgeAdorner : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<IBrush?> BadgeColorProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, IBrush?>(
            nameof(BadgeColor));

    /// <summary>
    /// The label the badge fitted together with an instance <see cref="BadgeColor" />, or <see langword="null" />
    /// for the theme foreground. The theme foreground binding uses it unless the label token is set explicitly.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> InstanceLabelColorProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, IBrush?>(nameof(InstanceLabelColor));

    public static readonly StyledProperty<Point> OffsetProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, Point>(
            nameof(Offset));

    public static readonly StyledProperty<int> OverflowCountProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, int>(nameof(OverflowCount));

    public static readonly StyledProperty<CountBadgeSize> SizeProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, CountBadgeSize>(
            nameof(Size));
    
    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, object?>(nameof(Content));

    public static readonly StyledProperty<bool> IsBorderedProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, bool>(nameof(IsBordered), true);

    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<AbstractCountBadgeAdorner>();

    public IBrush? BadgeColor
    {
        get => GetValue(BadgeColorProperty);
        set => SetValue(BadgeColorProperty, value);
    }

    internal IBrush? InstanceLabelColor
    {
        get => GetValue(InstanceLabelColorProperty);
        set => SetValue(InstanceLabelColorProperty, value);
    }

    public Point Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    public int OverflowCount
    {
        get => GetValue(OverflowCountProperty);
        set => SetValue(OverflowCountProperty, value);
    }

    public CountBadgeSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }
    
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<AbstractCountBadgeAdorner, bool> IsAdornerModeProperty =
        AvaloniaProperty.RegisterDirect<AbstractCountBadgeAdorner, bool>(
            nameof(IsAdornerMode),
            o => o.IsAdornerMode,
            (o, v) => o.IsAdornerMode = v);

    /// <summary>
    /// Identifies the <see cref="IndicatorShadows" /> property.
    /// </summary>
    internal static readonly DirectProperty<AbstractCountBadgeAdorner, BoxShadows> IndicatorShadowsProperty =
        AvaloniaProperty.RegisterDirect<AbstractCountBadgeAdorner, BoxShadows>(
            nameof(IndicatorShadows),
            o => o.IndicatorShadows,
            (o, v) => o.IndicatorShadows = v);

    internal static readonly DirectProperty<AbstractCountBadgeAdorner, string?> CountTextProperty =
        AvaloniaProperty.RegisterDirect<AbstractCountBadgeAdorner, string?>(
            nameof(CountText),
            o => o.CountText,
            (o, v) => o.CountText = v);

    internal static readonly DirectProperty<AbstractCountBadgeAdorner, object?> PresentedContentProperty =
        AvaloniaProperty.RegisterDirect<AbstractCountBadgeAdorner, object?>(
            nameof(PresentedContent),
            o => o.PresentedContent);

    internal static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, int>(
            nameof(Count));

    internal static readonly StyledProperty<IBrush?> BadgeShadowColorProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, IBrush?>(
            nameof(BadgeShadowColor));

    internal static readonly StyledProperty<double> BadgeShadowSizeProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, double>(
            nameof(BadgeShadowSize));

    internal static readonly StyledProperty<BadgeShadowTokenResourceKeys?> ShadowTokenResourceKeysProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, BadgeShadowTokenResourceKeys?>(nameof(ShadowTokenResourceKeys));

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty
        = MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractCountBadgeAdorner>();

    internal static readonly StyledProperty<AbstractMotion?> ShowMotionProperty =
        AbstractCountBadge.ShowMotionProperty.AddOwner<AbstractCountBadgeAdorner>();

    internal static readonly StyledProperty<AbstractMotion?> HideMotionProperty =
        AbstractCountBadge.HideMotionProperty.AddOwner<AbstractCountBadgeAdorner>();

    // The show motion of the design language, set by the theme.
    internal AbstractMotion? ShowMotion
    {
        get => GetValue(ShowMotionProperty);
        set => SetValue(ShowMotionProperty, value);
    }

    // The hide motion of the design language, set by the theme.
    internal AbstractMotion? HideMotion
    {
        get => GetValue(HideMotionProperty);
        set => SetValue(HideMotionProperty, value);
    }

    // The badge that owns the indicator. A motion it sets, null included, replaces the motion of the theme; it is read
    // when the motion plays, so setting null, which raises no change, still applies.
    internal AvaloniaObject? MotionSource { get; set; }

    private AbstractMotion? EffectiveMotion(bool visible)
    {
        var property = visible ? AbstractCountBadge.ShowMotionProperty : AbstractCountBadge.HideMotionProperty;
        if (MotionSource is { } source && source.IsSet(property))
        {
            return source.GetValue(property);
        }

        return visible ? ShowMotion : HideMotion;
    }

    private bool _isAdornerMode;

    /// <summary>
    /// Whether the indicator is shown over another control, at its corner. With <see langword="true" /> the theme
    /// aligns the indicator content to the top-right of the surface <c>PART_IndicatorSurface</c>, and the control
    /// arranges the surface so that it is centered on the top-right corner of the area it is laid out in, moved by
    /// <see cref="Offset" />. With <see langword="false" />, the default, the template arranges the surface. This
    /// class does not set the value.
    /// </summary>
    internal bool IsAdornerMode
    {
        get => _isAdornerMode;
        set => SetAndRaise(IsAdornerModeProperty, ref _isAdornerMode, value);
    }

    private BoxShadows _indicatorShadows;

    /// <summary>
    /// The ring around the indicator, computed from <see cref="BadgeShadowColor" /> and
    /// <see cref="BadgeShadowSize" />; it is empty while <see cref="IsBordered" /> is
    /// <see langword="false" />. The theme binds the box shadow of the indicator border to it.
    /// </summary>
    internal BoxShadows IndicatorShadows
    {
        get => _indicatorShadows;
        set => SetAndRaise(IndicatorShadowsProperty, ref _indicatorShadows, value);
    }

    private object? _presentedContent;

    /// <summary>
    /// The content that the template presents inside the indicator: <see cref="Content" /> when it is set, otherwise
    /// the count text (<see cref="CountText" />). The control updates it when either of them changes.
    /// </summary>
    internal object? PresentedContent => _presentedContent;

    private string? _countText;

    internal string? CountText
    {
        get => _countText;
        set
        {
            if (SetAndRaise(CountTextProperty, ref _countText, value))
            {
                UpdatePresentedContent();
            }
        }
    }

    internal IBrush? BadgeShadowColor
    {
        get => GetValue(BadgeShadowColorProperty);
        set => SetValue(BadgeShadowColorProperty, value);
    }

    internal double BadgeShadowSize
    {
        get => GetValue(BadgeShadowSizeProperty);
        set => SetValue(BadgeShadowSizeProperty, value);
    }

    /// <summary>
    /// The Token resource keys of the color and the size of the ring around the indicator. The theme sets it. While
    /// the indicator is attached to a visual tree, it observes these Tokens, and a change of one of them recomputes
    /// <see cref="IndicatorShadows" />. <see langword="null" /> ends the observation.
    /// </summary>
    internal BadgeShadowTokenResourceKeys? ShadowTokenResourceKeys
    {
        get => GetValue(ShadowTokenResourceKeysProperty);
        set => SetValue(ShadowTokenResourceKeysProperty, value);
    }

    private OwnerTokenSet? _shadowTokens;

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    private Control? _indicator;
    private readonly BadgeMotionSession _motion;
    private bool _preserveCountTextForHide;

    protected AbstractCountBadgeAdorner()
    {
        _motion = new BadgeMotionSession(this, EffectiveMotion);
    }

    static AbstractCountBadgeAdorner()
    {
        AffectsMeasure<AbstractCountBadgeAdorner>(OverflowCountProperty,
            SizeProperty,
            CountTextProperty,
            IsAdornerModeProperty,
            CornerRadiusProperty);
        AffectsRender<AbstractCountBadgeAdorner>(BadgeColorProperty, OffsetProperty);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _indicator = e.NameScope.Find<Control>("PART_IndicatorSurface");
        _motion.SetTarget(_indicator);
        BuildBoxShadow();
        BuildCountText();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _motion.TryStart();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateShadowTokenSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _shadowTokens?.Dispose();
        _shadowTokens = null;
        base.OnDetachedFromVisualTree(e);
        _motion.Detach();
    }

    private void UpdatePresentedContent()
    {
        SetAndRaise(PresentedContentProperty, ref _presentedContent, Content ?? _countText);
    }

    private void UpdateShadowTokenSubscription()
    {
        _shadowTokens?.Dispose();
        _shadowTokens = ShadowTokenResourceKeys?.Observe(this, BuildBoxShadow);
        BuildBoxShadow();
    }

    private void BuildBoxShadow()
    {
        // The border ring is rendered as a shadow; without a border there is nothing to draw.
        if (!IsBordered)
        {
            IndicatorShadows = default;
        }
        else if (BadgeShadowTokenResourceKeys.TryRead(this, _shadowTokens, BadgeShadowColorProperty, BadgeShadowSizeProperty, out var shadow))
        {
            IndicatorShadows = shadow;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsMotionEnabledProperty || change.Property == MotionDurationProperty)
        {
            _motion.UpdateConfiguration(IsMotionEnabled, MotionDuration);
        }

        if (change.Property == ShadowTokenResourceKeysProperty && this.IsAttachedToVisualTree())
        {
            UpdateShadowTokenSubscription();
        }
        else if (change.Property == BadgeShadowSizeProperty ||
            change.Property == BadgeShadowColorProperty ||
            change.Property == IsBorderedProperty)
        {
            BuildBoxShadow();
        }

        if (change.Property == ContentProperty)
        {
            UpdatePresentedContent();
        }

        if (change.Property == CountProperty || change.Property == OverflowCountProperty)
        {
            if (change.Property == CountProperty && _preserveCountTextForHide)
            {
                _preserveCountTextForHide = false;
                return;
            }

            BuildCountText();
        }
    }

    private void BuildCountText()
    {
        CountText = Count > OverflowCount ? $"{OverflowCount}+" : $"{Count}";
    }

    internal void PreserveCountTextForHide()
    {
        _preserveCountTextForHide = true;
    }

    internal void RefreshCountText()
    {
        _preserveCountTextForHide = false;
        BuildCountText();
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (IsAdornerMode && _indicator is not null)
        {
            var offsetX       = Offset.X;
            var offsetY       = Offset.Y;
            var indicatorSize = _indicator.DesiredSize;
            offsetX += finalSize.Width - indicatorSize.Width / 2;
            offsetY -= indicatorSize.Height / 2;
            _indicator.Arrange(new Rect(new Point(offsetX, offsetY), indicatorSize));
        }

        return size;
    }

    internal void ApplyToTarget(AdornerLayer? adornerLayer, Control adorned, Action? onShowReady = null)
    {
        if (adornerLayer is not null &&
            (!adornerLayer.Children.Contains(this) || !ReferenceEquals(AdornerLayer.GetAdornedElement(this), adorned)))
        {
            DetachFromAdornerLayer(adornerLayer);

            AdornerLayer.SetAdornedElement(this, adorned);
            AdornerLayer.SetIsClipEnabled(this, true);
            ((ISetLogicalParent)this).SetParent(adorned);
            adornerLayer.Children.Add(this);
        }

        _motion.Show(IsMotionEnabled && EffectiveMotion(true) is not null, MotionDuration, onShowReady);
    }

    internal void DetachFromTarget(AdornerLayer? adornerLayer,
                                   bool enableMotion = true,
                                   Action? onDetachCompleted = null)
    {
        _motion.Hide(enableMotion && IsMotionEnabled && EffectiveMotion(false) is not null, MotionDuration, () =>
        {
            DetachFromAdornerLayer(adornerLayer);
            onDetachCompleted?.Invoke();
        });
    }

    private void DetachFromAdornerLayer(AdornerLayer? adornerLayer)
    {
        // Clear the association while the layer can still update the existing composition visual. Removing the
        // visual first leaves its old adorned visual reference alive after the public property has been cleared.
        AdornerLayer.SetAdornedElement(this, null);
        adornerLayer?.Children.Remove(this);
        if (((ILogical)this).LogicalParent is not null)
        {
            ((ISetLogicalParent)this).SetParent(null);
        }
    }
}
