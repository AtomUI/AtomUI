using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A preset for the button color and variant. Each explicit value overrides its part of the preset.
/// </summary>
public enum ButtonType
{
    /// <summary>
    /// Standard button. It is outlined and neutral, or solid and primary while <see cref="Button.Variant" />
    /// is <see cref="ButtonVariant.Solid" />, and it takes the danger color while
    /// <see cref="Button.IsDanger" /> is set.
    /// </summary>
    Default,
    /// <summary>
    /// Button with a dashed border, drawn in the <see cref="ButtonVariant.Dashed" /> style.
    /// </summary>
    Dashed,
    /// <summary>
    /// Button in the <see cref="ButtonVariant.Solid" /> style with the primary color, which is the danger
    /// color while <see cref="Button.IsDanger" /> is set.
    /// </summary>
    Primary,
    /// <summary>
    /// Button in the <see cref="ButtonVariant.Link" /> style: text without border or background, in the
    /// link color of the theme.
    /// </summary>
    Link,
    /// <summary>
    /// Button in the <see cref="ButtonVariant.Text" /> style: text without border; the background appears
    /// only while the button is hovered or pressed.
    /// </summary>
    Text
}

/// <summary>
/// The button of the desktop library. On top of <see cref="AbstractButton" /> it adds the visual kind
/// (<see cref="ButtonType" />), the shape of the frame (<see cref="Shape" />), the ghost, danger and loading looks,
/// a size step and icon placement. The effective shape also determines the focus outline and interaction feedback.
/// </summary>
[PseudoClasses(":custom-loading-icon", ButtonPseudoClass.DefaultType,
    ButtonPseudoClass.DashedType,
    ButtonPseudoClass.PrimaryType,
    ButtonPseudoClass.LinkType,
    ButtonPseudoClass.TextType)]
public partial class Button : AbstractButton,
                              ICustomizableSizeTypeAware,
                              IInteractionEffectAwareControl,
                              ICompactSpaceAware,
                              IFormItemAware,
                              IFocusOutlineShapeProvider
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ButtonType" /> property.
    /// </summary>
    public static readonly StyledProperty<ButtonType> ButtonTypeProperty =
        AvaloniaProperty.Register<Button, ButtonType>(nameof(ButtonType));

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public new static readonly StyledProperty<ButtonShape> ShapeProperty =
        AbstractButton.ShapeProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="IsDanger" /> property.
    /// </summary>
    public new static readonly StyledProperty<bool> IsDangerProperty =
        AbstractButton.IsDangerProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="IsGhost" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsGhostProperty =
        AvaloniaProperty.Register<Button, bool>(nameof(IsGhost));

    /// <summary>
    /// Identifies the <see cref="IsLoading" /> property.
    /// </summary>
    public new static readonly StyledProperty<bool> IsLoadingProperty =
        AbstractButton.IsLoadingProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="LoadingIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> LoadingIconProperty =
        AvaloniaProperty.Register<Button, PathIcon?>(nameof(LoadingIcon));

    /// <summary>
    /// Gets or sets the icon used while loading. A non-null icon takes precedence over
    /// <see cref="LoadingIndicatorTemplate" />. Use the template to share a style across buttons.
    /// </summary>
    public PathIcon? LoadingIcon
    {
        get => GetValue(LoadingIconProperty);
        set => SetValue(LoadingIconProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="LoadingIndicatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LoadingIndicatorTemplateProperty =
        AvaloniaProperty.Register<Button, IDataTemplate?>(nameof(LoadingIndicatorTemplate));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="ContentPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<Button, Thickness>(nameof(ContentPadding));

    /// <summary>
    /// Identifies the <see cref="IsIconVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsIconVisibleProperty =
        AvaloniaProperty.Register<Button, bool>(nameof(IsIconVisible), true);

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public new static readonly StyledProperty<PathIcon?> IconProperty =
        AbstractButton.IconProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="IconWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> IconWidthProperty =
        AvaloniaProperty.Register<Button, double>(nameof(IconWidth));

    /// <summary>
    /// Identifies the <see cref="IconHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> IconHeightProperty =
        AvaloniaProperty.Register<Button, double>(nameof(IconHeight));

    /// <summary>
    /// Identifies the <see cref="IconPlacement" /> property.
    /// </summary>
    public new static readonly StyledProperty<ButtonIconPlacement> IconPlacementProperty =
        AbstractButton.IconPlacementProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="IsVisualFeedbackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="Color" /> property.
    /// </summary>
    public new static readonly StyledProperty<ButtonColor?> ColorProperty =
        AbstractButton.ColorProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="Variant" /> property.
    /// </summary>
    public new static readonly StyledProperty<ButtonVariant?> VariantProperty =
        AbstractButton.VariantProperty.AddOwner<Button>();

    /// <summary>
    /// Identifies the <see cref="IsEffectiveIconVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<Button, bool> IsEffectiveIconVisibleProperty =
        AvaloniaProperty.RegisterDirect<Button, bool>(
            nameof(IsEffectiveIconVisible),
            o => o.IsEffectiveIconVisible);

    /// <summary>
    /// Identifies the <see cref="EffectiveBorderThickness" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> EffectiveBorderThicknessProperty =
        AvaloniaProperty.Register<Button, Thickness>(
            nameof(EffectiveBorderThickness));

    /// <summary>
    /// Identifies the <see cref="EffectiveCornerRadius" /> property.
    /// </summary>
    public static readonly DirectProperty<Button, CornerRadius> EffectiveCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<Button, CornerRadius>(nameof(EffectiveCornerRadius),
            o => o.EffectiveCornerRadius,
            (o, v) => o.EffectiveCornerRadius = v);

    /// <summary>
    /// Preset used for each unspecified color or variant. The default is <see cref="ButtonType.Default" />.
    /// </summary>
    public ButtonType ButtonType
    {
        get => GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }

    /// <summary>
    /// Shape of the button frame. The button never measures taller than wide. <see cref="ButtonShape.Circle" />
    /// measures square and <see cref="ButtonShape.Round" /> at least one and a half times as wide as high, and
    /// both take their corner radius from the measured height; <see cref="ButtonShape.Rectangular" /> forces
    /// square corners. The default theme pads a circle with its circle padding instead of
    /// <see cref="ContentPadding" />.
    /// </summary>
    public new ButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>
    /// Uses the danger color when <see cref="Color" /> is unset and raises the <c>:danger</c> pseudo-class.
    /// </summary>
    public new bool IsDanger
    {
        get => GetValue(IsDangerProperty);
        set => SetValue(IsDangerProperty, value);
    }

    /// <summary>
    /// Makes the button a ghost button: its background stays transparent and it casts no shadow, whatever its
    /// color and variant. A ghost button is painted in the <see cref="ButtonVariant.Outlined" /> style even when
    /// its type or <see cref="Variant" /> resolves to <see cref="ButtonVariant.Solid" />.
    /// </summary>
    public bool IsGhost
    {
        get => GetValue(IsGhostProperty);
        set => SetValue(IsGhostProperty, value);
    }

    /// <summary>
    /// Switches the button to its loading look: it raises the <c>loading</c> pseudo-class, with which the
    /// themes replace <see cref="Icon" /> with a spinning loading icon, and the wave animation is not played.
    /// The button stays enabled.
    /// </summary>
    public new bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>
    /// The template used to create the indicator while the button is loading.
    /// </summary>
    public IDataTemplate? LoadingIndicatorTemplate
    {
        get => GetValue(LoadingIndicatorTemplateProperty);
        set => SetValue(LoadingIndicatorTemplateProperty, value);
    }

    /// <summary>
    /// Size step of the button, <c>Middle</c> by default. The default theme takes the minimum height, font
    /// size, <see cref="ContentPadding" />, corner radius and icon size from it; <c>Custom</c> sets no minimum
    /// height. The value is set on the button itself and does not inherit.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Padding between the frame and the content of a button that shows content. The default theme sets it
    /// from the content padding of the <see cref="SizeType" /> and copies it into
    /// <see cref="TemplatedControl.Padding" />; a value set here applies to every size. It is ignored for an
    /// icon-only button and for a <see cref="ButtonShape.Circle" /> button, which pad with the icon-only
    /// padding and the circle padding of the theme.
    /// </summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the regular icon may be shown. The default is true.
    /// Hiding the icon preserves its binding and does not hide the loading indicator.
    /// </summary>
    public bool IsIconVisible
    {
        get => GetValue(IsIconVisibleProperty);
        set => SetValue(IsIconVisibleProperty, value);
    }

    /// <summary>
    /// Icon displayed next to the content. The loading indicator takes its place during loading.
    /// An icon without content selects the icon-only padding.
    /// </summary>
    public new PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Width of <see cref="Icon" /> and of the loading icon, in device-independent pixels. The default theme
    /// sets it from the icon size of the <see cref="SizeType" />, or from the icon-only size while an icon-only
    /// button is loading. The registered value is 0, so a theme must set the property for the icon to be seen.
    /// </summary>
    public double IconWidth
    {
        get => GetValue(IconWidthProperty);
        set => SetValue(IconWidthProperty, value);
    }

    /// <summary>
    /// Height of <see cref="Icon" /> and of the loading icon, in device-independent pixels. The default theme
    /// sets it from the icon size of the <see cref="SizeType" />, or from the icon-only size while an icon-only
    /// button is loading. The registered value is 0, so a theme must set the property for the icon to be seen.
    /// </summary>
    public double IconHeight
    {
        get => GetValue(IconHeightProperty);
        set => SetValue(IconHeightProperty, value);
    }

    /// <summary>
    /// Side of the content the icon is placed on, <see cref="ButtonIconPlacement.Start" /> by default. The
    /// default theme docks <see cref="Icon" /> to the left of the content for
    /// <see cref="ButtonIconPlacement.Start" /> and to the right for <see cref="ButtonIconPlacement.End" />,
    /// each with its own icon margin; it has no effect on an icon-only button.
    /// </summary>
    public new ButtonIconPlacement IconPlacement
    {
        get => GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>
    /// Enables the motion of the button while <see langword="true" />: the color transitions of the default
    /// theme and the wave animation that runs when the button is released. The default theme sets it from the
    /// <c>EnableMotion</c> token; a value set on the button replaces that.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Enables interaction feedback while <see langword="true" />. It runs when a pressed button is interacted with,
    /// and only while <see cref="IsMotionEnabled" /> is also <see langword="true" />, the button is not loading
    /// and its effective variant is <see cref="ButtonVariant.Solid" />,
    /// <see cref="ButtonVariant.Outlined" /> or <see cref="ButtonVariant.Dashed" />. The default theme sets it
    /// from the <c>EnableInteractionEffect</c> token; a value set on the button replaces that.
    /// </summary>
    /// <remarks>
    /// Only extra visual effects are affected. Hover and focus cues remain available.
    /// </remarks>
    public bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    /// <summary>
    /// Overrides the preset color and <see cref="IsDanger" /> independently of the variant.
    /// Clear this value to restore the current preset color.
    /// </summary>
    public new ButtonColor? Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>
    /// Overrides the preset variant independently of the color. A ghost button draws a solid variant
    /// as an outline. Clear this value to restore the current preset variant.
    /// </summary>
    public new ButtonVariant? Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    private bool _effectiveIconVisible;

    /// <summary>
    /// Whether the ordinary icon is present, allowed by the host and visible outside loading.
    /// </summary>
    public bool IsEffectiveIconVisible
    {
        get => _effectiveIconVisible;
        private set => SetAndRaise(IsEffectiveIconVisibleProperty, ref _effectiveIconVisible, value);
    }

    /// <summary>
    /// Effective border thickness applied by the button template frame after accounting for variant, borderless
    /// states and compact-space adjustments.
    /// </summary>
    public Thickness EffectiveBorderThickness
    {
        get => GetValue(EffectiveBorderThicknessProperty);
        set => SetValue(EffectiveBorderThicknessProperty, value);
    }

    private CornerRadius _effectiveCornerRadius;

    /// <summary>
    /// Effective corner radius applied by the button template frame after accounting for button shape,
    /// compact-space position and any host-imposed radius.
    /// </summary>
    public CornerRadius EffectiveCornerRadius
    {
        get => _effectiveCornerRadius;
        internal set => SetAndRaise(EffectiveCornerRadiusProperty, ref _effectiveCornerRadius, value);
    }

    #endregion

    #region 内部属性定义

    // A theme state fill that the generated appearance does not carry (disabled fills, an open flyout, a host's add-on
    // or tour button): theme styles publish it here and project it onto Background, so it is never taken for an
    // application fill.
    internal static readonly StyledProperty<IBrush?> ThemeFillProperty =
        AvaloniaProperty.Register<Button, IBrush?>(nameof(ThemeFill));

    internal static readonly DirectProperty<Button, ButtonVariantAppearance> VariantAppearanceProperty =
        AvaloniaProperty.RegisterDirect<Button, ButtonVariantAppearance>(
            nameof(VariantAppearance), button => button.VariantAppearance);

    /// <summary>
    /// Corner radius imposed by a hosting control that splits one visual frame over several Buttons (SplitButton). It
    /// replaces <see cref="TemplatedControl.CornerRadius" /> as the base of <see cref="EffectiveCornerRadius" /> so the
    /// public property keeps the theme and user values.
    /// </summary>
    internal static readonly StyledProperty<CornerRadius?> HostCornerRadiusProperty =
        AvaloniaProperty.Register<Button, CornerRadius?>(nameof(HostCornerRadius));

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<Button>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<Button>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<Button>();

    internal static readonly DirectProperty<Button, bool> UsesThemeRecipeProperty =
        AvaloniaProperty.RegisterDirect<Button, bool>(nameof(UsesThemeRecipe), button => button.UsesThemeRecipe);

    internal static readonly DirectProperty<Button, bool> DisablesWithOpacityProperty =
        AvaloniaProperty.RegisterDirect<Button, bool>(nameof(DisablesWithOpacity),
            button => button.DisablesWithOpacity);

    internal static readonly DirectProperty<Button, double> ThemeDisabledOpacityProperty =
        AvaloniaProperty.RegisterDirect<Button, double>(nameof(ThemeDisabledOpacity),
            button => button.ThemeDisabledOpacity);

    internal static readonly DirectProperty<Button, bool> PressMovesProperty =
        AvaloniaProperty.RegisterDirect<Button, bool>(nameof(PressMoves), button => button.PressMoves);

    internal static readonly DirectProperty<Button, bool> UnderlinesLinkOnHoverProperty =
        AvaloniaProperty.RegisterDirect<Button, bool>(nameof(UnderlinesLinkOnHover),
            button => button.UnderlinesLinkOnHover);

    internal static readonly StyledProperty<bool> IsExternalPopupTriggerProperty =
        AvaloniaProperty.Register<Button, bool>(nameof(IsExternalPopupTrigger));

    internal static readonly StyledProperty<bool> IsExternalPopupOpenProperty =
        AvaloniaProperty.Register<Button, bool>(nameof(IsExternalPopupOpen));

    internal IBrush? ThemeFill
    {
        get => GetValue(ThemeFillProperty);
        set => SetValue(ThemeFillProperty, value);
    }

    private ButtonVariantAppearance _variantAppearance;

    internal ButtonVariantAppearance VariantAppearance
    {
        get => _variantAppearance;

        private set
        {
            SetAndRaise(VariantAppearanceProperty, ref _variantAppearance, value);
            if (PressMoves)
            {
                PseudoClasses.Set(":pressed-text", value.TextPressed is not null);
                PseudoClasses.Set(":pressed-background", value.BackgroundPressed is not null);
                PseudoClasses.Set(":pressed-border", value.BorderPressed is not null);
            }
        }
    }

    internal CornerRadius? HostCornerRadius
    {
        get => GetValue(HostCornerRadiusProperty);
        set => SetValue(HostCornerRadiusProperty, value);
    }

    internal SpaceItemPosition? CompactSpaceItemPosition
    {
        get => GetValue(CompactSpaceItemPositionProperty);
        set => SetValue(CompactSpaceItemPositionProperty, value);
    }

    internal Orientation CompactSpaceOrientation
    {
        get => GetValue(CompactSpaceOrientationProperty);
        set => SetValue(CompactSpaceOrientationProperty, value);
    }

    internal bool IsUsedInCompactSpace
    {
        get => GetValue(IsUsedInCompactSpaceProperty);
        set => SetValue(IsUsedInCompactSpaceProperty, value);
    }

    private bool _usesThemeRecipe;

    // The recipe color model; see AbstractButtonGeometryToken.RecipeVariants.
    internal bool UsesThemeRecipe
    {
        get => _usesThemeRecipe;
        private set => SetAndRaise(UsesThemeRecipeProperty, ref _usesThemeRecipe, value);
    }

    private bool _disablesWithOpacity;

    // Disabled buttons keep their colors at ThemeDisabledOpacity instead of the gray disabled paint.
    internal bool DisablesWithOpacity
    {
        get => _disablesWithOpacity;
        private set => SetAndRaise(DisablesWithOpacityProperty, ref _disablesWithOpacity, value);
    }

    private double _themeDisabledOpacity = 1;

    internal double ThemeDisabledOpacity
    {
        get => _themeDisabledOpacity;
        private set => SetAndRaise(ThemeDisabledOpacityProperty, ref _themeDisabledOpacity, value);
    }

    private bool _pressMoves;

    // Pressing moves the button instead of switching to the pressed colors.
    internal bool PressMoves
    {
        get => _pressMoves;
        private set => SetAndRaise(PressMovesProperty, ref _pressMoves, value);
    }

    private bool _underlinesLinkOnHover;

    internal bool UnderlinesLinkOnHover
    {
        get => _underlinesLinkOnHover;
        private set => SetAndRaise(UnderlinesLinkOnHoverProperty, ref _underlinesLinkOnHover, value);
    }

    internal bool IsExternalPopupTrigger
    {
        get => GetValue(IsExternalPopupTriggerProperty);
        set => SetValue(IsExternalPopupTriggerProperty, value);
    }

    internal bool IsExternalPopupOpen
    {
        get => GetValue(IsExternalPopupOpenProperty);
        set => SetValue(IsExternalPopupOpenProperty, value);
    }

    #endregion

    private static readonly ThemeTokenResolver s_themeTokenResolver = new();
    private InteractionEffectHost? _pressFeedback;
    private bool _feedbackGesture;
    private bool _feedbackActivated;
    private InteractionEffectInputSource _activationSource = InteractionEffectInputSource.Automation;
    private IDisposable? _themeScopeSubscription;
    private CornerRadius? _shapeCornerRadius;
    private EventHandler? _formValueChanged;

    static Button()
    {
        TransitionsProperty.OverrideMetadata<Button>(new StyledPropertyMetadata<Transitions?>(
            coerce: static (owner, transitions) => ((Button)owner).CoercePaintTransitions(transitions)));
        AffectsMeasure<Button>(SizeTypeProperty,
            ShapeProperty,
            IconProperty,
            IconWidthProperty,
            IconHeightProperty,
            IconPlacementProperty,
            CompactSpaceItemPositionProperty,
            CompactSpaceOrientationProperty);
        AffectsRender<Button>(ButtonTypeProperty,
            IsDangerProperty,
            IsGhostProperty,
            ColorProperty,
            VariantProperty);
    }

    /// <summary>
    /// Calls the base member, then subscribes to the theme token resolver and applies the theme appearance.
    /// The subscription replaces one left by an earlier attachment and is disposed in
    /// <see cref="OnDetachedFromLogicalTree" />. Derived overrides must call the base member.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        _themeScopeSubscription?.Dispose();
        _themeScopeSubscription = s_themeTokenResolver.Subscribe(
            this,
            _ => ConfigureThemeAppearance());
        ConfigureThemeAppearance();
        UpdateApplicationBackground();
    }

    /// <summary>
    /// Disposes the theme token subscription, then calls the base member. Derived overrides must call the base
    /// member.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        CancelFeedback();
        InteractionEffectHost.CancelFor(this);
        _themeScopeSubscription?.Dispose();
        _themeScopeSubscription = null;
        _applicationBackgroundSubscription?.Dispose();
        _applicationBackgroundSubscription = null;
        _applicationBackground = null;
        base.OnDetachedFromLogicalTree(e);
    }

    /// <summary>
    /// Cancels feedback from the previous template and initializes the current frame and pseudo-classes.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        CancelFeedback();
        InteractionEffectHost.CancelFor(this);
        base.OnApplyTemplate(e);
        UpdateButtonTypePseudoClasses();
        ConfigureEffectiveCornerRadius();
    }

    /// <summary>
    /// Measures the content and applies the shape to the result: the width is never smaller than the height,
    /// a circle measures square and a round button at least one and a half times as wide as high. For those two
    /// shapes the measured height also becomes the effective corner radius, without changing
    /// <see cref="TemplatedControl.CornerRadius" />.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var size         = LayoutHelper.ApplyLayoutConstraints(this, base.MeasureOverride(availableSize));
        var targetWidth  = size.Width;
        var targetHeight = size.Height;

        targetWidth = Math.Max(targetWidth, targetHeight);

        if (Shape == ButtonShape.Circle)
        {
            targetWidth = targetHeight;
        }
        else if (Shape == ButtonShape.Round)
        {
            targetWidth = Math.Max(targetWidth, targetHeight + targetHeight / 2);
        }

        // Circle and Round radii follow the measured height. They feed the internal EffectiveCornerRadius only, so
        // the public CornerRadius keeps the theme value and any user value.
        CornerRadius? shapeCornerRadius = Shape is ButtonShape.Circle or ButtonShape.Round
            ? new CornerRadius(targetHeight)
            : null;
        if (shapeCornerRadius != _shapeCornerRadius)
        {
            _shapeCornerRadius = shapeCornerRadius;
            ConfigureEffectiveCornerRadius();
        }

        return new Size(targetWidth, targetHeight);
    }

    /// <summary>
    /// Updates the affected visual state and cancels feedback when loading begins or feedback is disabled.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AtomUI.Controls.ColorFit.ModeProperty && _presetScale is not null)
        {
            PublishVariantAppearance();
        }
        if (change.Property == BackgroundProperty || change.Property == ThemeFillProperty)
        {
            UpdateApplicationBackground();
        }
        if (change.Property == LoadingIconProperty)
        {
            PseudoClasses.Set(":custom-loading-icon", LoadingIcon is not null);
        }

        if (change.Property == IconProperty ||
            change.Property == IsIconVisibleProperty ||
            change.Property == IsLoadingProperty)
        {
            IsEffectiveIconVisible = Icon is not null && IsIconVisible && !IsLoading;
        }

        if (change.Property == FlyoutProperty)
        {
            PseudoClasses.Set(":popup-trigger", Flyout is not null);
        }

        if ((change.Property == IsVisualFeedbackEnabledProperty && !IsVisualFeedbackEnabled) ||
            (change.Property == IsLoadingProperty && IsLoading))
        {
            CancelFeedback();
            InteractionEffectHost.CancelFor(this);
        }

        if (change.Property == ButtonTypeProperty || change.Property == IsGhostProperty)
        {
            RefreshEffectiveButtonState();
        }

        if (change.Property == ButtonTypeProperty)
        {
            UpdateButtonTypePseudoClasses();
        }

        if (change.Property == BorderThicknessProperty)
        {
            ConfigureEffectiveBorderThickness();
        }

        if (ShouldConfigureEffectiveCornerRadius(change.Property))
        {
            ConfigureEffectiveCornerRadius();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && IsEffectivelyEnabled)
        {
            BeginFeedback(InteractionEffectInputSource.Pointer, e.GetPosition(this));
        }
        base.OnPointerPressed(e);
        if (!IsPressed)
        {
            CompleteFeedback();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.InitialPressMouseButton == MouseButton.Left)
        {
            CompleteFeedback();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        FinishOrCancelFeedback();
        base.OnPointerCaptureLost(e);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Space && IsFocused && !_feedbackGesture)
        {
            BeginFeedback(InteractionEffectInputSource.Keyboard, null);
        }
        _activationSource = InteractionEffectInputSource.Keyboard;
        try
        {
            base.OnKeyDown(e);
        }
        finally
        {
            _activationSource = InteractionEffectInputSource.Automation;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e.Key == Key.Space)
        {
            CompleteFeedback();
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        FinishOrCancelFeedback();
        base.OnLostFocus(e);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (IsEffectivelyEnabled && CanPlayFeedback())
        {
            if (_feedbackGesture)
            {
                _feedbackActivated = true;
                _pressFeedback?.Accept();
            }
            else
            {
                InteractionEffectHost.Activate(this, DefaultFeedback, _activationSource, null,
                    EffectiveCornerRadius, AntDesignWaveEffect.ResolveBrush(BorderBrush, Background));
            }
        }
        base.OnClick();
    }

    /// <summary>
    /// Updates the border and paint for the resolved color, variant and ghost state.
    /// </summary>
    protected override void OnEffectiveButtonStateChanged()
    {
        ConfigureEffectiveBorderThickness();
        // Attachment resolves the initial palette once the button has its actual theme and Token owner.
        if (_themeScopeSubscription is not null)
        {
            ConfigureVariantThemeVariables();
        }
    }

    /// <summary>
    /// Turns <see cref="ButtonVariant.Solid" /> into <see cref="ButtonVariant.Outlined" /> for a ghost button
    /// and returns every other variant unchanged. It runs before a variant is stored as the effective variant,
    /// for a set <see cref="Variant" /> as well as for the fallback.
    /// </summary>
    /// <param name="variant">
    /// The variant resolved from <see cref="Variant" /> or from the fallback.
    /// </param>
    protected override ButtonVariant NormalizeVariant(ButtonVariant variant) =>
        IsGhost && variant == ButtonVariant.Solid ? ButtonVariant.Outlined : variant;

    /// <summary>
    /// Resolves the preset defaults. A default button with a solid variant uses the primary color.
    /// </summary>
    protected override (ButtonColor Color, ButtonVariant Variant) ResolveFallbackColorAndVariant()
    {
        var variant = ButtonType switch
        {
            ButtonType.Primary => ButtonVariant.Solid,
            ButtonType.Dashed => ButtonVariant.Dashed,
            ButtonType.Link => ButtonVariant.Link,
            ButtonType.Text => ButtonVariant.Text,
            _ => ButtonVariant.Outlined
        };
        var primary = ButtonType == ButtonType.Primary ||
                      (ButtonType == ButtonType.Default && Variant == ButtonVariant.Solid);
        return (IsDanger ? ButtonColor.Danger : primary ? ButtonColor.Primary : ButtonColor.Default, variant);
    }

    #region 实现 CompactSpace 接口

    void ICompactSpaceAware.NotifyPositionChange(SpaceItemPosition? position)
    {
        IsUsedInCompactSpace     = position != null;
        CompactSpaceItemPosition = position;
    }

    void ICompactSpaceAware.NotifyOrientationChange(Orientation orientation)
    {
        CompactSpaceOrientation = orientation;
    }

    bool ICompactSpaceAware.IsAlwaysActiveZIndex()
    {
        return EffectiveVariant == ButtonVariant.Solid;
    }

    double ICompactSpaceAware.GetBorderThickness() => GetBorderThicknessForCompactSpace();

    /// <summary>
    /// Border width this button reports to a compact <c>Space</c>, which offsets each item of the group by a
    /// multiple of it: the left border in a horizontal space, the top border in a vertical one, and 0 while the
    /// button is not used in compact space. It is called through
    /// <c>ICompactSpaceAware.GetBorderThickness</c>; override it to report a different width.
    /// </summary>
    /// <returns>
    /// The border width in device-independent pixels.
    /// </returns>
    protected virtual double GetBorderThicknessForCompactSpace()
    {
        if (!IsUsedInCompactSpace)
        {
            return 0.0;
        }

        return CompactSpaceOrientation == Orientation.Horizontal ? EffectiveBorderThickness.Left : EffectiveBorderThickness.Top;
    }

    #endregion

    #region 实现 FormItem 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Called when a form writes a value into this control through <c>IFormItemAware.SetFormValue</c>, which
    /// a form item does for values that do not come from the user. A button keeps no form value, so the
    /// default does nothing; override it to react to the value.
    /// </summary>
    /// <param name="value">
    /// The value the form writes, of the type that <see cref="NotifyGetFormValue" /> returns.
    /// </param>
    protected virtual void NotifySetFormValue(object? value)
    {
    }

    /// <summary>
    /// Returns the value a form reads from this control through <c>IFormItemAware.GetFormValue</c>, which
    /// becomes the value of the form item and of its field. A button keeps no form value, so the default
    /// returns <see langword="null" />; override it to report one.
    /// </summary>
    /// <returns>
    /// <see langword="null" /> in the default implementation.
    /// </returns>
    protected virtual object? NotifyGetFormValue()
    {
        return null;
    }

    /// <summary>
    /// Called when the form item that holds this control is reset and has no initial value to restore. A
    /// button keeps no form value, so the default does nothing; override it to reset state kept for the form.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
    }

    /// <summary>
    /// Called when the form item that holds this control updates its validation state, also with
    /// <c>FormValidateStatus.Validating</c> while a validation runs. A button shows no validation feedback, so
    /// the default does nothing; override it to react to the status.
    /// </summary>
    /// <param name="status">
    /// The new validation status of the form item.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    #region 实现 FocusOutlineShapeProvider 接口

    // Round and circle shapes are expressed by the effective radius, not by CornerRadius.
    CornerRadius IFocusOutlineShapeProvider.FocusOutlineCornerRadius => EffectiveCornerRadius;

    Thickness IFocusOutlineShapeProvider.FocusOutlineBorderThickness => EffectiveBorderThickness;

    #endregion

    private void ConfigureThemeAppearance()
    {
        var behavior = ButtonBehavior.Get(this);
        _behavior             = behavior;
        UsesThemeRecipe       = behavior.RecipeVariants;
        DisablesWithOpacity   = behavior.DisabledByOpacity;
        ThemeDisabledOpacity  = behavior.DisabledByOpacity ? behavior.DisabledOpacity : 1;
        PressMoves            = behavior.PressMoves;
        UnderlinesLinkOnHover = behavior.UnderlineLinkOnHover;
        PseudoClasses.Set(":link-underlined", behavior.UnderlineLinkAtRest);
        ConfigureVariantThemeVariables();
    }

    private InteractionEffect DefaultFeedback => IsBorderedVariant(EffectiveVariant)
        ? AntDesignWaveEffect.Default : InteractionEffect.None;

    private bool CanPlayFeedback() => !IsLoading && InteractionEffectAwareControlProperty.IsEnabled(this);

    private void BeginFeedback(InteractionEffectInputSource source, Point? position)
    {
        CancelFeedback();
        _feedbackGesture = true;
        if (CanPlayFeedback())
        {
            _pressFeedback = InteractionEffectHost.Begin(this, DefaultFeedback, source, position,
                EffectiveCornerRadius, AntDesignWaveEffect.ResolveBrush(BorderBrush, Background));
        }
    }

    private void CompleteFeedback()
    {
        var press = _pressFeedback;
        var activated = _feedbackActivated;
        _pressFeedback = null;
        _feedbackGesture = false;
        _feedbackActivated = false;
        press?.Complete(activated);
    }

    private void FinishOrCancelFeedback()
    {
        // A Click handler (such as opening a flyout or dialog) can synchronously transfer focus or
        // capture while OnPointerReleased is still unwinding; once OnClick has accepted the gesture,
        // complete it so the activation feedback still plays.
        if (_feedbackActivated)
        {
            CompleteFeedback();
        }
        else
        {
            CancelFeedback();
        }
    }

    private void CancelFeedback()
    {
        var press = _pressFeedback;
        _pressFeedback = null;
        _feedbackGesture = false;
        _feedbackActivated = false;
        press?.Cancel();
    }

    private void ConfigureEffectiveBorderThickness()
    {
        EffectiveBorderThickness = IsBorderedVariant(EffectiveVariant) ? BorderThickness : default;
    }

    private static bool IsBorderedVariant(ButtonVariant variant)
    {
        return variant == ButtonVariant.Outlined ||
               variant == ButtonVariant.Dashed ||
               variant == ButtonVariant.Solid;
    }

    private static bool TryGetPresetPrimaryColor(ButtonColor color, out PresetPrimaryColor presetColor)
    {
        switch (color)
        {
            case ButtonColor.Red:
                presetColor = PresetPrimaryColor.Red;
                return true;
            case ButtonColor.Volcano:
                presetColor = PresetPrimaryColor.Volcano;
                return true;
            case ButtonColor.Orange:
                presetColor = PresetPrimaryColor.Orange;
                return true;
            case ButtonColor.Gold:
                presetColor = PresetPrimaryColor.Gold;
                return true;
            case ButtonColor.Yellow:
                presetColor = PresetPrimaryColor.Yellow;
                return true;
            case ButtonColor.Lime:
                presetColor = PresetPrimaryColor.Lime;
                return true;
            case ButtonColor.Green:
                presetColor = PresetPrimaryColor.Green;
                return true;
            case ButtonColor.Cyan:
                presetColor = PresetPrimaryColor.Cyan;
                return true;
            case ButtonColor.Blue:
                presetColor = PresetPrimaryColor.Blue;
                return true;
            case ButtonColor.GeekBlue:
                presetColor = PresetPrimaryColor.GeekBlue;
                return true;
            case ButtonColor.Purple:
                presetColor = PresetPrimaryColor.Purple;
                return true;
            case ButtonColor.Pink:
                presetColor = PresetPrimaryColor.Pink;
                return true;
            case ButtonColor.Magenta:
                presetColor = PresetPrimaryColor.Magenta;
                return true;
            case ButtonColor.Grey:
                presetColor = PresetPrimaryColor.Grey;
                return true;
            default:
                presetColor = PresetPrimaryColor.Grey;
                return false;
        }
    }

    private void ConfigureEffectiveCornerRadius()
    {
        EffectiveCornerRadius = CompactSpace.CalculateEffectiveCornerRadius(
            Shape == ButtonShape.Rectangular ? default : _shapeCornerRadius ?? HostCornerRadius ?? CornerRadius,
            IsUsedInCompactSpace,
            CompactSpaceItemPosition,
            CompactSpaceOrientation);
    }

    private bool ShouldConfigureEffectiveCornerRadius(AvaloniaProperty property)
    {
        return property == CornerRadiusProperty ||
               property == HostCornerRadiusProperty ||
               property == ShapeProperty ||
               property == CompactSpaceItemPositionProperty ||
               property == CompactSpaceOrientationProperty;
    }

    private void UpdateButtonTypePseudoClasses()
    {
        PseudoClasses.Set(ButtonPseudoClass.DefaultType, ButtonType == ButtonType.Default);
        PseudoClasses.Set(ButtonPseudoClass.DashedType, ButtonType == ButtonType.Dashed);
        PseudoClasses.Set(ButtonPseudoClass.PrimaryType, ButtonType == ButtonType.Primary);
        PseudoClasses.Set(ButtonPseudoClass.LinkType, ButtonType == ButtonType.Link);
        PseudoClasses.Set(ButtonPseudoClass.TextType, ButtonType == ButtonType.Text);
    }
}
