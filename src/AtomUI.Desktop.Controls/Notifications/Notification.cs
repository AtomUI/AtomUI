using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes one notification. The manager copies its values when shown. Supply fresh controls for
/// the icon, content and actions if multiple cards will be displayed at the same time.
/// </summary>
/// <param name="title">
/// The headline shown above the message.
/// </param>
/// <param name="content">
/// The message or content control. A null value omits the message.
/// </param>
/// <param name="type">
/// Severity used for the surface and default icon.
/// </param>
public class Notification(string title, object? content = null, NotificationType type = NotificationType.Default)
    : INotification
{
    /// <inheritdoc />
    public string Title { get; } = title;

    /// <inheritdoc />
    public object? Content { get; } = content;

    /// <inheritdoc />
    public NotificationType Type { get; init; } = type;

    /// <inheritdoc />
    public PathIcon? Icon { get; init; }

    /// <inheritdoc />
    public object? Actions { get; init; }

    /// <inheritdoc />
    public IDataTemplate? ActionsTemplate { get; init; }

    /// <summary>
    /// Time before automatic dismissal, excluding pauses. Defaults to 4.5 seconds. A nonpositive
    /// duration keeps the notification open until it is dismissed explicitly.
    /// </summary>
    public TimeSpan Expiration { get; init; } = TimeSpan.FromSeconds(4.5);

    /// <inheritdoc />
    public bool IsProgressBarEnabled { get; init; }

    /// <inheritdoc />
    public Action? OnClick { get; init; }

    /// <inheritdoc />
    public Action? OnClose { get; init; }
}
