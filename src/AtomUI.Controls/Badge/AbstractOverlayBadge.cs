using AtomUI.Animations;
using AtomUI.Controls.Primitives;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Hosts a count or status indicator, either as its only child or on the adorner layer above a target.
/// The target alone determines the size in the latter case.
/// </summary>
public abstract class AbstractOverlayBadge : Control, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="DecoratedTarget" /> property.
    /// </summary>
    public static readonly StyledProperty<Control?> DecoratedTargetProperty =
        AvaloniaProperty.Register<AbstractOverlayBadge, Control?>(nameof(DecoratedTarget));

    /// <summary>
    /// Identifies the <see cref="Offset" /> property.
    /// </summary>
    public static readonly StyledProperty<Point> OffsetProperty =
        AvaloniaProperty.Register<AbstractOverlayBadge, Point>(nameof(Offset));

    /// <summary>
    /// Identifies the <see cref="IsBordered" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBorderedProperty =
        AvaloniaProperty.Register<AbstractOverlayBadge, bool>(nameof(IsBordered), true);

    /// <summary>
    /// Identifies the <see cref="IsBadgeVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBadgeVisibleProperty =
        AvaloniaProperty.Register<AbstractOverlayBadge, bool>(nameof(IsBadgeVisible), true);

    /// <summary>
    /// Identifies the read-only <see cref="IsEffectiveBadgeVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractOverlayBadge, bool> IsEffectiveBadgeVisibleProperty =
        AvaloniaProperty.RegisterDirect<AbstractOverlayBadge, bool>(nameof(IsEffectiveBadgeVisible),
            owner => owner.IsEffectiveBadgeVisible);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractOverlayBadge>();

    /// <summary>
    /// Identifies the <see cref="ShowMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> ShowMotionProperty =
        AvaloniaProperty.Register<AbstractOverlayBadge, AbstractMotion?>(nameof(ShowMotion));

    /// <summary>
    /// Identifies the <see cref="HideMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> HideMotionProperty =
        AvaloniaProperty.Register<AbstractOverlayBadge, AbstractMotion?>(nameof(HideMotion));

    /// <summary>
    /// The control the indicator decorates. When set, the control becomes a child of this badge and the indicator is
    /// rendered in the adorner layer over the control's top-right corner. When <see langword="null" />, the badge
    /// consists of the indicator alone. This is the XAML content property.
    /// </summary>
    [Content]
    public Control? DecoratedTarget
    {
        get => GetValue(DecoratedTargetProperty);
        set => SetValue(DecoratedTargetProperty, value);
    }

    /// <summary>
    /// Moves the indicator away from the top-right corner of <see cref="DecoratedTarget" />, in device-independent
    /// pixels: X to the right, Y downwards. It is ignored while <see cref="DecoratedTarget" /> is
    /// <see langword="null" />.
    /// </summary>
    public Point Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    /// <summary>
    /// Draws the outline around the indicator that separates it from its target, using the theme's shadow size and
    /// shadow color tokens. The default is <see langword="true" />.
    /// </summary>
    public bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    /// <summary>
    /// Allows the indicator to appear when it has content. The default is <see langword="true" />.
    /// A hidden indicator leaves the decorated target in place. Count and content changes never overwrite this
    /// setting. Use <see cref="Visual.IsVisible" /> to hide both the indicator and its target.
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

    /// <summary>
    /// Enables the indicator's show and hide motions. A standalone dot always appears immediately.
    /// Set to <see langword="false" /> to skip both motions. While the badge is attached, an unset
    /// value follows the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that shows the indicator. While unset, the default, the indicator plays the
    /// <c>BadgeShow</c> motion of the design language; set to <see langword="null" /> it appears at once.
    /// </summary>
    public AbstractMotion? ShowMotion
    {
        get => GetValue(ShowMotionProperty);
        set => SetValue(ShowMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that hides the indicator. While unset, the default, the indicator plays the
    /// <c>BadgeHide</c> motion of the design language; set to <see langword="null" /> it disappears at once.
    /// </summary>
    public AbstractMotion? HideMotion
    {
        get => GetValue(HideMotionProperty);
        set => SetValue(HideMotionProperty, value);
    }

    #endregion

    private BadgeAdorner? _indicator;
    private AdornerLayer? _layer;
    private AncestorVisibilityTracker? _visibility;
    private InstanceSurfaceTracker? _colors;
    private IDisposable? _motionBinding;

    static AbstractOverlayBadge()
    {
        HorizontalAlignmentProperty.OverrideDefaultValue<AbstractOverlayBadge>(HorizontalAlignment.Left);
        VerticalAlignmentProperty.OverrideDefaultValue<AbstractOverlayBadge>(VerticalAlignment.Top);
    }

    private protected AbstractOverlayBadge()
    {
    }

    /// <summary>
    /// Whether the content permits an indicator. The default is <see langword="true" />.
    /// The owner checks this separately from the caller's visibility settings.
    /// </summary>
    private protected virtual bool IsContentVisible => true;

    /// <summary>
    /// Whether the current instance color must be resolved again when the theme changes.
    /// </summary>
    private protected abstract bool IsColorThemeDependent { get; }

    /// <summary>
    /// Creates an unattached indicator for the current mode. The badge owns its logical parent,
    /// visual host and removal.
    /// </summary>
    private protected abstract BadgeAdorner CreateAdorner();

    /// <summary>
    /// Applies the current presentation to <paramref name="indicator" /> before attachment and
    /// when visible content changes. The outgoing indicator keeps its content during a hide.
    /// </summary>
    private protected abstract void UpdateContent(BadgeAdorner indicator);

    /// <summary>
    /// Resolves the instance color for the attached <paramref name="indicator" />.
    /// Clear instance brushes when the color is unset or invalid so the theme can supply them.
    /// </summary>
    private protected abstract void ApplyColor(BadgeAdorner indicator);

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        TrackVisibility();
        // The owner has no template. Resolve motion from its scope even when the indicator lives in another tree.
        _motionBinding = this.ConfigureMotionBindingStyle();
        UpdateIndicator();
    }

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (_indicator is null && DecoratedTarget is not null)
        {
            // The window may have finished its template since attachment.
            UpdateIndicator();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _visibility?.Dispose();
        _visibility = null;
        IsEffectiveBadgeVisible = false;
        LayoutUpdated -= HandleLayerLayout;
        RemoveIndicator();
        _motionBinding?.Dispose();
        _motionBinding = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DecoratedTargetProperty)
        {
            RemoveIndicator();
            if (change.GetOldValue<Control?>() is { } old)
            {
                VisualChildren.Remove(old);
                LogicalChildren.Remove(old);
            }
            if (DecoratedTarget is { } target)
            {
                LogicalChildren.Add(target);
                VisualChildren.Add(target);
            }
            InvalidateMeasure();
            if (this.IsAttachedToVisualTree())
            {
                TrackVisibility();
                UpdateIndicator();
            }
        }
        else if (change.Property == IsBadgeVisibleProperty)
        {
            UpdateIndicator();
        }
        else if (_indicator is { } indicator)
        {
            if (change.Property == OffsetProperty)
            {
                indicator.Offset = Offset;
            }
            else if (change.Property == IsBorderedProperty)
            {
                indicator.IsBordered = IsBordered;
            }
            else if (change.Property == IsMotionEnabledProperty)
            {
                indicator.IsMotionEnabled = IsMotionEnabled;
            }
        }
    }

    private void TrackVisibility()
    {
        _visibility?.Dispose();
        _visibility = new AncestorVisibilityTracker(DecoratedTarget ?? this, UpdateIndicator);
    }

    private protected void UpdateIndicator()
    {
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }

        var hostVisible = IsEffectivelyVisible && DecoratedTarget is not { IsVisible: false };
        if (!hostVisible || !IsBadgeVisible || !IsContentVisible)
        {
            LayoutUpdated -= HandleLayerLayout;
            if (!hostVisible || !IsMotionEnabled || !IsLoaded)
            {
                RemoveIndicator();
            }
            else if (_indicator is { IsShowing: true } current)
            {
                current.HideIndicator(RemoveIndicator);
            }
            IsEffectiveBadgeVisible = false;
            return;
        }

        if (_indicator is { } existing)
        {
            UpdateContent(existing);
            if (!existing.IsShowing)
            {
                existing.ShowIndicator();
            }
            IsEffectiveBadgeVisible = true;
            return;
        }

        if (DecoratedTarget is not null)
        {
            _layer = AdornerLayer.GetAdornerLayer(this);
            if (_layer is null)
            {
                IsEffectiveBadgeVisible = false;
                // Without an ancestor manager Avalonia searches the entire window for a fallback layer.
                // Never repeat that search on every layout of a window without decoration support.
                if (this.FindAncestorOfType<VisualLayerManager>() is not null)
                {
                    LayoutUpdated -= HandleLayerLayout;
                    LayoutUpdated += HandleLayerLayout;
                }
                return;
            }
        }
        LayoutUpdated -= HandleLayerLayout;

        // Both modes use the badge as logical parent so scoped resources and direct-child styles agree.
        // The visual may be on another root and there is no owner ControlTemplate to bind through.
        var indicator = CreateAdorner();
        _indicator = indicator;
        indicator.MotionSource = this;
        indicator.IsAdornerMode = _layer is not null;
        indicator.IsMotionEnabled = IsMotionEnabled;
        indicator.Offset = Offset;
        indicator.IsBordered = IsBordered;
        UpdateContent(indicator);
        LogicalChildren.Add(indicator);
        if (_layer is { } layer)
        {
            AdornerLayer.SetAdornedElement(indicator, this);
            layer.Children.Add(indicator);
        }
        else
        {
            VisualChildren.Add(indicator);
            InvalidateMeasure();
        }
        UpdateColorTracking();
        indicator.ShowIndicator();
        IsEffectiveBadgeVisible = true;
    }

    private protected void UpdateColorTracking()
    {
        if (_indicator is null)
        {
            return;
        }
        if (IsColorThemeDependent)
        {
            _colors ??= new InstanceSurfaceTracker(this, RefreshColor);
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
        RefreshColor();
    }

    private void RefreshColor()
    {
        if (_indicator is { } indicator)
        {
            ApplyColor(indicator);
        }
    }

    private void HandleLayerLayout(object? sender, EventArgs e)
    {
        if (this.FindAncestorOfType<VisualLayerManager>() is { EnableAdornerLayer: true })
        {
            UpdateIndicator();
        }
    }

    private void RemoveIndicator()
    {
        if (_indicator is not { } indicator)
        {
            return;
        }

        _indicator = null;
        _colors?.Dispose();
        indicator.MotionSource = null;
        if (_layer is { } layer)
        {
            _layer = null;
            // Clear the composition association while the layer can still see the old visual.
            AdornerLayer.SetAdornedElement(indicator, null);
            layer.Children.Remove(indicator);
        }
        else
        {
            VisualChildren.Remove(indicator);
            InvalidateMeasure();
        }
        LogicalChildren.Remove(indicator);
    }
}
