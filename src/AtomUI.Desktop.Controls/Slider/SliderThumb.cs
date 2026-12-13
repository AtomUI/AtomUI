using AtomUI.Theme;
using AtomUI.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The draggable handle of a <see cref="Slider" />, created by the slider track.
/// <see cref="Render" /> paints the handle as a circle by default or as a rounded rectangle when
/// <see cref="ThumbCornerRadius" /> is set, with its border and outline ring. A pointer drag on the thumb is
/// reported through the <see cref="DragStarted" />, <see cref="DragDelta" /> and <see cref="DragCompleted" />
/// events, which bubble up to the slider.
/// </summary>
[PseudoClasses(StdPseudoClass.Pressed)]
// A Token-owner transparent part: the thumb is created by the Slider track only, so its theme reads the Slider
// TokenResource and its Token-declared transitions resolve to the Slider through the inherited owner.
[TokenOwnerTransparent]
public class SliderThumb : AtomUI.Controls.Primitives.Thumb
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OutlineBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> OutlineBrushProperty =
        AvaloniaProperty.Register<SliderThumb, IBrush?>(nameof(OutlineBrush));

    /// <summary>
    /// Identifies the <see cref="OutlineThickness" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> OutlineThicknessProperty =
        AvaloniaProperty.Register<SliderThumb, Thickness>(nameof(OutlineThickness));

    /// <summary>
    /// Identifies the <see cref="ThumbCircleSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ThumbCircleSizeProperty =
        AvaloniaProperty.Register<SliderThumb, double>(nameof(ThumbCircleSize));

    /// <summary>
    /// Identifies the <see cref="ThumbCornerRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<CornerRadius?> ThumbCornerRadiusProperty =
        AvaloniaProperty.Register<SliderThumb, CornerRadius?>(nameof(ThumbCornerRadius));

    /// <summary>
    /// Brush of the ring that <see cref="Render(DrawingContext)" /> draws around the thumb, outside the border
    /// stroke; <see langword="null" />, the default, draws no ring. The handle style of the slider sets it.
    /// </summary>
    public IBrush? OutlineBrush
    {
        get => GetValue(OutlineBrushProperty);
        set => SetValue(OutlineBrushProperty, value);
    }

    /// <summary>
    /// Width of the outline ring around the thumb, in device-independent pixels; only the left value is used.
    /// The handle style of the slider sets it.
    /// </summary>
    public Thickness OutlineThickness
    {
        get => GetValue(OutlineThicknessProperty);
        set => SetValue(OutlineThicknessProperty, value);
    }

    /// <summary>
    /// Diameter or side length of the thumb interior, in device-independent pixels, before adding border and
    /// outline widths.
    /// </summary>
    public double ThumbCircleSize
    {
        get => GetValue(ThumbCircleSizeProperty);
        set => SetValue(ThumbCircleSizeProperty, value);
    }

    /// <summary>
    /// Corner radius of the thumb, or <see langword="null" /> to paint the default circular handle.
    /// </summary>
    public CornerRadius? ThumbCornerRadius
    {
        get => GetValue(ThumbCornerRadiusProperty);
        set => SetValue(ThumbCornerRadiusProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SliderThumb>();

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    internal int HandleIndex { get; init; }

    private IPen? _circlePen;
    private IPen? _outlinePen;

    static SliderThumb()
    {
        AffectsRender<SliderThumb>(BackgroundProperty,
            ThumbCircleSizeProperty,
            ThumbCornerRadiusProperty,
            OutlineThicknessProperty,
            BorderThicknessProperty,
            OutlineBrushProperty,
            BorderBrushProperty);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SliderThumbAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (IsEffectivelyEnabled && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            base.OnPointerPressed(e);
        }
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var centerPos    = new Point(Bounds.Width / 2, Bounds.Height / 2);
        var borderWidth  = BorderThickness.Left;
        var outlineWidth = OutlineThickness.Left;
        PenUtils.TryModifyOrCreate(ref _circlePen, BorderBrush, borderWidth);
        PenUtils.TryModifyOrCreate(ref _outlinePen, OutlineBrush, outlineWidth);

        if (ThumbCornerRadius is { } thumbCornerRadius)
        {
            var thumbSpan = ThumbCircleSize + borderWidth;
            var thumbRect = new Rect(
                centerPos.X - thumbSpan / 2,
                centerPos.Y - thumbSpan / 2,
                thumbSpan,
                thumbSpan);
            var clampedRadius = CornerRadiusUtils.ClampToSize(thumbCornerRadius, thumbRect.Width, thumbRect.Height);
            context.DrawRectangle(Background, _circlePen, new RoundedRect(thumbRect, clampedRadius));

            if (outlineWidth > 0 && _outlinePen is not null)
            {
                var outlineOffset = outlineWidth / 2;
                var outlineRect   = thumbRect.Inflate(outlineOffset);
                var outlineRadius = CornerRadiusUtils.ClampToSize(
                    new CornerRadius(
                        clampedRadius.TopLeft > 0 ? clampedRadius.TopLeft + outlineOffset : 0,
                        clampedRadius.TopRight > 0 ? clampedRadius.TopRight + outlineOffset : 0,
                        clampedRadius.BottomRight > 0 ? clampedRadius.BottomRight + outlineOffset : 0,
                        clampedRadius.BottomLeft > 0 ? clampedRadius.BottomLeft + outlineOffset : 0),
                    outlineRect.Width,
                    outlineRect.Height);
                context.DrawRectangle(null, _outlinePen, new RoundedRect(outlineRect, outlineRadius));
            }
            return;
        }

        // The thumb circle.
        var thumbCircleRadius = ThumbCircleSize / 2 + borderWidth / 2;
        context.DrawEllipse(Background, _circlePen, centerPos, thumbCircleRadius, thumbCircleRadius);
        // The outline ring.
        var outlinePenRadius = ThumbCircleSize / 2 + borderWidth / 2 + outlineWidth / 2;
        context.DrawEllipse(null, _outlinePen, centerPos, outlinePenRadius, outlinePenRadius);
    }
}
