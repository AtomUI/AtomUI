namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes a pending close of a dialog and is handed to the <see cref="Dialog.BeforeCloseAsync" /> callback,
/// which returns <see langword="true" /> to let the close proceed or <see langword="false" /> to keep the dialog
/// open. The callback is not called for a close that is forced or already canceled by the
/// <see cref="Dialog.Closing" /> handlers.
/// </summary>
public sealed class DialogClosingContext
{
    internal DialogClosingContext(
        Dialog dialog,
        object? result,
        DialogCloseReason reason,
        DialogButton? sourceButton,
        CancellationToken cancellationToken)
    {
        Dialog            = dialog;
        Result            = result;
        DialogCode        = DialogResult.GetCode(reason);
        Reason            = reason;
        SourceButton      = sourceButton;
        CancellationToken = cancellationToken;
    }

    /// <summary>
    /// Gets the dialog that is about to close.
    /// </summary>
    public Dialog Dialog { get; }
    /// <summary>
    /// Gets the submitted value, or the acceptance or rejection code if no value was supplied.
    /// Other closes without a value return <see langword="null" />.
    /// </summary>
    public object? Result { get; }
    /// <summary>
    /// Gets the acceptance or rejection code for the requested close, even when a value was supplied.
    /// Other close reasons have no code.
    /// </summary>
    public DialogCode? DialogCode { get; }
    /// <summary>
    /// Gets what initiated the close.
    /// </summary>
    public DialogCloseReason Reason { get; }
    /// <summary>
    /// Gets the dialog button that initiated the close, or <see langword="null" /> when the close was not
    /// initiated by a dialog button.
    /// </summary>
    public DialogButton? SourceButton { get; }
    /// <summary>
    /// Gets a token that is canceled when the pending close is dropped or superseded, for example because a
    /// forced close took over. Pass it to the asynchronous work of the callback so that the work stops then.
    /// </summary>
    public CancellationToken CancellationToken { get; }
}
