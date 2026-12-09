using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Animations;

/// <summary>
/// Shows or hides the menu of a floating button group: the menu travels the size of the trigger from the side of the
/// trigger while it fades, like the list motion of an antd float button group (<c>transition: all
/// motionDurationSlow</c>, translated by the button size).
/// </summary>
/// <remarks>
/// The travel depends on where the menu opens and on the size of the trigger, which are known only when the menu
/// plays. The owner resolves the definition through <see cref="Resolve" /> with the side of the menu as
/// <see cref="PlacementMotionContext.Placement" /> (<see cref="PlacementMode.Top" />, <see cref="PlacementMode.Bottom" />,
/// <see cref="PlacementMode.Left" /> or <see cref="PlacementMode.Right" />) and the trigger as
/// <see cref="PlacementMotionContext.AnchorBounds" />. Played without that step, the motion only fades.
/// </remarks>
public sealed class FloatButtonMenuMotion : AbstractMotion, IPlacementAwareMotion
{
    /// <summary>
    /// <see langword="true" /> when the menu appears, <see langword="false" /> when it hides.
    /// </summary>
    public bool IsEntering { get; set; }

    /// <summary>
    /// Returns the move motion for the side of the menu, travelling the height of the trigger for a menu above or below
    /// it and its width for a menu beside it, with the timing of this definition.
    /// </summary>
    public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin)
    {
        var vertical = geometry.Placement is PlacementMode.Top or PlacementMode.Bottom;
        var offset = vertical ? geometry.AnchorBounds.Height : geometry.AnchorBounds.Width;
        AbstractMotion motion = (geometry.Placement, IsEntering) switch
        {
            (PlacementMode.Top, true) => new MoveDownInMotion { Offset = offset },
            (PlacementMode.Top, false) => new MoveDownOutMotion { Offset = offset },
            (PlacementMode.Bottom, true) => new MoveUpInMotion { Offset = offset },
            (PlacementMode.Bottom, false) => new MoveUpOutMotion { Offset = offset },
            (PlacementMode.Left, true) => new MoveRightInMotion { Offset = offset },
            (PlacementMode.Left, false) => new MoveRightOutMotion { Offset = offset },
            (_, true) => new MoveLeftInMotion { Offset = offset },
            _ => new MoveLeftOutMotion { Offset = offset }
        };
        motion.Duration      = Duration;
        motion.DurationToken = DurationToken;
        motion.Delay         = Delay;
        motion.Easing        = Easing ?? DefaultEasing;
        motion.EasingToken   = EasingToken;
        motion.FillMode      = FillMode;
        motion.Origin        = Origin ?? retainedOrigin;
        return motion;
    }

    /// <summary>
    /// Fades the menu in or out; the travel needs <see cref="Resolve" />.
    /// </summary>
    protected override void Build(MotionBuilder builder, in MotionContext context)
    {
        if (IsEntering)
        {
            builder.Opacity.From(0).To(1);
        }
        else
        {
            builder.Opacity.FromCurrent().To(0);
        }
    }

    /// <summary>
    /// The CSS <c>ease</c> curve, <c>cubic-bezier(0.25, 0.1, 0.25, 1)</c>, which the antd list transition uses, when
    /// <see cref="AbstractMotion.Easing" /> is <see langword="null" />.
    /// </summary>
    protected override Avalonia.Animation.Easings.Easing DefaultEasing =>
        new Avalonia.Animation.Easings.SplineEasing(0.25, 0.1, 0.25, 1);
}
