using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// The corner of the decorated target that a ribbon hangs over.
/// </summary>
public enum RibbonBadgePlacement
{
    /// <summary>
    /// The ribbon hangs over the leading top corner of the target.
    /// </summary>
    Start,
    /// <summary>
    /// The ribbon hangs over the trailing top corner of the target. This is the default placement.
    /// </summary>
    End
}

/// <summary>
/// Base class of badges that show a label on a coloured ribbon with a folded corner. The ribbon hangs over a top
/// corner of a <see cref="DecoratedTarget" />, or stands alone without one. Derived classes create the ribbon
/// in <c>CreateBadgeAdorner</c>.
/// </summary>
public abstract class AbstractRibbonBadge : Control
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="DecoratedTarget" /> property.
    /// </summary>
    public static readonly StyledProperty<Control?> DecoratedTargetProperty =
        AvaloniaProperty.Register<AbstractRibbonBadge, Control?>(nameof(DecoratedTarget));

    /// <summary>
    /// Identifies the <see cref="RibbonColor" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> RibbonColorProperty =
        AvaloniaProperty.Register<AbstractRibbonBadge, string?>(nameof(RibbonColor));

    /// <summary>
    /// Identifies the <see cref="Offset" /> property.
    /// </summary>
    public static readonly StyledProperty<Point> OffsetProperty =
        AvaloniaProperty.Register<AbstractRibbonBadge, Point>(nameof(Offset));

    /// <summary>
    /// Identifies the <see cref="Text" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<AbstractRibbonBadge, string?>(nameof(Text));

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<RibbonBadgePlacement> PlacementProperty =
        AvaloniaProperty.Register<AbstractRibbonBadge, RibbonBadgePlacement>(
            nameof(Placement),
            RibbonBadgePlacement.End);

    /// <summary>
    /// Identifies the <see cref="IsBadgeVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBadgeVisibleProperty =
        AvaloniaProperty.Register<AbstractRibbonBadge, bool>(nameof(IsBadgeVisible), true);

    /// <summary>
    /// Identifies the read-only <see cref="IsEffectiveBadgeVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractRibbonBadge, bool> IsEffectiveBadgeVisibleProperty =
        AvaloniaProperty.RegisterDirect<AbstractRibbonBadge, bool>(nameof(IsEffectiveBadgeVisible),
            owner => owner.IsEffectiveBadgeVisible);

    /// <summary>
    /// The control that the ribbon decorates. It becomes the badge's child, receives the whole layout slot and decides
    /// the badge's size; the ribbon is laid over it.
    /// When it is <see langword="null" />, the badge shows the ribbon alone and is sized to the ribbon.
    /// </summary>
    [Content]
    public Control? DecoratedTarget
    {
        get => GetValue(DecoratedTargetProperty);
        set => SetValue(DecoratedTargetProperty, value);
    }

    /// <summary>
    /// Background of the ribbon body; the fold below it uses a darkened shade of the same color. The value is a
    /// preset color name such as <c>Pink</c> or <c>Cyan</c>, a status color name, or a color string that
    /// <c>Color.TryParse</c> accepts. Preset names resolve to the palette of the current theme.
    /// <see langword="null" />, an empty string or an unknown value makes the ribbon use the theme's primary color.
    /// </summary>
    public string? RibbonColor
    {
        get => GetValue(RibbonColorProperty);
        set => SetValue(RibbonColorProperty, value);
    }

    /// <summary>
    /// Additional shift of the ribbon from its default position at the target's corner, in device-independent pixels.
    /// A positive <c>X</c> moves the ribbon right and a positive <c>Y</c> moves it down. It applies only when
    /// <see cref="DecoratedTarget" /> is set.
    /// </summary>
    public Point Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    /// <summary>
    /// The label shown on the ribbon body. The body is sized to fit the label.
    /// <see langword="null" /> leaves the body without a label.
    /// </summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// The corner of <see cref="DecoratedTarget" /> that the ribbon hangs over. The default is
    /// <see cref="RibbonBadgePlacement.End" />. Without a target it only selects which end of the ribbon body carries
    /// the fold.
    /// </summary>
    public RibbonBadgePlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Shows or hides the ribbon while a <see cref="DecoratedTarget" /> stays in place. The default is
    /// <see langword="true" />. Without a target, hiding the ribbon removes its size contribution.
    /// The caller controls <see cref="Visual.IsVisible" /> independently.
    /// </summary>
    public bool IsBadgeVisible
    {
        get => GetValue(IsBadgeVisibleProperty);
        set => SetValue(IsBadgeVisibleProperty, value);
    }

    private bool _isEffectiveBadgeVisible;

    /// <summary>
    /// Whether the indicator should be visible given its content, target and current visual host.
    /// This becomes false as soon as hiding starts.
    /// </summary>
    public bool IsEffectiveBadgeVisible
    {
        get => _isEffectiveBadgeVisible;
        private set => SetAndRaise(IsEffectiveBadgeVisibleProperty, ref _isEffectiveBadgeVisible, value);
    }

    #endregion

    private AncestorVisibilityTracker? _visibility;
    private AbstractRibbonBadgeAdorner? _ribbon;
    private InstanceSurfaceTracker? _colors;

    private protected AbstractRibbonBadge()
    {
    }

    static AbstractRibbonBadge()
    {
        HorizontalAlignmentProperty.OverrideDefaultValue<AbstractRibbonBadge>(Avalonia.Layout.HorizontalAlignment.Left);
        VerticalAlignmentProperty.OverrideDefaultValue<AbstractRibbonBadge>(Avalonia.Layout.VerticalAlignment.Top);
    }

    /// <summary>
    /// Creates an unattached ribbon. The badge places it above the target and removes it when hidden.
    /// </summary>
    private protected abstract AbstractRibbonBadgeAdorner CreateBadgeAdorner();

    /// <summary>
    /// The foreground token used to fit the ribbon label to an instance fill.
    /// A <see langword="null" /> key uses the default solid label foreground.
    /// </summary>
    private protected virtual object? LabelTokenKey => null;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        TrackVisibility();
        UpdateRibbon();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _visibility?.Dispose();
        _visibility = null;
        IsEffectiveBadgeVisible = false;
        RemoveRibbon();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DecoratedTargetProperty)
        {
            if (change.GetOldValue<Control?>() is { } old)
            {
                VisualChildren.Remove(old);
                LogicalChildren.Remove(old);
            }
            if (DecoratedTarget is { } target)
            {
                // The ribbon must paint above the target even when the target changes after attachment.
                LogicalChildren.Insert(0, target);
                VisualChildren.Insert(0, target);
            }
            if (_ribbon is not null)
            {
                _ribbon.IsAdornerMode = DecoratedTarget is not null;
            }
            InvalidateMeasure();
            if (this.IsAttachedToVisualTree())
            {
                TrackVisibility();
                UpdateRibbon();
            }
        }
        else if (change.Property == IsBadgeVisibleProperty)
        {
            UpdateRibbon();
        }
        else if (_ribbon is not null)
        {
            if (change.Property == RibbonColorProperty || change.Property == ColorFit.ModeProperty)
            {
                UpdateColorTracking();
            }
            else if (change.Property == PlacementProperty)
            {
                _ribbon.Placement = Placement;
            }
            else if (change.Property == OffsetProperty)
            {
                _ribbon.Offset = Offset;
            }
            else if (change.Property == TextProperty)
            {
                _ribbon.Text = Text;
            }
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (DecoratedTarget is { } target)
        {
            target.Measure(availableSize);
            _ribbon?.Measure(target.DesiredSize);
            return target.DesiredSize;
        }

        _ribbon?.Measure(availableSize);
        return _ribbon?.DesiredSize ?? default;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var slot = new Rect(finalSize);
        DecoratedTarget?.Arrange(slot);
        _ribbon?.Arrange(slot);
        return finalSize;
    }

    private void TrackVisibility()
    {
        _visibility?.Dispose();
        _visibility = new AncestorVisibilityTracker(DecoratedTarget ?? this, UpdateRibbon);
    }

    private void UpdateRibbon()
    {
        if (!IsBadgeVisible || !IsEffectivelyVisible || DecoratedTarget is { IsVisible: false } ||
            !this.IsAttachedToVisualTree())
        {
            RemoveRibbon();
            IsEffectiveBadgeVisible = false;
            return;
        }
        if (_ribbon is not null)
        {
            return;
        }

        // The owner has no ControlTemplate. This runtime child receives the values for its own theme.
        _ribbon = CreateBadgeAdorner();
        _ribbon.IsAdornerMode = DecoratedTarget is not null;
        _ribbon.Text = Text;
        _ribbon.Placement = Placement;
        _ribbon.Offset = Offset;
        LogicalChildren.Add(_ribbon);
        VisualChildren.Add(_ribbon);
        UpdateColorTracking();
        InvalidateMeasure();
        IsEffectiveBadgeVisible = true;
    }

    private void RemoveRibbon()
    {
        if (_ribbon is not { } ribbon)
        {
            return;
        }

        _ribbon = null;
        _colors?.Dispose();
        VisualChildren.Remove(ribbon);
        LogicalChildren.Remove(ribbon);
        InvalidateMeasure();
    }

    private void UpdateColorTracking()
    {
        if (BadgeColorUtils.IsInstanceColor(RibbonColor))
        {
            _colors ??= new InstanceSurfaceTracker(this, ConfigureRibbonColor);
            if (!_colors.IsTracking)
            {
                _colors.Track(true);
                return;
            }
        }
        else
        {
            _colors?.Dispose();
        }
        ConfigureRibbonColor();
    }

    private void ConfigureRibbonColor()
    {
        if (_ribbon is not { } ribbon)
        {
            return;
        }
        var (fill, label) = BadgeColorUtils.CalculateSolidLabel(this, RibbonColor, LabelTokenKey, ribbon);
        BadgeColorUtils.SetSolidIfChanged(ribbon, AbstractRibbonBadgeAdorner.RibbonColorProperty, fill);
        BadgeColorUtils.SetSolidIfChanged(ribbon, AbstractRibbonBadgeAdorner.InstanceLabelColorProperty, label);
    }
}
