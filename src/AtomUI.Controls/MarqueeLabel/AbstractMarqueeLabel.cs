using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Rendering.Composition.Animations;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Scrolls a single overflowing line to the left. Wrapped, collapsed and multi-line text uses the normal
/// <see cref="TextBlock" /> layout.
/// </summary>
public abstract class AbstractMarqueeLabel : TextBlock
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="RepeatSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> RepeatSpacingProperty =
        AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(RepeatSpacing), double.NaN);

    /// <summary>
    /// Identifies the <see cref="ScrollSpeed" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ScrollSpeedProperty =
        AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(ScrollSpeed), 37.5);

    /// <summary>
    /// Identifies the <see cref="StartDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> StartDelayProperty =
        AvaloniaProperty.Register<AbstractMarqueeLabel, TimeSpan>(nameof(StartDelay), TimeSpan.Zero);

    /// <summary>
    /// Identifies the <see cref="IsPausedOnPointerOver" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPausedOnPointerOverProperty =
        AvaloniaProperty.Register<AbstractMarqueeLabel, bool>(nameof(IsPausedOnPointerOver), true);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractMarqueeLabel>();

    /// <summary>
    /// Gap in DIPs between consecutive copies of the text. The default NaN uses a quarter of the available
    /// width up to the theme limit. Negative values and infinities leave no gap.
    /// </summary>
    public double RepeatSpacing
    {
        get => GetValue(RepeatSpacingProperty);
        set => SetValue(RepeatSpacingProperty, value);
    }

    /// <summary>
    /// Scroll speed in DIPs per second. The default is 37.5.
    /// A non-positive or non-finite speed pauses the text. Changing speed preserves the desktop scroll position.
    /// </summary>
    public double ScrollSpeed
    {
        get => GetValue(ScrollSpeedProperty);
        set => SetValue(ScrollSpeedProperty, value);
    }

    /// <summary>
    /// Wait before starting or resuming. Changing a pending delay restarts the wait with the new duration.
    /// Zero (the default) and negative values start immediately.
    /// </summary>
    public TimeSpan StartDelay
    {
        get => GetValue(StartDelayProperty);
        set => SetValue(StartDelayProperty, value);
    }

    /// <summary>
    /// Whether scrolling pauses while the pointer is over the label. Defaults to true.
    /// </summary>
    public bool IsPausedOnPointerOver
    {
        get => GetValue(IsPausedOnPointerOverProperty);
        set => SetValue(IsPausedOnPointerOverProperty, value);
    }

    /// <summary>
    /// Whether overflowing text may scroll. Defaults to true independently of the global motion setting.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal static readonly StyledProperty<double> MaxAutoRepeatSpacingProperty =
        AvaloniaProperty.Register<AbstractMarqueeLabel, double>(nameof(MaxAutoRepeatSpacing), 32);

    internal double MaxAutoRepeatSpacing
    {
        get => GetValue(MaxAutoRepeatSpacingProperty);
        set => SetValue(MaxAutoRepeatSpacingProperty, value);
    }

    /// <summary>
    /// Opts into compositor playback for hosts that restart from the beginning after a pause.
    /// </summary>
    internal virtual bool UseCompositedMarquee => false;

    /// <summary>
    /// Whether either playback backend owns a running scroll.
    /// </summary>
    internal bool IsMarqueeAnimating => _playback is not null || _compositedText is not null;

    /// <summary>
    /// Whether the label is waiting to start.
    /// </summary>
    internal bool HasPendingStartDelay => _startDelayTimer is not null;

    /// <summary>
    /// Horizontal displacement in DIPs of the current desktop scroll, relative to the start of the line.
    /// </summary>
    internal double PivotOffset { get; private set; }

    #endregion

    private MotionGate? _motionGate;
    private DispatcherTimer? _startDelayTimer;
    private ScrollPlayback? _playback;
    private MarqueeTextVisual? _compositedText;
    private TopLevel? _compositedTopLevel;
    private Rect _viewport;
    private Rect _content;
    private double _textWidth;
    private double _cycleWidth;
    private TimeSpan _duration;

    static AbstractMarqueeLabel()
    {
        IsMotionEnabledProperty.OverrideDefaultValue<AbstractMarqueeLabel>(true);
        HorizontalAlignmentProperty.OverrideDefaultValue<AbstractMarqueeLabel>(HorizontalAlignment.Stretch);
        VerticalAlignmentProperty.OverrideDefaultValue<AbstractMarqueeLabel>(VerticalAlignment.Top);
    }

    /// <summary>
    /// Initializes a label. Visibility tracking starts only when an arranged line overflows.
    /// </summary>
    protected AbstractMarqueeLabel()
    {
    }

    /// <summary>
    /// Calls the base implementation and requests fresh geometry even when reusing the previous layout slot.
    /// Derived classes must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        InvalidateArrange();
    }

    /// <summary>
    /// Releases playback and visibility tracking before leaving the tree. Derived classes must call base.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ResetMarquee();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Uses the final text layout and the space inside the padding to decide whether to scroll.
    /// Derived classes must call base so that both playback and drawing use the same line metrics.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        var content = new Rect(size).Deflate(GetLayoutPadding());
        var layout = TextLayout;
        // Arranging inline runs rebuilds the visual children of TextBlock.
        if (_compositedText is not null && !VisualChildren.Contains(_compositedText))
        {
            StopCompositedMarquee();
        }

        if (!this.IsAttachedToVisualTree() || TextWrapping != TextWrapping.NoWrap ||
            layout.TextLines.Count != 1 || layout.TextLines[0].HasCollapsed ||
            content.Width <= 0 || content.Height <= 0 || layout.Width <= content.Width ||
            MathUtils.AreClose(layout.Width, content.Width) || !double.IsFinite(layout.Width) ||
            VisualChildren.Count > (_compositedText is null ? 0 : 1))
        {
            // Embedded controls have their own arranged bounds and cannot move with the glyphs.
            ResetMarquee();
            return size;
        }

        _content   = content;
        _textWidth = layout.Width;
        if (_motionGate is null)
        {
            _motionGate = new MotionGate(this, _ => UpdatePlayback());
            EffectiveViewportChanged += HandleViewportChanged;
        }

        UpdateCycle();
        _compositedText?.InvalidateVisual();
        return size;
    }

    /// <summary>
    /// Calls base and applies changes to the current scroll or pending start. A new message starts at its
    /// first character. Derived classes must call base.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_motionGate is null)
        {
            return;
        }

        if (change.Property == TextProperty)
        {
            ResetMarquee();
        }
        else if (change.Property == ScrollSpeedProperty || change.Property == RepeatSpacingProperty ||
                 change.Property == MaxAutoRepeatSpacingProperty)
        {
            UpdateCycle();
        }
        else if (change.Property == StartDelayProperty && HasPendingStartDelay)
        {
            CancelStartDelay();
            UpdatePlayback();
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == IsPointerOverProperty ||
                 change.Property == IsPausedOnPointerOverProperty)
        {
            UpdatePlayback();
        }
    }

    /// <summary>
    /// Draws only the visible copies and keeps the full label responsive during the gap.
    /// Derived classes call base to preserve marquee drawing.
    /// </summary>
    protected override void RenderTextLayout(DrawingContext context, Point origin)
    {
        if (_motionGate is null)
        {
            base.RenderTextLayout(context, origin);
            return;
        }

        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        if (_compositedText is not null)
        {
            return;
        }

        var layout = TextLayout;
        var start = origin + new Point(layout.OverhangLeading - layout.TextLines[0].Start + PivotOffset, 0);
        using (context.PushClip(_content))
        {
            if (PivotOffset + _textWidth + layout.OverhangTrailing > 0)
            {
                layout.Draw(context, start);
            }
            if (PivotOffset + _cycleWidth < _content.Width)
            {
                layout.Draw(context, start + new Point(_cycleWidth, 0));
            }
        }
    }

    private Thickness GetLayoutPadding() => UseLayoutRounding
        ? LayoutHelper.RoundLayoutThickness(Padding, LayoutHelper.GetLayoutScale(this))
        : Padding;

    private void HandleViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
    {
        _viewport = e.EffectiveViewport;
        UpdatePlayback();
    }

    private void UpdateCycle()
    {
        var gap = double.IsNaN(RepeatSpacing)
            ? Math.Min(MaxAutoRepeatSpacing, _content.Width * 0.25)
            : RepeatSpacing;
        var width = _textWidth + (double.IsFinite(gap) && gap > 0 ? gap : 0);
        var speed = ScrollSpeed;
        var seconds = width / speed;
        var duration = speed > 0 && double.IsFinite(speed) && seconds < TimeSpan.MaxValue.TotalSeconds
            ? TimeSpan.FromSeconds(Math.Max(0.004, seconds))
            : TimeSpan.Zero;

        if (_cycleWidth != width || _duration != duration)
        {
            _cycleWidth = width;
            _duration   = duration;
            PivotOffset %= width;
            StopCompositedMarquee();
            InvalidateVisual();
        }
        UpdatePlayback();
    }

    private bool IsPlaybackAllowed => _motionGate is { ShouldRun: true } && IsMotionEnabled &&
                                      _duration > TimeSpan.Zero && _viewport.Intersects(_content) &&
                                      !(IsPausedOnPointerOver && IsPointerOver);

    private void UpdatePlayback()
    {
        if (!IsPlaybackAllowed)
        {
            StopPlayback();
        }
        else if (!IsMarqueeAnimating && !HasPendingStartDelay)
        {
            if (StartDelay <= TimeSpan.Zero)
            {
                StartPlayback();
                return;
            }

            _startDelayTimer = new DispatcherTimer { Interval = StartDelay };
            _startDelayTimer.Tick += HandleStartDelay;
            _startDelayTimer.Start();
        }
    }

    private void HandleStartDelay(object? sender, EventArgs e)
    {
        CancelStartDelay();
        if (IsPlaybackAllowed)
        {
            StartPlayback();
        }
    }

    private void CancelStartDelay()
    {
        if (_startDelayTimer is { } timer)
        {
            timer.Stop();
            timer.Tick -= HandleStartDelay;
            _startDelayTimer = null;
        }
    }

    private void StartPlayback()
    {
        if (TopLevel.GetTopLevel(this) is not { } root)
        {
            return;
        }

        if (UseCompositedMarquee)
        {
            StartCompositedMarquee(root);
        }
        else
        {
            _playback = new ScrollPlayback(this, root);
        }
    }

    private void StopPlayback()
    {
        CancelStartDelay();
        _playback?.Stop();
        _playback = null;
        StopCompositedMarquee();
    }

    private void ResetMarquee()
    {
        if (_motionGate is null)
        {
            return;
        }

        StopPlayback();
        EffectiveViewportChanged -= HandleViewportChanged;
        _motionGate.Dispose();
        _motionGate = null;
        _viewport = default;
        PivotOffset = 0;
        InvalidateVisual();
    }

    // A posted frame cannot be withdrawn. Drop both references on stop so an old root cannot
    // retain a detached label or advance the playback that replaced this one.
    private sealed class ScrollPlayback
    {
        private AbstractMarqueeLabel? _owner;
        private TopLevel? _root;
        private readonly Action<TimeSpan> _frame;
        private TimeSpan? _lastFrame;

        internal ScrollPlayback(AbstractMarqueeLabel owner, TopLevel root)
        {
            _owner = owner;
            _root  = root;
            _frame = Advance;
            root.RequestAnimationFrame(_frame);
        }

        internal void Stop()
        {
            _owner = null;
            _root  = null;
        }

        private void Advance(TimeSpan time)
        {
            if (_owner is not { } owner || _root is not { } root)
            {
                return;
            }

            if (_lastFrame is { } previous && time > previous)
            {
                var elapsed = (time - previous).Ticks % owner._duration.Ticks;
                var distance = elapsed / (double)owner._duration.Ticks * owner._cycleWidth;
                owner.PivotOffset = (owner.PivotOffset - distance) % owner._cycleWidth;
                owner.InvalidateVisual();
            }
            _lastFrame = time;
            root.RequestAnimationFrame(_frame);
        }
    }

    private void StartCompositedMarquee(TopLevel root)
    {
        if (ElementComposition.GetElementVisual(this) is null)
        {
            return;
        }

        var text = new MarqueeTextVisual(this);
        VisualChildren.Add(text);
        var visual = ElementComposition.GetElementVisual(text)!;
        var animation = visual.Compositor.CreateVector3DKeyFrameAnimation();
        animation.Duration = _duration;
        animation.IterationBehavior = AnimationIterationBehavior.Forever;
        var linear = new LinearEasing();
        animation.InsertKeyFrame(0, default, linear);
        animation.InsertKeyFrame(1, new Vector3D(-_cycleWidth, 0, 0), linear);
        visual.StartAnimation(nameof(CompositionVisual.Translation), animation);
        _compositedText = text;
        _compositedTopLevel = root;
        root.ScalingChanged += HandleCompositedScalingChanged;
        InvalidateVisual();
    }

    private void HandleCompositedScalingChanged(object? sender, EventArgs e) => _compositedText?.InvalidateVisual();

    private void StopCompositedMarquee()
    {
        if (_compositedText is { } text)
        {
            _compositedText = null;
            if (_compositedTopLevel is not null)
            {
                _compositedTopLevel.ScalingChanged -= HandleCompositedScalingChanged;
                _compositedTopLevel = null;
            }
            if (ElementComposition.GetElementVisual(text) is { } visual)
            {
                // A hidden ancestor can defer the tree update. Queue a direct value on the compositor
                // to cancel both an installed and a pending animation. The client value is already zero,
                // so change it first to make the zero assignment part of the batch.
                visual.Translation = new Vector3D(1, 0, 0);
                visual.Translation = default;
            }
            VisualChildren.Remove(text);
            InvalidateVisual();
        }
    }

    private sealed class MarqueeTextVisual(AbstractMarqueeLabel owner) : Visual
    {
        public override void Render(DrawingContext context)
        {
            // The child uses the owner's shaped text and the same origin as TextBlock.Render.
            var padding = owner.GetLayoutPadding();

            var top = padding.Top;
            var heightDifference = owner.Bounds.Height - owner.TextLayout.Height;
            if (heightDifference < 0)
            {
                top += owner.VerticalAlignment switch
                {
                    VerticalAlignment.Center => heightDifference / 2,
                    VerticalAlignment.Bottom => heightDifference,
                    _ => 0
                };
            }

            var origin = new Point(padding.Left + owner.TextLayout.OverhangLeading - owner.TextLayout.TextLines[0].Start, top);
            owner.TextLayout.Draw(context, origin);
            owner.TextLayout.Draw(context, origin + new Point(owner._cycleWidth, 0));
        }
    }
}
