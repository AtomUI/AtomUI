using System.Reflection;
using AtomUI.Reflection;
using AvaloniaSplitView = Avalonia.Controls.SplitView;

namespace AtomUI.Desktop.Controls;

internal static class SplitViewReflectionExtensions
{
    private static readonly Lazy<FieldInfo> NativeSubscription = new(static () =>
        FixedMemberReflection.RequireField(
            typeof(AvaloniaSplitView).GetField("_pointerDisposable", BindingFlags.Instance | BindingFlags.NonPublic),
            typeof(AvaloniaSplitView), "_pointerDisposable", typeof(IDisposable)));

    // Avalonia reinstalls a combined pointer and back subscription on template and display mode changes.
    // It has no public switch for disabling that subscription while retaining overlay layout.
    internal static void ReleaseNativeLightDismiss(this AvaloniaSplitView splitView)
    {
        var field = NativeSubscription.Value;
        if (field.GetValue(splitView) is IDisposable subscription)
        {
            field.SetValue(splitView, null);
            subscription.Dispose();
        }
    }
}
