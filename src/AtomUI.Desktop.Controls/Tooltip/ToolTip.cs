using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.Theme;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A tool tip: a content control with an arrow, shown by a popup next to its host. A host sets its
/// tooltip through the attached properties of this class, and the tooltip service or the app opens it
/// through <see cref="IsOpenProperty" />. Plain tip content gets a tooltip created for it; a
/// <see cref="ToolTip" /> instance set as the tip is used as it is and also supplies the popup with
/// the mask and arrow geometry that the shadow follows.
/// </summary>
[PseudoClasses(":open")]
public partial class ToolTip : ContentControl,
                               IMotionAwareControl,
                               IArrowAwareShadowMaskInfoProvider
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<ToolTip>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<ToolTip>();

    /// <summary>
    /// Identifies the <see cref="ToolTipShadows" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> ToolTipShadowsProperty =
        AvaloniaProperty.Register<ToolTip, BoxShadows>(nameof(ToolTipShadows));

    /// <summary>
    /// Identifies the Tip attached property: the tool tip of the host element. The value is plain
    /// content, shown by a tooltip that is created for it, or a <see cref="ToolTip" /> instance, which is
    /// shown as it is. The tooltip cannot open while the value is null.
    /// </summary>
    public static readonly AttachedProperty<object?> TipProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, object?>("Tip");

    /// <summary>
    /// Identifies the TipHostWidth attached property: the width of the tooltip's content area, in
    /// device-independent pixels. NaN lets the content choose its width. The value follows the instance or host while
    /// the tooltip is open. The Slider sets it on its thumbs.
    /// </summary>
    public static readonly AttachedProperty<double> TipHostWidthProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, double>("TipHostWidth", double.NaN);

    /// <summary>
    /// Identifies the PresetColor attached property: the preset color of the tooltip background,
    /// resolved from the theme's palette. It takes precedence over <see cref="ColorProperty" />. The value
    /// is read from the host, or from the <see cref="ToolTip" /> instance used as the tip when that sets it.
    /// </summary>
    public static readonly AttachedProperty<PresetColorType?> PresetColorProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, PresetColorType?>("PresetColor");

    /// <summary>
    /// Identifies the Color attached property: the custom background color of the tooltip. A preset set
    /// through <see cref="PresetColorProperty" /> takes precedence. The value is read from the host, or
    /// from the <see cref="ToolTip" /> instance used as the tip when that sets it.
    /// </summary>
    public static readonly AttachedProperty<Color?> ColorProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, Color?>("Color");

    /// <summary>
    /// Identifies the IsUseOverlayHost attached property: when true, the tooltip is shown in the overlay
    /// layer of the host's window instead of a popup of its own. Only the host's value is used, and it is
    /// relayed to the popup each time the tooltip opens.
    /// </summary>
    public static readonly AttachedProperty<bool> IsUseOverlayHostProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsUseOverlayHost");

    /// <summary>
    /// Identifies the IsArrowVisible attached property: whether the tooltip draws the arrow that points
    /// at the host; true is the default. The value has no effect for
    /// <see cref="PlacementMode.Center" /> and <see cref="PlacementMode.Pointer" />, which have no arrow.
    /// The value is read from the host, or from the <see cref="ToolTip" /> instance used as the tip when
    /// that sets it.
    /// </summary>
    public static readonly AttachedProperty<bool> IsArrowVisibleProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsArrowVisible", true);

    /// <summary>
    /// Identifies the IsPointAtCenter attached property: when true, the tooltip points at the center of
    /// the host instead of its edge. The value is read from the host, or from the <see cref="ToolTip" />
    /// instance used as the tip when that sets it.
    /// </summary>
    public static readonly AttachedProperty<bool> IsPointAtCenterProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsPointAtCenter");

    /// <summary>
    /// Identifies the IsOpen attached property: the requested open state of the tooltip of the host.
    /// true opens the tooltip once the host has a tip and is attached to the visual tree; false closes
    /// it. The tooltip service writes the value as the pointer moves, and it is written back to false
    /// when the popup closes for a reason other than the host being detached. A false value is ignored
    /// while the popup is pinned open by framework code.
    /// </summary>
    public static readonly AttachedProperty<bool> IsOpenProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsOpen", coerce: CoerceIsOpen);

    /// <summary>
    /// Identifies the Placement attached property: where the tooltip popup is placed relative to the host;
    /// the default is Top. <see cref="PlacementMode.Center" /> and <see cref="PlacementMode.Pointer" /> cannot
    /// show an arrow. The value is read from the host, or from the <see cref="ToolTip" /> instance used as
    /// the tip when that sets it.
    /// </summary>
    public static readonly AttachedProperty<PlacementMode> PlacementProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, PlacementMode>("Placement",
            defaultValue: PlacementMode.Top);

    /// <summary>
    /// Identifies the HorizontalOffset attached property: the horizontal offset of the tooltip popup from
    /// its placed position, in device-independent pixels. The value is read from the host, or from the
    /// <see cref="ToolTip" /> instance used as the tip when that sets it.
    /// </summary>
    public static readonly AttachedProperty<double> HorizontalOffsetProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, double>("HorizontalOffset");

    /// <summary>
    /// Identifies the VerticalOffset attached property: the vertical offset of the tooltip popup from its
    /// placed position, in device-independent pixels. The value is read from the host, or from the
    /// <see cref="ToolTip" /> instance used as the tip when that sets it.
    /// </summary>
    public static readonly AttachedProperty<double> VerticalOffsetProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, double>("VerticalOffset");

    /// <summary>
    /// Identifies the ShowDelay attached property: the time in milliseconds that the pointer rests on the
    /// host before the tooltip service opens its tooltip. The default is 400. Zero opens it immediately.
    /// Negative delays are invalid.
    /// </summary>
    public static readonly AttachedProperty<int> ShowDelayProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, int>("ShowDelay", 400, validate: static delay => delay >= 0);

    /// <summary>
    /// Identifies the BetweenShowDelay attached property: the time window in milliseconds after a tooltip
    /// closes within which the tooltip of the next host opens without waiting for
    /// <see cref="ShowDelayProperty" />. A negative value disables the window.
    /// </summary>
    public static readonly AttachedProperty<int> BetweenShowDelayProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, int>("BetweenShowDelay", 100);

    /// <summary>
    /// Identifies the ShowOnDisabled attached property: when true, a disabled element still gets its
    /// tooltip from the tooltip service. The value is inherited, so it can be set on a container for all
    /// of its descendants.
    /// </summary>
    public static readonly AttachedProperty<bool> ShowOnDisabledProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("ShowOnDisabled", defaultValue: false,
            inherits: true);

    /// <summary>
    /// Identifies the ServiceEnabled attached property: when false, the tooltip service does not show
    /// tooltips for the element. The value is inherited, so setting it on a container disables the
    /// tooltips of the descendants that do not set their own.
    /// </summary>
    public static readonly AttachedProperty<bool> ServiceEnabledProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("ServiceEnabled", defaultValue: true, inherits: true);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ToolTip>();

    /// <summary>
    /// Identifies the MarginToAnchor attached property: the gap between the tooltip and its host, in
    /// device-independent pixels. An explicit value on the <see cref="ToolTip" /> instance used as the tip
    /// wins over the host's value; when neither sets it, the theme's MarginToAnchor Token applies.
    /// </summary>
    public static readonly AttachedProperty<double> MarginToAnchorProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, double>("MarginToAnchor", 4);

    /// <summary>
    /// Identifies the IsCustomShowAndHide attached property: when true, the tooltip service neither shows
    /// nor hides the tooltip of the host. The app opens and closes it through <see cref="IsOpenProperty" />.
    /// </summary>
    public static readonly AttachedProperty<bool> IsCustomShowAndHideProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsCustomShowAndHide");

    /// <summary>
    /// Identifies the TextWrapping attached property: how the tooltip text wraps inside its content
    /// area. The value is read from the host, or from the <see cref="ToolTip" /> instance used as the tip
    /// when that sets it.
    /// </summary>
    public static readonly AttachedProperty<TextWrapping> TextWrappingProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, TextWrapping>("TextWrapping", TextWrapping.Wrap);

    /// <summary>
    /// Identifies the TextTrimming attached property: how the tooltip text is trimmed when it does not
    /// fit. The value is read from the host, or from the <see cref="ToolTip" /> instance used as the tip
    /// when that sets it.
    /// </summary>
    public static readonly AttachedProperty<TextTrimming> TextTrimmingProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, TextTrimming>("TextTrimming", TextTrimming.None);

    /// <summary>
    /// The motion the popup plays when the tooltip opens. The ControlTheme supplies the default, and the
    /// value is relayed to the popup that shows this control.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// The motion the popup plays when the tooltip closes. The ControlTheme supplies the default, and the
    /// value is relayed to the popup that shows this control.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// The shadow of the tooltip popup. The popup is a runtime-created cross-root node outside this control's
    /// ControlTheme, so the theme writes the token here and the code relays it to the popup (a ControlTheme
    /// setter cannot reach the popup's tree). A cleared value leaves the popup without a shadow.
    /// </summary>
    public BoxShadows ToolTipShadows
    {
        get => GetValue(ToolTipShadowsProperty);
        set => SetValue(ToolTipShadowsProperty, value);
    }

    /// <summary>
    /// Whether the tooltip plays its <see cref="OpenMotion" /> and <see cref="CloseMotion" />; false
    /// disables both. The ControlTheme binds the value to the EnableMotion Token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised on the host element before its tooltip opens, after the tip and the attachment of the host
    /// were checked and before the tooltip instance is created or shown. Cancelling the event keeps the
    /// tooltip closed and sets the host's <see cref="IsOpenProperty" /> back to false.
    /// </summary>
    public static readonly RoutedEvent<CancelRoutedEventArgs> ToolTipOpeningEvent =
        RoutedEvent.Register<ToolTip, CancelRoutedEventArgs>("ToolTipOpening", RoutingStrategies.Direct);

    /// <summary>
    /// Raised once on the host when its tooltip starts closing, including a change of
    /// <see cref="IsOpenProperty" /> to false, replacement or removal of the tip, and host detachment.
    /// This notification cannot be canceled.
    /// </summary>
    public static readonly RoutedEvent ToolTipClosingEvent =
        RoutedEvent.Register<ToolTip, RoutedEventArgs>("ToolTipClosing", RoutingStrategies.Direct);

    #endregion

    #region 内部属性定义

    internal static readonly AttachedProperty<ToolTip?> ToolTipProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, ToolTip?>("ToolTip");

    internal static readonly AttachedProperty<bool> IsPopupPinnedOpenProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, bool>("IsPopupPinnedOpen");

    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<ToolTip>();

    /// <summary>
    /// The effective tooltip background: the ControlTheme gives it the ToolTipBackground Token and projects
    /// it onto Background through an untriggered setter, so app styles and local values keep precedence; a
    /// preset or custom color requested for the tooltip is written here.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ColorBackgroundProperty =
        AvaloniaProperty.Register<ToolTip, IBrush?>(nameof(ColorBackground));

    /// <summary>
    /// The effective tooltip text color: the ControlTheme gives it the ToolTipColor Token; for a preset or custom
    /// color the tooltip writes the label the <see cref="SurfaceUsage.SolidLabel" /> rule of the language fits to the
    /// fill written to <see cref="ColorBackgroundProperty" />.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ColorForegroundProperty =
        AvaloniaProperty.Register<ToolTip, IBrush?>(nameof(ColorForeground));

    /// <summary>
    /// The theme's gap to the anchor (the <c>MarginToAnchor</c> token), used while neither the host nor this tooltip
    /// sets <see cref="MarginToAnchorProperty" />.
    /// </summary>
    internal static readonly StyledProperty<double> ThemeMarginToAnchorProperty =
        AvaloniaProperty.Register<ToolTip, double>(nameof(ThemeMarginToAnchor), 4);

    /// <summary>
    /// The text color the content is drawn with: <see cref="ColorForeground" />, or a label fitted to a
    /// <c>Background</c> the application supplies.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> LabelForegroundProperty =
        AvaloniaProperty.Register<ToolTip, IBrush?>(nameof(LabelForeground));

    internal static readonly DirectProperty<ToolTip, double> EffectiveTipHostWidthProperty =
        AvaloniaProperty.RegisterDirect<ToolTip, double>(nameof(EffectiveTipHostWidth), tip => tip.EffectiveTipHostWidth);

    internal static readonly DirectProperty<ToolTip, TextWrapping> EffectiveTextWrappingProperty =
        AvaloniaProperty.RegisterDirect<ToolTip, TextWrapping>(nameof(EffectiveTextWrapping), tip => tip.EffectiveTextWrapping);

    internal static readonly DirectProperty<ToolTip, TextTrimming> EffectiveTextTrimmingProperty =
        AvaloniaProperty.RegisterDirect<ToolTip, TextTrimming>(nameof(EffectiveTextTrimming), tip => tip.EffectiveTextTrimming);

    internal static readonly DirectProperty<ToolTip, bool> IsArrowVisibleEffectiveProperty =
        AvaloniaProperty.RegisterDirect<ToolTip, bool>(nameof(IsArrowVisibleEffective), tip => tip.IsArrowVisibleEffective);

    internal static readonly DirectProperty<ToolTip, ArrowPosition> ArrowPositionProperty =
        AvaloniaProperty.RegisterDirect<ToolTip, ArrowPosition>(nameof(ArrowPosition), tip => tip.ArrowPosition);

    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    internal IBrush? ColorBackground
    {
        get => GetValue(ColorBackgroundProperty);
        set => SetValue(ColorBackgroundProperty, value);
    }

    internal IBrush? ColorForeground
    {
        get => GetValue(ColorForegroundProperty);
        set => SetValue(ColorForegroundProperty, value);
    }

    internal double ThemeMarginToAnchor
    {
        get => GetValue(ThemeMarginToAnchorProperty);
        set => SetValue(ThemeMarginToAnchorProperty, value);
    }

    internal IBrush? LabelForeground
    {
        get => GetValue(LabelForegroundProperty);
        set => SetValue(LabelForegroundProperty, value);
    }

    private double _effectiveTipHostWidth = double.NaN;

    internal double EffectiveTipHostWidth
    {
        get => _effectiveTipHostWidth;
        private set => SetAndRaise(EffectiveTipHostWidthProperty, ref _effectiveTipHostWidth, value);
    }

    private TextWrapping _effectiveTextWrapping = TextWrapping.Wrap;

    internal TextWrapping EffectiveTextWrapping
    {
        get => _effectiveTextWrapping;
        private set => SetAndRaise(EffectiveTextWrappingProperty, ref _effectiveTextWrapping, value);
    }

    private TextTrimming _effectiveTextTrimming = TextTrimming.None;

    internal TextTrimming EffectiveTextTrimming
    {
        get => _effectiveTextTrimming;
        private set => SetAndRaise(EffectiveTextTrimmingProperty, ref _effectiveTextTrimming, value);
    }

    private bool _isArrowVisibleEffective = true;

    internal bool IsArrowVisibleEffective
    {
        get => _isArrowVisibleEffective;
        private set => SetAndRaise(IsArrowVisibleEffectiveProperty, ref _isArrowVisibleEffective, value);
    }

    private ArrowPosition _arrowPosition = ArrowPosition.Bottom;

    internal ArrowPosition ArrowPosition
    {
        get => _arrowPosition;
        private set => SetAndRaise(ArrowPositionProperty, ref _arrowPosition, value);
    }

    internal Control? AdornedControl { get; private set; }

    #endregion

    #region 内部协作 API

    internal static bool GetIsPopupPinnedOpen(Control element)
    {
        return element.GetValue(IsPopupPinnedOpenProperty);
    }

    internal static void SetIsPopupPinnedOpen(Control element, bool value)
    {
        element.SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    // A handler can change Tip or IsOpen on this host while a transition is being announced.
    // The outer transition reads both inputs again when the routed event returns.
    private static readonly AttachedProperty<RoutedEvent?> TransitionProperty =
        AvaloniaProperty.RegisterAttached<ToolTip, Control, RoutedEvent?>("Transition");

    private Popup? _popup;
    private ArrowDecoratedBox? _arrowDecoratedBox;
    private InstanceSurfaceTracker? _colorTracker;

    #region 构造函数

    static ToolTip()
    {
        IsOpenProperty.Changed.Subscribe(IsOpenChanged);
        TipProperty.Changed.Subscribe(TipChanged);
        IsPopupPinnedOpenProperty.Changed.Subscribe(IsPopupPinnedOpenChanged);
    }

    #endregion

    #region 控件 API

    /// <summary>
    /// Reads <see cref="TipProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that shows the tip.
    /// </param>
    /// <returns>
    /// The tip content or the <see cref="ToolTip" /> instance that is shown for the element, or
    /// <see langword="null" /> when it has no tip.
    /// </returns>
    public static object? GetTip(Control element)
    {
        return element.GetValue(TipProperty);
    }

    /// <summary>
    /// Writes <see cref="TipProperty" /> on <paramref name="element" />. Setting a tip while the
    /// tooltip of the element is open replaces what is shown; clearing it closes the tooltip.
    /// </summary>
    /// <param name="element">
    /// The element that shows the tip.
    /// </param>
    /// <param name="value">
    /// The tip content, or a <see cref="ToolTip" /> instance that carries its own presentation settings.
    /// Pass <see langword="null" /> to remove the tip.
    /// </param>
    public static void SetTip(Control element, object? value)
    {
        element.SetValue(TipProperty, value);
    }

    /// <summary>
    /// Reads <see cref="TipHostWidthProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The width of the tooltip's content area in device-independent pixels, or <see cref="double.NaN" />
    /// when it is not set.
    /// </returns>
    public static double GetTipHostWidth(Control element)
    {
        return element.GetValue(TipHostWidthProperty);
    }

    /// <summary>
    /// Writes <see cref="TipHostWidthProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// The width of the tooltip's content area in device-independent pixels; <see cref="double.NaN" />
    /// lets the content choose its width.
    /// </param>
    public static void SetTipHostWidth(Control element, double value)
    {
        element.SetValue(TipHostWidthProperty, value);
    }

    /// <summary>
    /// Reads <see cref="PresetColorProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The preset color of the tooltip background, or <see langword="null" /> when none is set.
    /// </returns>
    public static PresetColorType? GetPresetColor(Control element)
    {
        return element.GetValue(PresetColorProperty);
    }

    /// <summary>
    /// Writes <see cref="PresetColorProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="color">
    /// The preset color, or <see langword="null" /> to use the custom color or theme background.
    /// </param>
    public static void SetPresetColor(Control element, PresetColorType? color)
    {
        element.SetValue(PresetColorProperty, color);
    }

    /// <summary>
    /// Reads <see cref="ColorProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The custom background color of the tooltip, or <see langword="null" /> when none is set.
    /// </returns>
    public static Color? GetColor(Control element)
    {
        return element.GetValue(ColorProperty);
    }

    /// <summary>
    /// Writes <see cref="ColorProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="color">
    /// The custom background color of the tooltip, or <see langword="null" /> to use the preset color
    /// or the theme's background.
    /// </param>
    public static void SetColor(Control element, Color? color)
    {
        element.SetValue(ColorProperty, color);
    }

    /// <summary>
    /// Reads <see cref="IsUseOverlayHostProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Whether the tooltip is shown in the overlay layer of the host's window instead of a popup of its
    /// own; false by default.
    /// </returns>
    public static bool GetIsUseOverlayHost(Control element)
    {
        return element.GetValue(IsUseOverlayHostProperty);
    }

    /// <summary>
    /// Writes <see cref="IsUseOverlayHostProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// <see langword="true" /> to show the tooltip in the overlay layer of the host's window instead of
    /// a popup of its own.
    /// </param>
    public static void SetIsUseOverlayHost(Control element, bool value)
    {
        element.SetValue(IsUseOverlayHostProperty, value);
    }

    /// <summary>
    /// Reads <see cref="IsArrowVisibleProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Whether the tooltip shows the arrow that points at the host; true by default. A placement that
    /// has no arrow ignores the value.
    /// </returns>
    public static bool GetIsArrowVisible(Control element)
    {
        return element.GetValue(IsArrowVisibleProperty);
    }

    /// <summary>
    /// Writes <see cref="IsArrowVisibleProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="flag">
    /// <see langword="false" /> to hide the arrow that points at the host.
    /// </param>
    public static void SetIsArrowVisible(Control element, bool flag)
    {
        element.SetValue(IsArrowVisibleProperty, flag);
    }

    /// <summary>
    /// Reads <see cref="IsPointAtCenterProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Whether the tooltip points at the center of the host instead of its edge; false by default.
    /// </returns>
    public static bool GetIsPointAtCenter(Control element)
    {
        return element.GetValue(IsPointAtCenterProperty);
    }

    /// <summary>
    /// Writes <see cref="IsPointAtCenterProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="flag">
    /// <see langword="true" /> to make the tooltip point at the center of the host instead of its edge.
    /// </param>
    public static void SetIsPointAtCenter(Control element, bool flag)
    {
        element.SetValue(IsPointAtCenterProperty, flag);
    }

    /// <summary>
    /// Reads <see cref="IsOpenProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that shows the tooltip.
    /// </param>
    /// <returns>
    /// The requested open state of the tooltip of the element. It can be true while the tooltip is not
    /// shown, when the element has no tip or is detached from the visual tree.
    /// </returns>
    public static bool GetIsOpen(Control element)
    {
        return element.GetValue(IsOpenProperty);
    }

    /// <summary>
    /// Writes <see cref="IsOpenProperty" /> on <paramref name="element" />. true opens the tooltip of the
    /// host, false closes it; the tooltip service writes this value as the pointer moves.
    /// </summary>
    /// <param name="element">
    /// The element that shows the tooltip.
    /// </param>
    /// <param name="value">
    /// <see langword="true" /> opens the tooltip once the host has a tip and is attached to the visual
    /// tree; <see langword="false" /> closes it.
    /// </param>
    public static void SetIsOpen(Control element, bool value)
    {
        element.SetValue(IsOpenProperty, value);
    }

    /// <summary>
    /// Reads <see cref="PlacementProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Where the tooltip is placed relative to the host. The default is <see cref="PlacementMode.Top" />.
    /// </returns>
    public static PlacementMode GetPlacement(Control element)
    {
        return element.GetValue(PlacementProperty);
    }

    /// <summary>
    /// Writes <see cref="PlacementProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// Where the tooltip is placed relative to the host. <see cref="PlacementMode.Center" /> and
    /// <see cref="PlacementMode.Pointer" /> cannot show an arrow.
    /// </param>
    public static void SetPlacement(Control element, PlacementMode value)
    {
        element.SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Reads <see cref="HorizontalOffsetProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The horizontal offset of the popup from its placed position in device-independent pixels; the
    /// default is 0.
    /// </returns>
    public static double GetHorizontalOffset(Control element)
    {
        return element.GetValue(HorizontalOffsetProperty);
    }

    /// <summary>
    /// Writes <see cref="HorizontalOffsetProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// The horizontal offset of the popup from its placed position, in device-independent pixels.
    /// </param>
    public static void SetHorizontalOffset(Control element, double value)
    {
        element.SetValue(HorizontalOffsetProperty, value);
    }

    /// <summary>
    /// Reads <see cref="VerticalOffsetProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The vertical offset of the popup from its placed position in device-independent pixels; the
    /// default is 0.
    /// </returns>
    public static double GetVerticalOffset(Control element)
    {
        return element.GetValue(VerticalOffsetProperty);
    }

    /// <summary>
    /// Writes <see cref="VerticalOffsetProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// The vertical offset of the popup from its placed position, in device-independent pixels.
    /// </param>
    public static void SetVerticalOffset(Control element, double value)
    {
        element.SetValue(VerticalOffsetProperty, value);
    }

    /// <summary>
    /// Reads <see cref="ShowDelayProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The time in milliseconds that the pointer rests on the host before the tooltip service opens its
    /// tooltip; the default is 400.
    /// </returns>
    public static int GetShowDelay(Control element)
    {
        return element.GetValue(ShowDelayProperty);
    }

    /// <summary>
    /// Writes <see cref="ShowDelayProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// The time in milliseconds that the pointer rests on the host before the tooltip service opens its
    /// tooltip; 0 opens it at once.
    /// </param>
    public static void SetShowDelay(Control element, int value)
    {
        element.SetValue(ShowDelayProperty, value);
    }

    /// <summary>
    /// Reads <see cref="BetweenShowDelayProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The time window in milliseconds after a tooltip closes within which the tooltip of the next host
    /// opens without waiting for <see cref="ShowDelayProperty" />; the default is 100.
    /// </returns>
    public static int GetBetweenShowDelay(Control element)
    {
        return element.GetValue(BetweenShowDelayProperty);
    }

    /// <summary>
    /// Writes <see cref="BetweenShowDelayProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// The time window in milliseconds after a tooltip closes within which the tooltip of the next host
    /// opens at once; a negative value disables the window.
    /// </param>
    public static void SetBetweenShowDelay(Control element, int value)
    {
        element.SetValue(BetweenShowDelayProperty, value);
    }

    /// <summary>
    /// Reads <see cref="ShowOnDisabledProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Whether a disabled element still gets its tooltip. The value is inherited from the nearest
    /// ancestor that sets it; <see langword="false" /> when none does.
    /// </returns>
    public static bool GetShowOnDisabled(Control element)
    {
        return element.GetValue(ShowOnDisabledProperty);
    }

    /// <summary>
    /// Writes <see cref="ShowOnDisabledProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// <see langword="true" /> to let a disabled element still get its tooltip. The value is inherited by
    /// the descendants that do not set their own.
    /// </param>
    public static void SetShowOnDisabled(Control element, bool value)
    {
        element.SetValue(ShowOnDisabledProperty, value);
    }

    /// <summary>
    /// Reads <see cref="ServiceEnabledProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Whether the tooltip service shows tooltips for the element. The value is inherited from the nearest
    /// ancestor that sets it; <see langword="true" /> when none does.
    /// </returns>
    public static bool GetServiceEnabled(Control element)
    {
        return element.GetValue(ServiceEnabledProperty);
    }

    /// <summary>
    /// Writes <see cref="ServiceEnabledProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// <see langword="false" /> to stop the tooltip service from showing tooltips for the element and for the
    /// descendants that inherit the value.
    /// </param>
    public static void SetServiceEnabled(Control element, bool value)
    {
        element.SetValue(ServiceEnabledProperty, value);
    }

    /// <summary>
    /// Reads <see cref="MarginToAnchorProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The gap between the tooltip and its host in device-independent pixels; the default is 4.
    /// </returns>
    public static double GetMarginToAnchor(Control element)
    {
        return element.GetValue(MarginToAnchorProperty);
    }

    /// <summary>
    /// Writes <see cref="MarginToAnchorProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="margin">
    /// The gap between the tooltip and its host, in device-independent pixels.
    /// </param>
    public static void SetMarginToAnchor(Control element, double margin)
    {
        element.SetValue(MarginToAnchorProperty, margin);
    }

    /// <summary>
    /// Reads <see cref="IsCustomShowAndHideProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// Whether the app shows and hides the tooltip itself, not the tooltip service.
    /// </returns>
    public static bool GetIsCustomShowAndHide(Control element)
    {
        return element.GetValue(IsCustomShowAndHideProperty);
    }

    /// <summary>
    /// Writes <see cref="IsCustomShowAndHideProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="flag">
    /// <see langword="true" /> when the app shows and hides the tooltip itself, not the tooltip service.
    /// </param>
    public static void SetIsCustomShowAndHide(Control element, bool flag)
    {
        element.SetValue(IsCustomShowAndHideProperty, flag);
    }

    /// <summary>
    /// Reads <see cref="TextWrappingProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// How the tooltip text wraps inside its content area; <see cref="TextWrapping.Wrap" /> by default.
    /// </returns>
    public static TextWrapping GetTextWrapping(Control element)
    {
        return element.GetValue(TextWrappingProperty);
    }

    /// <summary>
    /// Writes <see cref="TextWrappingProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// How the tooltip text wraps inside its content area.
    /// </param>
    public static void SetTextWrapping(Control element, TextWrapping value)
    {
        element.SetValue(TextWrappingProperty, value);
    }

    /// <summary>
    /// Reads <see cref="TextTrimmingProperty" /> from <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// How the tooltip text is trimmed when it does not fit; <see cref="TextTrimming.None" /> by default.
    /// </returns>
    public static TextTrimming GetTextTrimming(Control element)
    {
        return element.GetValue(TextTrimmingProperty);
    }

    /// <summary>
    /// Writes <see cref="TextTrimmingProperty" /> on <paramref name="element" />.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <param name="value">
    /// How the tooltip text is trimmed when it does not fit.
    /// </param>
    public static void SetTextTrimming(Control element, TextTrimming value)
    {
        element.SetValue(TextTrimmingProperty, value);
    }

    /// <summary>
    /// Adds a handler for <see cref="ToolTipOpeningEvent" />. The event is raised on the host element only, so
    /// <paramref name="element" /> must be the host.
    /// </summary>
    /// <param name="element">
    /// The host element that shows the tooltip.
    /// </param>
    /// <param name="handler">
    /// The handler to add.
    /// </param>
    public static void AddToolTipOpeningHandler(Control element, EventHandler<CancelRoutedEventArgs> handler) =>
        element.AddHandler(ToolTipOpeningEvent, handler);

    /// <summary>
    /// Removes a <see cref="ToolTipOpeningEvent" /> handler that <see cref="AddToolTipOpeningHandler" /> added.
    /// </summary>
    /// <param name="element">
    /// The host element that carries the handler.
    /// </param>
    /// <param name="handler">
    /// The handler to remove.
    /// </param>
    public static void RemoveToolTipOpeningHandler(Control element, EventHandler<CancelRoutedEventArgs> handler) =>
        element.RemoveHandler(ToolTipOpeningEvent, handler);

    /// <summary>
    /// Adds a handler for <see cref="ToolTipClosingEvent" />. The event is raised on the host element only, so
    /// <paramref name="element" /> must be the host.
    /// </summary>
    /// <param name="element">
    /// The host element that shows the tooltip.
    /// </param>
    /// <param name="handler">
    /// The handler to add.
    /// </param>
    public static void AddToolTipClosingHandler(Control element, EventHandler<RoutedEventArgs> handler) =>
        element.AddHandler(ToolTipClosingEvent, handler);

    /// <summary>
    /// Removes a <see cref="ToolTipClosingEvent" /> handler that <see cref="AddToolTipClosingHandler" /> added.
    /// </summary>
    /// <param name="element">
    /// The host element that carries the handler.
    /// </param>
    /// <param name="handler">
    /// The handler to remove.
    /// </param>
    public static void RemoveToolTipClosingHandler(Control element, EventHandler<RoutedEventArgs> handler) =>
        element.RemoveHandler(ToolTipClosingEvent, handler);

    /// <summary>
    /// Called when the tooltip enters the visual tree: subscribes to theme token changes and resolves the color
    /// for the current theme at once. An override must call the base method, or the color never tracks theme
    /// changes.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateColorTracking();
    }

    /// <summary>
    /// Called when the tooltip leaves the visual tree: releases the theme token subscription, so that a detached
    /// tooltip no longer refreshes its color on theme changes. An override must call the base method, or the
    /// subscription outlives the attachment.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _colorTracker?.Dispose();
    }

    /// <summary>
    /// Looks up the arrow decorator used for popup geometry. A template without it reports no arrow.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _arrowDecoratedBox = e.NameScope.Find<ArrowDecoratedBox>(ArrowDecoratedBox.ArrowDecoratorPart);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TemplateProperty)
        {
            _arrowDecoratedBox = null;
        }
        else if (AdornedControl is { } host)
        {
            UpdatePresentation(host, change.Property);
        }
    }

    #endregion

    #region 实现 IShadowMaskInfoProvider 接口

    CornerRadius IShadowMaskInfoProvider.GetMaskCornerRadius()
    {
        return ResolveArrowDecoratedBox()?.GetMaskCornerRadius() ?? new CornerRadius(0);
    }

    Rect IShadowMaskInfoProvider.GetMaskBounds()
    {
        return ResolveArrowDecoratedBox()?.GetMaskBounds() ?? new Rect(Bounds.Size);
    }

    IBrush? IShadowMaskInfoProvider.GetMaskBackground()
    {
        return Background;
    }

    #endregion

    #region 实现 IArrowAwareShadowMaskInfoProvider 接口

    ArrowPosition IArrowAwareShadowMaskInfoProvider.GetArrowPosition()
    {
        return ResolveArrowDecoratedBox()?.ArrowPosition ?? default;
    }

    bool IArrowAwareShadowMaskInfoProvider.IsArrowVisible()
    {
        // Report no arrow when the arrow part is unavailable; the popup degrades its shadow and placement to match.
        return ResolveArrowDecoratedBox()?.IsArrowVisible ?? false;
    }

    void IArrowAwareShadowMaskInfoProvider.SetArrowOpacity(double opacity)
    {
        if (ResolveArrowDecoratedBox() is { } arrowDecoratedBox)
        {
            arrowDecoratedBox.ArrowOpacity = opacity;
        }
    }

    Rect IArrowAwareShadowMaskInfoProvider.GetArrowIndicatorBounds()
    {
        return ResolveArrowDecoratedBox()?.ArrowIndicatorBounds ?? default;
    }

    Rect IArrowAwareShadowMaskInfoProvider.GetArrowIndicatorLayoutBounds()
    {
        return ResolveArrowDecoratedBox()?.ArrowIndicatorLayoutBounds ?? default;
    }

    AbstractArrowDecoratedBox? IArrowAwareShadowMaskInfoProvider.GetArrowDecoratedBox()
    {
        return ResolveArrowDecoratedBox();
    }

    #endregion

    #region 内部实现

    private static void IsOpenChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var host = (Control)e.Sender;
        if (GetIsOpen(host))
        {
            host.AttachedToVisualTree += HostAttached;
            host.DetachedFromVisualTree += HostDetached;
        }
        else
        {
            host.AttachedToVisualTree -= HostAttached;
            host.DetachedFromVisualTree -= HostDetached;
        }
        ReconcileOpenState(host);
    }

    private static void HostAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ReconcileOpenState((Control)sender!);
    }

    private static void HostDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        // PresentationSource is still set inside the detach notification.
        var host = (Control)sender!;
        if (host.GetValue(ToolTipProperty) is { } tip && tip.AdornedControl == host)
        {
            tip.CloseForLifecycle(host);
        }
    }

    private static void TipChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var host = (Control)e.Sender;
        if (host.GetValue(ToolTipProperty) is { } current)
        {
            if (e.OldValue is not ToolTip && e.NewValue is not null and not ToolTip)
            {
                // Only the generated wrapper owns its Content. A supplied instance can have its own binding.
                current.Content = e.NewValue;
            }
            else
            {
                host.ClearValue(ToolTipProperty);
                if (current.AdornedControl == host)
                {
                    current.CloseForLifecycle(host);
                }
            }
        }
        if (GetIsOpen(host))
        {
            ReconcileOpenState(host);
        }
    }

    private static void IsPopupPinnedOpenChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var host = (Control)e.Sender;
        if (GetIsPopupPinnedOpen(host))
        {
            host.SetCurrentValue(IsOpenProperty, true);
        }
        else if (GetIsOpen(host))
        {
            // Unpinning releases the constraint without replaying a close attempted while pinned.
            host.SetCurrentValue(IsOpenProperty, host.GetValue(ToolTipProperty)?._popup?.IsOpen == true);
        }
    }

    private static bool CoerceIsOpen(AvaloniaObject sender, bool value) =>
        value || sender is Control control && GetIsPopupPinnedOpen(control);

    private static void RaiseTransition(Control host, RoutedEventArgs args)
    {
        host.SetValue(TransitionProperty, args.RoutedEvent);
        try
        {
            host.RaiseEvent(args);
        }
        finally
        {
            host.ClearValue(TransitionProperty);
        }
    }

    private static void ReconcileOpenState(Control host)
    {
        if (host.GetValue(TransitionProperty) is not null)
        {
            return;
        }

        var current = host.GetValue(ToolTipProperty);
        if (!GetIsOpen(host))
        {
            if (current?.AdornedControl == host && current._popup is { IsOpen: true, IsPlayingCloseMotion: false } popup)
            {
                RaiseTransition(host, new RoutedEventArgs(ToolTipClosingEvent));
                if (GetIsOpen(host))
                {
                    ReconcileOpenState(host);
                }
                else if (current.AdornedControl == host)
                {
                    popup.IsOpen = false;
                }
            }
            return;
        }

        if (!host.IsAttachedToVisualTree() || GetTip(host) is null ||
            (current?.AdornedControl == host && current._popup is { IsOpen: true, IsPlayingCloseMotion: false }))
        {
            return;
        }

        var args = new CancelRoutedEventArgs(ToolTipOpeningEvent);
        RaiseTransition(host, args);
        if (args.Cancel)
        {
            host.SetCurrentValue(IsOpenProperty, false);
            return;
        }
        if (!GetIsOpen(host) || !host.IsAttachedToVisualTree() || GetTip(host) is not { } content)
        {
            return;
        }

        var tip = host.GetValue(ToolTipProperty);
        if (tip is null)
        {
            tip = content as ToolTip ?? new ToolTip { Content = content };
            host.SetValue(ToolTipProperty, tip);
        }
        if (tip.AdornedControl is { } previous && previous != host)
        {
            // A tooltip is a visual and can only belong to one popup host at a time.
            if (GetIsPopupPinnedOpen(previous))
            {
                host.SetCurrentValue(IsOpenProperty, false);
                return;
            }
            previous.SetCurrentValue(IsOpenProperty, false);
            if (tip.AdornedControl == previous)
            {
                tip.CloseForLifecycle(previous);
            }
            if (!GetIsOpen(host) || !host.IsAttachedToVisualTree() || host.GetValue(ToolTipProperty) != tip)
            {
                return;
            }
        }
        tip.Open(host);
    }

    private void Open(Control host)
    {
        if (AdornedControl == host && _popup is { IsPlayingCloseMotion: true })
        {
            _popup.CancelCloseAnimation();
            return;
        }

        _popup ??= CreatePopup();
        AdornedControl = host;
        host.PropertyChanged += HostPropertyChanged;
        try
        {
            _popup.PlacementTarget = host;
            _popup.SetPopupParent(host);
            UpdatePresentation(host);
            _popup.IsOpen = true;
        }
        catch
        {
            ReleaseHost();
            throw;
        }
    }

    private Popup CreatePopup()
    {
        var popup = new Popup
        {
            Child = this,
            TakesFocusFromNativeControl = false,
            WindowManagerAddShadowHint = false
        };

        // This popup lives outside the template and shares the tooltip's lifetime. Its motion and
        // shadow sources never switch when the host changes.
        popup[!Popup.OpenMotionProperty] = this[!OpenMotionProperty];
        popup[!Popup.CloseMotionProperty] = this[!CloseMotionProperty];
        popup[!Popup.MotionDurationProperty] = this[!MotionDurationProperty];
        popup[!Popup.IsMotionEnabledProperty] = this[!IsMotionEnabledProperty];
        popup[!Popup.PopupRootShadowProperty] = this[!ToolTipShadowsProperty];
        popup[!Popup.OverlayHostShadowProperty] = this[!ToolTipShadowsProperty];
        popup.Opened += HandlePopupOpened;
        popup.Closed += HandlePopupClosed;
        popup.PositionFlipped += HandlePositionFlipped;
        return popup;
    }

    private void CloseForLifecycle(Control host)
    {
        if (_popup is { IsOpen: true, IsPlayingCloseMotion: false } && host.GetValue(TransitionProperty) is null)
        {
            RaiseTransition(host, new RoutedEventArgs(ToolTipClosingEvent));
        }
        if (AdornedControl == host)
        {
            host.PropertyChanged -= HostPropertyChanged;
            AdornedControl = null;
            _popup!.CloseForLifecycle();
        }
    }

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        PseudoClasses.Set(ToolTipPseudoClass.Open, true);
    }

    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        var host = AdornedControl;
        ReleaseHost();
        if (host is not null && GetIsOpen(host) && host.GetValue(ToolTipProperty) == this)
        {
            host.SetCurrentValue(IsOpenProperty, false);
        }
    }

    private void ReleaseHost()
    {
        if (AdornedControl is { } host)
        {
            host.PropertyChanged -= HostPropertyChanged;
            AdornedControl = null;
        }
        PseudoClasses.Set(ToolTipPseudoClass.Open, false);
        _popup!.IsPopupPinnedOpen = false;
        _popup.SetPopupParent(null);
        _popup.PlacementTarget = null;
        // A cached border visual can retain the old overlay's positioning request and its target.
        _popup.ReleaseDetachedContentCompositionCaches();
    }

    private void HostPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is Control host && host == AdornedControl)
        {
            UpdatePresentation(host, e.Property);
        }
    }

    private T GetToolTipValue<T>(Control host, AttachedProperty<T> property) =>
        IsSet(property) ? GetValue(property) : host.GetValue(property);

    // Only the open tooltip knows the cross-root host. Resolve the source on each effective change
    // so that clearing an instance override immediately restores the current host or token value.
    private void UpdatePresentation(Control host, AvaloniaProperty? property = null)
    {
        var popup = _popup!;
        if (property is null || property == PlacementProperty || property == IsArrowVisibleProperty)
        {
            var placement = GetToolTipValue(host, PlacementProperty);
            IsArrowVisibleEffective = GetToolTipValue(host, IsArrowVisibleProperty) &&
                                      PopupUtils.CanEnabledArrow(placement);
            popup.RequestedPlacement = placement;
            UpdateArrowPosition(placement, popup);
        }
        if (property is null || property == TipHostWidthProperty)
        {
            EffectiveTipHostWidth = GetToolTipValue(host, TipHostWidthProperty);
        }
        if (property is null || property == TextWrappingProperty)
        {
            EffectiveTextWrapping = GetToolTipValue(host, TextWrappingProperty);
        }
        if (property is null || property == TextTrimmingProperty)
        {
            EffectiveTextTrimming = GetToolTipValue(host, TextTrimmingProperty);
        }
        if (property is null || property == HorizontalOffsetProperty)
        {
            popup.HorizontalOffset = GetToolTipValue(host, HorizontalOffsetProperty);
        }
        if (property is null || property == VerticalOffsetProperty)
        {
            popup.VerticalOffset = GetToolTipValue(host, VerticalOffsetProperty);
        }
        if (property is null || property == IsPointAtCenterProperty)
        {
            popup.IsPointAtCenter = GetToolTipValue(host, IsPointAtCenterProperty);
        }
        if (property is null || property == MarginToAnchorProperty || property == ThemeMarginToAnchorProperty)
        {
            popup.MarginToAnchor = IsSet(MarginToAnchorProperty) || host.IsSet(MarginToAnchorProperty)
                ? GetToolTipValue(host, MarginToAnchorProperty)
                : ThemeMarginToAnchor;
        }
        if (property is null || property == IsUseOverlayHostProperty)
        {
            popup.ShouldUseOverlayLayer = GetIsUseOverlayHost(host);
        }
        if (property is null || property == IsPopupPinnedOpenProperty)
        {
            popup.IsPopupPinnedOpen = GetIsPopupPinnedOpen(host);
        }
        if (property == ColorProperty || property == PresetColorProperty || property == AtomUI.Controls.ColorFit.ModeProperty)
        {
            UpdateColorTracking();
        }
    }

    private void HandlePositionFlipped(object? sender, PopupFlippedEventArgs args)
    {
        if (sender is Popup { RequestedPlacement: { } placement } popup)
        {
            UpdateArrowPosition(placement, popup);
        }
    }

    private void UpdateArrowPosition(PlacementMode placement, Popup popup)
    {
        if (PopupUtils.CalculateArrowPosition(placement, null, null) is { } position)
        {
            ArrowPosition = ArrowPositionUtils.FlipArrowPosition(position, popup.IsHorizontalFlipped, popup.IsVerticalFlipped);
        }
    }

    private ArrowDecoratedBox? ResolveArrowDecoratedBox()
    {
        if (_arrowDecoratedBox is null)
        {
            // Build the template at once while the control is attached and styled. The result is null when the
            // template is not ready or the theme provides no PART_ArrowDecorator part; callers then degrade to
            // no arrow.
            ApplyTemplate();
        }

        return _arrowDecoratedBox;
    }

    private void UpdateColorTracking()
    {
        if (AdornedControl is not { } host || !this.IsAttachedToVisualTree())
        {
            return;
        }
        if (GetToolTipValue(host, PresetColorProperty) is not null || GetToolTipValue(host, ColorProperty) is not null)
        {
            _colorTracker ??= new InstanceSurfaceTracker(this, UpdateColorBackground);
            if (!_colorTracker.IsTracking)
            {
                // Track resolves the current snapshot once on subscription.
                _colorTracker.Track(true);
                return;
            }
        }
        else
        {
            _colorTracker?.Dispose();
        }
        UpdateColorBackground();
    }

    private void UpdateColorBackground()
    {
        if (AdornedControl is not { } host)
        {
            return;
        }

        InstanceColor? requested = GetToolTipValue(host, PresetColorProperty) is { } presetColorType
            ? InstanceColor.FromPreset(PresetPrimaryColor.GetColor(presetColorType))
            : GetToolTipValue(host, ColorProperty) is { } color
                ? InstanceColor.FromValue(color)
                : null;
        if (requested is not { } instanceColor)
        {
            // Falls back to the ToolTipBackground and ToolTipColor Tokens the ControlTheme gives both properties.
            ClearValue(ColorBackgroundProperty);
            ClearValue(ColorForegroundProperty);
            return;
        }

        // The design language fits the label to the fill, preserving an explicit ToolTipColor.
        var preferred = SurfaceInks.ReadPreferred(ToolTipTokenKind.ToolTipColor, null, this);
        // ColorFit.Mode is read from the host the tooltip belongs to, whose tree the popup is not part of.
        if (InstanceSurface.TryResolveSolidLabel(this, instanceColor, preferred, out var paint, host))
        {
            SetPaint(ColorBackgroundProperty, paint.Rest);
            SetPaint(ColorForegroundProperty, paint.Foreground);
        }
        else if (instanceColor.Preset is null)
        {
            // Without a theme a custom color is drawn as named; a preset needs the snapshot's palettes.
            SetPaint(ColorBackgroundProperty, instanceColor.Value);
            ClearValue(ColorForegroundProperty);
        }
        else
        {
            ClearValue(ColorBackgroundProperty);
            ClearValue(ColorForegroundProperty);
        }
    }

    private void SetPaint(StyledProperty<IBrush?> property, Color color)
    {
        if (GetValue(property) is not ISolidColorBrush { Opacity: 1.0 } current || current.Color != color)
        {
            SetValue(property, new ImmutableSolidColorBrush(color));
        }
    }

    #endregion
}
