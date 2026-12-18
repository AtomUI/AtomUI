namespace AtomUI.Desktop.Controls;

/// <summary>
/// Supplies the ordered candidates for one search. The control never filters these options again.
/// </summary>
/// <param name="filterValue">
/// The current search value, including null for the initial query.
/// </param>
/// <param name="cancellationToken">
/// Canceled when the query times out or is superseded.
/// </param>
/// <returns>
/// The options to display. An empty list is a successful result.
/// </returns>
public delegate Task<IReadOnlyList<ISelectOption>> SelectOptionsProvider(
    object? filterValue, CancellationToken cancellationToken);

/// <summary>
/// A request to provide the options of one search. Leave it unanswered to filter the local collection.
/// </summary>
public sealed class SelectPopulatingEventArgs : EventArgs
{
    /// <summary>
    /// The filter value when this request started.
    /// </summary>
    public object? FilterValue { get; }

    /// <summary>
    /// Canceled when the request times out, is superseded or loses its popup.
    /// </summary>
    public CancellationToken CancellationToken { get; }

    internal IReadOnlyList<ISelectOption>? Options { get; private set; }
    internal Task<IReadOnlyList<ISelectOption>>? PendingOptions { get; private set; }
    private bool _completed;

    internal SelectPopulatingEventArgs(object? filterValue, CancellationToken cancellationToken)
    {
        FilterValue = filterValue;
        CancellationToken = cancellationToken;
    }

    /// <summary>
    /// Supplies a snapshot instead of filtering the local options. Call once during the event.
    /// </summary>
    /// <param name="options">
    /// Options in display order. An empty sequence shows no results.
    /// </param>
    public void SetOptions(IEnumerable<ISelectOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        VerifyAvailable();
        Options = Array.AsReadOnly(options.ToArray());
    }

    /// <summary>
    /// Supplies a pending result. Pass the task during the event, before awaiting it.
    /// </summary>
    /// <typeparam name="TOptions">
    /// The collection returned by the task.
    /// </typeparam>
    /// <param name="options">
    /// The task that provides the candidates in display order.
    /// </param>
    public void SetOptions<TOptions>(Task<TOptions> options) where TOptions : IEnumerable<ISelectOption>
    {
        ArgumentNullException.ThrowIfNull(options);
        VerifyAvailable();
        PendingOptions = ReadOptionsAsync(options);
    }

    internal void Complete() => _completed = true;

    private void VerifyAvailable()
    {
        if (_completed || Options is not null || PendingOptions is not null)
        {
            throw new InvalidOperationException("Supply one result during the Populating event.");
        }
    }

    private static async Task<IReadOnlyList<ISelectOption>> ReadOptionsAsync<TOptions>(Task<TOptions> task)
        where TOptions : IEnumerable<ISelectOption>
    {
        var result = await task.ConfigureAwait(false);
        return result as IReadOnlyList<ISelectOption> ?? result.ToArray();
    }
}

/// <summary>
/// The final ordered options for a successful search, including an empty result.
/// </summary>
public sealed class SelectPopulatedEventArgs : EventArgs
{
    /// <summary>
    /// The filter value that produced the result.
    /// </summary>
    public object? FilterValue { get; }

    /// <summary>
    /// A read-only snapshot of the candidates.
    /// </summary>
    public IReadOnlyList<ISelectOption> Options { get; }

    internal SelectPopulatedEventArgs(object? filterValue, IReadOnlyList<ISelectOption> options)
    {
        FilterValue = filterValue;
        Options = options;
    }
}
