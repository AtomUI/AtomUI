using AtomUI.Animations;
using AtomUI.Theme.Resources;
using Avalonia.Animation.Easings;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Stock component definitions selected by the same slot as language and application contributions.
/// </summary>
/// <remarks>
/// The navigation, float button menu and back-top definitions follow antd, the built-in reference; the AntDesign
/// language declares the same values explicitly.
/// </remarks>
internal static class DefaultComponentMotions
{
    internal static AbstractMotion? Create(MotionSlot slot) => slot switch
    {
        MotionSlot.DialogOpen => new DialogPlacementMotion(opening: true),
        MotionSlot.DialogClose => new DialogPlacementMotion(opening: false),
        MotionSlot.DrawerOpen => new EdgeSlideMotion { IsEntering = true, FromOpacity = 0.7, Easing = MotionCurves.Ease },
        MotionSlot.DrawerClose => new EdgeSlideMotion { FromOpacity = 0.7, Easing = MotionCurves.Ease },
        MotionSlot.OverlayMaskOpen => new FadeInMotion(),
        MotionSlot.OverlayMaskClose => new FadeOutMotion(),
        MotionSlot.MessageEnter or MotionSlot.NotificationEnter => new FeedbackCardMotion(true, NotificationPosition.TopRight),
        MotionSlot.MessageLeave or MotionSlot.NotificationLeave => new FeedbackCardMotion(false, NotificationPosition.TopRight),
        // antd menu: width motionDurationSlow cubic-bezier(0.2, 0, 0, 1); open inline lists fold; the titles fade in
        // over motionDurationSlow with motionEaseInOut when the menu expands.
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
        // antd float button group list: transition all motionDurationSlow (CSS ease), translated by the button size.
        MotionSlot.FloatButtonMenuOpen => new FloatButtonMenuMotion
        {
            IsEntering = true,
            DurationToken = SharedTokenKind.MotionDurationSlow
        },
        MotionSlot.FloatButtonMenuClose => new FloatButtonMenuMotion { DurationToken = SharedTokenKind.MotionDurationSlow },
        // antd back top: the fade motion, motionDurationMid, linear.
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
        // antd badge: antZoomBadgeIn / antZoomBadgeOut, motionDurationSlow, motionEaseOutBack in both directions.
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
}
