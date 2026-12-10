using System.ComponentModel;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Context and cancellation request for a load started by a derived <see cref="Select" /> through
/// <see cref="Select.NotifyOptionsLoading" />.
/// </summary>
public class SelectOptionsLoadingEventArgs : CancelEventArgs
{
    /// <summary>
    /// The <see cref="Select.OptionsAsyncLoadContext" /> of the select at the time of the load.
    /// </summary>
    public object? Context { get; }

    /// <summary>
    /// Creates the event data for a starting options load.
    /// </summary>
    /// <param name="context">
    /// The <see cref="Select.OptionsAsyncLoadContext" /> of the load.
    /// </param>
    public SelectOptionsLoadingEventArgs(object? context)
    {
        Context = context;
    }
}