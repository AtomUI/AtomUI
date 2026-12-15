using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Desktop.Controls;

internal static class BorderBeamColorStops
{
    private static readonly ImmutableGradientStop Tail = new(1d, Colors.Transparent);

    internal static IReadOnlyList<ImmutableGradientStop> Normalize(
        IReadOnlyList<BorderBeamColorStop>? stops,
        Color startColor,
        Color endColor,
        double maxVisibleStopPercent)
    {
        var end = NormalizePercent(maxVisibleStopPercent);
        if (stops is not { Count: > 0 })
        {
            return new ImmutableGradientStop[]
            {
                new(0d, startColor),
                new(end, endColor),
                Tail
            };
        }

        var result = new List<ImmutableGradientStop>(stops.Count + 2);
        for (var index = 0; index < stops.Count; ++index)
        {
            var stop = stops[index];
            var offset = NormalizePercent(stop.Percent) * end;
            result.Add(new ImmutableGradientStop(offset, stop.Color));
        }

        result.Sort(static (left, right) => left.Offset.CompareTo(right.Offset));
        if (result[^1].Offset < end)
        {
            result.Add(new ImmutableGradientStop(end, result[^1].Color));
        }

        result.Add(Tail);
        return result;
    }

    private static double NormalizePercent(double percent)
    {
        return double.IsFinite(percent) ? Math.Clamp(percent, 0d, 100d) / 100d : 0d;
    }
}
