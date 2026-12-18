using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static IReadOnlyList<PerfScenario> CreatePopupConfirmScenarios()
    {
        return
        [
            new PerfScenario("PopupConfirm.Closed.Basic", _ => CreatePopupConfirm()),
            new PerfScenario("PopupConfirm.Closed.TitleOnly", _ => CreatePopupConfirm(description: null)),
            new PerfScenario("PopupConfirm.Closed.NoCancel", _ => CreatePopupConfirm(showCancelButton: false)),
            new PerfScenario("PopupConfirm.Closed.CustomIcon", _ => CreatePopupConfirm(icon: new QuestionCircleOutlined(), status: PopupConfirmStatus.Error)),
            new PerfScenario("PopupConfirm.HostedContainer.Basic", _ => CreateHostedPopupConfirmContainer()),
            new PerfScenario("PopupConfirm.HostedContainer.TitleOnly", _ => CreateHostedPopupConfirmContainer(description: null)),
            new PerfScenario("PopupConfirm.HostedContainer.NoCancel", _ => CreateHostedPopupConfirmContainer(showCancelButton: false)),
            new PerfScenario("PopupConfirm.GalleryShape.PopupConfirmShowCase", _ => CreatePopupConfirmShowCaseShape())
        ];
    }

    private static PopupConfirm CreatePopupConfirm(string? description = DefaultDescription,
                                                   bool showCancelButton = true,
                                                   PathIcon? icon = null,
                                                   PopupConfirmStatus status = PopupConfirmStatus.Warning,
                                                   string buttonText = "Delete",
                                                   PlacementMode placement = PlacementMode.Top,
                                                   bool shouldUseOverlayPopup = true)
    {
        return new PopupConfirm
        {
            Title                 = "Delete the task",
            Description           = description,
            IsCancelButtonVisible = showCancelButton,
            Icon                  = icon,
            ConfirmStatus         = status,
            OkText                = "Ok",
            CancelText            = "Cancel",
            Placement             = placement,
            IsArrowVisible        = true,
            PopupHostMode = shouldUseOverlayPopup ? PopupHostMode.Overlay : PopupHostMode.Native,
            Content               = new AtomUI.Desktop.Controls.Button
            {
                ButtonType = ButtonType.Default,
                IsDanger   = true,
                Content    = buttonText
            }
        };
    }

    private static PopupConfirm CreateHostedPopupConfirmContainer(string? description = DefaultDescription,
                                                                   bool showCancelButton = true)
    {
        // Measure the static message subtree with its logical owner, without opening a platform popup.
        var owner = CreatePopupConfirm(description, showCancelButton);
        owner.Content = new PopupConfirmContainer();
        return owner;
    }

    private static Control CreatePopupConfirmShowCaseShape()
    {
        var panel = new StackPanel
        {
            Spacing = 12
        };

        panel.Children.Add(CreatePopupConfirm(shouldUseOverlayPopup: false));
        panel.Children.Add(CreatePopupConfirm(shouldUseOverlayPopup: false));
        panel.Children.Add(CreatePlacementGrid<PopupConfirm>(placement => CreatePopupConfirm(
            placement: placement,
            buttonText: ShortPlacementLabel(placement))));
        panel.Children.Add(CreatePopupConfirm(
            icon: new QuestionCircleOutlined(),
            status: PopupConfirmStatus.Error));

        return panel;
    }

    private const string DefaultDescription = "Are you sure to delete this task?";
}
