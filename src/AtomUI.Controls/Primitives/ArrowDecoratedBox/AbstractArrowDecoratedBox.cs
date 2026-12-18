using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using AtomUI.Media;
using AtomUI.Reflection;
using Avalonia.Media;

namespace AtomUI.Controls;

/// <summary>
/// Names the edge of an arrow decorated box that carries the arrow, and so the side of the box where the target
/// element lies: <see cref="Top" /> puts the arrow on the top edge, for a box shown below the target.
/// </summary>
public enum ArrowPosition
{
    /// <summary>
    /// The arrow sits in the middle of the bottom edge.
    /// </summary>
    Bottom,

    /// <summary>
    /// The arrow sits in the middle of the right edge.
    /// </summary>
    Right,

    /// <summary>
    /// The arrow sits in the middle of the left edge.
    /// </summary>
    Left,

    /// <summary>
    /// The arrow sits in the middle of the top edge.
    /// </summary>
    Top,

    /// <summary>
    /// The arrow sits on the top edge, toward its left end; the box lies below the target, with the left edges
    /// aligned.
    /// </summary>
    TopEdgeAlignedLeft,

    /// <summary>
    /// The arrow sits on the top edge, toward its right end; the box lies below the target, with the right edges
    /// aligned.
    /// </summary>
    TopEdgeAlignedRight,

    /// <summary>
    /// The arrow sits on the bottom edge, toward its left end; the box lies above the target, with the left edges
    /// aligned.
    /// </summary>
    BottomEdgeAlignedLeft,

    /// <summary>
    /// The arrow sits on the bottom edge, toward its right end; the box lies above the target, with the right edges
    /// aligned.
    /// </summary>
    BottomEdgeAlignedRight,

    /// <summary>
    /// The arrow sits on the left edge, toward its top end; the box lies to the right of the target, with the top
    /// edges aligned.
    /// </summary>
    LeftEdgeAlignedTop,

    /// <summary>
    /// The arrow sits on the left edge, toward its bottom end; the box lies to the right of the target, with the
    /// bottom edges aligned.
    /// </summary>
    LeftEdgeAlignedBottom,

    /// <summary>
    /// The arrow sits on the right edge, toward its top end; the box lies to the left of the target, with the top
    /// edges aligned.
    /// </summary>
    RightEdgeAlignedTop,

    /// <summary>
    /// The arrow sits on the right edge, toward its bottom end; the box lies to the left of the target, with the
    /// bottom edges aligned.
    /// </summary>
    RightEdgeAlignedBottom
}

/// <summary>
/// A content box with an arrow on one of its edges: the body of popups such as tooltips and menus. It places the
/// arrow from <see cref="ArrowPosition" /> and <see cref="ArrowAnchorOffset" />, draws one outline around content
/// box and arrow while the box has a border, and supplies the rect, corner radius and background of the content
/// box for the shadow mask of the host.
/// </summary>
[TemplatePart("PART_ContentDecorator", typeof(Border))]
[TemplatePart("PART_ArrowIndicatorLayout", typeof(Control))]
[TemplatePart("PART_ArrowIndicator", typeof(ArrowIndicator))]
[PseudoClasses(BorderedPseudoClass)]
public abstract class AbstractArrowDecoratedBox : ContentControl,
                                                  IArrowAwareShadowMaskInfoProvider,
                                                  IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, bool>(nameof(IsArrowVisible), true);

    /// <summary>
    /// Identifies the <see cref="ArrowPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<ArrowPosition> ArrowPositionProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, ArrowPosition>(
            nameof(ArrowPosition));

    /// <summary>
    /// Identifies the <see cref="ArrowAnchorOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> ArrowAnchorOffsetProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, double?>(nameof(ArrowAnchorOffset));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractArrowDecoratedBox>();

    /// <summary>
    /// Identifies the read-only <see cref="ArrangedMaskBounds" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractArrowDecoratedBox, Rect> ArrangedMaskBoundsProperty =
        AvaloniaProperty.RegisterDirect<AbstractArrowDecoratedBox, Rect>(
            nameof(ArrangedMaskBounds), static box => box.ArrangedMaskBounds);

    /// <summary>
    /// Gets the last arranged body rectangle in box coordinates, excluding the arrow and outer shadow.
    /// It is empty before the first arrangement and when the template is cleared. Pending layout and
    /// render transforms alone leave this snapshot unchanged.
    /// </summary>
    public Rect ArrangedMaskBounds => _arrangedMaskBounds;

    /// <summary>
    /// Gets or sets whether the box shows its arrow. While it is <see langword="false" />, the arrow is not laid out
    /// and the outline of a bordered box leaves it out.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets the edge of the box that carries the arrow and, for the edge-aligned values, the end of the edge
    /// it sits toward. <see cref="ArrowAnchorOffset" /> replaces the position along the edge when it is set. The value
    /// moves only the arrow; where the box lies next to its target is up to the host.
    /// </summary>
    public ArrowPosition ArrowPosition
    {
        get => GetValue(ArrowPositionProperty);
        set => SetValue(ArrowPositionProperty, value);
    }

    /// <summary>
    /// Gets or sets the arrow center in device-independent units from the left or top of its edge.
    /// A null or non-finite value uses the alignment specified by <see cref="ArrowPosition" />. The arrow is then
    /// moved, if needed, so that its base stays on the straight part of the edge and clear of the rounded corners,
    /// and is centered when the straight part is shorter than the arrow.
    /// </summary>
    public double? ArrowAnchorOffset
    {
        get => GetValue(ArrowAnchorOffsetProperty);
        set => SetValue(ArrowAnchorOffsetProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the box animates its state changes. The base box plays no motion of its own; a host such
    /// as a flyout relays its own value to it. The built-in theme takes the value from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ArrowSizeProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, double>(nameof(ArrowSize));

    /// <summary>
    /// Identifies the <see cref="ArrowStrokeThickness" /> property.
    /// </summary>
    internal static readonly StyledProperty<double> ArrowStrokeThicknessProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, double>(nameof(ArrowStrokeThickness), 1.0);

    /// <summary>
    /// Identifies the <see cref="ArrowTipRadius" /> property.
    /// </summary>
    internal static readonly StyledProperty<double> ArrowTipRadiusProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, double>(nameof(ArrowTipRadius));

    /// <summary>
    /// Identifies the <see cref="ArrowBaseRadius" /> property.
    /// </summary>
    internal static readonly StyledProperty<double> ArrowBaseRadiusProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, double>(nameof(ArrowBaseRadius));

    internal static readonly DirectProperty<AbstractArrowDecoratedBox, Direction> ArrowDirectionProperty =
        AvaloniaProperty.RegisterDirect<AbstractArrowDecoratedBox, Direction>(
            nameof(ArrowDirection), box => box.ArrowDirection);

    internal static readonly StyledProperty<double> ArrowOpacityProperty =
        AvaloniaProperty.Register<AbstractArrowDecoratedBox, double>(nameof(ArrowOpacity), 1.0);

    /// <summary>
    /// Size of the arrow, in DIPs; <c>0</c> by default. The template hands it to <c>PART_ArrowIndicator</c> as its
    /// <c>ArrowSize</c>. The built-in theme takes it from the <c>ArrowSize</c> Token of the arrow decorated box and
    /// the tooltip theme from its own <c>ArrowSize</c> Token.
    /// </summary>
    internal double ArrowSize
    {
        get => GetValue(ArrowSizeProperty);
        set => SetValue(ArrowSizeProperty, value);
    }

    /// <summary>
    /// Width of the outline of the arrow indicator, in DIPs; <c>1</c> by default. The template hands it to
    /// <c>PART_ArrowIndicator</c> as its stroke thickness. The built-in theme takes it from the
    /// <c>ArrowStrokeThickness</c> Token of the arrow decorated box and the tooltip theme from its own Token of that
    /// name, which lets a tooltip show its arrow without an outline. While the box has a border, the outline of the
    /// box includes the arrow and the indicator paints nothing, so this width has no visible effect.
    /// </summary>
    internal double ArrowStrokeThickness
    {
        get => GetValue(ArrowStrokeThicknessProperty);
        set => SetValue(ArrowStrokeThicknessProperty, value);
    }

    /// <summary>
    /// Radius of the rounded tip of the arrow, in DIPs; <c>0</c> by default. The template hands it to
    /// <c>PART_ArrowIndicator</c> as its <see cref="AtomUI.Controls.ArrowIndicator.TipRadius" />. The built-in theme
    /// takes it from the <c>ArrowTipRadius</c> Token of the arrow decorated box and the tooltip theme from its own
    /// Token of that name.
    /// </summary>
    internal double ArrowTipRadius
    {
        get => GetValue(ArrowTipRadiusProperty);
        set => SetValue(ArrowTipRadiusProperty, value);
    }

    /// <summary>
    /// Radius of the arcs that join the arrow to the edge of the box, in DIPs; <c>0</c> by default. The template
    /// hands it to <c>PART_ArrowIndicator</c> as its <see cref="AtomUI.Controls.ArrowIndicator.BaseRadius" />. The
    /// built-in theme takes it from the <c>ArrowBaseRadius</c> Token of the arrow decorated box and the tooltip
    /// theme from its own Token of that name.
    /// </summary>
    internal double ArrowBaseRadius
    {
        get => GetValue(ArrowBaseRadiusProperty);
        set => SetValue(ArrowBaseRadiusProperty, value);
    }

    private Direction _arrowDirection = Direction.Bottom;

    internal Direction ArrowDirection
    {
        get => _arrowDirection;
        private set => SetAndRaise(ArrowDirectionProperty, ref _arrowDirection, value);
    }

    internal double ArrowOpacity
    {
        get => GetValue(ArrowOpacityProperty);
        set => SetValue(ArrowOpacityProperty, value);
    }

    #endregion

    /// <summary>
    /// The name under which the template of a host names its arrow decorated box. The host looks the box up by this
    /// name to reach its arrow and its shadow mask information.
    /// </summary>
    public const string ArrowDecoratorPart = "PART_ArrowDecorator";

    /// <summary>
    /// Set while <see cref="TemplatedControl.BorderThickness" /> is not zero. The box then draws its background and
    /// border itself as one outline around the content box and the arrow (no line across the arrow's base); the
    /// built-in theme hands the template's container border and arrow indicator over to that outline.
    /// </summary>
    public const string BorderedPseudoClass = ":bordered";

    #region 内部协作 API

    internal Border? ContentDecorator { get; private set; }
    internal Control? ArrowIndicatorLayoutPart { get; private set; }

    // Bounds are relative to the docking strip. Only the coordinate along its edge shares the box origin.
    internal Rect ArrowIndicatorLayoutBounds =>
        IsArrowVisible && ArrowIndicatorLayoutPart is { IsVisible: true } layout ? layout.Bounds : default;

    internal (double Start, double End) ArrowVertexPoint
    {
        get
        {
            var center = ArrowIndicatorLayoutBounds.Center;
            return ArrowDirection is Direction.Left or Direction.Right
                ? (center.Y, Bounds.Height - center.Y)
                : (center.X, Bounds.Width - center.X);
        }
    }

    #endregion

    private Rect _arrangedMaskBounds;
    private bool _isMaskLayoutComplete;
    private ArrowIndicator? _arrowIndicator;
    private StreamGeometry? _outlineGeometry;
    private Geometry? _arrowFillGeometry;
    private OutlineShape _outlineShape;
    private IPen? _outlinePen;

    static AbstractArrowDecoratedBox()
    {
        AffectsMeasure<AbstractArrowDecoratedBox>(IsArrowVisibleProperty, ArrowDirectionProperty);
        AffectsArrange<AbstractArrowDecoratedBox>(ArrowPositionProperty, ArrowAnchorOffsetProperty,
            CornerRadiusProperty, BorderThicknessProperty, ArrowOpacityProperty);
        AffectsRender<AbstractArrowDecoratedBox>(BackgroundProperty, BorderBrushProperty, BorderThicknessProperty);
    }

    /// <summary>
    /// Initializes the border state before the first template is applied.
    /// </summary>
    protected AbstractArrowDecoratedBox()
    {
        PseudoClasses.Set(BorderedPseudoClass, BorderThickness != default);
    }

    /// <summary>
    /// Returns the side of the box that carries the arrow; the edge-aligned values give the side of their base value.
    /// </summary>
    /// <param name="arrowPosition">
    /// The arrow position to convert.
    /// </param>
    /// <returns>
    /// The side of the box with the arrow, which is the direction the arrow points to.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="arrowPosition" /> is not a value of <see cref="AtomUI.Controls.ArrowPosition" />.
    /// </exception>
    public static Direction GetDirection(ArrowPosition arrowPosition)
    {
        return arrowPosition switch
        {
            ArrowPosition.Left or ArrowPosition.LeftEdgeAlignedTop or ArrowPosition.LeftEdgeAlignedBottom => Direction.Left,
            ArrowPosition.Right or ArrowPosition.RightEdgeAlignedTop or ArrowPosition.RightEdgeAlignedBottom => Direction.Right,
            ArrowPosition.Top or ArrowPosition.TopEdgeAlignedLeft or ArrowPosition.TopEdgeAlignedRight => Direction.Top,
            ArrowPosition.Bottom or ArrowPosition.BottomEdgeAlignedLeft or ArrowPosition.BottomEdgeAlignedRight => Direction.Bottom,
            _ => throw new ArgumentOutOfRangeException(nameof(arrowPosition), arrowPosition,
                "Invalid value for ArrowPosition")
        };
    }

    /// <summary>
    /// Returns the corner radius of the visible content surface, including any container style override.
    /// </summary>
    public CornerRadius GetMaskCornerRadius() => ContentDecorator?.CornerRadius ?? CornerRadius;

    /// <summary>
    /// Returns the background of the box for the shadow mask.
    /// </summary>
    public IBrush? GetMaskBackground() => Background;

    /// <summary>
    /// Returns the arranged body rectangle in box coordinates using current visual transforms.
    /// A pending placement change takes effect when layout moves the content.
    /// </summary>
    /// <returns>
    /// The axis-aligned bounds of the body, or an empty rectangle when the body or transform is unavailable.
    /// </returns>
    public Rect GetMaskBounds()
    {
        return TryGetCurrentMaskBounds(this, out var bounds) ? bounds : default;
    }

    /// <summary>
    /// Tries to transform the body rectangle to another visual's coordinates without forcing layout.
    /// </summary>
    /// <param name="relativeTo">
    /// The visual whose coordinate system receives the result.
    /// </param>
    /// <param name="bounds">
    /// The axis-aligned body bounds in device-independent units, or an empty rectangle on failure.
    /// </param>
    /// <returns>
    /// True when layout is complete and the transform exists, even for a zero-sized body.
    /// </returns>
    public bool TryGetMaskBounds(Visual relativeTo, out Rect bounds)
    {
        if (_isMaskLayoutComplete && IsMeasureValid && IsArrangeValid &&
            ContentDecorator is { IsMeasureValid: true, IsArrangeValid: true } &&
            relativeTo is not null and not Layoutable { IsArrangeValid: false })
        {
            return TryGetCurrentMaskBounds(relativeTo, out bounds);
        }

        bounds = default;
        return false;
    }

    // Presenters and shadow renderers also need the current geometry during their own layout.
    internal bool TryGetCurrentMaskBounds(Visual relativeTo, out Rect bounds)
    {
        if (ContentDecorator is { } body && body.TransformToVisual(relativeTo) is { } transform)
        {
            bounds = new Rect(body.Bounds.Size).TransformToAABB(transform);
            if (double.IsFinite(bounds.X) && double.IsFinite(bounds.Y) &&
                double.IsFinite(bounds.Width) && double.IsFinite(bounds.Height))
            {
                return true;
            }
        }

        bounds = default;
        return false;
    }

    /// <summary>
    /// Lets a derived class move the arrow. It runs in the arrange pass, when the arrow is visible, with the position
    /// computed from <see cref="ArrowPosition" />, before the arrow is kept clear of the rounded corners. The base
    /// implementation returns <paramref name="offset" /> unchanged.
    /// </summary>
    /// <param name="offset">
    /// The default position of the arrow layout, in the coordinates of this control.
    /// </param>
    /// <param name="finalSize">
    /// The size allotted to this control in the arrange pass.
    /// </param>
    /// <param name="arrowSize">
    /// The desired size of the arrow layout.
    /// </param>
    /// <returns>
    /// The position of the arrow layout, in the coordinates of this control. Its coordinate along the arrow's edge is
    /// still replaced by <see cref="ArrowAnchorOffset" /> when that is set, and clamped to the straight part of the
    /// edge.
    /// </returns>
    protected virtual Point AdjustArrowOffset(Point offset, Size finalSize, Size arrowSize)
    {
        return offset;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BorderThicknessProperty)
        {
            PseudoClasses.Set(BorderedPseudoClass, BorderThickness != default);
        }
        else if (change.Property == ArrowPositionProperty)
        {
            ArrowDirection = GetDirection(ArrowPosition);
        }
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ReleaseTemplateParts();
        if (change.OldValue is not null)
        {
            // The border and direction selectors subscribe to the box. Logical detach alone only removes
            // ordinary styles, so retire the template's own selectors while its parts are still reachable.
            foreach (var part in this.GetTemplateDescendants().ToArray())
            {
                part.ReleaseTemplatedParentTheme();
            }
        }
        base.OnTemplateChanged(change);
    }

    private void ReleaseTemplateParts()
    {
        if (ContentDecorator is not null)
        {
            ContentDecorator.PropertyChanged -= HandleContentPropertyChanged;
            ContentDecorator = null;
        }
        if (_arrowIndicator is not null)
        {
            _arrowIndicator.PropertyChanged -= HandleArrowPropertyChanged;
            _arrowIndicator = null;
        }
        ArrowIndicatorLayoutPart = null;
        _isMaskLayoutComplete = false;
        SetAndRaise(ArrangedMaskBoundsProperty, ref _arrangedMaskBounds, default);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ReleaseTemplateParts();
        ContentDecorator         = e.NameScope.Find<Border>("PART_ContentDecorator");
        ArrowIndicatorLayoutPart = e.NameScope.Find<Control>("PART_ArrowIndicatorLayout");
        _arrowIndicator          = e.NameScope.Find<ArrowIndicator>("PART_ArrowIndicator");
        if (ContentDecorator is not null)
        {
            ContentDecorator.PropertyChanged += HandleContentPropertyChanged;
        }
        if (_arrowIndicator is not null)
        {
            _arrowIndicator.PropertyChanged += HandleArrowPropertyChanged;
        }
    }

    /// <inheritdoc />
    protected override void ArrangeCore(Rect finalRect)
    {
        // Avalonia marks the box arrange-valid before the body and arrow have been arranged.
        _isMaskLayoutComplete = false;
        base.ArrangeCore(finalRect);
        if (IsVisible && IsArrangeValid && ContentDecorator is { IsArrangeValid: true } &&
            TryGetCurrentMaskBounds(this, out var bounds))
        {
            SetAndRaise(ArrangedMaskBoundsProperty, ref _arrangedMaskBounds, bounds);
            _isMaskLayoutComplete = true;
        }
    }

    /// <summary>
    /// Places the arrow once at its final offset and updates the outline after both parts have been arranged.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (IsArrowVisible && ArrowIndicatorLayoutPart is { } layout)
        {
            var arrowSize = layout.DesiredSize;
            layout.Arrange(new Rect(GetArrowOffset(size, arrowSize), arrowSize));
        }

        if (UpdateOutline())
        {
            InvalidateVisual();
        }
        return size;
    }

    /// <summary>
    /// Strokes a single outline around the content and arrow. An arrow-specific fill stays inside that stroke.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (_outlineGeometry is null)
        {
            return;
        }

        PenUtils.TryModifyOrCreate(ref _outlinePen, BorderBrush, _outlineShape.Thickness);
        var background = Background;
        if (_outlineShape.HasArrow && _arrowIndicator?.FilledColor is { } fill && !Equals(fill, background))
        {
            context.DrawGeometry(background, null, _outlineGeometry);
            _arrowFillGeometry ??= _outlineShape.Arrow.BuildGeometry(true);
            context.DrawGeometry(fill, null, _arrowFillGeometry);
            context.DrawGeometry(null, _outlinePen, _outlineGeometry);
        }
        else
        {
            context.DrawGeometry(background, _outlinePen, _outlineGeometry);
        }
    }

    #region 实现 IArrowAwareShadowMaskInfoProvider 接口

    AbstractArrowDecoratedBox IArrowAwareShadowMaskInfoProvider.GetArrowDecoratedBox() => this;

    #endregion

    private void HandleContentPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        // A semantic style may change only the inner border without changing the desired size of this box.
        if (change.Property == Border.CornerRadiusProperty)
        {
            InvalidateArrange();
        }
    }

    private void HandleArrowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ArrowIndicator.ArrowSizeProperty ||
            change.Property == ArrowIndicator.TipRadiusProperty ||
            change.Property == ArrowIndicator.BaseRadiusProperty ||
            change.Property == IsVisibleProperty)
        {
            InvalidateArrange();
        }
        else if (change.Property == ArrowIndicator.FilledColorProperty && BorderThickness != default)
        {
            InvalidateVisual();
        }
    }

    /// <summary>
    /// Rebuilds the cached outline when the box, the arrow, the radius or the border width changed. Returns whether
    /// it changed.
    /// </summary>
    private bool UpdateOutline()
    {
        var shape = ResolveOutlineShape();
        if (shape == _outlineShape)
        {
            return false;
        }

        _arrowFillGeometry = null;
        _outlineShape      = shape;
        _outlineGeometry   = shape.Thickness > 0 && shape.Box.Width > 0 && shape.Box.Height > 0
            ? BuildOutline(shape)
            : null;
        return true;
    }

    private OutlineShape ResolveOutlineShape()
    {
        var border = BorderThickness;
        if (border == default)
        {
            return default;
        }

        // A uniform border is the supported case. Non-uniform borders use the widest side.
        var thickness = Math.Max(Math.Max(border.Left, border.Right), Math.Max(border.Top, border.Bottom));
        var shape     = new OutlineShape(GetMaskBounds(), GetMaskCornerRadius(), thickness, false, default, default);
        if (IsArrowVisible && ArrowOpacity > 0 &&
            _arrowIndicator is { IsVisible: true } arrow &&
            arrow.Bounds.Width > 0 && arrow.Bounds.Height > 0 &&
            arrow.TryGetOutline(out var local) &&
            arrow.TransformToVisual(this) is { } arrowTransform)
        {
            var outline = local.Transform(arrowTransform);
            shape = shape with { HasArrow = true, Direction = ArrowDirection, Arrow = outline };
        }

        return shape;
    }

    /// <summary>
    /// Walks the content box clockwise along the center line of its border and, on the arrow's edge, out around the
    /// arrow and back, so one stroke outlines both and nothing crosses the arrow's base.
    /// </summary>
    private static StreamGeometry BuildOutline(in OutlineShape shape)
    {
        var half   = shape.Thickness / 2;
        var rect   = shape.Box.Deflate(half);
        var limit  = Math.Max(0, Math.Min(rect.Width, rect.Height) / 2);
        var radius = shape.CornerRadius;
        var tl     = Math.Clamp(radius.TopLeft - half, 0, limit);
        var tr     = Math.Clamp(radius.TopRight - half, 0, limit);
        var br     = Math.Clamp(radius.BottomRight - half, 0, limit);
        var bl     = Math.Clamp(radius.BottomLeft - half, 0, limit);
        var arrow  = shape.HasArrow ? shape.Direction : (Direction?)null;

        var geometry = new StreamGeometry();
        using var context = geometry.Open();
        context.BeginFigure(new Point(rect.Left + tl, rect.Top), true);
        if (arrow == Direction.Top)
        {
            AppendArrow(context, shape.Arrow, Direction.Top, rect.Top);
        }
        context.LineTo(new Point(rect.Right - tr, rect.Top));
        AppendCorner(context, new Point(rect.Right, rect.Top + tr), tr);
        if (arrow == Direction.Right)
        {
            AppendArrow(context, shape.Arrow, Direction.Right, rect.Right);
        }
        context.LineTo(new Point(rect.Right, rect.Bottom - br));
        AppendCorner(context, new Point(rect.Right - br, rect.Bottom), br);
        if (arrow == Direction.Bottom)
        {
            AppendArrow(context, shape.Arrow, Direction.Bottom, rect.Bottom);
        }
        context.LineTo(new Point(rect.Left + bl, rect.Bottom));
        AppendCorner(context, new Point(rect.Left, rect.Bottom - bl), bl);
        if (arrow == Direction.Left)
        {
            AppendArrow(context, shape.Arrow, Direction.Left, rect.Left);
        }
        context.LineTo(new Point(rect.Left, rect.Top + tl));
        AppendCorner(context, new Point(rect.Left + tl, rect.Top), tl);
        context.EndFigure(true);
        return geometry;
    }

    private static void AppendCorner(StreamGeometryContext context, Point end, double radius)
    {
        if (radius > 0)
        {
            context.ArcTo(end, new Size(radius, radius), 0, false, SweepDirection.Clockwise);
        }
    }

    private static void AppendArrow(StreamGeometryContext context, in ArrowOutline arrow, Direction edge, double edgeLine)
    {
        var horizontal = edge is Direction.Top or Direction.Bottom;
        // The base points move onto the border's center line: along the sides for a sharp base, straight across for a
        // flared one (its arcs leave the edge tangentially).
        var start = OnEdgeLine(arrow.BaseStart, arrow.BaseRadius > 0 ? null : arrow.TipStart, horizontal, edgeLine);
        var end   = OnEdgeLine(arrow.BaseEnd, arrow.BaseRadius > 0 ? null : arrow.TipEnd, horizontal, edgeLine);
        // Clockwise: left to right on top, top to bottom on the right, right to left at the bottom, bottom to top on
        // the left. The layout transform of the arrow can hand the points over in either order.
        var reversed = edge switch
        {
            Direction.Top => start.X > end.X,
            Direction.Right => start.Y > end.Y,
            Direction.Bottom => start.X < end.X,
            _ => start.Y < end.Y
        };

        context.LineTo(reversed ? end : start);
        arrow.AppendSides(context, reversed, reversed ? start : end);
    }

    private static Point OnEdgeLine(Point basePoint, Point? sidePoint, bool horizontal, double edgeLine)
    {
        if (sidePoint is not { } side)
        {
            return horizontal ? basePoint.WithY(edgeLine) : basePoint.WithX(edgeLine);
        }

        var from = horizontal ? basePoint.Y : basePoint.X;
        var to   = horizontal ? side.Y : side.X;
        if (Math.Abs(to - from) < double.Epsilon)
        {
            return basePoint;
        }

        var t = (edgeLine - from) / (to - from);
        return basePoint + (side - basePoint) * t;
    }

    private readonly record struct OutlineShape(
        Rect Box,
        CornerRadius CornerRadius,
        double Thickness,
        bool HasArrow,
        Direction Direction,
        ArrowOutline Arrow);

    private Point GetArrowOffset(Size finalSize, Size arrowSize)
    {
        var direction  = ArrowDirection;
        var horizontal = direction is Direction.Top or Direction.Bottom;
        var edge       = horizontal ? finalSize.Width : finalSize.Height;
        var extent     = horizontal ? arrowSize.Width : arrowSize.Height;
        // On a short vertical edge, inset the arrow by its depth instead of its full base width.
        var inset = !horizontal && edge < extent * 4 ? arrowSize.Width : extent;
        var start = ArrowPosition switch
        {
            ArrowPosition.TopEdgeAlignedLeft or ArrowPosition.BottomEdgeAlignedLeft or
                ArrowPosition.LeftEdgeAlignedTop or ArrowPosition.RightEdgeAlignedTop => inset,
            ArrowPosition.TopEdgeAlignedRight or ArrowPosition.BottomEdgeAlignedRight or
                ArrowPosition.LeftEdgeAlignedBottom or ArrowPosition.RightEdgeAlignedBottom => edge - extent - inset,
            _ => (edge - extent) / 2
        };

        // Overlap the body by half a DIP so antialiasing cannot open a seam at the base.
        var overlap = direction is Direction.Top or Direction.Left ? 0.5 : -0.5;
        var offset = horizontal ? new Point(start, overlap) : new Point(overlap, start);
        offset = AdjustArrowOffset(offset, finalSize, arrowSize);
        start = ArrowAnchorOffset is { } center && double.IsFinite(center)
            ? center - extent / 2
            : horizontal ? offset.X : offset.Y;

        var radius = GetMaskCornerRadius();
        var (first, last) = direction switch
        {
            Direction.Top => (radius.TopLeft, radius.TopRight),
            Direction.Bottom => (radius.BottomLeft, radius.BottomRight),
            Direction.Left => (radius.TopLeft, radius.BottomLeft),
            _ => (radius.TopRight, radius.BottomRight)
        };
        var min = Math.Max(0, first);
        var max = edge - extent - Math.Max(0, last);
        start = min <= max ? Math.Clamp(start, min, max) : (edge - extent) / 2;
        return horizontal ? offset.WithX(start) : offset.WithY(start);
    }
}
