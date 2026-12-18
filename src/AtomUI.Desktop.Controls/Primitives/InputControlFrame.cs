using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Input;
using AtomUI.Theme;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

[Flags]
internal enum InputFrameAppearance
{
    TransparentOutlineBorder = 1,
    MutedSelectIndicator = 2,
    BottomOutlineBorder = 4,
    ShowOutlineOnHover = 8
}

/// <summary>
/// Shared visual state owner for controls that render an AtomUI input surface.
/// Layout-specific decorated boxes derive from this type; they do not own a
/// second validation or variant state machine.
/// </summary>
internal class InputControlFrame : ContentControl,
                                   ICustomizableSizeTypeAware,
                                   IMotionAwareControl,
                                   IInputControlStatusAware,
                                   IInputControlStyleVariantAware
{
    #region 公共属性定义

    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<InputControlFrame>();

    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<InputControlFrame>();

    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<InputControlFrame>();

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<InputControlFrame>();

    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<InputControlFrame>();

    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    public FormValidateStatus FormStatus
    {
        get => GetValue(FormStatusProperty);
        internal set => SetCurrentValue(FormStatusProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<InputControlFrame>();

    internal static readonly DirectProperty<InputControlFrame, InputControlStatus> EffectiveStatusProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, InputControlStatus>(
            nameof(EffectiveStatus),
            o => o.EffectiveStatus,
            (o, value) => o.EffectiveStatus = value);

    internal static readonly DirectProperty<InputControlFrame, bool> IsInnerBoxHoverProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, bool>(
            nameof(IsInnerBoxHover),
            o => o.IsInnerBoxHover,
            (o, value) => o.IsInnerBoxHover = value);

    internal static readonly DirectProperty<InputControlFrame, bool> IsInnerBoxPressedProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, bool>(
            nameof(IsInnerBoxPressed),
            o => o.IsInnerBoxPressed,
            (o, value) => o.IsInnerBoxPressed = value);

    internal static readonly DirectProperty<InputControlFrame, bool> IsInputFocusWithinProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, bool>(
            nameof(IsInputFocusWithin),
            o => o.IsInputFocusWithin,
            (o, value) => o.IsInputFocusWithin = value);

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<InputControlFrame>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<InputControlFrame>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<InputControlFrame>();

    /// <summary>
    /// Border brush set on the root of the hosting input control, template-bound by the host. When set, the theme
    /// projects it onto <see cref="TemplatedControl.BorderBrush" /> after every state brush (antd <c>styles.root</c>);
    /// unset hands the border back to the state machine.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> HostBorderBrushProperty =
        AvaloniaProperty.Register<InputControlFrame, IBrush?>(nameof(HostBorderBrush));

    /// <summary>
    /// Background set on the root of the hosting input control; projected like <see cref="HostBorderBrush" />.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> HostBackgroundProperty =
        AvaloniaProperty.Register<InputControlFrame, IBrush?>(nameof(HostBackground));

    internal static readonly DirectProperty<InputControlFrame, bool> UsesTransparentBorderProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, bool>(
            nameof(UsesTransparentBorder), owner => owner.UsesTransparentBorder);

    internal static readonly DirectProperty<InputControlFrame, bool> UsesTransparentHoverBorderProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, bool>(
            nameof(UsesTransparentHoverBorder), owner => owner.UsesTransparentHoverBorder);

    internal static readonly DirectProperty<InputControlFrame, bool> UsesBottomOnlyBorderProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, bool>(
            nameof(UsesBottomOnlyBorder), owner => owner.UsesBottomOnlyBorder);

    internal static readonly DirectProperty<InputControlFrame, IBrush?> MutedIndicatorForegroundProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, IBrush?>(
            nameof(MutedIndicatorForeground), owner => owner.MutedIndicatorForeground);

    // Theme variables: the surface values of the current StyleVariant and EffectiveStatus, read from the owner's effective
    // global Tokens (the same resources OwnerTokenResource reads). The ControlTheme maps the interaction states (hover,
    // focus, pressed) onto them, so the variant x status matrix is not expressed as one style per combination. They are
    // direct properties fed by one OwnerTokenSet: a styled property with a binding per variable would add value-store
    // entries to every frame, and one owner subscription per variable would multiply the attach cost.
    internal static readonly DirectProperty<InputControlFrame, object?> FrameBorderBrushProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, object?>(nameof(FrameBorderBrush), o => o.FrameBorderBrush);

    internal static readonly DirectProperty<InputControlFrame, object?> FrameBackgroundProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, object?>(nameof(FrameBackground), o => o.FrameBackground);

    internal static readonly DirectProperty<InputControlFrame, object?> FrameHoverBorderBrushProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, object?>(nameof(FrameHoverBorderBrush), o => o.FrameHoverBorderBrush);

    internal static readonly DirectProperty<InputControlFrame, object?> FrameHoverBackgroundProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, object?>(nameof(FrameHoverBackground), o => o.FrameHoverBackground);

    internal static readonly DirectProperty<InputControlFrame, object?> FrameActiveBorderBrushProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, object?>(nameof(FrameActiveBorderBrush), o => o.FrameActiveBorderBrush);

    internal static readonly DirectProperty<InputControlFrame, object?> FrameActiveShadowProperty =
        AvaloniaProperty.RegisterDirect<InputControlFrame, object?>(nameof(FrameActiveShadow), o => o.FrameActiveShadow);

    private InputControlStatus _effectiveStatus;

    internal InputControlStatus EffectiveStatus
    {
        get => _effectiveStatus;
        private set => SetAndRaise(EffectiveStatusProperty, ref _effectiveStatus, value);
    }

    private bool _isInnerBoxHover;

    internal bool IsInnerBoxHover
    {
        get => _isInnerBoxHover;
        set => SetAndRaise(IsInnerBoxHoverProperty, ref _isInnerBoxHover, value);
    }

    private bool _isInnerBoxPressed;

    internal bool IsInnerBoxPressed
    {
        get => _isInnerBoxPressed;
        set => SetAndRaise(IsInnerBoxPressedProperty, ref _isInnerBoxPressed, value);
    }

    private bool _isInputFocusWithin;

    internal bool IsInputFocusWithin
    {
        get => _isInputFocusWithin;
        set => SetAndRaise(IsInputFocusWithinProperty, ref _isInputFocusWithin, value);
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

    internal IBrush? HostBorderBrush
    {
        get => GetValue(HostBorderBrushProperty);
        set => SetValue(HostBorderBrushProperty, value);
    }

    internal IBrush? HostBackground
    {
        get => GetValue(HostBackgroundProperty);
        set => SetValue(HostBackgroundProperty, value);
    }

    private bool _usesTransparentBorder;

    internal bool UsesTransparentBorder
    {
        get => _usesTransparentBorder;
        private set => SetAndRaise(UsesTransparentBorderProperty, ref _usesTransparentBorder, value);
    }

    private bool _usesTransparentHoverBorder;

    internal bool UsesTransparentHoverBorder
    {
        get => _usesTransparentHoverBorder;
        private set => SetAndRaise(UsesTransparentHoverBorderProperty, ref _usesTransparentHoverBorder, value);
    }

    private bool _usesBottomOnlyBorder;

    internal bool UsesBottomOnlyBorder
    {
        get => _usesBottomOnlyBorder;
        private set => SetAndRaise(UsesBottomOnlyBorderProperty, ref _usesBottomOnlyBorder, value);
    }

    private IBrush? _mutedIndicatorForeground;

    internal IBrush? MutedIndicatorForeground
    {
        get => _mutedIndicatorForeground;
        private set => SetAndRaise(MutedIndicatorForegroundProperty, ref _mutedIndicatorForeground, value);
    }

    internal object? FrameBorderBrush => FrameTokens.GetValue(0);

    internal object? FrameBackground => FrameTokens.GetValue(1);

    internal object? FrameHoverBorderBrush => FrameTokens.GetValue(2);

    internal object? FrameHoverBackground => FrameTokens.GetValue(3);

    internal object? FrameActiveBorderBrush => FrameTokens.GetValue(4);

    internal object? FrameActiveShadow => FrameTokens.GetValue(5);

    #endregion

    #region 内部协作 API

    internal const string HostBorderBrushPseudoClass = ":host-border-brush";
    internal const string HostBackgroundPseudoClass = ":host-background";

    /// <summary>
    /// Converter of the ControlTheme setters that project a theme variable: an unresolved variable (no value yet, e.g.
    /// before the frame is attached) yields no value, so the target falls back exactly as an unresolved
    /// <c>OwnerTokenResource</c> setter does.
    /// </summary>
    public static readonly IValueConverter ThemeVariableConverter =
        new FuncValueConverter<object?, object?>(value => value ?? AvaloniaProperty.UnsetValue);

    public static readonly IMultiValueConverter IndicatorForegroundConverter =
        new FuncMultiValueConverter<object?, object?>(values => values[0] as IBrush ?? values[1]);

    internal void SetInnerBoxHover(bool value)
    {
        if (IsInnerBoxHover != value)
        {
            IsInnerBoxHover = value;
        }
    }

    internal void SetInnerBoxPressed(bool value)
    {
        if (IsInnerBoxPressed != value)
        {
            IsInnerBoxPressed = value;
        }
    }

    #endregion

    private const int FrameVariableCount = 6;

    private static readonly DirectPropertyBase<object?>[] s_frameVariableProperties =
    [
        FrameBorderBrushProperty, FrameBackgroundProperty, FrameHoverBorderBrushProperty, FrameHoverBackgroundProperty,
        FrameActiveBorderBrushProperty, FrameActiveShadowProperty
    ];

    private readonly TransitionInitializationSession _transitionInitialization;
    private OwnerTokenSet? _frameTokens;
    private static readonly ThemeTokenResolver s_themeTokenResolver = new();
    private IDisposable? _themeSubscription;
    private LogicalFocusWithinTracker? _logicalFocusTracker;
    private bool _isLogicalFocusWithin;

    static InputControlFrame()
    {
        AffectsRender<InputControlFrame>(BorderBrushProperty, BackgroundProperty);
    }

    public InputControlFrame()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        if (TemplatedParent is LineEdit or TextArea or Select or NumericUpDownSpinner)
        {
            _themeSubscription = s_themeTokenResolver.Subscribe(this, UpdateAppearance);
            ResourcesChanged += OnAppearanceResourcesChanged;
            ActualThemeVariantChanged += OnAppearanceThemeVariantChanged;
            UpdateAppearance(ThemeScope.ResolveContext(this)?.Snapshot);
        }
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        ResourcesChanged -= OnAppearanceResourcesChanged;
        ActualThemeVariantChanged -= OnAppearanceThemeVariantChanged;
        _themeSubscription?.Dispose();
        _themeSubscription = null;
        base.OnDetachedFromLogicalTree(e);
    }

    private void OnAppearanceResourcesChanged(object? sender, ResourcesChangedEventArgs e) =>
        UpdateAppearance(ThemeScope.ResolveContext(this)?.Snapshot);

    private void OnAppearanceThemeVariantChanged(object? sender, EventArgs e) =>
        UpdateAppearance(ThemeScope.ResolveContext(this)?.Snapshot);

    private void UpdateAppearance(ThemeSnapshot? snapshot)
    {
        if (snapshot is null ||
            ThemeScope.GetTokenOwner(this) is not { } identity ||
            !snapshot.Registry.TryGetControl(identity, out var owner) ||
            ReadAppearance(snapshot, identity, owner.Slot) is var appearance && appearance == 0)
        {
            PseudoClasses.Set(":conditional-outline", false);
            UsesTransparentBorder = false;
            UsesTransparentHoverBorder = false;
            UsesBottomOnlyBorder = false;
            MutedIndicatorForeground = null;
            return;
        }

        var transparentBorder = (appearance & InputFrameAppearance.TransparentOutlineBorder) != 0;
        // Numeric fields choose their edges and states independently of the resolved brushes and insets.
        var numeric = identity == NumericUpDownTokens.Identity;
        PseudoClasses.Set(":conditional-outline", numeric && transparentBorder);
        UsesTransparentBorder = transparentBorder &&
                                (numeric || !HasExplicitThemeResource(identity, SharedTokenKey.ColorBorder));
        UsesTransparentHoverBorder = transparentBorder &&
                                      (numeric ? (appearance & InputFrameAppearance.ShowOutlineOnHover) == 0
                                               : !HasExplicitThemeResource(identity, SharedTokenKey.ColorPrimaryHover));
        var usesMutedIndicator = (appearance & InputFrameAppearance.MutedSelectIndicator) != 0 &&
                                 !HasExplicitThemeResource(identity, SharedTokenKey.ColorTextQuaternary);
        UsesBottomOnlyBorder = (appearance & InputFrameAppearance.BottomOutlineBorder) != 0 &&
                               (numeric || !HasExplicitThemeResource(identity, SharedTokenKey.BorderThickness));
        // The suffix presenter inherits its foreground. Resolve the new value during an appearance publish even
        // when the same selector remains active across a light/dark switch.
        if (!usesMutedIndicator)
        {
            MutedIndicatorForeground = null;
        }
        else if (ThemeTokenResourceProvider.TryFindExplicitTokenResource(this,
                     ControlTokenResourceKey.Global(identity, SharedTokenKey.ColorTextDescription), out var value))
        {
            MutedIndicatorForeground = value as IBrush;
        }
        else
        {
            var color = s_themeTokenResolver.GetEffectiveGlobal<Color>(snapshot, owner.Slot, (int)SharedTokenKey.ColorTextDescription);
            if (MutedIndicatorForeground is not ImmutableSolidColorBrush current || current.Color != color)
            {
                MutedIndicatorForeground = new ImmutableSolidColorBrush(color);
            }
        }
    }

    // The frame Tokens of the input owners that declare them; other owners keep the Ant Design frame.
    private static InputFrameAppearance ReadAppearance(ThemeSnapshot snapshot, ControlTokenIdentity identity, int slot)
    {
        bool transparent, bottom, muted = false;
        if (identity == LineEditTokens.Identity)
        {
            transparent = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, LineEditTokenKey.TransparentOutlineBorder);
            bottom      = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, LineEditTokenKey.BottomOutlineBorder);
        }
        else if (identity == NumericUpDownTokens.Identity)
        {
            var edges = s_themeTokenResolver.GetOwn<OutlineEdges>(snapshot, slot, NumericUpDownTokenKey.OutlineEdges);
            var visibility = s_themeTokenResolver.GetOwn<OutlineVisibility>(
                snapshot, slot, NumericUpDownTokenKey.OutlineVisibility);
            return (edges == OutlineEdges.Bottom ? InputFrameAppearance.BottomOutlineBorder : 0) |
                   (visibility != OutlineVisibility.Always ? InputFrameAppearance.TransparentOutlineBorder : 0) |
                   (visibility == OutlineVisibility.WhenHoveredOrActive ? InputFrameAppearance.ShowOutlineOnHover : 0);
        }
        else if (identity == TextAreaTokens.Identity)
        {
            transparent = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, TextAreaTokenKey.TransparentOutlineBorder);
            bottom      = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, TextAreaTokenKey.BottomOutlineBorder);
        }
        else if (identity == SelectTokens.Identity)
        {
            transparent = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, SelectTokenKey.TransparentOutlineBorder);
            bottom      = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, SelectTokenKey.BottomOutlineBorder);
            muted       = s_themeTokenResolver.GetOwn<bool>(snapshot, slot, SelectTokenKey.MutedSelectIndicator);
        }
        else
        {
            return 0;
        }

        return (transparent ? InputFrameAppearance.TransparentOutlineBorder : 0) |
               (muted ? InputFrameAppearance.MutedSelectIndicator : 0) |
               (bottom ? InputFrameAppearance.BottomOutlineBorder : 0);
    }

    private bool HasExplicitThemeResource(ControlTokenIdentity identity, SharedTokenKey kind) =>
        ThemeTokenResourceProvider.TryFindExplicitTokenResource(this, ControlTokenResourceKey.Global(identity, kind), out _);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachLogicalFocusTracker();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _transitionInitialization.CompleteInitialization();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DetachLogicalFocusTracker();
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TemplatedParentProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                AttachLogicalFocusTracker();
            }
            else
            {
                DetachLogicalFocusTracker();
            }
        }

        if (change.Property == ThemeScope.TokenOwnerProperty && _themeSubscription is not null)
        {
            UpdateAppearance(ThemeScope.ResolveContext(this)?.Snapshot);
        }

        if (change.Property == StyleVariantProperty)
        {
            UpdateVariantPseudoClasses();
        }

        if (change.Property == IsKeyboardFocusWithinProperty ||
            change.Property == IsInputFocusWithinProperty)
        {
            UpdateFocusWithinPseudoClass();
        }

        if (change.Property == IsInnerBoxPressedProperty)
        {
            PseudoClasses.Set(StdPseudoClass.Pressed, IsInnerBoxPressed);
        }

        if (change.Property == HostBorderBrushProperty ||
            change.Property == HostBackgroundProperty)
        {
            UpdateHostBrushPseudoClasses();
        }

        if (_frameTokens is not null &&
            (change.Property == StyleVariantProperty || change.Property == EffectiveStatusProperty))
        {
            UpdateFrameTokenKeys(_frameTokens);
        }

        if (change.Property == StatusProperty ||
            change.Property == FormStatusProperty ||
            change.Property == DataValidationErrors.HasErrorsProperty ||
            change.Property == DataValidationErrors.ErrorsProperty)
        {
            UpdateEffectiveStatus();
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateVariantPseudoClasses();
        UpdateFocusWithinPseudoClass();
        PseudoClasses.Set(StdPseudoClass.Pressed, IsInnerBoxPressed);
        UpdateHostBrushPseudoClasses();
        UpdateEffectiveStatus();
        _transitionInitialization.CompleteInitialization();
    }

    private void UpdateHostBrushPseudoClasses()
    {
        PseudoClasses.Set(HostBorderBrushPseudoClass, HostBorderBrush is not null);
        PseudoClasses.Set(HostBackgroundPseudoClass, HostBackground is not null);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        SetInnerBoxHover(true);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        SetInnerBoxHover(false);
        SetInnerBoxPressed(false);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        SetInnerBoxHover(true);
        SetInnerBoxPressed(true);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        SetInnerBoxPressed(false);
        SetInnerBoxHover(true);
    }

    protected virtual void UpdateVariantPseudoClasses()
    {
        PseudoClasses.Set(AddOnDecoratedBoxPseudoClass.Outline,
            StyleVariant == InputControlStyleVariant.Outlined);
        PseudoClasses.Set(AddOnDecoratedBoxPseudoClass.Filled,
            StyleVariant == InputControlStyleVariant.Filled);
        PseudoClasses.Set(AddOnDecoratedBoxPseudoClass.Borderless,
            StyleVariant == InputControlStyleVariant.Borderless);
        PseudoClasses.Set(AddOnDecoratedBoxPseudoClass.Underlined,
            StyleVariant == InputControlStyleVariant.Underlined);
    }

    /// <summary>
    /// The Tokens behind the theme variables, created and pointed at the current StyleVariant and EffectiveStatus on
    /// the first read, so a style that reads a variable always finds it configured. It only listens to this frame, so
    /// it lives and dies with it; entries resolve when a style first reads them. Variables the variant's interaction
    /// styles do not read have no Token, and an unchanged variable is not resolved again.
    /// </summary>
    private OwnerTokenSet FrameTokens
    {
        get
        {
            if (_frameTokens is null)
            {
                _frameTokens = new OwnerTokenSet(this, FrameVariableCount, OnFrameVariableChanged);
                UpdateFrameTokenKeys(_frameTokens);
            }

            return _frameTokens;
        }
    }

    private void UpdateFrameTokenKeys(OwnerTokenSet tokens)
    {
        var status = EffectiveStatus;
        SharedTokenKey? border          = null;
        SharedTokenKey? background      = null;
        SharedTokenKey? hoverBorder     = null;
        SharedTokenKey? hoverBackground = null;
        SharedTokenKey? activeBorder    = null;
        SharedTokenKey? activeShadow    = null;
        switch (StyleVariant)
        {
            case InputControlStyleVariant.Outlined:
                border = ByStatus(status, SharedTokenKey.ColorBorder, SharedTokenKey.ColorError,
                    SharedTokenKey.ColorWarning);
                background = SharedTokenKey.ColorBgContainer;
                hoverBorder = ByStatus(status, SharedTokenKey.ColorPrimaryHover, SharedTokenKey.ColorErrorBorderHover,
                    SharedTokenKey.ColorWarningBorderHover);
                activeBorder = ByStatus(status, SharedTokenKey.InputActiveBorderColor, SharedTokenKey.ColorError,
                    SharedTokenKey.ColorWarning);
                activeShadow = ByStatus(status, SharedTokenKey.InputActiveShadow,
                    SharedTokenKey.InputErrorActiveShadow, SharedTokenKey.InputWarningActiveShadow);
                break;
            case InputControlStyleVariant.Filled:
                border = ByStatus(status, SharedTokenKey.ColorFillTertiary, SharedTokenKey.ColorErrorBg,
                    SharedTokenKey.ColorWarningBg);
                background = border;
                hoverBackground = ByStatus(status, SharedTokenKey.ColorFillSecondary, SharedTokenKey.ColorErrorBgHover,
                    SharedTokenKey.ColorWarningBgHover);
                activeBorder = ByStatus(status, SharedTokenKey.InputActiveBorderColor, SharedTokenKey.ColorError,
                    SharedTokenKey.ColorWarning);
                break;
            case InputControlStyleVariant.Underlined:
                border = ByStatus(status, SharedTokenKey.ColorBorder, SharedTokenKey.ColorError,
                    SharedTokenKey.ColorWarning);
                hoverBorder = ByStatus(status, SharedTokenKey.ColorPrimaryHover, SharedTokenKey.ColorErrorBorderHover,
                    SharedTokenKey.ColorWarningBorderHover);
                activeBorder = ByStatus(status, SharedTokenKey.InputActiveBorderColor, SharedTokenKey.ColorError,
                    SharedTokenKey.ColorWarning);
                break;
        }

        tokens.SetKind(0, border);
        tokens.SetKind(1, background);
        tokens.SetKind(2, hoverBorder);
        tokens.SetKind(3, hoverBackground);
        tokens.SetKind(4, activeBorder);
        tokens.SetKind(5, activeShadow);
    }

    private static SharedTokenKey ByStatus(InputControlStatus status,
                                            SharedTokenKey normal,
                                            SharedTokenKey error,
                                            SharedTokenKey warning)
    {
        return status switch
        {
            InputControlStatus.Error => error,
            InputControlStatus.Warning => warning,
            _ => normal
        };
    }

    private void OnFrameVariableChanged(int index, object? oldValue, object? newValue)
    {
        RaisePropertyChanged(s_frameVariableProperties[index], oldValue, newValue);
    }

    private void UpdateEffectiveStatus()
    {
        var effectiveStatus = InputControlState.ResolveEffectiveStatus(this, Status, FormStatus);

        if (EffectiveStatus != effectiveStatus)
        {
            EffectiveStatus = effectiveStatus;
        }

        PseudoClasses.Set(StdPseudoClass.Warning, effectiveStatus == InputControlStatus.Warning);
    }

    private Control? ResolveLogicalFocusScopeRoot()
    {
        var root = TemplatedParent as Control;
        for (var current = root; current is not null; current = current.TemplatedParent as Control)
        {
            if (LogicalFocusWithin.GetIsScopeHost(current))
            {
                return current;
            }
        }

        return root;
    }

    private void AttachLogicalFocusTracker()
    {
        DetachLogicalFocusTracker();
        var scopeRoot = ResolveLogicalFocusScopeRoot();
        if (scopeRoot is null)
        {
            return;
        }

        // ControlTheme TemplateBinding on IsKeyboardFocusWithin cannot cross Popup host boundaries
        // (OverlayPopupHost / PopupRoot live outside the host's visual parent chain), so the frame
        // tracks logical focus containment on the resolved input host directly.
        _logicalFocusTracker = new LogicalFocusWithinTracker(scopeRoot, HandleLogicalFocusWithinChanged);
        HandleLogicalFocusWithinChanged(_logicalFocusTracker.IsFocusWithin);
    }

    private void DetachLogicalFocusTracker()
    {
        _logicalFocusTracker?.Dispose();
        _logicalFocusTracker = null;
        HandleLogicalFocusWithinChanged(false);
    }

    private void HandleLogicalFocusWithinChanged(bool isFocusWithin)
    {
        if (_isLogicalFocusWithin == isFocusWithin)
        {
            return;
        }

        _isLogicalFocusWithin = isFocusWithin;
        UpdateFocusWithinPseudoClass();
    }

    private void UpdateFocusWithinPseudoClass()
    {
        // Avalonia manages :focus-within for the frame itself. Keep the combined input state
        // independent so a change in the focused descendant or across an owned popup cannot toggle it twice.
        const string focusClass = ":input-focus-within";
        var focused = _isLogicalFocusWithin || IsKeyboardFocusWithin || IsInputFocusWithin;
        if (PseudoClasses.Contains(focusClass) == focused)
        {
            return;
        }

        if (!focused || (!IsAnimating(BorderBrushProperty) && !IsAnimating(BoxShadowProperty) && !IsAnimating(BackgroundProperty)))
        {
            PseudoClasses.Set(focusClass, focused);
            return;
        }

        // Focus can return before the first blur frame. When the animated value already equals the
        // new target, Avalonia starts the reverse transition at the previous (unfocused) target.
        // Compare against the resolved style values so custom brushes and validation states still win.
        var border     = BorderBrush;
        var background = Background;
        var shadow     = BoxShadow;
        PseudoClasses.Set(focusClass, true);
        if (SameSurfaceBrush(border, GetBaseValue(BorderBrushProperty).GetValueOrDefault()) &&
            SameSurfaceBrush(background, GetBaseValue(BackgroundProperty).GetValueOrDefault()) &&
            shadow.Equals(GetBaseValue(BoxShadowProperty).GetValueOrDefault()))
        {
            // All three channels are already at rest. Retire only the redundant round trip.
            using var completed = new TransitionSuppressionScope(this);
        }
    }

    // A transition may interpolate transparent white to transparent black at zero alpha.
    private static bool SameSurfaceBrush(IBrush? current, IBrush? target) =>
        Equals(current, target) ||
        (current is ISolidColorBrush { Color.A: 0 } && target is ISolidColorBrush { Color.A: 0 });
}
