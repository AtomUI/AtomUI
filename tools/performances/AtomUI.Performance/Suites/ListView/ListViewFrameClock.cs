using System.Diagnostics;
using System.Reflection;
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
    private HeadlessClocks _clocks = null!;

    public bool CurrentThreadIsLoopThread => Thread.CurrentThread == _owner;
    public long Now { get; private set; }
    public event Action? Timer;
    public event Action? Signaled { add { } remove { } }

    public void Signal() { } // Queued work is drained explicitly with RunJobs.
    public void UpdateTimer(long? dueTimeInMs) => _nextTimer = dueTimeInMs;

    internal void BindHeadlessClocks() => _clocks = new HeadlessClocks();

    internal void FinishBatch()
    {
        var rendered = _clocks.Compositor.RequestCompositionBatchCommitAsync().Rendered;
        Dispatcher.UIThread.RunJobs();
        // A pending batch can occupy the first refresh and unblock this commit for the next.
        for (var step = 0; step < 2; step++)
        {
            Now += 17;
            _clocks.SetElapsed(Now * Stopwatch.Frequency / 1000);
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

    // The virtual dispatcher alone cannot synchronize animation pulses and composition time.
    // Bind the two framework clocks once, before sampling. Never change the measurement stopwatch.
    private sealed class HeadlessClocks
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private static readonly FieldInfo Elapsed = typeof(Stopwatch).GetField("_elapsed", Instance)
            ?? throw new MissingFieldException(typeof(Stopwatch).FullName, "_elapsed");

        private readonly Stopwatch _animation;
        private readonly Stopwatch _composition;

        internal Compositor Compositor { get; }

        internal HeadlessClocks()
        {
            var media = typeof(Visual).Assembly.GetType("Avalonia.Media.MediaContext", throwOnError: true)!;
            var context = media.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)?.GetValue(null)
                ?? throw new MissingMemberException(media.FullName, "Instance");
            Compositor = typeof(AvaloniaHeadlessPlatform).GetProperty("Compositor", BindingFlags.NonPublic | BindingFlags.Static)
                ?.GetValue(null) as Compositor ?? throw new InvalidOperationException("Headless compositor is unavailable.");
            var server = typeof(Compositor).GetField("_server", Instance)?.GetValue(Compositor)
                ?? throw new MissingFieldException(typeof(Compositor).FullName, "_server");
            _animation = media.GetField("_time", Instance)?.GetValue(context) as Stopwatch
                ?? throw new MissingFieldException(media.FullName, "_time");
            _composition = server.GetType().GetProperty("Clock", BindingFlags.Public | BindingFlags.Instance)
                ?.GetValue(server) as Stopwatch ?? throw new MissingMemberException(server.GetType().FullName, "Clock");
            if (Elapsed.FieldType != typeof(long) || Elapsed.IsInitOnly)
            {
                throw new NotSupportedException("Stopwatch._elapsed must be a writable Int64 field.");
            }

            _animation.Reset();
            _composition.Reset();
        }

        internal void SetElapsed(long ticks)
        {
            object value = ticks;
            Elapsed.SetValue(_animation, value);
            Elapsed.SetValue(_composition, value);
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
