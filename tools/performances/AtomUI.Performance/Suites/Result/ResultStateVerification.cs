using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Utils;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using AtomResult = AtomUI.Desktop.Controls.Result;
using SvgControl = Avalonia.Svg.Svg;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunResultStateVerification()
    {
        var failures = new List<string>();
        VerifyResultStatusVisualLifecycle(failures);
        VerifyResultErrorImageLifecycle(failures);
        VerifyResultRuntimeStatusSwitching(failures);
        VerifyResultHeaderLineHeightUpdates(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Result state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Result state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyResultStatusVisualLifecycle(ICollection<string> failures)
    {
        var result = CreateResult(ResultStatus.Success, hasSubHeader: true, hasExtra: true);
        using var realized = RealizeControl(result);

        var presenter = FindVisualByName<ContentPresenter>(result, "PART_StatusIconPresenter");
        Expect(presenter is { IsVisible: true },
            "Success Result should create a visible status icon presenter.",
            failures);
        Expect(presenter?.Child is CheckCircleFilled,
            "Success Result should create the success status icon.",
            failures);
        if (presenter?.Child is Control statusIcon)
        {
            Expect(!double.IsNaN(statusIcon.Width) && statusIcon.Width > 0 &&
                   MathUtils.AreClose(statusIcon.Width, statusIcon.Height, 0.1),
                "Success Result status icon should keep themed square sizing.",
                failures);
        }
        Expect(FindVisualByName<SvgControl>(result, "PART_ErrorCodeImage") is { IsVisible: false, Source: null },
            "Success should leave the illustration slot hidden and empty.",
            failures);

        _ = realized;
    }

    private static void VerifyResultErrorImageLifecycle(ICollection<string> failures)
    {
        var result = CreateResult(ResultStatus.ErrorCode404, hasSubHeader: true, hasExtra: true);
        using var _ = RealizeControl(result);

        var image = FindVisualByName<SvgControl>(result, "PART_ErrorCodeImage");
        Expect(image is { IsVisible: true, Source: not null },
            "ErrorCode404 Result should create a visible Svg image with a source.",
            failures);
        Expect(image?.Source?.Contains("<svg", StringComparison.OrdinalIgnoreCase) == true,
            "ErrorCode404 Result Svg source should contain SVG markup.",
            failures);
        Expect(FindVisualByName<ContentPresenter>(result, "PART_StatusIconPresenter") is { IsVisible: false, Child: null },
            "ErrorCode404 should leave the normal icon slot hidden and empty.",
            failures);
    }

    private static void VerifyResultRuntimeStatusSwitching(ICollection<string> failures)
    {
        var result = CreateResult(ResultStatus.Success, hasSubHeader: true, hasExtra: true);
        using var realized = RealizeControl(result);

        var firstPresenter = FindVisualByName<ContentPresenter>(result, "PART_StatusIconPresenter");
        Expect(firstPresenter != null,
            "Initial Success Result should create a status icon presenter.",
            failures);

        result.SetCurrentValue(AtomResult.StatusProperty, ResultStatus.ErrorCode403);
        RefreshLayout(realized.Window);
        Expect(firstPresenter is { IsVisible: false, Child: null },
            "Switching to ErrorCode403 should hide the presenter and release the status icon.",
            failures);
        var firstImage = FindVisualByName<SvgControl>(result, "PART_ErrorCodeImage");
        Expect(firstImage is { IsVisible: true, Source: not null },
            "Switching Result to ErrorCode403 should create an error image.",
            failures);

        result.SetCurrentValue(AtomResult.StatusProperty, ResultStatus.Warning);
        RefreshLayout(realized.Window);
        Expect(firstImage is { IsVisible: false, Source: null } &&
               ReferenceEquals(firstImage, FindVisualByName<SvgControl>(result, "PART_ErrorCodeImage")),
            "Switching away from an error code should clear the illustration and preserve its semantic target.",
            failures);
        var warningPresenter = FindVisualByName<ContentPresenter>(result, "PART_StatusIconPresenter");
        Expect(ReferenceEquals(firstPresenter, warningPresenter) && warningPresenter is { IsVisible: true, Child: WarningFilled },
            "Warning should reuse the same semantic target for the warning icon.",
            failures);

        result.SetCurrentValue(AtomResult.StatusProperty, ResultStatus.Waiting);
        RefreshLayout(realized.Window);
        Expect(firstPresenter is { IsVisible: true, Child: ClockCircleFilled },
            "Waiting should display the clock in the same icon presenter.",
            failures);

        var smile = new SmileOutlined();
        result.SetCurrentValue(AtomResult.StatusProperty, ResultStatus.Info);
        result.SetCurrentValue(AtomResult.IconProperty, smile);
        RefreshLayout(realized.Window);
        var customPresenter = FindVisualByName<ContentPresenter>(result, "PART_StatusIconPresenter");
        Expect(ReferenceEquals(customPresenter?.Child, smile),
            "Custom Result icon should be used as the status icon content.",
            failures);
    }

    private static void VerifyResultHeaderLineHeightUpdates(ICollection<string> failures)
    {
        var result = CreateResult(ResultStatus.Success, hasSubHeader: true);
        using var realized = RealizeControl(result);

        var header = FindVisualByName<ContentPresenter>(result, "Header");
        var headerRatio = header is null || result.HeaderFontSize <= 0
            ? 0
            : header.LineHeight / result.HeaderFontSize;
        result.HeaderFontSize = 20;
        RefreshLayout(realized.Window);
        header = FindVisualByName<ContentPresenter>(result, "Header");
        Expect(header != null && MathUtils.AreClose(header.LineHeight, headerRatio * 20, 0.1),
            "Result Header line height should update when HeaderFontSize changes.",
            failures);

        var subHeader = FindVisualByName<ContentPresenter>(result, "SubHeader");
        var subHeaderRatio = subHeader is null || result.SubHeaderFontSize <= 0
            ? 0
            : subHeader.LineHeight / result.SubHeaderFontSize;
        result.SubHeaderFontSize = 18;
        RefreshLayout(realized.Window);
        subHeader = FindVisualByName<ContentPresenter>(result, "SubHeader");
        Expect(subHeader != null && MathUtils.AreClose(subHeader.LineHeight, subHeaderRatio * 18, 0.1),
            "Result SubHeader line height should update when SubHeaderFontSize changes.",
            failures);
    }
}
