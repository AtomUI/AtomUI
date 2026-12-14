using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Modal;

public class ModalViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "Modal";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private bool _isBasicModalOpened;

    public bool IsBasicModalOpened
    {
        get => _isBasicModalOpened;
        set => this.RaiseAndSetIfChanged(ref _isBasicModalOpened, value);
    }

    private bool _isBasicWindowModalOpened;

    public bool IsBasicWindowModalOpened
    {
        get => _isBasicWindowModalOpened;
        set => this.RaiseAndSetIfChanged(ref _isBasicWindowModalOpened, value);
    }

    private DialogHostType _messageBoxHostType;

    /// <summary>
    /// Host shared by the declarative and static examples in the message box card.
    /// </summary>
    public DialogHostType MessageBoxHostType
    {
        get => _messageBoxHostType;
        set => this.RaiseAndSetIfChanged(ref _messageBoxHostType, value);
    }

    private bool _isConfirmMsgBoxOpened;

    public bool IsConfirmMsgBoxOpened
    {
        get => _isConfirmMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isConfirmMsgBoxOpened, value);
    }

    private bool _isInformationMsgBoxOpened;

    public bool IsInformationMsgBoxOpened
    {
        get => _isInformationMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isInformationMsgBoxOpened, value);
    }

    private bool _isSuccessMsgBoxOpened;

    public bool IsSuccessMsgBoxOpened
    {
        get => _isSuccessMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isSuccessMsgBoxOpened, value);
    }

    private bool _isErrorMsgBoxOpened;

    public bool IsErrorMsgBoxOpened
    {
        get => _isErrorMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isErrorMsgBoxOpened, value);
    }

    private bool _isWarningMsgBoxOpened;

    public bool IsWarningMsgBoxOpened
    {
        get => _isWarningMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isWarningMsgBoxOpened, value);
    }

    private bool _isLoadingMsgBoxOpened;

    public bool IsLoadingMsgBoxOpened
    {
        get => _isLoadingMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isLoadingMsgBoxOpened, value);
    }

    private bool _isAsyncDialogOpened;

    public bool IsAsyncDialogOpened
    {
        get => _isAsyncDialogOpened;
        set => this.RaiseAndSetIfChanged(ref _isAsyncDialogOpened, value);
    }

    private bool _isCustomFooterDialogOpened;

    public bool IsCustomFooterDialogOpened
    {
        get => _isCustomFooterDialogOpened;
        set => this.RaiseAndSetIfChanged(ref _isCustomFooterDialogOpened, value);
    }

    private bool _isCustomFooterMsgBoxOpened;

    public bool IsCustomFooterMsgBoxOpened
    {
        get => _isCustomFooterMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isCustomFooterMsgBoxOpened, value);
    }

    private bool _isDraggableMsgBoxOpened;

    public bool IsDraggableMsgBoxOpened
    {
        get => _isDraggableMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isDraggableMsgBoxOpened, value);
    }

    private bool _isDelayedCloseMsgBoxOpened;

    public bool IsDelayedCloseMsgBoxOpened
    {
        get => _isDelayedCloseMsgBoxOpened;
        set => this.RaiseAndSetIfChanged(ref _isDelayedCloseMsgBoxOpened, value);
    }

    private int _countdownSeconds;

    public int CountdownSeconds
    {
        get => _countdownSeconds;
        set => this.RaiseAndSetIfChanged(ref _countdownSeconds, value);
    }

    private bool _isConfigureButtonsDialogOpened;

    public bool IsConfigureButtonsDialogOpened
    {
        get => _isConfigureButtonsDialogOpened;
        set => this.RaiseAndSetIfChanged(ref _isConfigureButtonsDialogOpened, value);
    }

    private bool _isSemanticStyleDialogOpen;

    public bool IsSemanticStyleDialogOpen
    {
        get => _isSemanticStyleDialogOpen;
        set => this.RaiseAndSetIfChanged(ref _isSemanticStyleDialogOpen, value);
    }

    private bool _isMessageBoxSemanticStyleOpen;

    public bool IsMessageBoxSemanticStyleOpen
    {
        get => _isMessageBoxSemanticStyleOpen;
        set => this.RaiseAndSetIfChanged(ref _isMessageBoxSemanticStyleOpen, value);
    }

    private bool _isWindowDialogSemanticOpen;

    public bool IsWindowDialogSemanticOpen
    {
        get => _isWindowDialogSemanticOpen;
        set => this.RaiseAndSetIfChanged(ref _isWindowDialogSemanticOpen, value);
    }

    private bool _isWindowDialogStyledOpen;

    public bool IsWindowDialogStyledOpen
    {
        get => _isWindowDialogStyledOpen;
        set => this.RaiseAndSetIfChanged(ref _isWindowDialogStyledOpen, value);
    }

    public ModalViewModel(IScreen screen)
    {
        HostScreen = screen;
    }

}
