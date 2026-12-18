namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data for the <see cref="Mentions.Populated" /> event, which the control raises after it resolved the
/// candidates for the current text and handed them to the candidate list.
/// </summary>
public class MentionsPopulatedEventArgs
{
    /// <summary>
    /// The candidates for this query. The list is empty when there are no matches.
    /// </summary>
    public IReadOnlyList<IMentionOption> Options { get; }
    
    /// <summary>
    /// Creates the arguments for a populated candidate list.
    /// </summary>
    /// <param name="options">
    /// The final candidates in display order, or an empty list if nothing matched.
    /// </param>
    public MentionsPopulatedEventArgs(IReadOnlyList<IMentionOption> options)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));
    }
}