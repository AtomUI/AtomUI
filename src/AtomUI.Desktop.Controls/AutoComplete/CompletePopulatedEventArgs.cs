namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data of the <see cref="AbstractAutoComplete.Populated" /> event.
/// </summary>
public class CompletePopulatedEventArgs : EventArgs
{
    /// <summary>
    /// The read-only candidate snapshot shown by the popup for this query.
    /// </summary>
    public IReadOnlyList<IAutoCompleteOption> Options { get; }
    
    /// <summary>
    /// Creates the arguments for the <see cref="AbstractAutoComplete.Populated" /> event.
    /// </summary>
    /// <param name="options">
    /// The final candidates in display order, or an empty list if nothing matched.
    /// </param>
    public CompletePopulatedEventArgs(IReadOnlyList<IAutoCompleteOption> options)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));
    }
}
