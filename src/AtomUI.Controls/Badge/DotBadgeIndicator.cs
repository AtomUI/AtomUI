using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

internal class DotBadgeIndicator : Control
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsBorderedProperty =
        BadgeAdorner.IsBorderedProperty.AddOwner<DotBadgeIndicator>();

    internal static readonly StyledProperty<IBrush?> BadgeDotColorProperty =
        AvaloniaProperty.Register<DotBadgeIndicator, IBrush?>(
            nameof(BadgeDotColor));

    internal static readonly StyledProperty<IBrush?> BadgeShadowColorProperty =
        AvaloniaProperty.Register<DotBadgeIndicator, IBrush?>(
            nameof(BadgeShadowColor));

    internal static readonly StyledProperty<double> BadgeShadowSizeProperty =
        AvaloniaProperty.Register<DotBadgeIndicator, double>(
            nameof(BadgeShadowSize));

    internal static readonly StyledProperty<BadgeShadowTokenResourceKeys?> ShadowTokenResourceKeysProperty =
        AvaloniaProperty.Register<DotBadgeIndicator, BadgeShadowTokenResourceKeys?>(nameof(ShadowTokenResourceKeys));

    internal bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    /// <summary>
    /// Brush that fills the round dot; <see langword="null" /> leaves the dot unfilled. The theme of the dot badge
    /// adorner binds it to the dot color of the adorner, which follows the status of the dot badge.
    /// </summary>
    internal IBrush? BadgeDotColor
    {
        get => GetValue(BadgeDotColorProperty);
        set => SetValue(BadgeDotColorProperty, value);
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
    /// The color and spread keys for the dot's outline. The indicator observes these keys only while
    /// attached with <see cref="IsBordered" /> enabled. Explicit values of <see cref="BadgeShadowColor" /> and
    /// <see cref="BadgeShadowSize" /> take precedence. A <see langword="null" /> key set stops observation. The
    /// theme of the indicator sets the keys that the dot badge adorner provides.
    /// </summary>
    internal BadgeShadowTokenResourceKeys? ShadowTokenResourceKeys
    {
        get => GetValue(ShadowTokenResourceKeysProperty);
        set => SetValue(ShadowTokenResourceKeysProperty, value);
    }

    #endregion

    private BoxShadows _boxShadows;
    private OwnerTokenSet? _shadowTokens;

    static DotBadgeIndicator()
    {
        AffectsRender<DotBadgeIndicator>(BadgeDotColorProperty, BadgeShadowSizeProperty, BadgeShadowColorProperty);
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
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == ShadowTokenResourceKeysProperty || change.Property == IsBorderedProperty) &&
            this.IsAttachedToVisualTree())
        {
            UpdateShadowTokenSubscription();
        }
        else if (change.Property == BadgeShadowSizeProperty ||
            change.Property == BadgeShadowColorProperty)
        {
            BuildBoxShadow();
        }
    }

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(BadgeDotColor, null, new Rect(Bounds.Size), Bounds.Width / 2, Bounds.Height / 2,
            _boxShadows);
    }

    private void UpdateShadowTokenSubscription()
    {
        _shadowTokens?.Dispose();
        _shadowTokens = IsBordered ? ShadowTokenResourceKeys?.Observe(this, BuildBoxShadow) : null;
        BuildBoxShadow();
    }

    private void BuildBoxShadow()
    {
        BoxShadows shadow = default;
        if (IsBordered)
        {
            BadgeShadowTokenResourceKeys.TryRead(this, _shadowTokens, BadgeShadowColorProperty, BadgeShadowSizeProperty, out shadow);
        }
        if (_boxShadows != shadow)
        {
            _boxShadows = shadow;
            InvalidateVisual();
        }
    }
}
