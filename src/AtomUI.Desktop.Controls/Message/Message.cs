using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes one message. The manager reads the values once when the message is shown.
/// Use a separate icon instance for each card that can be visible at the same time.
/// </summary>
/// <param name="content">
/// The text displayed by the card.
/// </param>
/// <param name="type">
/// The status that selects the card colors and default icon.
/// </param>
/// <param name="icon">
/// A custom icon, or <see langword="null" /> to use the status icon.
/// </param>
/// <param name="expiration">
/// The display duration. A null value uses three seconds. A nonpositive duration disables automatic dismissal.
/// </param>
/// <param name="onClose">
/// An optional callback invoked after the manager removes the closed card.
/// </param>
public class Message(string content,
                     MessageType type = MessageType.Information,
                     PathIcon? icon = null,
                     TimeSpan? expiration = null,
                     Action? onClose = null) : IMessage
{
    /// <summary>
    /// Creates an informational message with the default display duration.
    /// </summary>
    /// <param name="content">
    /// The text displayed by the card.
    /// </param>
    public Message(string content)
        : this(content, MessageType.Information)
    {
    }

    /// <inheritdoc />
    public string Content { get; } = content;

    /// <inheritdoc />
    public MessageType Type { get; init; } = type;

    /// <inheritdoc />
    public PathIcon? Icon { get; init; } = icon;

    /// <summary>
    /// Time before automatic dismissal, excluding pauses. Defaults to three seconds.
    /// A nonpositive duration keeps the message open until explicitly dismissed.
    /// </summary>
    public TimeSpan Expiration { get; init; } = expiration ?? TimeSpan.FromSeconds(3);

    /// <inheritdoc />
    public Action? OnClose { get; init; } = onClose;
}
