using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Edge of a <see cref="ButtonSpinner" /> where the spinner handle is placed.
/// </summary>
public enum ButtonSpinnerLocation
{
    /// <summary>
    /// The spinner handle is placed at the left edge of the control.
    /// </summary>
    Left,
    /// <summary>
    /// The spinner handle is placed at the right edge of the control. This is the default.
    /// </summary>
    Right
}

/// <summary>
/// An input frame with a handle of increase and decrease buttons at its left or right edge.
/// The control holds no value itself: it only raises <see cref="Spinner.SpinEvent" />, and a handler of
/// that event changes the value.
/// </summary>
[PseudoClasses(ButtonSpinnerPseudoClass.Left, ButtonSpinnerPseudoClass.Right)]
public partial class ButtonSpinner : Spinner,
                                     IInputAffixes,
                                     IMotionAwareControl,
                                     ICompactSpaceAware,
                                     ICustomizableSizeTypeAware,
                                     IInputControlStatusAware,
                                     IInputControlStyleVariantAware
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="IsSpinEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsSpinEnabledProperty =
        AvaloniaProperty.Register<ButtonSpinner, bool>(nameof(IsSpinEnabled), true);
    
    /// <summary>
    /// Identifies the <see cref="IsButtonSpinnerVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsButtonSpinnerVisibleProperty =
        AvaloniaProperty.Register<ButtonSpinner, bool>(nameof(IsButtonSpinnerVisible), true);
    
    /// <summary>
    /// Identifies the <see cref="ButtonSpinnerLocation" /> property.
    /// </summary>
    public static readonly StyledProperty<ButtonSpinnerLocation> ButtonSpinnerLocationProperty =
        AvaloniaProperty.Register<ButtonSpinner, ButtonSpinnerLocation>(nameof(ButtonSpinnerLocation), ButtonSpinnerLocation.Right);

    /// <summary>
    /// Identifies the <see cref="LeftAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> LeftAddOnProperty =
        AddOnDecoratedBox.LeftAddOnProperty.AddOwner<ButtonSpinner>();
    
    /// <summary>
    /// Identifies the <see cref="LeftAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LeftAddOnTemplateProperty =
        AddOnDecoratedBox.LeftAddOnTemplateProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="RightAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> RightAddOnProperty =
        AddOnDecoratedBox.RightAddOnProperty.AddOwner<ButtonSpinner>();
    
    /// <summary>
    /// Identifies the <see cref="RightAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> RightAddOnTemplateProperty =
        AddOnDecoratedBox.RightAddOnTemplateProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="InnerLeftContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<ButtonSpinner>();
    
    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AddOnDecoratedBox.InnerRightContentProperty.AddOwner<ButtonSpinner>();
    
    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<ButtonSpinner>();
    
    /// <summary>
    /// Identifies the <see cref="IsButtonSpinnerFloatable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsButtonSpinnerFloatableProperty =
        AvaloniaProperty.Register<ButtonSpinner, bool>(nameof(IsButtonSpinnerFloatable));
    
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty = 
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ButtonSpinner>();

    /// <summary>
    /// Identifies the <see cref="SpinnerHandleWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> SpinnerHandleWidthProperty =
        AvaloniaProperty.Register<ButtonSpinner, double?>(nameof(SpinnerHandleWidth),
            validate: static width => width is null || (double.IsFinite(width.Value) && width.Value >= 0));

    /// <summary>
    /// Identifies the <see cref="IncreaseAutomationName" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> IncreaseAutomationNameProperty =
        AvaloniaProperty.Register<ButtonSpinner, string?>(nameof(IncreaseAutomationName));

    /// <summary>
    /// Identifies the <see cref="DecreaseAutomationName" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> DecreaseAutomationNameProperty =
        AvaloniaProperty.Register<ButtonSpinner, string?>(nameof(DecreaseAutomationName));

    /// <summary>
    /// Gets or sets whether the increase and decrease buttons, the Up and Down keys and the mouse wheel raise
    /// <see cref="Spinner.SpinEvent" />. When <see langword="false" />, both buttons are disabled whatever the
    /// valid spin direction allows.
    /// </summary>
    public bool IsSpinEnabled
    {
        get => GetValue(IsSpinEnabledProperty);
        set => SetValue(IsSpinEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the spinner handle is shown.
    /// When <see langword="false" />, the buttons and the divider next to them are transparent and the content
    /// area reserves no room for them. Spinning by keyboard and mouse wheel does not depend on this property.
    /// </summary>
    public bool IsButtonSpinnerVisible
    {
        get => GetValue(IsButtonSpinnerVisibleProperty);
        set => SetValue(IsButtonSpinnerVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets the edge of the input frame that holds the spinner handle. The right edge is the default.
    /// Changing the value also switches the <c>left</c> and <c>right</c> pseudo-classes of the control.
    /// </summary>
    public ButtonSpinnerLocation ButtonSpinnerLocation
    {
        get => GetValue(ButtonSpinnerLocationProperty);
        set => SetValue(ButtonSpinnerLocationProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the content of the add-on box attached to the left of the input frame. The box is absent
    /// while this value and <see cref="LeftAddOnTemplate" /> are both <see langword="null" />.
    /// A matching template receives the original value. Otherwise a <see cref="PathIcon" /> is displayed
    /// directly and an <see cref="IIconTemplate" /> creates a separate icon for each slot. Each unspecified
    /// dimension follows <see cref="SizeType" />. The property keeps the original icon or template.
    /// </summary>
    [DependsOn(nameof(LeftAddOnTemplate))]
    public object? LeftAddOn
    {
        get => GetValue(LeftAddOnProperty);
        set => SetValue(LeftAddOnProperty, value);
    }

    /// <summary>
    /// Gets or sets the template for <see cref="LeftAddOn" />, including a directly supplied icon.
    /// </summary>
    public IDataTemplate? LeftAddOnTemplate
    {
        get => GetValue(LeftAddOnTemplateProperty);
        set => SetValue(LeftAddOnTemplateProperty, value);
    }
        
    /// <summary>
    /// Gets or sets the content of the add-on box attached to the right of the input frame. The box is absent
    /// while this value and <see cref="RightAddOnTemplate" /> are both <see langword="null" />.
    /// Icons and icon templates follow the same rules as <see cref="LeftAddOn" />.
    /// </summary>
    [DependsOn(nameof(RightAddOnTemplate))]
    public object? RightAddOn
    {
        get => GetValue(RightAddOnProperty);
        set => SetValue(RightAddOnProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the template for <see cref="RightAddOn" />, including a directly supplied icon.
    /// </summary>
    public IDataTemplate? RightAddOnTemplate
    {
        get => GetValue(RightAddOnTemplateProperty);
        set => SetValue(RightAddOnTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown inside the input frame, to the left of the main content. The slot is hidden
    /// while this value and <see cref="InnerLeftContentTemplate" /> are both <see langword="null" />.
    /// Icons and icon templates follow the same rules as <see cref="LeftAddOn" />.
    /// </summary>
    [DependsOn(nameof(InnerLeftContentTemplate))]
    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the template for <see cref="InnerLeftContent" />, including a directly supplied icon.
    /// </summary>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the content shown inside the input frame, to the right of the main content. The slot is hidden
    /// while this value and <see cref="InnerRightContentTemplate" /> are both <see langword="null" />.
    /// Icons and icon templates follow the same rules as <see cref="LeftAddOn" />.
    /// </summary>
    [DependsOn(nameof(InnerRightContentTemplate))]
    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the template for <see cref="InnerRightContent" />, including a directly supplied icon.
    /// </summary>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the preset size of the control; <c>Middle</c> is the default. It selects the corner radius of
    /// the frame and the handle and the size of the icons assigned to the add-on and inner content properties.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the frame style of the control; <c>Outlined</c> is the default.
    /// The input frame and the spinner handle both follow it.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// Gets or sets the validation state painted by the input frame; <c>Default</c> is the default value.
    /// Any other value recolors the frame with the colors of that state.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the spinner handle stays out of sight until the pointer is over the control;
    /// the default is <see langword="false" />. The handle then slides in on hover and the content shifts aside
    /// for it. A disabled control keeps the handle in view. The property has no visible effect while
    /// <see cref="IsButtonSpinnerVisible" /> is <see langword="false" />.
    /// </summary>
    public bool IsButtonSpinnerFloatable
    {
        get => GetValue(IsButtonSpinnerFloatableProperty);
        set => SetValue(IsButtonSpinnerFloatableProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the input frame and the spinner handle play their transitions, such as the frame
    /// colors and the fading of the handle. When the value is not set on the control, the theme supplies the
    /// <c>EnableMotion</c> token of the owning control.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the requested handle width in DIPs. A finite non-negative value requests a fixed width.
    /// The default, null, measures the buttons with the theme's <c>HandleWidth</c> as a minimum.
    /// The frame reserves the resulting width in addition to the content padding for a fixed handle.
    /// </summary>
    public double? SpinnerHandleWidth
    {
        get => GetValue(SpinnerHandleWidthProperty);
        set => SetValue(SpinnerHandleWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the accessible name of the increase button. A null, empty or whitespace value
    /// uses the current language's default name. A style on the button can override the name.
    /// </summary>
    public string? IncreaseAutomationName
    {
        get => GetValue(IncreaseAutomationNameProperty);
        set => SetValue(IncreaseAutomationNameProperty, value);
    }

    /// <summary>
    /// Gets or sets the accessible name of the decrease button. A null, empty or whitespace value
    /// uses the current language's default name. A style on the button can override the name.
    /// </summary>
    public string? DecreaseAutomationName
    {
        get => GetValue(DecreaseAutomationNameProperty);
        set => SetValue(DecreaseAutomationNameProperty, value);
    }

    #endregion

    #region 内部属性定义
    internal static readonly StyledProperty<double> AutoHandleWidthProperty =
        AvaloniaProperty.Register<ButtonSpinner, double>(nameof(AutoHandleWidth));

    internal static readonly StyledProperty<string?> DefaultIncreaseNameProperty =
        AvaloniaProperty.Register<ButtonSpinner, string?>(nameof(DefaultIncreaseName));

    internal static readonly StyledProperty<string?> DefaultDecreaseNameProperty =
        AvaloniaProperty.Register<ButtonSpinner, string?>(nameof(DefaultDecreaseName));

    // The four slots share one icon size resolved against the owner of this spinner.
    internal static readonly StyledProperty<double> AddOnIconSizeProperty =
        AvaloniaProperty.Register<ButtonSpinner, double>(nameof(AddOnIconSize), double.NaN);

    internal static readonly StyledProperty<IBrush?> HandleBgProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandleBg));

    internal static readonly StyledProperty<IBrush?> FilledHandleBgProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(FilledHandleBg));

    internal static readonly StyledProperty<IBrush?> HandleBorderColorProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandleBorderColor));

    internal static readonly StyledProperty<IBrush?> HandleHoverColorProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandleHoverColor));

    internal static readonly StyledProperty<IBrush?> HandleHoverBgProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandleHoverBg));

    internal static readonly StyledProperty<IBrush?> HandleIconColorProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandleIconColor));

    internal static readonly StyledProperty<IBrush?> HandleActiveBgProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandleActiveBg));

    internal static readonly StyledProperty<double> HandleIconSizeProperty =
        AvaloniaProperty.Register<ButtonSpinner, double>(nameof(HandleIconSize));

    internal static readonly StyledProperty<IBrush?> HandlePressedColorProperty =
        AvaloniaProperty.Register<ButtonSpinner, IBrush?>(nameof(HandlePressedColor));

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<ButtonSpinner>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<ButtonSpinner>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<ButtonSpinner>();

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<ButtonSpinner>();

    internal double AutoHandleWidth
    {
        get => GetValue(AutoHandleWidthProperty);
        set => SetValue(AutoHandleWidthProperty, value);
    }

    internal string? DefaultIncreaseName
    {
        get => GetValue(DefaultIncreaseNameProperty);
        set => SetValue(DefaultIncreaseNameProperty, value);
    }

    internal string? DefaultDecreaseName
    {
        get => GetValue(DefaultDecreaseNameProperty);
        set => SetValue(DefaultDecreaseNameProperty, value);
    }

    internal double AddOnIconSize
    {
        get => GetValue(AddOnIconSizeProperty);
        set => SetValue(AddOnIconSizeProperty, value);
    }

    internal IBrush? HandleBg
    {
        get => GetValue(HandleBgProperty);
        set => SetValue(HandleBgProperty, value);
    }

    internal IBrush? FilledHandleBg
    {
        get => GetValue(FilledHandleBgProperty);
        set => SetValue(FilledHandleBgProperty, value);
    }

    internal IBrush? HandleBorderColor
    {
        get => GetValue(HandleBorderColorProperty);
        set => SetValue(HandleBorderColorProperty, value);
    }

    internal IBrush? HandleHoverColor
    {
        get => GetValue(HandleHoverColorProperty);
        set => SetValue(HandleHoverColorProperty, value);
    }

    internal IBrush? HandleHoverBg
    {
        get => GetValue(HandleHoverBgProperty);
        set => SetValue(HandleHoverBgProperty, value);
    }

    internal IBrush? HandleIconColor
    {
        get => GetValue(HandleIconColorProperty);
        set => SetValue(HandleIconColorProperty, value);
    }

    internal IBrush? HandleActiveBg
    {
        get => GetValue(HandleActiveBgProperty);
        set => SetValue(HandleActiveBgProperty, value);
    }

    internal double HandleIconSize
    {
        get => GetValue(HandleIconSizeProperty);
        set => SetValue(HandleIconSizeProperty, value);
    }

    internal IBrush? HandlePressedColor
    {
        get => GetValue(HandlePressedColorProperty);
        set => SetValue(HandlePressedColorProperty, value);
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
        set => SetValue(FormStatusProperty, value);
    }

    #endregion
    
    internal ButtonSpinnerDecoratedBox? DecoratedBox { get; private set; }

    private ButtonSpinnerHandle? _spinnerHandle;
    private IconButton? _decreaseButton;
    private IconButton? _increaseButton;

    static ButtonSpinner()
    {
        Avalonia.Controls.Button.ClickEvent.AddClassHandler<ButtonSpinner>(
            static (spinner, e) => spinner.HandleButtonClick(e));
    }

    /// <summary>
    /// Creates a spinner with the location pseudo-classes set for its initial handle position.
    /// </summary>
    public ButtonSpinner()
    {
        UpdatePseudoClasses();
    }
    
    /// <summary>
    /// Arranges the template and returns the arranged size enlarged on every side by the border thickness of the
    /// decorated box. An override must call the base member to keep the frame border in the returned size.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var borderThickness = DecoratedBox?.BorderThickness ?? default;
        return base.ArrangeOverride(finalSize).Inflate(borderThickness);
    }

    /// <summary>
    /// Updates the handle location pseudo-classes and notifies changes to the spin setting.
    /// An override must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ButtonSpinnerLocationProperty)
        {
            UpdatePseudoClasses();
        }
        else if (change.Property == IsSpinEnabledProperty)
        {
            OnIsSpinEnabledChanged(change.GetOldValue<bool>(), change.GetNewValue<bool>());
        }
    }

    /// <summary>
    /// Finds the decorated box and the increase and decrease buttons, then enables the buttons for the current
    /// spin state. The buttons come from the template parts <c>PART_IncreaseButton</c>
    /// and <c>PART_DecreaseButton</c> or, when the template has none, from the handle inside the decorated box,
    /// which reports its buttons once they are created. An override must call the base member.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_spinnerHandle is not null)
        {
            _spinnerHandle.TemplateApplied -= HandleTemplateApplied;
        }

        base.OnApplyTemplate(e);
        DecoratedBox = e.NameScope.Find<ButtonSpinnerDecoratedBox>("PART_DecoratedBox");
        _increaseButton = e.NameScope.Find<IconButton>("PART_IncreaseButton");
        _decreaseButton = e.NameScope.Find<IconButton>("PART_DecreaseButton");
        _spinnerHandle = _increaseButton is null && _decreaseButton is null
            ? DecoratedBox?.SpinnerContent
            : null;
        if (_spinnerHandle is not null)
        {
            _spinnerHandle.TemplateApplied += HandleTemplateApplied;
        }
        UpdateButtons();
    }

    /// <summary>
    /// Stops a release inside a disabled step button from activating an enclosing control.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (IsButtonSpinnerVisible && (IsDisabledButtonHit(IncreaseButton, e) || IsDisabledButtonHit(DecreaseButton, e)))
        {
            e.Handled = true;
        }
    }

    /// <summary>
    /// Steps only with focus inside the control. A blocked direction leaves the wheel to the containing scroll viewer.
    /// </summary>
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (!e.Handled && IsKeyboardFocusWithin && e.Delta.Y != 0)
        {
            var direction = e.Delta.Y < 0 ? SpinDirection.Decrease : SpinDirection.Increase;
            if (CanSpin(direction))
            {
                OnSpin(new SpinEventArgs(SpinEvent, direction, true));
                e.Handled = true;
            }
        }
    }

    /// <summary>
    /// Consumes Up and Down for available steps and Enter when a step button has focus.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
        {
            return;
        }

        if (e.Key is Key.Up or Key.Down)
        {
            var direction = e.Key == Key.Up ? SpinDirection.Increase : SpinDirection.Decrease;
            if (CanSpin(direction))
            {
                OnSpin(new SpinEventArgs(SpinEvent, direction));
                e.Handled = true;
            }
        }
        else if (e.Key == Key.Enter && (IncreaseButton?.IsFocused == true || DecreaseButton?.IsFocused == true))
        {
            e.Handled = true;
        }
    }

    /// <summary>
    /// Called when <see cref="Spinner.ValidSpinDirection" /> changes; enables or disables the increase and decrease
    /// buttons for that value and the current <see cref="IsSpinEnabled" />.
    /// </summary>
    protected override void OnValidSpinDirectionChanged(ValidSpinDirections oldValue, ValidSpinDirections newValue)
    {
        UpdateButtons();
    }
    
    /// <summary>
    /// Called when <see cref="IsSpinEnabled" /> changes; enables or disables the increase and decrease buttons
    /// for the new value and the valid spin direction. An override must call the base member to keep the buttons
    /// in sync.
    /// </summary>
    protected virtual void OnIsSpinEnabledChanged(bool oldValue, bool newValue)
    {
        UpdateButtons();
    }
    
    /// <summary>
    /// Returns the thickness of the border that a compact <c>Space</c> layout gets from this control. The result
    /// is 0 unless the control is used in compact space and its style variant is <c>Outlined</c>; otherwise it is
    /// the frame border thickness, which is the same on all sides. An override that does not compute its own value
    /// must call the base member.
    /// </summary>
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
    
        // The frame border is as thick on every side, so the left value stands for all of them.
        return DecoratedBox.InnerBoxBorderThickness.Left;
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

    double ICompactSpaceAware.GetBorderThickness() => GetBorderThicknessForCompactSpace();
    #endregion

    private IconButton? IncreaseButton => _increaseButton ?? _spinnerHandle?.IncreaseButton;
    private IconButton? DecreaseButton => _decreaseButton ?? _spinnerHandle?.DecreaseButton;

    private void HandleTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        UpdateButtons();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(ButtonSpinnerPseudoClass.Left, ButtonSpinnerLocation == ButtonSpinnerLocation.Left);
        PseudoClasses.Set(ButtonSpinnerPseudoClass.Right, ButtonSpinnerLocation == ButtonSpinnerLocation.Right);
    }

    private bool CanSpin(SpinDirection direction)
    {
        var required = direction == SpinDirection.Increase ? ValidSpinDirections.Increase : ValidSpinDirections.Decrease;
        return IsSpinEnabled && (ValidSpinDirection & required) != 0;
    }

    private void UpdateButtons()
    {
        // Direction flags apply both to direct parts and to parts of the nested handle. A selector on the
        // spinner cannot address buttons across that second template boundary.
        IncreaseButton?.SetCurrentValue(IsEnabledProperty, CanSpin(SpinDirection.Increase));
        DecreaseButton?.SetCurrentValue(IsEnabledProperty, CanSpin(SpinDirection.Decrease));
    }

    private static bool IsDisabledButtonHit(IconButton? button, PointerReleasedEventArgs e)
    {
        return button is { IsEffectivelyEnabled: false, IsEffectivelyVisible: true } &&
               new Rect(button.Bounds.Size).Contains(e.GetPosition(button));
    }

    private void HandleButtonClick(RoutedEventArgs e)
    {
        if (!IsButtonSpinnerVisible || e.Source is not IconButton { IsEffectivelyEnabled: true } button ||
            (button != IncreaseButton && button != DecreaseButton))
        {
            return;
        }

        var direction = button == IncreaseButton ? SpinDirection.Increase : SpinDirection.Decrease;
        if (CanSpin(direction))
        {
            OnSpin(new SpinEventArgs(SpinEvent, direction));
        }
    }
}
