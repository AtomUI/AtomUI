namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data of the <see cref="AbstractAutoComplete.Populated" /> event.
/// </summary>
public class CompletePopulatedEventArgs : EventArgs
{
    /// <summary>
    /// The read-only candidate snapshot shown by the popup for this query.
    /// </summary>
    public IList<IAutoCompleteOption>? Data { get; init; }
    
    /// <summary>
    /// Creates the arguments for the <see cref="AbstractAutoComplete.Populated" /> event.
    /// </summary>
    /// <param name="data">
    /// The matched options; stored as <see cref="Data" /> without being copied.
    /// </param>
    public CompletePopulatedEventArgs(IList<IAutoCompleteOption>? data)
    {
        Data = data;
    }
}
