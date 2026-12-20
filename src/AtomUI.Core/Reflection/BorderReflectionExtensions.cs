using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;

namespace AtomUI.Reflection;

internal static class BorderReflectionExtensions
{
    private static readonly FieldInfo? CompositionCache = ResolveCompositionCache();

    // The class handler lives as long as the routed event. Never capture an application or a visual.
    private static readonly Lazy<IDisposable?> UnloadHandler = new(static () =>
        CompositionCache is null ? null : Control.UnloadedEvent.AddClassHandler<Border>(static (border, _) =>
        {
            if (Application.Current is { } application && ApplicationStartup.IsAttached(application))
            {
                border.ReleaseDetachedCompositionCache();
            }
        }, handledEventsToo: true));

    internal static void EnsureUnloadHandler() => _ = UnloadHandler.Value;

    [DynamicDependency("_borderVisual", typeof(Border))]
    private static FieldInfo? ResolveCompositionCache()
    {
        // Retire this workaround when Avalonia uses the current composition visual for corner updates.
        var field = typeof(Border).GetField("_borderVisual", BindingFlags.Instance | BindingFlags.NonPublic);
        if (field is null || field.IsInitOnly || !typeof(CompositionVisual).IsAssignableFrom(field.FieldType))
        {
            StartupProcess.LogWarning("Avalonia Border composition cache changed. Revalidate detached visual cleanup.");
            return null;
        }
        return field;
    }

    internal static void ReleaseDetachedCompositionCache(this Border border)
    {
        // Avalonia 12.2.2 can discard a parent's visual before its child list is synchronized.
        // Unloaded runs after compositor detach. Reattachment creates a new cache.
        if (!border.IsAttachedToVisualTree() && ElementComposition.GetElementVisual(border) is null)
        {
            CompositionCache?.SetValue(border, null);
        }
    }
}
