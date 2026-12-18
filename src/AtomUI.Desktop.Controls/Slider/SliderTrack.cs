using System.Collections.Immutable;
using Avalonia.Interactivity;
using System.Globalization;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Reflection;
using AtomUI.Theme;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Rendering;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The track of a <see cref="Slider" />, created by the template of the slider as <c>PART_Track</c>.
/// It owns the groove, the filled segments, the marks and one thumb per handle, lays them out along
/// the rail, and maps positions and drag distances on the rail to values.
/// </summary>
/// <remarks>
/// The theme of the slider forwards the properties of the slider to the track, so applications set
/// them on the slider. Properties that the track owns from another control, such as
/// <see cref="Minimum" /> and <see cref="Orientation" />, keep the default of that control.
/// </remarks>
[PseudoClasses(StdPseudoClass.Vertical, StdPseudoClass.Horizontal)]
// The track resolves its sizes and label brushes in the owning slider's token scope.
[TokenOwnerTransparent]
public partial class SliderTrack : Panel, ICustomHitTest
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Padding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> PaddingProperty =
        Decorator.PaddingProperty.AddOwner<SliderTrack>();

    // AddOwner drops coercion for unrelated types. These callbacks read only the shared properties,
    // so the standalone track can use the same boundary and snapshot rules as its host.
    /// <summary>
    /// Identifies the <see cref="Minimum" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MinimumProperty =
        RangeBase.MinimumProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<double>(
            coerce: RangeBase.MinimumProperty.GetMetadata(typeof(RangeBase)).CoerceValue));

    /// <summary>
    /// Identifies the <see cref="Maximum" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MaximumProperty =
        RangeBase.MaximumProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<double>(
            coerce: RangeBase.MaximumProperty.GetMetadata(typeof(RangeBase)).CoerceValue));

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ValueProperty =
        RangeBase.ValueProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<double>(
            coerce: RangeBase.ValueProperty.GetMetadata(typeof(RangeBase)).CoerceValue));

    /// <summary>
    /// Identifies the <see cref="RangeValues" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> RangeValuesProperty =
        AbstractSlider.RangeValuesProperty.AddOwner<SliderTrack>(new StyledPropertyMetadata<IReadOnlyList<double>?>(
            coerce: AbstractSlider.RangeValuesProperty.GetMetadata(typeof(AbstractSlider)).CoerceValue));

    /// <summary>
    /// Identifies the <see cref="DisabledHandleIndices" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<int>?> DisabledHandleIndicesProperty =
        AvaloniaProperty.Register<SliderTrack, IReadOnlyList<int>?>(nameof(DisabledHandleIndices),
            coerce: CoerceDisabledHandleIndices);

    /// <summary>
    /// Identifies the <see cref="IsRangeMode" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRangeModeProperty =
        AbstractSlider.IsRangeModeProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        ScrollBar.OrientationProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="IsDirectionReversed" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDirectionReversedProperty =
        AvaloniaProperty.Register<SliderTrack, bool>(nameof(IsDirectionReversed));

    /// <summary>
    /// Identifies the <see cref="IsIncluded" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsIncludedProperty =
        AbstractSlider.IsIncludedProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="RailBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> RailBrushProperty =
        AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(RailBrush));

    /// <summary>
    /// Identifies the <see cref="DragValueUpdateMode" /> property.
    /// </summary>
    public static readonly StyledProperty<DragValueUpdateMode> DragValueUpdateModeProperty =
        AvaloniaProperty.Register<SliderTrack, DragValueUpdateMode>(nameof(DragValueUpdateMode),
            validate: static mode => Enum.IsDefined(mode));

    /// <summary>
    /// Identifies the <see cref="SelectionBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SelectionBackgroundProperty =
        AbstractSlider.SelectionBackgroundProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="IsRangeDragEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRangeDragEnabledProperty =
        AvaloniaProperty.Register<SliderTrack, bool>(nameof(IsRangeDragEnabled));

    /// <summary>
    /// Identifies the <see cref="SegmentBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SegmentBrushProperty =
        AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(SegmentBrush));

    /// <summary>
    /// Identifies the <see cref="Marks" /> property.
    /// </summary>
    public static readonly StyledProperty<List<SliderMark>?> MarksProperty =
        AbstractSlider.MarksProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="MarkLabelFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MarkLabelFontSizeProperty =
        TextElement.FontSizeProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="MarkLabelFontFamily" /> property.
    /// </summary>
    public static readonly StyledProperty<FontFamily> MarkLabelFontFamilyProperty =
        TextElement.FontFamilyProperty.AddOwner<SliderTrack>();

    /// <summary>
    /// Identifies the <see cref="MarkLabelBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> MarkLabelBrushProperty =
        AvaloniaProperty.Register<SliderTrack, IBrush?>(nameof(MarkLabelBrush));

    /// <summary>
    /// The space reserved around the rail and the labels by the orientation-specific theme.
    /// </summary>
    public Thickness Padding
    {
        get => GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// The smallest value the track places on the rail. Pointer positions and drag distances are scaled
    /// to the range from here to <see cref="Maximum" />.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="RangeBase.Minimum" /> to this property. A
    /// cleared value falls back to the default of <see cref="RangeBase.Minimum" />.
    /// </remarks>
    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>
    /// The largest value the track places on the rail. Pointer positions and drag distances are scaled to
    /// the range from <see cref="Minimum" /> to here.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="RangeBase.Maximum" /> to this property. A
    /// cleared value falls back to the default of <see cref="RangeBase.Maximum" />.
    /// </remarks>
    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>
    /// The value of the only thumb and the end of the filled part while <see cref="IsRangeMode" /> is
    /// cleared. While <see cref="IsRangeMode" /> is set, <see cref="RangeValues" /> places the thumbs and
    /// the filled part instead.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="RangeBase.Value" /> to this property. A cleared value falls
    /// back to the default of <see cref="RangeBase.Value" />.
    /// </remarks>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// A snapshot of the values of the handles, in ascending order, while <see cref="IsRangeMode" /> is set. Every
    /// entry places one thumb, and a filled segment runs between each pair of adjacent entries. While
    /// <see cref="IsRangeMode" /> is cleared, <see cref="Value" /> is used instead.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="AbstractSlider.RangeValues" /> to this
    /// property for layout and drawing.
    /// While <see cref="IsRangeMode" /> is set, <see langword="null" /> is read as two handles at
    /// <see cref="Minimum" />.
    /// </remarks>
    public IReadOnlyList<double>? RangeValues
    {
        get => GetValue(RangeValuesProperty);
        set => SetValue(RangeValuesProperty, value);
    }

    /// <summary>
    /// Zero-based indices of disabled range handles in ascending value order. A disabled
    /// handle gets a disabled thumb that the track does not drag, and the drag of the whole range does not
    /// start while any handle is disabled. The default, <see langword="null" />, disables no handle.
    /// </summary>
    /// <remarks>
    /// Replace the list to change its snapshot. Duplicate indices collapse. Out-of-range indices are
    /// ignored until handles at those indices exist. Reversing the axis does not change their meaning.
    /// </remarks>
    public IReadOnlyList<int>? DisabledHandleIndices
    {
        get => GetValue(DisabledHandleIndicesProperty);
        set => SetValue(DisabledHandleIndicesProperty, value);
    }

    /// <summary>
    /// While set, the track shows one thumb per entry of <see cref="RangeValues" /> and a filled segment
    /// between adjacent thumbs. While cleared, it shows one thumb at <see cref="Value" /> and one segment
    /// from <see cref="Minimum" /> to it.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="AbstractSlider.IsRangeMode" /> to this
    /// property, which keeps the default of <see cref="AbstractSlider.IsRangeMode" />.
    /// </remarks>
    public bool IsRangeMode
    {
        get => GetValue(IsRangeModeProperty);
        set => SetValue(IsRangeModeProperty, value);
    }

    /// <summary>
    /// The direction of the rail. While horizontal, values grow from left to right; while vertical, from
    /// bottom to top, unless <see cref="IsDirectionReversed" /> is set. It also selects the
    /// <c>:horizontal</c> or <c>:vertical</c> pseudo-class of the track.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="Slider.Orientation" /> to this property, which
    /// keeps the default of <see cref="Avalonia.Controls.Primitives.ScrollBar.Orientation" />.
    /// </remarks>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// While set, the rail runs the other way round: <see cref="Maximum" /> lies at the left end of a
    /// horizontal rail and at the top end of a vertical one. Pointer positions, drag distances, thumbs,
    /// filled segments and marks all follow.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="Slider.IsDirectionReversed" /> to this
    /// property.
    /// </remarks>
    public bool IsDirectionReversed
    {
        get => GetValue(IsDirectionReversedProperty);
        set => SetValue(IsDirectionReversedProperty, value);
    }

    /// <summary>
    /// Whether the filled part of the track is shown: the container behind the filled segments, the
    /// segments themselves, and the included state of the marks that lie inside the selected range. The
    /// groove and the marks stay visible while it is cleared.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="AbstractSlider.IsIncluded" /> to this
    /// property, which keeps the default of <see cref="AbstractSlider.IsIncluded" />, which is
    /// <see langword="true" />.
    /// </remarks>
    public bool IsIncluded
    {
        get => GetValue(IsIncludedProperty);
        set => SetValue(IsIncludedProperty, value);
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
    /// Background of the selected interval, beneath the individual segments.
    /// </summary>
    public IBrush? SelectionBackground
    {
        get => GetValue(SelectionBackgroundProperty);
        set => SetValue(SelectionBackgroundProperty, value);
    }

    /// <summary>
    /// Enables moving an included range with no locked handles as one unit. The default is false.
    /// </summary>
    public bool IsRangeDragEnabled
    {
        get => GetValue(IsRangeDragEnabledProperty);
        set => SetValue(IsRangeDragEnabledProperty, value);
    }

    /// <summary>
    /// The brush of each filled segment of the track. The theme supplies the <c>TrackBg</c> token, and the
    /// <c>TrackHoverBg</c> token while the slider is hovered. <see langword="null" /> leaves the segments
    /// unpainted.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="Slider.SegmentBrush" /> to this property.
    /// </remarks>
    public IBrush? SegmentBrush
    {
        get => GetValue(SegmentBrushProperty);
        set => SetValue(SegmentBrushProperty, value);
    }

    /// <summary>
    /// The marks that are drawn on the rail: one dot at the value of each entry, with the label of the
    /// entry below the rail on a horizontal track and to the right of the rail on a vertical one. The
    /// largest label enlarges the measured size of the track across the rail. <see langword="null" /> or
    /// an empty list draws none of them.
    /// </summary>
    /// <remarks>
    /// The <see cref="Slider" /> forwards its own <see cref="AbstractSlider.Marks" /> to this property,
    /// which keeps the default of <see cref="AbstractSlider.Marks" />.
    /// </remarks>
    public List<SliderMark>? Marks
    {
        get => GetValue(MarksProperty);
        set => SetValue(MarksProperty, value);
    }

    /// <summary>
    /// The inherited font size used to measure and draw the mark labels.
    /// </summary>
    /// <remarks>
    /// This is the <c>TextElement.FontSize</c> property owned by the track, so a value that is not set is
    /// inherited from the parent.
    /// </remarks>
    public double MarkLabelFontSize
    {
        get => GetValue(MarkLabelFontSizeProperty);
        set => SetValue(MarkLabelFontSizeProperty, value);
    }

    /// <summary>
    /// The inherited font family used to measure and draw the mark labels.
    /// </summary>
    /// <remarks>
    /// This is the <c>TextElement.FontFamily</c> property owned by the track, so a value that is not set
    /// is inherited from the parent.
    /// </remarks>
    public FontFamily MarkLabelFontFamily
    {
        get => GetValue(MarkLabelFontFamilyProperty);
        set => SetValue(MarkLabelFontFamilyProperty, value);
    }

    /// <summary>
    /// The brush that paints the mark labels. The theme of the track supplies the <c>ColorText</c> token,
    /// and the <c>ColorTextDisabled</c> token while the track is disabled. <see langword="null" /> leaves
    /// the labels unpainted, except for a mark that sets its own <c>LabelBrush</c> while the track is
    /// enabled.
    /// </summary>
    public IBrush? MarkLabelBrush
    {
        get => GetValue(MarkLabelBrushProperty);
        set => SetValue(MarkLabelBrushProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> TickFrequencyProperty = AbstractSlider.TickFrequencyProperty.AddOwner<SliderTrack>();

    internal static readonly StyledProperty<bool> IsDotsVisibleProperty = AbstractSlider.IsDotsVisibleProperty.AddOwner<SliderTrack>();

    internal static readonly StyledProperty<double> TrackSizeProperty =
        AvaloniaProperty.Register<SliderTrack, double>(nameof(TrackSize));

    internal static readonly StyledProperty<double> RailSizeProperty =
        AvaloniaProperty.Register<SliderTrack, double>(nameof(RailSize));

    internal double TickFrequency => GetValue(TickFrequencyProperty);

    internal bool IsDotsVisible => GetValue(IsDotsVisibleProperty);

    internal double TrackSize
    {
        get => GetValue(TrackSizeProperty);
        set => SetValue(TrackSizeProperty, value);
    }

    internal double RailSize
    {
        get => GetValue(RailSizeProperty);
        set => SetValue(RailSizeProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal IReadOnlyList<SliderThumb> Thumbs => _thumbs;

    internal SliderThumb? FocusedThumb
    {
        get
        {
            foreach (var thumb in _thumbs)
            {
                if (thumb.IsFocused)
                {
                    return thumb;
                }
            }
            return null;
        }
    }

    internal double GetThumbValue(int index) => !IsRangeMode ? _candidate?.Value ?? Value :
        (_candidate?.RangeValues ?? RangeValues) is { } values && (uint)index < (uint)values.Count ? values[index] : Minimum;

    internal void ConnectParts(INameScope scope)
    {
        _railElement = scope.Find<Border>("PART_Rail");
        _tracksElement = scope.Find<Border>("PART_Tracks");
        _marksElement = scope.Find<SliderMarksElement>("PART_Marks");
    }

    internal double ValueFromPoint(Point point)
    {
        var railRect = _railRect;
        double ratio;
        if (Orientation == Orientation.Horizontal)
        {
            ratio = railRect.Width <= 0 ? 0 : (point.X - railRect.X) / railRect.Width;
        }
        else
        {
            ratio = railRect.Height <= 0 ? 0 : 1 - (point.Y - railRect.Y) / railRect.Height;
        }

        if (IsDirectionReversed)
        {
            ratio = 1 - ratio;
        }

        return SliderRangeMath.RatioToValue(ratio, Minimum, Maximum);
    }

    internal SliderMark? GetMarkForPosition(Point point)
    {
        if (_marksElement is not null)
        {
            foreach (var label in _marksElement.Labels)
            {
                if (label.Bounds.Contains(point))
                {
                    return label.Mark;
                }
            }
        }
        return null;
    }

    internal bool CanDragRangeTrackAt(Point point)
    {
        return IsRangeMode && IsIncluded &&
               _trackRangeRect.Contains(point) && !SliderRangeMath.HasDisabledHandle(_thumbs.Count, DisabledHandleIndices);
    }

    #endregion

    private readonly List<SliderThumb> _thumbs = [];
    private readonly List<(Border Element, IDisposable Binding)> _trackSegmentElements = [];
    private Border? _railElement;
    private Border? _tracksElement;
    private SliderMarksElement? _marksElement;
    private Rect _railRect;
    private Rect _trackRangeRect;
    private IDisposable? _focusProcessDisposable;
    private Size _markLabelSize;
    private List<(SliderMark Mark, FormattedText Text)>? _labels;

    static SliderTrack()
    {
        PointerPressedEvent.AddClassHandler<SliderTrack>(static (track, e) =>
        {
            if (track.TemplatedParent is not Slider)
            {
                track.BeginDrag(e);
            }
        }, RoutingStrategies.Tunnel);
        PointerReleasedEvent.AddClassHandler<SliderTrack>(static (track, e) =>
        {
            if (track.TemplatedParent is not Slider)
            {
                track.ReleaseDrag(e);
            }
        }, RoutingStrategies.Tunnel);
        AffectsMeasure<SliderTrack>(MarksProperty, MarkLabelFontSizeProperty, MarkLabelFontFamilyProperty,
            OrientationProperty, TrackSizeProperty, PaddingProperty);
        AffectsArrange<SliderTrack>(IsDirectionReversedProperty, TickFrequencyProperty, IsDotsVisibleProperty,
            MinimumProperty, MaximumProperty, ValueProperty, RangeValuesProperty, IsRangeModeProperty,
            RailSizeProperty, IsIncludedProperty);
    }

    /// <summary>
    /// Creates a track with the pseudo-class for its initial orientation.
    /// </summary>
    public SliderTrack()
    {
        UpdatePseudoClasses(Orientation);
    }

    /// <inheritdoc />
    public bool HitTest(Point point) => new Rect(Bounds.Size).Contains(point);

    /// <summary>
    /// Converts a drag distance into the change of value it stands for on the rail.
    /// </summary>
    /// <param name="horizontal">
    /// The distance dragged along the x axis. It is used while <see cref="Orientation" /> is horizontal.
    /// </param>
    /// <param name="vertical">
    /// The distance dragged along the y axis. It is used while <see cref="Orientation" /> is vertical.
    /// </param>
    /// <returns>
    /// The change of value, positive for a drag towards <see cref="Maximum" />. It is neither clamped to
    /// the range from <see cref="Minimum" /> to <see cref="Maximum" /> nor snapped to a step, and it is 0
    /// when the rail has no length in the direction of the track.
    /// </returns>
    public virtual double ValueFromDistance(double horizontal, double vertical)
    {
        var railRect = _railRect;
        var range = Maximum - Minimum;
        if (Orientation == Orientation.Horizontal)
        {
            var scale = IsDirectionReversed ? -1 : 1;
            return railRect.Width <= 0 ? 0 : scale * horizontal / railRect.Width * range;
        }

        var verticalScale = IsDirectionReversed ? 1 : -1;
        return railRect.Height <= 0 ? 0 : verticalScale * vertical / railRect.Height * range;
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (TemplatedParent is not Slider && _railElement is null)
        {
            _railElement = new Border { Name = "PART_Rail", IsHitTestVisible = false };
            _tracksElement = new Border { Name = "PART_Tracks", IsHitTestVisible = false };
            _railElement.SetTemplatedParent(this);
            _tracksElement.SetTemplatedParent(this);
            Children.Insert(0, _railElement);
            Children.Insert(1, _tracksElement);
        }
        SyncHandles();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelDrag();
        _focusProcessDisposable?.Dispose();
        _focusProcessDisposable = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        // Only the focused track needs to notice a click on a non-focusable surface outside the slider.
        if (_focusProcessDisposable is null && AvaloniaLocator.Current.GetService<IInputManager>() is { } input)
        {
            _focusProcessDisposable = input.Process.Subscribe(HandleInput);
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        _focusProcessDisposable?.Dispose();
        _focusProcessDisposable = null;
        base.OnLostFocus(e);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (_labels is null && Marks is { Count: > 0 })
        {
            MeasureLabels();
        }

        foreach (var thumb in _thumbs)
        {
            thumb.Measure(availableSize);
        }

        var size = Orientation == Orientation.Horizontal
            ? new Size(TrackSize, TrackSize + _markLabelSize.Height)
            : new Size(TrackSize + _markLabelSize.Width, TrackSize);
        return size.Inflate(Padding);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size arrangeSize)
    {
        var rail = GetRailRect(arrangeSize);
        _railRect = rail;
        var radius = new CornerRadius(RailSize / 2);
        var start = IsRangeMode ? GetThumbValue(0) : Minimum;
        var end = GetThumbValue(_thumbs.Count - 1);
        _trackRangeRect = Segment(rail, start, end);
        ArrangeBar(_railElement, rail, radius);
        ArrangeBar(_tracksElement, _trackRangeRect, radius);
        for (var i = 0; i < _trackSegmentElements.Count; i++)
        {
            var rect = _trackSegmentElements.Count == 1
                ? _trackRangeRect
                : Segment(rail, GetThumbValue(i), GetThumbValue(i + 1));
            ArrangeBar(_trackSegmentElements[i].Element, rect, radius);
        }

        for (var i = 0; i < _thumbs.Count; i++)
        {
            var thumb = _thumbs[i];
            var center = CenterPoint(rail, GetThumbValue(i));
            var size = thumb.DesiredSize;
            thumb.Arrange(new Rect(center.X - size.Width / 2, center.Y - size.Height / 2, size.Width, size.Height));
        }

        if (_marksElement is not null)
        {
            _marksElement.Arrange(new Rect(arrangeSize));
            ArrangeMarks(_marksElement, arrangeSize, start, end);
        }
        return arrangeSize;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (TemplatedParent is not Slider)
        {
            ValidateDrag(this, property);
            if (property == MinimumProperty || property == MaximumProperty)
            {
                if (property == MinimumProperty)
                {
                    CoerceValue(MaximumProperty);
                }
                CoerceValue(ValueProperty);
                if (!IsInitialized)
                {
                    CoerceValue(RangeValuesProperty);
                }
                else if (RangeValues is { Count: >= 2 } values && (values[0] < Minimum || values[^1] > Maximum))
                {
                    SetCurrentValue(RangeValuesProperty, SliderRangeMath.NormalizeRangeValues(values, Minimum, Maximum));
                }
            }
        }
        if (property == OrientationProperty)
        {
            UpdatePseudoClasses(Orientation);
        }
        else if (property == RangeValuesProperty || property == IsRangeModeProperty || property == DisabledHandleIndicesProperty)
        {
            if (this.IsAttachedToVisualTree() && (property != RangeValuesProperty ||
                (IsRangeMode && _thumbs.Count != (RangeValues?.Count ?? 2))))
            {
                SyncHandles();
            }
        }
        else if (property == IsIncludedProperty)
        {
            foreach (var (element, _) in _trackSegmentElements)
            {
                element.IsVisible = IsIncluded;
            }
        }

        if (property == MarksProperty || property == MarkLabelFontSizeProperty ||
            property == MarkLabelFontFamilyProperty || property == MarkLabelBrushProperty ||
            property == FlowDirectionProperty || property == IsEffectivelyEnabledProperty)
        {
            _labels = null;
            _markLabelSize = default;
            if (Marks is { Count: > 0 } || property == MarksProperty)
            {
                InvalidateMeasure();
                InvalidateArrange();
            }
        }
    }

    private void HandleInput(RawInputEventArgs args)
    {
        if (args is RawPointerEventArgs { Type: RawPointerEventType.LeftButtonDown or
                RawPointerEventType.RightButtonDown or RawPointerEventType.MiddleButtonDown or
                RawPointerEventType.XButton1Down or RawPointerEventType.XButton2Down } pointer &&
            FocusedThumb is { } thumb && this.TryGetInputPosition(pointer, out var position) &&
            !_railRect.Contains(position) && !thumb.Bounds.Contains(position))
        {
            TopLevel.GetTopLevel(this)?.FocusManager?.Focus(null);
        }
    }

    internal static IReadOnlyList<int>? CoerceDisabledHandleIndices(AvaloniaObject sender, IReadOnlyList<int>? indices)
    {
        if (indices is null or { Count: 0 })
        {
            return null;
        }

        var snapshot = indices.Distinct().Order().ToImmutableArray();
        var previous = sender.GetValue(DisabledHandleIndicesProperty);
        return previous is not null && previous.SequenceEqual(snapshot) ? previous : snapshot;
    }

    private void SyncHandles()
    {
        var count = IsRangeMode ? RangeValues?.Count ?? 2 : 1;
        var segments = Math.Max(1, count - 1);
        while (_trackSegmentElements.Count < segments)
        {
            AddTrackSegmentElement();
        }
        while (_trackSegmentElements.Count > segments)
        {
            var (element, binding) = _trackSegmentElements[^1];
            _trackSegmentElements.RemoveAt(_trackSegmentElements.Count - 1);
            Children.Remove(element);
            element.SetTemplatedParent(null);
            binding.Dispose();
        }

        while (_thumbs.Count > count)
        {
            var thumb = _thumbs[^1];
            _thumbs.RemoveAt(_thumbs.Count - 1);
            Children.Remove(thumb);
            thumb.SetTemplatedParent(null);
        }
        while (_thumbs.Count < count)
        {
            var thumb = new SliderThumb { HandleIndex = _thumbs.Count };
            thumb.SetTemplatedParent(TemplatedParent ?? this);
            thumb.Classes.Add(SliderSemanticParts.HandleClass);
            _thumbs.Add(thumb);
            Children.Add(thumb);
            if (TemplatedParent is Slider slider)
            {
                slider.ConfigureThumb(thumb);
            }
        }

        for (var i = 0; i < count; i++)
        {
            var enabled = !IsRangeMode || !SliderRangeMath.IsHandleDisabled(DisabledHandleIndices, i);
            if (_thumbs[i].IsEnabled != enabled)
            {
                _thumbs[i].IsEnabled = enabled;
            }
        }
    }

    private void AddTrackSegmentElement()
    {
        var segment = new Border { IsHitTestVisible = false, IsVisible = IsIncluded };
        segment.SetTemplatedParent(TemplatedParent ?? this);
        segment.Classes.Add(SliderSemanticParts.TrackClass);
        // Each gap has a runtime lifetime. Bind to the animated track brush at template priority so
        // SliderTrackStyle can still override it. SyncHandles disposes the binding when that gap disappears.
        var binding = segment.Bind(Border.BackgroundProperty, this.GetObservable(SegmentBrushProperty),
            BindingPriority.Template);
        Children.Add(segment);
        _trackSegmentElements.Add((segment, binding));
    }

    private static void ArrangeBar(Border? bar, Rect bounds, CornerRadius radius)
    {
        if (bar is not null)
        {
            if (bar.CornerRadius != radius)
            {
                bar.SetValue(Border.CornerRadiusProperty, radius, BindingPriority.Template);
            }
            bar.Arrange(bounds);
        }
    }

    private double PositionRatio(double value)
    {
        var ratio = SliderRangeMath.ValueToRatio(value, Minimum, Maximum);
        return IsDirectionReversed ? 1 - ratio : ratio;
    }

    private Rect Segment(Rect rail, double from, double to) =>
        SliderRangeMath.CreateSegmentRect(rail, Orientation, PositionRatio(from), PositionRatio(to));

    private Point CenterPoint(Rect rail, double value)
    {
        var ratio = PositionRatio(value);
        return Orientation == Orientation.Horizontal
            ? new Point(rail.X + rail.Width * ratio, rail.Center.Y)
            : new Point(rail.Center.X, rail.Y + rail.Height * (1 - ratio));
    }

    private Rect GetRailRect(Size size)
    {
        var thumbSize = GetThumbSize();
        if (Orientation == Orientation.Horizontal)
        {
            var offsetX = thumbSize / 2;
            var offsetY = Marks?.Count > 0
                ? Math.Max(Padding.Top, (thumbSize - RailSize) / 2)
                : (size.Height - RailSize) / 2;
            return new Rect(new Point(offsetX, offsetY),
                new Size(Math.Max(0, size.Width - thumbSize), RailSize));
        }

        var offsetXVertical = Marks?.Count > 0
            ? Math.Max(Padding.Left, (thumbSize - RailSize) / 2)
            : (size.Width - RailSize) / 2;
        var offsetYVertical = thumbSize / 2;
        return new Rect(new Point(offsetXVertical, offsetYVertical),
            new Size(RailSize, Math.Max(0, size.Height - thumbSize)));
    }

    private double GetThumbSize()
    {
        if (_thumbs.Count > 0)
        {
            var desired = Orientation == Orientation.Horizontal
                ? _thumbs[0].DesiredSize.Width
                : _thumbs[0].DesiredSize.Height;
            if (desired > 0)
            {
                return desired;
            }

            var explicitSize = Orientation == Orientation.Horizontal ? _thumbs[0].Width : _thumbs[0].Height;
            if (explicitSize > 0 && !double.IsNaN(explicitSize))
            {
                return explicitSize;
            }
        }

        return TrackSize;
    }

    private void UpdatePseudoClasses(Orientation o)
    {
        PseudoClasses.Set(StdPseudoClass.Vertical, o == Orientation.Vertical);
        PseudoClasses.Set(StdPseudoClass.Horizontal, o == Orientation.Horizontal);
    }

    private void MeasureLabels()
    {
        var marks = Marks!;
        _labels = new(marks.Count);
        var width = 0d;
        var height = 0d;
        foreach (var mark in marks)
        {
            if (!double.IsFinite(mark.Value))
            {
                continue;
            }
            var typeface = new Typeface(MarkLabelFontFamily, mark.LabelFontStyle, mark.LabelFontWeight);
            var text = new FormattedText(mark.Label, CultureInfo.CurrentUICulture, FlowDirection,
                typeface, MarkLabelFontSize, IsEffectivelyEnabled ? mark.LabelBrush ?? MarkLabelBrush : MarkLabelBrush);
            _labels.Add((mark, text));
            width = Math.Max(width, text.Width);
            height = Math.Max(height, text.Height);
        }
        _markLabelSize = new Size(width, height);
    }

    private void ArrangeMarks(SliderMarksElement layer, Size size, double start, double end)
    {
        if (_labels is null && !IsDotsVisible && layer.Dots.Count == 0 && layer.Labels.Count == 0)
        {
            return;
        }

        layer.Dots.Clear();
        layer.Labels.Clear();
        var frequency = TickFrequency;
        if (IsDotsVisible && frequency > 0 && double.IsFinite(frequency))
        {
            var count = (Maximum - Minimum) / frequency;
            var length = Orientation == Orientation.Horizontal ? _railRect.Width : _railRect.Height;
            if (double.IsFinite(count) && count >= 0)
            {
                var stride = Math.Max(1, Math.Ceiling(count / Math.Max(1, length)));
                for (var index = 0d; index < count; index += stride)
                {
                    var value = Minimum + index * frequency;
                    layer.Dots.Add((CenterPoint(_railRect, value), IsActive(value)));
                }
                layer.Dots.Add((CenterPoint(_railRect, Maximum), IsActive(Maximum)));
            }
        }

        if (_labels is not null)
        {
            var thumb = GetThumbSize();
            foreach (var (mark, text) in _labels)
            {
                if (mark.Value < Minimum || mark.Value > Maximum)
                {
                    continue;
                }

                var center = CenterPoint(_railRect, mark.Value);
                layer.Dots.Add((center, IsActive(mark.Value)));
                var x = Orientation == Orientation.Horizontal ? center.X - text.Width / 2 : center.X + thumb / 2;
                var y = Orientation == Orientation.Horizontal ? center.Y + thumb / 4 : center.Y - text.Height / 2;
                var bounds = new Rect(Math.Clamp(x, 0, Math.Max(0, size.Width - text.Width)),
                    Math.Clamp(y, 0, Math.Max(0, size.Height - text.Height)), text.Width, text.Height);
                layer.Labels.Add((bounds, mark, text));
            }
        }

        layer.InvalidateVisual();

        bool IsActive(double value) => IsIncluded &&
            MathUtils.GreaterThanOrClose(value, start) && MathUtils.LessThanOrClose(value, end);
    }
}
