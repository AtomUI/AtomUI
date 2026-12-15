namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data for the <see cref="Mentions.Populated" /> event, which the control raises after it filtered its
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
    /// The filtered candidates; stored as <see cref="Options" />.
    /// </param>
    public MentionsPopulatedEventArgs(IReadOnlyList<IMentionOption> options)
    {
        Options = options;
    }
}