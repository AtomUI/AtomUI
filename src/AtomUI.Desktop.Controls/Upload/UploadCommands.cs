using System.Windows.Input;
using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

// One file action of an Upload, exposed as a command whose parameter is the UploadFile. The owner raises
// CanExecuteChanged when the list, a file's status or upload capability, the transport or the attachment changes.
internal sealed class UploadFileCommand : ICommand
{
    private readonly Func<UploadFile, bool> _canExecute;
    private readonly Action<UploadFile> _execute;

    internal UploadFileCommand(Func<UploadFile, bool> canExecute, Action<UploadFile> execute)
    {
        _canExecute = canExecute;
        _execute    = execute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => parameter is UploadFile file && _canExecute(file);

    public void Execute(object? parameter)
    {
        if (parameter is UploadFile file && _canExecute(file))
        {
            _execute(file);
        }
    }

    internal void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
