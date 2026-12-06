using System.Buffers;
using System.Text;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Controls;

internal sealed class TextRevealSegments : IDisposable
{
    private const int MaxSegments = 48;
    private const int MaxTextLength = 256;
    private readonly TextLayout _layout;
    private readonly List<TextEffectGlyphs.Run> _words = [];
    private readonly bool _useLines;

    internal TextRevealSegments(TextLayout layout, string? text, TextRevealGranularity granularity)
    {
        _layout = layout;
        if (granularity == TextRevealGranularity.WholeText)
        {
            return;
        }

        if (granularity != TextRevealGranularity.Line &&
            text is { Length: > 0 and <= MaxTextLength } &&
            TextEffectGlyphs.TryGetRuns(layout, MaxSegments, requireTintable: false, out var runs) &&
            TryBuildWords(runs, granularity == TextRevealGranularity.Auto))
        {
            return;
        }

        ReleaseWords();
        _useLines = layout.TextLines.Count <= MaxSegments;
    }

    internal int Count => _words.Count > 0 ? _words.Count : _useLines ? _layout.TextLines.Count : 1;

    private bool TryBuildWords(TextEffectGlyphs.Run[] runs, bool splitIdeographs)
    {
        foreach (var run in runs)
        {
            var glyphs = run.Glyphs.GlyphInfos;
            var characters = run.Glyphs.Characters;
            if (!run.Glyphs.IsLeftToRight || characters.IsEmpty)
            {
                return false;
            }

            var firstCluster = glyphs[0].GlyphCluster;
            double x = 0;
            var i = 0;
            while (i < glyphs.Count)
            {
                var first = i;
                var xStart = x;
                var start = glyphs[i].GlyphCluster - firstCluster;
                if (start < 0 || start >= characters.Length)
                {
                    return false;
                }

                var space = char.IsWhiteSpace(characters.Span[start]);
                var ideograph = splitIdeographs && IsIdeograph(characters.Span[start..]);
                do
                {
                    x += glyphs[i].GlyphAdvance;
                    i++;
                    if (i >= glyphs.Count || glyphs[i].GlyphCluster == glyphs[i - 1].GlyphCluster)
                    {
                        continue;
                    }

                    var next = glyphs[i].GlyphCluster - firstCluster;
                    if (next <= glyphs[i - 1].GlyphCluster - firstCluster || next >= characters.Length)
                    {
                        return false;
                    }

                    var rest = characters.Span[next..];
                    if (ideograph || space != char.IsWhiteSpace(rest[0]) ||
                        (splitIdeographs && IsIdeograph(rest)))
                    {
                        break;
                    }
                } while (i < glyphs.Count);

                if (space)
                {
                    continue;
                }

                if (_words.Count == MaxSegments)
                {
                    return false;
                }

                var end = i == glyphs.Count ? characters.Length : glyphs[i].GlyphCluster - firstCluster;
                var slice = new GlyphInfo[i - first];
                for (var j = 0; j < slice.Length; j++)
                {
                    var glyph = glyphs[first + j];
                    slice[j] = new GlyphInfo(glyph.GlyphIndex, glyph.GlyphCluster - firstCluster - start,
                    glyph.GlyphAdvance, glyph.GlyphOffset);
                }

                var part = new GlyphRun(run.Glyphs.GlyphTypeface, run.Glyphs.FontRenderingEmSize,
                    characters[start..end], slice, run.Glyphs.BaselineOrigin);
                _words.Add(new TextEffectGlyphs.Run(part, run.Origin + new Vector(xStart, 0), run.Foreground));
            }
        }

        return _words.Count > 0;
    }

    /// <summary>
    /// Whether the text starts with a character that CJK writing places without word spaces.
    /// </summary>
    private static bool IsIdeograph(ReadOnlySpan<char> text)
    {
        if (Rune.DecodeFromUtf16(text, out var rune, out _) != OperationStatus.Done)
        {
            return false;
        }

        return rune.Value is
            >= 0x3040 and <= 0x30FF or   // Hiragana and Katakana
            >= 0x31F0 and <= 0x31FF or   // Katakana phonetic extensions
            >= 0x3400 and <= 0x4DBF or   // CJK extension A
            >= 0x4E00 and <= 0x9FFF or   // CJK unified ideographs
            >= 0xF900 and <= 0xFAFF or   // CJK compatibility ideographs
            >= 0xFF66 and <= 0xFF9F or   // Half-width Katakana
            >= 0x20000 and <= 0x3134F;   // CJK extensions B to G
    }

    internal void Draw(DrawingContext context, Point origin, Visual owner, TextRevealMode mode,
                       double elapsed, double duration, double stagger, double offset)
    {
        double lineOffset = 0;
        for (var i = 0; i < Count; i++)
        {
            var progress = Math.Clamp((elapsed - i * stagger) / duration, 0, 1);
            if (progress > 0)
            {
                var eased = TextEffectMotion.Ease(owner, progress);
                var shift = mode == TextRevealMode.Slide ? (1 - eased) * offset : 0;
                var top = origin + new Vector(0, lineOffset);
                var height = _useLines ? _layout.TextLines[i].Height : _layout.Height;
                using var opacity = context.PushOpacity(eased);
                if (shift != 0 && _words.Count == 0)
                {
                    var width = double.IsFinite(_layout.MaxWidth) ? _layout.MaxWidth : _layout.Width;
                    using var clip = context.PushClip(new Rect(top.X - offset, top.Y - offset, width + 2 * offset, height + offset));
                    DrawSegment(context, i, top + new Vector(0, shift));
                }
                else
                {
                    DrawSegment(context, i, top + new Vector(0, shift));
                }
            }

            if (_useLines)
            {
                lineOffset += _layout.TextLines[i].Height;
            }
        }
    }

    private void DrawSegment(DrawingContext context, int index, Point origin)
    {
        if (_words.Count > 0)
        {
            _words[index].Draw(context, origin);
        }
        else if (_useLines)
        {
            _layout.TextLines[index].Draw(context, origin);
        }
        else
        {
            _layout.Draw(context, origin);
        }
    }

    private void ReleaseWords()
    {
        foreach (var word in _words)
        {
            word.Glyphs.Dispose();
        }

        _words.Clear();
    }

    public void Dispose() => ReleaseWords();
}
