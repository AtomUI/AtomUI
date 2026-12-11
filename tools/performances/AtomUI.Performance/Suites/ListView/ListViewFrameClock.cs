using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Rendering.Composition;
using Avalonia.Threading;

namespace AtomUI.Performance;

// The ListView benchmark owns the UI pump. Timer deadlines advance only at the two
// checkpoints in each window, regardless of how long layout takes on the machine.
internal sealed class ListViewFrameClock : IDispatcherImpl
{
    internal const string Protocol = "headless-fixed-v1";
    private readonly Thread _owner = Thread.CurrentThread;
    private long? _nextTimer;
    private Compositor _compositor = null!;
    private Stopwatch _animationTime = null!;
    private Stopwatch _compositionTime = null!;

    public bool CurrentThreadIsLoopThread => Thread.CurrentThread == _owner;
    public long Now { get; private set; }
    public event Action? Timer;
    public event Action? Signaled { add { } remove { } }

    public void Signal() { } // Queued work is drained explicitly with RunJobs.
    public void UpdateTimer(long? dueTimeInMs) => _nextTimer = dueTimeInMs;

    internal void BindHeadlessClocks()
    {
        // Avalonia 12.2 uses independent stopwatches for animation pulses and server time.
        // A virtual dispatcher alone still samples different animation positions in equal frames.
        const BindingFlags instance = BindingFlags.NonPublic | BindingFlags.Instance;
        var media = typeof(Visual).Assembly.GetType("Avalonia.Media.MediaContext");
        var mediaContext = media?.GetProperty("Instance")?.GetValue(null);
        var compositor = typeof(AvaloniaHeadlessPlatform).GetProperty("Compositor", BindingFlags.NonPublic | BindingFlags.Static)
            ?.GetValue(null) as Compositor;
        var server = compositor is null ? null : typeof(Compositor).GetField("_server", instance)?.GetValue(compositor);
        if (compositor is null || mediaContext is null ||
            media!.GetField("_time", instance)?.GetValue(mediaContext) is not Stopwatch animationTime ||
            server?.GetType().GetProperty("Clock")?.GetValue(server) is not Stopwatch compositionTime)
        {
            throw new InvalidOperationException("The Headless clocks required by the ListView measurement are unavailable.");
        }
        _compositor = compositor;
        _animationTime = animationTime;
        _compositionTime = compositionTime;
        _animationTime.Reset();
        _compositionTime.Reset();
    }

    // Set elapsed stopwatch ticks on stopped framework clocks only. The measurement stopwatch is real.
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_elapsed")]
    private static extern ref long ElapsedTicks(Stopwatch stopwatch);

    internal void FinishBatch()
    {
        var rendered = _compositor.RequestCompositionBatchCommitAsync().Rendered;
        Dispatcher.UIThread.RunJobs();
        // A pending batch can occupy the first refresh and unblock this commit for the next.
        for (var step = 0; step < 2; step++)
        {
            Now += 17;
            var ticks = Now * Stopwatch.Frequency / 1000;
            ElapsedTicks(_animationTime) = ticks;
            ElapsedTicks(_compositionTime) = ticks;
            if (_nextTimer <= Now)
            {
                Timer?.Invoke();
            }
            Dispatcher.UIThread.RunJobs();
        }
        if (!rendered.IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("The ListView composition batch did not render at the scheduled checkpoint.");
        }
    }
}

internal readonly record struct ListViewFrameWorkload(int RenderedBatches, int MeasurePasses, int ArrangePasses, Size PanelSize);

internal sealed class ListViewWorkPanel : StackPanel
{
    private int _measurePasses;
    private int _arrangePasses;
    internal int RenderedBatches { get; set; }
    protected override Type StyleKeyOverride => typeof(StackPanel);

    internal ListViewFrameWorkload Workload => IsMeasureValid && IsArrangeValid
        ? new(RenderedBatches, _measurePasses, _arrangePasses, Bounds.Size)
        : throw new InvalidOperationException("The ListView workload did not finish layout.");

    protected override Size MeasureOverride(Size availableSize)
    {
        _measurePasses++;
        return base.MeasureOverride(availableSize);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _arrangePasses++;
        return base.ArrangeOverride(finalSize);
    }
}
