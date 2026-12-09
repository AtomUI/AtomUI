using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Animations;

/// <summary>
/// Which edge an <see cref="EdgeSlideMotion" /> slides from.
/// </summary>
public enum EdgeSlideAxis
{
    /// <summary>
    /// The side the placement names: left or right for a side or corner placement, top or bottom for a centered one,
    /// like a drawer or an antd notification.
    /// </summary>
    Side,

    /// <summary>
    /// The top or the bottom, from the vertical part of the placement, also for a corner placement, like a toast that
    /// raises from the top or the bottom of the screen.
    /// </summary>
    Vertical
}

/// <summary>
/// Slides the target in from, or out to, the edge its placement points to, while its opacity moves between
/// <see cref="FromOpacity" /> and the base opacity. Drawers, toasts and notifications of a design language use it with
/// their own timing.
/// </summary>
/// <remarks>
/// The owner resolves the definition through <see cref="Resolve" /> with the placement of the target:
/// <see cref="PlacementMode.Left" />, <see cref="PlacementMode.Right" />, <see cref="PlacementMode.Top" /> and
/// <see cref="PlacementMode.Bottom" /> for a side, the <c>EdgeAligned</c> modes for a corner. Played without that step
/// the motion slides from the bottom.
/// </remarks>
public sealed class EdgeSlideMotion : AbstractMotion, IPlacementAwareMotion
{
    private Direction _edge = Direction.Bottom;

    /// <summary>
    /// <see langword="true" /> when the target slides in, <see langword="false" /> when it slides out.
    /// </summary>
    public bool IsEntering { get; set; }

    /// <summary>
    /// How the edge is chosen from the placement. The default is <see cref="EdgeSlideAxis.Side" />.
    /// </summary>
    public EdgeSlideAxis Axis { get; set; }

    /// <summary>
    /// The distance the target travels in device-independent pixels, or <see langword="null" /> for its full size along
    /// the direction of travel, so that it starts or ends just outside its edge. The default is
    /// <see langword="null" />.
    /// </summary>
    public double? Offset { get; set; }

    /// <summary>
    /// The opacity at the outer end of the travel; 1 keeps the target opaque. The default is 0.
    /// </summary>
    public double FromOpacity { get; set; }

    /// <summary>
    /// Whether a placement names a screen edge rather than a side in the flow direction. A right-to-left target draws
    /// its content mirrored, so the left and right edges are swapped to keep the travel on the screen edge, as for
    /// notifications. The default is <see langword="false" />.
    /// </summary>
    public bool MirrorsForRightToLeft { get; set; }

    /// <summary>
    /// Returns a copy that slides from the edge of <see cref="PlacementMotionContext.Placement" />.
    /// </summary>
    public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin)
    {
        var edge = Axis == EdgeSlideAxis.Vertical ? VerticalEdge(geometry.Placement) : SideEdge(geometry.Placement);
        if (MirrorsForRightToLeft && geometry.FlowDirection == FlowDirection.RightToLeft)
        {
            edge = edge switch
            {
                Direction.Left => Direction.Right,
                Direction.Right => Direction.Left,
                _ => edge
            };
        }

        var resolved = (EdgeSlideMotion)MemberwiseClone();
        resolved._edge  = edge;
        resolved.Origin = Origin ?? retainedOrigin;
        return resolved;
    }

    /// <summary>
    /// Declares a translation from the edge to the final position, or back, and the opacity channel.
    /// </summary>
    protected override void Build(MotionBuilder builder, in MotionContext context)
    {
        var horizontal = _edge is Direction.Left or Direction.Right;
        var distance = Offset ?? (horizontal ? context.TargetSize.Width : context.TargetSize.Height);
        var outside = _edge is Direction.Left or Direction.Top ? -distance : distance;
        var translation = horizontal ? builder.TranslateX : builder.TranslateY;
        if (IsEntering)
        {
            translation.From(outside).To(0);
            builder.Opacity.From(FromOpacity).To(context.BaseOpacity);
        }
        else
        {
            translation.FromCurrent().To(outside);
            builder.Opacity.FromCurrent().To(FromOpacity);
        }
    }

    private static Direction SideEdge(PlacementMode placement) => placement switch
    {
        PlacementMode.Left or PlacementMode.LeftEdgeAlignedTop or PlacementMode.LeftEdgeAlignedBottom or
            PlacementMode.TopEdgeAlignedLeft or PlacementMode.BottomEdgeAlignedLeft => Direction.Left,
        PlacementMode.Right or PlacementMode.RightEdgeAlignedTop or PlacementMode.RightEdgeAlignedBottom or
            PlacementMode.TopEdgeAlignedRight or PlacementMode.BottomEdgeAlignedRight => Direction.Right,
        PlacementMode.Top => Direction.Top,
        _ => Direction.Bottom
    };

    private static Direction VerticalEdge(PlacementMode placement) => placement switch
    {
        PlacementMode.Top or PlacementMode.TopEdgeAlignedLeft or PlacementMode.TopEdgeAlignedRight or
            PlacementMode.LeftEdgeAlignedTop or PlacementMode.RightEdgeAlignedTop => Direction.Top,
        _ => Direction.Bottom
    };
}
