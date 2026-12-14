using System.Globalization;
using AtomUI.Controls.Primitives;
using AtomUI.Media;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls.Documents;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Which part of the text receives the highlight style when the query matches.
/// </summary>
public enum TextHighlightMode
{
    /// <summary>
    /// Show the original text and still report matches.
    /// </summary>
    None,
    /// <summary>
    /// Style each non-overlapping match.
    /// </summary>
    Match,
    /// <summary>
    /// Style the entire text if at least one match exists.
    /// </summary>
    WholeText
}

/// <summary>
/// Displays literal search matches without modifying Text or the caller's inlines.
/// </summary>
public class HighlightableTextBlock : TextBlock
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="HighlightQuery" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> HighlightQueryProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, string?>(nameof(HighlightQuery));

    /// <summary>
    /// Identifies the <see cref="HighlightMode" /> property.
    /// </summary>
    public static readonly StyledProperty<TextHighlightMode> HighlightModeProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, TextHighlightMode>(nameof(HighlightMode), TextHighlightMode.Match);

    /// <summary>
    /// Identifies the <see cref="HighlightComparison" /> property.
    /// </summary>
    public static readonly StyledProperty<StringComparison> HighlightComparisonProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, StringComparison>(nameof(HighlightComparison),
            StringComparison.OrdinalIgnoreCase, validate: value => value is StringComparison.Ordinal or StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Identifies the <see cref="IsHighlightBoldEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHighlightBoldEnabledProperty =
        AvaloniaProperty.Register<HighlightableTextBlock, bool>(nameof(IsHighlightBoldEnabled), true);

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
    /// Identifies the <see cref="IsMatchFound" /> property.
    /// </summary>
    public static readonly DirectProperty<HighlightableTextBlock, bool> IsMatchFoundProperty =
        AvaloniaProperty.RegisterDirect<HighlightableTextBlock, bool>(nameof(IsMatchFound), block => block.IsMatchFound);

    /// <summary>
    /// Identifies the <see cref="MatchCount" /> property.
    /// </summary>
    public static readonly DirectProperty<HighlightableTextBlock, int> MatchCountProperty =
        AvaloniaProperty.RegisterDirect<HighlightableTextBlock, int>(nameof(MatchCount), block => block.MatchCount);

    /// <summary>
    /// A single literal search term. Null and empty strings clear the matches.
    /// </summary>
    public string? HighlightQuery
    {
        get => GetValue(HighlightQueryProperty);
        set => SetValue(HighlightQueryProperty, value);
    }

    /// <summary>
    /// The extent of the style. Defaults to individual matches.
    /// </summary>
    public TextHighlightMode HighlightMode
    {
        get => GetValue(HighlightModeProperty);
        set => SetValue(HighlightModeProperty, value);
    }

    /// <summary>
    /// Ordinal or OrdinalIgnoreCase (default). Ordinal matching keeps the source length of a match fixed.
    /// </summary>
    public StringComparison HighlightComparison
    {
        get => GetValue(HighlightComparisonProperty);
        set => SetValue(HighlightComparisonProperty, value);
    }

    /// <summary>
    /// Whether to make highlighted text at least bold. Defaults to true.
    /// </summary>
    public bool IsHighlightBoldEnabled
    {
        get => GetValue(IsHighlightBoldEnabledProperty);
        set => SetValue(IsHighlightBoldEnabledProperty, value);
    }

    /// <summary>
    /// Brush for matches. An explicit application brush takes precedence over contrast correction.
    /// Null preserves each original foreground unless a solid highlight fill calls for a contrast adjustment.
    /// </summary>
    public IBrush? HighlightForeground
    {
        get => GetValue(HighlightForegroundProperty);
        set => SetValue(HighlightForegroundProperty, value);
    }

    /// <summary>
    /// Background of highlighted spans. Null keeps the original run background.
    /// </summary>
    public IBrush? HighlightBackground
    {
        get => GetValue(HighlightBackgroundProperty);
        set => SetValue(HighlightBackgroundProperty, value);
    }

    /// <summary>
    /// Whether the current text contains at least one complete match.
    /// </summary>
    public bool IsMatchFound => MatchCount > 0;

    private List<(int Start, int End)>? _matches;

    /// <summary>
    /// The number of non-overlapping matches, independent of the display mode.
    /// </summary>
    public int MatchCount => _matches?.Count ?? 0;

    #endregion

    private static readonly AtomUI.Theme.Resources.ThemeTokenResolver s_highlightResolver = new();
    private int _textLength;
    private InstanceSurfaceTracker? _highlightTracker;
    private IDisposable? _highlightFillSubscription;
    private bool _attached;
    private InlineTextObserver? _inlineObserver;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == InlinesProperty)
        {
            _inlineObserver?.Replace(change.OldValue as InlineCollection, null);
            if (!string.IsNullOrEmpty(HighlightQuery))
            {
                ObserveInlines();
            }
            UpdateMatches();
        }
        else if (change.Property == HighlightQueryProperty || change.Property == HighlightComparisonProperty ||
                 change.Property == TextProperty)
        {
            if (change.Property == HighlightQueryProperty)
            {
                if (string.IsNullOrEmpty(HighlightQuery))
                {
                    _inlineObserver?.Replace(Inlines, null);
                    _inlineObserver = null;
                }
                else if (_inlineObserver is null)
                {
                    ObserveInlines();
                }
            }
            UpdateMatches();
        }
        else if (change.Property == HighlightBackgroundProperty || change.Property == HighlightForegroundProperty ||
                 change.Property == HighlightModeProperty || change.Property == IsHighlightBoldEnabledProperty)
        {
            if (change.Property == HighlightBackgroundProperty || change.Property == HighlightModeProperty)
            {
                UpdateObservation();
            }
            if (IsMatchFound)
            {
                InvalidateTextLayout();
            }
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true;
        UpdateObservation();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _attached = false;
        UpdateObservation();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override TextLayout CreateTextLayout(string? text)
    {
        if (_matches is null || HighlightMode == TextHighlightMode.None)
        {
            return base.CreateTextLayout(text);
        }

        IReadOnlyList<(int, int)> ranges = HighlightMode == TextHighlightMode.WholeText
            ? [(0, _textLength)] : _matches;
        return TextRangeSource.CreateLayout(this, GetMaxSizeFromConstraint(), text, _textRuns, ranges,
            HighlightText(), HighlightBackground, IsHighlightBoldEnabled ? FontWeight.Bold : null);
    }

    private void ObserveInlines()
    {
        _inlineObserver ??= new InlineTextObserver(UpdateMatches);
        _inlineObserver.Replace(null, Inlines);
    }

    private void UpdateMatches()
    {
        var oldCount = MatchCount;
        var query = HighlightQuery;
        var text = string.IsNullOrEmpty(query) ? null : Inlines is { Count: > 0 } ? Inlines.Text : Text;
        _textLength = text?.Length ?? 0;
        _matches = string.IsNullOrEmpty(text) ? null : FindMatches(text, query!, HighlightComparison);

        if (oldCount == 0 && !IsMatchFound)
        {
            return;
        }
        InvalidateTextLayout();
        if ((oldCount != 0) != IsMatchFound)
        {
            UpdateObservation();
            RaisePropertyChanged(IsMatchFoundProperty, oldCount != 0, IsMatchFound);
        }
        if (oldCount != MatchCount)
        {
            RaisePropertyChanged(MatchCountProperty, oldCount, MatchCount);
        }
    }

    private static List<(int, int)>? FindMatches(string text, string query, StringComparison comparison)
    {
        List<(int, int)>? matches = null;
        var index = text.IndexOf(query, comparison);
        if (index < 0)
        {
            return null;
        }

        // ASCII has no multi-code-unit graphemes except CRLF. Pay for the
        // boundary table only when a match exists and the text needs it.
        var boundaries = text.Contains("\r\n", StringComparison.Ordinal) || !System.Text.Ascii.IsValid(text)
            ? StringInfo.ParseCombiningCharacters(text) : null;
        while (index >= 0)
        {
            var end = index + query.Length;
            if (boundaries is null || (Array.BinarySearch(boundaries, index) >= 0 &&
                (end == text.Length || Array.BinarySearch(boundaries, end) >= 0)))
            {
                (matches ??= new()).Add((index, end));
                index = text.IndexOf(query, end, comparison);
            }
            else
            {
                index = text.IndexOf(query, index + 1, comparison);
            }
        }
        return matches;
    }

    private void UpdateObservation()
    {
        _highlightFillSubscription?.Dispose();
        _highlightFillSubscription = null;
        if (!_attached || !IsMatchFound || HighlightMode == TextHighlightMode.None ||
            HighlightBackground is not ISolidColorBrush fill)
        {
            _highlightTracker?.Dispose();
            return;
        }
        _highlightFillSubscription = SolidFillObserver.OnChanged([fill], InvalidateTextLayout);
        _highlightTracker ??= new InstanceSurfaceTracker(this, InvalidateTextLayout);
        _highlightTracker.Track(true);
    }

    // The text of a highlighted run on the highlight background: kept where it reads, otherwise fitted by the
    // language's LabelOnFill rule; an explicit HighlightForeground is kept.
    // A HighlightForeground the application sets (a local value or an application style) is explicit and kept; one a
    // template binds from its owner's token is the theme's and is fitted.
    private bool IsExplicitHighlightForeground() =>
        HighlightForeground is not null &&
        Avalonia.Diagnostics.AvaloniaObjectExtensions.GetDiagnostic(this, HighlightForegroundProperty).Priority is
            BindingPriority.LocalValue or BindingPriority.StyleTrigger or BindingPriority.Style;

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
}
