using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Desktop.Controls;

// The formatter asks for runs at source offsets, including offsets inside a previous
// run after a wrap. Intersect each request with both the original run and the next
// style boundary. The caller's text, inlines and brushes stay owned by the caller.
internal sealed class TextRangeSource : ITextSource
{
    private readonly string _text;
    private readonly IReadOnlyList<TextRun>? _runs;
    private readonly TextRunProperties _defaults;
    private readonly IReadOnlyList<(int Start, int End)> _ranges;
    private readonly IBrush? _foreground;
    private readonly IBrush? _background;
    private readonly FontWeight? _weight;
    private TextRunProperties? _original;
    private TextRunProperties? _styled;

    private TextRangeSource(string? text, IReadOnlyList<TextRun>? runs, TextRunProperties defaults,
        IReadOnlyList<(int Start, int End)> ranges, IBrush? foreground, IBrush? background, FontWeight? weight)
    {
        _text = text ?? string.Empty;
        _runs = runs;
        _defaults = defaults;
        _ranges = ranges;
        _foreground = foreground;
        _background = background;
        _weight = weight;
    }

    internal static TextLayout CreateLayout(Avalonia.Controls.TextBlock owner, Size size, string? text,
        IReadOnlyList<TextRun>? runs, IReadOnlyList<(int Start, int End)> ranges,
        IBrush? foreground, IBrush? background = null, FontWeight? weight = null)
    {
        var typeface = new Typeface(owner.FontFamily, owner.FontStyle, owner.FontWeight, owner.FontStretch,
            owner.FontVariations);
        var defaults = new GenericTextRunProperties(typeface, owner.FontSize, owner.TextDecorations,
            owner.Foreground, fontFeatures: owner.FontFeatures);
        var paragraph = new GenericTextParagraphProperties(owner.FlowDirection,
            owner.IsMeasureValid ? owner.TextAlignment : TextAlignment.Left, true, false, defaults,
            owner.TextWrapping, owner.LineHeight, 0, owner.LetterSpacing);
        if (owner.LineSpacing != 0)
        {
            SetLineSpacing(paragraph, owner.LineSpacing);
        }
        var source = new TextRangeSource(text, runs, defaults, ranges, foreground, background, weight);
        return new TextLayout(source, paragraph, owner.TextTrimming, size.Width, size.Height, owner.MaxLines,
            GetRunCache(owner) ??= new TextRunCache());
    }

    // Reuse Avalonia 12.2.1's cache across measure and arrange. The owner already
    // invalidates its shaped buffers when text, styling or the selection changes.
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_textRunCache")]
    private static extern ref TextRunCache? GetRunCache(Avalonia.Controls.TextBlock owner);

    // Avalonia 12.2.1 keeps the paragraph setter internal. Its public constructor
    // accepts only letter spacing. Match TextBlock without reflection or a second layout.
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_LineSpacing")]
    private static extern void SetLineSpacing(TextParagraphProperties paragraph, double spacing);

    public TextRun GetTextRun(int textSourceIndex)
    {
        if (_runs is null)
        {
            return textSourceIndex >= _text.Length
                ? new TextEndOfParagraph()
                : Slice(textSourceIndex, _text.AsMemory(textSourceIndex), _defaults);
        }

        var offset = textSourceIndex;
        foreach (var run in _runs)
        {
            if (offset < run.Length)
            {
                return run is TextCharacters characters
                    ? Slice(textSourceIndex, characters.Text.Slice(offset), characters.Properties)
                    : run;
            }
            offset -= run.Length;
        }
        return new TextEndOfParagraph();
    }

    private TextRun Slice(int index, ReadOnlyMemory<char> text, TextRunProperties properties)
    {
        var low = 0;
        var high = _ranges.Count;
        while (low < high)
        {
            var middle = low + (high - low) / 2;
            if (_ranges[middle].End <= index)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        if (low == _ranges.Count)
        {
            return new TextCharacters(text, properties);
        }

        var (start, end) = _ranges[low];
        var inside = index >= start;
        var length = Math.Min(text.Length, (inside ? end : start) - index);
        return new TextCharacters(text.Slice(0, length), inside ? Style(properties) : properties);
    }

    private TextRunProperties Style(TextRunProperties original)
    {
        if (ReferenceEquals(_original, original) && _styled is not null)
        {
            return _styled;
        }

        var face = original.Typeface;
        if (_weight is { } weight && face.Weight < weight)
        {
            face = new Typeface(face.FontFamily, face.Style, weight, face.Stretch, face.FontVariations);
        }

        _original = original;
        _styled = new GenericTextRunProperties(face, original.FontRenderingEmSize, original.TextDecorations,
            _foreground ?? original.ForegroundBrush, _background ?? original.BackgroundBrush,
            original.BaselineAlignment, original.CultureInfo, original.FontFeatures);
        return _styled;
    }
}
