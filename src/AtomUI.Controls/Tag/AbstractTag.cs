using AtomUI.Media;
using AtomUI.Controls.Primitives;
using AtomUI.Data;
using AtomUI.Icons.AntDesign;
using AtomUI.Reflection;
using AtomUI.Theme;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of tag controls. It resolves the color scheme selected by <see cref="TagColor" /> and
/// <see cref="Variant" /> into the brushes that the theme applies, and runs the close button that raises
/// <see cref="Closed" />.
/// </summary>
[TemplatePart(CloseButtonPartName, typeof(AbstractIconButton), IsRequired = false)]
[TemplatePart(CloseButtonHostPartName, typeof(Decorator), IsRequired = false)]
public abstract class AbstractTag : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="TagColor" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TagColorProperty =
        AvaloniaProperty.Register<AbstractTag, string?>(
            nameof(TagColor));

    /// <summary>
    /// Identifies the <see cref="IsClosable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClosableProperty =
        AvaloniaProperty.Register<AbstractTag, bool>(nameof(IsClosable));

    /// <summary>
    /// Identifies the <see cref="Variant" /> property.
    /// </summary>
    public static readonly StyledProperty<TagVariant> VariantProperty =
        AvaloniaProperty.Register<AbstractTag, TagVariant>(
            nameof(Variant),
            TagVariant.Filled);

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<AbstractTag, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="CloseIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> CloseIconProperty =
        AvaloniaProperty.Register<AbstractTag, PathIcon?>(nameof(CloseIcon));

    /// <summary>
    /// Identifies the <see cref="CloseIconTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> CloseIconTemplateProperty =
        AvaloniaProperty.Register<AbstractTag, IIconTemplate?>(nameof(CloseIconTemplate));

    /// <summary>
    /// Identifies the read-only <see cref="EffectiveCloseIcon" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractTag, PathIcon?> EffectiveCloseIconProperty =
        AvaloniaProperty.RegisterDirect<AbstractTag, PathIcon?>(nameof(EffectiveCloseIcon), tag => tag.EffectiveCloseIcon);

    /// <summary>
    /// Identifies the <see cref="Text" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<AbstractTag, string?>(
            nameof(Text));

    /// <summary>
    /// Gets or sets the color scheme of the tag, which paints the background, the text and the border in every
    /// <see cref="Variant" />. The value is a preset color name such as <c>red</c> or <c>geekblue</c> (a member of
    /// <c>PresetColorType</c>), a status name (<c>success</c>, <c>info</c>, <c>processing</c>, <c>warning</c>,
    /// <c>error</c>, <c>danger</c> or <c>primary</c>), or a color string for a custom color. Names ignore case, and
    /// surrounding whitespace is ignored.
    /// </summary>
    /// <remarks>
    /// <see langword="null" />, an empty string and <c>default</c> select no color, as does a value that the theme
    /// cannot resolve. The colors come from the theme that applies to the tag while it is attached to the visual
    /// tree, and they follow theme changes.
    /// </remarks>
    public string? TagColor
    {
        get => GetValue(TagColorProperty);
        set => SetValue(TagColorProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the tag shows a close button. Clicking the button raises <see cref="Closed" />.
    /// </summary>
    public bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>
    /// Gets or sets how the tag paints its background, text and border. The default is
    /// <see cref="TagVariant.Filled" />.
    /// </summary>
    /// <remarks>
    /// With a <see cref="TagColor" /> the variant selects among the colors of that scheme; without one it selects the
    /// neutral look that the theme defines for the variant.
    /// </remarks>
    public TagVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon shown before the text of the tag. <see langword="null" /> shows no icon.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// The close icon. A null value selects the current <see cref="CloseIconTemplate" />.
    /// </summary>
    public PathIcon? CloseIcon
    {
        get => GetValue(CloseIconProperty);
        set => SetValue(CloseIconProperty, value);
    }

    /// <summary>
    /// Template used when no instance icon is supplied. The desktop theme reads
    /// <c>AtomUI.Tag.CloseIconTemplate</c>. A missing or empty template falls back to <see cref="CloseOutlined" />.
    /// </summary>
    public IIconTemplate? CloseIconTemplate
    {
        get => GetValue(CloseIconTemplateProperty);
        set => SetValue(CloseIconTemplateProperty, value);
    }

    /// <summary>
    /// Icon supplied to this tag's close button, or null when there is no active close button.
    /// The icon belongs to this button and cannot be presented by a second visual parent.
    /// </summary>
    public PathIcon? EffectiveCloseIcon
    {
        get => _effectiveCloseIcon;
        private set => SetAndRaise(EffectiveCloseIconProperty, ref _effectiveCloseIcon, value);
    }

    /// <summary>
    /// Gets or sets the text of the tag. It is the XAML content property, so text written between the opening and
    /// closing tags of the tag is assigned here.
    /// </summary>
    [Content]
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="Closed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClosedEvent =
        RoutedEvent.Register<AbstractTag, RoutedEventArgs>(nameof(Closed), RoutingStrategies.Bubble);

    /// <summary>
    /// Occurs when the close button of the tag is clicked. The event bubbles up the visual tree and cannot be
    /// canceled, and the tag is neither hidden nor removed, so the handler decides what happens to the tag.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Thickness> TagTextPaddingInlineProperty =
        AvaloniaProperty.Register<AbstractTag, Thickness>(nameof(TagTextPaddingInline));

    internal static readonly DirectProperty<AbstractTag, Thickness> RenderScaleAwareBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<AbstractTag, Thickness>(nameof(RenderScaleAwareBorderThickness),
            o => o.RenderScaleAwareBorderThickness,
            (o, v) => o.RenderScaleAwareBorderThickness = v);

    // Runtime palette colors are projected by untriggered ControlTheme setters (unset = the Token defaults the theme
    // gives these inputs). Keeping them in internal inputs instead of writing Background/Foreground/BorderBrush lets
    // app Styles, Semantic Part Styles and local values override the visuals natively.
    internal static readonly StyledProperty<IBrush?> CalculatedBackgroundProperty =
        AvaloniaProperty.Register<AbstractTag, IBrush?>(nameof(CalculatedBackground));

    internal static readonly StyledProperty<IBrush?> CalculatedForegroundProperty =
        AvaloniaProperty.Register<AbstractTag, IBrush?>(nameof(CalculatedForeground));

    internal static readonly StyledProperty<IBrush?> CalculatedBorderBrushProperty =
        AvaloniaProperty.Register<AbstractTag, IBrush?>(nameof(CalculatedBorderBrush));

    /// <summary>
    /// Identifies the <see cref="IsFilledStatusSolid" /> property.
    /// </summary>
    internal static readonly StyledProperty<bool> IsFilledStatusSolidProperty =
        AvaloniaProperty.Register<AbstractTag, bool>(nameof(IsFilledStatusSolid));

    /// <summary>
    /// Gets or sets the padding around the text of the tag, inside the <see cref="TemplatedControl.Padding" />
    /// of the tag. The theme sets the value from the <c>TagTextPaddingInline</c> token and binds it to the
    /// <c>Padding</c> of the text label. Without a value the label has no padding of its own.
    /// </summary>
    internal Thickness TagTextPaddingInline
    {
        get => GetValue(TagTextPaddingInlineProperty);
        set => SetValue(TagTextPaddingInlineProperty, value);
    }

    private Thickness _renderScaleAwareBorderThickness;

    /// <summary>
    /// Supplies the scaled border thickness for templates that compute it separately, including mobile tags.
    /// Desktop themes set <see cref="TemplatedControl.BorderThickness" /> directly.
    /// </summary>
    internal Thickness RenderScaleAwareBorderThickness
    {
        get => _renderScaleAwareBorderThickness;
        set => SetAndRaise(RenderScaleAwareBorderThicknessProperty, ref _renderScaleAwareBorderThickness, value);
    }

    private PathIcon? _effectiveCloseIcon;

    /// <summary>
    /// Gets or sets the brush that the theme binds to <see cref="TemplatedControl.Background" />, which paints
    /// the frame of the tag. The theme sets it from the <c>DefaultBg</c> token, or, while <see cref="TagColor" />
    /// selects no color, to the neutral default of the <see cref="Variant" />.
    /// </summary>
    /// <remarks>
    /// While <see cref="TagColor" /> resolves to a color, the control overrides this value with the calculated
    /// color scheme, and clears the override when the color is empty or cannot be resolved, so the theme value
    /// applies again. A <see langword="null" /> brush paints nothing. A style or a local value on
    /// <see cref="TemplatedControl.Background" /> keeps precedence over this value.
    /// </remarks>
    internal IBrush? CalculatedBackground
    {
        get => GetValue(CalculatedBackgroundProperty);
        set => SetValue(CalculatedBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush that the theme binds to <see cref="TemplatedControl.Foreground" />, which paints
    /// the text, the icon and the close icon of the tag. The theme sets it from the <c>DefaultColor</c> token,
    /// or, while <see cref="TagColor" /> selects no color, to the neutral default of the <see cref="Variant" />.
    /// The theme of <c>SelectTag</c> sets it from the <c>ColorText</c> token.
    /// </summary>
    /// <remarks>
    /// While <see cref="TagColor" /> resolves to a color, the control overrides this value with the calculated
    /// color scheme, and clears the override when the color is empty or cannot be resolved, so the theme value
    /// applies again. A <see langword="null" /> brush paints nothing. A style or a local value on
    /// <see cref="TemplatedControl.Foreground" /> keeps precedence over this value.
    /// </remarks>
    internal IBrush? CalculatedForeground
    {
        get => GetValue(CalculatedForegroundProperty);
        set => SetValue(CalculatedForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush that the theme binds to <see cref="TemplatedControl.BorderBrush" />, which paints
    /// the outline of the frame of the tag. While <see cref="TagColor" /> selects no color, the theme sets it
    /// from the <c>ColorBorder</c> token for <see cref="TagVariant.Outlined" />, from the <c>ColorPrimary</c>
    /// token for <see cref="TagVariant.Outline" />, and to <c>Transparent</c> for the other variants.
    /// </summary>
    /// <remarks>
    /// While <see cref="TagColor" /> resolves to a color, the control overrides this value with the calculated
    /// color scheme, and clears the override when the color is empty or cannot be resolved, so the theme value
    /// applies again. A <see langword="null" /> brush paints nothing. A style or a local value on
    /// <see cref="TemplatedControl.BorderBrush" /> keeps precedence over this value.
    /// </remarks>
    internal IBrush? CalculatedBorderBrush
    {
        get => GetValue(CalculatedBorderBrushProperty);
        set => SetValue(CalculatedBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a <see cref="TagVariant.Filled" /> tag whose <see cref="TagColor" /> is a status
    /// color is painted with the status color as background and the <c>ColorTextLightSolid</c> token as text.
    /// The default, <see langword="false" />, keeps the light status background with the status color as text.
    /// The theme sets the value from the <c>FilledStatusSolid</c> token.
    /// </summary>
    /// <remarks>
    /// The value changes nothing for preset and custom colors and for the other variants. A change while the tag
    /// is attached to the visual tree recalculates <see cref="CalculatedBackground" />,
    /// <see cref="CalculatedForeground" /> and <see cref="CalculatedBorderBrush" />.
    /// </remarks>
    internal bool IsFilledStatusSolid
    {
        get => GetValue(IsFilledStatusSolidProperty);
        set => SetValue(IsFilledStatusSolidProperty, value);
    }

    #endregion

    /// <summary>
    /// Name of the close button. Declared by the template, or created on demand into the host.
    /// </summary>
    protected const string CloseButtonPartName = "PART_CloseButton";

    /// <summary>
    /// Optional name of a <see cref="Decorator" /> in the template that hosts the close button. When the template
    /// has no <c>PART_CloseButton</c> but has this host, the button is created while <see cref="IsClosable" /> is true.
    /// </summary>
    protected const string CloseButtonHostPartName = "PART_CloseButtonHost";

    private static readonly ThemeTokenResolver s_themeTokenResolver = new();

    // The input is parsed once. Colors and contrast are resolved again for each effective theme.
    private InstanceColor? _color;
    private object? _instanceLabelTokenKey;

    /// <summary>
    /// The close button in use: the <c>PART_CloseButton</c> of the template, or the button created into
    /// <c>PART_CloseButtonHost</c> while <see cref="IsClosable" /> is true. <see langword="null" />
    /// until the template is applied and whenever the tag has no close button.
    /// </summary>
    protected AbstractIconButton? CloseButton;
    private Decorator? _closeButtonHost;
    private IDisposable? _closeIconBinding;
    private InstanceSurfaceTracker? _colorTracker;
    private (Color Background, Color Foreground, Color Border)? _calculatedColors;
    private IDisposable? _borderThicknessValue;

    static AbstractTag()
    {
        AffectsMeasure<AbstractTag>(IconProperty,
            IsClosableProperty,
            TextProperty);
        AffectsRender<AbstractTag>(TagColorProperty,
            VariantProperty,
            ForegroundProperty,
            BackgroundProperty,
            BorderBrushProperty);
    }

    /// <summary>
    /// Creates the close button for a template that hosts it in <c>PART_CloseButtonHost</c>. The base class
    /// names it <c>PART_CloseButton</c>, binds the effective close icon and handles its click;
    /// the subclass adds classes and other configuration. Not called for templates that declare the button.
    /// </summary>
    protected virtual AbstractIconButton? CreateCloseButton()
    {
        return null;
    }

    /// <summary>
    /// Resolves the current theme again after changes outside the visual tree.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RefreshThemeTracking();
    }

    /// <summary>
    /// Stops listening to theme changes while the tag is detached.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _colorTracker?.Dispose();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Connects the close button of the new template. A derived override can use <see cref="CloseButton" />
    /// after calling the base method.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        ReleaseCloseButton();
        _closeButtonHost = null;
        CloseButton = e.NameScope.Find<AbstractIconButton>(CloseButtonPartName);
        if (CloseButton is not null)
        {
            CloseButton.Click += HandleCloseRequest;
        }
        else
        {
            _closeButtonHost = e.NameScope.Find<Decorator>(CloseButtonHostPartName);
        }
        SyncCloseButton();
        UpdateCloseIcon();
    }

    /// <summary>
    /// Updates the close button, the default close icon and the calculated colors after <see cref="CloseIcon" />,
    /// <see cref="IsClosable" />, <see cref="TagColor" />, <see cref="Variant" /> or
    /// <see cref="IsFilledStatusSolid" /> changed, and the border thickness after the theme input for it changed.
    /// A derived override must call the base method.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TemplateProperty)
        {
            // A null template has no subsequent OnApplyTemplate to disconnect the old button.
            ReleaseCloseButton();
            _closeButtonHost = null;
            EffectiveCloseIcon = null;
        }
        else if (change.Property == CloseIconProperty ||
                 (change.Property == CloseIconTemplateProperty && CloseIcon is null))
        {
            UpdateCloseIcon();
        }
        else if (change.Property == IsClosableProperty)
        {
            SyncCloseButton();
            UpdateCloseIcon();
        }
        else if (change.Property == TagColorProperty)
        {
            _color = InstanceColor.TryParse(TagColor, out var color) ? color : null;
            RefreshThemeTracking();
        }
        else if (change.Property == ColorFit.ModeProperty || change.Property == VariantProperty ||
                 change.Property == IsFilledStatusSolidProperty)
        {
            if (_colorTracker?.IsTracking == true)
            {
                UpdateTagColorVisualState();
            }
        }
        else if (change.Property == RenderScaleAwareBorderThicknessProperty)
        {
            this.SetHeldValue(BorderThicknessProperty, RenderScaleAwareBorderThickness, ref _borderThicknessValue);
        }
    }

    /// <summary>
    /// Returns the key of the control token that holds the main color of a status tag, which lets a design language
    /// give a control its own status colors; <see langword="null" /> makes the tag read the global status color
    /// instead. Consulted when the colors of <see cref="TagColor" /> are resolved, and only for a derived tag
    /// type with a registered token identity.
    /// </summary>
    private protected virtual object? StatusColorTokenKey(TagStatus status) => null;

    /// <summary>
    /// Returns the key of the token the theme draws the text of a tag without a color with in
    /// <paramref name="variant" />, or <see langword="null" /> for a tag without a token identity.
    /// </summary>
    private protected virtual object? DefaultLabelTokenKey(TagVariant variant) => null;

    /// <summary>
    /// The foreground token the current label comes from, which keeps an explicitly set label on an application
    /// background: <c>ColorTextLightSolid</c> for a colored solid tag, the tag's own status color token for tinted and
    /// outline status text, the theme's text token for a tag without a color, and <see langword="null" /> for text
    /// computed from a palette.
    /// </summary>
    // The computed colors are recorded before they are published, so the binding reads the key of the colors it sees.
    internal object? LabelTokenKey => _calculatedColors is not null ? _instanceLabelTokenKey : DefaultLabelTokenKey(Variant);

    private void RefreshThemeTracking()
    {
        if (_color is null)
        {
            _colorTracker?.Dispose();
            ClearCalculatedColors();
            return;
        }
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }

        // Track publishes the first snapshot synchronously, including on reattach.
        _colorTracker ??= new InstanceSurfaceTracker(this, UpdateTagColorVisualState);
        if (_colorTracker.IsTracking)
        {
            UpdateTagColorVisualState();
        }
        else
        {
            _colorTracker.Track(true);
        }
    }

    private void ClearCalculatedColors()
    {
        if (_calculatedColors is null)
        {
            return;
        }
        _calculatedColors = null;
        _instanceLabelTokenKey = null;
        SetColorClasses(null);
        ClearValue(CalculatedBackgroundProperty);
        ClearValue(CalculatedForegroundProperty);
        ClearValue(CalculatedBorderBrushProperty);
    }

    private void SetColorClasses(InstanceColor? color)
    {
        PseudoClasses.Set(TagPseudoClass.PresetColor, color?.Preset is not null);
        PseudoClasses.Set(TagPseudoClass.StatusColor, color?.Status is not null);
        PseudoClasses.Set(TagPseudoClass.CustomColor, color is { IsNamed: false });
    }

    private void UpdateTagColorVisualState()
    {
        if (_color is not { } color || ThemeScope.ResolveContext(this) is not { } context)
        {
            ClearCalculatedColors();
            return;
        }

        var snapshot = context.Snapshot;
        var slot = SurfaceInks.ControlSlot(snapshot, this);
        var appearance = slot is { } index ? snapshot.Controls[index].Appearance : snapshot.Appearance;
        var preferred = SurfaceInks.ReadPreferred(
            OwnerTokenBinding.GetResourceKey(ThemeScope.GetTokenOwner(this), SharedTokenKey.ColorTextLightSolid), null, this);
        var inks = SurfaceInks.Read(s_themeTokenResolver, snapshot, this, preferred);

        if (color.Preset is { } preset)
        {
            // The snapshot already owns the preset scales. Reuse the same sequence for solid label fitting.
            if (!PresetColorPalette.TryResolveSequence(snapshot, preset, appearance, out var sequence) || sequence.Count < 8)
            {
                ClearCalculatedColors();
                return;
            }
            var palette = PresetColorSet.From(sequence);
            var (background, foreground, border) = Variant switch
            {
                TagVariant.Solid    => (palette.DarkColor, inks.Preferred.Color, palette.DarkColor),
                TagVariant.Outlined => (palette.LightColor, palette.TextColor, palette.LightBorderColor),
                TagVariant.Outline  => (Colors.Transparent, palette.DarkColor, palette.DarkColor),
                _                   => (palette.LightColor, palette.TextColor, Colors.Transparent)
            };
            ApplyCalculatedColors(background, foreground, border, snapshot, inks,
                Variant == TagVariant.Solid ? SurfaceScale.FromSequence(sequence, palette.DarkColor) : null);
        }
        else if (color.Status is { } status)
        {
            ApplyStatusColor(status, snapshot, slot, inks);
        }
        else
        {
            var value = color.Value;
            var background = Variant switch
            {
                TagVariant.Solid   => value,
                TagVariant.Outline => Colors.Transparent,
                _                  => PresetColorPalette.ResolveCustom(value, appearance).LightColor
            };
            var border = Variant is TagVariant.Outlined or TagVariant.Outline ? value : Colors.Transparent;
            ApplyCalculatedColors(background, Variant == TagVariant.Solid ? inks.Preferred.Color : value, border,
                snapshot, inks, Variant == TagVariant.Solid ? SurfaceScale.Resolve(s_themeTokenResolver, snapshot, slot, color) : null);
        }
        SetColorClasses(color);
    }

    private void ApplyStatusColor(InstanceStatusColor status, ThemeSnapshot snapshot, int? slot, SurfaceInks inks)
    {
        Color Global(SharedTokenKey kind) => slot is { } index
            ? s_themeTokenResolver.GetEffectiveGlobal<Color>(snapshot, index, (int)kind)
            : s_themeTokenResolver.GetGlobal<Color>(snapshot, (int)kind);

        var (tokenKey, tint, outline) = status switch
        {
            InstanceStatusColor.Success => (StatusColorTokenKey(TagStatus.Success), SharedTokenKey.ColorSuccessBg, SharedTokenKey.ColorSuccessBorder),
            InstanceStatusColor.Info => (StatusColorTokenKey(TagStatus.Info), SharedTokenKey.ColorInfoBg, SharedTokenKey.ColorInfoBorder),
            InstanceStatusColor.Warning => (StatusColorTokenKey(TagStatus.Warning), SharedTokenKey.ColorWarningBg, SharedTokenKey.ColorWarningBorder),
            InstanceStatusColor.Error => (StatusColorTokenKey(TagStatus.Error), SharedTokenKey.ColorErrorBg, SharedTokenKey.ColorErrorBorder),
            _ => (null, SharedTokenKey.ColorPrimaryBg, SharedTokenKey.ColorPrimaryBorder)
        };
        var main = tokenKey is not null && slot is { } own
            ? s_themeTokenResolver.GetOwn<Color>(snapshot, own, tokenKey)
            : Global(SurfaceScale.StatusToken(status));
        var fixedStatus = tokenKey is not null && ThemeTokenResourceProvider.FindSource(this, tokenKey).IsFixed;
        var solid = Variant == TagVariant.Solid || (Variant == TagVariant.Filled && IsFilledStatusSolid);
        var background = solid ? main : Variant == TagVariant.Outline ? Colors.Transparent : Global(tint);
        var border = Variant switch
        {
            TagVariant.Solid or TagVariant.Outline => main,
            TagVariant.Outlined => Global(outline),
            _ => Colors.Transparent
        };
        SurfaceScale? scale = null;
        if (solid)
        {
            scale = fixedStatus ? SurfaceScale.Fixed(main)
                : SurfaceScale.Resolve(s_themeTokenResolver, snapshot, slot, InstanceColor.FromValue(main));
        }
        ApplyCalculatedColors(background, solid ? inks.Preferred.Color : main, border, snapshot, inks, scale,
            fixedStatus, tokenKey);
    }

    private void ApplyCalculatedColors(Color background, Color foreground, Color border, ThemeSnapshot snapshot,
        SurfaceInks inks, SurfaceScale? solidScale, bool fixedStatus = false, object? textTokenKey = null)
    {
        _instanceLabelTokenKey = solidScale.HasValue
            ? OwnerTokenBinding.GetResourceKey(ThemeScope.GetTokenOwner(this), SharedTokenKey.ColorTextLightSolid)
            : textTokenKey;
        var fill = background.A == byte.MaxValue || inks.Backdrop.A != byte.MaxValue
            ? background
            : ColorUtils.OnBackground(background, inks.Backdrop);
        if (solidScale is { } scale && fill.A == byte.MaxValue)
        {
            // ColorFit.Mode = Preserve, or a status color the tag's own token sets explicitly, keeps the fill; only the
            // label is chosen. The solid label keeps the explicit identity of ColorTextLightSolid.
            var paint = InstanceSurface.Resolve(snapshot, SurfaceUsage.SolidLabel,
                inks, new SurfaceColor(fill, ColorFit.Preserves(this) || fixedStatus),
                scale.Shades);
            if (paint.Rest != fill)
            {
                if (border == background)
                {
                    border = paint.Rest;
                }
                background = paint.Rest;
            }
            foreground = paint.Foreground;
        }
        else
        {
            // Tinted and outline text: an explicit own status color is the text and is kept.
            foreground = InstanceSurface.Resolve(snapshot, SurfaceUsage.LabelOnFill,
                inks with { Preferred = new SurfaceColor(foreground, fixedStatus) }, fill, []).Foreground;
        }

        var previous = _calculatedColors;
        _calculatedColors = (background, foreground, border);
        if (previous?.Background != background)
        {
            CalculatedBackground = new ImmutableSolidColorBrush(background);
        }
        if (previous?.Foreground != foreground)
        {
            CalculatedForeground = new ImmutableSolidColorBrush(foreground);
        }
        if (previous?.Border != border)
        {
            CalculatedBorderBrush = new ImmutableSolidColorBrush(border);
        }
    }

    private void UpdateCloseIcon()
    {
        // A PathIcon belongs to one visual parent. Keep the fallback on the tag, never in a shared style value.
        EffectiveCloseIcon = IsClosable && CloseButton is not null
            ? CloseIcon ?? CloseIconTemplate?.Build() ?? new CloseOutlined()
            : null;
    }

    // Creates the close button into the template host while closable, removes it otherwise.
    private void SyncCloseButton()
    {
        if (_closeButtonHost is null)
        {
            return;
        }

        if (!IsClosable)
        {
            ReleaseCloseButton();
            return;
        }

        if (CloseButton is not null || CreateCloseButton() is not { } button)
        {
            return;
        }

        button.Name = CloseButtonPartName;
        button.SetTemplatedParent(this);
        // The host creates this button outside the AXAML template. Its binding ends with the button.
        // A host-only template creates this button after template application, outside its name scope.
        _closeIconBinding = button.Bind(AbstractIconButton.IconProperty, this.GetObservable(EffectiveCloseIconProperty));
        button.Click += HandleCloseRequest;
        CloseButton = button;
        _closeButtonHost.Child = button;
    }

    private void ReleaseCloseButton()
    {
        if (CloseButton is { } button)
        {
            button.Click -= HandleCloseRequest;
            if (_closeButtonHost is not null)
            {
                _closeIconBinding?.Dispose();
                if (ReferenceEquals(_closeButtonHost.Child, button))
                {
                    _closeButtonHost.Child = null;
                }
                button.SetTemplatedParent(null);
            }
        }
        CloseButton = null;
        _closeIconBinding = null;
    }

    private void HandleCloseRequest(object? sender, RoutedEventArgs e)
    {
        if (IsClosable && CloseButton is { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } button &&
            ReferenceEquals(sender, button) && ReferenceEquals(e.Source, button) && button.IsAttachedToVisualTree())
        {
            RaiseEvent(new RoutedEventArgs(ClosedEvent, this));
        }
    }
}
