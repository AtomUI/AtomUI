using Avalonia.Animation.Easings;

namespace AtomUI.Animations;

/// <summary>
/// Narrows a navigation to its icon rail or widens it back: a layout transition on the width of the target, which
/// implements <see cref="IMotionLayout" /> and decides the width of the rail. It also carries how the rest of the
/// navigation takes part in the change.
/// </summary>
/// <remarks>
/// A design language describes its collapse with this definition: the antd menu moves its width over
/// <c>motionDurationSlow</c> with <c>cubic-bezier(0.2, 0, 0, 1)</c>, folds the open inline lists and fades the titles
/// in when it expands; the shadcn sidebar moves its width over 200 ms linearly, hides the open lists at once and does
/// not fade the titles.
/// </remarks>
public sealed class NavigationRailMotion : AbstractMotion
{
    /// <summary>
    /// <see langword="true" /> when the motion narrows the navigation to its rail, <see langword="false" /> when it
    /// widens the navigation back.
    /// </summary>
    public bool IsCollapsing { get; set; }

    /// <summary>
    /// Whether the open lists of the navigation fold away with their own collapse motion while the navigation narrows,
    /// and unfold with their expand motion while it widens. When it is <see langword="false" /> the lists are hidden
    /// and shown at once. The default is <see langword="true" />.
    /// </summary>
    public bool FoldsOpenLists { get; set; } = true;

    /// <summary>
    /// The motion played on the titles and the arrows of the rail items when the navigation widens, or
    /// <see langword="null" /> to show them at once. Narrowing always hides them at once. The default is
    /// <see langword="null" />.
    /// </summary>
    public AbstractMotion? TitleMotion { get; set; }

    /// <summary>
    /// Declares <see cref="MotionBuilder.Collapse" /> or <see cref="MotionBuilder.Expand" /> on the right side, so the
    /// navigation keeps its start edge while its width changes.
    /// </summary>
    protected override void Build(MotionBuilder builder, in MotionContext context)
    {
        if (IsCollapsing)
        {
            builder.Collapse(Direction.Right);
        }
        else
        {
            builder.Expand(Direction.Right);
        }
    }

    /// <summary>
    /// The <c>cubic-bezier(0.2, 0, 0, 1)</c> curve of the antd menu width, used when <see cref="AbstractMotion.Easing" />
    /// is <see langword="null" />.
    /// </summary>
    protected override Easing DefaultEasing => new SplineEasing(0.2, 0, 0, 1);
}
