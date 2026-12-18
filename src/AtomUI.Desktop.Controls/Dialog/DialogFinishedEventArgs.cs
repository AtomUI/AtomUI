namespace AtomUI.Desktop.Controls;

/// <summary>
/// Carries the result of the close request that ended a dialog, for the <see cref="Dialog.Finished" /> event.
/// </summary>
public class DialogFinishedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the submitted value, or the acceptance or rejection code if no value was supplied.
    /// Other closes without a value return <see langword="null" />.
    /// </summary>
    public object? Result { get; }
    /// <summary>
    /// Creates the event data for a close that ended with the given result.
    /// </summary>
    /// <param name="result">
    /// The result of the close request. See <see cref="Result" />.
    /// </param>
    public DialogFinishedEventArgs(object? result)
    {
        Result = result;
    }
}