namespace AtomUI.Desktop.Controls;

/// <summary>
/// The immutable outcome of a single dialog session.
/// </summary>
/// <param name="Reason">
/// The reason the session closed.
/// </param>
/// <param name="Value">
/// The submitted value, or <see langword="null" /> when none was supplied.
/// </param>
public sealed record DialogResult(DialogCloseReason Reason, object? Value)
{
    /// <summary>
    /// Whether the dialog was accepted, independently of the submitted value.
    /// </summary>
    public bool IsAccepted => Reason == DialogCloseReason.Accepted;

    /// <summary>
    /// Whether the dialog was rejected, independently of the submitted value.
    /// </summary>
    public bool IsRejected => Reason == DialogCloseReason.Rejected;

    internal static DialogCode? GetCode(DialogCloseReason reason) => reason switch
    {
        DialogCloseReason.Accepted => DialogCode.Accepted,
        DialogCloseReason.Rejected => DialogCode.Rejected,
        _ => null
    };
}

/// <summary>
/// The immutable outcome of a single dialog session with a typed value.
/// </summary>
/// <typeparam name="T">
/// The type of the submitted value.
/// </typeparam>
/// <param name="Reason">
/// The reason the session closed.
/// </param>
/// <param name="Value">
/// The submitted value, or the default of <typeparamref name="T" /> when absent.
/// </param>
public sealed record DialogResult<T>(DialogCloseReason Reason, T? Value)
{
    /// <summary>
    /// Whether the dialog was accepted, independently of the submitted value.
    /// </summary>
    public bool IsAccepted => Reason == DialogCloseReason.Accepted;

    /// <summary>
    /// Whether the dialog was rejected, independently of the submitted value.
    /// </summary>
    public bool IsRejected => Reason == DialogCloseReason.Rejected;
}
