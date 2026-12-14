using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using AtomQRCode = AtomUI.Desktop.Controls.QRCode;
using ModulePath = Avalonia.Controls.Shapes.Path;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunQRCodeStateVerification()
    {
        var failures = new List<string>();
        VerifyQRCodeModules(failures);
        VerifyQRCodeStatusLayerLifecycle(failures);
        VerifyQRCodeCustomStatusContentLifecycle(failures);
        VerifyQRCodeIconLayerLifecycle(failures);
        VerifyQRCodeRefreshSubscriptionLifecycle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("QRCode state verification passed.");
            return true;
        }

        Console.Error.WriteLine("QRCode state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyQRCodeModules(ICollection<string> failures)
    {
        var code = CreateQRCode();
        using var realized = RealizeControl(code);
        var path = FindVisualByName<ModulePath>(code, "Modules");
        var initial = path?.Data;
        Expect(initial is not null, "Non-empty input should produce a module path.", failures);

        code.ModuleBrush = Brushes.Blue;
        code.Size = 200;
        RefreshLayout(realized.Window);
        Expect(path?.Data == initial && path?.Fill == Brushes.Blue,
            "Resizing and recoloring should reuse the encoded modules.", failures);

        code.Value = string.Empty;
        RefreshLayout(realized.Window);
        Expect(path?.Data is null, "Clearing the input should remove the old code.", failures);

        code.Value = "https://atomui.net/changed";
        RefreshLayout(realized.Window);
        Expect(path?.Data is not null && path.Data != initial,
            "New input should restore the code with new modules.", failures);
    }

    private static void VerifyQRCodeStatusLayerLifecycle(ICollection<string> failures)
    {
        var code = CreateQRCode();
        using var realized = RealizeControl(code);
        var cover = FindVisualByName<Border>(code, "Cover");
        var loading = FindVisualByName<AtomUI.Desktop.Controls.Spin>(code, "LoadingIndicator");
        var expired = FindVisualByName<Button>(code, "PART_RefreshButton");
        var scanned = FindVisualByName<TextBlock>(code, "ScannedText");

        foreach (var status in new[] { QRCodeStatus.Loading, QRCodeStatus.Expired, QRCodeStatus.Scanned, QRCodeStatus.Active })
        {
            code.Status = status;
            RefreshLayout(realized.Window);
            Expect(cover == FindVisualByName<Border>(code, "Cover") &&
                   cover?.IsEffectivelyVisible == (status != QRCodeStatus.Active),
                $"The same cover should reflect {status}.", failures);
            Expect(loading?.IsEffectivelyVisible == (status == QRCodeStatus.Loading) &&
                   expired?.IsEffectivelyVisible == (status == QRCodeStatus.Expired) &&
                   scanned?.IsEffectivelyVisible == (status == QRCodeStatus.Scanned),
                $"Only the default content of {status} should be visible.", failures);
        }
    }

    private static void VerifyQRCodeCustomStatusContentLifecycle(ICollection<string> failures)
    {
        var content = new StackPanel();
        var code = CreateQRCode();
        code.LoadingContent = content;
        using var realized = RealizeControl(code);
        Expect(content.GetVisualParent() is null, "Inactive loading content should be unparented.", failures);

        code.Status = QRCodeStatus.Loading;
        RefreshLayout(realized.Window);
        Expect(content.GetVisualParent() is ContentPresenter &&
               FindVisualByName<Control>(code, "LoadingIndicator")?.IsEffectivelyVisible == false,
            "Custom content should replace the loading indicator.", failures);

        code.Status = QRCodeStatus.Active;
        RefreshLayout(realized.Window);
        Expect(content.GetVisualParent() is null, "Leaving Loading should release the custom child.", failures);
    }

    private static void VerifyQRCodeIconLayerLifecycle(ICollection<string> failures)
    {
        var code = CreateQRCode();
        using var realized = RealizeControl(code);
        var frame = FindVisualByName<Border>(code, "ImageFrame");
        var path = FindVisualByName<ModulePath>(code, "Modules");
        Expect(frame?.IsEffectivelyVisible == false && path?.Clip is null,
            "A plain code should have no visible icon or cutout.", failures);

        code.Icon = QRCodeDemoIcon;
        RefreshLayout(realized.Window);
        Expect(frame?.IsEffectivelyVisible == true && frame.Child is Image { Source: not null } && path?.Clip is not null,
            "Setting an icon should show the image and cut out the center.", failures);

        code.Icon = null;
        RefreshLayout(realized.Window);
        Expect(frame?.IsEffectivelyVisible == false && frame.Child is Image { Source: null } && path?.Clip is null,
            "Clearing the icon should release the image and restore the modules.", failures);
    }

    private static void VerifyQRCodeRefreshSubscriptionLifecycle(ICollection<string> failures)
    {
        var code = CreateQRCode(status: QRCodeStatus.Expired);
        var requests = 0;
        code.RefreshRequested += (_, _) => requests++;
        using var realized = RealizeControl(code);
        var old = FindVisualByName<Button>(code, "PART_RefreshButton");
        old?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Expect(requests == 1, "The default refresh button should raise one request.", failures);

        var template = code.Template;
        code.Template = null;
        RefreshLayout(realized.Window);
        code.Template = template;
        RefreshLayout(realized.Window);
        var current = FindVisualByName<Button>(code, "PART_RefreshButton");
        old?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Expect(current != old && requests == 1, "A removed refresh button must be inactive.", failures);
        current?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Expect(requests == 2, "The replacement refresh button should raise one request.", failures);

        code.Status = QRCodeStatus.Active;
        RefreshLayout(realized.Window);
        current?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Expect(requests == 2, "A hidden button must not request a refresh.", failures);
    }
}
