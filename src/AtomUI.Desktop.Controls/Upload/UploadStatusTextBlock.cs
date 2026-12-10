using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The status text of a picture-card or picture-circle item. It wraps only between words: when every word of the
/// text fits the width and the wrapped text fits <see cref="TextBlock.MaxLines" />, it lays out as a
/// <see cref="TextBlock" /> with its own wrapping; otherwise it shows the text on a single line trimmed with
/// <see cref="TextBlock.TextTrimming" />. Avalonia 12.2.1 breaks a word that does not fit inside the word, with
/// <see cref="TextWrapping.WrapWithOverflow" /> as well when that word ends the text, so a label such as
/// "Uploading..." would otherwise split across lines on a narrow card.
/// </summary>
internal sealed class UploadStatusTextBlock : TextBlock
{
    /// <inheritdoc />
    protected override TextLayout CreateTextLayout(string? text)
    {
        var maxSize = GetMaxSizeFromConstraint();
        if (TextWrapping == TextWrapping.NoWrap || string.IsNullOrEmpty(text) || Inlines is { Count: > 0 } ||
            maxSize.Width <= 0)
        {
            return base.CreateTextLayout(text);
        }

        if (EveryWordFits(text, maxSize.Width))
        {
            // Avalonia trims the last allowed line against its own width, which can leave only the ellipsis on it.
            var wrapped = base.CreateTextLayout(text);
            if (!wrapped.TextLines.Any(line => line.HasCollapsed))
            {
                return wrapped;
            }

            wrapped.Dispose();
        }

        return new TextLayout(text,
            CreateTypeface(),
            FontSize,
            Foreground,
            IsMeasureValid ? TextAlignment : TextAlignment.Left,
            TextWrapping.NoWrap,
            TextTrimming,
            TextDecorations,
            FlowDirection,
            maxSize.Width,
            maxSize.Height,
            LineHeight,
            LetterSpacing,
            1,
            FontFeatures);
    }

    private Typeface CreateTypeface() => new(FontFamily, FontStyle, FontWeight, FontStretch, FontVariations);

    private bool EveryWordFits(string text, double maxWidth)
    {
        var typeface = CreateTypeface();
        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            using var layout = new TextLayout(word, typeface, FontSize, letterSpacing: LetterSpacing,
                fontFeatures: FontFeatures);
            if (layout.WidthIncludingTrailingWhitespace > maxWidth)
            {
                return false;
            }
        }

        return true;
    }
}
