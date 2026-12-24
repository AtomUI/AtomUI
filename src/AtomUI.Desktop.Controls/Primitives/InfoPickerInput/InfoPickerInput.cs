using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Base class of input controls that open a picker in a popup, including date and time pickers.
/// It provides the input box, the add-on decorated box, the popup and its open state, and the form item
/// integration; a derived control supplies the content of the popup by implementing
/// <see cref="CreatePickerPresenter" />.
/// </summary>
[PseudoClasses(InfoPickerPseudoClass.Choosing, InfoPickerPseudoClass.FlyoutOpen, InfoPickerPseudoClass.Previewing)]
public abstract class InfoPickerInput : TemplatedControl,
                                        IInputAffixes,
                                        IMotionAwareControl,
                                        ICompactSpaceAware,
                                        IFormItemAware,
                                        IInputControlStatusAware,
                                        IInputControlStyleVariantAware,
                                        ICustomizableSizeTypeAware,
                                        IFormItemFeedbackAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="LeftAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> LeftAddOnProperty =
        AddOnDecoratedBox.LeftAddOnProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="LeftAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LeftAddOnTemplateProperty =
        AddOnDecoratedBox.LeftAddOnTemplateProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="RightAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> RightAddOnProperty =
        AddOnDecoratedBox.RightAddOnProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="RightAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> RightAddOnTemplateProperty =
        AddOnDecoratedBox.RightAddOnTemplateProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="InnerLeftContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AddOnDecoratedBox.InnerRightContentProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="PlaceholderText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<InfoPickerInput, string?>(nameof(PlaceholderText));

    /// <summary>
    /// Identifies the <see cref="InfoIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> InfoIconProperty =
        AvaloniaProperty.Register<InfoPickerInput, PathIcon?>(nameof(InfoIcon));

    /// <summary>
    /// Identifies the <see cref="PickerPlacement" /> property.
    /// </summary>
    public static readonly StyledProperty<PlacementMode> PickerPlacementProperty =
        AvaloniaProperty.Register<InfoPickerInput, PlacementMode>(nameof(PickerPlacement),
            PlacementMode.BottomEdgeAlignedLeft,
            coerce: CoercePickerPlacement);

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        ArrowDecoratedBox.IsArrowVisibleProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="IsPointAtCenter" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPointAtCenterProperty =
        Flyout.IsPointAtCenterProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="PopupMarginToAnchor" /> property.
    /// </summary>
    public static readonly StyledProperty<double> PopupMarginToAnchorProperty =
        AvaloniaProperty.Register<InfoPickerInput, double>(nameof(PopupMarginToAnchor));

    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AvaloniaProperty.Register<InfoPickerInput, bool>(nameof(IsClearButtonEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsReadOnly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        Avalonia.Controls.TextBox.IsReadOnlyProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// Identifies the <see cref="PickerPresenter" /> property.
    /// </summary>
    public static readonly DirectProperty<InfoPickerInput, Control?> PickerPresenterProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, Control?>(nameof(PickerPresenter), o => o.PickerPresenter);

    /// <summary>
    /// Identifies the <see cref="IsPickerOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPickerOpenProperty =
        AvaloniaProperty.Register<InfoPickerInput, bool>(nameof(IsPickerOpen), coerce: CoerceIsPickerOpen);

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<InfoPickerInput>();

    /// <summary>
    /// The motion played when the picker popup opens. The value is set on the picker and forwarded to the
    /// popup by the theme; without a local value the theme supplies <c>PopupMotionDefaults.SelectOpen</c>.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// The motion played when the picker popup closes. The value is set on the picker and forwarded to the
    /// popup by the theme; without a local value the theme supplies <c>PopupMotionDefaults.SelectClose</c>.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// The content of the add-on attached to the left of the input frame, outside the frame.
    /// <see langword="null" /> shows no add-on.
    /// </summary>
    public object? LeftAddOn
    {
        get => GetValue(LeftAddOnProperty);
        set => SetValue(LeftAddOnProperty, value);
    }

    /// <summary>
    /// The data template used to present <see cref="LeftAddOn" />.
    /// </summary>
    public IDataTemplate? LeftAddOnTemplate
    {
        get => GetValue(LeftAddOnTemplateProperty);
        set => SetValue(LeftAddOnTemplateProperty, value);
    }

    /// <summary>
    /// The content of the add-on attached to the right of the input frame, outside the frame.
    /// <see langword="null" /> shows no add-on.
    /// </summary>
    public object? RightAddOn
    {
        get => GetValue(RightAddOnProperty);
        set => SetValue(RightAddOnProperty, value);
    }

    /// <summary>
    /// The data template used to present <see cref="RightAddOn" />.
    /// </summary>
    public IDataTemplate? RightAddOnTemplate
    {
        get => GetValue(RightAddOnTemplateProperty);
        set => SetValue(RightAddOnTemplateProperty, value);
    }

    /// <summary>
    /// The content shown inside the input frame, to the left of the input text. A control set here is not
    /// part of the area where a click opens the picker. <see langword="null" /> shows nothing.
    /// </summary>
    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }

    /// <summary>
    /// The data template used to present <see cref="InnerLeftContent" />. The template receives the supplied content.
    /// </summary>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }

    /// <summary>
    /// The content after the suffix button, inside the frame. Interacting with this content does not open
    /// the picker. <see langword="null" /> shows nothing.
    /// </summary>
    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }

    /// <summary>
    /// The data template used to present <see cref="InnerRightContent" />.
    /// </summary>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }

    /// <summary>
    /// The font and height preset shared by the frame and its editors. <c>Custom</c> keeps the base
    /// font size unless overridden and removes the preset height limit.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// The style variant of the input frame. The value is forwarded to the decorated box that paints the
    /// frame; only <c>Outlined</c> reports a border width to a container that uses the picker in a compact
    /// space.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// The status of the input, painted by the input frame. It is forwarded to the decorated box, together
    /// with the status reported by the form item through <see cref="NotifyValidateStatus" />, and both feed
    /// <see cref="EffectiveStatus" />.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// The text shown by the input box while it is empty. <see langword="null" /> shows no placeholder.
    /// </summary>
    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>
    /// The icon shown at the right end of the input, inside the frame, by the suffix button. That button
    /// turns into the clear button while the input can be cleared, and it is visible only when this value
    /// is set, so <see langword="null" /> hides both the icon and the clear button.
    /// </summary>
    public PathIcon? InfoIcon
    {
        get => GetValue(InfoIconProperty);
        set => SetValue(InfoIconProperty, value);
    }

    /// <summary>
    /// Where the popup is placed relative to the picker. It also decides the position of the arrow and
    /// whether an arrow can be shown. <c>Pointer</c>, <c>Custom</c>, <c>AnchorAndGravity</c> and
    /// <c>Center</c> are replaced by <c>BottomEdgeAlignedLeft</c>, the default.
    /// </summary>
    public PlacementMode PickerPlacement
    {
        get => GetValue(PickerPlacementProperty);
        set => SetValue(PickerPlacementProperty, value);
    }

    /// <summary>
    /// Whether the popup shows an arrow that points to the picker. The arrow also needs a placement that
    /// supports one; <see cref="IsArrowVisibleEffective" /> holds the result. The theme's default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Whether the popup is anchored to the center of the picker rather than to a point on its edge. The
    /// value is forwarded to the popup.
    /// </summary>
    public bool IsPointAtCenter
    {
        get => GetValue(IsPointAtCenterProperty);
        set => SetValue(IsPointAtCenterProperty, value);
    }

    /// <summary>
    /// The distance between the popup and the picker, in device-independent pixels. The value is forwarded
    /// to the popup. The theme supplies the picker's <c>PopupMarginToAnchor</c> token by default.
    /// </summary>
    public double PopupMarginToAnchor
    {
        get => GetValue(PopupMarginToAnchorProperty);
        set => SetValue(PopupMarginToAnchorProperty, value);
    }

    /// <summary>
    /// Whether the user can clear a value with the clear button. Defaults to true.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    /// <summary>
    /// Makes the input read-only: the text cannot be edited, typing and Enter no longer open or submit the
    /// picker, a click on the input no longer opens it, and the clear button stays hidden. The value is
    /// forwarded to the input box.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>
    /// Whether the popup and the arrow box play their open and close motion. The value is forwarded to
    /// both; without a local value the theme supplies the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// The presenter created on first open and reused until visual detach. Null before creation and after release.
    /// </summary>
    public Control? PickerPresenter => _pickerPresenter;

    /// <summary>
    /// Whether the picker popup is open. Setting it to <see langword="true" /> creates the presenter when
    /// needed and then shows the popup; setting it to <see langword="false" /> raises the close
    /// notifications and hides the popup. A popup closed by light dismiss resets the value to
    /// <see langword="false" />. While <see cref="IsPopupPinnedOpen" /> is <see langword="true" />,
    /// <see langword="false" /> is coerced back to <see langword="true" /> except during a lifecycle close.
    /// </summary>
    public bool IsPickerOpen
    {
        get => GetValue(IsPickerOpenProperty);
        set => SetValue(IsPickerOpenProperty, value);
    }

    /// <summary>
    /// Keeps the popup open: setting it to <see langword="true" /> opens the picker, and while it is set
    /// the picker ignores requests to close, such as focus leaving the picker. Setting it back does not
    /// close an open popup. The value is relayed to the popup.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<InfoPickerInput, string?>(nameof(Text));

    internal static readonly DirectProperty<InfoPickerInput, double> PreferredInputWidthProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, double>(nameof(PreferredInputWidth),
            o => o.PreferredInputWidth,
            (o, v) => o.PreferredInputWidth = v);

    internal static readonly DirectProperty<InfoPickerInput, bool> IsClearButtonVisibleProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, bool>(nameof(IsClearButtonVisible),
            o => o.IsClearButtonVisible);

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<InfoPickerInput>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<InfoPickerInput>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<InfoPickerInput>();

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<InfoPickerInput>();

    internal static readonly StyledProperty<IFormValidateFeedback?> FormFeedbackProperty =
        AvaloniaProperty.Register<InfoPickerInput, IFormValidateFeedback?>(nameof(FormFeedback));

    internal static readonly StyledProperty<bool> ShouldUseOverlayPopupProperty =
        AvaloniaProperty.Register<InfoPickerInput, bool>(nameof(ShouldUseOverlayPopup), true);

    internal static readonly DirectProperty<InfoPickerInput, bool> IsArrowVisibleEffectiveProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, bool>(nameof(IsArrowVisibleEffective),
            o => o.IsArrowVisibleEffective,
            (o, v) => o.IsArrowVisibleEffective = v);

    internal static readonly DirectProperty<InfoPickerInput, InputControlStatus> EffectiveStatusProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, InputControlStatus>(
            nameof(EffectiveStatus),
            o => o.EffectiveStatus,
            (o, v) => o.EffectiveStatus = v);

    internal static readonly DirectProperty<InfoPickerInput, bool> IsPopupHorizontalFlippedProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, bool>(nameof(IsPopupHorizontalFlipped),
            o => o.IsPopupHorizontalFlipped,
            (o, v) => o.IsPopupHorizontalFlipped = v);

    internal static readonly DirectProperty<InfoPickerInput, bool> IsPopupVerticalFlippedProperty =
        AvaloniaProperty.RegisterDirect<InfoPickerInput, bool>(nameof(IsPopupVerticalFlipped),
            o => o.IsPopupVerticalFlipped,
            (o, v) => o.IsPopupVerticalFlipped = v);

    internal static readonly StyledProperty<ArrowPosition> ArrowPositionProperty =
        ArrowDecoratedBox.ArrowPositionProperty.AddOwner<InfoPickerInput>();

    internal string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private double _preferredInputWidth = double.NaN;

    internal double PreferredInputWidth
    {
        get => _preferredInputWidth;
        set => SetAndRaise(PreferredInputWidthProperty, ref _preferredInputWidth, value);
    }

    private bool _isClearButtonVisible;

    internal bool IsClearButtonVisible
    {
        get => _isClearButtonVisible;
        private set => SetAndRaise(IsClearButtonVisibleProperty, ref _isClearButtonVisible, value);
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

    internal FormValidateStatus FormStatus
    {
        get => GetValue(FormStatusProperty);
        private set => SetCurrentValue(FormStatusProperty, value);
    }

    internal IFormValidateFeedback? FormFeedback
    {
        get => GetValue(FormFeedbackProperty);
        set => SetValue(FormFeedbackProperty, value);
    }

    internal bool ShouldUseOverlayPopup
    {
        get => GetValue(ShouldUseOverlayPopupProperty);
        set => SetValue(ShouldUseOverlayPopupProperty, value);
    }

    private bool _isArrowVisibleEffective;

    internal bool IsArrowVisibleEffective
    {
        get => _isArrowVisibleEffective;
        private set => SetAndRaise(IsArrowVisibleEffectiveProperty, ref _isArrowVisibleEffective, value);
    }

    private InputControlStatus _effectiveStatus;

    internal InputControlStatus EffectiveStatus
    {
        get => _effectiveStatus;
        private set => SetAndRaise(EffectiveStatusProperty, ref _effectiveStatus, value);
    }

    private bool _isPopupHorizontalFlipped;

    internal bool IsPopupHorizontalFlipped
    {
        get => _isPopupHorizontalFlipped;
        private set => SetAndRaise(IsPopupHorizontalFlippedProperty, ref _isPopupHorizontalFlipped, value);
    }

    private bool _isPopupVerticalFlipped;

    internal bool IsPopupVerticalFlipped
    {
        get => _isPopupVerticalFlipped;
        private set => SetAndRaise(IsPopupVerticalFlippedProperty, ref _isPopupVerticalFlipped, value);
    }

    internal ArrowPosition ArrowPosition
    {
        get => GetValue(ArrowPositionProperty);
        set => SetValue(ArrowPositionProperty, value);
    }

    #endregion

    private protected AddOnDecoratedBox? DecoratedBox { get; private set; }
    private Control? _pickerPresenter;

    /// <summary>
    /// Popup of the current template, or null before the template is applied or when the part is missing.
    /// </summary>
    protected Popup? PickerPopup { get; private set; }

    private protected bool IsChoosing { get; set; }

    /// <summary>
    /// The primary editor of the current template.
    /// </summary>
    protected TextBox? InputBox { get; private set; }

    private PickerClearUpButton? _clearButton;
    private IDisposable? _deactivationSubscription;
    private IDisposable? _presenterOwnerBinding;
    private EventHandler? _formValueChanged;
    private int _popupLifecycleCloseDepth;
    private bool _isCancelingEdit;
    private bool _isPreviewing;
    private Dictionary<AvaloniaProperty, Exception>? _bindingErrors;
    private FormatException? _inputError;

    static InfoPickerInput()
    {
        AffectsMeasure<InfoPickerInput>(PreferredInputWidthProperty, SizeTypeProperty);
        IsPickerOpenProperty.Changed.AddClassHandler<InfoPickerInput>((picker, _) => picker.HandleIsPickerOpenChanged());
        // Navigation keys reach the panel before the editor can move its caret.
        KeyDownEvent.AddClassHandler<InfoPickerInput>((picker, e) => picker.HandleInputKeyDown(e), RoutingStrategies.Tunnel);
    }

    /// <summary>
    /// Raised after the user clears a value with the clear button. Assignments, form resets and calls to
    /// <see cref="Clear" /> do not raise this event.
    /// </summary>
    public event EventHandler? Cleared;

    /// <summary>
    /// Clears the primary editor. Derived pickers clear their committed value and edit session as well.
    /// </summary>
    public virtual void Clear()
    {
        InputBox?.Clear();
    }

    /// <summary>
    /// Closes the picker popup when it is open, through the same path as setting
    /// <see cref="IsPickerOpen" /> to <see langword="false" />. The request is ignored while
    /// <see cref="IsPopupPinnedOpen" /> is <see langword="true" />.
    /// </summary>
    public void ClosePicker()
    {
        SetPickerOpenIfChanged(false);
    }

    /// <summary>
    /// Returns whether the picker has a committed value that the user can clear.
    /// </summary>
    protected abstract bool HasValueToClear();

    /// <summary>
    /// Re-evaluates the clear action after a change to the committed value.
    /// </summary>
    protected void ConfigureIsClearButtonVisible()
    {
        IsClearButtonVisible = IsClearButtonEnabled && IsEffectivelyEnabled && !IsReadOnly &&
                               (IsKeyboardFocusWithin || DecoratedBox is { IsInnerBoxHover: true }) &&
                               HasValueToClear();
    }

    /// <summary>
    /// Clears the value when the user activates the clear button.
    /// </summary>
    protected virtual void NotifyClearButtonClicked() => Clear();

    /// <summary>
    /// Starts an edit after the presenter is ready and before the popup is shown.
    /// </summary>
    protected virtual void OnPickerOpening()
    {
    }

    /// <summary>
    /// Settles the edit while the active endpoint is still known.
    /// </summary>
    protected virtual void OnPickerClosing()
    {
    }

    private protected bool IsPreviewing => _isPreviewing;

    /// <summary>
    /// Marks whether the input text is a hover preview rather than the candidate, which dims it.
    /// </summary>
    private protected void SetPreviewing(bool isPreviewing)
    {
        if (_isPreviewing == isPreviewing)
        {
            return;
        }

        _isPreviewing = isPreviewing;
        UpdatePseudoClasses();
    }

    /// <summary>
    /// Called once before releasing the current presenter on visual detach. Call the base method in overrides.
    /// </summary>
    protected virtual void OnPickerPresenterReleasing(Control presenter)
    {
    }

    /// <summary>
    /// Creates the control shown inside the picker popup. It is called when the picker opens and
    /// <see cref="PickerPresenter" /> is <see langword="null" />; the picker owns the returned control and
    /// releases it when it leaves the visual tree.
    /// </summary>
    /// <returns>
    /// The content of the popup.
    /// </returns>
    protected abstract Control CreatePickerPresenter();

    /// <summary>
    /// Sets <see cref="IsPickerOpen" /> to the requested state without replacing a binding or a local value
    /// on the property, and only when the value differs. The coercion for <see cref="IsPopupPinnedOpen" />
    /// still applies.
    /// </summary>
    /// <param name="isOpen">
    /// The requested open state.
    /// </param>
    protected void SetPickerOpenIfChanged(bool isOpen)
    {
        if (IsPickerOpen != isOpen)
        {
            SetCurrentValue(IsPickerOpenProperty, isOpen);
        }
    }

    /// <summary>
    /// Resolves the current template and restores a pending open request after popup setup.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        PickerPopup  = e.NameScope.Find<Popup>("PART_Popup");
        DecoratedBox = e.NameScope.Get<AddOnDecoratedBox>(AddOnDecoratedBox.AddOnDecoratedBoxPart);
        InputBox = e.NameScope.Get<TextBox>("PART_InfoInputBox");
        _clearButton = e.NameScope.Find<PickerClearUpButton>("PART_ClearUpButton");
        if (this.IsAttachedToVisualTree())
        {
            AttachTemplateHandlers();
        }

        ConfigurePickerPopup();
        ConfigureArrowPosition();
        ConfigureShowArrowEffective();
        ConfigureIsClearButtonVisible();
        if (PickerPopup is not null)
        {
            OnPickerPopupReady();
        }
        if (IsPopupPinnedOpen)
        {
            SetPickerOpenIfChanged(true);
        }
        if (IsPickerOpen)
        {
            EnsurePickerPresenter();
            ApplyPopupOpenState();
        }
    }

    /// <summary>
    /// Keeps the input interactive through the popup overlay. Called before opening a new template.
    /// </summary>
    private protected virtual void ConfigurePickerPopup()
    {
        if (PickerPopup is not null)
        {
            PickerPopup.OverlayInputPassThroughElement = InputBox;
        }
    }

    /// <summary>
    /// Called after the popup of a new template is configured and before applying a pending open request.
    /// </summary>
    protected virtual void OnPickerPopupReady()
    {
    }

    /// <summary>
    /// Handles the replacement of the template: closes the picker as a lifecycle close (see
    /// <see cref="IsLifecycleClosing" />) and releases the resources of the retired template, while
    /// <see cref="PickerPresenter" /> is kept for the new template.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.OldValue is IControlTemplate)
        {
            // Retired template theme activators can subscribe to this owner.
            // Logical detach only releases ordinary styles in the framework.
            var ownerParts = this.GetVisualDescendants().OfType<Control>()
                .Where(part => ReferenceEquals(part.TemplatedParent, this)).ToArray();
            // This owner intentionally preserves the presenter across templates.
            // It may already be absent from the retired Popup.Child subtree.
            var borders = PickerPresenter?.GetSelfAndVisualDescendants().OfType<Border>().ToArray();
            ClosePickerForLifecycle();
            DetachTemplateHandlers();
            PickerPopup  = null;
            DecoratedBox = null;
            InputBox = null;
            _clearButton = null;
            if (borders is not null)
            {
                foreach (var border in borders)
                {
                    border.ReleaseDetachedCompositionCache();
                }
            }
            if (ReferenceEquals(Template, e.NewValue))
            {
                foreach (var part in ownerParts)
                {
                    part.ReleaseTemplatedParentTheme();
                }
            }
        }
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Restores the template subscriptions and the active popup when an existing template is reattached.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachTemplateHandlers();
        ConfigureIsClearButtonVisible();
        if (_presenterOwnerBinding is null && PickerPresenter is not null)
        {
            ForwardTokenOwner(PickerPresenter);
        }
        UpdateDeactivationSubscription();
        if (IsPopupPinnedOpen)
        {
            SetPickerOpenIfChanged(true);
        }
    }

    /// <summary>
    /// Closes the picker as a lifecycle close before the base call, so that the close is counted as a
    /// lifecycle close and not as a user close (see <see cref="IsLifecycleClosing" />).
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        // The template popup closes itself when it leaves the logical tree, before the visual detach; close it here
        // first so that close counts as a lifecycle close.
        ClosePickerForLifecycle();
        base.OnDetachedFromLogicalTree(e);
    }

    /// <summary>
    /// Closes the picker as a lifecycle close, then releases what was attached with the template: the
    /// top-level deactivation subscription, the handlers on the decorated box and the clear button, and the
    /// presenter that the picker created. Call the base method from an override.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClosePickerForLifecycle();
        base.OnDetachedFromVisualTree(e);

        DetachTemplateHandlers();
        ClearOwnedPickerPresenter();
        ForwardTokenOwner(null);
    }

    /// <summary>
    /// Connects the current template parts while the picker is attached to a visual tree.
    /// </summary>
    private protected virtual void AttachTemplateHandlers()
    {
        if (PickerPopup is not null)
        {
            PickerPopup.Closed += HandlePickerPopupClosed;
        }
        if (DecoratedBox is not null)
        {
            DecoratedBox.PropertyChanged += HandleDecoratedBoxPropertyChanged;
        }
        if (_clearButton is not null)
        {
            _clearButton.ClearRequest += HandleClearRequest;
        }
        if (InputBox is not null)
        {
            InputBox.PropertyChanged += HandleInputTextChanged;
        }
    }

    /// <summary>
    /// Disconnects the editors and popup before visual detach or template replacement.
    /// </summary>
    private protected virtual void DetachTemplateHandlers()
    {
        if (PickerPopup is not null)
        {
            PickerPopup.Closed -= HandlePickerPopupClosed;
        }
        if (DecoratedBox is not null)
        {
            DecoratedBox.PropertyChanged -= HandleDecoratedBoxPropertyChanged;
        }
        if (_clearButton is not null)
        {
            _clearButton.ClearRequest -= HandleClearRequest;
        }
        if (InputBox is not null)
        {
            InputBox.PropertyChanged -= HandleInputTextChanged;
        }
    }

    private protected void HandleInputTextChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextBox.TextProperty && sender is TextBox input && !IsReadOnly && IsEffectivelyEnabled)
        {
            OnInputTextChanged(input, input.Text ?? string.Empty);
        }
    }

    /// <summary>
    /// Starts an edit after a derived picker distinguishes user input from its own formatted text.
    /// </summary>
    private protected virtual void OnInputTextChanged(TextBox input, string text)
    {
        SetPickerOpenIfChanged(true);
    }

    /// <summary>
    /// Opens the picker from its input frame. Add-ons and the clear button handle their own input.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs args)
    {
        base.OnPointerReleased(args);
        if (args.Handled || IsReadOnly || !IsEffectivelyEnabled || args.InitialPressMouseButton != MouseButton.Left ||
            args.Source is not Visual source || PickerPopup?.IsInsidePopup(source) == true ||
            DecoratedBox?.ContentFrame is not { } frame ||
            !new Rect(frame.Bounds.Size).Contains(args.GetPosition(frame)))
        {
            return;
        }

        for (Visual? current = source; current is not null && current != frame; current = current.GetVisualParent())
        {
            if (current == _clearButton)
            {
                break;
            }
            if (current is AddOnContentPresenter or InputClearIconButton)
            {
                return;
            }
        }

        OpenPickerFromPointer(args);
        args.Handled = true;
    }

    /// <summary>
    /// Opens the picker after a primary release inside the interactive portion of the frame.
    /// </summary>
    private protected virtual void OpenPickerFromPointer(PointerReleasedEventArgs args)
    {
        SetPickerOpenIfChanged(true);
    }

    private protected bool IsPickerElement(IInputElement? element)
    {
        return element is Visual visual &&
               (ReferenceEquals(visual, this) || this.IsVisualAncestorOf(visual) ||
                PickerPopup?.IsInsidePopup(visual) == true);
    }

    /// <summary>
    /// The picker closes because the user reverted the edit (Escape), so nothing is committed.
    /// </summary>
    private protected bool IsCancelingEdit => _isCancelingEdit;

    /// <summary>
    /// The picker closes because it leaves the visual tree or replaces its template; the draft is discarded so
    /// nothing is written back during teardown.
    /// </summary>
    private protected bool IsLifecycleClosing => _popupLifecycleCloseDepth > 0;

    /// <summary>
    /// The input holds text typed in this open session rather than a formatted value.
    /// </summary>
    private protected virtual bool HasPendingInputText => false;

    /// <summary>
    /// Determines whether an event source is the info input box (<c>InputBox</c>) or one of its visual
    /// descendants. The key-down handler of the picker ignores keys that come from any other element. Call the
    /// base method from an override to keep the input box recognized.
    /// </summary>
    /// <param name="source">
    /// The source of the event, such as <c>KeyEventArgs.Source</c>.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when <paramref name="source" /> is the info input box or lies within it; otherwise
    /// <see langword="false" />.
    /// </returns>
    private protected virtual bool IsPickerInputElement(object? source) =>
        source is Visual visual && InputBox is not null &&
        (ReferenceEquals(visual, InputBox) || InputBox.IsVisualAncestorOf(visual));

    /// <summary>
    /// Submits the current input on Enter. Derived pickers apply their own confirmation rules.
    /// </summary>
    private protected virtual void NotifyInputSubmit() => ClosePicker();

    /// <summary>
    /// Reverts the edit of this open session, including the input text; the picker closes afterwards unless the
    /// popup is pinned open.
    /// </summary>
    private protected virtual void NotifyEditCanceled()
    {
    }

    /// <summary>
    /// Tab in an input; returns true when the picker moved focus itself.
    /// </summary>
    private protected virtual bool NotifyInputTab(bool isBackward) => false;

    /// <summary>
    /// A navigation key in an open picker; returns true when the popup panel used it.
    /// </summary>
    private protected virtual bool NotifyNavigationKey(Key key, KeyModifiers modifiers) => false;

    /// <summary>
    /// Discards uncommitted edits just like Escape. A pinned popup remains open on the committed value.
    /// </summary>
    public void CancelEdit()
    {
        if (!IsPickerOpen || _isCancelingEdit)
        {
            return;
        }

        _isCancelingEdit = true;
        try
        {
            NotifyEditCanceled();
            ClosePicker();
        }
        finally
        {
            _isCancelingEdit = false;
        }
    }

    /// <summary>
    /// Closes the picker when focus moves to an element outside the picker and its popup. A popup that is
    /// pinned open stays open.
    /// </summary>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        CloseIfFocusLeftPicker(e.NewFocusedElement);
    }

    /// <summary>
    /// Closes the popup once focus is outside both the picker and its popup.
    /// </summary>
    private protected void CloseIfFocusLeftPicker(IInputElement? newFocusedElement)
    {
        if (IsPickerOpen && !IsPopupPinnedOpen && !IsPickerElement(newFocusedElement))
        {
            ClosePicker();
        }
    }

    /// <summary>
    /// Syncs the <c>Choosing</c>, <c>FlyoutOpen</c> and <c>Previewing</c> pseudo-classes with
    /// <see cref="IsChoosing" />, <see cref="IsPickerOpen" /> and the preview state. It runs when the open
    /// state or the preview state changes. Call the base method from an override.
    /// </summary>
    protected virtual void UpdatePseudoClasses()
    {
        PseudoClasses.Set(InfoPickerPseudoClass.FlyoutOpen, IsPickerOpen);
        PseudoClasses.Set(InfoPickerPseudoClass.Choosing, IsChoosing);
        PseudoClasses.Set(InfoPickerPseudoClass.Previewing, _isPreviewing);
    }

    /// <summary>
    /// Keeps validation errors for the range and each endpoint independent of the current draft.
    /// Call the base implementation when overriding this method.
    /// </summary>
    protected override void UpdateDataValidation(AvaloniaProperty property, BindingValueType state, Exception? error)
    {
        if (error is null)
        {
            if (_bindingErrors?.Remove(property) != true)
            {
                return;
            }
        }
        else
        {
            (_bindingErrors ??= [])[property] = error;
        }
        UpdateValidationErrors();
    }

    internal void UpdateInputValidation(bool invalid, Func<string?> getMessage)
    {
        if (invalid != (_inputError is not null))
        {
            _inputError = invalid ? new FormatException(getMessage()) : null;
            UpdateValidationErrors();
        }
    }

    private void UpdateValidationErrors()
    {
        // Control.UpdateDataValidation replaces the entire error list for each binding. Merge the
        // original errors before Avalonia applies the error converter, keeping the value source intact.
        List<object>? errors = null;
        if (_bindingErrors is not null)
        {
            foreach (var error in _bindingErrors.Values)
            {
                Append(error);
            }
        }
        if (_inputError is not null)
        {
            (errors ??= []).Add(_inputError);
        }
        SetCurrentValue(DataValidationErrors.ErrorsProperty, errors);

        void Append(Exception error)
        {
            switch (error)
            {
                case AggregateException aggregate:
                    foreach (var inner in aggregate.InnerExceptions)
                    {
                        Append(inner);
                    }
                    break;
                case BindingChainException:
                    break;
                case DataValidationException validation:
                    if (validation.ErrorData is { } data)
                    {
                        (errors ??= []).Add(data);
                    }
                    break;
                default:
                    (errors ??= []).Add(error);
                    break;
            }
        }
    }

    /// <summary>
    /// The border width reported to the container that uses the picker in a compact space, through
    /// <c>ICompactSpaceAware</c>: the border width of the input frame when the style variant is
    /// <c>Outlined</c>, otherwise <c>0</c>.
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

        if (DecoratedBox == null || DecoratedBox.StyleVariant != InputControlStyleVariant.Outlined)
        {
            return 0.0;
        }

        // All four borders are equally wide, so the left width stands for all of them.
        return DecoratedBox.InnerBoxBorderThickness.Left;
    }

    /// <summary>
    /// Keeps the derived state in step with property changes: the token owner of a new presenter, the
    /// effective arrow visibility, the effective status, the arrow position, the clear button when the
    /// keyboard focus within changes, and the open state when <see cref="IsPopupPinnedOpen" /> changes.
    /// Call the base method from an override.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsArrowVisibleProperty ||
            change.Property == PickerPlacementProperty)
        {
            ConfigureShowArrowEffective();
        }

        if (change.Property == StatusProperty ||
            change.Property == FormStatusProperty ||
            change.Property == DataValidationErrors.HasErrorsProperty ||
            change.Property == DataValidationErrors.ErrorsProperty)
        {
            UpdateEffectiveStatus();
        }

        if (change.Property == PickerPlacementProperty ||
            change.Property == IsPopupHorizontalFlippedProperty ||
            change.Property == IsPopupVerticalFlippedProperty)
        {
            ConfigureArrowPosition();
        }

        if (change.Property == IsKeyboardFocusWithinProperty || change.Property == IsClearButtonEnabledProperty)
        {
            ConfigureIsClearButtonVisible();
        }
        else if (change.Property == IsReadOnlyProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            ConfigureIsClearButtonVisible();
            if (IsPickerOpen && (IsReadOnly || !IsEffectivelyEnabled))
            {
                CancelEdit();
            }
        }

        if (change.Property == IsPopupPinnedOpenProperty)
        {
            if (change.GetNewValue<bool>())
            {
                SetPickerOpenIfChanged(true);
            }
            else if (IsPickerOpen)
            {
                if (PickerPopup is { IsOpen: true })
                {
                    SetCurrentValue(IsPickerOpenProperty, true);
                }
                else
                {
                    ClosePickerForLifecycle();
                }
            }
        }
    }

    /// <summary>
    /// Updates <see cref="IsArrowVisibleEffective" />, which allows the popup arrow only when
    /// <see cref="IsArrowVisible" /> is set and <see cref="PickerPlacement" /> supports an arrow. It runs
    /// when the template is applied and when either property changes.
    /// </summary>
    protected void ConfigureShowArrowEffective()
    {
        var isArrowVisibleEffective = IsArrowVisible && PopupUtils.CanEnabledArrow(PickerPlacement);
        if (IsArrowVisibleEffective != isArrowVisibleEffective)
        {
            SetCurrentValue(IsArrowVisibleEffectiveProperty, isArrowVisibleEffective);
        }
    }

    /// <summary>
    /// Updates <see cref="ArrowPosition" /> from <see cref="PickerPlacement" />, mirrored when the popup is
    /// flipped horizontally or vertically (<see cref="IsPopupHorizontalFlipped" /> and
    /// <see cref="IsPopupVerticalFlipped" />). A placement that yields no arrow position leaves the value
    /// unchanged. It runs when the template is applied and when the placement or a flip state changes.
    /// </summary>
    protected void ConfigureArrowPosition()
    {
        var arrowPosition = PopupUtils.CalculateArrowPosition(PickerPlacement, null, null);
        if (arrowPosition.HasValue)
        {
            arrowPosition = ArrowPositionUtils.FlipArrowPosition(arrowPosition.Value, IsPopupHorizontalFlipped, IsPopupVerticalFlipped);
            if (ArrowPosition != arrowPosition)
            {
                SetCurrentValue(ArrowPositionProperty, arrowPosition);
            }
        }
    }

    #region 实现 ICompactSpaceAware 接口

    void ICompactSpaceAware.NotifyPositionChange(SpaceItemPosition? position)
    {
        var isUsedInCompactSpace = position != null;
        if (IsUsedInCompactSpace != isUsedInCompactSpace)
        {
            IsUsedInCompactSpace = isUsedInCompactSpace;
        }

        if (CompactSpaceItemPosition != position)
        {
            CompactSpaceItemPosition = position;
        }
    }

    void ICompactSpaceAware.NotifyOrientationChange(Orientation orientation)
    {
        if (CompactSpaceOrientation != orientation)
        {
            CompactSpaceOrientation = orientation;
        }
    }

    double ICompactSpaceAware.GetBorderThickness()
    {
        return GetBorderThicknessForCompactSpace();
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
    void IFormItemFeedbackAware.SetFeedbackControl(FormValidateFeedback? value) => NotifySetFeedBackControl(value);

    /// <summary>
    /// Updates the clear action before notifying the form of a committed value change.
    /// Derived pickers call this when the value changes, including changes outside a form.
    /// </summary>
    /// <param name="value">
    /// The new value of the picker.
    /// </param>
    protected virtual void NotifyFormValueChanged(object? value)
    {
        ConfigureIsClearButtonVisible();
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Applies a value passed in by the owning form item (<c>IFormItemAware.SetFormValue</c>). The base
    /// method does nothing; a derived picker overrides it to set its value.
    /// </summary>
    /// <param name="value">
    /// The value supplied by the form item.
    /// </param>
    protected virtual void NotifySetFormValue(object? value)
    {
    }

    /// <summary>
    /// Returns the value of the picker for the owning form item (<c>IFormItemAware.GetFormValue</c>). The
    /// base method returns <see langword="null" />; a derived picker overrides it.
    /// </summary>
    /// <returns>
    /// The value of the picker, or <see langword="null" /> when it provides none.
    /// </returns>
    protected virtual object? NotifyGetFormValue()
    {
        return null;
    }

    /// <summary>
    /// Clears the value of the picker at the request of the owning form item
    /// (<c>IFormItemAware.ClearFormValue</c>). The base method does nothing; a derived picker overrides it.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
    }

    /// <summary>
    /// Applies the validation status reported by the owning form item: stores it in
    /// <see cref="FormStatus" />, which feeds <see cref="EffectiveStatus" />, when the status differs.
    /// </summary>
    /// <param name="status">
    /// The validation status reported by the form item.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
        if (FormStatus != status)
        {
            SetCurrentValue(FormStatusProperty, status);
        }
    }

    /// <summary>
    /// Stores the feedback control passed in by the owning form item
    /// (<c>IFormItemFeedbackAware.SetFeedbackControl</c>) in <see cref="FormFeedback" />, when it differs.
    /// </summary>
    /// <param name="value">
    /// The feedback control to show, or <see langword="null" /> to remove it.
    /// </param>
    protected virtual void NotifySetFeedBackControl(FormValidateFeedback? value)
    {
        if (!ReferenceEquals(FormFeedback, value))
        {
            FormFeedback = value;
        }
    }
    #endregion

    private void HandleIsPickerOpenChanged()
    {
        UpdateDeactivationSubscription();
        if (IsPickerOpen)
        {
            EnsurePickerPresenter();
            OnPickerOpening();
        }
        else
        {
            OnPickerClosing();
            IsChoosing = false;
            _isPreviewing = false;
        }
        UpdatePseudoClasses();
        ApplyPopupOpenState();
    }

    private void ApplyPopupOpenState()
    {
        if (PickerPopup is { } popup && popup.IsOpen != IsPickerOpen)
        {
            popup.IsOpen = IsPickerOpen;
        }
    }

    private void HandlePickerPopupClosed(object? sender, EventArgs e)
    {
        if (ReferenceEquals(sender, PickerPopup) && PickerPopup is { IsOpen: false })
        {
            ClosePicker();
        }
    }

    private void EnsurePickerPresenter()
    {
        if (PickerPresenter is not null)
        {
            return;
        }

        var presenter = CreatePickerPresenter();
        // Forward the owner before template bindings can attach the presenter to its own logical tree.
        ForwardTokenOwner(presenter);
        SetAndRaise(PickerPresenterProperty, ref _pickerPresenter, presenter);
    }

    private void ClearOwnedPickerPresenter()
    {
        if (_pickerPresenter is { } presenter)
        {
            OnPickerPresenterReleasing(presenter);
            SetAndRaise(PickerPresenterProperty, ref _pickerPresenter, null);
        }
    }

    private void ClosePickerForLifecycle()
    {
        try
        {
            ++_popupLifecycleCloseDepth;
            PickerPopup?.CloseForLifecycle();
            SetPickerOpenIfChanged(false);
        }
        finally
        {
            --_popupLifecycleCloseDepth;
        }
    }

    private static PlacementMode CoercePickerPlacement(object o, PlacementMode value)
    {
        if (value == PlacementMode.Pointer ||
            value == PlacementMode.Custom ||
            value == PlacementMode.AnchorAndGravity ||
            value == PlacementMode.Center)
        {
            return PlacementMode.BottomEdgeAlignedLeft;
        }

        return value;
    }

    private static bool CoerceIsPickerOpen(AvaloniaObject sender, bool value)
    {
        return !value &&
               sender is InfoPickerInput { IsPopupPinnedOpen: true, _popupLifecycleCloseDepth: 0 }
            ? true
            : value;
    }

    private void UpdateDeactivationSubscription()
    {
        if (IsPickerOpen && this.IsAttachedToVisualTree())
        {
            _deactivationSubscription ??= TopLevelDeactivation.Subscribe(TopLevel.GetTopLevel(this), HandleWindowDeactivated);
        }
        else
        {
            _deactivationSubscription?.Dispose();
            _deactivationSubscription = null;
        }
    }

    private void HandleWindowDeactivated(object? sender, EventArgs e) => ClosePicker();

    private void HandleDecoratedBoxPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property == AddOnDecoratedBox.IsInnerBoxHoverProperty)
        {
            ConfigureIsClearButtonVisible();
        }
    }

    private void HandleClearRequest(object? sender, EventArgs args)
    {
        if (!IsClearButtonVisible || !HasValueToClear())
        {
            return;
        }

        // The clear button hides once the value is gone; keep keyboard focus in the picker, as Ant Design returns it
        // to the input.
        var hadFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is Visual focused &&
                       _clearButton?.IsVisualAncestorOf(focused) == true;
        NotifyClearButtonClicked();
        if (hadFocus)
        {
            InputBox?.Focus(NavigationMethod.Tab);
        }
        if (!HasValueToClear())
        {
            Cleared?.Invoke(this, EventArgs.Empty);
        }
    }

    // Keep caret navigation in the editor until its pending text is settled.
    private void HandleInputKeyDown(KeyEventArgs e)
    {
        if (e.Handled || IsReadOnly || !IsEffectivelyEnabled || !IsPickerInputElement(e.Source))
        {
            return;
        }

        var noModifiers = e.KeyModifiers == KeyModifiers.None;
        switch (e.Key)
        {
            case Key.Enter when noModifiers:
                if (IsPickerOpen)
                {
                    NotifyInputSubmit();
                }
                else
                {
                    SetPickerOpenIfChanged(true);
                }
                e.Handled = true;
                break;
            case Key.Escape when noModifiers && IsPickerOpen:
                CancelEdit();
                e.Handled = true;
                break;
            case Key.Tab:
                e.Handled = NotifyInputTab(e.KeyModifiers.HasFlag(KeyModifiers.Shift));
                break;
            default:
                if (IsPickerOpen && !HasPendingInputText && NotifyNavigationKey(e.Key, e.KeyModifiers))
                {
                    e.Handled = true;
                }
                break;
        }
    }

    /// <summary>
    /// The picker presenter is shown inside the popup's registered ArrowDecoratedBox, whose identity would otherwise
    /// become the presenter's Token owner. The presenter belongs to this picker, so its owner follows the picker's own:
    /// the identity-less presenter parts (time view, buttons frame) read the picker's effective globals, and
    /// <c>Controls[picker]</c> reaches them. The date presenter forwards the same owner to its DateViewer (the picker takes
    /// over that viewer's globals); other registered controls inside the presenter (Button, IconButton) keep their own
    /// identity.
    /// </summary>
    private void ForwardTokenOwner(Control? newPresenter)
    {
        _presenterOwnerBinding?.Dispose();
        _presenterOwnerBinding = newPresenter is null ? null : TokenOwnerForwarding.Forward(this, newPresenter);
    }

    private void UpdateEffectiveStatus()
    {
        var effectiveStatus = InputControlState.ResolveEffectiveStatus(this, Status, FormStatus);
        if (EffectiveStatus != effectiveStatus)
        {
            EffectiveStatus = effectiveStatus;
        }
    }
}
