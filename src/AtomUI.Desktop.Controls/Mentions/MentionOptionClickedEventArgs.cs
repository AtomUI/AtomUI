using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes a pointer click on an enabled candidate for <see cref="Mentions.OptionClicked" />.
/// </summary>
public sealed class MentionOptionClickedEventArgs : RoutedEventArgs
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
    /// Creates the arguments for <see cref="Mentions.OptionClicked" />.
    /// </summary>
    /// <param name="option">
    /// The selected candidate.
    /// </param>
    /// <param name="triggerPrefix">
    /// The complete trigger prefix.
    /// </param>
    public MentionOptionClickedEventArgs(IMentionOption option, string triggerPrefix)
        : base(Mentions.OptionClickedEvent)
    {
        Option = option ?? throw new ArgumentNullException(nameof(option));
        TriggerPrefix = triggerPrefix ?? throw new ArgumentNullException(nameof(triggerPrefix));
    }
}
