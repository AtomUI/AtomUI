using System.Diagnostics;
using AtomUI.Controls.Primitives;
using AtomUI.Media;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Data;
using Avalonia.VisualTree;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Selects how a <see cref="HighlightableTextBlock" /> marks the parts of its text that match its highlight
/// words. The values can be combined; <see cref="HighlightedMatch" /> takes precedence over
/// <see cref="HighlightedWhole" />.
/// </summary>
[Flags]
public enum TextBlockHighlightStrategy
{
    /// <summary>
    /// Gives each occurrence of the highlight words in the text its own highlighted run.
    /// </summary>
    HighlightedMatch = 0x01,
    /// <summary>
    /// Highlights the whole text as one run when it contains the highlight words. Ignored when
    /// <see cref="HighlightedMatch" /> is also set.
    /// </summary>
    HighlightedWhole = 0x02,
    /// <summary>
    /// Also renders the highlighted runs in bold. Has no effect unless <see cref="HighlightedMatch" /> or
    /// <see cref="HighlightedWhole" /> is set.
    /// </summary>
    BoldedMatch = 0x04,
    /// <summary>
    /// Has no effect: <see cref="HighlightableTextBlock" /> never reads this flag, and text that does not match
    /// is always shown.
    /// </summary>
    HideUnMatched = 0x8,
    /// <summary>
    /// Combines <see cref="HighlightedMatch" />, <see cref="BoldedMatch" /> and <see cref="HideUnMatched" />.
    /// This is the default of <see cref="HighlightableTextBlock.HighlightStrategy" />.
    /// </summary>
    All = HighlightedMatch | BoldedMatch | HideUnMatched
}

/// <summary>
/// A <see cref="TextBlock" /> that highlights the occurrences of <see cref="HighlightWords" /> in its text,
/// for example to show why an item matched a filter. The highlighting works by replacing the inherited
/// <c>Inlines</c>, so <c>Inlines</c> set directly are lost whenever the highlighting is rebuilt.
/// </summary>
public class HighlightableTextBlock : TextBlock
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="HighlightStrategy" /> property.
    /// </summary>
    public static readonly StyledProperty<TextBlockHighlightStrategy> HighlightStrategyProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, TextBlockHighlightStrategy>(nameof(HighlightStrategy), TextBlockHighlightStrategy.All);
    
    /// <summary>
    /// Identifies the <see cref="HighlightWords" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> HighlightWordsProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, string?>(nameof(HighlightWords));
    
    /// <summary>
    /// Identifies the <see cref="HighlightForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> HighlightForegroundProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, IBrush?>(nameof(HighlightForeground));
    
    /// <summary>
    /// Identifies the <see cref="HighlightBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> HighlightBackgroundProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, IBrush?>(nameof(HighlightBackground));
    
    /// <summary>
    /// Gets or sets which highlighting is applied to the text. The default is
    /// <see cref="TextBlockHighlightStrategy.All" />. Changing the value rebuilds the highlighting; a value
    /// that sets neither <see cref="TextBlockHighlightStrategy.HighlightedMatch" /> nor
    /// <see cref="TextBlockHighlightStrategy.HighlightedWhole" /> leaves the text unstyled.
    /// </summary>
    public TextBlockHighlightStrategy HighlightStrategy
    {
        get => GetValue(HighlightStrategyProperty);
        set => SetValue(HighlightStrategyProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the text to highlight in <c>Text</c>. The whole string is one search term, matched
    /// against the text ignoring case; it is not split into words. When <see langword="null" /> or empty, the
    /// inherited <c>Inlines</c> are cleared and the text is shown plain.
    /// </summary>
    public string? HighlightWords
    {
        get => GetValue(HighlightWordsProperty);
        set => SetValue(HighlightWordsProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the foreground of the highlighted runs. When <see langword="null" />, the runs use the
    /// foreground of the text block.
    /// </summary>
    public IBrush? HighlightForeground
    {
        get => GetValue(HighlightForegroundProperty);
        set => SetValue(HighlightForegroundProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the background of the highlighted runs. When <see langword="null" />, no background is
    /// painted behind them.
    /// </summary>
    public IBrush? HighlightBackground
    {
        get => GetValue(HighlightBackgroundProperty);
        set => SetValue(HighlightBackgroundProperty, value);
    }
    #endregion

    /// <summary>
    /// Rebuilds the highlighting when <see cref="HighlightStrategy" />, <see cref="HighlightWords" />,
    /// <see cref="HighlightForeground" />, <see cref="HighlightBackground" /> or the inherited <c>Text</c>
    /// changes. The base method is called first; call it from an override.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HighlightBackgroundProperty)
        {
            UpdateHighlightFillObservation();
        }
        if (change.Property == HighlightStrategyProperty ||
            change.Property == HighlightWordsProperty ||
            change.Property == HighlightBackgroundProperty ||
            change.Property == HighlightForegroundProperty ||
            change.Property == TextProperty)
        {
            NotifyBuildFilterHighlightRuns();
        }
        else if (change.Property == ForegroundProperty && HighlightBackground is not null && HighlightForeground is null)
        {
            // The highlighted text follows the inherited foreground; the runs are recolored, not rebuilt, so a color
            // transition of an ancestor does not rebuild the inlines on every frame.
            RefreshHighlightRunForegrounds();
        }
    }

    private bool _isAttached;
    private readonly List<Run> _highlightRuns = new();
    private InstanceSurfaceTracker? _highlightTracker;
    private IDisposable? _highlightFillSubscription;
    private static readonly AtomUI.Theme.Resources.ThemeTokenResolver s_highlightResolver = new();

    /// <summary>
    /// Follows the theme and a mutable highlight brush while a highlight background is shown.
    /// </summary>
    protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        UpdateHighlightFillObservation();
    }

    /// <summary>
    /// Releases the theme tracking and the brush subscription of the highlight background.
    /// </summary>
    protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        // The visual root is still reachable while this runs, so the release does not ask whether the block is attached.
        _isAttached = false;
        _highlightFillSubscription?.Dispose();
        _highlightFillSubscription = null;
        _highlightTracker?.Dispose();
        base.OnDetachedFromVisualTree(e);
    }

    // The highlight background is always the application's; its text follows the theme inks and the brush's color.
    private void UpdateHighlightFillObservation()
    {
        _highlightFillSubscription?.Dispose();
        var fill = _isAttached ? HighlightBackground as ISolidColorBrush : null;
        _highlightFillSubscription = fill is null ? null : SolidFillObserver.OnChanged([fill], NotifyBuildFilterHighlightRuns);
        _highlightTracker ??= new InstanceSurfaceTracker(this, NotifyBuildFilterHighlightRuns);
        _highlightTracker.Track(fill is not null);
    }

    // The text of a highlighted run on the highlight background: kept where it reads, otherwise fitted by the
    // language's LabelOnFill rule; an explicit HighlightForeground is kept.
    // A HighlightForeground the application sets (a local value or an application style) is explicit and kept; one a
    // template binds from its owner's token is the theme's and is fitted.
    private bool IsExplicitHighlightForeground() =>
        HighlightForeground is not null &&
        Avalonia.Diagnostics.AvaloniaObjectExtensions.GetDiagnostic(this, HighlightForegroundProperty).Priority is
            BindingPriority.LocalValue or BindingPriority.StyleTrigger or BindingPriority.Style;

    private void RefreshHighlightRunForegrounds()
    {
        var foreground = HighlightText();
        foreach (var run in _highlightRuns)
        {
            if (!Equals(run.Foreground, foreground))
            {
                run.Foreground = foreground;
            }
        }
    }

    private IBrush? HighlightText()
    {
        var text = HighlightForeground ?? Foreground;
        if (IsExplicitHighlightForeground() || HighlightBackground is not ISolidColorBrush fill ||
            text is not ISolidColorBrush ink || ThemeScope.ResolveContext(this)?.Snapshot is not { } snapshot)
        {
            return HighlightForeground;
        }
        var fillColor = fill.Color.SetAlphaF(fill.Color.GetAlphaF() * fill.Opacity);
        var preferred = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        if (fillColor.A == 0 || preferred.A == 0)
        {
            return HighlightForeground;
        }
        var inks = SurfaceInks.Read(s_highlightResolver, snapshot, this, preferred);
        var readable = InstanceSurface.Resolve(snapshot, SurfaceUsage.LabelOnFill, inks, new SurfaceColor(fillColor, true),
            []).Foreground;
        return readable == preferred ? HighlightForeground : new Avalonia.Media.Immutable.ImmutableSolidColorBrush(readable);
    }

    /// <summary>
    /// Rebuilds the inherited <c>Inlines</c> from <c>Text</c>, <see cref="HighlightWords" />,
    /// <see cref="HighlightStrategy" /> and the two highlight brushes. Clears <c>Inlines</c> when
    /// <see cref="HighlightWords" /> is <see langword="null" /> or empty, and leaves them untouched while
    /// <c>Text</c> is null or white space. Call the base method from an override to keep the highlighting up
    /// to date.
    /// </summary>
    protected virtual void NotifyBuildFilterHighlightRuns()
    {
        _highlightRuns.Clear();
        if (string.IsNullOrEmpty(HighlightWords))
        {
            Inlines = null;
            return;
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            return;
        }

        Debug.Assert(Text != null);

        var strategy        = HighlightStrategy;
        var highlightMatch  = (strategy & TextBlockHighlightStrategy.HighlightedMatch) == TextBlockHighlightStrategy.HighlightedMatch;
        var highlightWhole  = !highlightMatch && (strategy & TextBlockHighlightStrategy.HighlightedWhole) == TextBlockHighlightStrategy.HighlightedWhole;
        var bold            = (strategy & TextBlockHighlightStrategy.BoldedMatch) == TextBlockHighlightStrategy.BoldedMatch;

        // HideUnMatched is not read here and was not read by the implementation this one replaced, so unmatched
        // text is always shown.
        if (highlightWhole)
        {
            var single = new InlineCollection { CreateRun(Text, isHighlighted: true, bold) };
            Inlines = single;
            return;
        }

        var firstHighlightIndex = Text.IndexOf(HighlightWords, StringComparison.OrdinalIgnoreCase);
        if (firstHighlightIndex == -1)
        {
            var plainRuns = new InlineCollection();
            plainRuns.Add(CreateRun(Text, isHighlighted: false, bold: false));
            Inlines = plainRuns;
            return;
        }

        var highlightRanges = CalculateHighlightRanges(HighlightWords, Text, firstHighlightIndex);
        var runs            = new InlineCollection();

        var cursor = 0;
        foreach (var (start, end) in highlightRanges)
        {
            if (start > cursor)
            {
                runs.Add(CreateRun(Text.Substring(cursor, start - cursor), isHighlighted: false, bold: false));
            }
            runs.Add(CreateRun(Text.Substring(start, end - start), isHighlighted: highlightMatch, bold: highlightMatch && bold));
            cursor = end;
        }
        if (cursor < Text.Length)
        {
            runs.Add(CreateRun(Text.Substring(cursor), isHighlighted: false, bold: false));
        }

        Inlines = runs;
    }

    private Run CreateRun(string segment, bool isHighlighted, bool bold)
    {
        var run = new Run(segment);
        if (isHighlighted)
        {
            run.Foreground = HighlightText();
            run.Background = HighlightBackground;
            _highlightRuns.Add(run);
            if (bold)
            {
                run.FontWeight = FontWeight.Bold;
            }
        }
        return run;
    }
    
    /// <summary>
    /// Returns whether the character position <paramref name="pos" /> lies inside one of the half-open
    /// character ranges in <paramref name="ranges" />. This class does not call it.
    /// </summary>
    protected bool IsNeedHighlight(int pos, in List<(int, int)> ranges)
    {
        foreach (var range in ranges)
        {
            if (pos >= range.Item1 && pos < range.Item2)
            {
                return true;
            }
        }

        return false;
    }
    
    /// <summary>
    /// Returns the half-open character ranges (start index, exclusive end index) of the occurrences of
    /// <paramref name="highlightWords" /> in <paramref name="text" />, in order of appearance. Matching ignores
    /// case, occurrences do not overlap, and each range has the length of <paramref name="highlightWords" />.
    /// </summary>
    /// <param name="highlightWords">
    /// The text to find.
    /// </param>
    /// <param name="text">
    /// The text to search.
    /// </param>
    /// <param name="firstIndex">
    /// The index of the first occurrence. It is added as a range without being checked; the search for further
    /// occurrences starts after it. Pass -1 to get an empty list.
    /// </param>
    protected List<(int, int)> CalculateHighlightRanges(string highlightWords, string text, int firstIndex = 0)
    {
        var ranges          = new List<(int, int)>(1);
        var highlightLength = highlightWords.Length;
        var foundIndex      = firstIndex;
        
        while (true)
        {
            if (foundIndex == -1) // Nothing found, exit the loop.
            {
                break;
            }
                
            var currentIndex = foundIndex + highlightLength;
            ranges.Add((foundIndex, currentIndex));
            foundIndex = text.IndexOf(highlightWords, currentIndex, StringComparison.OrdinalIgnoreCase);
        }
        return ranges;
    }
}
