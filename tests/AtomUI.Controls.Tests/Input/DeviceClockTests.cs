using AtomUI.Controls.Input;
using Xunit;

namespace AtomUI.Controls.Tests;

/// <summary>
/// Exercises how hold completion reads backend device timestamps.
/// </summary>
public sealed class DeviceClockTests
{
    private static readonly DeviceClock Win32 = new(16, true);
    private static readonly DeviceClock Native = new(1, false);

    /// <summary>
    /// Verifies that a 32-bit counter crossing zero during a hold still measures the real interval.
    /// </summary>
    [Fact]
    public void Wrapping_clock_measures_a_hold_across_the_counter_restart()
    {
        const ulong pressed = uint.MaxValue - 499;
        Assert.Equal(GestureCancellationReason.None, HoldProgress.CheckDuration(pressed, 600, 1000, Win32));
        Assert.Equal(GestureCancellationReason.EarlyRelease, HoldProgress.CheckDuration(pressed, 400, 1000, Win32));
    }

    /// <summary>
    /// Verifies that only clocks known to wrap may read a backwards interval.
    /// </summary>
    [Fact]
    public void Non_wrapping_clock_rejects_a_backwards_interval()
    {
        Assert.Equal(GestureCancellationReason.Invalidated, HoldProgress.CheckDuration(500, 400, 10, Native));
        Assert.Equal(GestureCancellationReason.Invalidated,
            HoldProgress.CheckDuration((ulong)uint.MaxValue + 10, 5, 10, Win32));
    }

    /// <summary>
    /// Verifies that the timestamp quantum separates completion, early release and undecidable releases.
    /// </summary>
    [Fact]
    public void Quantum_decides_only_releases_outside_the_uncertainty_band()
    {
        Assert.Equal(GestureCancellationReason.None, HoldProgress.CheckDuration(0, 1016, 1000, Win32));
        Assert.Equal(GestureCancellationReason.Invalidated, HoldProgress.CheckDuration(0, 1010, 1000, Win32));
        Assert.Equal(GestureCancellationReason.Invalidated, HoldProgress.CheckDuration(0, 990, 1000, Win32));
        Assert.Equal(GestureCancellationReason.EarlyRelease, HoldProgress.CheckDuration(0, 983, 1000, Win32));
    }
}
