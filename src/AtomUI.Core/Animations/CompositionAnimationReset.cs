using Avalonia;
using Avalonia.Rendering.Composition;

namespace AtomUI.Animations;

// In Avalonia 12.2.2 StopAnimation mutates the server clock from the caller's thread.
// A direct value cancels pending keyframes and retires the active animation on the render thread.
// An unchanged client value is skipped, so mark the channel dirty first. Only the final value
// is serialized in this composition batch.
internal static class CompositionAnimationReset
{
    internal static void ResetRotation(CompositionVisual visual)
    {
        if (visual.RotationAngle == 0)
        {
            visual.RotationAngle = MathF.Tau;
        }
        visual.RotationAngle = 0;
    }

    internal static void RestoreOpacity(CompositionVisual visual, float opacity)
    {
        if (visual.Opacity == opacity)
        {
            visual.Opacity = opacity == 0 ? 1 : 0;
        }
        visual.Opacity = opacity;
    }

    internal static void RestoreTranslation(CompositionVisual visual, Vector3D translation)
    {
        if (visual.Translation == translation)
        {
            visual.Translation = translation == default ? new Vector3D(1, 0, 0) : default;
        }
        visual.Translation = translation;
    }

    internal static void RestoreScale(CompositionVisual visual, Vector3D scale)
    {
        if (visual.Scale == scale)
        {
            visual.Scale = scale == default ? new Vector3D(1, 1, 1) : default;
        }
        visual.Scale = scale;
    }
}
