using System.Reactive.Linq;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The layout of the text area of a <see cref="NumericUpDown" />, in particular where the <c>-</c> and <c>+</c>
/// handles sit.
/// </summary>
public enum NumericUpDownMode
{
    /// <summary>
    /// Left-aligned text. The <c>-</c> and <c>+</c> handles stay hidden until the pointer is over the control and
    /// then slide in, pushing the content aside.
    /// </summary>
    Input,
    /// <summary>
    /// Centered text between the <c>-</c> and <c>+</c> handles, which stay in view and keep their own space. The
    /// layout is used only while <c>ShowButtonSpinner</c> is <see langword="true" />; otherwise the control uses the
    /// <see cref="Input" /> layout.
    /// </summary>
    Spinner
}

/// <summary>
/// The numeric up-down control: a text box in a frame with an optional clear button, add-on segments outside the
/// frame and content slots inside it, with <c>-</c> and <c>+</c> handles while <c>ShowButtonSpinner</c> is
/// <see langword="true" />. Parsing, range checks and validation come from <see cref="AbstractNumericUpDown" />.
/// </summary>
public partial class NumericUpDown : AbstractNumericUpDown,
                                     IInputAffixes,
                                     IMotionAwareControl,
                                     ICompactSpaceAware,
                                     IInputControlStyleVariantAware,
                                     ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ClearIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ClearIconProperty =
        AvaloniaProperty.Register<NumericUpDown, PathIcon?>(nameof(ClearIcon));

    /// <summary>
    /// Identifies the <see cref="ClearIconTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> ClearIconTemplateProperty =
        AvaloniaProperty.Register<NumericUpDown, IIconTemplate?>(nameof(ClearIconTemplate));

    /// <summary>
    /// Identifies the <see cref="LeftAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> LeftAddOnProperty =
        AddOnDecoratedBox.LeftAddOnProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="LeftAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LeftAddOnTemplateProperty =
        AddOnDecoratedBox.LeftAddOnTemplateProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="RightAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> RightAddOnProperty =
        AddOnDecoratedBox.RightAddOnProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="RightAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> RightAddOnTemplateProperty =
        AddOnDecoratedBox.RightAddOnTemplateProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        TextBox.IsClearButtonEnabledProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Identifies the <see cref="IsKeyboardEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsKeyboardEnabledProperty =
        AvaloniaProperty.Register<NumericUpDown, bool>(nameof(IsKeyboardEnabled), true);

    /// <summary>
    /// Identifies the <see cref="Mode" /> property.
    /// </summary>
    public static readonly StyledProperty<NumericUpDownMode> ModeProperty =
        AvaloniaProperty.Register<NumericUpDown, NumericUpDownMode>(nameof(Mode), NumericUpDownMode.Input);

    /// <summary>
    /// Identifies the <see cref="IsCustomFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCustomFontSizeProperty =
        AbstractTextInput.IsCustomFontSizeProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Icon of the clear button. A null value selects <see cref="ClearIconTemplate" />.
    /// </summary>
    public PathIcon? ClearIcon
    {
        get => GetValue(ClearIconProperty);
        set => SetValue(ClearIconProperty, value);
    }

    /// <summary>
    /// Creates an icon for this clear button when <see cref="ClearIcon" /> is null. The default theme reads
    /// <c>AtomUI.NumericUpDown.ClearIconTemplate</c> from the current resource scope. If the template or its
    /// result is null, the button displays the built-in close-circle icon.
    /// </summary>
    public IIconTemplate? ClearIconTemplate
    {
        get => GetValue(ClearIconTemplateProperty);
        set => SetValue(ClearIconTemplateProperty, value);
    }

    /// <summary>
    /// Content of the add-on segment attached before the input frame. It is presented with
    /// <see cref="LeftAddOnTemplate" /> when that is set.
    /// </summary>
    [DependsOn(nameof(LeftAddOnTemplate))]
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
    /// Content of the add-on segment attached after the input frame. It is presented with
    /// <see cref="RightAddOnTemplate" /> when that is set.
    /// </summary>
    [DependsOn(nameof(RightAddOnTemplate))]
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
    /// The data template used to present the inner left content, a prefix inside the frame before the text; in the
    /// <see cref="NumericUpDownMode.Spinner" /> layout it sits between the two handles.
    /// </summary>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }

    /// <summary>
    /// The data template used to present the inner right content, which sits inside the frame after the text and the
    /// clear button.
    /// </summary>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }

    /// <summary>
    /// Size preset of the control. It is passed to the spinner of the template, which sizes the frame from it, and it
    /// selects the font size of the text while <see cref="IsCustomFontSize" /> is <see langword="false" />.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Style variant of the input frame. It is passed to the spinner of the template, which paints the frame in that
    /// variant.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows a clear button inside the frame. It is visible only while the control is not
    /// read-only and its text is not empty; clicking it sets the value to <see langword="null" /> and moves focus
    /// back to the text box.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    /// <summary>
    /// Controls the motion of the template's parts. The value is passed to the spinner and to the clear button. The
    /// theme sets it from the <c>EnableMotion</c> token when no value is set on the control.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Controls whether the Up, Down, PageUp and PageDown keys change the value. With <see langword="false" /> those
    /// keys are marked handled on the control and on its text box; typing is not affected.
    /// </summary>
    public bool IsKeyboardEnabled
    {
        get => GetValue(IsKeyboardEnabledProperty);
        set => SetValue(IsKeyboardEnabledProperty, value);
    }

    /// <summary>
    /// Layout of the text area; <see cref="NumericUpDownMode.Input" /> when not set. The Spinner layout is used only
    /// while <c>ShowButtonSpinner</c> is <see langword="true" />.
    /// </summary>
    public NumericUpDownMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> keeps the font size set on the control or inherited by it, so that the size presets no
    /// longer change the text size.
    /// </summary>
    public bool IsCustomFontSize
    {
        get => GetValue(IsCustomFontSizeProperty);
        set => SetValue(IsCustomFontSizeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double?> SpinnerHandleWidthProperty =
        ButtonSpinner.SpinnerHandleWidthProperty.AddOwner<NumericUpDown>();

    internal static readonly DirectProperty<NumericUpDown, bool> IsEffectiveShowClearButtonProperty =
        AvaloniaProperty.RegisterDirect<NumericUpDown, bool>(nameof(IsEffectiveShowClearButton),
            o => o.IsEffectiveShowClearButton);

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<NumericUpDown>();

    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<NumericUpDown>();

    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<NumericUpDown>();

    /// <summary>
    /// Width of the spinner handle, in device-independent pixels. The theme takes it from the <c>HandleWidth</c> token
    /// of the control and passes it to the decorated input frames of the template, which reserve this width for the
    /// spinner handle next to the content.
    /// </summary>
    internal double? SpinnerHandleWidth
    {
        get => GetValue(SpinnerHandleWidthProperty);
        set => SetValue(SpinnerHandleWidthProperty, value);
    }

    private bool _isEffectiveShowClearButton;

    internal bool IsEffectiveShowClearButton
    {
        get => _isEffectiveShowClearButton;
        private set => SetAndRaise(IsEffectiveShowClearButtonProperty, ref _isEffectiveShowClearButton, value);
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

    #endregion

    private Avalonia.Controls.Button? _clearButton;
    private ButtonSpinner? _buttonSpinner;

    static NumericUpDown()
    {
        // Intercept spin keys before the nested ButtonSpinner processes the bubbling event.
        KeyDownEvent.AddClassHandler<NumericUpDown>(static (control, e) =>
        {
            if (!control.IsKeyboardEnabled && e.Key is Key.Up or Key.Down or Key.PageUp or Key.PageDown &&
                (e.Source == control.InputPart || e.Source == control || e.Source == control._clearButton))
            {
                e.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
    }

    /// <summary>
    /// Uses native editing for regular numbers. Fixed precision still reports conversion errors.
    /// </summary>
    protected override bool ReportsTextConversionErrors => false;

    /// <summary>
    /// Reconnects the clear button and restores the tab order inside the editor. Overrides must call the base method.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_clearButton is not null)
        {
            _clearButton.Click -= HandleClearButtonClicked;
        }

        base.OnApplyTemplate(e);
        _buttonSpinner = e.NameScope.Find<ButtonSpinner>("PART_Spinner");
        _clearButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_ClearButton");
        if (_clearButton is not null)
        {
            _clearButton.Click += HandleClearButtonClicked;
        }

        // Avalonia installs a local TabIndex binding after the template is built. Completing its replacement
        // restores the template order (input, clear) while the local group retains the host's own TabIndex.
        InputPart?.Bind(KeyboardNavigation.TabIndexProperty, Observable.Empty<int>());
    }

    /// <summary>
    /// Clears both the value and any uncommitted text before focus returns to the editor.
    /// </summary>
    protected virtual void NotifyClearButtonClicked() => ClearInput();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsReadOnlyProperty || change.Property == TextProperty ||
            change.Property == IsClearButtonEnabledProperty)
        {
            IsEffectiveShowClearButton = IsClearButtonEnabled && !IsReadOnly && !string.IsNullOrEmpty(Text);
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
        if (!IsUsedInCompactSpace || StyleVariant != InputControlStyleVariant.Outlined)
        {
            return 0;
        }
        return _buttonSpinner?.DecoratedBox?.InnerBoxBorderThickness.Left ?? 0;
    }

    #endregion

    private void HandleClearButtonClicked(object? sender, RoutedEventArgs args)
    {
        if (!IsEffectivelyEnabled || !IsEffectiveShowClearButton)
        {
            return;
        }

        var focusReturnMethod = (_clearButton as InputClearIconButton)?.GetFocusReturnMethod();
        NotifyClearButtonClicked();
        if (focusReturnMethod is { } navigationMethod)
        {
            InputPart?.Focus(navigationMethod);
        }
    }
}
