using System.Reflection;
using AtomUI.Reflection;
using AvaloniaSplitView = Avalonia.Controls.SplitView;

namespace AtomUI.Desktop.Controls;

internal static class SplitViewReflectionExtensions
{
    private static readonly Lazy<Action<AvaloniaSplitView>> InvalidateSubscription = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaSplitView).GetMethod("InvalidateLightDismissSubscription",
                BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null),
            typeof(AvaloniaSplitView), "InvalidateLightDismissSubscription()").CreateDelegate<Action<AvaloniaSplitView>>());

    // The base class owns disposal. Reopening the pane to subscribe again would raise a duplicate pane event.
    internal static void RestoreLightDismissSubscription(this AvaloniaSplitView splitView) => InvalidateSubscription.Value(splitView);
}
