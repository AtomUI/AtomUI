using System.ComponentModel;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Context of a pending options request. Set <see cref="CancelEventArgs.Cancel" /> to prevent the loader
/// from running and leave the dropdown closed.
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