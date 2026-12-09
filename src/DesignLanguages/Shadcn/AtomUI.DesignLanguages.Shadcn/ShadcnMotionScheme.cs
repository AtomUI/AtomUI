using AtomUI.Animations;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;

namespace AtomUI.DesignLanguages.Shadcn;

internal sealed class ShadcnMotionScheme : MotionScheme
{
    // The CSS timing curves that the shadcn/ui classes name: ease, ease-out and ease-in-out.
    private static Easing CssEase => new SplineEasing(0.25, 0.1, 0.25, 1);
    private static Easing CssEaseOut => new SplineEasing(0, 0, 0.58, 1);
    private static Easing CssEaseInOut => new SplineEasing(0.42, 0, 0.58, 1);

    public override bool TryGetMotion(MotionSlot slot, in DesignVariant variant, out AbstractMotion? motion)
    {
        // The badge of shadcn/ui does not animate: the indicator appears and disappears at once.
        if (slot is MotionSlot.BadgeShow or MotionSlot.BadgeHide)
        {
            motion = null;
            return true;
        }

        motion = slot switch
        {
            MotionSlot.DialogOpen => new ZoomInMotion
            {
                FromScale = 0.95,
                DurationToken = SharedTokenKind.MotionDurationEnter,
                EasingToken = SharedTokenKind.MotionEasingEnter
            },
            MotionSlot.DialogClose => new ZoomOutMotion
            {
                ToScale = 0.95,
                DurationToken = SharedTokenKind.MotionDurationLeave,
                EasingToken = SharedTokenKind.MotionEasingLeave
            },
            // Menubar and NavigationMenu content enter like the other anchored surfaces: fade, zoom and a short travel
            // from the trigger side.
            MotionSlot.SelectOpen or MotionSlot.DropdownOpen or MotionSlot.SubMenuOpen or
            MotionSlot.PopoverOpen or MotionSlot.TooltipOpen or
            MotionSlot.HorizontalMenuOpen or MotionSlot.NavigationMenuOpen =>
                new AnchoredMotion(true)
                {
                    DurationToken = SharedTokenKind.MotionDurationEnter,
                    EasingToken = SharedTokenKind.MotionEasingEnter
                },
            MotionSlot.SelectClose or MotionSlot.DropdownClose or MotionSlot.SubMenuClose or
            MotionSlot.PopoverClose or MotionSlot.TooltipClose or
            MotionSlot.HorizontalMenuClose or MotionSlot.NavigationMenuClose =>
                new AnchoredMotion(false)
                {
                    DurationToken = SharedTokenKind.MotionDurationLeave,
                    EasingToken = SharedTokenKind.MotionEasingLeave
                },
            // Sidebar collapsible="icon" (registry new-york-v4 sidebar.tsx): transition-[width] duration-200
            // ease-linear; the sub menus are hidden at once in icon mode and the titles are clipped, not faded.
            MotionSlot.SideNavCollapse => new NavigationRailMotion
            {
                IsCollapsing = true,
                Duration = TimeSpan.FromMilliseconds(200),
                Easing = new LinearEasing(),
                FoldsOpenLists = false
            },
            MotionSlot.SideNavExpand => new NavigationRailMotion
            {
                Duration = TimeSpan.FromMilliseconds(200),
                Easing = new LinearEasing(),
                FoldsOpenLists = false
            },
            // shadcn/ui has no floating button: the menu enters and leaves like the other anchored surfaces of the
            // language, faded with a 4 px travel from the trigger side.
            MotionSlot.FloatButtonMenuOpen => new AnchoredMotion(true)
            {
                DurationToken = SharedTokenKind.MotionDurationEnter,
                EasingToken = SharedTokenKind.MotionEasingEnter
            },
            MotionSlot.FloatButtonMenuClose => new AnchoredMotion(false)
            {
                DurationToken = SharedTokenKind.MotionDurationLeave,
                EasingToken = SharedTokenKind.MotionEasingLeave
            },
            // No back-to-top either: the button fades with the enter and leave timing of the language.
            MotionSlot.BackTopShow => new FadeInMotion
            {
                DurationToken = SharedTokenKind.MotionDurationEnter,
                EasingToken = SharedTokenKind.MotionEasingEnter
            },
            MotionSlot.BackTopHide => new FadeOutMotion
            {
                DurationToken = SharedTokenKind.MotionDurationLeave,
                EasingToken = SharedTokenKind.MotionEasingLeave
            },
            // Sheet (sheet.tsx): the panel slides fully in over 500 ms and out over 300 ms with ease-in-out; only the
            // overlay fades.
            MotionSlot.DrawerOpen => new EdgeSlideMotion
            {
                IsEntering = true,
                FromOpacity = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                Easing = CssEaseInOut
            },
            MotionSlot.DrawerClose => new EdgeSlideMotion
            {
                FromOpacity = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                Easing = CssEaseInOut
            },
            // Sheet and Dialog overlay: fade-in-0 / fade-out-0 with the tw-animate-css default, 150 ms ease.
            MotionSlot.OverlayMaskOpen => new FadeInMotion { Duration = TimeSpan.FromMilliseconds(150), Easing = CssEase },
            MotionSlot.OverlayMaskClose => new FadeOutMotion { Duration = TimeSpan.FromMilliseconds(150), Easing = CssEase },
            // Accordion and Collapsible: accordion-down / accordion-up, 0.2s ease-out (tw-animate-css).
            MotionSlot.InlineExpand => new ExpandMotion { Duration = TimeSpan.FromMilliseconds(200), Easing = CssEaseOut },
            MotionSlot.InlineCollapse => new CollapseMotion { Duration = TimeSpan.FromMilliseconds(200), Easing = CssEaseOut },
            // Sonner, the toast of shadcn/ui: from its top or bottom edge by 100% of its height while it fades, transform
            // and opacity over 400 ms with the CSS ease curve.
            MotionSlot.MessageEnter or MotionSlot.NotificationEnter => new EdgeSlideMotion
            {
                IsEntering = true,
                Axis = EdgeSlideAxis.Vertical,
                MirrorsForRightToLeft = true,
                Duration = TimeSpan.FromMilliseconds(400),
                Easing = CssEase
            },
            MotionSlot.MessageLeave or MotionSlot.NotificationLeave => new EdgeSlideMotion
            {
                Axis = EdgeSlideAxis.Vertical,
                MirrorsForRightToLeft = true,
                Duration = TimeSpan.FromMilliseconds(400),
                Easing = CssEase
            },
            _ => null
        };
        return motion is not null;
    }

    private sealed class AnchoredMotion(bool entering) : AbstractMotion, IPlacementAwareMotion
    {
        private Vector _offset;

        public AbstractMotion Resolve(PlacementMotionContext context, RelativePoint? retainedOrigin)
        {
            var initial = context.Placement switch
            {
                PlacementMode.Top or PlacementMode.TopEdgeAlignedLeft or PlacementMode.TopEdgeAlignedRight => new Vector(0, 4),
                PlacementMode.Left or PlacementMode.LeftEdgeAlignedTop or PlacementMode.LeftEdgeAlignedBottom => new Vector(4, 0),
                PlacementMode.Right or PlacementMode.RightEdgeAlignedTop or PlacementMode.RightEdgeAlignedBottom => new Vector(-4, 0),
                _ => new Vector(0, -4)
            };
            // This is a stateless definition. Preserve all selected options in the placed copy.
            var resolved = (AnchoredMotion)MemberwiseClone();
            resolved._offset = new Vector(context.HorizontalFlipped ? -initial.X : initial.X,
                context.VerticalFlipped ? -initial.Y : initial.Y);
            resolved.Origin ??= retainedOrigin;
            return resolved;
        }

        protected override void Build(MotionBuilder builder, in MotionContext context)
        {
            if (entering)
            {
                builder.Opacity.From(0).To(1);
                builder.TranslateX.From(_offset.X).To(0);
                builder.TranslateY.From(_offset.Y).To(0);
            }
            else
            {
                builder.Opacity.FromCurrent().To(0);
                builder.TranslateX.FromCurrent().To(_offset.X);
                builder.TranslateY.FromCurrent().To(_offset.Y);
            }
        }
    }
}
