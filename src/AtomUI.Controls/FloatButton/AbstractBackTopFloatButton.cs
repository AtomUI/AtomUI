using AtomUI.Animations;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

using AvaScrollViewer = Avalonia.Controls.ScrollViewer;

/// <summary>
/// Base class of the back-to-top button: a float button that appears once the scroll viewer given by
/// <see cref="Target" /> is scrolled down by <see cref="VisibilityHeight" />, and scrolls it back to the top
/// when clicked. Its default icon is <c>VerticalAlignTopOutlined</c>, and it can draw a ring around the button
/// that shows the scroll progress.
/// </summary>
public abstract class AbstractBackTopFloatButton : AbstractFloatButton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ToTopDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> ToTopDurationProperty =
        AvaloniaProperty.Register<AbstractBackTopFloatButton, TimeSpan>(nameof(ToTopDuration), TimeSpan.FromMilliseconds(450));

    /// <summary>
    /// Identifies the <see cref="Target" /> property.
    /// </summary>
    public static readonly StyledProperty<AvaScrollViewer?> TargetProperty =
        AvaloniaProperty.Register<AbstractBackTopFloatButton, AvaScrollViewer?>(nameof(Target));

    /// <summary>
    /// Identifies the <see cref="VisibilityHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> VisibilityHeightProperty =
        AvaloniaProperty.Register<AbstractBackTopFloatButton, double>(nameof(VisibilityHeight), 400d);

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<AbstractBackTopFloatButton>(
            new StyledPropertyMetadata<TimeSpan>(TimeSpan.Zero));

    /// <summary>
    /// Identifies the <see cref="IsShowProgress" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowProgressProperty =
        AvaloniaProperty.Register<AbstractBackTopFloatButton, bool>(nameof(IsShowProgress));

    /// <summary>
    /// Gets or sets how long the animated scroll to the top takes when the button is clicked. A click while a
    /// scroll animation is still running restarts it from the current offset. Unset means 450 milliseconds.
    /// A nonpositive duration scrolls immediately.
    /// </summary>
    public TimeSpan ToTopDuration
    {
        get => GetValue(ToTopDurationProperty);
        set => SetValue(ToTopDurationProperty, value);
    }

    /// <summary>
    /// Gets or sets the scroll viewer that the button watches and scrolls to the top. The button becomes visible
    /// once the vertical offset of the viewer reaches <see cref="VisibilityHeight" />. With
    /// <see langword="null" />, the button does not react to scrolling and a click does not scroll.
    /// </summary>
    public AvaScrollViewer? Target
    {
        get => GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    /// <summary>
    /// Gets or sets the vertical scroll offset of <see cref="Target" />, in device-independent pixels, at which the
    /// button becomes visible. The button is visible once the offset reaches this value and hidden below it.
    /// Unset means 400.
    /// </summary>
    public double VisibilityHeight
    {
        get => GetValue(VisibilityHeightProperty);
        set => SetValue(VisibilityHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets a duration that replaces the duration of the show and hide motions of the button. Zero, the
    /// default, keeps the duration that the motions give, which comes from the design language. The motions run only
    /// while <see cref="AbstractFloatButton.IsMotionEnabled" /> is <see langword="true" />.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a ring is drawn around the edge of the button that shows how far <see cref="Target" />
    /// is scrolled. The ring fills clockwise from the 12 o'clock position as the scroll offset goes from the top
    /// to the bottom of the content. Unset hides the ring.
    /// </summary>
    public bool IsShowProgress
    {
        get => GetValue(IsShowProgressProperty);
        set => SetValue(IsShowProgressProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<AbstractBackTopFloatButton, bool>(nameof(IsActive));

    internal static readonly StyledProperty<double> ScrollProgressProperty =
        AvaloniaProperty.Register<AbstractBackTopFloatButton, double>(nameof(ScrollProgress));

    /// <summary>
    /// The root panel follows the scroll threshold while a target is available. Without one it uses the
    /// visibility supplied by the theme.
    /// </summary>
    internal bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>
    /// How far <see cref="Target" /> is scrolled, from 0 at the top to 1 at the bottom; 0 while the target cannot
    /// scroll. The button updates it together with <see cref="IsActive" />, and the theme binds the progress ring of
    /// the button to it.
    /// </summary>
    internal double ScrollProgress
    {
        get => GetValue(ScrollProgressProperty);
        set => SetValue(ScrollProgressProperty, value);
    }

    #endregion

    private MotionFrameDriver? _scrollFrames;

    private protected AbstractBackTopFloatButton()
    {
    }

    /// <summary>
    /// Called when the button is attached to a visual tree. It starts listening to the scroll events of
    /// <see cref="Target" />. Overrides must call the base implementation, otherwise the button does not follow
    /// the scroll position.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveTarget();
    }

    /// <summary>
    /// Called when the button is detached from its visual tree. It stops listening to the scroll events of
    /// <see cref="Target" /> and cancels a scroll animation that is still running. Overrides must call the base
    /// implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (Target is { } target)
        {
            target.ScrollChanged -= HandleScrollChanged;
        }
        CancelScrollAnimation();

        // A retained scroll target can keep its former composition siblings alive if their
        // parent also detaches before the next render. Unlink only this removed button while
        // both composition visuals are still available. A whole-subtree detach keeps its parent.
        if (this.GetVisualParent() is null && e.AttachmentPoint is { } previousParent &&
            ElementComposition.GetElementVisual(previousParent) is CompositionContainerVisual container &&
            ElementComposition.GetElementVisual(this) is { } visual)
        {
            container.Children.Remove(visual);
        }
    }

    /// <summary>
    /// Sets <c>VerticalAlignTopOutlined</c> as the default icon when the button is initialized without an icon.
    /// </summary>
    protected override void ConfigureDefaultIcon()
    {
        if (Icon == null)
        {
            SetCurrentValue(IconProperty, new VerticalAlignTopOutlined());
        }
    }

    /// <summary>
    /// Called when the value of a property of the button changes. When <see cref="Target" /> changes, it cancels a
    /// running scroll animation and moves the scroll event subscription to the new viewer. Overrides must call the
    /// base implementation, otherwise the button keeps following the previous viewer.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TargetProperty)
        {
            CancelScrollAnimation();
            if (this.IsAttachedToVisualTree())
            {
                if (change.OldValue is AvaScrollViewer previous)
                {
                    previous.ScrollChanged -= HandleScrollChanged;
                }
                ObserveTarget();
            }
        }
        else if (change.Property == VisibilityHeightProperty)
        {
            UpdateScrollState();
        }
    }

    private void ObserveTarget()
    {
        if (Target is { } target)
        {
            target.ScrollChanged += HandleScrollChanged;
        }
        UpdateScrollState();
    }

    private void HandleScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (ReferenceEquals(e.Source, Target))
        {
            UpdateScrollState();
        }
    }

    private void UpdateScrollState()
    {
        var target = Target;
        if (target is null)
        {
            ClearValue(IsActiveProperty);
            ClearValue(ScrollProgressProperty);
            return;
        }

        var offset = target.Offset.Y;
        var range = target.Extent.Height - target.Viewport.Height;
        SetCurrentValue(IsActiveProperty, offset >= VisibilityHeight);
        SetCurrentValue(ScrollProgressProperty, range > 0 ? Math.Clamp(offset / range, 0d, 1d) : 0d);
    }

    /// <summary>
    /// Called when the button is clicked. While the button is enabled and <see cref="Target" /> is set, it starts
    /// an animation that scrolls <see cref="Target" /> to the top over <see cref="ToTopDuration" />. It then calls
    /// the base implementation, which raises the click event and runs the command. Overrides must call the base
    /// implementation, otherwise the click event and the command are not raised.
    /// </summary>
    protected override void OnClick()
    {
        if (IsEffectivelyEnabled && Target is { } target)
        {
            CancelScrollAnimation();
            if (ToTopDuration <= TimeSpan.Zero || !IsMotionEnabled || !Motion.IsAnimationEnabled(this))
            {
                target.SetCurrentValue(AvaScrollViewer.OffsetProperty, target.Offset.WithY(0));
            }
            else if (target.Offset.Y != 0)
            {
                _ = ScrollToTopAsync(target, ToTopDuration);
            }
        }
        base.OnClick();
    }

    private void CancelScrollAnimation()
    {
        _scrollFrames?.Stop();
        _scrollFrames = null;
    }

    private async Task ScrollToTopAsync(AvaScrollViewer target, TimeSpan duration)
    {
        // Animating Offset itself can leave an animation-priority value on the old viewer after
        // cancellation. Sample the curve into its current value so a binding or a new scroll can take over.
        var start = target.Offset.Y;
        var easing = new CubicEaseInOut();
        var frames = new MotionFrameDriver(target, duration, elapsed =>
        {
            if (!target.IsAttachedToVisualTree())
            {
                CancelScrollAnimation();
                return;
            }
            if (!IsMotionEnabled || !Motion.IsAnimationEnabled(this))
            {
                CancelScrollAnimation();
                target.SetCurrentValue(AvaScrollViewer.OffsetProperty, target.Offset.WithY(0));
                return;
            }
            var progress = elapsed.Ticks / (double)duration.Ticks;
            var y = elapsed >= duration ? 0d : start * (1d - easing.Ease(progress));
            target.SetCurrentValue(AvaScrollViewer.OffsetProperty, target.Offset.WithY(y));
        });

        _scrollFrames = frames;
        try
        {
            frames.Start();
            await frames.Completion;
        }
        finally
        {
            if (ReferenceEquals(_scrollFrames, frames))
            {
                _scrollFrames = null;
            }
        }
    }
}
