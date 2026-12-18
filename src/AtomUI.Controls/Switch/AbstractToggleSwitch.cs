using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls.Primitives;
using AtomUI.Data;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Metadata;
using Avalonia.Rendering;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// A switch with optional on and off labels. Only a checked value of <see langword="true" /> selects the on
/// appearance. Clearing the form preserves a null value and presents the off appearance.
/// </summary>
/// <remarks>
/// The template lays out the track, the content panel and the knob. The switch supplies their animation targets
/// from the final size and the larger of the two labels determines the natural width.
/// </remarks>
[TemplatePart("PART_MainContainer", typeof(ToggleSwitchContentPanel))]
[TemplatePart("PART_SwitchKnob", typeof(SwitchKnob))]
[TemplatePart("PART_Track", typeof(Control))]
public abstract class AbstractToggleSwitch : ToggleButton,
                                             IFocusOutlineShapeProvider,
                                             ICustomizableSizeTypeAware,
                                             ICustomHitTest,
                                             IInteractionEffectAwareControl,
                                             IFormItemAware,
                                             ITransitionInitializationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="GrooveBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> GrooveBackgroundProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, IBrush?>(
            nameof(GrooveBackground));

    /// <summary>
    /// Identifies the <see cref="GrooveBorderBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> GrooveBorderBrushProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, IBrush?>(nameof(GrooveBorderBrush));

    /// <summary>
    /// Identifies the <see cref="GrooveBorderThickness" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GrooveBorderThicknessProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(GrooveBorderThickness));

    /// <summary>
    /// Identifies the <see cref="OnContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> OnContentProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, object?>(nameof(OnContent));

    /// <summary>
    /// Identifies the <see cref="OnContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OnContentTemplateProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, IDataTemplate?>(nameof(OnContentTemplate));

    /// <summary>
    /// Identifies the <see cref="OffContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> OffContentProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, object?>(nameof(OffContent));

    /// <summary>
    /// Identifies the <see cref="OffContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> OffContentTemplateProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, IDataTemplate?>(nameof(OffContentTemplate));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractToggleSwitch>();

    /// <summary>
    /// Identifies the <see cref="IsLoading" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, bool>(nameof(IsLoading));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractToggleSwitch>();

    /// <summary>
    /// Identifies the <see cref="IsVisualFeedbackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractToggleSwitch>();

    /// <summary>
    /// Identifies the <see cref="TrackHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> TrackHeightProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(TrackHeight));

    /// <summary>
    /// Identifies the <see cref="TrackMinWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> TrackMinWidthProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(TrackMinWidth));

    /// <summary>
    /// Identifies the <see cref="TrackPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<double> TrackPaddingProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(TrackPadding));

    /// <summary>
    /// Identifies the <see cref="KnobSize" /> property.
    /// </summary>
    public static readonly StyledProperty<Size> KnobSizeProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, Size>(nameof(KnobSize));

    /// <summary>
    /// Identifies the <see cref="TrackCornerRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<CornerRadius?> TrackCornerRadiusProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, CornerRadius?>(nameof(TrackCornerRadius));

    /// <summary>
    /// Identifies the <see cref="HandleCornerRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<CornerRadius?> HandleCornerRadiusProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, CornerRadius?>(nameof(HandleCornerRadius));

    /// <summary>
    /// Identifies the <see cref="KnobRenderTransform" /> property.
    /// </summary>
    public static readonly StyledProperty<ITransform?> KnobRenderTransformProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, ITransform?>(nameof(KnobRenderTransform));

    /// <summary>
    /// Identifies the <see cref="KnobWidthExtension" /> property.
    /// </summary>
    public static readonly StyledProperty<double> KnobWidthExtensionProperty =
        SwitchKnob.KnobWidthExtensionProperty.AddOwner<AbstractToggleSwitch>();

    /// <summary>
    /// Identifies the <see cref="OnContentOffset" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractToggleSwitch, Point> OnContentOffsetProperty =
        AvaloniaProperty.RegisterDirect<AbstractToggleSwitch, Point>(nameof(OnContentOffset), control => control.OnContentOffset);

    /// <summary>
    /// Identifies the <see cref="OffContentOffset" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractToggleSwitch, Point> OffContentOffsetProperty =
        AvaloniaProperty.RegisterDirect<AbstractToggleSwitch, Point>(nameof(OffContentOffset), control => control.OffContentOffset);

    /// <summary>
    /// Gets or sets the brush that fills the groove of the switch.
    /// </summary>
    /// <remarks>
    /// The theme sets it from the state of the switch, for example <c>TrackBg</c> while it is unchecked and
    /// <c>TrackCheckedBg</c> while it is checked, and animates a change while motion is enabled.
    /// </remarks>
    public IBrush? GrooveBackground
    {
        get => GetValue(GrooveBackgroundProperty);
        set => SetValue(GrooveBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush of the groove's outline.
    /// </summary>
    /// <remarks>
    /// The outline lies inside the groove. Nothing is drawn while this value is <see langword="null" /> or
    /// <see cref="GrooveBorderThickness" /> is <c>0</c> or less. The theme sets the value from the
    /// <c>TrackBorderColor</c> token, or from <c>TrackCheckedBorderColor</c> while the switch is checked.
    /// </remarks>
    public IBrush? GrooveBorderBrush
    {
        get => GetValue(GrooveBorderBrushProperty);
        set => SetValue(GrooveBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the groove's outline in device-independent pixels.
    /// </summary>
    /// <remarks>
    /// The outline lies inside the groove, so it changes neither the layout nor the knob position.
    /// Nothing is drawn while the value is <c>0</c> or less or <see cref="GrooveBorderBrush" /> is
    /// <see langword="null" />. The theme sets the value from the <c>TrackBorderThickness</c> token.
    /// </remarks>
    public double GrooveBorderThickness
    {
        get => GetValue(GrooveBorderThicknessProperty);
        set => SetValue(GrooveBorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown inside the groove while the switch is checked.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     The default is <see langword="null" />, which shows nothing. The wider of <see cref="OnContent" /> and
    ///     <see cref="OffContent" />, plus the inner margins, sets the width of the switch.
    ///     </para>
    ///     <para>
    ///     Unless locally overridden, a <c>PathIcon</c> follows the icon size of the <see cref="SizeType" /> and the
    ///     <see cref="TemplatedControl.Foreground" /> of the switch.
    ///     </para>
    /// </remarks>
    [DependsOn(nameof(OnContentTemplate))]
    public object? OnContent
    {
        get => GetValue(OnContentProperty);
        set => SetValue(OnContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the <see cref="OnContent" />; <see langword="null" />, the default,
    /// leaves the content presenter to present the content in its default form.
    /// </summary>
    public IDataTemplate? OnContentTemplate
    {
        get => GetValue(OnContentTemplateProperty);
        set => SetValue(OnContentTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown inside the groove while the switch is unchecked.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     The default is <see langword="null" />, which shows nothing. The wider of <see cref="OnContent" /> and
    ///     <see cref="OffContent" />, plus the inner margins, sets the width of the switch.
    ///     </para>
    ///     <para>
    ///     Unless locally overridden, a <c>PathIcon</c> follows the icon size of the <see cref="SizeType" /> and the
    ///     <see cref="TemplatedControl.Foreground" /> of the switch.
    ///     </para>
    /// </remarks>
    [DependsOn(nameof(OffContentTemplate))]
    public object? OffContent
    {
        get => GetValue(OffContentProperty);
        set => SetValue(OffContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the <see cref="OffContent" />; <see langword="null" />, the default,
    /// leaves the content presenter to present the content in its default form.
    /// </summary>
    public IDataTemplate? OffContentTemplate
    {
        get => GetValue(OffContentTemplateProperty);
        set => SetValue(OffContentTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the size of the switch. The default is <see cref="CustomizableSizeType.Middle" />.
    /// </summary>
    /// <remarks>
    /// The theme takes the knob size, track height, minimum track width, font size and icon size from the size:
    /// <c>Small</c> uses the small tokens and every other value the regular ones. The inner content margins
    /// follow the same split.
    /// </remarks>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the switch is loading.
    /// </summary>
    /// <remarks>
    /// While loading, an arc rotates on the knob, the switch rejects user activation and the theme dims it.
    /// The loading arc stays active even when UI transitions are disabled via <see cref="IsMotionEnabled" />, and
    /// suspends automatically when hidden or when the application enters the background.
    /// </remarks>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>
    /// Gets or sets whether state changes animate.
    /// </summary>
    /// <remarks>
    /// While <see langword="true" />, the theme animates the knob position, the content slide, the groove
    /// background and the opacity, and the click wave is allowed to play.
    /// The theme sets the value from the <c>EnableMotion</c> token.
    /// </remarks>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether user activation can play the current design language’s interaction feedback.
    /// </summary>
    /// <remarks>
    /// Feedback plays only while <see cref="IsMotionEnabled" /> is also <see langword="true" />.
    /// The theme sets the value from the <c>EnableInteractionEffect</c> token.
    /// Only extra visual effects are affected. Hover and focus cues remain available.
    /// </remarks>
    public bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the height of the groove in device-independent pixels; it is also the height of the switch.
    /// </summary>
    /// <remarks>
    /// The theme sets the value from the track height token of the <see cref="SizeType" />.
    /// </remarks>
    public double TrackHeight
    {
        get => GetValue(TrackHeightProperty);
        set => SetValue(TrackHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the smallest width of the groove in device-independent pixels.
    /// </summary>
    /// <remarks>
    /// The width of the switch is the wider content plus the inner margins, but never less than this value; without
    /// content it is this value. An explicit width or a layout constraint can override the natural width.
    /// The theme sets the value from the minimum track width token of the <see cref="SizeType" />.
    /// </remarks>
    public double TrackMinWidth
    {
        get => GetValue(TrackMinWidthProperty);
        set => SetValue(TrackMinWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the inset of the knob from the groove edge that it rests on, in device-independent pixels.
    /// </summary>
    /// <remarks>
    /// The knob rests on the left edge while the switch is unchecked and on the right edge while it is checked;
    /// the knob is centered vertically. A negative inset allows it to extend beyond the ends of the groove.
    /// The theme sets the value from the <c>TrackPadding</c> token.
    /// </remarks>
    public double TrackPadding
    {
        get => GetValue(TrackPaddingProperty);
        set => SetValue(TrackPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the size of the knob in device-independent pixels.
    /// </summary>
    /// <remarks>
    /// The theme sets the value from the handle size token of the <see cref="SizeType" />. While the switch is
    /// pressed, the knob can be drawn wider than this size; the layout does not change.
    /// </remarks>
    public Size KnobSize
    {
        get => GetValue(KnobSizeProperty);
        set => SetValue(KnobSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of the switch track, or <see langword="null" /> to draw a full capsule pill.
    /// </summary>
    public CornerRadius? TrackCornerRadius
    {
        get => GetValue(TrackCornerRadiusProperty);
        set => SetValue(TrackCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of the switch handle, or <see langword="null" /> to draw a circle or capsule pill.
    /// </summary>
    public CornerRadius? HandleCornerRadius
    {
        get => GetValue(HandleCornerRadiusProperty);
        set => SetValue(HandleCornerRadiusProperty, value);
    }

    /// <summary>
    /// The knob translation for use by the template. The switch computes this from the final bounds,
    /// the inset and the pressed width.
    /// </summary>
    public ITransform? KnobRenderTransform
    {
        get => GetValue(KnobRenderTransformProperty);
        private set => SetValue(KnobRenderTransformProperty, value);
    }

    /// <summary>
    /// The extra painted width of a pressed knob, in DIPs. The knob keeps its resting layout size.
    /// </summary>
    public double KnobWidthExtension
    {
        get => GetValue(KnobWidthExtensionProperty);
        private set => SetValue(KnobWidthExtensionProperty, value);
    }

    /// <summary>
    /// Translation of the on label inside the clipped content panel, in DIPs, including intermediate animation frames.
    /// </summary>
    public Point OnContentOffset => _onContentOffset;

    /// <summary>
    /// Translation of the off label inside the clipped content panel, in DIPs, including intermediate animation frames.
    /// </summary>
    public Point OffContentOffset => _offContentOffset;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Point> AnimatedOnContentOffsetProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, Point>(nameof(AnimatedOnContentOffset));

    internal static readonly StyledProperty<Point> AnimatedOffContentOffsetProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, Point>(nameof(AnimatedOffContentOffset));

    internal static readonly StyledProperty<double> InnerMinMarginProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(InnerMinMargin));

    internal static readonly StyledProperty<double> InnerMaxMarginProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(InnerMaxMargin));

    internal static readonly StyledProperty<bool> EnableHandlePressStretchProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, bool>(nameof(EnableHandlePressStretch), true);

    internal static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<AbstractToggleSwitch, double>(nameof(IconSize));

    internal Point AnimatedOnContentOffset
    {
        get => GetValue(AnimatedOnContentOffsetProperty);
        set => SetValue(AnimatedOnContentOffsetProperty, value);
    }

    internal Point AnimatedOffContentOffset
    {
        get => GetValue(AnimatedOffContentOffsetProperty);
        set => SetValue(AnimatedOffContentOffsetProperty, value);
    }

    internal double InnerMinMargin
    {
        get => GetValue(InnerMinMarginProperty);
        set => SetValue(InnerMinMarginProperty, value);
    }

    internal double InnerMaxMargin
    {
        get => GetValue(InnerMaxMarginProperty);
        set => SetValue(InnerMaxMarginProperty, value);
    }

    internal bool EnableHandlePressStretch
    {
        get => GetValue(EnableHandlePressStretchProperty);
        set => SetValue(EnableHandlePressStretchProperty, value);
    }

    internal double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    #endregion

    private const double PressExtensionRatio = 0.3;
    private readonly TransitionInitializationSession _transitionInitialization;
    private ToggleSwitchContentPanel? _contentPanel;
    private Point _onContentOffset;
    private Point _offContentOffset;
    private SwitchKnob? _switchKnob;
    private Point _knobPosition;
    private CompositeDisposable? _onIconBindings;
    private CompositeDisposable? _offIconBindings;
    private EventHandler? _formValueChanged;

    static AbstractToggleSwitch()
    {
        AffectsMeasure<AbstractToggleSwitch>(TrackHeightProperty, TrackMinWidthProperty,
            InnerMinMarginProperty, InnerMaxMarginProperty);
        AffectsArrange<AbstractToggleSwitch>(TrackPaddingProperty, KnobSizeProperty);
        ToggleInteractionFeedback.Configure<AbstractToggleSwitch>(
            static owner => owner, static owner => owner.IsEffectivelyEnabled);
        IsCheckedProperty.Changed.AddClassHandler<AbstractToggleSwitch>(
            static (owner, args) => owner.NotifyFormValueChanged(args.GetNewValue<bool?>()));
    }

    /// <summary>
    /// Initializes the switch with transitions waiting for the first arranged state.
    /// </summary>
    protected AbstractToggleSwitch()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    /// <summary>
    /// Loading blocks all user activation, including keyboard and automation, without replacing the enabled binding.
    /// </summary>
    protected override bool IsEnabledCore => base.IsEnabledCore && !IsLoading;

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (IsArrangeValid)
        {
            CompleteTransitionInitializationMode(Bounds.Size);
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _transitionInitialization.Reset();
        base.OnAttachedToVisualTree(e);
        BindIcon(ref _onIconBindings, OnContent);
        BindIcon(ref _offIconBindings, OffContent);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelFeedback();
        _onIconBindings?.Dispose();
        _onIconBindings = null;
        _offIconBindings?.Dispose();
        _offIconBindings = null;
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        CancelFeedback();
        _contentPanel = null;
        _switchKnob = null;
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _transitionInitialization.Reset();
        base.OnApplyTemplate(e);
        _contentPanel = e.NameScope.Find<ToggleSwitchContentPanel>("PART_MainContainer");
        _switchKnob = e.NameScope.Find<SwitchKnob>("PART_SwitchKnob");
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AnimatedOnContentOffsetProperty)
        {
            SetAndRaise(OnContentOffsetProperty, ref _onContentOffset, AnimatedOnContentOffset);
        }
        else if (change.Property == AnimatedOffContentOffsetProperty)
        {
            SetAndRaise(OffContentOffsetProperty, ref _offContentOffset, AnimatedOffContentOffset);
        }
        else if (change.Property == IsLoadingProperty)
        {
            UpdateIsEffectivelyEnabled();
        }
        else if (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled)
        {
            CancelFeedback();
        }
        else if (change.Property == IsCheckedProperty || change.Property == IsPressedProperty ||
                 (change.Property == EnableHandlePressStretchProperty && IsPressed))
        {
            if (IsArrangeValid)
            {
                UpdatePositions(Bounds.Size);
            }
        }
        else if (change.Property == OnContentProperty && this.IsAttachedToVisualTree())
        {
            BindIcon(ref _onIconBindings, OnContent);
        }
        else if (change.Property == OffContentProperty && this.IsAttachedToVisualTree())
        {
            BindIcon(ref _offIconBindings, OffContent);
        }
    }

    /// <summary>
    /// Measures the template once. Empty switches use the minimum track width without label margins.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var contentWidth = base.MeasureOverride(availableSize).Width;
        var width = contentWidth > 0 ? contentWidth + InnerMinMargin + InnerMaxMargin : 0;
        return new Size(Math.Max(TrackMinWidth, width), TrackHeight);
    }

    /// <summary>
    /// Positions the moving parts using the final content box. Each template panel arranges its own children.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        UpdatePositions(finalSize);
        base.ArrangeOverride(finalSize);
        CompleteTransitionInitializationMode(finalSize);
        return finalSize;
    }

    /// <summary>
    /// Tests a point in local coordinates against the enabled track, excluding the handle overhang and shadow.
    /// </summary>
    public bool HitTest(Point point) => IsEffectivelyEnabled && new Rect(Bounds.Size).Contains(point);

    #region 实现 IFocusOutlineShapeProvider 接口

    CornerRadius IFocusOutlineShapeProvider.FocusOutlineCornerRadius =>
        TrackCornerRadius is { } radius
            ? CornerRadiusUtils.ClampToSize(radius, Bounds.Width, Bounds.Height)
            : new CornerRadius(Math.Min(Bounds.Width, Bounds.Height) / 2);

    #endregion

    #region 实现 IFormItemAware 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value as bool?);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Called after <see cref="ToggleButton.IsChecked" /> has changed.
    /// </summary>
    /// <param name="value">
    /// The new checked state.
    /// </param>
    /// <remarks>
    /// The default implementation raises the <c>ValueChanged</c> event of the form item that hosts the switch.
    /// An override that keeps the form item informed must call the base method.
    /// </remarks>
    protected virtual void NotifyFormValueChanged(object? value)
    {
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Called when the <c>FormItem</c> that hosts the switch sets or resets its value.
    /// The default implementation assigns <paramref name="value" /> to <see cref="ToggleButton.IsChecked" /> while
    /// keeping an existing binding on it.
    /// </summary>
    /// <param name="value">
    /// The checked state to apply; <see langword="null" /> clears the checked state. A form value that is not a
    /// <see cref="bool" /> arrives here as <see langword="null" />.
    /// </param>
    protected virtual void NotifySetFormValue(bool? value)
    {
        SetCurrentValue(IsCheckedProperty, value);
    }

    /// <summary>
    /// Called when the <c>FormItem</c> that hosts the switch reads its value.
    /// </summary>
    /// <returns>
    /// The value of <see cref="ToggleButton.IsChecked" />.
    /// </returns>
    protected virtual object? NotifyGetFormValue()
    {
        return IsChecked;
    }

    /// <summary>
    /// Called when the <c>FormItem</c> that hosts the switch resets and has no initial value.
    /// The default implementation sets <see cref="ToggleButton.IsChecked" /> to <see langword="null" /> while
    /// keeping an existing binding on it.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(IsCheckedProperty, null);
    }

    /// <summary>
    /// Called when the validation status of the <c>FormItem</c> that hosts the switch changes, for example
    /// after a validation run. The default implementation does nothing.
    /// </summary>
    /// <param name="status">
    /// The status that the form item now shows.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    #region 实现 ITransitionInitializationOwner 接口

    TransitionInitializationSession ITransitionInitializationOwner.TransitionInitialization => _transitionInitialization;

    #endregion

    private void CompleteTransitionInitializationMode(Size size)
    {
        if (_switchKnob is { IsArrangeValid: true } &&
            double.IsFinite(size.Width) && double.IsFinite(size.Height) &&
            MathUtils.GreaterThan(size.Width, 0) && MathUtils.GreaterThan(size.Height, 0))
        {
            _transitionInitialization.CompleteInitialization();
        }
    }

    private void CancelFeedback()
    {
        ToggleInteractionFeedback.Cancel(this);
        InteractionEffectHost.CancelFor(this);
    }

    private void BindIcon(ref CompositeDisposable? bindings, object? content)
    {
        bindings?.Dispose();
        bindings = null;
        if (content is not PathIcon path)
        {
            return;
        }

        // A caller-supplied icon is outside the ControlTheme template. Relay only the slot defaults at
        // template priority and release them when the slot changes or the switch leaves the visual tree.
        bindings = new CompositeDisposable(path is Icon ? 5 : 3);
        bindings.Add(BindUtils.RelayBind(this, IconSizeProperty, path, WidthProperty, priority: BindingPriority.Template));
        bindings.Add(BindUtils.RelayBind(this, IconSizeProperty, path, HeightProperty, priority: BindingPriority.Template));
        bindings.Add(BindUtils.RelayBind(this, ForegroundProperty, path, ForegroundProperty, priority: BindingPriority.Template));
        if (path is Icon icon)
        {
            bindings.Add(BindUtils.RelayBind(icon, ForegroundProperty, icon, Icon.FillBrushProperty, priority: BindingPriority.Template));
            bindings.Add(BindUtils.RelayBind(icon, ForegroundProperty, icon, Icon.StrokeBrushProperty, priority: BindingPriority.Template));
        }
    }

    private void UpdatePositions(Size size)
    {
        var on = IsChecked == true;
        var knob = KnobSize;
        var extension = IsPressed && EnableHandlePressStretch ? knob.Width * PressExtensionRatio : 0;
        var x = on ? size.Width - TrackPadding - knob.Width - extension : TrackPadding;
        var position = new Point(x, (size.Height - knob.Height) / 2);
        KnobWidthExtension = extension;

        // An in-flight transition exposes an intermediate value. Only a new destination needs a transform.
        if (_knobPosition != position || KnobRenderTransform is null)
        {
            _knobPosition = position;
            var builder = new TransformOperations.Builder(1);
            builder.AppendTranslate(position.X, position.Y);
            KnobRenderTransform = builder.Build();
        }

        if (_contentPanel is not { } panel)
        {
            return;
        }

        var center = size.Height / 2;
        // Pressing moves the visible label by the same fraction of the stretched width.
        var offset = extension * (1 + PressExtensionRatio);
        AnimatedOnContentOffset = new Point(on ? InnerMinMargin - offset : -panel.DesiredSize.Width,
            center + panel.OnLabelOffsetY);
        AnimatedOffContentOffset = new Point(on ? size.Width + 1 : InnerMaxMargin + offset,
            center + panel.OffLabelOffsetY);
    }
}
