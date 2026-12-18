using System.ComponentModel;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes a proposed insertion before it changes the editor for <see cref="Mentions.MentionInserting" />.
/// </summary>
public sealed class MentionInsertingEventArgs : CancelEventArgs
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
    /// The text to insert between the prefix and separator. Set this property to replace the candidate text,
    /// or set <see cref="CancelEventArgs.Cancel" /> to keep the editor unchanged.
    /// </summary>
    public string Text
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates the arguments for <see cref="Mentions.MentionInserting" />.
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
    public MentionInsertingEventArgs(IMentionOption option, string triggerPrefix, string text)
    {
        Option = option ?? throw new ArgumentNullException(nameof(option));
        TriggerPrefix = triggerPrefix ?? throw new ArgumentNullException(nameof(triggerPrefix));
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }
}
