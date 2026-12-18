using AtomUI.Desktop.Controls;
using Avalonia.Media;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunTextBlockStateVerification()
    {
        var failures = new List<string>();
        VerifyHighlightableMatches(failures);
        VerifyHighlightableEmptyQuery(failures);
        VerifyHighlightableWholeStrategy(failures);
        VerifySelectableTextBlockSelectionBrushes(failures);
        VerifySelectableTextBlockCursor(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("TextBlock state verification passed.");
            return true;
        }

        Console.Error.WriteLine("TextBlock state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyHighlightableMatches(ICollection<string> failures)
    {
        var block = new HighlightableTextBlock
        {
            Text = "Lorem ipsum",
            HighlightText = "ipsum"
        };
        var original = block.Inlines;
        using var realized = RealizeControl(block);
        RefreshLayout(realized.Window);
        Expect(block.IsMatchFound && block.MatchCount == 1 && block.HighlightFontWeight == Avalonia.Media.FontWeight.Bold,
            "The default mode should emphasize one match.", failures);
        Expect(ReferenceEquals(original, block.Inlines) && block.Text == "Lorem ipsum",
            "Highlighting should preserve the source content.", failures);
    }

    private static void VerifyHighlightableEmptyQuery(ICollection<string> failures)
    {
        var block = new HighlightableTextBlock { Text = "Lorem ipsum", HighlightText = "ipsum" };
        using var realized = RealizeControl(block);
        block.HighlightText = string.Empty;
        RefreshLayout(realized.Window);
        Expect(!block.IsMatchFound && block.MatchCount == 0 && block.Text == "Lorem ipsum",
            "Clearing the search should restore the original text.", failures);
    }

    private static void VerifyHighlightableWholeStrategy(ICollection<string> failures)
    {
        var block = new HighlightableTextBlock
        {
            Text = "Lorem ipsum dolor",
            HighlightText = "ipsum",
            HighlightMode = TextHighlightMode.WholeText
        };
        using var realized = RealizeControl(block);
        RefreshLayout(realized.Window);
        Expect(block.MatchCount == 1, "Whole-text styling should keep the actual match count.", failures);
        block.HighlightText = "missing";
        RefreshLayout(realized.Window);
        Expect(!block.IsMatchFound, "Whole-text styling requires a match.", failures);
    }

    private static void VerifySelectableTextBlockSelectionBrushes(ICollection<string> failures)
    {
        var block = new SelectableTextBlock { Text = "Lorem ipsum" };
        using var realized = RealizeControl(block);
        RefreshLayout(realized.Window);

        Expect(block.SelectionBrush is not null,
            "SelectableTextBlock SelectionBrush should resolve from theme on attach.",
            failures);
        Expect(block.SelectionForegroundBrush is not null,
            "SelectableTextBlock SelectionForegroundBrush should resolve from theme on attach.",
            failures);
    }

    private static void VerifySelectableTextBlockCursor(ICollection<string> failures)
    {
        var first  = new SelectableTextBlock { Text = "alpha" };
        var second = new SelectableTextBlock { Text = "beta" };
        using var firstRealized  = RealizeControl(first);
        using var secondRealized = RealizeControl(second);
        RefreshLayout(firstRealized.Window);
        RefreshLayout(secondRealized.Window);

        Expect(first.Cursor is not null,
            "SelectableTextBlock should resolve a Cursor from theme.",
            failures);
        Expect(second.Cursor is not null,
            "SelectableTextBlock should resolve a Cursor on a second instance too.",
            failures);
        Expect(ReferenceEquals(first.Cursor, second.Cursor),
            "SelectableTextBlock Cursor should be shared across instances when sourced from theme Setter.",
            failures);
    }
}
