using System.Reactive.Disposables;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Displays the time left until a deadline or the time elapsed since a start time.
/// Only an attached, effectively visible control runs a refresh timer.
/// </summary>
public class TimerStatistic : AbstractStatistic
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<DateTime> ValueProperty =
        AvaloniaProperty.Register<TimerStatistic, DateTime>(nameof(Value));

    /// <summary>
    /// Identifies the <see cref="Format" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> FormatProperty =
        AvaloniaProperty.Register<TimerStatistic, string?>(nameof(Format));

    /// <summary>
    /// Identifies the <see cref="Formatter" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<TimeSpan, string?>?> FormatterProperty =
        AvaloniaProperty.Register<TimerStatistic, Func<TimeSpan, string?>?>(nameof(Formatter));

    /// <summary>
    /// Identifies the <see cref="RefreshDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> RefreshDurationProperty =
        AvaloniaProperty.Register<TimerStatistic, TimeSpan>(nameof(RefreshDuration),
            validate: static value => value == TimeSpan.Zero || value.TotalMilliseconds is >= 1 and <= int.MaxValue);

    /// <summary>
    /// A future value starts a countdown. An earlier value shows elapsed time. The direction is
    /// chosen when the value changes, even before attachment. Unspecified times use the local clock.
    /// <see cref="DateTime.MinValue" /> clears the display and stops the timer.
    /// </summary>
    public DateTime Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// A <see cref="TimeSpan" /> format, for example <c>hh\:mm\:ss\.fff</c>. By default the display
    /// shows minutes and seconds, adding total hours from one hour on.
    /// </summary>
    public string? Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    /// <summary>
    /// Replaces <see cref="Format" /> with a callback that receives the remaining or elapsed time.
    /// A null result leaves the value area empty.
    /// </summary>
    public Func<TimeSpan, string?>? Formatter
    {
        get => GetValue(FormatterProperty);
        set => SetValue(FormatterProperty, value);
    }

    /// <summary>
    /// Refresh interval from 1 to 2,147,483,647 milliseconds. Zero (the default) schedules updates
    /// at second boundaries, or every 10 ms for fractional seconds and custom callbacks.
    /// A countdown always schedules its last update by the deadline.
    /// </summary>
    public TimeSpan RefreshDuration
    {
        get => GetValue(RefreshDurationProperty);
        set => SetValue(RefreshDurationProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised once per countdown after the display reaches zero and refreshing stops. When the
    /// deadline passes while hidden or detached, the next visible attachment delivers the event.
    /// </summary>
    public event EventHandler? CountdownFinished;

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<TimerStatistic, TimeSpan> RemainingTimeProperty =
        AvaloniaProperty.RegisterDirect<TimerStatistic, TimeSpan>(nameof(RemainingTime), o => o.RemainingTime);

    internal static readonly DirectProperty<TimerStatistic, string?> RemainingTimeTextProperty =
        AvaloniaProperty.RegisterDirect<TimerStatistic, string?>(nameof(RemainingTimeText), o => o.RemainingTimeText);

    private TimeSpan _remainingTime;
    internal TimeSpan RemainingTime => _remainingTime;

    private string? _remainingTimeText;
    internal string? RemainingTimeText => _remainingTimeText;

    #endregion

    private enum TimerMode
    {
        Inactive,
        Elapsed,
        Countdown,
        Finished
    }

    private TimerMode _mode;
    private DispatcherTimer? _timer;
    private CompositeDisposable? _visibilitySubscriptions;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateTimer();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseTimer();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Only a new target chooses the direction and starts a new countdown. Overrides must call
    /// the base implementation to keep the display and schedule current.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            var target = Value;
            _mode = target == default ? TimerMode.Inactive :
                target > GetCurrentTime(target) ? TimerMode.Countdown : TimerMode.Elapsed;
            UpdateTimer();
        }
        else if (change.Property == FormatProperty ||
                 change.Property == FormatterProperty ||
                 change.Property == RefreshDurationProperty)
        {
            UpdateTimer();
        }
    }

    private static DateTime GetCurrentTime(DateTime target)
    {
        return target.Kind == DateTimeKind.Utc ? DateTime.UtcNow : DateTime.Now;
    }

    private void UpdateTimer()
    {
        if (_mode == TimerMode.Inactive)
        {
            ReleaseTimer();
            SetAndRaise(RemainingTimeProperty, ref _remainingTime, TimeSpan.Zero);
            SetAndRaise(RemainingTimeTextProperty, ref _remainingTimeText, null);
        }
        else if (_mode == TimerMode.Finished)
        {
            UpdateText(TimeSpan.Zero);
        }
        else if (this.IsAttachedToVisualTree())
        {
            if (_visibilitySubscriptions is null)
            {
                _visibilitySubscriptions = new CompositeDisposable();
                // Tracking reports the initial state synchronously, including hidden ancestors.
                this.TrackEffectiveVisibility(HandleVisibilityChanged, _visibilitySubscriptions);
            }
            else if (_timer?.IsEnabled == true)
            {
                RefreshTime();
            }
        }
    }

    private void HandleVisibilityChanged(bool visible)
    {
        if (!visible)
        {
            _timer?.Stop();
            return;
        }

        if (_timer is null)
        {
            _timer = new DispatcherTimer();
            _timer.Tick += HandleTickElapsed;
        }
        RefreshTime();
    }

    private void ReleaseTimer()
    {
        _visibilitySubscriptions?.Dispose();
        _visibilitySubscriptions = null;
        if (_timer is not null)
        {
            _timer.Stop();
            _timer.Tick -= HandleTickElapsed;
            _timer = null;
        }
    }

    private void HandleTickElapsed(object? sender, EventArgs args)
    {
        RefreshTime();
    }

    private void RefreshTime()
    {
        var target = Value;
        var now = GetCurrentTime(target);
        var duration = _mode == TimerMode.Countdown ? target - now : now - target;
        if (_mode == TimerMode.Countdown && duration <= TimeSpan.Zero)
        {
            _mode = TimerMode.Finished;
            ReleaseTimer();
            UpdateText(TimeSpan.Zero);
            CountdownFinished?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }

        if (_timer is { } timer)
        {
            var interval = GetNextInterval(duration);
            if (timer.Interval != interval)
            {
                timer.Interval = interval;
            }
            timer.Start();
        }
        UpdateText(duration);
    }

    private TimeSpan GetNextInterval(TimeSpan duration)
    {
        var milliseconds = RefreshDuration.TotalMilliseconds;
        if (milliseconds == 0)
        {
            var format = Format;
            if (Formatter is not null || format is "" or "c" or "g" or "G" or "t" or "T" ||
                format.AsSpan().IndexOfAny('f', 'F') >= 0)
            {
                milliseconds = 10;
            }
            else
            {
                // The display truncates fractional seconds. A countdown crosses the displayed
                // boundary just after the whole second, elapsed time exactly at it.
                var fraction = duration.Ticks % TimeSpan.TicksPerSecond;
                milliseconds = _mode == TimerMode.Countdown
                    ? fraction / TimeSpan.TicksPerMillisecond + 1
                    : 1000 - fraction / TimeSpan.TicksPerMillisecond;
            }
        }

        if (_mode == TimerMode.Countdown)
        {
            milliseconds = Math.Min(milliseconds, duration.TotalMilliseconds);
        }
        return TimeSpan.FromMilliseconds(Math.Max(1, Math.Ceiling(milliseconds)));
    }

    private void UpdateText(TimeSpan duration)
    {
        SetAndRaise(RemainingTimeProperty, ref _remainingTime, duration);
        var text = Formatter is { } formatter ? formatter(duration) :
            Format is { } format ? duration.ToString(format) :
            duration.TotalHours >= 1 ? $"{(int)duration.TotalHours:00}:{duration.Minutes:00}:{duration.Seconds:00}" :
            $"{duration.Minutes:00}:{duration.Seconds:00}";
        SetAndRaise(RemainingTimeTextProperty, ref _remainingTimeText, text);
    }
}
