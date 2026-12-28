using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal sealed class PopupConfirmFlyout : Flyout
{
    internal int CloseRequestId { get; private set; }

    protected override Control CreatePresenter()
    {
        // The base presenter binds to Content and can be reused across openings.
        Content = new PopupConfirmContainer();
        var presenter = base.CreatePresenter();
        // The runtime presenter shares the plain flyout theme. Let the confirmation
        // template scroll its message alone so focus on the buttons keeps the title in view.
        ScrollViewer.SetVerticalScrollBarVisibility(presenter, ScrollBarVisibility.Disabled);
        return presenter;
    }

    protected override bool HideCore(bool canCancel = true)
    {
        // Reopening during the exit motion cancels it without a second Opened event.
        // An action handler that requested a close already owns that decision.
        ++CloseRequestId;
        return base.HideCore(canCancel);
    }
}
