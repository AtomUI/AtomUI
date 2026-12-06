namespace AtomUI.Controls.Input;

/// <summary>
/// Owns a gesture's input subscriptions and active pointer session on the UI dispatcher.
/// </summary>
public sealed class GestureAttachment : IDisposable
{
    private PointerGesture? _gesture;

    internal GestureAttachment(PointerGesture gesture)
    {
        _gesture = gesture;
    }

    /// <summary>
    /// Cancels the current session, synchronously notifying the consumer if the gesture was recognized.
    /// </summary>
    public void Cancel()
    {
        _gesture?.Cancel();
    }

    /// <summary>
    /// Detaches the gesture and releases its resources without sending further notifications.
    /// </summary>
    public void Dispose()
    {
        if (_gesture is { } gesture)
        {
            gesture.VerifyAccess();
            _gesture = null;
            gesture.Dispose();
        }
    }
}
