#if ATOMUI_MESSAGEBOX_STYLE_BASELINE
global using MessageBoxKind = AtomUI.Desktop.Controls.MessageBoxStyle;
#endif
using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static IReadOnlyList<PerfScenario> CreateMessageBoxScenarios()
    {
        return
        [
            new PerfScenario("MessageBox.Closed.Information", _ => CreatePerfMessageBox(MessageBoxKind.Information)),
            new PerfScenario("MessageBox.Closed.Confirm", _ => CreatePerfMessageBox(MessageBoxKind.Confirm)),
            new PerfScenario("MessageBox.Closed.Normal", _ => CreatePerfMessageBox(MessageBoxKind.Normal)),
            new PerfScenario("MessageBox.OpenWindow.Information.NoMotion", _ => CreateOpenMessageBoxHost(MessageBoxKind.Information)),
            new PerfScenario("MessageBox.OpenWindow.Confirm.NoMotion", _ => CreateOpenMessageBoxHost(MessageBoxKind.Confirm)),
            new PerfScenario("MessageBox.OpenWindow.Loading.NoMotion", _ => CreateOpenMessageBoxHost(MessageBoxKind.Information, isLoading: true))
        ];
    }

    private static MessageBox CreatePerfMessageBox(MessageBoxKind kind, bool isLoading = false)
    {
        var box = new MessageBox
        {
            Title        = kind == MessageBoxKind.Confirm
                ? "Do you want to delete these items?"
                : "This is a notification message",
            IsLoading    = isLoading,
            HostMinWidth = 300,
            Content      = "Some descriptions"
        };
        SetMeasuredMessageBoxKind(box, kind);
        return box;
    }

    private static void SetMeasuredMessageBoxKind(MessageBox box, MessageBoxKind kind)
    {
#if ATOMUI_MESSAGEBOX_STYLE_BASELINE
        box.Style = kind;
#else
        box.Type = kind;
        box.StandardButtons = kind == MessageBoxKind.Confirm ? DialogStandardButton.OkCancel : DialogStandardButton.Ok;
#endif
    }

    private static Control CreateOpenMessageBoxHost(MessageBoxKind kind,
                                                    bool isLoading = false)
    {
        var button = new AtomUI.Desktop.Controls.Button
        {
            Content = "Open"
        };
        var messageBox = CreatePerfMessageBox(kind, isLoading);
        messageBox.PlacementTarget = button;
        messageBox.DialogHostType  = DialogHostType.Window;
        messageBox.IsModal         = false;
        messageBox.IsMotionEnabled = false;
        messageBox.IsOpen          = true;

        return new StackPanel
        {
            Children =
            {
                button,
                messageBox
            }
        };
    }
}
