using AtomUI.Controls.Commons;
using Avalonia;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.VisualTree;
using AtomProgressBar = AtomUI.Desktop.Controls.ProgressBar;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunProgressBarStateVerification()
    {
        var failures = new List<string>();
        VerifyProgressBarPseudoClasses(failures);
        VerifyProgressIconLifecycle(new AtomProgressBar(), failures);
        VerifyProgressIconLifecycle(new CircleProgress(), failures);
        VerifyProgressBarRangeMath(failures);
        VerifyProgressBarInnerPositionRangeMath(failures);
        VerifyProgressBarReapplyTemplate(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("ProgressBar state verification passed.");
            return true;
        }

        Console.Error.WriteLine("ProgressBar state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyProgressBarPseudoClasses(ICollection<string> failures)
    {
        var progressBar = new AtomProgressBar();
        using var realized = RealizeControl(progressBar);

        progressBar.IsIndeterminate = true;
        RefreshLayout(realized.Window);
        Expect(progressBar.Classes.Contains(ProgressBarPseudoClass.Indeterminate),
            "ProgressBar should set :indeterminate when IsIndeterminate is true.",
            failures);

        progressBar.IsIndeterminate = false;
        RefreshLayout(realized.Window);
        Expect(!progressBar.Classes.Contains(ProgressBarPseudoClass.Indeterminate),
            "ProgressBar should clear :indeterminate when IsIndeterminate is false.",
            failures);

        progressBar.PercentPosition = new PercentPosition
        {
            IsInner   = true,
            Alignment = LinePercentAlignment.End
        };
        RefreshLayout(realized.Window);
        Expect(progressBar.Classes.Contains(ProgressBarPseudoClass.PercentLabelInnerEnd),
            "ProgressBar should set :labelinner-end for inner end percent position.",
            failures);
        Expect(!progressBar.Classes.Contains(ProgressBarPseudoClass.PercentLabelInnerCenter),
            "ProgressBar should not set :labelinner-center for inner end percent position.",
            failures);
    }

    private static void VerifyProgressIconLifecycle(AbstractProgressBar progressBar, ICollection<string> failures)
    {
        progressBar.Value = 50;
        progressBar.IsMotionEnabled = false;
        using var realized = RealizeControl(progressBar);
        var exception = FindVisualByName<IconPresenter>(progressBar, "PART_ExceptionCompletedIconPresenter");
        var success = FindVisualByName<IconPresenter>(progressBar, "PART_SuccessCompletedIconPresenter");
        var name = progressBar.GetType().Name;

        // The template owns both slots. Only the current result should materialize an icon.
        Expect(exception is { IsEffectivelyVisible: false, Icon: null } &&
               success is { IsEffectivelyVisible: false, Icon: null },
            $"{name} should start with empty status slots.", failures);

        progressBar.Status = ProgressStatus.Exception;
        RefreshLayout(realized.Window);
        var errorIcon = exception?.Icon;
        Expect(exception is { IsEffectivelyVisible: true, Icon: not null } &&
               success is { IsEffectivelyVisible: false, Icon: null },
            $"{name} should show only the exception icon.", failures);

        progressBar.Status = ProgressStatus.Normal;
        progressBar.Value = 100;
        RefreshLayout(realized.Window);
        var successIcon = success?.Icon;
        Expect(success is { IsEffectivelyVisible: true, Icon: not null } &&
               exception is { IsEffectivelyVisible: false, Icon: null } && errorIcon?.GetVisualParent() is null,
            $"{name} should replace the exception icon with the success icon.", failures);

        progressBar.Value = 50;
        RefreshLayout(realized.Window);
        Expect(success is { IsEffectivelyVisible: false, Icon: null } && successIcon?.GetVisualParent() is null,
            $"{name} should release the success icon when progress decreases.", failures);
    }

    private static void VerifyProgressBarRangeMath(ICollection<string> failures)
    {
        var progressBar = new AtomProgressBar
        {
            Minimum = 50,
            Maximum = 150,
            Value   = 100
        };

        using var _ = RealizeControl(progressBar);
        Expect(Math.Abs(progressBar.Percentage - 50) < 0.001,
            $"ProgressBar percentage should account for non-zero Minimum. Actual: {progressBar.Percentage}.",
            failures);
    }

    private static void VerifyProgressBarInnerPositionRangeMath(ICollection<string> failures)
    {
        var progressBar = new AtomProgressBar
        {
            Width           = 300,
            Height          = 24,
            Minimum         = 50,
            Maximum         = 150,
            Value           = 100,
            IsMotionEnabled = false,
            PercentPosition = new PercentPosition
            {
                IsInner   = true,
                Alignment = LinePercentAlignment.Center
            }
        };

        using var realized = RealizeControl(progressBar);
        RefreshLayout(realized.Window);
        var labelHost = FindVisualByName<LayoutTransformControl>(progressBar, "PART_LayoutTransformControl");
        var center = labelHost?.TranslatePoint(new Point(labelHost.Bounds.Width / 2, 0), progressBar);
        Expect(labelHost is { IsEffectivelyVisible: true } && center is { } point &&
               Math.Abs(point.X - progressBar.Bounds.Width / 4) <= 1,
            $"The label should be centered over the filled half of the bar. Actual center: {center}.",
            failures);
    }

    private static void VerifyProgressBarReapplyTemplate(ICollection<string> failures)
    {
        var progressBar = new AtomProgressBar
        {
            Value           = 100,
            IsMotionEnabled = false
        };

        using var realized = RealizeControl(progressBar);
        var template = progressBar.Template;
        progressBar.Template = null;
        progressBar.ApplyTemplate();
        progressBar.Template = template;
        progressBar.ApplyTemplate();
        RefreshLayout(realized.Window);
        var successIcons = progressBar.GetSelfAndVisualDescendants()
                                      .OfType<IconPresenter>()
                                      .Count(icon => icon.Name == "PART_SuccessCompletedIconPresenter");
        Expect(successIcons == 1,
            $"ProgressBar should not duplicate status icon presenters after reapplying template. Actual: {successIcons}.",
            failures);
    }
}
