using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.TextFormatting;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Shows that text describes ongoing work: while active, the label dims and a full-strength band travels across it.
/// </summary>
public sealed class TextShimmer : TextBlock, IMotionAwareControl
{
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TextShimmer>(new StyledPropertyMetadata<bool>(true));

    /// <summary>
    /// Identifies the <see cref="IsActive" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<TextShimmer, bool>(nameof(IsActive));

    /// <summary>
    /// Identifies the <see cref="SweepDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> SweepDurationProperty =
        AvaloniaProperty.Register<TextShimmer, TimeSpan>(nameof(SweepDuration), TimeSpan.FromSeconds(1.8), coerce: static (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);

    /// <summary>
    /// Identifies the <see cref="HighlightBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> HighlightBrushProperty =
        AvaloniaProperty.Register<TextShimmer, IBrush?>(nameof(HighlightBrush));

    /// <summary>
    /// Whether this control permits the highlight to move.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the label should show a working state.
    /// </summary>
    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>
    /// The duration of one pass across the label. Zero keeps the original text.
    /// </summary>
    public TimeSpan SweepDuration
    {
        get => GetValue(SweepDurationProperty);
        set => SetValue(SweepDurationProperty, value);
    }

    /// <summary>
    /// The paint of the traveling band. When unset, the band draws the text in its foreground at full strength while the
    /// rest of the label is dimmed.
    /// </summary>
    public IBrush? HighlightBrush
    {
        get => GetValue(HighlightBrushProperty);
        set => SetValue(HighlightBrushProperty, value);
    }

    private const int MaxRuns = 48;

    // The opacity of the dimmed label while the shimmer runs. Text at ColorText keeps about 4.5:1 on a light container,
    // and the full-strength band stands out against it.
    private const double DimmedOpacity = 0.62;
    private static readonly TimeSpan s_rest = TimeSpan.FromMilliseconds(220);
    private static readonly TimeSpan s_fade = TimeSpan.FromMilliseconds(140);

    // Only the mask alpha is sampled; the RGB channels never reach the screen.
    private static readonly ImmutableLinearGradientBrush s_mask = new(
        [
            new ImmutableGradientStop(0, Colors.Transparent),
#pragma warning disable ATOMUIGEN044 // Only mask alpha is sampled; RGB never supplies a visible color.
            new ImmutableGradientStop(0.5, Colors.White),
#pragma warning restore ATOMUIGEN044
            new ImmutableGradientStop(1, Colors.Transparent)
        ],
        startPoint: new RelativePoint(0, 0.5, RelativeUnit.Relative),
        endPoint: new RelativePoint(1, 0.5, RelativeUnit.Relative));

    private readonly TextEffectSession _session;
    private TextLayout? _preparedLayout;
    private TextEffectGlyphs.Run[]? _runs;
    private double _runsLeft;
    private double _runsRight;
    private bool _running;
    private bool _exiting;
    private bool _unpaintable;
    private double _phase;

    // How far the label is dimmed, 0 to 1: it rises over s_fade when the shimmer starts and falls over s_fade when it
    // stops; the band fades with it.
    private double _dim;
    private TimeSpan _restRemaining;

    /// <summary>
    /// Creates a static label that can be activated to show a traveling highlight.
    /// </summary>
    public TextShimmer()
    {
        _session = new TextEffectSession(this, Evaluate, Advance);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _session.Attach();
        Evaluate();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Stop(reset: true);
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
        else if (change.Property == ForegroundProperty || change.Property == HighlightBrushProperty ||
                 change.Property == TextProperty || change.Property == InlinesProperty ||
                 change.Property == TextDecorationsProperty)
        {
            ClearPaint();
            Evaluate();
            InvalidateVisual();
        }
        else if (change.Property == IsActiveProperty || change.Property == SweepDurationProperty)
        {
            Evaluate();
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arranged = base.ArrangeOverride(finalSize);

        // TextBlock rebuilds its layout on every arrange. Prepare the highlight here, before rendering, and let a
        // new layout retry a label the previous layout could not paint.
        if (_preparedLayout is not null && !ReferenceEquals(_preparedLayout, TextLayout))
        {
            if (_running)
            {
                Prepare();
            }
            else if (_unpaintable)
            {
                ClearPaint();
                Evaluate();
            }
        }

        return arranged;
    }

    /// <inheritdoc />
    protected override void RenderTextLayout(DrawingContext context, Point origin)
    {
        // Rendering only reads the state prepared by layout and frame callbacks.
        var layout = TextLayout;
        if (!_running || _runs is not { Length: > 0 } runs || !ReferenceEquals(_preparedLayout, layout))
        {
            base.RenderTextLayout(context, origin);
            return;
        }

        // The label is drawn natively, only dimmed, so its brush, glyphs and baseline stay as the text block draws them.
        using (context.PushOpacity(1 - _dim * (1 - DimmedOpacity)))
        {
            base.RenderTextLayout(context, origin);
        }

        if (_phase <= 0 || _phase >= 1 || (HighlightBrush ?? Foreground) is not { } paint)
        {
            return;
        }

        var bandWidth = FontSize * 3.2;
        var sweep = FlowDirection == FlowDirection.RightToLeft ? 1 - _phase : _phase;
        var bandX = origin.X + _runsLeft - bandWidth + sweep * (_runsRight - _runsLeft + bandWidth);
        var band = new Rect(bandX, origin.Y - FontSize * 0.2, bandWidth, layout.Height + FontSize * 0.4);
        var visible = band.Intersect(new Rect(origin.X + _runsLeft, band.Y, _runsRight - _runsLeft, band.Height));
        if (visible.Width <= 0)
        {
            return;
        }

        using var clip = context.PushClip(visible);
        using var fade = context.PushOpacity(_dim);
        using var mask = context.PushOpacityMask(s_mask, band);
        foreach (var run in runs)
        {
            if (origin.X + run.Origin.X < visible.Right &&
                origin.X + run.Origin.X + run.Glyphs.Bounds.Width > visible.X)
            {
                run.Draw(context, origin, paint);
            }
        }
    }

    private bool CanHighlight => SweepDuration > TimeSpan.Zero && !string.IsNullOrEmpty(Text) &&
                                 TextEffectGlyphs.IsPlain(this) &&
                                 TextDecorations is not { Count: > 0 } &&
                                 (Foreground is ISolidColorBrush || HighlightBrush is not null);

    /// <summary>
    /// Caches the glyph runs of the current layout, or stops the highlight when they cannot be tinted.
    /// </summary>
    private bool Prepare()
    {
        var layout = TextLayout;
        if (ReferenceEquals(_preparedLayout, layout))
        {
            return !_unpaintable;
        }

        _preparedLayout = layout;
        if (!TextEffectGlyphs.TryGetRuns(layout, MaxRuns, requireTintable: true, out var runs))
        {
            // Keep the prepared layout so only a new layout can retry the highlight.
            _runs = null;
            _unpaintable = true;
            _running = false;
            _exiting = false;
            _phase = 0;
            _dim = 0;
            _restRemaining = TimeSpan.Zero;
            _session.Disarm();
            InvalidateVisual();
            return false;
        }

        _runs = runs;
        _runsLeft = double.PositiveInfinity;
        _runsRight = double.NegativeInfinity;
        foreach (var run in runs)
        {
            _runsLeft = Math.Min(_runsLeft, run.Origin.X);
            _runsRight = Math.Max(_runsRight, run.Origin.X + run.Glyphs.Bounds.Width);
        }

        return true;
    }

    private void Evaluate()
    {
        if ((!IsActive && !_running) || !CanHighlight || _session.Root is null)
        {
            Stop(reset: true);
            return;
        }

        if (_unpaintable)
        {
            // Viewport and policy changes cannot make the same layout paintable. Restarting here would
            // advance an invisible highlight on every frame until the text is arranged again.
            _session.Disarm();
            return;
        }

        _session.Arm();
        if (!_session.CanPlay)
        {
            Stop(reset: !_session.HasPermission || !IsActive, keepArmed: IsActive);
            return;
        }

        if (!IsActive)
        {
            if (!_exiting)
            {
                if (_dim <= 0)
                {
                    Stop(reset: true);
                    return;
                }

                // The label returns to full strength and the band fades out over s_fade.
                _exiting = true;
                _session.Start();
            }
        }
        else if (!_running || _exiting)
        {
            _exiting = false;
            _running = true;
            _session.Start(_restRemaining);
            _restRemaining = TimeSpan.Zero;
        }
    }

    private void Advance(TimeSpan delta)
    {
        // A layout pass still pending will arrange and prepare the next layout itself.
        if (IsMeasureValid && IsArrangeValid && !Prepare())
        {
            return;
        }

        var fade = delta.TotalMilliseconds / s_fade.TotalMilliseconds;
        if (_exiting)
        {
            _dim = Math.Max(0, _dim - fade);
            _phase = Math.Min(1, _phase + delta.TotalMilliseconds / SweepDuration.TotalMilliseconds);
            if (_dim <= 0)
            {
                Stop(reset: true);
                return;
            }
        }
        else
        {
            _dim = Math.Min(1, _dim + fade);
            _phase += delta.TotalMilliseconds / SweepDuration.TotalMilliseconds;
            if (_phase >= 1)
            {
                // The label stays dimmed through the pause between sweeps.
                _phase = 0;
                _session.Start(s_rest);
            }
        }

        InvalidateVisual();
    }

    private void Stop(bool reset, bool keepArmed = false)
    {
        var wasRunning = _running;
        if (wasRunning && !reset)
        {
            _restRemaining = _session.RemainingDelay;
        }

        _running = false;
        _exiting = false;
        if (keepArmed)
        {
            _session.Stop();
        }
        else
        {
            _session.Disarm();
        }

        if (reset)
        {
            _phase = 0;
            _dim = 0;
            _restRemaining = TimeSpan.Zero;
        }

        ClearPaint();

        if (wasRunning)
        {
            InvalidateVisual();
        }
    }

    private void ClearPaint()
    {
        _preparedLayout = null;
        _runs = null;
        _unpaintable = false;
    }
}
