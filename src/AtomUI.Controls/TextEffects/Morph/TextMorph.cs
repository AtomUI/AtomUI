using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Transitions between successive single-line labels.
/// </summary>
public sealed class TextMorph : TextBlock, IMotionAwareControl
{
    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TextMorph>(new StyledPropertyMetadata<bool>(true));

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<TextMorph>(new StyledPropertyMetadata<TimeSpan>(TimeSpan.FromMilliseconds(200), coerce: static (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value));

    /// <summary>
    /// Whether this control permits label transitions.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// The duration of the label transition.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    // A label that fell below this opacity no longer reads; dropping it cannot be seen.
    private const double MinVisibleOpacity = 0.02;
    private const int MaxOutgoing = 2;

    private readonly TextEffectSession _session;
    private readonly List<Outgoing> _outgoing = [];
    private string? _displayedText;
    private TextLayout? _preparedTarget;
    private bool _playing;
    private bool _retargetPending;
    private double _elapsed;

    /// <summary>
    /// Creates a text morph with the default transition duration.
    /// </summary>
    public TextMorph()
    {
        _session = new TextEffectSession(this, Evaluate, Advance);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _session.Attach();
        _displayedText = Text;
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Settle();
        _displayedText = null;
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

        if (change.Property == TextProperty)
        {
            ChangeText();
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == TextEffectMotion.IsEnabledProperty ||
                 change.Property == AtomUI.Theme.ThemeScope.ContextProperty)
        {
            _session.RefreshPolicy();
        }
        else if (_playing && (change.Property == MotionDurationProperty || change.Property == FontFamilyProperty ||
                              change.Property == FontSizeProperty || change.Property == FontStyleProperty ||
                              change.Property == FontWeightProperty || change.Property == FontStretchProperty ||
                              change.Property == FontFeaturesProperty || change.Property == FontVariationsProperty ||
                              change.Property == FlowDirectionProperty || change.Property == LetterSpacingProperty ||
                              change.Property == LineHeightProperty || change.Property == LineSpacingProperty ||
                              change.Property == TextAlignmentProperty || change.Property == TextWrappingProperty ||
                              change.Property == TextTrimmingProperty || change.Property == ForegroundProperty ||
                              change.Property == InlinesProperty))
        {
            Settle();
        }
    }

    private void ChangeText()
    {
        var previous = _displayedText;
        _displayedText = Text;
        if (!CanTransition(Text) || !CanTransition(previous) || !_session.IsInViewport)
        {
            Settle();
            return;
        }

        _session.Arm();
        if (!_session.CanPlay || MotionDuration == TimeSpan.Zero)
        {
            Settle();
            return;
        }

        // Freeze every visible label where it is, then let all of them fade out together. The label that was
        // still entering joins them, so a quick succession of texts never drops a partly visible label.
        var progress = _playing ? Progress : 1;
        var offset = FontSize * 0.25;
        for (var i = _outgoing.Count - 1; i >= 0; i--)
        {
            var label = _outgoing[i];
            label.Opacity *= 1 - progress;
            label.Offset -= progress * offset;
            if (label.Opacity < MinVisibleOpacity)
            {
                label.Dispose();
                _outgoing.RemoveAt(i);
            }
        }

        _outgoing.Add(new Outgoing(previous!, progress, (1 - progress) * offset));
        while (_outgoing.Count > MaxOutgoing)
        {
            var faintest = 0;
            for (var i = 1; i < _outgoing.Count; i++)
            {
                if (_outgoing[i].Opacity < _outgoing[faintest].Opacity)
                {
                    faintest = i;
                }
            }

            _outgoing[faintest].Dispose();
            _outgoing.RemoveAt(faintest);
        }

        _playing = true;
        _retargetPending = true;
        _preparedTarget = null;
        _elapsed = 0;
        _session.Start();
        InvalidateVisual();
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arranged = base.ArrangeOverride(finalSize);

        // TextBlock rebuilds its layout on every arrange; match the outgoing labels to it before rendering.
        if (_playing && !ReferenceEquals(_preparedTarget, TextLayout))
        {
            Prepare();
        }

        return arranged;
    }

    /// <inheritdoc />
    protected override void RenderTextLayout(DrawingContext context, Point origin)
    {
        // Rendering only reads the state prepared by layout and frame callbacks.
        var target = TextLayout;
        if (!_playing || !ReferenceEquals(_preparedTarget, target))
        {
            base.RenderTextLayout(context, origin);
            return;
        }

        var progress = Progress;
        var offset = FontSize * 0.25;
        using var clip = context.PushClip(new Rect(Bounds.Size));
        foreach (var label in _outgoing)
        {
            using (context.PushOpacity(label.Opacity * (1 - progress)))
            {
                label.Layout!.Draw(context, origin + new Vector(0, label.Offset - offset * progress));
            }
        }

        using (context.PushOpacity(progress))
        {
            target.Draw(context, origin + new Vector(0, offset * (1 - progress)));
        }
    }

    /// <summary>
    /// Lays out the outgoing labels against the current target, or settles when the transition cannot be drawn.
    /// </summary>
    private void Prepare()
    {
        var target = TextLayout;
        if (target.TextLines.Count != 1 || !TextEffectGlyphs.IsPlain(this))
        {
            Settle();
            return;
        }

        foreach (var label in _outgoing)
        {
            if (label.Layout is { } previous &&
                (previous.MaxWidth != target.MaxWidth || previous.MaxHeight != target.MaxHeight))
            {
                if (!_retargetPending)
                {
                    // The slot changed for another reason, such as a resized parent.
                    Settle();
                    return;
                }

                // A text update changes the natural slot width while the old labels exit.
                label.ClearLayout();
            }
        }

        _retargetPending = false;
        foreach (var label in _outgoing)
        {
            label.Layout ??= new TextLayout(label.Text,
                new Typeface(FontFamily, FontStyle, FontWeight, FontStretch, FontVariations),
                FontSize, Foreground, TextAlignment, TextWrapping, TextTrimming, TextDecorations, FlowDirection,
                target.MaxWidth, target.MaxHeight, LineHeight, LetterSpacing, MaxLines, FontFeatures);
            if (label.Layout.TextLines.Count != 1)
            {
                Settle();
                return;
            }
        }

        _preparedTarget = target;
    }

    private double Progress => TextEffectMotion.Ease(this,
        Math.Clamp(_elapsed / MotionDuration.TotalMilliseconds, 0, 1));

    private static bool CanTransition(string? text) =>
        !string.IsNullOrEmpty(text) && text.AsSpan().IndexOfAny("\r\n\u2028\u2029") < 0;

    private void Evaluate()
    {
        if (_playing && !_session.CanPlay)
        {
            Settle();
        }
    }

    private void Advance(TimeSpan delta)
    {
        _elapsed += delta.TotalMilliseconds;
        if (_elapsed >= MotionDuration.TotalMilliseconds)
        {
            Settle();
            return;
        }

        // A layout pass still pending will arrange and prepare the next layout itself.
        if (IsMeasureValid && IsArrangeValid && !ReferenceEquals(_preparedTarget, TextLayout))
        {
            Prepare();
        }

        if (_playing)
        {
            InvalidateVisual();
        }
    }

    private void Settle()
    {
        var wasPlaying = _playing;
        _playing = false;
        _retargetPending = false;
        _preparedTarget = null;
        _session.Disarm();
        foreach (var label in _outgoing)
        {
            label.Dispose();
        }

        _outgoing.Clear();
        if (wasPlaying)
        {
            InvalidateVisual();
        }
    }

    private sealed class Outgoing(string text, double opacity, double offset) : IDisposable
    {
        internal string Text { get; } = text;
        internal double Opacity { get; set; } = opacity;
        internal double Offset { get; set; } = offset;
        internal TextLayout? Layout { get; set; }

        internal void ClearLayout()
        {
            Layout?.Dispose();
            Layout = null;
        }

        public void Dispose() => ClearLayout();
    }
}
