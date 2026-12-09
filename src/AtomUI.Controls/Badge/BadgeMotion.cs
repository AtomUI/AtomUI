using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace AtomUI.Controls.Commons;

// The start state the session applies before the show motion plays, so the indicator does not flash at full size.
internal static class BadgeMotionTransforms
{
    internal static readonly ITransform ScaleNearZero = CreateScale();
    internal static readonly RelativePoint Origin = new(0.5, 0.5, RelativeUnit.Relative);

    private static ITransform CreateScale()
    {
        var builder = TransformOperations.CreateBuilder(1);
        builder.AppendScale(0.01, 0.01);
        return builder.Build();
    }
}
