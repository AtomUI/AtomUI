using System.Collections.Immutable;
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
public partial class Slider : AbstractSlider, IMotionAwareControl
{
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
    /// Identifies the <see cref="DisabledHandles" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<bool>?> DisabledHandlesProperty =
        SliderTrack.DisabledHandlesProperty.AddOwner<Slider>(new StyledPropertyMetadata<IReadOnlyList<bool>?>(
            coerce: static (_, handles) => handles is null or ImmutableArray<bool> ? handles : handles.ToImmutableArray()));

    /// <summary>
    /// Identifies the <see cref="IsDraggableTrack" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDraggableTrackProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(IsDraggableTrack));

    /// <summary>
    /// Identifies the <see cref="TrackBarBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> TrackBarBrushProperty =
        SliderTrack.TrackBarBrushProperty.AddOwner<Slider>();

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
    /// Handles that the user cannot move, one entry per handle in the order of <see cref="RangeValues" />. A
    /// disabled handle gets a disabled thumb and is never picked by a press on the track. While a handle is
    /// disabled, the range cannot be dragged as a whole. Assign a new list to replace the snapshot.
    /// <see langword="null" />, the default, leaves every handle movable.
    /// </summary>
    public IReadOnlyList<bool>? DisabledHandles
    {
        get => GetValue(DisabledHandlesProperty);
        set => SetValue(DisabledHandlesProperty, value);
    }

    /// <summary>
    /// Lets the user drag the visible selection as a unit when all handles in range mode are enabled.
    /// The default is
    /// <see langword="false" />.
    /// </summary>
    public bool IsDraggableTrack
    {
        get => GetValue(IsDraggableTrackProperty);
        set => SetValue(IsDraggableTrackProperty, value);
    }

    /// <summary>
    /// Brush of the filled track segments. The theme sets it to the <c>TrackBg</c> token, to <c>TrackHoverBg</c>
    /// while the pointer is over the slider and to <c>TrackBgDisabled</c> while the slider is disabled. A value
    /// that is set on the slider replaces these colors in every state; when it is cleared, the colors of the theme
    /// apply again.
    /// </summary>
    public IBrush? TrackBarBrush
    {
        get => GetValue(TrackBarBrushProperty);
        set => SetValue(TrackBarBrushProperty, value);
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

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> TrackGrooveBrushProperty =
        AvaloniaProperty.Register<Slider, IBrush?>(nameof(TrackGrooveBrush));

    internal static readonly StyledProperty<IBrush?> MarkBorderBrushProperty =
        AvaloniaProperty.Register<Slider, IBrush?>(nameof(MarkBorderBrush));

    internal static readonly StyledProperty<IBrush?> MarkBorderActiveBrushProperty =
        AvaloniaProperty.Register<Slider, IBrush?>(nameof(MarkBorderActiveBrush));

    internal IBrush? TrackGrooveBrush
    {
        get => GetValue(TrackGrooveBrushProperty);
        set => SetValue(TrackGrooveBrushProperty, value);
    }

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
    protected bool IsDragging => _dragPointer is not null;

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
        var next = SliderRangeMath.MoveHandle(values, DisabledHandles, index, value, Minimum, Maximum);
        if (!ReferenceEquals(next, values))
        {
            SetCurrentValue(RangeValuesProperty, next);
        }
    }

    #endregion

    private IPointer? _dragPointer;
    private SliderThumb? _dragThumb;
    private IReadOnlyList<double>? _dragRange;
    private double _dragOrigin;
    private double _tipHostWidth;

    static Slider()
    {
        PressedMixin.Attach<Slider>();
        OrientationProperty.OverrideDefaultValue(typeof(Slider), Orientation.Horizontal);
        PointerPressedEvent.AddClassHandler<Slider>((slider, e) => slider.BeginDrag(e), RoutingStrategies.Tunnel);
        PointerReleasedEvent.AddClassHandler<Slider>((slider, e) => slider.ReleaseDrag(e), RoutingStrategies.Tunnel);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        CancelDrag();
        base.OnApplyTemplate(e);
        SliderTrack = e.NameScope.Find<SliderTrack>("PART_Track");
        SliderTrack?.ConnectParts(e.NameScope);
        UpdateTipWidth();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelDrag();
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
        while (index < values.Count && SliderRangeMath.IsHandleDisabled(DisabledHandles, index))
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

        if (IsDragging && (property == IsEffectivelyEnabledProperty || property == IsRangeModeProperty ||
            property == DisabledHandlesProperty || property == OrientationProperty ||
            property == IsDirectionReversedProperty || property == FlowDirectionProperty ||
            property == MinimumProperty || property == MaximumProperty || property == IsDraggableTrackProperty ||
            property == IsIncludedProperty || (property == RangeValuesProperty &&
                (change.GetOldValue<IReadOnlyList<double>?>()?.Count ?? 2) != (RangeValues?.Count ?? 2))))
        {
            CancelDrag();
        }

        if (SliderTrack is null)
        {
            return;
        }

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
        if (e.Pointer != _dragPointer || SliderTrack is not { } track)
        {
            return;
        }

        var position = track.ValueFromPoint(e.GetPosition(track));
        if (_dragThumb is { } thumb)
        {
            var value = QuantizeValue(position - _dragOrigin);
            if (_dragRange is { } initial && value != initial[thumb.HandleIndex])
            {
                // At a shared position only the outermost handle can move in the requested direction.
                // Resolve once, so reaching a neighbour later in the drag cannot push that neighbour.
                var index = thumb.HandleIndex;
                var step = value > initial[index] ? 1 : -1;
                while ((uint)(index + step) < (uint)initial.Count && initial[index + step] == initial[index])
                {
                    index += step;
                }
                _dragRange = null;
                if (index != thumb.HandleIndex && track.Thumbs[index].IsEffectivelyEnabled)
                {
                    ToolTip.SetIsCustomShowAndHide(thumb, false);
                    ToolTip.SetIsOpen(thumb, false);
                    thumb = track.Thumbs[index];
                    _dragThumb = thumb;
                    ToolTip.SetIsCustomShowAndHide(thumb, true);
                    thumb.Focus();
                }
            }
            MoveHandle(thumb.HandleIndex, value);
        }
        else if (_dragRange is { } range)
        {
            var offset = QuantizeValue(range[0] + (position - _dragOrigin)) - range[0];
            offset = Math.Clamp(offset, Minimum - range[0], Maximum - range[^1]);
            if (EffectiveRange[0] != range[0] + offset)
            {
                SetCurrentValue(RangeValuesProperty,
                    SliderRangeMath.ApplyTrackOffset(range, DisabledHandles, offset, Minimum, Maximum));
            }
        }
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (e.Pointer == _dragPointer)
        {
            CancelDrag();
        }
        base.OnPointerCaptureLost(e);
    }

    private void BeginDrag(PointerPressedEventArgs e)
    {
        if (IsDragging || !IsEffectivelyEnabled || SliderTrack is not { } track ||
            !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        var point = e.GetPosition(track);
        var value = track.ValueFromPoint(point);
        var thumb = e.Source as SliderThumb;
        if (thumb is null)
        {
            // A disabled thumb still occupies its hit box even though input is routed to the track.
            foreach (var handle in track.Thumbs)
            {
                if (handle.Bounds.Contains(point) && !handle.IsEffectivelyEnabled)
                {
                    return;
                }
            }

            if (IsDraggableTrack && track.CanDragRangeTrackAt(point))
            {
                _dragRange = EffectiveRange;
                _dragOrigin = value;
                _dragPointer = e.Pointer;
                e.Pointer.Capture(this);
                e.PreventGestureRecognition();
                return;
            }

            var mark = track.GetMarkForPosition(point);
            value = mark?.Value ?? value;
            var index = IsRangeMode
                ? SliderRangeMath.FindNearestEnabledHandleIndex(EffectiveRange, DisabledHandles, value)
                : 0;
            if ((uint)index >= (uint)track.Thumbs.Count)
            {
                return;
            }
            thumb = track.Thumbs[index];
            if (mark is not null)
            {
                thumb.Focus();
                MoveHandle(index, QuantizeValue(value));
                return;
            }
        }

        if (!thumb.IsEffectivelyEnabled || thumb.TemplatedParent != this)
        {
            return;
        }

        _dragThumb = thumb;
        _dragPointer = e.Pointer;
        var onThumb = thumb.Bounds.Contains(point);
        _dragRange = onThumb && IsRangeMode ? EffectiveRange : null;
        _dragOrigin = onThumb ? value - track.GetThumbValue(thumb.HandleIndex) : 0;
        ToolTip.SetIsCustomShowAndHide(thumb, true);
        if (e.Source != thumb)
        {
            e.Pointer.Capture(this);
            e.PreventGestureRecognition();
        }
        thumb.Focus();
        if (!onThumb)
        {
            MoveHandle(thumb.HandleIndex, QuantizeValue(value));
        }
    }

    private void ReleaseDrag(PointerReleasedEventArgs e)
    {
        if (e.Pointer == _dragPointer && e.InitialPressMouseButton == MouseButton.Left)
        {
            if (_dragThumb is { } thumb && !new Rect(thumb.Bounds.Size).Contains(e.GetPosition(thumb)))
            {
                ToolTip.SetIsOpen(thumb, false);
            }
            EndDrag();
        }
    }

    private void CancelDrag()
    {
        var pointer = _dragPointer;
        if (_dragThumb is { } thumb)
        {
            ToolTip.SetIsOpen(thumb, false);
        }
        EndDrag();
        if (pointer?.Captured == this ||
            (pointer?.Captured is SliderThumb captured && captured.TemplatedParent == this))
        {
            pointer.Capture(null);
        }
    }

    private void EndDrag()
    {
        var thumb = _dragThumb;
        _dragThumb = null;
        _dragRange = null;
        _dragPointer = null;
        if (thumb is not null)
        {
            ToolTip.SetIsCustomShowAndHide(thumb, false);
        }
    }

    private void UpdateTip(SliderThumb thumb)
    {
        var index = thumb.HandleIndex;
        var value = !IsRangeMode ? Value :
            RangeValues is { } values && index < values.Count ? values[index] : Minimum;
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
