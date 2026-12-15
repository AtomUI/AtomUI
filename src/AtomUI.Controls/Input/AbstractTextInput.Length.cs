using System.Globalization;
using System.Text;

namespace AtomUI.Controls;

public abstract partial class AbstractTextInput
{
    /// <summary>
    /// Counts the units used by the counter and the length limit.
    /// </summary>
    /// <param name="text">
    /// The text to measure. A null value counts as empty.
    /// </param>
    /// <returns>
    /// The number of UTF-16 units or text elements.
    /// </returns>
    protected int GetTextLength(string? text) => TextLengthMode == TextLengthMode.TextElement
        ? CountElements(text.AsSpan())
        : text?.Length ?? 0;

    private static int CountElements(ReadOnlySpan<char> text)
    {
        if (Ascii.IsValid(text) && !text.Contains('\r'))
        {
            return text.Length;
        }

        var count = 0;
        while (!text.IsEmpty)
        {
            text = text[StringInfo.GetNextTextElementLength(text)..];
            count++;
        }
        return count;
    }

    private static int PrefixLength(ReadOnlySpan<char> text, int maximum)
    {
        if (maximum <= 0)
        {
            return 0;
        }
        if (maximum >= text.Length)
        {
            return text.Length;
        }

        // The next character can extend the last element, even when the prefix itself is ASCII.
        var prefix = text[..(maximum + 1)];
        if (Ascii.IsValid(prefix) && !prefix.Contains('\r'))
        {
            return maximum;
        }

        var offset = 0;
        while (maximum > 0)
        {
            offset += StringInfo.GetNextTextElementLength(text[offset..]);
            maximum--;

            // Each remaining text element consumes at least one UTF-16 code unit.
            if (text.Length - offset <= maximum)
            {
                return text.Length;
            }
        }
        return offset;
    }

    private static int Utf16PrefixLength(ReadOnlySpan<char> text, int maximum)
    {
        var end = Math.Clamp(maximum, 0, text.Length);
        if (end > 0 && end < text.Length && char.IsSurrogatePair(text[end - 1], text[end]))
        {
            end--;
        }
        return end;
    }

    private int LimitedLength(string value)
    {
        var maximum = MaxLength;
        if (maximum <= 0 || value.Length <= maximum)
        {
            return value.Length;
        }

        return TextLengthMode == TextLengthMode.TextElement
            ? PrefixLength(value, maximum)
            : Utf16PrefixLength(value, maximum);
    }

    private void ApplyLengthLimit()
    {
        if (!IsComposing && Text is { } value)
        {
            var length = LimitedLength(value);
            if (length != value.Length)
            {
                SetCurrentValue(TextProperty, value[..length]);
                return;
            }
        }
        UpdateCount();
    }

    private (int Start, int End) ReplacementRange()
    {
        return SelectionStart == SelectionEnd
            ? (CaretIndex, CaretIndex)
            : (Math.Min(SelectionStart, SelectionEnd), Math.Max(SelectionStart, SelectionEnd));
    }

    private int InsertionLength(string text, int start, int end, ReadOnlySpan<char> insertion)
    {
        var available = MaxLength - (text.Length - (end - start));
        if (insertion.Length <= available)
        {
            return insertion.Length;
        }
        // CRLF is the only multi-unit text element in ASCII.
        if (TextLengthMode == TextLengthMode.Utf16 ||
            (Ascii.IsValid(text) && Ascii.IsValid(insertion) && !text.Contains('\r') && !insertion.Contains('\r')))
        {
            return Utf16PrefixLength(insertion, available);
        }
        return FittingInsertionLength(text.AsSpan(0, start), insertion, text.AsSpan(end), MaxLength);
    }

    private static int FittingInsertionLength(ReadOnlySpan<char> before, ReadOnlySpan<char> insertion,
                                               ReadOnlySpan<char> after, int maximum)
    {
        var available = maximum - CountElements(before) - CountElements(after);
        if (before.IsEmpty && after.IsEmpty)
        {
            return PrefixLength(insertion, maximum);
        }

        // An inserted element can join a neighbour at either boundary (combining marks, ZWJ).
        // Only the two candidates above the independent budget need a combined measurement.
        var end = PrefixLength(insertion, available);
        var result = end;
        for (var i = 0; i < 2 && end < insertion.Length; i++)
        {
            end += StringInfo.GetNextTextElementLength(insertion[end..]);
            var candidate = string.Concat(before, insertion[..end], after);
            if (PrefixLength(candidate, maximum) == candidate.Length)
            {
                result = end;
            }
        }
        return result;
    }
}
