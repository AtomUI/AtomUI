using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Stateless theme defaults. Definitions never retain a popup or owner.
/// </summary>
internal static class PopupMotionDefaults
{
    public static AbstractMotion SelectOpen => new SlideIn(GetSelectDirection);
    public static AbstractMotion SelectClose => new SlideOut(GetSelectDirection);
    public static AbstractMotion DropdownOpen => new SlideIn(GetDirection);
    public static AbstractMotion DropdownClose => new SlideOut(GetDirection);
    public static AbstractMotion HorizontalMenuOpen => new SlideIn(GetHorizontalMenuDirection);
    public static AbstractMotion HorizontalMenuClose => new SlideOut(GetHorizontalMenuDirection);
    public static AbstractMotion MenuOpen => new ZoomIn(GetMenuOrigin);
    public static AbstractMotion MenuClose => new ZoomOut(GetMenuOrigin);
    public static AbstractMotion NavigationMenuOpen => new NavigationMenuIn();
    public static AbstractMotion NavigationMenuClose => new NavigationMenuOut();
    public static AbstractMotion PopoverOpen => new ZoomIn(GetPopoverOrigin) { RequiresPositionedAnchorForEntry = true };
    public static AbstractMotion PopoverClose => new ZoomOut(GetPopoverOrigin);
    public static AbstractMotion TooltipOpen => new ZoomIn(GetTooltipOrigin) { RequiresPositionedAnchorForEntry = true };
    public static AbstractMotion TooltipClose => new ZoomOut(GetTooltipOrigin);

    internal static AbstractMotion? CreateForSlot(MotionSlot slot) => slot switch
    {
        MotionSlot.SelectOpen => SelectOpen,
        MotionSlot.SelectClose => SelectClose,
        MotionSlot.DropdownOpen => DropdownOpen,
        MotionSlot.DropdownClose => DropdownClose,
        MotionSlot.SubMenuOpen => MenuOpen,
        MotionSlot.SubMenuClose => MenuClose,
        MotionSlot.HorizontalMenuOpen => HorizontalMenuOpen,
        MotionSlot.HorizontalMenuClose => HorizontalMenuClose,
        MotionSlot.NavigationMenuOpen => NavigationMenuOpen,
        MotionSlot.NavigationMenuClose => NavigationMenuClose,
        MotionSlot.PopoverOpen => PopoverOpen,
        MotionSlot.PopoverClose => PopoverClose,
        MotionSlot.TooltipOpen => TooltipOpen,
        MotionSlot.TooltipClose => TooltipClose,
        MotionSlot.InlineExpand => new ExpandMotion(),
        MotionSlot.InlineCollapse => new CollapseMotion(),
        _ => DefaultComponentMotions.Create(slot)
    };

    private static Direction GetSelectDirection(PlacementMotionContext geometry) =>
        GetDirection(geometry) is Direction.Top ? Direction.Top : Direction.Bottom;

    // A horizontal menu opens below its row; a popup that had no room there and flipped above grows upward instead.
    private static Direction GetHorizontalMenuDirection(PlacementMotionContext geometry) =>
        PopupUtils.FlipDirection(Direction.Bottom, geometry.HorizontalFlipped, geometry.VerticalFlipped);

    private static Point GetPopoverOrigin(PlacementMotionContext geometry) => GetAlignedOrigin(geometry, geometry.SurfaceCornerRadius);
    private static Point GetTooltipOrigin(PlacementMotionContext geometry) => GetAlignedOrigin(geometry, geometry.SurfaceCornerRadius);

    // The origin is the corner or edge of the surface that faces the anchor. It is chosen from the requested placement
    // and moved to the opposite side on each axis the positioner flipped, so a popup moved away from a window or screen
    // edge still grows out of its anchor. A right-to-left surface is mirrored as a whole, so its coordinates already
    // follow the logical placement and need no mirroring here.
    private static Point GetMenuOrigin(PlacementMotionContext geometry)
    {
        var point = geometry.IsRootMenu ? new Point(0, 0) : geometry.Placement switch
        {
            PlacementMode.RightEdgeAlignedTop or PlacementMode.BottomEdgeAlignedLeft => new Point(0, 0),
            PlacementMode.LeftEdgeAlignedTop or PlacementMode.BottomEdgeAlignedRight => new Point(1, 0),
            PlacementMode.LeftEdgeAlignedBottom or PlacementMode.TopEdgeAlignedRight => new Point(1, 1),
            PlacementMode.RightEdgeAlignedBottom or PlacementMode.TopEdgeAlignedLeft => new Point(0, 1),
            PlacementMode.Bottom => new Point(.5, 0),
            PlacementMode.Top => new Point(.5, 1),
            PlacementMode.Right => new Point(0, .5),
            PlacementMode.Left => new Point(1, .5),
            _ => new Point(.5, .5)
        };
        point = new Point(geometry.HorizontalFlipped ? 1 - point.X : point.X,
            geometry.VerticalFlipped ? 1 - point.Y : point.Y);
        return ToSurface(point, geometry.ContentBounds);
    }

    // The side of the anchor the popup takes: the requested side, flipped on each axis the positioner flipped. The
    // surface of a right-to-left popup is mirrored as a whole, so the logical side is the one to slide from.
    private static Direction GetDirection(PlacementMotionContext geometry)
    {
        var direction = PopupUtils.IsCanonicalAnchorPlacementMode(geometry.Placement)
            ? PopupUtils.GetDirection(geometry.Placement) : Direction.Bottom;
        return PopupUtils.FlipDirection(direction, geometry.HorizontalFlipped, geometry.VerticalFlipped);
    }

    private static AbstractMotion CreateSlide(Direction direction, bool entering, Rect bounds)
    {
        (AbstractMotion motion, Point point) = (direction, entering) switch
        {
            (Direction.Top, true) => (new SlideDownInMotion(), new Point(1, 1)),
            (Direction.Top, false) => (new SlideDownOutMotion(), new Point(1, 1)),
            (Direction.Right, true) => (new SlideLeftInMotion(), new Point(0, 0)),
            (Direction.Right, false) => (new SlideLeftOutMotion(), new Point(0, 0)),
            (Direction.Left, true) => (new SlideRightInMotion(), new Point(1, 0)),
            (Direction.Left, false) => (new SlideRightOutMotion(), new Point(1, 0)),
            (_, true) => ((AbstractMotion)new SlideUpInMotion(), new Point(0, 0)),
            _ => (new SlideUpOutMotion(), new Point(0, 0))
        };
        motion.Origin = new RelativePoint(ToSurface(point, bounds), RelativeUnit.Absolute);
        return motion;
    }

    private static Point GetAlignedOrigin(PlacementMotionContext geometry, double radius)
    {
        var bounds = geometry.ContentBounds;
        var point = bounds.Center;
        if (geometry.HasAlignment)
        {
            var anchor = geometry.AnchorBounds;
            var x = (Math.Max(anchor.Left, bounds.Left) + Math.Min(anchor.Right, bounds.Right)) / 2;
            var y = (Math.Max(anchor.Top, bounds.Top) + Math.Min(anchor.Bottom, bounds.Bottom)) / 2;
            var offset = radius > 12 ? radius + 2 : 12;
            if (geometry.Placement is PlacementMode.TopEdgeAlignedLeft or PlacementMode.BottomEdgeAlignedLeft)
            {
                x = geometry.HorizontalFlipped ? bounds.Right - offset : bounds.Left + offset;
            }
            else if (geometry.Placement is PlacementMode.TopEdgeAlignedRight or PlacementMode.BottomEdgeAlignedRight)
            {
                x = geometry.HorizontalFlipped ? bounds.Left + offset : bounds.Right - offset;
            }
            point = new Point(x, y);
        }
        return point;
    }

    private static Point ToSurface(Point point, Rect bounds) => new(bounds.X + point.X * bounds.Width, bounds.Y + point.Y * bounds.Height);
    private static AbstractMotion Configure(AbstractMotion source, AbstractMotion result, RelativePoint? retainedOrigin)
    {
        result.Origin = source.Origin ?? retainedOrigin ?? result.Origin;
        result.Duration = source.Duration;
        result.DurationToken = source.DurationToken;
        result.Delay = source.Delay;
        result.Easing = source.Easing;
        result.EasingToken = source.EasingToken;
        result.FillMode = source.FillMode;
        return result;
    }

    // These definitions inherit the normal built-in Build behavior. Only Popup
    // invokes their layout preparation capability; no target, observer, task or
    // request state can be retained by a theme definition or its static factory.
    private sealed class SlideIn(Func<PlacementMotionContext, Direction> direction) : SlideUpInMotion, IPlacementAwareMotion, ITemplate
    {
        object ITemplate.Build() => Configure(this, new SlideIn(direction), null);

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin) =>
            Configure(this, CreateSlide(direction(geometry), true, geometry.ContentBounds), retainedOrigin);
    }

    private sealed class SlideOut(Func<PlacementMotionContext, Direction> direction) : SlideUpOutMotion, IPlacementAwareMotion, ITemplate
    {
        object ITemplate.Build() => Configure(this, new SlideOut(direction), null);

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin) =>
            Configure(this, CreateSlide(direction(geometry), false, geometry.ContentBounds), retainedOrigin);
    }

    private sealed class ZoomIn(Func<PlacementMotionContext, Point> origin) : ZoomBigInMotion, IPlacementAwareMotion, ITemplate
    {
        public bool RequiresPositionedAnchorForEntry { get; init; }

        object ITemplate.Build() => Configure(this,
            new ZoomIn(origin) { RequiresPositionedAnchorForEntry = RequiresPositionedAnchorForEntry }, null);

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin) =>
            Configure(this, new ZoomBigInMotion { Origin = new RelativePoint(origin(geometry), RelativeUnit.Absolute) }, retainedOrigin);
    }

    private sealed class ZoomOut(Func<PlacementMotionContext, Point> origin) : ZoomBigOutMotion, IPlacementAwareMotion, ITemplate
    {
        object ITemplate.Build() => Configure(this, new ZoomOut(origin), null);

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin) =>
            Configure(this, new ZoomBigOutMotion { Origin = new RelativePoint(origin(geometry), RelativeUnit.Absolute) }, retainedOrigin);
    }

    private sealed class NavigationMenuIn : SlideUpInMotion, IPlacementAwareMotion, ITemplate
    {
        object ITemplate.Build() => Configure(this, new NavigationMenuIn(), null);

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin) =>
            Configure(this, geometry.IsHorizontalMenu
                ? CreateSlide(GetHorizontalMenuDirection(geometry), true, geometry.ContentBounds)
                : new ZoomBigInMotion { Origin = new RelativePoint(GetMenuOrigin(geometry), RelativeUnit.Absolute) }, retainedOrigin);
    }

    private sealed class NavigationMenuOut : SlideUpOutMotion, IPlacementAwareMotion, ITemplate
    {
        object ITemplate.Build() => Configure(this, new NavigationMenuOut(), null);

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin) =>
            Configure(this, geometry.IsHorizontalMenu
                ? CreateSlide(GetHorizontalMenuDirection(geometry), false, geometry.ContentBounds)
                : new ZoomBigOutMotion { Origin = new RelativePoint(GetMenuOrigin(geometry), RelativeUnit.Absolute) }, retainedOrigin);
    }
}
