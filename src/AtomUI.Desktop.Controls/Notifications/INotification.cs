using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Values read once by <see cref="INotificationManager.Show" /> to create a notification card.
/// </summary>
public interface INotification
{
    /// <summary>
    /// Headline displayed above the message.
    /// </summary>
    string Title { get; }

    /// <summary>
    /// Message below the title. Strings are selectable and wrap. A null value omits the message.
    /// </summary>
    object? Content { get; }

    /// <summary>
    /// Severity used for the card surface and default icon. Defaults to <see cref="NotificationType.Default" />.
    /// </summary>
    NotificationType Type => NotificationType.Default;

    /// <summary>
    /// Custom icon. A null value uses the severity icon, if any.
    /// </summary>
    PathIcon? Icon => null;

    /// <summary>
    /// Content of the action area. A null value hides the area.
    /// </summary>
    object? Actions => null;

    /// <summary>
    /// Optional template for <see cref="Actions" />.
    /// </summary>
    IDataTemplate? ActionsTemplate => null;

    /// <summary>
    /// Total time before automatic dismissal, excluding pauses. Defaults to 4.5 seconds.
    /// Nonpositive values disable automatic dismissal.
    /// </summary>
    TimeSpan Expiration => TimeSpan.FromSeconds(4.5);

    /// <summary>
    /// Shows remaining time along the bottom edge for a positive duration. Off by default.
    /// </summary>
    bool IsProgressBarEnabled => false;

    /// <summary>
    /// Called on a primary tap of the card outside buttons and nested cards. The tap does not dismiss the card.
    /// </summary>
    Action? OnClick => null;

    /// <summary>
    /// Called once after normal dismissal and removal, including expiry and eviction. Disposing the manager
    /// discards pending callbacks. Exceptions from a close callback do not interrupt the remaining dismissals.
    /// </summary>
    Action? OnClose => null;
}
