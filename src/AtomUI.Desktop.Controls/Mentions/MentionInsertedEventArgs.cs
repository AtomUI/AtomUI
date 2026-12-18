namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes a successful insertion into the editor for <see cref="Mentions.MentionInserted" />.
/// </summary>
public sealed class MentionInsertedEventArgs : EventArgs
{
    /// <summary>
    /// The original candidate chosen by the user.
    /// </summary>
    public IMentionOption Option { get; }

    /// <summary>
    /// The complete trigger prefix matched in the editor.
    /// </summary>
    public string TriggerPrefix { get; }

    /// <summary>
    /// The text inserted between the prefix and separator, including any change made during
    /// <see cref="Mentions.MentionInserting" />.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// Creates the arguments for <see cref="Mentions.MentionInserted" />.
    /// </summary>
    /// <param name="option">
    /// The selected candidate.
    /// </param>
    /// <param name="triggerPrefix">
    /// The complete trigger prefix.
    /// </param>
    /// <param name="text">
    /// The candidate text without the prefix or separator.
    /// </param>
    public MentionInsertedEventArgs(IMentionOption option, string triggerPrefix, string text)
    {
        Option = option ?? throw new ArgumentNullException(nameof(option));
        TriggerPrefix = triggerPrefix ?? throw new ArgumentNullException(nameof(triggerPrefix));
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }
}
