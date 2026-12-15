using System.Reflection;
using AtomUI.Reflection;
using Avalonia.Media.TextFormatting;
using AvaloniaTextBlock = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls;

internal static class TextBlockReflectionExtensions
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static readonly Lazy<FieldInfo> RunCache = new(static () =>
        FixedMemberReflection.RequireField(typeof(AvaloniaTextBlock).GetField("_textRunCache", Instance),
            typeof(AvaloniaTextBlock), "_textRunCache", typeof(TextRunCache)));

    private static readonly Lazy<Action<TextParagraphProperties, double>> LineSpacing = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(TextParagraphProperties).GetMethod("set_LineSpacing", Instance, null, [typeof(double)], null),
            typeof(TextParagraphProperties), "set_LineSpacing(Double)")
            .CreateDelegate<Action<TextParagraphProperties, double>>());

    // Reuse the cache whose invalidation follows the owner's text, styles and selection.
    internal static TextRunCache GetOrCreateTextRunCache(this AvaloniaTextBlock owner)
    {
        var field = RunCache.Value;
        if (field.GetValue(owner) is TextRunCache cache)
        {
            return cache;
        }

        cache = new TextRunCache();
        field.SetValue(owner, cache);
        return cache;
    }

    internal static void SetLineSpacing(this TextParagraphProperties paragraph, double spacing) =>
        LineSpacing.Value(paragraph, spacing);
}
