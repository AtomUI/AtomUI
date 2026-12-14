using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.Performance;

using AvaloniaButton = Avalonia.Controls.Button;

internal static partial class Program
{
    private static bool RunPopupConfirmStateVerification()
    {
        var failures = new List<string>();
        VerifyPopupConfirmClosedKeepsPopupLazy(failures);
        VerifyPopupConfirmContainerOptionalSlots(failures);
        VerifyPopupConfirmContainerSlotToggles(failures);
        VerifyPopupConfirmContainerButtonLifecycle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("PopupConfirm state verification passed.");
            return true;
        }

        Console.Error.WriteLine("PopupConfirm state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }

        return false;
    }

    private static void VerifyPopupConfirmClosedKeepsPopupLazy(ICollection<string> failures)
    {
        var popupConfirm = CreatePopupConfirm();
        using var _ = RealizeControl(popupConfirm);

        Expect(popupConfirm.Flyout != null,
            "PopupConfirm should create its Flyout after attach.",
            failures);
        if (popupConfirm.Flyout is not PopupFlyoutBase flyout)
        {
            return;
        }

        var popupState = GetPopupLazyState(flyout);
        Expect(!popupState.IsCreated,
            "Closed PopupConfirm should not create Popup shell before first open.",
            failures);
        Expect(!popupState.HasChild,
            "Closed PopupConfirm should not create popup child before first open.",
            failures);
    }

    private static void VerifyPopupConfirmContainerOptionalSlots(ICollection<string> failures)
    {
        using (var basicRealized = RealizeControl(CreateHostedPopupConfirmContainer()))
        {
            var container = basicRealized.RootControls[0];
            Expect(FindVisualByName<ContentPresenter>(container, "PART_Content") != null,
                "PopupConfirmContainer with Description should create PART_Content.",
                failures);
            Expect(FindVisualByName<AvaloniaButton>(container, "PART_CancelButton") != null,
                "PopupConfirmContainer with IsCancelButtonVisible=true should create PART_CancelButton.",
                failures);
            Expect(FindVisualByName<AvaloniaButton>(container, "PART_OkButton") != null,
                "PopupConfirmContainer should always create PART_OkButton.",
                failures);
        }

        using (var titleOnlyRealized = RealizeControl(CreateHostedPopupConfirmContainer(description: null)))
        {
            var container = titleOnlyRealized.RootControls[0];
            var contentPresenter = FindVisualByName<ContentPresenter>(container, "PART_Content");
            Expect(contentPresenter != null,
                "PopupConfirmContainer without Description should keep the static PART_Content slot.",
                failures);
            Expect(contentPresenter is { IsVisible: false, Content: null },
                "PopupConfirmContainer without Description should keep PART_Content hidden and empty.",
                failures);
        }

        using (var noCancelRealized = RealizeControl(CreateHostedPopupConfirmContainer(showCancelButton: false)))
        {
            var container = noCancelRealized.RootControls[0];
            var cancelButton = FindVisualByName<AvaloniaButton>(container, "PART_CancelButton");
            Expect(cancelButton != null,
                "PopupConfirmContainer with IsCancelButtonVisible=false should keep the static PART_CancelButton slot.",
                failures);
            Expect(cancelButton is { IsVisible: false },
                "PopupConfirmContainer with IsCancelButtonVisible=false should keep PART_CancelButton hidden.",
                failures);
            Expect(FindVisualByName<AvaloniaButton>(container, "PART_OkButton") != null,
                "PopupConfirmContainer without cancel button should keep PART_OkButton.",
                failures);
        }
    }

    private static void VerifyPopupConfirmContainerSlotToggles(ICollection<string> failures)
    {
        var owner = CreateHostedPopupConfirmContainer();
        using var realized = RealizeControl(owner);

        var firstContent = FindVisualByName<ContentPresenter>(owner, "PART_Content");
        Expect(firstContent is { IsVisible: true },
            "PopupConfirmContainer should start with a visible content presenter when Description is set.",
            failures);

        owner.Description = null;
        RefreshLayout(realized.Window);
        var hiddenContent = FindVisualByName<ContentPresenter>(owner, "PART_Content");
        Expect(ReferenceEquals(firstContent, hiddenContent),
            "PopupConfirmContainer should keep the static PART_Content slot after Description is cleared.",
            failures);
        Expect(hiddenContent is { IsVisible: false, Content: null },
            "PopupConfirmContainer should hide and clear PART_Content after Description is cleared.",
            failures);

        owner.Description = "Restored content";
        RefreshLayout(realized.Window);
        var restoredContent = FindVisualByName<ContentPresenter>(owner, "PART_Content");
        Expect(ReferenceEquals(firstContent, restoredContent),
            "PopupConfirmContainer should reuse the static PART_Content slot after Description is restored.",
            failures);
        Expect(restoredContent is { IsVisible: true, Content: "Restored content" },
            "PopupConfirmContainer should show restored Description in PART_Content.",
            failures);

        var firstCancelButton = FindVisualByName<AvaloniaButton>(owner, "PART_CancelButton");
        Expect(firstCancelButton is { IsVisible: true },
            "PopupConfirmContainer should start with a visible cancel button when IsCancelButtonVisible=true.",
            failures);

        owner.IsCancelButtonVisible = false;
        RefreshLayout(realized.Window);
        var hiddenCancelButton = FindVisualByName<AvaloniaButton>(owner, "PART_CancelButton");
        Expect(ReferenceEquals(firstCancelButton, hiddenCancelButton),
            "PopupConfirmContainer should keep the static PART_CancelButton slot when IsCancelButtonVisible=false.",
            failures);
        Expect(hiddenCancelButton is { IsVisible: false },
            "PopupConfirmContainer should hide PART_CancelButton when IsCancelButtonVisible=false.",
            failures);

        owner.IsCancelButtonVisible = true;
        RefreshLayout(realized.Window);
        var restoredCancelButton = FindVisualByName<AvaloniaButton>(owner, "PART_CancelButton");
        Expect(ReferenceEquals(firstCancelButton, restoredCancelButton),
            "PopupConfirmContainer should reuse the static PART_CancelButton slot after IsCancelButtonVisible=true.",
            failures);
        Expect(restoredCancelButton is { IsVisible: true },
            "PopupConfirmContainer should show PART_CancelButton after IsCancelButtonVisible=true.",
            failures);
    }

    private static void VerifyPopupConfirmContainerButtonLifecycle(ICollection<string> failures)
    {
        var owner = CreatePopupConfirm();
        owner.IsMotionEnabled = false;
        var confirmed = 0;
        var cancelled = 0;
        var clicks = 0;
        owner.Confirmed += (_, _) => confirmed++;
        owner.Cancelled += (_, _) => cancelled++;
        owner.PopupClick += (_, _) => clicks++;

        var window = new AtomUI.Desktop.Controls.Window { Content = owner, ShowInTaskbar = false };
        window.Show();
        try
        {
            RefreshLayout(window);
            owner.ShowFlyout(true);
            RefreshLayout(window);
            if (owner.Flyout?.Popup.Child is not Control presenter ||
                FindVisualByName<AvaloniaButton>(presenter, "PART_OkButton") is not { } ok ||
                FindVisualByName<AvaloniaButton>(presenter, "PART_CancelButton") is not { } cancel)
            {
                failures.Add("PopupConfirm should present both action buttons on first open.");
                return;
            }

            Expect(!GetLocalRoutedHandlerNames(ok).Any(name => name.Contains("Click")) &&
                   !GetLocalRoutedHandlerNames(cancel).Any(name => name.Contains("Click")),
                "PopupConfirm should route actions through the container class handler.", failures);
            owner.IsCancelButtonVisible = false;
            cancel.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
            Expect(cancelled == 0 && clicks == 0 && owner.Flyout.IsOpen,
                "A hidden cancel button must not dismiss the popup or raise an event.", failures);
            owner.IsCancelButtonVisible = true;
            ok.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
            Expect(confirmed == 1 && clicks == 1 && !owner.Flyout.IsOpen,
                "OK should confirm once and close the popup.", failures);

            window.Content = null;
            RefreshLayout(window);
            window.Content = owner;
            RefreshLayout(window);
            owner.ShowFlyout(true);
            RefreshLayout(window);
            if (owner.Flyout.Popup.Child is not Control reopened ||
                FindVisualByName<AvaloniaButton>(reopened, "PART_CancelButton") is not { } restored)
            {
                failures.Add("PopupConfirm should restore Cancel after reattachment.");
                return;
            }

            restored.RaiseEvent(new RoutedEventArgs(AvaloniaButton.ClickEvent));
            Expect(confirmed == 1 && cancelled == 1 && clicks == 2 && !owner.Flyout.IsOpen,
                "Cancel should fire once after reattachment and close the popup.", failures);
        }
        finally
        {
            window.Close();
        }
    }
}
