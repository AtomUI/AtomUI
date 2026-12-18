using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes one message for <see cref="IMessageManager.Show" />. <see cref="Message" /> is an implementation.
/// </summary>
public interface IMessage
{
    /// <summary>
    /// The text that the message card shows.
    /// </summary>
    string Content { get; }

    /// <summary>
    /// A custom icon in front of the text. When it is <see langword="null" />, the card shows the built-in icon
    /// of <see cref="Type" />.
    /// </summary>
    PathIcon? Icon => null;

    /// <summary>
    /// The type of the message. It selects the built-in status icon and the colors of the card.
    /// </summary>
    MessageType Type => MessageType.Information;

    /// <summary>
    /// Time before automatic dismissal, excluding pauses. Defaults to three seconds.
    /// Nonpositive values keep the message open until explicitly dismissed.
    /// </summary>
    TimeSpan Expiration => TimeSpan.FromSeconds(3);

    /// <summary>
    /// Runs once after the manager has removed a closed card. Disposing the manager discards the callback.
    /// </summary>
    Action? OnClose => null;
}
