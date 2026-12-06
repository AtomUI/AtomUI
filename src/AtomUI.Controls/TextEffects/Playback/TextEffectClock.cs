using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Controls;

internal sealed class TextEffectClock
{
    private static readonly ConditionalWeakTable<Application, TextEffectClock> s_applications = new();
    private static readonly TextEffectClock s_withoutApplication = new();

    internal static TextEffectClock Current => Application.Current is { } application
        ? s_applications.GetValue(application, static _ => new TextEffectClock())
        : s_withoutApplication;

    private TextEffectClock()
    {
        _onFrame = OnFrame;
    }
    private readonly List<TextEffectSession> _active = [];
    private readonly List<TextEffectSession> _waiting = [];
    private readonly List<(TextEffectSession Session, int Generation)> _frame = [];
    private readonly Action<TimeSpan> _onFrame;
    private DispatcherTimer? _timer;
    private bool _framePending;
    private bool _dispatching;
    private bool _wakeChanged;

    internal void Start(TextEffectSession session, TimeSpan delay)
    {
        Remove(session);
        if (delay > TimeSpan.Zero)
        {
            // The difference between the start timestamp and now, rather than an absolute deadline,
            // also lets callers supply TimeSpan.MaxValue without overflowing a timestamp.
            session.WaitStarted = Stopwatch.GetTimestamp();
            session.WaitDuration = delay;
            session.IsWaiting = true;
            _waiting.Add(session);
            _wakeChanged = true;
        }
        else
        {
            _active.Add(session);
        }

        Schedule();
    }

    internal void Stop(TextEffectSession session)
    {
        if (Remove(session))
        {
            Schedule();
        }
    }

    private bool Remove(TextEffectSession session)
    {
        var waiting = _waiting.Remove(session);
        session.IsWaiting = false;
        _wakeChanged |= waiting;
        return _active.Remove(session) || waiting;
    }

    private void Schedule()
    {
        if (_dispatching)
        {
            return;
        }

        if (!_framePending && FindRoot() is { } root)
        {
            _framePending = true;
            root.RequestAnimationFrame(_onFrame);
        }

        if (!_wakeChanged)
        {
            return;
        }

        _wakeChanged = false;
        _timer?.Stop();
        if (_waiting.Count == 0)
        {
            return;
        }

        var next = TimeSpan.FromDays(1);
        var now = Stopwatch.GetTimestamp();
        foreach (var session in _waiting)
        {
            var remaining = session.WaitDuration - Stopwatch.GetElapsedTime(session.WaitStarted, now);
            if (remaining < next)
            {
                next = remaining;
            }
        }

        if (_timer is null)
        {
            _timer = new DispatcherTimer();
            _timer.Tick += OnWake;
        }

        _timer.Interval = next > TimeSpan.Zero ? next : TimeSpan.Zero;
        _timer.Start();
    }

    private TopLevel? FindRoot()
    {
        // Any attached session can request the shared frame; the first one may have lost its root.
        foreach (var session in _active)
        {
            if (session.Root is { } root)
            {
                return root;
            }
        }

        return null;
    }

    private void OnWake(object? sender, EventArgs e)
    {
        _wakeChanged = true;
        var now = Stopwatch.GetTimestamp();
        for (var i = _waiting.Count - 1; i >= 0; i--)
        {
            var session = _waiting[i];
            if (Stopwatch.GetElapsedTime(session.WaitStarted, now) >= session.WaitDuration)
            {
                _waiting.RemoveAt(i);
                session.IsWaiting = false;
                _active.Add(session);
            }
        }

        Schedule();
    }

    private void OnFrame(TimeSpan time)
    {
        _framePending = false;
        _dispatching = true;
        try
        {
            foreach (var session in _active)
            {
                _frame.Add((session, session.Generation));
            }

            foreach (var (session, generation) in _frame)
            {
                session.Advance(time, generation);
            }
        }
        finally
        {
            _frame.Clear();
            _dispatching = false;
            Schedule();
        }
    }
}
