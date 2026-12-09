using AtomUI.Animations;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using Avalonia.Animation.Easings;

namespace AtomUI.DesignLanguages.AntDesign;

/// <summary>
/// The component motions that Ant Design declares itself. The other slots inherit the built-in definitions, which follow
/// antd.
/// </summary>
internal sealed class AntDesignMotionScheme : MotionScheme
{
    public override bool TryGetMotion(MotionSlot slot, in DesignVariant variant, out AbstractMotion? motion)
    {
        motion = slot switch
        {
            // Menu inlineCollapsed: width motionDurationSlow cubic-bezier(0.2, 0, 0, 1) (menu/style/index.ts); rc-menu
            // closes the open inline submenus with their collapse motion and opens them again; the titles fade in over
            // motionDurationSlow with motionEaseInOut.
            MotionSlot.SideNavCollapse => new NavigationRailMotion
            {
                IsCollapsing = true,
                DurationToken = SharedTokenKind.MotionDurationSlow
            },
            MotionSlot.SideNavExpand => new NavigationRailMotion
            {
                DurationToken = SharedTokenKind.MotionDurationSlow,
                TitleMotion = new FadeInMotion
                {
                    DurationToken = SharedTokenKind.MotionDurationSlow,
                    EasingToken   = SharedTokenKind.MotionEaseInOut
                }
            },
            // FloatButton group list: transition all motionDurationSlow (CSS ease), translated by the button size
            // (float-button/style/group.ts).
            MotionSlot.FloatButtonMenuOpen => new FloatButtonMenuMotion
            {
                IsEntering = true,
                DurationToken = SharedTokenKind.MotionDurationSlow
            },
            MotionSlot.FloatButtonMenuClose => new FloatButtonMenuMotion
            {
                DurationToken = SharedTokenKind.MotionDurationSlow
            },
            // BackTop: the fade motion, motionDurationMid, linear (style/motion/fade.ts).
            MotionSlot.BackTopShow => new FadeInMotion
            {
                DurationToken = SharedTokenKind.MotionDurationMid,
                Easing = new LinearEasing()
            },
            MotionSlot.BackTopHide => new FadeOutMotion
            {
                DurationToken = SharedTokenKind.MotionDurationMid,
                Easing = new LinearEasing()
            },
            // Badge: antZoomBadgeIn / antZoomBadgeOut, motionDurationSlow, motionEaseOutBack
            // (cubic-bezier(0.12, 0.4, 0.29, 1.46)) in both directions (badge/style/index.ts).
            MotionSlot.BadgeShow => new ZoomInMotion
            {
                FromScale = 0.01,
                DurationToken = SharedTokenKind.MotionDurationSlow,
                Easing = new SplineEasing(0.12, 0.4, 0.29, 1.46)
            },
            MotionSlot.BadgeHide => new ZoomOutMotion
            {
                ToScale = 0.01,
                DurationToken = SharedTokenKind.MotionDurationSlow,
                Easing = new SplineEasing(0.12, 0.4, 0.29, 1.46)
            },
            _ => null
        };
        return motion is not null;
    }
}
