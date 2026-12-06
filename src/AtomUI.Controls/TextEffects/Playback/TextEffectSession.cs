using AtomUI.Controls.Commons;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform;

namespace AtomUI.Controls;

internal sealed class TextEffectSession(TextBlock owner, Action visibilityChanged, Action<TimeSpan> advance)
{
    private static readonly ThemeTokenResolver s_tokens = new();
    private MotionGate? _gate;
    private TextEffectClock? _clock;
    private IDisposable? _themeSubscription;
    private IPlatformSettings? _platformSettings;
    private Rect? _viewport;
    private TimeSpan? _lastFrame;
    private bool _scheduled;
    private bool _themeEnabled = true;
    private bool _highContrast;

    internal TopLevel? Root { get; private set; }
    internal int Generation { get; private set; }
    internal long WaitStarted { get; set; }
    internal TimeSpan WaitDuration { get; set; }
    internal bool IsWaiting { get; set; }

    internal TimeSpan RemainingDelay => IsWaiting
        ? TimeSpan.FromTicks(Math.Max(0, (WaitDuration - Stopwatch.GetElapsedTime(WaitStarted)).Ticks))
        : TimeSpan.Zero;

    internal bool HasViewport => _viewport.HasValue;
    internal bool IsInViewport => GetCoverage() > 0;
    internal bool HasPermission => owner.GetValue(MotionAwareControlProperty.IsMotionEnabledProperty) &&
                                   TextEffectMotion.GetIsEnabled(owner) && _themeEnabled && !_highContrast;

    /// <summary>
    /// Whether every condition except viewport coverage allows the effect to animate now.
    /// </summary>
    internal bool CanAnimate => Root is not null && _gate is { ShouldRun: true } && HasPermission &&
                                (Root is not Window window || window.WindowState != WindowState.Minimized);

    internal bool CanPlay => CanAnimate && IsInViewport;

    internal void Attach()
    {
        Root = TopLevel.GetTopLevel(owner);
        _clock = TextEffectClock.Current;
        if (Root is { } root)
        {
            root.Closed += OnRootClosed;
        }

        owner.EffectiveViewportChanged += OnViewportChanged;
        owner.SizeChanged += OnSizeChanged;
    }

    internal void Detach()
    {
        Disarm();
        owner.SizeChanged -= OnSizeChanged;
        owner.EffectiveViewportChanged -= OnViewportChanged;
        if (Root is { } root)
        {
            root.Closed -= OnRootClosed;
        }

        Root = null;
        _clock = null;
        _viewport = null;
    }

    internal void Arm()
    {
        if (_gate is not null || Root is null)
        {
            return;
        }

        _gate = new MotionGate(owner, OnGateChanged);
        if (Root is Window window)
        {
            window.PropertyChanged += OnWindowPropertyChanged;
        }

        _platformSettings = Application.Current?.PlatformSettings;
        if (_platformSettings is { } settings)
        {
            _highContrast = settings.GetColorValues().ContrastPreference == ColorContrastPreference.High;
            settings.ColorValuesChanged += OnColorValuesChanged;
        }

        _themeSubscription = s_tokens.Subscribe(owner, _ => RefreshPolicy());
        ReadThemePermission();
    }

    internal void Disarm()
    {
        Stop();
        if (_gate is null)
        {
            return;
        }

        if (Root is Window window)
        {
            window.PropertyChanged -= OnWindowPropertyChanged;
        }

        if (_platformSettings is not null)
        {
            _platformSettings.ColorValuesChanged -= OnColorValuesChanged;
            _platformSettings = null;
        }

        _themeSubscription?.Dispose();
        _themeSubscription = null;
        _gate.Dispose();
        _gate = null;
        _themeEnabled = true;
        _highContrast = false;
    }

    internal double GetCoverage()
    {
        if (_viewport is not { } viewport)
        {
            return 0;
        }

        // The layout height prevents stretch-aligned titles from counting empty space below the text.
        var padding = owner.Padding;
        var size = owner.Bounds.Size;
        var height = Math.Min(owner.TextLayout.Height, Math.Max(0, size.Height - padding.Top - padding.Bottom));
        var text = new Rect(padding.Left, padding.Top, Math.Max(0, size.Width - padding.Left - padding.Right), height);
        var intersection = viewport.Intersect(text);
        var area = Math.Min(viewport.Width, text.Width) * Math.Min(viewport.Height, text.Height);
        return area > 0 ? intersection.Width * intersection.Height / area : 0;
    }

    internal void RefreshPolicy()
    {
        ReadThemePermission();
        visibilityChanged();
    }

    private void ReadThemePermission()
    {
        // The runtime permission follows a replaced ControlTheme too, so it cannot live in a default Setter.
        var snapshot = ThemeScope.ResolveContext(owner)?.Snapshot;
        var token = (int)SharedTokenKind.EnableMotion;
        _themeEnabled = snapshot is null ||
                        (s_tokens.GetGlobal<bool>(snapshot, token) &&
                         (!snapshot.Registry.TryGetControl(owner.GetType(), out var control) ||
                          s_tokens.GetEffectiveGlobal<bool>(snapshot, control.Slot, token)));
    }

    internal void Start(TimeSpan delay = default)
    {
        if (_clock is null)
        {
            return;
        }

        Generation++;
        _lastFrame = null;
        _scheduled = true;
        _clock.Start(this, delay);
    }

    internal void Stop()
    {
        if (!_scheduled)
        {
            return;
        }

        _scheduled = false;
        Generation++;
        _lastFrame = null;
        _clock?.Stop(this);
    }

    internal void Advance(TimeSpan time, int generation)
    {
        if (generation != Generation || Root is null)
        {
            return;
        }

        var delta = _lastFrame is { } last && time > last ? time - last : TimeSpan.Zero;
        _lastFrame = time;
        advance(delta);
    }

    private void OnGateChanged(bool enabled) => visibilityChanged();

    private void OnViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
    {
        _viewport = e.EffectiveViewport;
        visibilityChanged();
    }

    private void OnSizeChanged(object? sender, SizeChangedEventArgs e) => visibilityChanged();

    private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Window.WindowStateProperty)
        {
            visibilityChanged();
        }
    }

    private void OnColorValuesChanged(object? sender, PlatformColorValues e)
    {
        _highContrast = e.ContrastPreference == ColorContrastPreference.High;
        visibilityChanged();
    }

    private void OnRootClosed(object? sender, EventArgs e)
    {
        Detach();
        visibilityChanged();
    }
}
