namespace AtomUI.Desktop.Controls;

/// <summary>
/// Data for the <see cref="Mentions.CandidateTriggered" /> event. The control raises the event right before
/// loading candidates for a newly active prefix.
/// </summary>
public class MentionCandidateTriggeredEventArgs : EventArgs
{
    /// <summary>
    /// The full matched prefix from
    /// <see cref="Mentions.TriggerPrefix" />.
    /// </summary>
    public string TriggerChar { get; }

    /// <summary>
    /// Creates the arguments for a typed trigger character.
    /// </summary>
    /// <param name="triggerChar">
    /// The matched prefix, stored as <see cref="TriggerChar" />.
    /// </param>
    public MentionCandidateTriggeredEventArgs(string triggerChar)
    {
        TriggerChar = triggerChar;
    }
}