using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A slider that lets the user pick one value, or one value per handle while <see cref="IsRangeMode" /> is set,
/// by moving a thumb along a track. Each thumb shows a tooltip with its value, and the rail can carry marks.
/// </summary>
[PseudoClasses(StdPseudoClass.Vertical, StdPseudoClass.Horizontal, StdPseudoClass.Pressed)]
public partial class Slider : AbstractSlider, IInteractionEffectAwareControl
{
    /// <summary>
    /// Occurs once before a pointer drag changes the candidate.
    /// </summary>
    public event EventHandler<SliderDragEventArgs>? DragStarted;

    /// <summary>
    /// Occurs when the snapped and constrained candidate changes.
    /// </summary>
    public event EventHandler<SliderDragEventArgs>? DragPreviewChanged;

    /// <summary>
    /// Occurs after the final write, if any, or when a drag is canceled.
    /// </summary>
    public event EventHandler<SliderDragCompletedEventArgs>? DragCompleted;

    /// <summary>
    /// Raises <see cref="DragStarted" /> with the initial value.
    /// </summary>
    /// <param name="e">
    /// The handle or interval and the values at pointer press.
    /// </param>
    protected virtual void OnDragStarted(SliderDragEventArgs e) => DragStarted?.Invoke(this, e);

    /// <summary>
    /// Raises <see cref="DragPreviewChanged" /> with a distinct candidate.
    /// </summary>
    /// <param name="e">
    /// The handle or interval and its current candidate.
    /// </param>
    protected virtual void OnDragPreviewChanged(SliderDragEventArgs e) => DragPreviewChanged?.Invoke(this, e);

    /// <summary>
    /// Raises <see cref="DragCompleted" /> after the preview has ended.
    /// </summary>
    /// <param name="e">
    /// The last candidate and the cancellation state.
    /// </param>
    protected virtual void OnDragCompleted(SliderDragCompletedEventArgs e) => DragCompleted?.Invoke(this, e);

    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<Slider>();

    /// <summary>
    /// Identifies the <see cref="IsDirectionReversed" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDirectionReversedProperty =
        SliderTrack.IsDirectionReversedProperty.AddOwner<Slider>();

    /// <summary>
    /// Identifies the <see cref="DisabledHandleIndices" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<int>?> DisabledHandleIndicesProperty =
        SliderTrack.DisabledHandleIndicesProperty.AddOwner<Slider>(new StyledPropertyMetadata<IReadOnlyList<int>?>(
            coerce: SliderTrack.CoerceDisabledHandleIndices));

    /// <summary>
    /// Identifies the <see cref="IsRangeDragEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRangeDragEnabledProperty =
        SliderTrack.IsRangeDragEnabledProperty.AddOwner<Slider>();

    /// <summary>
    /// Identifies the <see cref="RailBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> RailBrushProperty =
        SliderTrack.RailBrushProperty.AddOwner<Slider>();

    /// <summary>
    /// Identifies the <see cref="DragValueUpdateMode" /> property.
    /// </summary>
    public static readonly StyledProperty<DragValueUpdateMode> DragValueUpdateModeProperty =
        SliderTrack.DragValueUpdateModeProperty.AddOwner<Slider>();

    /// <summary>
    /// Identifies the <see cref="SegmentBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SegmentBrushProperty =
        SliderTrack.SegmentBrushProperty.AddOwner<Slider>();

    /// <summary>
    /// Identifies the <see cref="ValueFormatTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<string> ValueFormatTemplateProperty =
        AvaloniaProperty.Register<Slider, string>(nameof(ValueFormatTemplate), "{0:0}");

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Slider>();

    /// <summary>
    /// Direction in which the track is laid out: horizontal by default. A vertical slider fills the height of its
    /// parent and aligns to the left; a horizontal one fills the width and aligns to the top. The tooltip of a
    /// thumb opens to the right of a vertical slider and above it otherwise.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Flips the direction in which the values grow along the track: the minimum then lies at the right end of a
    /// horizontal slider and at the top of a vertical one, instead of at the left end and at the bottom. The value
    /// is passed to the track by a template binding; the track mirrors the positions of the handles accordingly.
    /// </summary>
    public bool IsDirectionReversed
    {
        get => GetValue(IsDirectionReversedProperty);
        set => SetValue(IsDirectionReversedProperty, value);
    }

    /// <summary>
    /// Zero-based indices of locked range handles in ascending value order, even on a reversed rail. A
    /// disabled handle gets a disabled thumb and is never picked by a press on the track. While a handle is
    /// disabled, the range cannot be dragged as a whole. Replace the list to change the snapshot.
    /// Duplicate indices collapse and out-of-range indices have no effect until a handle exists there.
    /// <see langword="null" />, the default, leaves every handle movable.
    /// </summary>
    public IReadOnlyList<int>? DisabledHandleIndices
    {
        get => GetValue(DisabledHandleIndicesProperty);
        set => SetValue(DisabledHandleIndicesProperty, value);
    }

    /// <summary>
    /// Lets the user drag the visible selection as a unit when all handles in range mode are enabled.
    /// The default is
    /// <see langword="false" />.
    /// </summary>
    public bool IsRangeDragEnabled
    {
        get => GetValue(IsRangeDragEnabledProperty);
        set => SetValue(IsRangeDragEnabledProperty, value);
    }

    /// <summary>
    /// Brush of the full rail, behind the selected interval and its individual segments.
    /// </summary>
    public IBrush? RailBrush
    {
        get => GetValue(RailBrushProperty);
        set => SetValue(RailBrushProperty, value);
    }

    /// <summary>
    /// Controls when a drag writes its candidate. The default is <see cref="DragValueUpdateMode.Continuous" />.
    /// </summary>
    public DragValueUpdateMode DragValueUpdateMode
    {
        get => GetValue(DragValueUpdateModeProperty);
        set => SetValue(DragValueUpdateModeProperty, value);
    }

    /// <summary>
    /// Brush of the filled track segments. The theme sets it to the <c>TrackBg</c> token, to <c>TrackHoverBg</c>
    /// while the pointer is over the slider and to <c>TrackBgDisabled</c> while the slider is disabled. A value
    /// that is set on the slider replaces these colors in every state; when it is cleared, the colors of the theme
    /// apply again.
    /// </summary>
    public IBrush? SegmentBrush
    {
        get => GetValue(SegmentBrushProperty);
        set => SetValue(SegmentBrushProperty, value);
    }

    /// <summary>
    /// Composite format string for the value in the tooltip of a thumb; item 0 is the value. The default is
    /// <c>{0:0}</c>. The tooltip reserves the wider formatted endpoint plus ten percent.
    /// </summary>
    /// <exception cref="FormatException">
    /// The template is not a valid composite format string. It is thrown when the tooltip text is produced, for
    /// example when the template is applied or when this property changes on an attached slider.
    /// </exception>
    public string ValueFormatTemplate
    {
        get => GetValue(ValueFormatTemplateProperty);
        set => SetValue(ValueFormatTemplateProperty, value);
    }

    /// <summary>
    /// Enables the transitions of the slider. While it is set, the brushes of the groove and of the filled track
    /// segments change with a transition instead of at once, and the theme of the thumb applies its motion
    /// styles. When the value is cleared, the theme sets it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="IsVisualFeedbackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<Slider>();

    /// <summary>
    /// Enables extra visual effects for a drag while <see cref="IsMotionEnabled" /> is set.
    /// Hover, focus and value cues remain available. The theme uses the <c>EnableInteractionEffect</c> token.
    /// </summary>
    public bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> MarkBorderBrushProperty =
        AvaloniaProperty.Register<Slider, IBrush?>(nameof(MarkBorderBrush));

    internal static readonly StyledProperty<IBrush?> MarkBorderActiveBrushProperty =
        AvaloniaProperty.Register<Slider, IBrush?>(nameof(MarkBorderActiveBrush));

    internal IBrush? MarkBorderBrush
    {
        get => GetValue(MarkBorderBrushProperty);
        set => SetValue(MarkBorderBrushProperty, value);
    }

    internal IBrush? MarkBorderActiveBrush
    {
        get => GetValue(MarkBorderActiveBrushProperty);
        set => SetValue(MarkBorderActiveBrushProperty, value);
    }

    #endregion

    /// <summary>
    /// Whether a pointer is dragging a handle or the selected interval.
    /// </summary>
    protected bool IsDragging => SliderTrack?.IsDragging == true;

    /// <summary>
    /// The track of the current template, or <see langword="null" /> if it has no <c>PART_Track</c>.
    /// </summary>
    protected SliderTrack? SliderTrack { get; private set; }

    #region 内部协作 API

    internal override double GetArrowKeyStep(Key key)
    {
        var step = base.GetArrowKeyStep(key);
        if (Orientation == Orientation.Horizontal && key is Key.Left or Key.Right)
        {
            return (FlowDirection == FlowDirection.RightToLeft) ^ IsDirectionReversed ? -step : step;
        }
        if (Orientation == Orientation.Vertical && IsDirectionReversed && key is Key.Up or Key.Down)
        {
            return -step;
        }
        return step;
    }

    internal void ConfigureThumb(SliderThumb thumb)
    {
        ToolTip.SetTipHostWidth(thumb, _tipHostWidth);
        UpdateTip(thumb);
    }

    internal IReadOnlyList<double> EffectiveRange => RangeValues ?? [Minimum, Minimum];

    internal void MoveHandle(int index, double value)
    {
        if (!IsEffectivelyEnabled || !double.IsFinite(value))
        {
            return;
        }

        if (!IsRangeMode)
        {
            SetSliderValue(value);
            return;
        }

        var values = EffectiveRange;
        var next = SliderRangeMath.MoveHandle(values, DisabledHandleIndices, index, value, Minimum, Maximum);
        if (!ReferenceEquals(next, values))
        {
            SetCurrentValue(RangeValuesProperty, next);
        }
    }

    #endregion

    private InteractionEffectHost? _feedback;
    private double _tipHostWidth;

    static Slider()
    {
        PressedMixin.Attach<Slider>();
        OrientationProperty.OverrideDefaultValue(typeof(Slider), Orientation.Horizontal);
        PointerPressedEvent.AddClassHandler<Slider>((slider, e) => slider.SliderTrack?.BeginDrag(e), RoutingStrategies.Tunnel);
        PointerReleasedEvent.AddClassHandler<Slider>((slider, e) => slider.SliderTrack?.ReleaseDrag(e), RoutingStrategies.Tunnel);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        SliderTrack?.CancelDrag();
        CancelFeedback();
        base.OnApplyTemplate(e);
        SliderTrack = e.NameScope.Find<SliderTrack>("PART_Track");
        SliderTrack?.ConnectParts(e.NameScope);
        UpdateTipWidth();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        SliderTrack?.CancelDrag();
        CancelFeedback();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Moves the focused handle or the first enabled handle when focus is on the slider itself.
    /// </summary>
    protected override void MoveForKeyboard(double direction)
    {
        if (!IsRangeMode)
        {
            base.MoveForKeyboard(direction);
            return;
        }

        var values = EffectiveRange;
        var index = SliderTrack?.FocusedThumb?.HandleIndex ?? 0;
        while (index < values.Count && SliderRangeMath.IsHandleDisabled(DisabledHandleIndices, index))
        {
            index++;
        }
        if (index < values.Count)
        {
            MoveHandle(index, GetKeyboardValue(values[index], direction));
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SliderAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == OrientationProperty)
        {
            UpdatePseudoClasses();
        }

        if ((property == IsVisualFeedbackEnabledProperty && !IsVisualFeedbackEnabled) ||
            (property == IsMotionEnabledProperty && !IsMotionEnabled))
        {
            CancelFeedback();
        }

        if (SliderTrack is null)
        {
            return;
        }
        SliderTrack.ValidateDrag(this, property);

        if (property == MaximumProperty || property == MinimumProperty || property == ValueFormatTemplateProperty ||
            property == FontSizeProperty || property == FontFamilyProperty)
        {
            UpdateTipWidth();
        }
        else if (property == IsRangeModeProperty || (property == ValueProperty && !IsRangeMode) ||
                 (property == RangeValuesProperty && IsRangeMode))
        {
            var old = property == RangeValuesProperty ? change.GetOldValue<IReadOnlyList<double>?>() : null;
            for (var i = 0; i < SliderTrack.Thumbs.Count; i++)
            {
                if (old is not null && i < old.Count && RangeValues is { } values && i < values.Count && old[i] == values[i])
                {
                    continue;
                }
                UpdateTip(SliderTrack.Thumbs[i]);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        SliderTrack?.ContinueDrag(e);
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        SliderTrack?.NotifyCaptureLost(e);
        base.OnPointerCaptureLost(e);
    }

    internal double QuantizeDragValue(double value) => QuantizeValue(value);

    internal void NotifyDragStarted(SliderDragEventArgs e, Point origin)
    {
        OnDragStarted(e);
        if (IsDragging && IsMotionEnabled && IsVisualFeedbackEnabled && Motion.IsAnimationEnabled(this))
        {
            _feedback = InteractionEffectHost.Begin(this, InteractionEffect.None,
                InteractionEffectInputSource.Pointer, origin, CornerRadius, SegmentBrush);
        }
    }

    internal void NotifyDragPreviewChanged(SliderDragEventArgs e) => OnDragPreviewChanged(e);

    internal void NotifyDragCompleted(SliderDragCompletedEventArgs e)
    {
        var feedback = _feedback;
        _feedback = null;
        if (e.IsCanceled)
        {
            feedback?.Cancel();
        }
        else
        {
            feedback?.Complete(activated: true);
        }
        OnDragCompleted(e);
    }

    private void CancelFeedback()
    {
        _feedback?.Cancel();
        _feedback = null;
        InteractionEffectHost.CancelFor(this);
    }

    internal void UpdateTip(SliderThumb thumb)
    {
        var index = thumb.HandleIndex;
        var value = SliderTrack is { IsDragging: true } track
            ? track.GetThumbValue(index)
            : !IsRangeMode ? Value : RangeValues is { } values && index < values.Count ? values[index] : Minimum;
        ToolTip.SetTip(thumb, string.Format(ValueFormatTemplate, value));
    }

    private void UpdateTipWidth()
    {
        if (SliderTrack is null)
        {
            return;
        }
        var min = TextUtils.CalculateTextSizeCached(string.Format(ValueFormatTemplate, Minimum), FontSize, FontFamily);
        var max = TextUtils.CalculateTextSizeCached(string.Format(ValueFormatTemplate, Maximum), FontSize, FontFamily);
        _tipHostWidth = Math.Max(min.Width, max.Width) * 1.1;
        foreach (var thumb in SliderTrack.Thumbs)
        {
            ConfigureThumb(thumb);
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(StdPseudoClass.Vertical, Orientation == Orientation.Vertical);
        PseudoClasses.Set(StdPseudoClass.Horizontal, Orientation == Orientation.Horizontal);
    }
}
