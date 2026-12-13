using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The root of the <see cref="SideNav" /> template. It narrows the navigation to <see cref="CollapsedWidth" /> while
/// the navigation is collapsed and moves between the two widths through <see cref="CollapseProgress" />. As an
/// <see cref="IMotionLayout" /> it lets the collapse and expand motions of the navigation drive that progress: a
/// layout transition that collapses ends at <see cref="CollapsedWidth" />, the width of the rail, not at zero.
/// </summary>
/// <remarks>
/// A navigation that stretches fills the width of its layout slot while expanded, like the <c>width: 100%</c> of the
/// antd menu; collapsing narrows the drawn navigation inside the slot, which keeps its size. A navigation with another
/// alignment takes the width of its content while expanded, and the frame reports the moving width as its desired
/// width, so that the layout around it follows. The navigation sits at the start of the frame.
/// </remarks>
internal sealed class SideNavCollapseFrame : Decorator, IMotionLayout
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="CollapseProgress" /> property.
    /// </summary>
    public static readonly StyledProperty<double> CollapseProgressProperty =
        AvaloniaProperty.Register<SideNavCollapseFrame, double>(nameof(CollapseProgress),
            coerce: (_, value) => double.IsNaN(value) ? 0 : Math.Clamp(value, 0, 1));

    /// <summary>
    /// Identifies the <see cref="CollapsedWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> CollapsedWidthProperty =
        AvaloniaProperty.Register<SideNavCollapseFrame, double>(nameof(CollapsedWidth));

    /// <summary>
    /// Identifies the <see cref="IsCollapsed" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCollapsedProperty =
        AvaloniaProperty.Register<SideNavCollapseFrame, bool>(nameof(IsCollapsed));

    /// <summary>
    /// How far the navigation is narrowed: 0 is the expanded width, 1 is <see cref="CollapsedWidth" />.
    /// </summary>
    public double CollapseProgress
    {
        get => GetValue(CollapseProgressProperty);
        set => SetValue(CollapseProgressProperty, value);
    }

    /// <summary>
    /// The width of the collapsed navigation.
    /// </summary>
    public double CollapsedWidth
    {
        get => GetValue(CollapsedWidthProperty);
        set => SetValue(CollapsedWidthProperty, value);
    }

    /// <summary>
    /// Whether the navigation is collapsed. The content switches to the rail at once, so the expanded width of a
    /// navigation that takes the width of its content is measured while this is <see langword="false" />.
    /// </summary>
    public bool IsCollapsed
    {
        get => GetValue(IsCollapsedProperty);
        set => SetValue(IsCollapsedProperty, value);
    }

    #endregion

    // The width of the expanded content, the start of the width motion when the navigation collapses.
    private double _expandedContentWidth = double.NaN;

    // The lease of the layout transition in charge; a newer lease replaces it.
    private Lease? _activeLease;

    static SideNavCollapseFrame()
    {
        AffectsMeasure<SideNavCollapseFrame>(CollapseProgressProperty, CollapsedWidthProperty, IsCollapsedProperty);
    }

    /// <summary>
    /// Puts the frame in the collapsed or the expanded state at once, ending a layout transition in charge.
    /// </summary>
    public void SnapTo(bool isCollapsed)
    {
        _activeLease = null;
        SetCurrentValue(CollapseProgressProperty, isCollapsed ? 1d : 0d);
    }

    /// <summary>
    /// Starts a layout transition from the current progress towards the rail (<paramref name="expanded" /> is
    /// <see langword="false" />) or towards the expanded width. The direction is not used: the navigation always keeps
    /// its start edge.
    /// </summary>
    public IMotionLayoutLease BeginLayoutMotion(Direction direction, bool expanded)
    {
        var lease = new Lease(this, CollapseProgress, expanded ? 0d : 1d);
        _activeLease = lease;
        return lease;
    }

    /// <inheritdoc />
    /// <remarks>
    /// The navigation is measured at the width it is drawn at, so that its items lay out inside the rail instead of
    /// being laid out wider and clipped by it.
    /// </remarks>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Child is not { } child)
        {
            return default;
        }

        var progress = CollapseProgress;
        double expandedWidth;
        if (IsStretching() && double.IsFinite(availableSize.Width))
        {
            // A stretching navigation is as wide as its slot while expanded.
            expandedWidth = availableSize.Width;
        }
        else
        {
            // Any other navigation is as wide as its expanded content; the content switches to the rail at once, so
            // that width is measured only while the navigation is expanded.
            if (!IsCollapsed || double.IsNaN(_expandedContentWidth))
            {
                child.Measure(availableSize);
                _expandedContentWidth = child.DesiredSize.Width;
            }

            expandedWidth = _expandedContentWidth;
        }

        var width = Math.Max(0, Lerp(expandedWidth, CollapsedWidth, progress));
        child.Measure(new Size(width, availableSize.Height));
        return new Size(width, child.DesiredSize.Height);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Child is { } child)
        {
            // A stretching navigation narrows inside its slot; otherwise the slot already follows the desired width.
            var width = IsStretching()
                ? Lerp(finalSize.Width, CollapsedWidth, CollapseProgress)
                : finalSize.Width;
            child.Arrange(new Rect(0, 0, Math.Max(0, Math.Min(width, finalSize.Width)), finalSize.Height));
        }

        return finalSize;
    }

    private sealed class Lease(SideNavCollapseFrame frame, double from, double to) : IMotionLayoutLease
    {
        public void SetProgress(double progress)
        {
            if (ReferenceEquals(frame._activeLease, this))
            {
                frame.SetCurrentValue(CollapseProgressProperty, from + (to - from) * progress);
            }
        }

        // The end of a transition leaves the frame in the state it was heading for; a replaced lease changes nothing.
        public void Dispose()
        {
            if (ReferenceEquals(frame._activeLease, this))
            {
                frame._activeLease = null;
                frame.SetCurrentValue(CollapseProgressProperty, to);
            }
        }
    }

    private bool IsStretching() =>
        (TemplatedParent as Layoutable ?? this).HorizontalAlignment == HorizontalAlignment.Stretch;

    private static double Lerp(double from, double to, double progress) => from + (to - from) * progress;
}
