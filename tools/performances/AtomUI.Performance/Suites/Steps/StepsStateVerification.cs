using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunStepsStateVerification()
    {
        var failures = new List<string>();
        VerifyStepsOrientation(failures);
        VerifyStepsProgressState(failures);
        VerifyStepsStatusMatrix(failures);
        VerifyStepsIndicatorTemplateShape(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Steps state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Steps state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyStepsOrientation(ICollection<string> failures)
    {
        var steps = CreateSteps(orientation: Orientation.Vertical);

        using var realized = RealizeControl(steps);
        var items = GetRealizedStepsItems(steps);
        if (items.Count != 3)
        {
            failures.Add($"Expected three realized steps, got {items.Count}.");
            return;
        }

        Expect(IsVertical(), "Steps should stack the items vertically.", failures);
        steps.Orientation = Orientation.Horizontal;
        RefreshLayout(realized.Window);
        Expect(items[0].Bounds.Right <= items[1].Bounds.Left && items[1].Bounds.Right <= items[2].Bounds.Left &&
               items.All(item => item.Bounds.Width > 0 && item.Bounds.Top == items[0].Bounds.Top),
            "Horizontal steps should occupy separate columns on one row.", failures);

        steps.Orientation = Orientation.Vertical;
        RefreshLayout(realized.Window);
        Expect(IsVertical(), "Steps should return to a single column.", failures);

        bool IsVertical() =>
            items[0].Bounds.Bottom <= items[1].Bounds.Top && items[1].Bounds.Bottom <= items[2].Bounds.Top &&
            items.All(item => item.Bounds.Height > 0 && item.Bounds.Left == items[0].Bounds.Left);
    }

    private static void VerifyStepsProgressState(ICollection<string> failures)
    {
        var steps = CreateSteps(current: 1, percent: 50);

        using var realized = RealizeControl(steps);
        var items = GetRealizedStepsItems(steps);
        Expect(items.Count == 3,
            $"Steps progress verification should realize three items, actual {items.Count}.",
            failures);
        if (items.Count != 3)
        {
            return;
        }

        var current = items[1];
        Expect(current.IsProgressVisible,
            "StepsItem should show progress on the current item when Percent is set and no custom icon is used.",
            failures);
        Expect(!items[0].IsProgressVisible && !items[2].IsProgressVisible,
            "StepsItem should not show progress on non-current items when Percent is set.",
            failures);

        current.Icon = new UserOutlined();
        RefreshLayout(realized.Window);
        Expect(!current.IsProgressVisible,
            "StepsItem should hide progress when a custom icon is added.",
            failures);

        current.Icon = null;
        RefreshLayout(realized.Window);
        Expect(current.IsProgressVisible,
            "StepsItem should re-enable progress when the custom icon is cleared.",
            failures);
    }

    private static void VerifyStepsStatusMatrix(ICollection<string> failures)
    {
        var steps = CreateSteps(current: 1);

        using var realized = RealizeControl(steps);
        var items = GetRealizedStepsItems(steps);
        Expect(items.Count == 3,
            $"Steps status verification should realize three items, actual {items.Count}.",
            failures);
        if (items.Count != 3)
        {
            return;
        }

        Expect(items[0].EffectiveStatus == StepsStatus.Finish,
            $"Step before current should be Finish, actual {items[0].EffectiveStatus}.",
            failures);
        Expect(items[1].EffectiveStatus == StepsStatus.Process,
            $"Current step should be Process, actual {items[1].EffectiveStatus}.",
            failures);
        Expect(items[2].EffectiveStatus == StepsStatus.Wait,
            $"Step after current should be Wait, actual {items[2].EffectiveStatus}.",
            failures);

        steps.Status = StepsStatus.Error;
        RefreshLayout(realized.Window);
        Expect(items[1].EffectiveStatus == StepsStatus.Error,
            $"Steps.Status change should update the current item, actual {items[1].EffectiveStatus}.",
            failures);

        steps.Current = 2;
        RefreshLayout(realized.Window);
        Expect(items[1].EffectiveStatus == StepsStatus.Finish,
            $"Previously current step should become Finish, actual {items[1].EffectiveStatus}.",
            failures);
        Expect(items[2].EffectiveStatus == StepsStatus.Error,
            $"New current step should inherit Steps.Status Error, actual {items[2].EffectiveStatus}.",
            failures);
    }

    private static void VerifyStepsIndicatorTemplateShape(ICollection<string> failures)
    {
        var steps = CreateSteps(current: 1);

        using var realized = RealizeControl(steps);
        Expect(CountVisibleMarks(steps, "FinishedMark") == 1,
            $"Steps default indicator should display one FinishedMark for the finished item, actual {CountVisibleMarks(steps, "FinishedMark")}.",
            failures);
        Expect(CountVisibleMarks(steps, "ErrorMark") == 0,
            $"Steps default indicator should not display ErrorMark when no item is in error, actual {CountVisibleMarks(steps, "ErrorMark")}.",
            failures);
        Expect(CountVisibleMarks(steps, "StepNumberText") == 2,
            $"Steps default indicator should keep StepNumberText for wait/process items, actual {CountVisibleMarks(steps, "StepNumberText")}.",
            failures);
        Expect(CountVisibleMarks(steps, "CustomIconPresenter") == 0,
            $"Steps without custom icons should not display CustomIconPresenter, actual {CountVisibleMarks(steps, "CustomIconPresenter")}.",
            failures);

        steps.Status = StepsStatus.Error;
        RefreshLayout(realized.Window);
        Expect(CountVisibleMarks(steps, "ErrorMark") == 1,
            $"Steps error status should display one ErrorMark, actual {CountVisibleMarks(steps, "ErrorMark")}.",
            failures);

        var iconSteps = CreateIconSteps();
        using var _ = RealizeControl(iconSteps);
        Expect(CountVisibleMarks(iconSteps, "CustomIconPresenter") == 4,
            $"Icon Steps should display one CustomIconPresenter per icon item, actual {CountVisibleMarks(iconSteps, "CustomIconPresenter")}.",
            failures);
    }

    private static IReadOnlyList<StepsItem> GetRealizedStepsItems(Steps steps) =>
        steps.GetRealizedContainers().OfType<StepsItem>().OrderBy(item => item.StepNumber).ToList();

    private static int CountVisibleMarks(Control root, string name) =>
        root.GetVisualDescendants().OfType<Control>().Count(control => control.Name == name && control.IsEffectivelyVisible);
}
