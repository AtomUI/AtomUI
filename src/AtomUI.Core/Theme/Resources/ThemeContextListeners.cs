using Avalonia;

namespace AtomUI.Theme.Resources;

/// <summary>
/// Receives the new inherited <see cref="ThemeScope.ContextProperty" /> value of the element it registered for.
/// </summary>
internal interface IThemeContextListener
{
    void OnThemeContextChanged(ThemeContext? context);
}

/// <summary>
/// Routes <see cref="ThemeScope.ContextProperty" /> changes to the listeners of an element through one static
/// property observer, as <see cref="TokenOwnerListeners" /> does for the token owner: an element pays no
/// <c>PropertyChanged</c> handler that would run for each of its property changes, and only a context change costs
/// one attached-property read on the element.
/// </summary>
internal static class ThemeContextListeners
{
    private static readonly AttachedProperty<IThemeContextListener[]?> ListenersProperty =
        AvaloniaProperty.RegisterAttached<ThemeConfigProvider, StyledElement, IThemeContextListener[]?>(
            "ThemeContextListeners");

    // Kept alive for the process; the class-level observable fires for every element's context change.
    private static readonly IDisposable s_contextChanged = ThemeScope.ContextProperty.Changed
        .AddClassHandler<StyledElement>(static (element, e) =>
        {
            // The array is replaced on every change, so a listener that unsubscribes while being notified does not
            // disturb the iteration.
            if (element.GetValue(ListenersProperty) is { } listeners)
            {
                var context = (ThemeContext?)e.NewValue;
                foreach (var listener in listeners)
                {
                    listener.OnThemeContextChanged(context);
                }
            }
        });

    internal static void Add(StyledElement element, IThemeContextListener listener)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(listener);
        _ = s_contextChanged;
        var listeners = element.GetValue(ListenersProperty);
        element.SetValue(ListenersProperty, listeners is null ? [listener] : [.. listeners, listener]);
    }

    internal static void Remove(StyledElement element, IThemeContextListener listener)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element.GetValue(ListenersProperty) is not { } listeners)
        {
            return;
        }
        var index = Array.IndexOf(listeners, listener);
        if (index < 0)
        {
            return;
        }
        if (listeners.Length == 1)
        {
            element.ClearValue(ListenersProperty);
            return;
        }
        var remaining = new IThemeContextListener[listeners.Length - 1];
        Array.Copy(listeners, 0, remaining, 0, index);
        Array.Copy(listeners, index + 1, remaining, index, listeners.Length - index - 1);
        element.SetValue(ListenersProperty, remaining);
    }

    /// <summary>
    /// The number of registered listeners; contract tests pin that subscriptions release theirs.
    /// </summary>
    internal static int Count(StyledElement element) => element.GetValue(ListenersProperty)?.Length ?? 0;
}
