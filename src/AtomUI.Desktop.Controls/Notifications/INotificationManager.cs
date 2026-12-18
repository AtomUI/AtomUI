namespace AtomUI.Desktop.Controls;

/// <summary>
/// Shows notifications as cards and dismisses them individually or as a group on the UI thread.
/// </summary>
public interface INotificationManager
{
    /// <summary>
    /// Adds a card for the notification to the stack and, when its <see cref="INotification.Expiration" /> is
    /// greater than <see cref="TimeSpan.Zero" />, starts the countdown to its automatic close. May be called
    /// before the manager is attached to a visual tree.
    /// </summary>
    /// <param name="notification">
    /// The notification to display.
    /// </param>
    /// <param name="classes">
    /// Style classes added to the card, or <see langword="null" /> to add none.
    /// </param>
    void Show(INotification notification, string[]? classes = null);

    /// <summary>
    /// Closes the oldest active card shown with this exact notification instance on the UI thread.
    /// Does nothing if there is no match. Calls made while a card is closing skip that card.
    /// </summary>
    void Close(INotification notification);

    /// <summary>
    /// Closes every notification that is shown, running each <see cref="INotification.OnClose" /> callback.
    /// </summary>
    void DestroyAll();
}
