using System.Diagnostics;
using Avalonia.Threading;

namespace AtomUI.Controls;

/// <summary>
/// Coordinates feedback lifetimes through one lazily-created dispatcher timer.
/// </summary>
internal sealed class FeedbackLifetimeScheduler : IDisposable
{
    private static readonly TimeSpan MinimumWakeup = TimeSpan.FromMilliseconds(1);
    private readonly IFeedbackClock _clock;
    private readonly IFeedbackWakeup _wakeup;
    private readonly Dictionary<IFeedbackLifetimeItem, Entry> _entries = new();
    private readonly List<IFeedbackLifetimeItem> _removeItems = new();
    private readonly List<KeyValuePair<IFeedbackLifetimeItem, Entry>> _expiredItems = new();
    private bool _isProcessingWakeup;
    private bool _isAllPaused;
    private bool _isDisposed;

    internal FeedbackLifetimeScheduler()
        : this(StopwatchFeedbackClock.Instance, new DispatcherFeedbackWakeup())
    {
    }

    internal FeedbackLifetimeScheduler(IFeedbackClock clock, IFeedbackWakeup wakeup)
    {
        _clock = clock;
        _wakeup = wakeup;
    }

    internal TimeSpan ProgressRefreshInterval { get; set; } = TimeSpan.FromMilliseconds(80);

    internal int Count => _entries.Count;

    internal bool IsAllPaused => _isAllPaused;

    internal void Register(IFeedbackLifetimeItem item, TimeSpan duration, bool isPaused = false)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (duration <= TimeSpan.Zero || item.IsClosing || item.IsClosed)
        {
            Remove(item);
            return;
        }

        var now = _clock.Now;
        _entries[item] = new Entry
        {
            StartedAt = now,
            IsItemPaused = isPaused,
            Remaining = duration
        };
        ScheduleNext(now);
    }

    internal bool Remove(IFeedbackLifetimeItem item)
    {
        if (!_entries.Remove(item))
        {
            return false;
        }

        ScheduleNext(_clock.Now);
        return true;
    }

    internal void SetPaused(IFeedbackLifetimeItem item, bool isPaused)
    {
        if (!_entries.TryGetValue(item, out var entry) || entry.IsItemPaused == isPaused)
        {
            return;
        }

        var now = _clock.Now;
        if (isPaused)
        {
            if (!_isAllPaused)
            {
                CaptureRemaining(entry, now);
            }
            entry.IsItemPaused = true;
        }
        else
        {
            entry.IsItemPaused = false;
            if (!_isAllPaused)
            {
                entry.StartedAt = now;
            }
        }

        ScheduleNext(now);
    }

    internal void SetAllPaused(bool isPaused)
    {
        if (_isAllPaused == isPaused)
        {
            return;
        }

        var now = _clock.Now;
        if (isPaused)
        {
            foreach (var entry in _entries.Values)
            {
                if (!entry.IsItemPaused)
                {
                    CaptureRemaining(entry, now);
                }
            }
        }

        _isAllPaused = isPaused;
        if (!isPaused)
        {
            foreach (var entry in _entries.Values)
            {
                if (!entry.IsItemPaused)
                {
                    entry.StartedAt = now;
                }
            }
        }

        ScheduleNext(now);
    }

    // A progress visual may be created or uncovered while its deadline is paused.
    internal TimeSpan? GetRemaining(IFeedbackLifetimeItem item)
    {
        if (!_entries.TryGetValue(item, out var entry))
        {
            return null;
        }
        if (_isAllPaused || entry.IsItemPaused)
        {
            return entry.Remaining;
        }
        var remaining = entry.GetRemaining(_clock.Now);
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    internal void Refresh()
    {
        if (_isDisposed)
        {
            return;
        }
        ScheduleNext(_clock.Now);
    }

    internal void Clear()
    {
        _entries.Clear();
        _removeItems.Clear();
        _expiredItems.Clear();
        _isAllPaused = false;
        _wakeup.Cancel();
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        Clear();
        _wakeup.Dispose();
    }

    private void HandleWakeup()
    {
        if (_isDisposed)
        {
            return;
        }

        _isProcessingWakeup = true;
        try
        {
            var now = _clock.Now;

            foreach (var pair in _entries)
            {
                var item = pair.Key;
                var entry = pair.Value;
                if (item.IsClosing || item.IsClosed)
                {
                    _removeItems.Add(item);
                    continue;
                }
                if (_isAllPaused || entry.IsItemPaused)
                {
                    continue;
                }

                var remaining = entry.GetRemaining(now);
                if (remaining <= TimeSpan.Zero)
                {
                    entry.Remaining = TimeSpan.Zero;
                    _expiredItems.Add(pair);
                    continue;
                }

                if (WantsProgressUpdates(item))
                {
                    item.UpdateRemaining(remaining);
                }
            }

            for (var i = 0; i < _removeItems.Count; i++)
            {
                _entries.Remove(_removeItems[i]);
            }
            for (var i = 0; i < _expiredItems.Count; i++)
            {
                // A previous card's close callback can cancel or replace another card's countdown.
                var (item, expired) = _expiredItems[i];
                if (_entries.TryGetValue(item, out var current) && ReferenceEquals(expired, current))
                {
                    _entries.Remove(item);
                    item.RequestClose();
                }
            }
        }
        finally
        {
            // A drained queue may never wake again; release this batch immediately.
            _removeItems.Clear();
            _expiredItems.Clear();
            _isProcessingWakeup = false;
            ScheduleNext(_clock.Now);
        }
    }

    private void ScheduleNext(TimeSpan now)
    {
        // A callback may run a nested dispatcher loop. Finish the current batch before rearming the timer.
        if (_isProcessingWakeup || _isDisposed)
        {
            return;
        }
        _wakeup.Cancel();
        if (_isAllPaused || _entries.Count == 0)
        {
            return;
        }

        TimeSpan? next = null;
        foreach (var pair in _entries)
        {
            var item = pair.Key;
            var entry = pair.Value;
            if (entry.IsItemPaused || item.IsClosing || item.IsClosed)
            {
                continue;
            }

            var remaining = entry.GetRemaining(now);
            if (next is null || remaining < next)
            {
                next = remaining;
            }
            if (WantsProgressUpdates(item) && ProgressRefreshInterval > TimeSpan.Zero &&
                ProgressRefreshInterval < next)
            {
                next = ProgressRefreshInterval;
            }
        }

        if (next is null)
        {
            return;
        }
        if (next < MinimumWakeup)
        {
            next = MinimumWakeup;
        }
        _wakeup.Schedule(next.Value, HandleWakeup);
    }

    private static bool WantsProgressUpdates(IFeedbackLifetimeItem item) =>
        item is IFeedbackProgressItem { IsProgressUpdateNeeded: true };

    private static void CaptureRemaining(Entry entry, TimeSpan now)
    {
        var remaining = entry.GetRemaining(now);
        entry.Remaining = remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    private sealed class Entry
    {
        // Subtract elapsed time so even TimeSpan.MaxValue can be paused and resumed.
        internal TimeSpan StartedAt { get; set; }
        internal TimeSpan GetRemaining(TimeSpan now) => Remaining - (now - StartedAt);
        internal TimeSpan Remaining { get; set; }
        internal bool IsItemPaused { get; set; }
    }
}

internal sealed class StopwatchFeedbackClock : IFeedbackClock
{
    internal static StopwatchFeedbackClock Instance { get; } = new();

    private readonly long _origin = Stopwatch.GetTimestamp();

    private StopwatchFeedbackClock()
    {
    }

    public TimeSpan Now => Stopwatch.GetElapsedTime(_origin);
}

internal sealed class DispatcherFeedbackWakeup : IFeedbackWakeup
{
    private DispatcherTimer? _timer;
    private Action? _callback;
    private bool _isDisposed;

    public void Schedule(TimeSpan due, Action callback)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        _callback = callback;
        _timer ??= CreateTimer();
        _timer.Stop();
        // DispatcherTimer accepts a signed 32-bit millisecond interval. Recheck longer lifetimes in chunks.
        _timer.Interval = due.TotalMilliseconds > int.MaxValue ? TimeSpan.FromMilliseconds(int.MaxValue) : due;
        _timer.Start();
    }

    public void Cancel()
    {
        _timer?.Stop();
        _callback = null;
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        Cancel();
        if (_timer is not null)
        {
            _timer.Tick -= HandleTick;
            _timer = null;
        }
    }

    private DispatcherTimer CreateTimer()
    {
        var timer = new DispatcherTimer();
        timer.Tick += HandleTick;
        return timer;
    }

    private void HandleTick(object? sender, EventArgs e)
    {
        _timer?.Stop();
        var callback = _callback;
        _callback = null;
        callback?.Invoke();
    }
}
