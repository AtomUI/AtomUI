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

    internal GestureCancellationReason CheckRelease(ulong pressed, ulong released, double? uncertainty) =>
        CheckDuration(pressed, released, _requiredMilliseconds, uncertainty);

    internal static GestureCancellationReason CheckDuration(
        ulong pressedAt, ulong releasedAt, double requiredMilliseconds, double? uncertainty)
    {
        if (uncertainty is not { } error || releasedAt < pressedAt)
        {
            return GestureCancellationReason.Invalidated;
        }

        var elapsed = (double)(releasedAt - pressedAt);
        if (elapsed - error >= requiredMilliseconds)
        {
            return GestureCancellationReason.None;
        }

        return elapsed + error < requiredMilliseconds
            ? GestureCancellationReason.EarlyRelease
            : GestureCancellationReason.Invalidated;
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
