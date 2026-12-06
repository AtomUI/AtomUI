using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Controls;

internal static class TextEffectGlyphs
{
    // Color glyph tables keep their own paint, so a replacement brush cannot tint them.
    private static readonly OpenTypeTag[] s_colorTables =
    [
        new('C', 'O', 'L', 'R'),
        new('C', 'B', 'D', 'T'),
        new('s', 'b', 'i', 'x'),
        new('S', 'V', 'G', ' ')
    ];

    private static readonly ConditionalWeakTable<GlyphTypeface, StrongBox<bool>> s_colorFonts = new();

    internal readonly record struct Run(GlyphRun Glyphs, Point Origin, IBrush Foreground)
    {
        internal void Draw(DrawingContext context, Point origin, IBrush? brush = null)
        {
            using var transform = context.PushTransform(Matrix.CreateTranslation(Origin + (Vector)origin));
            context.DrawGlyphRun(brush ?? Foreground, Glyphs);
        }
    }

    internal static bool IsPlain(TextBlock owner) => owner.Inlines is not { Count: > 0 };

    /// <summary>
    /// Collects the drawable runs of a plain layout in visual order.
    /// </summary>
    /// <param name="layout">
    /// The laid out text.
    /// </param>
    /// <param name="maximum">
    /// The most runs to collect before giving up.
    /// </param>
    /// <param name="requireTintable">
    /// Whether runs whose font paints its own colors make the layout unsupported.
    /// </param>
    /// <param name="runs">
    /// The collected runs, or empty when the layout is unsupported.
    /// </param>
    /// <returns>
    /// Whether the layout produced at least one supported run.
    /// </returns>
    internal static bool TryGetRuns(TextLayout layout, int maximum, bool requireTintable, out Run[] runs)
    {
        var result = new List<Run>();
        double y = 0;

        // Avalonia reorders each line's runs into visual order, and TextLine.Draw advances through them in turn.
        foreach (var line in layout.TextLines)
        {
            var x = line.Start;
            foreach (var run in line.TextRuns)
            {
                if (run is not DrawableTextRun drawable)
                {
                    continue;
                }

                // Plain TextBlock runs align to the line baseline. Inline objects and decorated
                // runs require rendering semantics beyond a replacement foreground.
                if (drawable is not ShapedTextRun shaped ||
                    shaped.Properties.BaselineAlignment != BaselineAlignment.Baseline ||
                    shaped.Properties.BackgroundBrush is not null ||
                    shaped.Properties.TextDecorations is { Count: > 0 } ||
                    (requireTintable && IsColorFont(shaped.GlyphRun.GlyphTypeface)))
                {
                    runs = [];
                    return false;
                }

                if (shaped.Properties.ForegroundBrush is { } foreground && shaped.GlyphRun.GlyphInfos.Count > 0)
                {
                    if (result.Count == maximum)
                    {
                        runs = [];
                        return false;
                    }

                    result.Add(new Run(shaped.GlyphRun, new Point(x, y + line.Baseline - shaped.Baseline), foreground));
                }

                x += drawable.Size.Width;
            }

            y += line.Height;
        }

        runs = result.ToArray();
        return runs.Length != 0;
    }

    private static bool IsColorFont(GlyphTypeface typeface) =>
        s_colorFonts.GetValue(typeface, static font =>
        {
            foreach (var tag in s_colorTables)
            {
                if (font.PlatformTypeface.TryGetTable(tag, out _))
                {
                    return new StrongBox<bool>(true);
                }
            }

            return new StrongBox<bool>(false);
        }).Value;
}
