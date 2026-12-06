using Avalonia;

namespace AtomUI.Controls.Input;

internal struct HoldProgress
{
    private readonly double _initialProgress;
    private readonly TimeSpan _duration;
    private readonly double _requiredMilliseconds;

    internal HoldProgress(double initialProgress, TimeSpan duration)
    {
        _initialProgress = initialProgress;
        _duration = duration;
        _requiredMilliseconds = (1 - initialProgress) * duration.TotalMilliseconds;
        Value = initialProgress;
    }

    internal double Value { get; private set; }

    internal bool Advance(TimeSpan elapsed)
    {
        var next = Math.Min(1, _initialProgress + elapsed / _duration);
        if (next <= Value)
        {
            return false;
        }

        Value = next;
        return true;
    }

    internal GestureCancellationReason CheckRelease(ulong pressed, ulong released, DeviceClock? clock) =>
        CheckDuration(pressed, released, _requiredMilliseconds, clock);

    internal static GestureCancellationReason CheckDuration(
        ulong pressedAt, ulong releasedAt, double requiredMilliseconds, DeviceClock? clock)
    {
        if (clock is not { } device || !device.TryMeasure(pressedAt, releasedAt, out var elapsed))
        {
            return GestureCancellationReason.Invalidated;
        }

        var error = device.Uncertainty;
        if (elapsed - error >= requiredMilliseconds)
        {
            return GestureCancellationReason.None;
        }

        return elapsed + error < requiredMilliseconds
            ? GestureCancellationReason.EarlyRelease
            : GestureCancellationReason.Invalidated;
    }
}

/// <summary>
/// Describes a backend's input timestamps in milliseconds.
/// </summary>
/// <param name="Uncertainty">
/// The largest amount by which the difference of two stamps can differ from the real interval.
/// </param>
/// <param name="Wraps32">
/// Whether the stamps are a 32-bit counter that restarts at zero.
/// </param>
internal readonly record struct DeviceClock(double Uncertainty, bool Wraps32)
{
    internal bool TryMeasure(ulong pressedAt, ulong releasedAt, out double elapsed)
    {
        if (releasedAt >= pressedAt)
        {
            elapsed = releasedAt - pressedAt;
            return true;
        }

        // A hold shorter than the 49.7-day counter period that crosses the wrap appears to run backwards.
        if (Wraps32 && pressedAt <= uint.MaxValue)
        {
            elapsed = (uint)((uint)releasedAt - (uint)pressedAt);
            return true;
        }

        elapsed = 0;
        return false;
    }
}

internal enum DragAxis
{
    Undecided,
    Horizontal,
    Yield
}

internal struct HorizontalDisplacement(Point origin)
{
    private Point _origin = origin;

    internal double Offset { get; private set; }

    internal DragAxis Classify(Point point, double threshold)
    {
        var delta = point - _origin;
        var x = Math.Abs(delta.X);
        var y = Math.Abs(delta.Y);
        if (Math.Max(x, y) < threshold)
        {
            return DragAxis.Undecided;
        }

        return x > y ? DragAxis.Horizontal : DragAxis.Yield;
    }

    internal void ResetOrigin(Point origin)
    {
        _origin = origin;
        Offset = 0;
    }

    internal double Update(Point point)
    {
        Offset = point.X - _origin.X;
        return Offset;
    }
}
