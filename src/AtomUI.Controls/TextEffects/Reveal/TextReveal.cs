using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Reveals display text without changing its layout or accessibility semantics.
/// </summary>
public sealed class TextReveal : TextBlock, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TextReveal>(new StyledPropertyMetadata<bool>(true));

    /// <summary>
    /// Identifies the <see cref="Trigger" /> property.
    /// </summary>
    public static readonly StyledProperty<TextRevealTrigger> TriggerProperty =
        AvaloniaProperty.Register<TextReveal, TextRevealTrigger>(nameof(Trigger));

    /// <summary>
    /// Identifies the <see cref="Mode" /> property.
    /// </summary>
    public static readonly StyledProperty<TextRevealMode> ModeProperty =
        AvaloniaProperty.Register<TextReveal, TextRevealMode>(nameof(Mode));

    /// <summary>
    /// Identifies the <see cref="Granularity" /> property.
    /// </summary>
    public static readonly StyledProperty<TextRevealGranularity> GranularityProperty =
        AvaloniaProperty.Register<TextReveal, TextRevealGranularity>(nameof(Granularity));

    /// <summary>
    /// Identifies the <see cref="Delay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> DelayProperty =
        AvaloniaProperty.Register<TextReveal, TimeSpan>(nameof(Delay), TimeSpan.Zero, coerce: static (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);

    /// <summary>
    /// Identifies the <see cref="StaggerDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> StaggerDelayProperty =
        AvaloniaProperty.Register<TextReveal, TimeSpan>(nameof(StaggerDelay), TimeSpan.FromMilliseconds(35), coerce: static (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<TextReveal>(new StyledPropertyMetadata<TimeSpan>(TimeSpan.FromMilliseconds(420), coerce: static (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value));

    /// <summary>
    /// Identifies the <see cref="ViewportThreshold" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ViewportThresholdProperty =
        AvaloniaProperty.Register<TextReveal, double>(nameof(ViewportThreshold), 0.45, validate: static value => value is >= 0 and <= 1);

    /// <summary>
    /// Identifies the <see cref="IsViewportReplayEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsViewportReplayEnabledProperty =
        AvaloniaProperty.Register<TextReveal, bool>(nameof(IsViewportReplayEnabled), false);

    /// <summary>
    /// Whether this control permits motion.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// When the entrance may play automatically.
    /// </summary>
    public TextRevealTrigger Trigger
    {
        get => GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    /// <summary>
    /// The visual treatment used during the entrance.
    /// </summary>
    public TextRevealMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// The preferred grouping of text for slide and fade.
    /// </summary>
    public TextRevealGranularity Granularity
    {
        get => GetValue(GranularityProperty);
        set => SetValue(GranularityProperty, value);
    }

    /// <summary>
    /// The wait before the first part appears.
    /// </summary>
    public TimeSpan Delay
    {
        get => GetValue(DelayProperty);
        set => SetValue(DelayProperty, value);
    }

    /// <summary>
    /// The requested delay between parts, subject to the total stagger limit.
    /// </summary>
    public TimeSpan StaggerDelay
    {
        get => GetValue(StaggerDelayProperty);
        set => SetValue(StaggerDelayProperty, value);
    }

    /// <summary>
    /// The time taken by a single part of the entrance.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// The fraction of the reachable viewport area that triggers entry. Partly visible text that stays below it
    /// while the viewport is still reveals after a short pause.
    /// </summary>
    public double ViewportThreshold
    {
        get => GetValue(ViewportThresholdProperty);
        set => SetValue(ViewportThresholdProperty, value);
    }

    /// <summary>
    /// Whether the viewport trigger can replay after the text leaves completely.
    /// </summary>
    public bool IsViewportReplayEnabled
    {
        get => GetValue(IsViewportReplayEnabledProperty);
        set => SetValue(IsViewportReplayEnabledProperty, value);
    }

    #endregion

    // How long partly visible text below the threshold waits for the viewport to stop moving before it
    // reveals anyway, so text that can never reach the threshold does not stay hidden.
    private static readonly TimeSpan s_entrySettleDelay = TimeSpan.FromMilliseconds(600);

    private readonly TextEffectSession _session;
    private TextLayout? _preparedLayout;
    private TextRevealSegments? _segments;
    private double _wipeLeft;
    private double _wipeWidth;
    private bool _pending;
    private bool _playing;
    private bool _settling;
    private double _elapsed;

    /// <summary>
    /// Creates a text reveal with the default entrance settings.
    /// </summary>
    public TextReveal()
    {
        _session = new TextEffectSession(this, Evaluate, Advance);
    }

    /// <summary>
    /// Restarts the entrance if the text is already laid out, visible, and allowed to animate.
    /// </summary>
    public void Replay()
    {
        if (!_session.IsInViewport)
        {
            return;
        }

        _session.Arm();
        if (_session.CanPlay && CanReveal)
        {
            Begin();
        }
        else if (!_pending)
        {
            Finish();
        }
    }

    private bool CanReveal => !string.IsNullOrEmpty(Text) && TextEffectGlyphs.IsPlain(this) &&
                              MotionDuration > TimeSpan.Zero;

    /// <summary>
    /// Whether the text stays hidden because a viewport entrance can still play it.
    /// </summary>
    private bool IsAwaitingEntrance => _pending && Trigger == TextRevealTrigger.OnEnterViewport && CanReveal &&
                                       _session.CanAnimate;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _session.Attach();
        _pending = Trigger != TextRevealTrigger.Manual;
        if (_pending)
        {
            _session.Arm();
            Evaluate();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Finish();
        _session.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_session is null)
        {
            return;
        }

        if (change.Property == IsMotionEnabledProperty || change.Property == TextEffectMotion.IsEnabledProperty ||
            change.Property == AtomUI.Theme.ThemeScope.ContextProperty)
        {
            _session.RefreshPolicy();
        }
        else if (change.Property == ViewportThresholdProperty)
        {
            Evaluate();
        }
        else if (change.Property == TextProperty || change.Property == ModeProperty ||
                 change.Property == GranularityProperty || change.Property == MotionDurationProperty ||
                 change.Property == TriggerProperty || change.Property == DelayProperty ||
                 change.Property == StaggerDelayProperty || change.Property == InlinesProperty)
        {
            if (_playing)
            {
                Finish();
            }
            else
            {
                Evaluate();
                InvalidateVisual();
            }
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arranged = base.ArrangeOverride(finalSize);

        // TextBlock rebuilds its layout on every arrange; rebuild the entrance geometry before rendering.
        if (_playing && !ReferenceEquals(_preparedLayout, TextLayout))
        {
            Prepare();
        }

        return arranged;
    }

    /// <inheritdoc />
    protected override void RenderTextLayout(DrawingContext context, Point origin)
    {
        // Rendering only reads the state prepared by layout and frame callbacks.
        if (!_playing)
        {
            if (!IsAwaitingEntrance)
            {
                base.RenderTextLayout(context, origin);
            }

            return;
        }

        var layout = TextLayout;
        if (!ReferenceEquals(layout, _preparedLayout))
        {
            // The next arrange or frame prepares this layout; showing it unrevealed meanwhile keeps the entrance.
            return;
        }

        if (Mode == TextRevealMode.Wipe)
        {
            var progress = TextEffectMotion.Ease(this, Math.Clamp(_elapsed / MotionDuration.TotalMilliseconds, 0, 1));
            var width = _wipeWidth * progress;
            var start = origin.X + _wipeLeft;
            if (FlowDirection == FlowDirection.RightToLeft)
            {
                start += _wipeWidth - width;
            }

            using var clip = context.PushClip(new Rect(start, origin.Y - FontSize, width, layout.Height + 2 * FontSize));
            layout.Draw(context, origin);
            return;
        }

        _segments?.Draw(context, origin, this, Mode, _elapsed, MotionDuration.TotalMilliseconds,
            GetStagger(), FontSize * 0.35);
    }

    private void Prepare()
    {
        var layout = TextLayout;
        _segments?.Dispose();
        _segments = null;
        if (Mode == TextRevealMode.Wipe)
        {
            PrepareWipe(layout);
        }
        else
        {
            _segments = new TextRevealSegments(layout, Text, Granularity);
        }

        _preparedLayout = layout;
    }

    private void PrepareWipe(TextLayout layout)
    {
        var left = double.PositiveInfinity;
        var right = double.NegativeInfinity;
        foreach (var line in layout.TextLines)
        {
            if (line.Width <= 0)
            {
                continue;
            }

            // Preserve alignment and glyph overhangs without reserving sweep time for empty control width.
            left = Math.Min(left, line.Start + Math.Min(0, line.OverhangLeading));
            right = Math.Max(right, line.Start + line.Width - Math.Min(0, line.OverhangTrailing));
        }

        _wipeLeft = double.IsFinite(left) ? left : 0;
        _wipeWidth = double.IsFinite(right) ? Math.Max(0, right - _wipeLeft) : 0;
    }

    private double GetStagger()
    {
        var count = _segments?.Count ?? 1;
        return Math.Min(StaggerDelay.TotalMilliseconds, 250d / Math.Max(1, count - 1));
    }

    private void Evaluate()
    {
        if (_playing)
        {
            if (_session.CanPlay && CanReveal)
            {
                return;
            }

            // A single viewport exit can finish the current entrance and arm the next one.
            Finish();
        }

        if (!_session.HasViewport)
        {
            return;
        }

        if (!_session.IsInViewport)
        {
            StopSettling();
            if (!_pending && IsViewportReplayEnabled && Trigger == TextRevealTrigger.OnEnterViewport)
            {
                _pending = true;
                _session.Arm();
                InvalidateVisual();
            }

            return;
        }

        if (!_pending)
        {
            return;
        }

        // Visible text that cannot animate now is shown as it is; starting later would hide it and replay.
        if (Trigger == TextRevealTrigger.Manual || !_session.CanPlay || !CanReveal)
        {
            Finish();
        }
        else if (Trigger != TextRevealTrigger.OnEnterViewport || _session.GetCoverage() >= ViewportThreshold)
        {
            Begin();
        }
        else
        {
            // Every viewport change restarts the wait, so scrolling past the text keeps it pending.
            _settling = true;
            _session.Start(s_entrySettleDelay);
        }
    }

    private void Begin()
    {
        _pending = false;
        _settling = false;
        _playing = true;
        _elapsed = 0;
        Prepare();
        _session.Start(Delay);
        InvalidateVisual();
    }

    private void Advance(TimeSpan delta)
    {
        if (!_playing)
        {
            // The viewport stayed still with the text partly visible below the threshold.
            if (_settling)
            {
                _settling = false;
                _session.Stop();
                if (_pending && _session.CanPlay && CanReveal)
                {
                    Begin();
                }
            }

            return;
        }

        // A layout pass still pending will arrange and prepare the next layout itself.
        if (IsMeasureValid && IsArrangeValid && !ReferenceEquals(_preparedLayout, TextLayout))
        {
            Prepare();
        }

        _elapsed += delta.TotalMilliseconds;
        var finished = _elapsed >= MotionDuration.TotalMilliseconds + ((_segments?.Count ?? 1) - 1) * GetStagger();
        if (finished)
        {
            Finish();
        }
        else
        {
            InvalidateVisual();
        }
    }

    private void StopSettling()
    {
        if (_settling)
        {
            _settling = false;
            _session.Stop();
        }
    }

    private void Finish()
    {
        _pending = false;
        _playing = false;
        _settling = false;
        _session.Disarm();
        _segments?.Dispose();
        _segments = null;
        _preparedLayout = null;
        InvalidateVisual();
    }
}
