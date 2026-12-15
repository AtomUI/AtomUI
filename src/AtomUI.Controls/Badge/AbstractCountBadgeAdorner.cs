using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

[TemplatePart("PART_ContentPresenter", typeof(ContentPresenter))]
internal abstract class AbstractCountBadgeAdorner : BadgeAdorner
{
    #region 公共属性定义

    public static readonly StyledProperty<IBrush?> BadgeColorProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, IBrush?>(nameof(BadgeColor));

    public static readonly StyledProperty<CountBadgeSize> SizeProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, CountBadgeSize>(nameof(Size));

    public IBrush? BadgeColor
    {
        get => GetValue(BadgeColorProperty);
        set => SetValue(BadgeColorProperty, value);
    }

    public CountBadgeSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> InstanceLabelColorProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, IBrush?>(nameof(InstanceLabelColor));

    internal static readonly DirectProperty<AbstractCountBadgeAdorner, BoxShadows> IndicatorShadowsProperty =
        AvaloniaProperty.RegisterDirect<AbstractCountBadgeAdorner, BoxShadows>(
            nameof(IndicatorShadows), o => o.IndicatorShadows);

    internal static readonly DirectProperty<AbstractCountBadgeAdorner, object?> PresentedContentProperty =
        AvaloniaProperty.RegisterDirect<AbstractCountBadgeAdorner, object?>(
            nameof(PresentedContent), o => o.PresentedContent);

    internal static readonly StyledProperty<IBrush?> BadgeShadowColorProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, IBrush?>(nameof(BadgeShadowColor));

    internal static readonly StyledProperty<double> BadgeShadowSizeProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, double>(nameof(BadgeShadowSize));

    internal static readonly StyledProperty<BadgeShadowTokenResourceKeys?> ShadowTokenResourceKeysProperty =
        AvaloniaProperty.Register<AbstractCountBadgeAdorner, BadgeShadowTokenResourceKeys?>(nameof(ShadowTokenResourceKeys));

    internal IBrush? InstanceLabelColor
    {
        get => GetValue(InstanceLabelColorProperty);
        set => SetValue(InstanceLabelColorProperty, value);
    }

    private BoxShadows _indicatorShadows;

    internal BoxShadows IndicatorShadows => _indicatorShadows;

    private object? _presentedContent;

    internal object? PresentedContent => _presentedContent;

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

    internal BadgeShadowTokenResourceKeys? ShadowTokenResourceKeys
    {
        get => GetValue(ShadowTokenResourceKeysProperty);
        set => SetValue(ShadowTokenResourceKeysProperty, value);
    }

    #endregion

    #region 内部协作 API

    // FloatButton supplies the count and limit separately. CountBadge supplies one snapshot to keep the
    // outgoing presentation intact until a hide finishes or reverses.
    internal int Count
    {
        get => _count;
        set => UpdateContent(value, _overflowCount, null);
    }

    internal int OverflowCount
    {
        get => _overflowCount;
        set => UpdateContent(_count, value, null);
    }

    internal void UpdateContent(int count, int overflowCount, object? content)
    {
        _count = count;
        _overflowCount = overflowCount;
        var value = content ?? (count > overflowCount ? $"{overflowCount}+" : count.ToString());
        SetAndRaise(PresentedContentProperty, ref _presentedContent, value);
    }

    #endregion

    private int _count;
    private int _overflowCount = 99;
    private OwnerTokenSet? _shadowTokens;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateShadowTokenSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        // A control used as content can only have one visual parent. Release it through the template
        // binding before another indicator presents it after a hide or target change.
        if (_presentedContent is Control)
        {
            SetAndRaise(PresentedContentProperty, ref _presentedContent, null);
        }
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
        else if (change.Property == BadgeShadowSizeProperty || change.Property == BadgeShadowColorProperty)
        {
            BuildBoxShadow();
        }
    }

    protected override Rect GetSurfaceRect(Control surface, Size finalSize)
    {
        var size = surface.DesiredSize;
        return new Rect(Offset.X + finalSize.Width - size.Width / 2, Offset.Y - size.Height / 2, size.Width, size.Height);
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
        SetAndRaise(IndicatorShadowsProperty, ref _indicatorShadows, shadow);
    }
}
