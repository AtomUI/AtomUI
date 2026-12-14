using AtomUI.Desktop.Controls;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunDialogStateVerification()
    {
        var failures = new List<string>();
        VerifyMessageBoxLifecycle(failures);
        VerifyDialogOpenCloseLifecycle(failures);
        VerifyDialogButtonBoxLifecycle(failures);
        VerifyOverlayPresenterPartsLifecycle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Dialog state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Dialog state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void WaitForDialogOperation(Task operation, string name)
    {
        // RunJobs alone does not advance the headless clock that drives the surface and mask.
        if (!WaitUntil(() =>
            {
                Avalonia.Headless.AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                return operation.IsCompleted;
            }, name))
        {
            throw new TimeoutException($"Timed out waiting for {name}.");
        }

        operation.GetAwaiter().GetResult();
    }

    private static Task OpenMeasuredDialog(Dialog dialog)
    {
        var opened = new TaskCompletionSource();
        void HandleOpened(object? sender, EventArgs e)
        {
            opened.TrySetResult();
        }

        dialog.Opened += HandleOpened;
        try
        {
            var session = dialog.OpenAsync();
            WaitForDialogOperation(Task.WhenAny(opened.Task, session), "Dialog.Opened");
            if (session.IsCompleted)
            {
                session.GetAwaiter().GetResult();
                throw new InvalidOperationException("The dialog closed before it could be measured.");
            }

            return session;
        }
        finally
        {
            dialog.Opened -= HandleOpened;
        }
    }

    private static void RejectMeasuredDialog(Dialog dialog, Task session)
    {
        dialog.Reject();
        WaitForDialogOperation(session, "Dialog.Closed");
    }

    private static void VerifyDialogOpenCloseLifecycle(ICollection<string> failures)
    {
        var button = new AtomUI.Desktop.Controls.Button
        {
            Content = "Open"
        };
        var dialog = CreateBasicDialog();
        dialog.PlacementTarget = button;
        dialog.IsModal       = false;
        dialog.DialogHostType = DialogHostType.Window;

        var root = new Avalonia.Controls.StackPanel
        {
            Children =
            {
                button,
                dialog
            }
        };

        using var realized = RealizeControl(root);
        var session = OpenMeasuredDialog(dialog);
        RefreshLayout(realized.Window);
        Expect(GetPrivateField(dialog, "AtomUI.Desktop.Controls.Dialog", "_session") != null,
            "Dialog.OpenAsync should create a session.",
            failures);

        RejectMeasuredDialog(dialog, session);
        RefreshLayout(realized.Window);
        Expect(GetPrivateField(dialog, "AtomUI.Desktop.Controls.Dialog", "_session") == null && !dialog.IsOpen,
            "Dialog.Reject should release the session and reset IsOpen.",
            failures);
    }

    private static void VerifyDialogButtonBoxLifecycle(ICollection<string> failures)
    {
        var buttonBox = CreateDialogButtonBox(DialogStandardButton.Ok | DialogStandardButton.Cancel);
        using var realized = RealizeControl(buttonBox);

        Expect(CountVisualsByTypeName(buttonBox, "DialogButton") == 2,
            "DialogButtonBox should create exactly the requested standard buttons.",
            failures);

        buttonBox.StandardButtons = DialogStandardButton.NoButton;
        RefreshLayout(realized.Window);
        Expect(CountVisualsByTypeName(buttonBox, "DialogButton") == 0,
            "DialogButtonBox should remove standard buttons when StandardButtons becomes NoButton.",
            failures);

        buttonBox.StandardButtons = DialogStandardButton.Ok | DialogStandardButton.Cancel;
        RefreshLayout(realized.Window);
        Expect(CountVisualsByTypeName(buttonBox, "DialogButton") == 2,
            "DialogButtonBox should recreate standard buttons without duplicates.",
            failures);

        var customButton = new DialogButton
        {
            Content = "Custom",
            Role    = DialogButtonRole.ActionRole
        };
        buttonBox.CustomButtons.Add(customButton);
        RefreshLayout(realized.Window);
        Expect(CountVisualsByTypeName(buttonBox, "DialogButton") == 3,
            "DialogButtonBox should add custom buttons through indexed collection changed sync.",
            failures);

        buttonBox.CustomButtons.Remove(customButton);
        RefreshLayout(realized.Window);
        Expect(CountVisualsByTypeName(buttonBox, "DialogButton") == 2,
            "DialogButtonBox should remove custom buttons through indexed collection changed sync.",
            failures);
    }

    private static void VerifyOverlayPresenterPartsLifecycle(ICollection<string> failures)
    {
        var button = new AtomUI.Desktop.Controls.Button
        {
            Content = "Open"
        };
        var dialog = CreateBasicDialog();
        dialog.PlacementTarget = button;
        dialog.IsModal         = true;
        dialog.IsResizable     = false;

        var root = new Avalonia.Controls.StackPanel
        {
            Children =
            {
                button,
                dialog
            }
        };

        var window = new AtomUI.Desktop.Controls.Window
        {
            Width         = 800,
            Height        = 600,
            Content       = root,
            ShowInTaskbar = false
        };

        window.Show();
        RefreshLayout(window);
        var openTask = OpenMeasuredDialog(dialog);
        RefreshLayout(window);

        var presenter = FindVisualByTypeName(window, "OverlayDialogPresenter");
        Expect(presenter != null,
            "Modal Dialog.OpenAsync should create an overlay presenter.",
            failures);
        if (presenter != null)
        {
            var resizer = FindVisualByTypeName(presenter, "OverlayDialogResizer");
            Expect(resizer is { IsVisible: false },
                "Non-resizable overlay presenter should keep OverlayDialogResizer hidden.",
                failures);
            Expect(GetPrivateField(
                       presenter,
                       "AtomUI.Desktop.Controls.OverlayDialogPresenter",
                       "_dialogMask") != null,
                "Modal overlay presenter should own its mask while open.",
                failures);

            dialog.IsResizable = true;
            RefreshLayout(window);
            Expect(resizer?.IsVisible == true,
                "Resizable overlay presenter should show OverlayDialogResizer.",
                failures);

            dialog.IsResizable = false;
            RefreshLayout(window);
            Expect(resizer?.IsVisible == false,
                "Disabling IsResizable should hide OverlayDialogResizer.",
                failures);
        }

        RejectMeasuredDialog(dialog, openTask);
        RefreshLayout(window);
        window.Close();

        if (presenter != null)
        {
            Expect(GetPrivateField(
                       presenter,
                       "AtomUI.Desktop.Controls.OverlayDialogPresenter",
                       "_dialogMask") == null,
                "Closed overlay presenter should release its mask field.",
                failures);
            Expect(FindVisualByTypeName(window, "OverlayDialogPresenter") == null,
                "Closed overlay presenter should detach from the window overlay layer.",
                failures);
        }
    }
}
