namespace AtomUI.Controls;

/// <summary>
/// Describes a change in the committed or previewed rating. Values are in stars. Null denotes an unrated value or an inactive preview.
/// </summary>
public class RateValueChangedEventArgs : EventArgs
{
    /// <summary>
    /// Rating before the change.
    /// </summary>
    public double? OldValue { get; }

    /// <summary>
    /// Rating after the change.
    /// </summary>
    public double? NewValue { get; }

    /// <summary>
    /// Initializes the notification with the previous and new ratings.
    /// </summary>
    public RateValueChangedEventArgs(double? oldValue, double? newValue)
    {
        OldValue = oldValue;
        NewValue = newValue;
    }
}
