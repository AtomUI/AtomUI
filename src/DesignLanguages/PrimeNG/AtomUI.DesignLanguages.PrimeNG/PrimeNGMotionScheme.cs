using AtomUI.Animations;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using Avalonia.Animation.Easings;

namespace AtomUI.DesignLanguages.PrimeNG;

internal sealed class PrimeNGMotionScheme : MotionScheme
{
    // The CSS ease curve, cubic-bezier(0.25, 0.1, 0.25, 1), of a transition without a timing function.
    private static Easing CssEase => new SplineEasing(0.25, 0.1, 0.25, 1);
    private static Easing SpeedDialEase => new SplineEasing(0.4, 0, 0.2, 1);
    // The CSS ease-out curve, cubic-bezier(0, 0, 0.58, 1).
    private static Easing CssEaseOut => new SplineEasing(0, 0, 0.58, 1);
    private static readonly TimeSpan DrawerDuration = TimeSpan.FromMilliseconds(500);
    private static Easing DrawerEase => new SplineEasing(0.32, 0.72, 0, 1);

    public override bool TryGetMotion(MotionSlot slot, in DesignVariant variant, out AbstractMotion? motion)
    {
        // OverlayBadge and Badge of PrimeNG do not animate: the indicator appears and disappears at once.
        if (slot is MotionSlot.BadgeShow or MotionSlot.BadgeHide)
        {
            motion = null;
            return true;
        }

        motion = slot switch
        {
            MotionSlot.DialogOpen => new ZoomInMotion { FromScale = 0.7, EasingToken = SharedTokenKind.MotionEasingEnter },
            MotionSlot.DialogClose => new ZoomOutMotion { ToScale = 0.7, EasingToken = SharedTokenKind.MotionEasingLeave },
            // Every anchored overlay of PrimeUIX, menubar and navigation submenus included, scales and fades in.
            MotionSlot.SelectOpen or MotionSlot.DropdownOpen or MotionSlot.SubMenuOpen or MotionSlot.PopoverOpen or
                MotionSlot.HorizontalMenuOpen or MotionSlot.NavigationMenuOpen =>
                new ZoomBigInMotion
                {
                    DurationToken = SharedTokenKind.MotionDurationEnter,
                    EasingToken = SharedTokenKind.MotionEasingEnter
                },
            MotionSlot.SelectClose or MotionSlot.DropdownClose or MotionSlot.SubMenuClose or MotionSlot.PopoverClose or
                MotionSlot.HorizontalMenuClose or MotionSlot.NavigationMenuClose =>
                new ZoomBigOutMotion
                {
                    DurationToken = SharedTokenKind.MotionDurationLeave,
                    EasingToken = SharedTokenKind.MotionEasingLeave
                },
            MotionSlot.TooltipOpen => new FadeInMotion { EasingToken = SharedTokenKind.MotionEasingEnter },
            MotionSlot.TooltipClose => new FadeOutMotion { EasingToken = SharedTokenKind.MotionEasingLeave },
            // PrimeNG has no navigation that collapses to an icon rail. The width follows the PrimeUIX
            // transition.duration of the preset (StateTransitionDuration: 0.2s in Aura and Lara, 0s in Nora) with the
            // CSS ease curve; the open lists fold and the titles fade in as in the built-in definition.
            MotionSlot.SideNavCollapse => new NavigationRailMotion
            {
                IsCollapsing = true,
                DurationToken = SharedTokenKind.StateTransitionDuration,
                Easing = CssEase
            },
            MotionSlot.SideNavExpand => new NavigationRailMotion
            {
                DurationToken = SharedTokenKind.StateTransitionDuration,
                Easing = CssEase,
                TitleMotion = new FadeInMotion
                {
                    DurationToken = SharedTokenKind.StateTransitionDuration,
                    Easing = CssEase
                }
            },
            // SpeedDial (PrimeUIX 3.1.1 speeddial): the items scale from 0 over 200 ms with
            // cubic-bezier(0.4, 0, 0.2, 1) while they fade in. The menu scales as a whole.
            MotionSlot.FloatButtonMenuOpen => new ZoomInMotion
            {
                FromScale = 0,
                Duration = TimeSpan.FromMilliseconds(200),
                Easing = SpeedDialEase
            },
            MotionSlot.FloatButtonMenuClose => new ZoomOutMotion
            {
                ToScale = 0,
                Duration = TimeSpan.FromMilliseconds(200),
                Easing = SpeedDialEase
            },
            // ScrollTop (PrimeUIX 3.1.1 scrolltop): an opacity transition of 300 ms with the CSS ease curve, the same in
            // every preset.
            MotionSlot.BackTopShow => new FadeInMotion { Duration = TimeSpan.FromMilliseconds(300), Easing = CssEase },
            MotionSlot.BackTopHide => new FadeOutMotion { Duration = TimeSpan.FromMilliseconds(300), Easing = CssEase },
            // Drawer (PrimeUIX 3.1.1 drawer): translate by 100% from its side over 0.5s with
            // cubic-bezier(0.32, 0.72, 0, 1), without a fade.
            MotionSlot.DrawerOpen => new EdgeSlideMotion { IsEntering = true, FromOpacity = 1, Duration = DrawerDuration, Easing = DrawerEase },
            MotionSlot.DrawerClose => new EdgeSlideMotion { FromOpacity = 1, Duration = DrawerDuration, Easing = DrawerEase },
            // Overlay mask (base p-overlay-mask): the mask color fades over mask.transition.duration, 0.3s in every preset.
            MotionSlot.OverlayMaskOpen => new FadeInMotion { Duration = TimeSpan.FromMilliseconds(300), Easing = CssEase },
            MotionSlot.OverlayMaskClose => new FadeOutMotion { Duration = TimeSpan.FromMilliseconds(300), Easing = CssEase },
            // Collapsible content (base p-collapsible): 0.2s ease-out in both directions, as Accordion and Panel use.
            MotionSlot.InlineExpand => new ExpandMotion { Duration = TimeSpan.FromMilliseconds(200), Easing = CssEaseOut },
            MotionSlot.InlineCollapse => new CollapseMotion { Duration = TimeSpan.FromMilliseconds(200), Easing = CssEaseOut },
            // Toast, the counterpart of the message and the notification: from its top or bottom edge by 100% of its
            // height while it fades, over toast.transition.duration (0.3s in every preset) with the CSS ease curve.
            MotionSlot.MessageEnter or MotionSlot.NotificationEnter => new EdgeSlideMotion
            {
                IsEntering = true,
                Axis = EdgeSlideAxis.Vertical,
                MirrorsForRightToLeft = true,
                Duration = TimeSpan.FromMilliseconds(300),
                Easing = CssEase
            },
            MotionSlot.MessageLeave or MotionSlot.NotificationLeave => new EdgeSlideMotion
            {
                Axis = EdgeSlideAxis.Vertical,
                MirrorsForRightToLeft = true,
                Duration = TimeSpan.FromMilliseconds(300),
                Easing = CssEase
            },
            _ => null
        };
        return motion is not null;
    }
}
