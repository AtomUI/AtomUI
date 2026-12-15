using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Frame treatment of a <see cref="Card" />, selected with <see cref="Card.StyleVariant" />.
/// </summary>
public enum CardStyleVariant
{
    /// <summary>
    /// The default: the card has a border and the shadow of an outlined card.
    /// </summary>
    Outlined,
    /// <summary>
    /// The card has no border and rests on the tertiary shadow instead. A border thickness set directly on the
    /// card still draws.
    /// </summary>
    Borderless
}

internal enum CardContentType
{
    Default,
    Meta,
    Grid,
    Tabs
}

/// <summary>
/// Desktop card with a header area, an optional cover, a body, an actions row and loading feedback.
/// The body shows plain content or one of the dedicated content kinds (<c>CardMetaContent</c>,
/// <c>CardTabsContent</c>, <see cref="CardGridContent" />). The card tells them apart by the type of the value
/// assigned to <see cref="ContentControl.Content" />; grid content makes the frame keep square bottom corners.
/// </summary>
public partial class Card : AbstractCard,
                            ISizeTypeAware,
                            IMotionAwareControl,
                            IBorderBeamAwareControl
{
    #region 公共属性定义
    
    /// <summary>
    /// Identifies the <see cref="BoxShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty = 
        Border.BoxShadowProperty.AddOwner<Card>();
    
    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<CardStyleVariant> StyleVariantProperty = 
        AvaloniaProperty.Register<Card, CardStyleVariant>(nameof (StyleVariant));
    
    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty = 
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<Card>();
    
    /// <summary>
    /// Identifies the <see cref="IsInnerMode" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsInnerModeProperty = 
        AvaloniaProperty.Register<Card, bool>(nameof (IsInnerMode));
    
    /// <summary>
    /// Identifies the <see cref="IsHoverable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHoverableProperty = 
        AvaloniaProperty.Register<Card, bool>(nameof (IsHoverable));
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Card>();
    
    /// <summary>
    /// Shadow painted behind the card frame. The theme sets the shadow of an outlined card, the tertiary shadow for
    /// <see cref="CardStyleVariant.Borderless" /> and the hover shadow while the pointer is over a hoverable card;
    /// <see cref="IsMotionEnabled" /> animates the change between them. A value set here replaces these theme
    /// shadows in every state; clearing it returns to them.
    /// </summary>
    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }
    
    /// <summary>
    /// Frame treatment of the card; <see cref="CardStyleVariant.Outlined" /> by default. Borderless removes the
    /// frame border and the header divider line and rests the card on the tertiary shadow. A border thickness set
    /// directly on the card still draws.
    /// </summary>
    public CardStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }
    
    /// <summary>
    /// Size step of the card. It sets the height, padding and font size of the header area and the padding of the
    /// body for plain and <c>CardMetaContent</c> content; <c>CardTabsContent</c> and <see cref="CardGridContent" />
    /// content receive the value as a default. Unset, the value is <c>Middle</c>.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    
    /// <summary>
    /// Whether the card is an inner card. While <see langword="true" /> the header area gets a gray fill
    /// (ColorFillAlter) instead of the container background; the frame, cover and body do not change.
    /// </summary>
    public bool IsInnerMode
    {
        get => GetValue(IsInnerModeProperty);
        set => SetValue(IsInnerModeProperty, value);
    }
    
    /// <summary>
    /// Whether the card reacts to the pointer: the shadow changes to the hover shadow, the border takes the card's
    /// background color and the cursor becomes a hand. The change animates only while <see cref="IsMotionEnabled" />
    /// is on. Off by default.
    /// </summary>
    public bool IsHoverable
    {
        get => GetValue(IsHoverableProperty);
        set => SetValue(IsHoverableProperty, value);
    }
    
    /// <summary>
    /// Whether changes of the card animate: the shadow changes of the frame fade. A <c>CardTabsContent</c> or
    /// <see cref="CardGridContent" /> used as content, and the actions row, take the value from the card.
    /// The theme sets it from the EnableMotion token; clearing the value returns to that token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion
    
    #region 内部属性定义

    // Size and visibility selectors must stay on the owner. Conditional selectors that cross
    // the template boundary can keep the retired template subscribed to this card.
    internal static readonly StyledProperty<IBrush?> HeaderBackgroundProperty =
        AvaloniaProperty.Register<Card, IBrush?>(nameof(HeaderBackground));

    internal static readonly StyledProperty<Thickness> HeaderPaddingProperty =
        AvaloniaProperty.Register<Card, Thickness>(nameof(HeaderPadding));

    internal static readonly StyledProperty<double> HeaderHeightProperty =
        AvaloniaProperty.Register<Card, double>(nameof(HeaderHeight));

    internal static readonly StyledProperty<double> HeaderFontSizeProperty =
        AvaloniaProperty.Register<Card, double>(nameof(HeaderFontSize), TextElement.FontSizeProperty.GetDefaultValue(typeof(Card)));

    internal static readonly StyledProperty<Thickness> BodyPaddingProperty =
        AvaloniaProperty.Register<Card, Thickness>(nameof(BodyPadding));

    internal static readonly DirectProperty<Card, bool> IsClipContentToCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<Card, bool>(
            nameof(IsClipContentToCornerRadius), card => card.IsClipContentToCornerRadius);

    internal static readonly DirectProperty<Card, CornerRadius> CoverCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<Card, CornerRadius>(
            nameof(CoverCornerRadius), card => card.CoverCornerRadius);

    internal static readonly DirectProperty<Card, CornerRadius> EffectiveCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<Card, CornerRadius>(
            nameof(EffectiveCornerRadius), card => card.EffectiveCornerRadius);

    internal static readonly DirectProperty<Card, CardContentType> ContentTypeProperty =
        AvaloniaProperty.RegisterDirect<Card, CardContentType>(
            nameof(ContentType), card => card.ContentType);

    internal IBrush? HeaderBackground
    {
        get => GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    internal Thickness HeaderPadding
    {
        get => GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    internal double HeaderHeight
    {
        get => GetValue(HeaderHeightProperty);
        set => SetValue(HeaderHeightProperty, value);
    }

    internal double HeaderFontSize
    {
        get => GetValue(HeaderFontSizeProperty);
        set => SetValue(HeaderFontSizeProperty, value);
    }

    internal Thickness BodyPadding
    {
        get => GetValue(BodyPaddingProperty);
        set => SetValue(BodyPaddingProperty, value);
    }

    private bool _isClipContentToCornerRadius;

    internal bool IsClipContentToCornerRadius => _isClipContentToCornerRadius;

    private CornerRadius _coverCornerRadius;

    internal CornerRadius CoverCornerRadius => _coverCornerRadius;

    private CornerRadius _effectiveCornerRadius;

    internal CornerRadius EffectiveCornerRadius => _effectiveCornerRadius;

    private CardContentType _contentType;

    internal CardContentType ContentType => _contentType;

    #endregion

    private event EventHandler? _borderBeamGeometryChanged;
    private CompositeDisposable? _contentStateBindings;

    /// <summary>
    /// Returns the actual frame outline, including the square bottom corners of a grid card.
    /// </summary>
    public BorderBeamGeometry GetBorderBeamGeometry()
    {
        return new BorderBeamGeometry(BorderThickness, EffectiveCornerRadius);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty)
        {
            UpdateContent();
            UpdateFrameGeometry();
        }
        else if (change.Property == CornerRadiusProperty ||
                 change.Property == IsHeaderVisibleProperty ||
                 change.Property == IsInnerModeProperty)
        {
            UpdateFrameGeometry();
        }
        else if (change.Property == BorderThicknessProperty || change.Property == EffectiveCornerRadiusProperty)
        {
            _borderBeamGeometryChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Creates the loading indicator: a <see cref="Skeleton" /> with four paragraph rows and no title that fills
    /// the body and is not clipped by it.
    /// </summary>
    protected override Control CreateLoadingIndicator()
    {
        return new Skeleton
        {
            IsLoading           = true,
            IsActive            = true,
            ParagraphRows       = 4,
            IsShowTitle         = false,
            ClipToBounds        = false,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment   = VerticalAlignment.Stretch
        };
    }

    #region 实现 IBorderBeamAwareControl 接口

    event EventHandler? IBorderBeamAwareControl.BorderBeamGeometryChanged
    {
        add => _borderBeamGeometryChanged += value;
        remove => _borderBeamGeometryChanged -= value;
    }

    #endregion

    private void UpdateContent()
    {
        _contentStateBindings?.Dispose();
        _contentStateBindings = null;

        var kind = Content switch
        {
            CardMetaContent => CardContentType.Meta,
            CardGridContent => CardContentType.Grid,
            CardTabsContent => CardContentType.Tabs,
            _ => CardContentType.Default
        };
        SetAndRaise(ContentTypeProperty, ref _contentType, kind);
        if (Content is CardGridContent or CardTabsContent)
        {
            // Only direct Content receives these defaults, even before layout. A template selector cannot
            // reach arbitrary content, and an ancestor binding would also affect nested, unrelated controls.
            var child = (Control)Content;
            _contentStateBindings = new CompositeDisposable(2)
            {
                child.Bind(SizeTypeProperty, this.GetObservable(SizeTypeProperty), BindingPriority.Template),
                child.Bind(IsMotionEnabledProperty, this.GetObservable(IsMotionEnabledProperty), BindingPriority.Template)
            };
        }
    }

    private void UpdateFrameGeometry()
    {
        var radius = ContentType == CardContentType.Grid
            ? new CornerRadius(CornerRadius.TopLeft, CornerRadius.TopRight, 0, 0)
            : CornerRadius;
        SetAndRaise(EffectiveCornerRadiusProperty, ref _effectiveCornerRadius, radius);
        // Derive clipping together with the actual outline. Square frames need no clip or scale subscription.
        SetAndRaise(IsClipContentToCornerRadiusProperty, ref _isClipContentToCornerRadius,
            radius != default && (IsInnerMode || ContentType == CardContentType.Grid));
        SetAndRaise(CoverCornerRadiusProperty, ref _coverCornerRadius,
            IsHeaderVisible ? default : new CornerRadius(radius.TopLeft, radius.TopRight, 0, 0));
    }
}
