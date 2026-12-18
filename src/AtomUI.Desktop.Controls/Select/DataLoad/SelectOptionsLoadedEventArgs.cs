namespace AtomUI.Desktop.Controls;

/// <summary>
/// The context, filter and outcome of the current asynchronous load or search.
/// </summary>
public class SelectOptionsLoadedEventArgs
{
    /// <summary>
    /// The <see cref="Select.OptionsAsyncLoadContext" /> of the select at the time of the load.
    /// </summary>
    public object? Context { get; }
    /// <summary>
    /// The filter value captured by the search, or null for a full collection load.
    /// </summary>
    public object? FilterValue { get; }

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
    /// <param name="filterValue">
    /// The search value when this request started.
    /// </param>
    public SelectOptionsLoadedEventArgs(object? context, SelectOptionsLoadResult? result, object? filterValue = null)
    {
        Context = context;
        Result  = result;
        FilterValue = filterValue;
    }
}