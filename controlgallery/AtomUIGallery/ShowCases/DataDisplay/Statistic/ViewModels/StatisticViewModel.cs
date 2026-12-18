using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Statistic;

/// <summary>
/// Supplies the animated values and absolute times for the Statistic examples.
/// </summary>
public class StatisticViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Gallery route for the Statistic page.
    /// </summary>
    public static EntityKey ID = "Statistic";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    /// <summary>
    /// Formats the balance with the separators and precision of the current statistic.
    /// </summary>
    public static Func<StatisticFormatContext, string?> BalanceFormatter { get; } =
        static context => context.FormatDefault() ?? "—";

    private double _values = 112893;

    /// <summary>
    /// Target shared by the whole-number and fractional counters.
    /// </summary>
    public double Values
    {
        get => _values;
        set => this.RaiseAndSetIfChanged(ref _values, value);
    }

    private DateTime _deadline;

    /// <summary>
    /// Deadline shared by the long countdowns.
    /// </summary>
    public DateTime Deadline
    {
        get => _deadline;
        set => this.RaiseAndSetIfChanged(ref _deadline, value);
    }

    /// <summary>
    /// Read once when the deferred timer example is built, so time spent on earlier cards
    /// does not consume the ten-second countdown.
    /// </summary>
    public DateTime TenSecondsLater => DateTime.Now.AddSeconds(10);

    private DateTime _before;

    /// <summary>
    /// Start time for the elapsed-time displays.
    /// </summary>
    public DateTime Before
    {
        get => _before;
        set => this.RaiseAndSetIfChanged(ref _before, value);
    }

    /// <summary>
    /// Creates the page model for the host screen.
    /// </summary>
    public StatisticViewModel(IScreen screen)
    {
        HostScreen = screen;
    }
}
