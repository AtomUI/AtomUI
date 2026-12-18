using System.ComponentModel;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data for <see cref="AbstractAutoComplete.Populating" />. Submit the options or their task during the event
/// to replace local filtering for this query. The first submission wins. Setting
/// <see cref="CancelEventArgs.Cancel" /> without a submission cancels the query.
/// </summary>
public class CompletePopulatingEventArgs : CancelEventArgs
{
    /// <summary>
    /// The text that the options are matched against: the value of the input when the population starts.
    /// </summary>
    public string? Predicate { get; }

    /// <summary>
    /// Creates the arguments for the <see cref="AbstractAutoComplete.Populating" /> event.
    /// </summary>
    /// <param name="predicate">
    /// The text the options are matched against; stored as <see cref="Predicate" />.
    /// </param>
    public CompletePopulatingEventArgs(string? predicate)
    {
        Predicate = predicate;
    }

    internal IReadOnlyList<IAutoCompleteOption>? Options { get; private set; }
    internal Task<IReadOnlyList<IAutoCompleteOption>>? PendingOptions { get; private set; }

    /// <summary>
    /// Supplies the final candidates in display order. The control copies them without changing its local source.
    /// </summary>
    /// <param name="options">
    /// The candidates, or an empty list if nothing matches.
    /// </param>
    public void SetOptions(IReadOnlyList<IAutoCompleteOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (Options is null && PendingOptions is null)
        {
            Options = Array.AsReadOnly(options.ToArray());
        }
    }

    /// <summary>
    /// Supplies an asynchronous query. The control waits for the task only while this request is current,
    /// applies the configured timeout and publishes the result on the UI thread.
    /// </summary>
    /// <param name="options">
    /// A task returning the final candidates in display order.
    /// </param>
    public void SetOptions(Task<IReadOnlyList<IAutoCompleteOption>> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (Options is null && PendingOptions is null)
        {
            PendingOptions = options;
        }
    }
}
