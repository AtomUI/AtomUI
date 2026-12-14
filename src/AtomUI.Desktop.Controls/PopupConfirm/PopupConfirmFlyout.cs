using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal sealed class PopupConfirmFlyout : Flyout
{
    internal int CloseRequestId { get; private set; }

    protected override Control CreatePresenter()
    {
        // The base presenter binds to Content and can be reused across openings.
        Content = new PopupConfirmContainer();
        return base.CreatePresenter();
    }

    protected override bool HideCore(bool canCancel = true)
    {
        // Reopening during the exit motion cancels it without a second Opened event.
        // An action handler that requested a close already owns that decision.
        ++CloseRequestId;
        return base.HideCore(canCancel);
    }
}
