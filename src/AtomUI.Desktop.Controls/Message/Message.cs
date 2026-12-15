using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes one message. The manager reads the values once when the message is shown.
/// Use a separate icon instance for each card that can be visible at the same time.
/// </summary>
/// <param name="content">
/// The text displayed by the card.
/// </param>
public sealed class Message(string content) : IMessage
{
    /// <inheritdoc />
    public string Content { get; } = content;

    /// <inheritdoc />
    public MessageType Type { get; init; } = MessageType.Information;

    /// <inheritdoc />
    public PathIcon? Icon { get; init; }

    /// <summary>
    /// Time before automatic dismissal, excluding pauses. Defaults to three seconds.
    /// A nonpositive duration keeps the message open until explicitly dismissed.
    /// </summary>
    public TimeSpan Expiration { get; init; } = TimeSpan.FromSeconds(3);

    /// <inheritdoc />
    public Action? OnClose { get; init; }
}
