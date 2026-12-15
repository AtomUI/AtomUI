using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunCardStateVerification()
    {
        var failures = new List<string>();
        VerifyCardBodySlots(failures);
        VerifyCardHeaderLifecycle(failures);
        VerifyCardCoverLifecycle(failures);
        VerifyCardActionLifecycle(failures);
        VerifyCardSkeletonLifecycle(failures);
        VerifyCardMotionScope(failures);
        VerifyCardGridDefinitions(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Card state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Card state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyCardBodySlots(ICollection<string> failures)
    {
        var card = CreateContentOnlyCard();
        using var _ = RealizeControl(card);

        Expect(FindVisualByName<PixelAlignedBorder>(card, "HeaderFrame") is { IsVisible: false },
            "A card with no title or extra should hide the header.", failures);
        Expect(FindVisualByName<Border>(card, "CoverFrame") is { Bounds.Height: 0 },
            "An empty cover must not reserve space.", failures);
        Expect(FindVisualByName<TemplatedControl>(card, "PART_ActionPanel") is { IsVisible: false },
            "An empty action panel must be hidden.", failures);
        Expect(CountVisualsByTypeName(card, "Skeleton") == 0,
            "A card at rest must not create a loading indicator.", failures);
    }

    private static void VerifyCardHeaderLifecycle(ICollection<string> failures)
    {
        var card = CreateContentOnlyCard();
        using var realized = RealizeControl(card);
        card.Header = "Card title";
        RefreshLayout(realized.Window);
        var frame = FindVisualByName<PixelAlignedBorder>(card, "HeaderFrame");
        Expect(frame is { IsVisible: true, Padding.Left: > 0 } &&
               FindVisualByName<ContentPresenter>(card, "TitlePresenter")?.Content == card.Header,
            "The title must be presented inside a padded header.", failures);

        var extra = CreateCardMoreLink();
        card.Extra = extra;
        card.Header = null;
        RefreshLayout(realized.Window);
        Expect(frame is { IsVisible: true } && extra.IsEffectivelyVisible &&
               FindVisualByName<ContentPresenter>(card, "HeaderExtra")?.Child == extra,
            "Extra alone should keep the header visible.", failures);
        card.Extra = null;
        RefreshLayout(realized.Window);
        Expect(frame is { IsVisible: false } && extra.GetVisualParent() is null,
            "Removing the last header content should release the extra and collapse the header.", failures);
    }

    private static void VerifyCardCoverLifecycle(ICollection<string> failures)
    {
        var card = CreateContentOnlyCard();
        using var realized = RealizeControl(card);
        var image = CreateCardCoverImage();
        card.Cover = image;
        RefreshLayout(realized.Window);
        var frame = FindVisualByName<Border>(card, "CoverFrame");
        Expect(frame is { Bounds.Height: > 0, ClipToBounds: true } &&
               FindVisualByName<ContentPresenter>(card, "CoverContentPresenter")?.Child == image,
            "A cover must display its image in a clipped frame.", failures);
        card.Cover = null;
        RefreshLayout(realized.Window);
        Expect(frame is { Bounds.Height: 0 } && image.GetVisualParent() is null,
            "Clearing the cover must release its image and restore the body position.", failures);
    }

    private static void VerifyCardActionLifecycle(ICollection<string> failures)
    {
        var card = CreateContentOnlyCard();
        using var realized = RealizeControl(card);
        AddCardActions(card);
        RefreshLayout(realized.Window);
        var panel = FindVisualByName<TemplatedControl>(card, "PART_ActionPanel");
        var grid = FindVisualByName<UniformGrid>(card, "PART_GridPanel");
        Expect(panel is { IsVisible: true } && grid is { Columns: 3 } && grid.Children.SequenceEqual(card.Actions),
            "Each action must occupy one column in collection order.", failures);
        var actions = card.Actions.ToArray();
        card.Actions.MoveRange(0, 2, 2);
        RefreshLayout(realized.Window);
        Expect(grid != null && grid.Children.SequenceEqual(card.Actions),
            "Moving a range should preserve the displayed action order.", failures);
        card.Actions.Clear();
        RefreshLayout(realized.Window);
        Expect(panel is { IsVisible: false } && grid is { Children.Count: 0 } &&
               actions.All(action => action.GetVisualParent() is null && action.Parent is null),
            "Cleared actions must leave the visual and logical trees.", failures);
        card.Actions.Add(actions[0]);
        RefreshLayout(realized.Window);
        Expect(panel is { IsVisible: true } && grid is { Columns: 1 } && grid.Children.Single() == actions[0],
            "A removed action must be reusable.", failures);
    }

    private static void VerifyCardSkeletonLifecycle(ICollection<string> failures)
    {
        var card = CreateLoadingCard(isLoading: false);
        using var realized = RealizeControl(card);
        var host = FindVisualByName<Panel>(card, "PART_LoadingHost");
        var presenter = host?.Children.OfType<ContentPresenter>().SingleOrDefault();
        Expect(presenter is { IsVisible: true } && presenter.Content == card.Content &&
               CountVisualsByTypeName(card, "Skeleton") == 0,
            "The content must be visible before loading.", failures);
        card.IsLoading = true;
        RefreshLayout(realized.Window);
        var skeleton = FindVisualByTypeName(card, "Skeleton");
        Expect(skeleton is { IsEffectivelyVisible: true } && skeleton.GetVisualParent() == host &&
               presenter is { IsVisible: false }, "Only the skeleton should be visible in the body.", failures);
        card.IsLoading = false;
        RefreshLayout(realized.Window);
        Expect(presenter is { IsVisible: true } && presenter.Content == card.Content &&
               skeleton?.GetVisualParent() == null && CountVisualsByTypeName(card, "Skeleton") == 0,
            "Loading must release the skeleton and restore the original content.", failures);
    }

    private static void VerifyCardMotionScope(ICollection<string> failures)
    {
        var card = CreateContentOnlyCard();
        card.IsHoverable = true;
        using var realized = RealizeControl(card);
        Expect(card.Transitions?.Any(t => t.GetType().Name == "BoxShadowsTransition") == true,
            "A hoverable card should transition its shadow.", failures);
        card.IsMotionEnabled = false;
        RefreshLayout(realized.Window);
        Expect(card.Transitions?.Any(t => t.GetType().Name == "BoxShadowsTransition") != true,
            "Disabling motion should remove the shadow transition.", failures);
    }

    private static void VerifyCardGridDefinitions(ICollection<string> failures)
    {
        var gridContent = new CardGridContent
        {
            ColumnDefinitions = CreateEqualColumns(4),
            RowDefinitions    = CreateAutoRows(2)
        };
        using var realized = RealizeControl(gridContent);
        var gridPanel = gridContent.GetSelfAndVisualDescendants().OfType<Grid>().FirstOrDefault();
        Expect(gridPanel?.ColumnDefinitions.Count == 4,
            "CardGridContent should apply initial ColumnDefinitions through the styled property.",
            failures);
        Expect(gridPanel?.RowDefinitions.Count == 2,
            "CardGridContent should apply initial RowDefinitions through the styled property.",
            failures);

        gridContent.SetValue(CardGridContent.ColumnDefinitionsProperty, CreateEqualColumns(2));
        gridContent.SetValue(CardGridContent.RowDefinitionsProperty, CreateAutoRows(3));
        RefreshLayout(realized.Window);
        Expect(gridPanel?.ColumnDefinitions.Count == 2,
            "CardGridContent should sync runtime ColumnDefinitions changes.",
            failures);
        Expect(gridPanel?.RowDefinitions.Count == 3,
            "CardGridContent should sync runtime RowDefinitions changes.",
            failures);
    }
}
