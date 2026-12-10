namespace AtomUI.Desktop.Controls;

/// <summary>
/// The current request's context and outcome. A successful result is published to
/// <see cref="Select.OptionsSource" /> before <see cref="Select.OptionsLoaded" /> is raised.
/// </summary>
public class SelectOptionsLoadedEventArgs
{
    /// <summary>
    /// The <see cref="Select.OptionsAsyncLoadContext" /> of the select at the time of the load.
    /// </summary>
    public object? Context { get; }
    /// <summary>
    /// The outcome of the load, or <see langword="null" /> for a custom notification without a result.
    /// </summary>
    public SelectOptionsLoadResult? Result { get; }

    /// <summary>
    /// Creates the event data for a finished options load.
    /// </summary>
    /// <param name="context">
    /// The <see cref="Select.OptionsAsyncLoadContext" /> of the load.
    /// </param>
    /// <param name="result">
    /// The outcome of the load, or <see langword="null" /> for a custom notification without a result.
    /// </param>
    public SelectOptionsLoadedEventArgs(object? context, SelectOptionsLoadResult? result)
    {
        Context = context;
        Result  = result;
    }
}